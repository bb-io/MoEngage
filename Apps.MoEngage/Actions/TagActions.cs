using Apps.MoEngage.Models.Requests;
using Apps.MoEngage.Models.Responses;
using Apps.MoEngage.Services.Content;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Actions;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.MoEngage.Actions;

[ActionList("Tags")]
public class TagActions(InvocationContext invocationContext) : Invocable(invocationContext)
{
    private readonly ContentServiceFactory _contentServiceFactory = new(invocationContext);

    [Action("Add tags", Description = "Add tags to an email campaign or content block.")]
    public async Task<AddTagsResponse> AddTags([ActionParameter] TagsRequest input)
    {
        var requestedTags = GetRequestedTags(input);
        var contentService = _contentServiceFactory.GetTaggableContentService(input.ContentType);
        var currentTags = await contentService.GetTags(input.ContentId);

        var addedTags = requestedTags.Except(currentTags).ToList();
        var allTags = currentTags.Concat(addedTags).ToList();

        if (addedTags.Count > 0)
            await contentService.SetTags(input.ContentId, allTags);

        return new()
        {
            TagsWereAdded = addedTags.Count > 0,
            AddedTags = addedTags,
            AlreadyPresentTags = requestedTags.Intersect(currentTags).ToList(),
            AllTags = allTags
        };
    }

    [Action("Remove tags", Description = "Remove tags from an email campaign or content block.")]
    public async Task<RemoveTagsResponse> RemoveTags([ActionParameter] TagsRequest input)
    {
        var requestedTags = GetRequestedTags(input);
        var contentService = _contentServiceFactory.GetTaggableContentService(input.ContentType);
        var currentTags = await contentService.GetTags(input.ContentId);

        var removedTags = requestedTags.Intersect(currentTags).ToList();
        var allTags = currentTags.Except(removedTags).ToList();

        if (removedTags.Count > 0)
            await contentService.SetTags(input.ContentId, allTags);

        return new()
        {
            TagsWereRemoved = removedTags.Count > 0,
            RemovedTags = removedTags,
            NotFoundTags = requestedTags.Except(currentTags).ToList(),
            AllTags = allTags
        };
    }

    private static List<string> GetRequestedTags(TagsRequest input)
    {
        var tags = input.Tags?
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Select(x => x.Trim())
            .Distinct()
            .ToList();

        return tags is { Count: > 0 }
            ? tags
            : throw new PluginMisconfigurationException("Please fill in at least one tag in 'Tags'.");
    }
}
