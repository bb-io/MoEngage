namespace Apps.MoEngage.Constants;

public static class ContentStatuses
{
    public const string Draft = "DRAFT";
    public const string Active = "ACTIVE";
    public const string Archived = "ARCHIVED";

    public static readonly IReadOnlyList<string> Campaign =
    [
        Draft,
        Active,
        "SCHEDULED",
        "PAUSED",
        "SENT",
        "SENDING",
        "STOPPED",
        "EXPIRED",
        "NOT_SENT",
        "UNDER_REVIEW",
        "REJECTED"
    ];

    public static readonly IReadOnlyList<string> ContentBlock = [Draft, Active];
}
