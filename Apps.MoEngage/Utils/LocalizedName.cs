using System.Text.RegularExpressions;

namespace Apps.MoEngage.Utils;

public static class LocalizedName
{
    private const int MaxTemplateNameLength = 50;

    public static string Create(string name, string locale) => $"{name}_{locale}";

    public static string CreateLabel(string label, string locale) => ToIdentifier(Create(label, locale));

    public static string CreateTemplateName(string name, string locale)
    {
        var suffix = $"_{ToIdentifier(locale)}";
        var identifier = ToIdentifier(name);
        var maxNameLength = MaxTemplateNameLength - suffix.Length;

        return identifier.Length > maxNameLength
            ? identifier[..maxNameLength] + suffix
            : identifier + suffix;
    }

    public static string ToIdentifier(string value) => Regex.Replace(value, "[^A-Za-z0-9_]", "_");
}
