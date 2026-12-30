using Apps.MoEngage.Handlers;
using Apps.MoEngage.Handlers.Static;
using Apps.MoEngage.Models.Requests;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dictionaries;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.MoEngage.Models.Polling;

public class TagPollingFilter : BaseSearchRequest
{
    [Display("Content types", Description = "Email campaigns and content blocks when empty.")]
    [StaticDataSource(typeof(TaggableContentTypeDataHandler))]
    public IEnumerable<string>? ContentTypes { get; set; }

    [Display("Tags", Description = "Tag names for email campaigns and tag IDs for content blocks. Any added tag starts the event when empty.")]
    [DataSource(typeof(AllTagsDataHandler))]
    public IEnumerable<string>? Tags { get; set; }

    [Display("Exclude drafts", Description = "Drafts are included by default.")]
    public bool? ExcludeDrafts { get; set; }
}
