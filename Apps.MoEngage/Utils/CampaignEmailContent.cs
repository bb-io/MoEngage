using Apps.MoEngage.Constants;
using Newtonsoft.Json.Linq;

namespace Apps.MoEngage.Utils;

public class CampaignEmailContent
{
    private const string ContentKey = "content";
    private const string LocalesKey = "locales";
    private const string EmailKey = "email";
    private const string SenderAddressKey = "from_address";
    private const string VariationDetailsKey = "variation_details";
    private const string VariationPrefix = "variation_";
    private const int MinimumVariations = 2;

    private readonly JObject campaignContent;

    private JObject Content => campaignContent[ContentKey] as JObject ?? [];

    private bool HasLocales =>
        Content[EmailKey] is null && !GetVariationNames(Content).Any();

    public CampaignEmailContent(JObject? campaignContent)
    {
        this.campaignContent = (JObject)(campaignContent ?? []).DeepClone();
    }

    public string? ResolveVariation(string locale, string? variation)
    {
        var localeNode = FindLocaleNode(locale);
        if (localeNode is null)
            return null;

        var variations = GetVariationNames(localeNode).ToList();

        return variations.Count > 0 && !string.IsNullOrWhiteSpace(variation)
            ? variation
            : variations.FirstOrDefault();
    }

    public JObject? FindEmail(string locale, string? variation)
    {
        var localeNode = FindLocaleNode(locale);
        var variationName = ResolveVariation(locale, variation);

        return variationName is null
            ? localeNode?[EmailKey] as JObject
            : localeNode?[variationName]?[EmailKey] as JObject;
    }

    public void EnsureLocale(string locale)
    {
        if (FindLocaleNode(locale) is not null)
            return;

        if (!HasLocales)
            campaignContent[ContentKey] = new JObject { [SystemInfo.DefaultLocale] = Content.DeepClone() };

        var defaultNode = FindLocaleNode(SystemInfo.DefaultLocale);
        if (defaultNode is null)
            return;

        Content[locale] = defaultNode.DeepClone();
        campaignContent[LocalesKey] = new JArray(Content.Properties().Select(x => x.Name));
    }

    public List<string> GetLocalesWithoutSenderAddress()
    {
        var localeNodes = HasLocales
            ? Content.Properties().Where(x => x.Value is JObject).ToDictionary(x => x.Name, x => (JObject)x.Value)
            : new Dictionary<string, JObject> { [SystemInfo.DefaultLocale] = Content };

        return localeNodes
            .Where(x => GetEmails(x.Value).Any(email => string.IsNullOrWhiteSpace(email[SenderAddressKey]?.ToString())))
            .Select(x => x.Key)
            .ToList();
    }

    public JObject ToPayload()
    {
        var payload = (JObject)campaignContent.DeepClone();
        var numberOfVariations = payload[VariationDetailsKey]?["no_of_variations"]?.Value<int?>() ?? 0;

        if (numberOfVariations < MinimumVariations)
            payload.Remove(VariationDetailsKey);

        RemoveNulls(payload);

        return payload;
    }

    private static IEnumerable<JObject> GetEmails(JObject localeNode)
    {
        var variations = GetVariationNames(localeNode).ToList();

        return variations.Count == 0
            ? new[] { localeNode[EmailKey] }.OfType<JObject>()
            : variations.Select(x => localeNode[x]?[EmailKey]).OfType<JObject>();
    }

    private static IEnumerable<string> GetVariationNames(JObject node) =>
        node.Properties().Select(x => x.Name).Where(x => x.StartsWith(VariationPrefix));

    private static void RemoveNulls(JObject payload)
    {
        payload.Descendants()
            .OfType<JProperty>()
            .Where(x => x.Value.Type == JTokenType.Null)
            .ToList()
            .ForEach(x => x.Remove());
    }

    private JObject? FindLocaleNode(string locale)
    {
        if (HasLocales)
            return Content.GetValue(locale, StringComparison.OrdinalIgnoreCase) as JObject;

        return locale == SystemInfo.DefaultLocale ? Content : null;
    }
}
