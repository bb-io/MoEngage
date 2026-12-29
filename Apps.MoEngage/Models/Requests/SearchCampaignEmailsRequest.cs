using Apps.MoEngage.Handlers;
using Apps.MoEngage.Handlers.Static;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dictionaries;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.MoEngage.Models.Requests;

public class SearchCampaignEmailsRequest : BaseSearchRequest
{
    [Display("Statuses", Description = "All statuses when empty.")]
    [StaticDataSource(typeof(CampaignStatusDataHandler))]
    public IEnumerable<string>? Statuses { get; set; }

    [Display("Campaign types")]
    [StaticDataSource(typeof(DeliveryTypeDataHandler))]
    public IEnumerable<string>? DeliveryTypes { get; set; }

    [Display("Tag names")]
    [DataSource(typeof(CampaignTagDataHandler))]
    public IEnumerable<string>? Tags { get; set; }

    [Display("Include child campaigns", Description = "Also return the separate sends of periodic campaigns. Off by default.")]
    public bool? IncludeChildCampaigns { get; set; }

    [Display("Include archived", Description = "Off by default.")]
    public bool? IncludeArchived { get; set; }

    [Display("Exclude drafts", Description = "Drafts are included by default.")]
    public bool? ExcludeDrafts { get; set; }
}
