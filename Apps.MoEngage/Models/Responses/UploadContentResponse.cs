using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Files;
using Blackbird.Applications.SDK.Blueprints.Interfaces.CMS;

namespace Apps.MoEngage.Models.Responses;

public class UploadContentResponse : IDownloadContentOutput
{
    [Display("Content", Description = "The uploaded file with a reference to the updated content.")]
    public FileReference Content { get; set; } = default!;

    [Display("Content ID")]
    public string ContentId { get; set; } = string.Empty;

    [Display("Content type")]
    public string ContentType { get; set; } = string.Empty;

    [Display("Name")]
    public string Name { get; set; } = string.Empty;

    [Display("Is new", Description = "Whether new content was created instead of updating existing content.")]
    public bool IsNew { get; set; }
}
