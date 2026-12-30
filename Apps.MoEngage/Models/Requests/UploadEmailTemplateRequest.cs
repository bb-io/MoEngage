using Apps.MoEngage.Handlers;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.MoEngage.Models.Requests;

public class UploadEmailTemplateRequest : BaseUploadRequest
{
    [Display("Email template ID", Description = "The template to overwrite. When empty, the template is found by name or created.")]
    [DataSource(typeof(EmailTemplateDataHandler))]
    public string? TemplateId { get; set; }

    [Display("Template name", Description = "The original name with the locale added when empty. Only letters, numbers and underscores are kept.")]
    public string? Name { get; set; }

    [Display("Attachment URLs", Description = "Links starting with https. The attachments of the original template are kept when empty.")]
    public IEnumerable<string>? AttachmentUrls { get; set; }
}
