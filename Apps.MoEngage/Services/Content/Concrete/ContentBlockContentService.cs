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

public class ContentBlockContentService(InvocationContext invocationContext)
    : Invocable(invocationContext), ITaggableContentService
{
    private const string BlocksPath = "v1/external/campaigns/content-blocks";
    private const string HtmlFormat = "HTML";
    private const string TextFormat = "TEXT";
    private const string CampaignsSource = "CAMPAIGNS";

    public Task<List<ContentItemResponse>> SearchContent(SearchContentRequest filter) =>
        SearchContent(new SearchContentBlocksRequest
        {
            NameContains = filter.NameContains,
            CreatedAfter = filter.CreatedAfter,
            CreatedBefore = filter.CreatedBefore,
            TagIds = filter.Tags,
            ExcludeDrafts = filter.ExcludeDrafts
        });

    public async Task<List<ContentItemResponse>> SearchContent(SearchContentBlocksRequest input)
    {
        var filters = new Dictionary<string, object>
        {
            ["status"] = ContentFilter.GetStatuses(input.Statuses, ContentStatuses.ContentBlock, input.ExcludeDrafts)
        };

        if (input.TagIds?.Any() == true)
            filters["tag_ids"] = input.TagIds;

        if (input.TeamIds?.Any() == true)
            filters["team_ids"] = input.TeamIds;

        var blocks = await SearchBlocks(filters);

        return blocks
            .Where(x => ContentFilter.Matches(input, x.Name, x.CreatedAt))
            .Select(CreateItem)
            .ToList();
    }

    public Task<List<ContentBlockDto>> GetBlocks() =>
        SearchBlocks(new Dictionary<string, object> { ["status"] = ContentStatuses.ContentBlock });

    public Task<ContentDocument> DownloadContent(DownloadContentRequest input) =>
        DownloadContent(new DownloadContentBlockRequest
        {
            ContentBlockId = input.ContentId,
            Locale = input.Locale
        });

    public async Task<ContentDocument> DownloadContent(DownloadContentBlockRequest input)
    {
        var block = await GetBlock(input.ContentBlockId);

        return new()
        {
            ContentType = ContentTypes.ContentBlock,
            ContentId = block.Id,
            Name = block.Name,
            Language = input.Locale,
            UpdatedBy = block.UpdatedBy,
            Description = input.IncludeDescription == true ? block.Description : null,
            Body = block.RawContent ?? string.Empty,
            IsPlainText = block.ContentType == TextFormat
        };
    }

    public Task<UploadedContent> UploadContent(ContentDocument content, UploadContentRequest input) =>
        UploadContent(content, new UploadContentBlockRequest
        {
            ContentBlockId = input.ContentId,
            Locale = input.Locale
        });

    public async Task<UploadedContent> UploadContent(ContentDocument content, UploadContentBlockRequest input)
    {
        InputValidator.Require(input.Locale, "Locale");

        var existing = await FindExistingBlock(content, input);

        return existing is null
            ? await CreateBlock(content, input)
            : await UpdateBlockContent(existing, content, input);
    }

    public async Task<List<string>> GetTags(string contentId) => (await GetBlock(contentId)).TagIds ?? [];

    public async Task SetTags(string contentId, List<string> tags)
    {
        var block = await GetBlock(contentId);
        block.TagIds = tags;

        await UpdateBlock(block);
    }

    private static string CreateName(ContentDocument content, UploadContentBlockRequest input)
    {
        if (!string.IsNullOrWhiteSpace(input.Name))
            return input.Name;

        InputValidator.Require(content.Name, "Content block name");

        return LocalizedName.Create(content.Name!, input.Locale);
    }

    private static string GetRawContent(ContentDocument content, ContentBlockDto block)
    {
        if (block.ContentType != TextFormat)
            return content.GetHtmlBody();

        return content.IsPlainText
            ? content.Body
            : throw new PluginMisconfigurationException(
                $"The content block '{block.Name}' only accepts plain text, but the file contains HTML. Select another content block.");
    }

    private static ContentItemResponse CreateItem(ContentBlockDto block) => new()
    {
        Id = block.Id,
        ContentType = ContentTypes.ContentBlock,
        Name = block.Name,
        Status = block.Status,
        Tags = block.TagIds ?? [],
        CreatedAt = block.CreatedAt,
        UpdatedAt = block.UpdatedAt,
        UpdatedBy = block.UpdatedBy
    };

    private static UploadedContent CreateResult(string id, string name, bool isNew) => new()
    {
        Id = id,
        Name = name,
        ContentType = ContentTypes.ContentBlock,
        IsNew = isNew
    };

    private async Task<UploadedContent> CreateBlock(ContentDocument content, UploadContentBlockRequest input)
    {
        var original = await FindOriginalBlock(content);
        var name = CreateName(content, input);
        var label = LocalizedName.CreateLabel(original?.Label ?? content.Name ?? name, input.Locale);

        var body = new Dictionary<string, object>
        {
            ["name"] = name,
            ["label"] = label,
            ["status"] = input.Status ?? ContentStatuses.Draft,
            ["content_type"] = content.IsPlainText ? TextFormat : HtmlFormat,
            ["raw_content"] = content.Body,
            ["description"] = content.Description ?? original?.Description ?? string.Empty,
            ["team_ids"] = original?.TeamIds ?? [],
            ["source"] = CampaignsSource,
            ["created_by"] = UserEmail
        };

        await ContentClient.ExecuteWithErrorHandling(new RestRequest(BlocksPath, Method.Post).WithJsonBody(body));

        var created = await FindBlockByName(name)
            ?? throw new PluginApplicationException(
                $"MoEngage accepted the content block '{name}' but does not list it yet. Run the action again to finish.");

        return CreateResult(created.Id, name, true);
    }

    private async Task<UploadedContent> UpdateBlockContent(
        ContentBlockDto block, ContentDocument content, UploadContentBlockRequest input)
    {
        block.RawContent = GetRawContent(content, block);
        block.Name = string.IsNullOrWhiteSpace(input.Name) ? block.Name : input.Name;
        block.Status = input.Status ?? block.Status;
        block.Description = content.Description ?? block.Description;

        await UpdateBlock(block);

        return CreateResult(block.Id, block.Name, false);
    }

    private async Task UpdateBlock(ContentBlockDto block)
    {
        var body = new Dictionary<string, object>
        {
            ["id"] = block.Id,
            ["name"] = block.Name,
            ["status"] = block.Status ?? ContentStatuses.Draft,
            ["raw_content"] = block.RawContent ?? string.Empty,
            ["description"] = block.Description ?? string.Empty,
            ["tag_ids"] = block.TagIds ?? [],
            ["team_ids"] = block.TeamIds ?? [],
            ["updated_by"] = UserEmail
        };

        await ContentClient.ExecuteWithErrorHandling(new RestRequest(BlocksPath, Method.Put).WithJsonBody(body));
    }

    private async Task<ContentBlockDto?> FindExistingBlock(ContentDocument content, UploadContentBlockRequest input)
    {
        if (!string.IsNullOrWhiteSpace(input.ContentBlockId))
            return await GetBlock(input.ContentBlockId);

        var match = await FindBlockByName(CreateName(content, input));

        return match is null ? null : await GetBlock(match.Id);
    }

    private async Task<ContentBlockDto?> FindOriginalBlock(ContentDocument content) =>
        content.ContentType == ContentTypes.ContentBlock && content.ContentId is not null
            ? await GetBlock(content.ContentId)
            : null;

    private async Task<ContentBlockDto?> FindBlockByName(string name)
    {
        var blocks = await SearchBlocks(new Dictionary<string, object>
        {
            ["status"] = ContentStatuses.ContentBlock,
            ["search_text"] = name
        });

        return blocks.FirstOrDefault(x => x.Name == name);
    }

    private async Task<List<ContentBlockDto>> SearchBlocks(Dictionary<string, object> filters)
    {
        var request = new RestRequest($"{BlocksPath}/search", Method.Post).WithJsonBody(new { filters });
        var response = await ContentClient.ExecuteWithErrorHandling<DataDto<List<ContentBlockDto>>>(request);

        return response.Data;
    }

    private async Task<ContentBlockDto> GetBlock(string contentBlockId)
    {
        InputValidator.Require(contentBlockId, "Content block ID");

        var request = new RestRequest($"{BlocksPath}/get-by-ids", Method.Post).WithJsonBody(new
        {
            ids = new[] { contentBlockId },
            is_raw_content_required = true
        });

        var response = await ContentClient.ExecuteWithErrorHandling<DataDto<List<ContentBlockDto>>>(request);

        return response.Data.FirstOrDefault()
            ?? throw new PluginMisconfigurationException(
                $"The content block '{contentBlockId}' was not found. Please select an existing content block.");
    }
}
