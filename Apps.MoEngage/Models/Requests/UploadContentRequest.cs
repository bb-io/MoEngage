using Apps.MoEngage.Handlers;
using Apps.MoEngage.Handlers.Static;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dictionaries;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.SDK.Blueprints.Interfaces.CMS;

namespace Apps.MoEngage.Models.Requests;

public class UploadContentRequest : BaseUploadRequest, IUploadContentInput
{
    [Display("Content type", Description = "Where to upload the content. The type it was downloaded from when empty.")]
    [StaticDataSource(typeof(ContentTypeDataHandler))]
    public string? ContentType { get; set; }

    [Display("Content ID", Description = "The content to update. When empty, an email campaign is found from the file, and an email template or content block is created or updated by its name with the locale added.")]
    [DataSource(typeof(UploadContentDataHandler))]
    public string? ContentId { get; set; }
}
