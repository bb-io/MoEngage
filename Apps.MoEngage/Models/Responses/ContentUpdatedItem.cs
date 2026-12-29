using Blackbird.Applications.SDK.Blueprints.Interfaces.CMS;
using Blackbird.Applications.Sdk.Common;

namespace Apps.MoEngage.Models.Responses;

public class ContentUpdatedItem : IDownloadContentInput
{
    [Display("Content ID")]
    public string ContentId { get; set; }

    [Display("Content type")]
    public string ContentType { get; set; }

    [Display("Name")]
    public string Name { get; set; }

    [Display("Status")]
    public string? Status { get; set; }

    [Display("Tags", Description = "Tag names for email campaigns and tag IDs for content blocks.")]
    public List<string> Tags { get; set; }

    [Display("Created at")]
    public DateTime? CreatedAt { get; set; }

    [Display("Updated at")]
    public DateTime? UpdatedAt { get; set; }

    [Display("Updated by")]
    public string? UpdatedBy { get; set; }

    public ContentUpdatedItem(ContentItemResponse content)
    {
        ContentId = content.Id;
        ContentType = content.ContentType;
        Name = content.Name;
        Status = content.Status;
        Tags = content.Tags;
        CreatedAt = content.CreatedAt;
        UpdatedAt = content.UpdatedAt;
        UpdatedBy = content.UpdatedBy;
    }
}
