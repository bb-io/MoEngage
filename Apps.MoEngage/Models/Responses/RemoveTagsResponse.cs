using Blackbird.Applications.Sdk.Common;

namespace Apps.MoEngage.Models.Responses;

public class RemoveTagsResponse
{
    [Display("Tags were removed", Description = "Off when the content had none of the tags.")]
    public bool TagsWereRemoved { get; set; }

    [Display("Removed tags")]
    public List<string> RemovedTags { get; set; } = [];

    [Display("Tags not found")]
    public List<string> NotFoundTags { get; set; } = [];

    [Display("All tags")]
    public List<string> AllTags { get; set; } = [];
}
