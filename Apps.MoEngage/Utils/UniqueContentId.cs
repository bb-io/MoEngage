namespace Apps.MoEngage.Utils;

public static class UniqueContentId
{
    public static string Create(string contentId, string? variation) =>
        string.IsNullOrWhiteSpace(variation) ? contentId : $"{contentId}_{variation}";
}
