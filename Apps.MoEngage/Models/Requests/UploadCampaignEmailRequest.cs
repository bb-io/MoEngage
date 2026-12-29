using Apps.MoEngage.Handlers;
using Apps.MoEngage.Handlers.Static;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dictionaries;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.MoEngage.Models.Requests;

public class UploadCampaignEmailRequest : BaseUploadRequest
{
    [Display("Campaign ID", Description = "The draft campaign to update. The campaign the file was downloaded from when empty.")]
    [DataSource(typeof(CampaignDataHandler))]
    public string? CampaignId { get; set; }

    [Display("Variation", Description = "The A/B test variation to update. The one the file was downloaded from when empty.")]
    [StaticDataSource(typeof(VariationDataHandler))]
    public string? Variation { get; set; }

    [Display("New campaign name", Description = "Renames the campaign. The name stays the same when empty.")]
    public string? NewName { get; set; }

    [Display("Email editor", Description = "The editor the email opens in. When empty, the current HTML editor is kept, and drag and drop emails switch to the Ace editor.")]
    [StaticDataSource(typeof(EmailEditorDataHandler))]
    public string? EmailEditor { get; set; }
}
