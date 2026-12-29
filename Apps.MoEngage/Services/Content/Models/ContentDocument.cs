using Apps.MoEngage.Utils;

namespace Apps.MoEngage.Services.Content.Models;

public class ContentDocument
{
    public string? ContentType { get; set; }

    public string? ContentId { get; set; }

    public string? Name { get; set; }

    public string? Variation { get; set; }

    public string? Language { get; set; }

    public string? AdminUrl { get; set; }

    public string? UpdatedBy { get; set; }

    public string? Subject { get; set; }

    public string? PreviewText { get; set; }

    public string? SenderName { get; set; }

    public string? Description { get; set; }

    public string Body { get; set; } = string.Empty;

    public bool IsPlainText { get; set; }

    public string GetHtmlBody() => IsPlainText ? PlainTextHtml.EncodeMultiline(Body) : Body;
}
