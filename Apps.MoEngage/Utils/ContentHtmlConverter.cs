using System.Net;
using Apps.MoEngage.Constants;
using Apps.MoEngage.Services.Content.Models;
using HtmlAgilityPack;

namespace Apps.MoEngage.Utils;

public static class ContentHtmlConverter
{
    private const string FieldAttribute = "data-moengage-field";
    private const string KeyAttribute = "data-blackbird-key";
    private const string ItsAttributePrefix = "its-";
    private const string EmptyDocument = "<!DOCTYPE html><html><head></head><body></body></html>";

    public static string ToHtml(ContentDocument content, string systemReference)
    {
        var isFullDocument = !content.IsPlainText && HasHtmlAndBody(content.Body);
        var html = Load(isFullDocument ? content.Body : EmptyDocument);
        var body = html.DocumentNode.SelectSingleNode("//body")!;

        var bodyHtml = GetBodyHtml(content, body, isFullDocument);
        var contentId = UniqueContentId.Create(content.ContentId!, content.Variation);

        body.RemoveAllChildren();
        AddField(body, contentId, HtmlFields.Subject, EncodeText(content.Subject));
        AddField(body, contentId, HtmlFields.PreviewText, EncodeText(content.PreviewText));
        AddField(body, contentId, HtmlFields.SenderName, EncodeText(content.SenderName));
        AddField(body, contentId, HtmlFields.Description, EncodeText(content.Description));
        AddField(body, contentId, HtmlFields.Body, bodyHtml);

        AddReviewAttributes(body, content, systemReference);
        AddMetadata(html, content, contentId, systemReference, GetBodyFormat(content, isFullDocument));

        if (!string.IsNullOrWhiteSpace(content.Language))
            html.DocumentNode.SelectSingleNode("//html")!.SetAttributeValue("lang", content.Language);

        return html.DocumentNode.OuterHtml;
    }

    public static ContentDocument FromHtml(string source)
    {
        var html = Load(source);
        var bodyFormat = GetMetadata(html, HtmlMetadata.BodyFormat);

        return new()
        {
            ContentType = GetMetadata(html, HtmlMetadata.ContentType),
            ContentId = GetMetadata(html, HtmlMetadata.ContentId),
            Name = GetMetadata(html, HtmlMetadata.SourceName) ?? GetMetadata(html, HtmlMetadata.ContentName),
            Variation = GetMetadata(html, HtmlMetadata.Variation),
            Subject = GetFieldText(html, HtmlFields.Subject),
            PreviewText = GetFieldText(html, HtmlFields.PreviewText),
            SenderName = GetFieldText(html, HtmlFields.SenderName),
            Description = GetFieldText(html, HtmlFields.Description),
            IsPlainText = bodyFormat == BodyFormats.PlainText,
            Body = ExtractBody(html, bodyFormat)
        };
    }

    public static string EnsureFullDocument(string html) =>
        HasHtmlAndBody(html) ? html : $"<!DOCTYPE html><html><head></head><body>{html}</body></html>";

    private static HtmlDocument Load(string source)
    {
        var html = new HtmlDocument();
        html.LoadHtml(source);

        return html;
    }

    private static bool HasHtmlAndBody(string source)
    {
        var root = Load(source).DocumentNode;

        return root.SelectSingleNode("//html") is not null && root.SelectSingleNode("//body") is not null;
    }

    private static string GetBodyHtml(ContentDocument content, HtmlNode body, bool isFullDocument)
    {
        if (content.IsPlainText)
            return PlainTextHtml.EncodeMultiline(content.Body);

        return isFullDocument ? body.InnerHtml : content.Body;
    }

    private static string GetBodyFormat(ContentDocument content, bool isFullDocument)
    {
        if (content.IsPlainText)
            return BodyFormats.PlainText;

        return isFullDocument ? BodyFormats.Document : BodyFormats.Fragment;
    }

    private static string? EncodeText(string? text) =>
        string.IsNullOrWhiteSpace(text) ? null : PlainTextHtml.Encode(text);

    private static void AddField(HtmlNode body, string contentId, string field, string? innerHtml)
    {
        if (innerHtml is null)
            return;

        var node = body.OwnerDocument.CreateElement("div");
        node.SetAttributeValue(FieldAttribute, field);
        node.SetAttributeValue(KeyAttribute, $"{contentId}-{field}");
        node.InnerHtml = innerHtml;
        body.AppendChild(node);
    }

    private static void AddReviewAttributes(HtmlNode body, ContentDocument content, string systemReference)
    {
        body.SetAttributeValue("its-rev-tool", SystemInfo.Name);
        body.SetAttributeValue("its-rev-tool-ref", systemReference);

        if (!string.IsNullOrWhiteSpace(content.UpdatedBy))
            body.SetAttributeValue("its-rev-person", content.UpdatedBy);
    }

    private static void AddMetadata(
        HtmlDocument html, ContentDocument content, string contentId, string systemReference, string bodyFormat)
    {
        var head = GetOrCreateHead(html);

        AddMeta(head, HtmlMetadata.UniqueContentId, contentId);
        AddMeta(head, HtmlMetadata.ContentName, content.Name);
        AddMeta(head, HtmlMetadata.AdminUrl, content.AdminUrl);
        AddMeta(head, HtmlMetadata.SystemName, SystemInfo.Name);
        AddMeta(head, HtmlMetadata.SystemReference, systemReference);
        AddMeta(head, HtmlMetadata.ContentType, content.ContentType);
        AddMeta(head, HtmlMetadata.ContentId, content.ContentId);
        AddMeta(head, HtmlMetadata.SourceName, content.Name);
        AddMeta(head, HtmlMetadata.Variation, content.Variation);
        AddMeta(head, HtmlMetadata.BodyFormat, bodyFormat);
    }

    private static HtmlNode GetOrCreateHead(HtmlDocument html)
    {
        var head = html.DocumentNode.SelectSingleNode("//head");
        if (head is not null)
            return head;

        head = html.CreateElement("head");
        html.DocumentNode.SelectSingleNode("//html")!.PrependChild(head);

        return head;
    }

    private static void AddMeta(HtmlNode head, string name, string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return;

        var meta = head.OwnerDocument.CreateElement("meta");
        meta.SetAttributeValue("name", name);
        meta.SetAttributeValue("content", value);
        head.AppendChild(meta);
    }

    private static string? GetMetadata(HtmlDocument html, string name)
    {
        var value = html.DocumentNode
            .SelectSingleNode($"//meta[@name='{name}']")?
            .GetAttributeValue("content", string.Empty);

        return string.IsNullOrWhiteSpace(value) ? null : WebUtility.HtmlDecode(value);
    }

    private static HtmlNode? FindField(HtmlDocument html, string field) =>
        html.DocumentNode.SelectSingleNode($"//*[@{FieldAttribute}='{field}']");

    private static string? GetFieldText(HtmlDocument html, string field)
    {
        var node = FindField(html, field);

        return node is null ? null : WebUtility.HtmlDecode(node.InnerText).Trim();
    }

    private static string ExtractBody(HtmlDocument html, string? bodyFormat)
    {
        var bodyHtml = FindField(html, HtmlFields.Body)?.InnerHtml;

        if (bodyHtml is not null && bodyFormat == BodyFormats.PlainText)
            return PlainTextHtml.DecodeMultiline(bodyHtml);

        if (bodyHtml is not null && bodyFormat == BodyFormats.Fragment)
            return bodyHtml;

        var body = html.DocumentNode.SelectSingleNode("//body");
        if (bodyHtml is not null && body is not null)
            body.InnerHtml = bodyHtml;

        RemoveBlackbirdMarkup(html, body);

        return html.DocumentNode.OuterHtml;
    }

    private static void RemoveBlackbirdMarkup(HtmlDocument html, HtmlNode? body)
    {
        var metadata = html.DocumentNode
            .Descendants("meta")
            .Where(x => x.GetAttributeValue("name", string.Empty).StartsWith(HtmlMetadata.Prefix))
            .ToList();

        metadata.ForEach(x => x.Remove());

        body?.Attributes
            .Where(x => x.Name.StartsWith(ItsAttributePrefix))
            .ToList()
            .ForEach(x => x.Remove());
    }
}
