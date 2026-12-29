using Blackbird.Applications.Sdk.Common;

namespace Apps.MoEngage.Models.Responses;

public class ContentTagAddedItem(ContentItemResponse content, List<string> addedTags) : ContentUpdatedItem(content)
{
    [Display("Added tags")]
    public List<string> AddedTags { get; set; } = addedTags;
}
