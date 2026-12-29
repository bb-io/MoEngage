using Apps.MoEngage.Constants;
using Apps.MoEngage.Models.Polling;
using Apps.MoEngage.Models.Requests;
using Apps.MoEngage.Models.Responses;
using Apps.MoEngage.Services;
using Apps.MoEngage.Utils;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Invocation;
using Blackbird.Applications.Sdk.Common.Polling;
using Blackbird.Applications.SDK.Blueprints;

namespace Apps.MoEngage.Events.Polling;

[PollingEventList("Content")]
public class ContentPollingList(InvocationContext invocationContext) : Invocable(invocationContext)
{
    private static readonly string[] TaggableContentTypes = [ContentTypes.EmailCampaign, ContentTypes.ContentBlock];

    private readonly ContentServiceFactory contentServices = new(invocationContext);

    [BlueprintEventDefinition(BlueprintEvent.ContentCreatedOrUpdated)]
    [PollingEvent("On content created or updated",
        Description = "Starts a flight for each email campaign, email template or content block created or updated since the last check.")]
    [MultipleEvents]
    public async Task<PollingEventResponse<DateMemory, List<ContentEventItem>>> OnContentCreatedOrUpdated(
        PollingEventRequest<DateMemory> request,
        [PollingEventParameter] ContentFilterRequest filter)
    {
        var memory = new DateMemory { LastPollingTime = DateTime.UtcNow };
        if (request.Memory is null)
            return CreateResponse(memory, new List<ContentEventItem>());

        var contentTypes = filter.ContentTypes?.Any() == true ? filter.ContentTypes : ContentTypes.All;
        var items = new List<ContentItemResponse>();

        foreach (var contentType in contentTypes)
            items.AddRange(await contentServices.Create(contentType).Search(filter));

        var changedItems = items
            .Where(x => (x.UpdatedAt ?? x.CreatedAt) > request.Memory.LastPollingTime)
            .Select(x => new ContentEventItem(x))
            .ToList();

        return CreateResponse(memory, changedItems);
    }

    [PollingEvent("On tag added",
        Description = "Starts a flight for each email campaign or content block that got a new tag since the last check. Tags changed in the dashboard after a campaign draft was created are not detected.")]
    [MultipleEvents]
    public async Task<PollingEventResponse<TagMemory, List<TagAddedEventItem>>> OnTagAdded(
        PollingEventRequest<TagMemory> request,
        [PollingEventParameter] TagFilterRequest filter)
    {
        var pollingTime = DateTime.UtcNow;
        var items = await GetTaggableContent(filter);
        var memory = new TagMemory
        {
            LastPollingTime = pollingTime,
            TagsByContent = items.ToDictionary(GetMemoryKey, x => x.Tags)
        };

        if (request.Memory is null)
            return CreateResponse(memory, new List<TagAddedEventItem>());

        var taggedItems = items
            .Where(x => ContentFilter.Matches(filter, x.Name, x.CreatedAt))
            .Where(x => filter.ExcludeDrafts != true || x.Status != ContentStatuses.Draft)
            .Select(x => new TagAddedEventItem(x, GetAddedTags(x, request.Memory, filter)))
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

    private static List<string> GetAddedTags(ContentItemResponse content, TagMemory memory, TagFilterRequest filter)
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

    private async Task<List<ContentItemResponse>> GetTaggableContent(TagFilterRequest filter)
    {
        var contentTypes = filter.ContentTypes?.Any() == true ? filter.ContentTypes : TaggableContentTypes;
        var items = new List<ContentItemResponse>();

        foreach (var contentType in contentTypes)
            items.AddRange(await contentServices.CreateTaggable(contentType).Search(new ContentFilterRequest()));

        return items.DistinctBy(GetMemoryKey).ToList();
    }
}
