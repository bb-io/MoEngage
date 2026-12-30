namespace Apps.MoEngage.Services.Content.Models;

public class UploadedContent
{
    public string Id { get; set; } = string.Empty;

    public string? Variation { get; set; }

    public string Name { get; set; } = string.Empty;

    public string ContentType { get; set; } = string.Empty;

    public string? AdminUrl { get; set; }

    public bool IsNew { get; set; }
}
