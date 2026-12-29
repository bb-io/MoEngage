using Apps.MoEngage.Handlers;
using Apps.MoEngage.Handlers.Static;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dictionaries;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.MoEngage.Models.Requests;

public class SearchContentBlocksRequest : BaseSearchRequest
{
    [Display("Statuses", Description = "All statuses when empty.")]
    [StaticDataSource(typeof(ContentBlockStatusDataHandler))]
    public IEnumerable<string>? Statuses { get; set; }

    [Display("Tag IDs")]
    [DataSource(typeof(ContentBlockTagDataHandler))]
    public IEnumerable<string>? TagIds { get; set; }

    [Display("Team IDs")]
    [DataSource(typeof(ContentBlockTeamDataHandler))]
    public IEnumerable<string>? TeamIds { get; set; }

    [Display("Exclude drafts", Description = "Drafts are included by default.")]
    public bool? ExcludeDrafts { get; set; }
}
