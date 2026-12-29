using Apps.MoEngage.Handlers;
using Apps.MoEngage.Handlers.Static;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dictionaries;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.MoEngage.Models.Requests;

public class DownloadCampaignEmailRequest
{
    [Display("Campaign ID")]
    [DataSource(typeof(CampaignDataHandler))]
    public string CampaignId { get; set; } = string.Empty;

    [Display("Locale", Description = "The default locale when empty.")]
    [DataSource(typeof(LocaleDataHandler))]
    public string? Locale { get; set; }

    [Display("Default locale language", Description = "The language of the default locale, for example en-US. It is written to the file when the default locale is downloaded.")]
    public string? DefaultLocaleLanguage { get; set; }

    [Display("Variation", Description = "The A/B test variation to download. The first one when empty.")]
    [StaticDataSource(typeof(VariationDataHandler))]
    public string? Variation { get; set; }

    [Display("Include subject", Description = "On by default.")]
    public bool? IncludeSubject { get; set; }

    [Display("Include sender name", Description = "Off by default.")]
    public bool? IncludeSenderName { get; set; }

    [Display("Include preview text", Description = "On by default.")]
    public bool? IncludePreviewText { get; set; }
}
