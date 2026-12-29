using Apps.MoEngage.Constants;
using Apps.MoEngage.Models.Polling;
using Apps.MoEngage.Models.Requests;
using Apps.MoEngage.Models.Responses;
using Apps.MoEngage.Services.Content;
using Apps.MoEngage.Utils;
using Blackbird.Applications.SDK.Blueprints;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Invocation;
using Blackbird.Applications.Sdk.Common.Polling;

namespace Apps.MoEngage.Events.Polling;

[PollingEventList("Content")]
public class ContentPollingList(InvocationContext invocationContext) : Invocable(invocationContext)
{
    private static readonly string[] TaggableContentTypes = [ContentTypes.EmailCampaign, ContentTypes.ContentBlock];

    private readonly ContentServiceFactory _contentServiceFactory = new(invocationContext);

    [BlueprintEventDefinition(BlueprintEvent.ContentCreatedOrUpdated)]
    [PollingEvent("On content created or updated",
        Description = "Starts a flight for each email campaign, email template or content block created or updated since the last check.")]
    [MultipleEvents]
    public async Task<PollingEventResponse<DateMemory, List<ContentUpdatedItem>>> OnContentCreatedOrUpdated(
        PollingEventRequest<DateMemory> request,
        [PollingEventParameter] SearchContentRequest filter)
    {
        var memory = new DateMemory { LastPollingTime = DateTime.UtcNow };
        if (request.Memory is null)
            return CreateResponse(memory, new List<ContentUpdatedItem>());

        var contentTypes = filter.ContentTypes?.Any() == true ? filter.ContentTypes : ContentTypes.All;
        var items = new List<ContentItemResponse>();

        foreach (var contentType in contentTypes)
            items.AddRange(await _contentServiceFactory.GetContentService(contentType).SearchContent(filter));

        var changedItems = items
            .Where(x => (x.UpdatedAt ?? x.CreatedAt) > request.Memory.LastPollingTime)
            .Select(x => new ContentUpdatedItem(x))
            .ToList();

        return CreateResponse(memory, changedItems);
    }

    [PollingEvent("On tag added",
        Description = "Starts a flight for each email campaign or content block that got a new tag since the last check. Tags changed in the dashboard after a campaign draft was created are not detected.")]
    [MultipleEvents]
    public async Task<PollingEventResponse<TagMemory, List<ContentTagAddedItem>>> OnTagAdded(
        PollingEventRequest<TagMemory> request,
        [PollingEventParameter] TagPollingFilter filter)
    {
        var pollingTime = DateTime.UtcNow;
        var items = await GetTaggableContent(filter);
        var memory = new TagMemory
        {
            LastPollingTime = pollingTime,
            TagsByContent = items.ToDictionary(GetMemoryKey, x => x.Tags)
        };

        if (request.Memory is null)
            return CreateResponse(memory, new List<ContentTagAddedItem>());

        var taggedItems = items
            .Where(x => ContentFilter.Matches(filter, x.Name, x.CreatedAt))
            .Where(x => filter.ExcludeDrafts != true || x.Status != ContentStatuses.Draft)
            .Select(x => new ContentTagAddedItem(x, GetAddedTags(x, request.Memory, filter)))
            .Where(x => x.AddedTags.Count > 0)
            .ToList();

        return CreateResponse(memory, taggedItems);
    }

    private static PollingEventResponse<TMemory, List<TItem>> CreateResponse<TMemory, TItem>(
        TMemory memory, List<TItem> items) => new()
    {
        FlyBird = items.Count > 0,
        Memory = memory,
        Result = items.Count > 0 ? items : null
    };

    private static List<string> GetAddedTags(ContentItemResponse content, TagMemory memory, TagPollingFilter filter)
    {
        var isKnown = memory.TagsByContent.TryGetValue(GetMemoryKey(content), out var knownTags);
        if (!isKnown && content.CreatedAt <= memory.LastPollingTime)
            return [];

        return content.Tags
            .Except(knownTags ?? [])
            .Where(x => filter.Tags?.Any() != true || filter.Tags.Contains(x))
            .ToList();
    }

    private static string GetMemoryKey(ContentItemResponse content) => $"{content.ContentType}:{content.Id}";

    private async Task<List<ContentItemResponse>> GetTaggableContent(TagPollingFilter filter)
    {
        var contentTypes = filter.ContentTypes?.Any() == true ? filter.ContentTypes : TaggableContentTypes;
        var items = new List<ContentItemResponse>();

        foreach (var contentType in contentTypes)
            items.AddRange(await _contentServiceFactory.GetTaggableContentService(contentType).SearchContent(new SearchContentRequest()));

        return items.DistinctBy(GetMemoryKey).ToList();
    }
}
