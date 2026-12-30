namespace Apps.MoEngage.Constants;

public static class ApiKeyLabels
{
    public const string Campaigns = "Campaigns API key";
    public const string Content = "Campaign report API key (legacy)";
    public const string Data = "Data API key (legacy)";

    public static string Get(string apiKeyName) => apiKeyName switch
    {
        CredsNames.CampaignsApiKey => Campaigns,
        CredsNames.ContentApiKey => Content,
        _ => Data
    };
}
