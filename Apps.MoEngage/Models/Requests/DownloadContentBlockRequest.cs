using Apps.MoEngage.Handlers;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.MoEngage.Models.Requests;

public class DownloadContentBlockRequest
{
    [Display("Content block ID")]
    [DataSource(typeof(ContentBlockDataHandler))]
    public string ContentBlockId { get; set; } = string.Empty;

    [Display("Locale", Description = "The language the content block is written in. It is written to the file.")]
    [DataSource(typeof(LocaleDataHandler))]
    public string? Locale { get; set; }

    [Display("Include description", Description = "Off by default.")]
    public bool? IncludeDescription { get; set; }
}
