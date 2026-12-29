using Blackbird.Applications.Sdk.Common;

namespace Apps.MoEngage.Models.Requests;

public class BaseSearchRequest
{
    [Display("Name contains", Description = "Only return content with this text in its name.")]
    public string? NameContains { get; set; }

    [Display("Created after")]
    public DateTime? CreatedAfter { get; set; }

    [Display("Created before")]
    public DateTime? CreatedBefore { get; set; }
}
