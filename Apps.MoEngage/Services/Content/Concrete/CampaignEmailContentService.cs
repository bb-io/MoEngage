using Apps.MoEngage.Constants;
using Apps.MoEngage.Models.Dtos;
using Apps.MoEngage.Models.Requests;
using Apps.MoEngage.Models.Responses;
using Apps.MoEngage.Services.Content.Models;
using Apps.MoEngage.Utils;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Blackbird.Applications.Sdk.Common.Invocation;
using Blackbird.Applications.Sdk.Utils.Extensions.Http;
using Newtonsoft.Json.Linq;
using RestSharp;

namespace Apps.MoEngage.Services.Content.Concrete;

public class CampaignEmailContentService(InvocationContext invocationContext)
    : Invocable(invocationContext), ITaggableContentService
{
    private const int PageSize = 15;
    private const string EmailChannel = "EMAIL";
    private const string OneTimeDelivery = "ONE_TIME";
    private const string DateFormat = "yyyy-MM-ddTHH:mm:ss";

    public Task<List<ContentItemResponse>> SearchContent(SearchContentRequest filter) =>
        SearchContent(new SearchCampaignEmailsRequest
        {
            NameContains = filter.NameContains,
            CreatedAfter = filter.CreatedAfter,
            CreatedBefore = filter.CreatedBefore,
            Tags = filter.Tags,
            ExcludeDrafts = filter.ExcludeDrafts
        });

    public async Task<List<ContentItemResponse>> SearchContent(SearchCampaignEmailsRequest input, int? maximumItems = null)
    {
        var campaigns = await CampaignsClient.Paginate<DataDto<CampaignsDto>, CampaignDto>(
            page => CreateSearchRequest(input, page),
            x => x.Data.Campaigns,
            PageSize,
            maximumItems);

        return campaigns.Select(CreateItem).ToList();
    }

    public Task<ContentDocument> DownloadContent(DownloadContentRequest input) =>
        DownloadContent(new DownloadCampaignEmailRequest
        {
            CampaignId = input.ContentId,
            Locale = input.Locale,
            DefaultLocaleLanguage = input.DefaultLocaleLanguage
        });

    public async Task<ContentDocument> DownloadContent(DownloadCampaignEmailRequest input)
    {
        var campaign = await GetEmailCampaign(input.CampaignId);
        var locale = string.IsNullOrWhiteSpace(input.Locale) ? SystemInfo.DefaultLocale : input.Locale;
        var content = new CampaignEmailContent(campaign.CampaignContent);

        var email = content.FindEmail(locale, input.Variation)
            ?? throw new PluginMisconfigurationException(
                $"The campaign '{campaign.Name}' has no email for the selected locale '{locale}' and variation. Select a locale and variation that exist in the campaign.");

        return new()
        {
            ContentType = ContentTypes.EmailCampaign,
            ContentId = campaign.Id,
            Name = campaign.Name,
            Variation = content.ResolveVariation(locale, input.Variation),
            Language = locale == SystemInfo.DefaultLocale ? input.DefaultLocaleLanguage : locale,
            AdminUrl = GetAdminUrl(campaign),
            UpdatedBy = campaign.UpdatedBy,
            Subject = input.IncludeSubject == false ? null : email["subject"]?.ToString(),
            SenderName = input.IncludeSenderName == true ? email["sender_name"]?.ToString() : null,
            PreviewText = input.IncludePreviewText == false ? null : email["preview_text"]?.ToString(),
            Body = GetEmailHtml(campaign, email)
        };
    }

    public Task<UploadedContent> UploadContent(ContentDocument content, UploadContentRequest input) =>
        UploadContent(content, new UploadCampaignEmailRequest
        {
            CampaignId = input.ContentId,
            Locale = input.Locale
        });

    public async Task<UploadedContent> UploadContent(ContentDocument content, UploadCampaignEmailRequest input)
    {
        var campaign = await GetEmailCampaign(GetTargetCampaignId(content, input));
        if (campaign.Status != ContentStatuses.Draft)
            throw new PluginMisconfigurationException(
                $"The campaign '{campaign.Name}' is not a draft. Duplicate it in MoEngage and upload the content to the new draft.");

        var locale = await GetLocaleName(input.Locale);
        var requestedVariation = string.IsNullOrWhiteSpace(input.Variation) ? content.Variation : input.Variation;
        var campaignContent = new CampaignEmailContent(campaign.CampaignContent);
        campaignContent.EnsureLocale(locale);

        var email = campaignContent.FindEmail(locale, requestedVariation)
            ?? throw new PluginMisconfigurationException(
                $"The campaign '{campaign.Name}' has no email content or no variation '{requestedVariation}' to update.");

        ApplyTranslation(email, content, input.EmailEditor);
        EnsureSenderAddresses(campaign, campaignContent);

        var components = new Dictionary<string, object> { ["campaign_content"] = campaignContent.ToPayload() };
        if (!string.IsNullOrWhiteSpace(input.NewName))
            components["basic_details"] = CreateBasicDetails(campaign, "name", input.NewName);

        await UpdateCampaign(campaign, components);

        return new()
        {
            Id = campaign.Id,
            Variation = campaignContent.ResolveVariation(locale, requestedVariation),
            Name = string.IsNullOrWhiteSpace(input.NewName) ? campaign.Name : input.NewName,
            ContentType = ContentTypes.EmailCampaign,
            AdminUrl = GetAdminUrl(campaign)
        };
    }

    public async Task<List<string>> GetTags(string contentId) => (await GetCampaign(contentId)).Tags;

    public async Task SetTags(string contentId, List<string> tags)
    {
        if (tags.Count == 0)
            throw new PluginMisconfigurationException(
                "MoEngage does not let apps remove the last tag of a campaign. Remove it in MoEngage, or add another tag to the campaign first.");

        var campaign = await GetCampaign(contentId);

        await UpdateCampaign(campaign, new Dictionary<string, object>
        {
            ["basic_details"] = CreateBasicDetails(campaign, "tags", new JArray(tags))
        });
    }

    private static RestRequest CreateSearchRequest(SearchCampaignEmailsRequest input, int page)
    {
        var fields = new Dictionary<string, object>
        {
            ["channels"] = new[] { EmailChannel },
            ["status"] = ContentFilter.GetStatuses(input.Statuses, ContentStatuses.Campaign, input.ExcludeDrafts)
        };

        if (!string.IsNullOrWhiteSpace(input.NameContains))
            fields["name"] = input.NameContains;

        if (input.Tags?.Any() == true)
            fields["tags"] = input.Tags;

        if (input.DeliveryTypes?.Any() == true)
            fields["delivery_type"] = input.DeliveryTypes;

        if (input.CreatedAfter is not null || input.CreatedBefore is not null)
            fields["created_date"] = new
            {
                from_date = (input.CreatedAfter ?? DateTime.UnixEpoch).ToString(DateFormat),
                to_date = (input.CreatedBefore ?? DateTime.UtcNow).ToString(DateFormat)
            };

        return new RestRequest("v5/campaigns/search", Method.Post).WithJsonBody(new
        {
            request_id = Guid.NewGuid().ToString(),
            limit = PageSize,
            page,
            campaign_fields = fields,
            include_child_campaigns = input.IncludeChildCampaigns ?? false,
            include_archive_campaigns = input.IncludeArchived ?? false
        });
    }

    private static string GetTargetCampaignId(ContentDocument content, UploadCampaignEmailRequest input)
    {
        if (!string.IsNullOrWhiteSpace(input.CampaignId))
            return input.CampaignId;

        return content.ContentType == ContentTypes.EmailCampaign && content.ContentId is not null
            ? content.ContentId
            : throw new PluginMisconfigurationException(
                "This file was not downloaded from an email campaign. Please select the campaign to update.");
    }

    private static string GetEmailHtml(CampaignDto campaign, JObject email)
    {
        var html = email["html_content"]?.ToString();

        return string.IsNullOrWhiteSpace(html)
            ? throw new PluginMisconfigurationException(
                $"The campaign '{campaign.Name}' has no HTML content. If it uses a saved email template, download that template instead.")
            : html;
    }

    private static void ApplyTranslation(JObject email, ContentDocument content, string? editor)
    {
        email["html_content"] = ContentHtmlConverter.EnsureFullDocument(content.GetHtmlBody());
        email["email_editor"] = GetEditor(editor, email["email_editor"]?.ToString());
        email.Remove("custom_template_id");
        email.Remove("custom_template_version");

        if (!string.IsNullOrWhiteSpace(content.Subject))
            email["subject"] = content.Subject;

        if (!string.IsNullOrWhiteSpace(content.PreviewText))
            email["preview_text"] = content.PreviewText;

        if (!string.IsNullOrWhiteSpace(content.SenderName))
            email["sender_name"] = content.SenderName;
    }

    private static void EnsureSenderAddresses(CampaignDto campaign, CampaignEmailContent campaignContent)
    {
        var locales = campaignContent.GetLocalesWithoutSenderAddress();

        if (locales.Count > 0)
            throw new PluginMisconfigurationException(
                $"MoEngage only accepts updates when every locale of the campaign has a 'From' email address. Fill it in for the campaign '{campaign.Name}' in MoEngage and try again. Locales without it: {string.Join(", ", locales)}.");
    }

    private static string GetEditor(string? requestedEditor, string? currentEditor)
    {
        if (!string.IsNullOrWhiteSpace(requestedEditor))
            return requestedEditor;

        return currentEditor == EmailEditors.Froala ? EmailEditors.Froala : EmailEditors.Ace;
    }

    private static JObject CreateBasicDetails(CampaignDto campaign, string changedField, JToken value)
    {
        var details = (JObject)(campaign.BasicDetails ?? []).DeepClone();
        details[changedField] = value;

        details.Properties()
            .Where(x => x.Value.Type == JTokenType.Null)
            .ToList()
            .ForEach(x => x.Remove());

        return details;
    }

    private async Task<CampaignDto> GetEmailCampaign(string campaignId)
    {
        var campaign = await GetCampaign(campaignId);

        return campaign.Channel == EmailChannel
            ? campaign
            : throw new PluginMisconfigurationException(
                $"The campaign '{campaign.Name}' is not an email campaign. Please select an email campaign.");
    }

    private async Task<CampaignDto> GetCampaign(string campaignId)
    {
        InputValidator.Require(campaignId, "Campaign ID");

        var request = new RestRequest($"v5/campaigns/{Uri.EscapeDataString(campaignId)}");
        var response = await CampaignsClient.ExecuteWithErrorHandling<DataDto<CampaignDto>>(request);

        return response.Data;
    }

    private async Task<string> GetLocaleName(string locale)
    {
        InputValidator.Require(locale, "Locale");

        if (locale == SystemInfo.DefaultLocale)
            return locale;

        var request = new RestRequest("v5/locales").AddQueryParameter("name", locale);
        var response = await ContentClient.ExecuteWithErrorHandling<CursorPageDto<LocaleDto>>(request);

        return response.Data.FirstOrDefault(x => string.Equals(x.Name, locale, StringComparison.OrdinalIgnoreCase))?.Name
            ?? throw new PluginMisconfigurationException(
                $"The locale '{locale}' does not exist in MoEngage. Add it under Settings > Advanced settings > Locales or select another one.");
    }

    private Task UpdateCampaign(CampaignDto campaign, Dictionary<string, object> components)
    {
        var body = new Dictionary<string, object>(components)
        {
            ["request_id"] = Guid.NewGuid().ToString(),
            ["channel"] = campaign.Channel,
            ["campaign_delivery_type"] = campaign.DeliveryType,
            ["updated_by"] = UserEmail
        };

        var request = new RestRequest($"v5/campaigns/{Uri.EscapeDataString(campaign.Id)}", Method.Patch)
            .AddHeader("Idempotency-Key", Guid.NewGuid().ToString())
            .WithJsonBody(body);

        return CampaignsClient.ExecuteWithErrorHandling(request);
    }

    private ContentItemResponse CreateItem(CampaignDto campaign) => new()
    {
        Id = campaign.Id,
        ContentType = ContentTypes.EmailCampaign,
        Name = campaign.Name,
        Status = campaign.Status,
        Tags = campaign.Tags,
        CreatedAt = campaign.CreatedAt,
        UpdatedAt = campaign.UpdatedAt,
        UpdatedBy = campaign.UpdatedBy
    };

    private string GetAdminUrl(CampaignDto campaign) =>
        campaign is { Status: ContentStatuses.Draft, DeliveryType: OneTimeDelivery }
            ? $"{DashboardUrl}/v4/email/create/one-time/{campaign.Id}"
            : $"{DashboardUrl}/v4/campaigns/all";
}
