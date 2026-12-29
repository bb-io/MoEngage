using Apps.MoEngage.Handlers;
using Apps.MoEngage.Handlers.Static;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dictionaries;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.MoEngage.Models.Requests;

public class UploadContentBlockRequest : BaseUploadRequest
{
    [Display("Content block ID", Description = "The content block to overwrite. When empty, the content block is found by name or created.")]
    [DataSource(typeof(ContentBlockDataHandler))]
    public string? ContentBlockId { get; set; }

    [Display("Content block name", Description = "The original name with the locale added when empty.")]
    public string? Name { get; set; }

    [Display("Status", Description = "When empty, new content blocks are drafts and existing ones keep their status.")]
    [StaticDataSource(typeof(ContentBlockStatusDataHandler))]
    public string? Status { get; set; }
}
