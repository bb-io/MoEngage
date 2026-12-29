using Apps.MoEngage.Handlers;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.MoEngage.Models.Requests;

public class DownloadEmailTemplateRequest
{
    [Display("Email template ID")]
    [DataSource(typeof(EmailTemplateDataHandler))]
    public string TemplateId { get; set; } = string.Empty;

    [Display("Locale", Description = "The language the template is written in. It is written to the file.")]
    [DataSource(typeof(LocaleDataHandler))]
    public string? Locale { get; set; }

    [Display("Include subject", Description = "On by default.")]
    public bool? IncludeSubject { get; set; }

    [Display("Include sender name", Description = "Off by default.")]
    public bool? IncludeSenderName { get; set; }
}
