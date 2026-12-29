using Blackbird.Applications.Sdk.Common;

namespace Apps.MoEngage.Models.Responses;

public class TagAddedEventItem(ContentItemResponse content, List<string> addedTags) : ContentEventItem(content)
{
    [Display("Added tags")]
    public List<string> AddedTags { get; set; } = addedTags;
}
