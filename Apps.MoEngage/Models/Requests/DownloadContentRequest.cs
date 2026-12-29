using Apps.MoEngage.Handlers;
using Apps.MoEngage.Handlers.Static;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dictionaries;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.SDK.Blueprints.Interfaces.CMS;

namespace Apps.MoEngage.Models.Requests;

public class DownloadContentRequest : IDownloadContentInput
{
    [Display("Content type")]
    [StaticDataSource(typeof(ContentTypeDataHandler))]
    public string ContentType { get; set; } = string.Empty;

    [Display("Content ID")]
    [DataSource(typeof(DownloadContentDataHandler))]
    public string ContentId { get; set; } = string.Empty;

    [Display("Locale", Description = "For email campaigns, the locale to download; the default locale when empty. For email templates and content blocks, the language the content is written in.")]
    [DataSource(typeof(LocaleDataHandler))]
    public string? Locale { get; set; }

    [Display("Default locale language", Description = "The language of the default locale of an email campaign, for example en-US. It is written to the file when the default locale is downloaded.")]
    public string? DefaultLocaleLanguage { get; set; }
}
