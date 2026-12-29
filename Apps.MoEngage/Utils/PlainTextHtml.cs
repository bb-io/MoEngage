using System.Net;
using System.Text.RegularExpressions;

namespace Apps.MoEngage.Utils;

public static class PlainTextHtml
{
    public static string Encode(string text) =>
        text.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");

    public static string EncodeMultiline(string text) =>
        Encode(text).ReplaceLineEndings("<br>");

    public static string DecodeMultiline(string html)
    {
        var withLineBreaks = Regex.Replace(html, @"<br\s*/?>", "\n", RegexOptions.IgnoreCase);
        var withoutTags = Regex.Replace(withLineBreaks, "<[^>]+>", string.Empty);

        return WebUtility.HtmlDecode(withoutTags);
    }
}
