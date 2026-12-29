using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.SDK.Blueprints.Interfaces.CMS;

namespace Apps.MoEngage.Models.Responses;

public class ContentItemResponse : IContentOutput
{
    [Display("Content ID")]
    public string Id { get; set; } = string.Empty;

    [Display("Content type")]
    public string ContentType { get; set; } = string.Empty;

    [Display("Name")]
    public string Name { get; set; } = string.Empty;

    [Display("Status")]
    public string? Status { get; set; }

    [Display("Tags", Description = "Tag names for email campaigns and tag IDs for content blocks.")]
    public List<string> Tags { get; set; } = [];

    [Display("Created at")]
    public DateTime? CreatedAt { get; set; }

    [Display("Updated at")]
    public DateTime? UpdatedAt { get; set; }

    [Display("Updated by")]
    public string? UpdatedBy { get; set; }
}
