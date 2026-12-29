using Apps.MoEngage.Constants;
using Apps.MoEngage.Models.Dtos;
using Apps.MoEngage.Models.Requests;
using Apps.MoEngage.Models.Responses;
using Apps.MoEngage.Services.Content.Models;
using Apps.MoEngage.Utils;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Blackbird.Applications.Sdk.Common.Invocation;
using Blackbird.Applications.Sdk.Utils.Extensions.Http;
using RestSharp;

namespace Apps.MoEngage.Services.Content.Concrete;

public class EmailTemplateContentService(InvocationContext invocationContext)
    : Invocable(invocationContext), IContentService
{
    private const int PageSize = 20;
    private const string TemplatesPath = "v2/email-templates";
    private const string DefaultSource = "Blackbird";

    public async Task<List<ContentItemResponse>> SearchContent(SearchContentRequest filter)
    {
        if (filter.Tags?.Any() == true)
            return [];

        return await SearchContent(new SearchEmailTemplatesRequest
        {
            NameContains = filter.NameContains,
            CreatedAfter = filter.CreatedAfter,
            CreatedBefore = filter.CreatedBefore
        });
    }

    public async Task<List<ContentItemResponse>> SearchContent(SearchEmailTemplatesRequest input)
    {
        var templates = await GetTemplates();

        return templates
            .Where(x => input.IncludeArchived == true || !x.IsArchived)
            .Where(x => string.IsNullOrWhiteSpace(input.Editor) || x.Editor == input.Editor)
            .Where(x => ContentFilter.Matches(input, x.Name, x.CreatedAt))
            .Select(CreateItem)
            .ToList();
    }

    public Task<ContentDocument> DownloadContent(DownloadContentRequest input) =>
        DownloadContent(new DownloadEmailTemplateRequest
        {
            TemplateId = input.ContentId,
            Locale = input.Locale
        });

    public async Task<ContentDocument> DownloadContent(DownloadEmailTemplateRequest input)
    {
        var template = await GetTemplate(input.TemplateId);
        if (string.IsNullOrWhiteSpace(template.Content))
            throw new PluginMisconfigurationException($"The email template '{template.Name}' has no HTML content.");

        return new()
        {
            ContentType = ContentTypes.EmailTemplate,
            ContentId = template.Id,
            Name = template.Name,
            Language = input.Locale,
            UpdatedBy = template.UpdatedBy,
            Subject = input.IncludeSubject == false ? null : template.Subject,
            SenderName = input.IncludeSenderName == false ? null : template.SenderName,
            Body = template.Content
        };
    }

    public Task<UploadedContent> UploadContent(ContentDocument content, UploadContentRequest input) =>
        UploadContent(content, new UploadEmailTemplateRequest
        {
            TemplateId = input.ContentId,
            Locale = input.Locale
        });

    public async Task<UploadedContent> UploadContent(ContentDocument content, UploadEmailTemplateRequest input)
    {
        InputValidator.Require(input.Locale, "Locale");

        var existing = await FindExistingTemplate(content, input);
        var original = existing ?? await FindOriginalTemplate(content);
        var name = existing is not null && string.IsNullOrWhiteSpace(input.Name)
            ? existing.Name
            : CreateName(content, input);

        var body = CreateBody(content, input, original, name);
        var id = existing is null
            ? await CreateTemplate(body)
            : await UpdateTemplate(existing.Id, body);

        return new()
        {
            Id = id,
            Name = name,
            ContentType = ContentTypes.EmailTemplate,
            IsNew = existing is null
        };
    }

    private static string CreateName(ContentDocument content, UploadEmailTemplateRequest input)
    {
        if (!string.IsNullOrWhiteSpace(input.Name))
            return LocalizedName.ToIdentifier(input.Name);

        InputValidator.Require(content.Name, "Template name");

        return LocalizedName.CreateTemplateName(content.Name!, input.Locale);
    }

    private static ContentItemResponse CreateItem(EmailTemplateDto template) => new()
    {
        Id = template.Id,
        ContentType = ContentTypes.EmailTemplate,
        Name = template.Name,
        Status = template.IsArchived ? ContentStatuses.Archived : ContentStatuses.Active,
        CreatedAt = template.CreatedAt,
        UpdatedAt = template.UpdatedAt,
        UpdatedBy = template.UpdatedBy
    };

    private Dictionary<string, object> CreateBody(
        ContentDocument content, UploadEmailTemplateRequest input, EmailTemplateDto? original, string name)
    {
        var subject = string.IsNullOrWhiteSpace(content.Subject) ? original?.Subject : content.Subject;
        var senderName = string.IsNullOrWhiteSpace(content.SenderName) ? original?.SenderName : content.SenderName;
        var attachments = input.AttachmentUrls ?? original?.Attachments?.Select(x => x.Url).OfType<string>();

        return new()
        {
            ["name"] = name,
            ["html"] = ContentHtmlConverter.EnsureFullDocument(content.GetHtmlBody()),
            ["subject"] = subject ?? string.Empty,
            ["sender_name"] = senderName ?? string.Empty,
            ["attachments"] = attachments ?? [],
            ["source"] = string.IsNullOrWhiteSpace(original?.Source) ? DefaultSource : original.Source,
            ["updated_by"] = UserEmail
        };
    }

    private async Task<EmailTemplateDto?> FindExistingTemplate(ContentDocument content, UploadEmailTemplateRequest input)
    {
        if (!string.IsNullOrWhiteSpace(input.TemplateId))
            return await GetTemplate(input.TemplateId);

        var name = CreateName(content, input);
        var templates = await GetTemplates();
        var match = templates.FirstOrDefault(x => !x.IsArchived && x.Name == name);

        return match is null ? null : await GetTemplate(match.Id);
    }

    private async Task<EmailTemplateDto?> FindOriginalTemplate(ContentDocument content) =>
        content.ContentType == ContentTypes.EmailTemplate && content.ContentId is not null
            ? await GetTemplate(content.ContentId)
            : null;

    private Task<List<EmailTemplateDto>> GetTemplates() =>
        DataClient.Paginate<DataDto<EmailTemplatesDto>, EmailTemplateDto>(
            page => new RestRequest(TemplatesPath).AddQueryParameter("page", page),
            x => x.Data.Templates,
            PageSize);

    private async Task<EmailTemplateDto> GetTemplate(string templateId)
    {
        InputValidator.Require(templateId, "Email template ID");

        var request = new RestRequest($"{TemplatesPath}/{Uri.EscapeDataString(templateId)}");
        var response = await DataClient.ExecuteWithErrorHandling<DataDto<EmailTemplateDto>>(request);

        return response.Data;
    }

    private async Task<string> CreateTemplate(Dictionary<string, object> body)
    {
        var request = new RestRequest(TemplatesPath, Method.Post).WithJsonBody(body);
        var response = await DataClient.ExecuteWithErrorHandling<DataDto<CreatedEmailTemplateDto>>(request);

        return response.Data.Id;
    }

    private async Task<string> UpdateTemplate(string templateId, Dictionary<string, object> body)
    {
        var request = new RestRequest($"{TemplatesPath}/{Uri.EscapeDataString(templateId)}", Method.Put).WithJsonBody(body);
        await DataClient.ExecuteWithErrorHandling(request);

        return templateId;
    }
}
