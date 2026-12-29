using Apps.MoEngage.Handlers;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Files;

namespace Apps.MoEngage.Models.Requests;

public class BaseUploadRequest
{
    [Display("Content", Description = "The translated HTML or XLIFF file.")]
    public FileReference Content { get; set; } = default!;

    [Display("Locale", Description = "The locale the content is translated to, for example es-MX.")]
    [DataSource(typeof(LocaleDataHandler))]
    public string Locale { get; set; } = string.Empty;
}
