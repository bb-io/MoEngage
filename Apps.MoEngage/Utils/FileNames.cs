using System.Text.RegularExpressions;

namespace Apps.MoEngage.Utils;

public static class FileNames
{
    public static string Create(string? name, string contentId, string? language)
    {
        var baseName = string.IsNullOrWhiteSpace(name)
            ? contentId
            : Regex.Replace(name.Trim(), @"[<>:""/\\|?*\x00-\x1F]", "_");

        return string.IsNullOrWhiteSpace(language)
            ? $"{baseName}.html"
            : $"{baseName}_{language}.html";
    }
}
