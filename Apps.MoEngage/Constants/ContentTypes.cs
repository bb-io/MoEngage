namespace Apps.MoEngage.Constants;

public static class ContentTypes
{
    public const string EmailCampaign = "email_campaign";
    public const string EmailTemplate = "email_template";
    public const string ContentBlock = "content_block";

    public static readonly IReadOnlyList<string> All = [EmailCampaign, EmailTemplate, ContentBlock];
}
