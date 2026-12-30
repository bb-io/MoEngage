using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Files;
using Blackbird.Applications.SDK.Blueprints.Interfaces.CMS;

namespace Apps.MoEngage.Models.Responses;

public class DownloadContentResponse : IDownloadContentOutput
{
    [Display("Content")]
    public FileReference Content { get; set; } = default!;
}
