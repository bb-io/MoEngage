using Apps.MoEngage.Handlers;
using Apps.MoEngage.Handlers.Static;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dictionaries;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.MoEngage.Models.Requests;

public class SearchContentRequest : BaseSearchRequest
{
    [Display("Content types", Description = "All content types when empty.")]
    [StaticDataSource(typeof(ContentTypeDataHandler))]
    public IEnumerable<string>? ContentTypes { get; set; }

    [Display("Tags", Description = "Tag names for email campaigns and tag IDs for content blocks. Content with at least one of them is returned. Email templates have no tags.")]
    [DataSource(typeof(AllTagsDataHandler))]
    public IEnumerable<string>? Tags { get; set; }

    [Display("Exclude drafts", Description = "Drafts are included by default.")]
    public bool? ExcludeDrafts { get; set; }
}
