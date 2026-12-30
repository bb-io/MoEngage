using Blackbird.Applications.Sdk.Common;

namespace Apps.MoEngage.Models.Responses;

public class AddTagsResponse
{
    [Display("Tags were added", Description = "Off when the content already had all the tags.")]
    public bool TagsWereAdded { get; set; }

    [Display("Added tags")]
    public List<string> AddedTags { get; set; } = [];

    [Display("Tags already present")]
    public List<string> AlreadyPresentTags { get; set; } = [];

    [Display("All tags")]
    public List<string> AllTags { get; set; } = [];
}
