using Blackbird.Applications.Sdk.Common.Dictionaries;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.MoEngage.Handlers.Static;

public class CampaignStatusDataHandler : IStaticDataSourceItemHandler
{
    public IEnumerable<DataSourceItem> GetData() =>
    [
        new("DRAFT", "Draft"),
        new("ACTIVE", "Active"),
        new("SCHEDULED", "Scheduled"),
        new("PAUSED", "Paused"),
        new("SENT", "Sent"),
        new("SENDING", "Sending"),
        new("STOPPED", "Stopped"),
        new("EXPIRED", "Expired"),
        new("NOT_SENT", "Not sent"),
        new("UNDER_REVIEW", "Under review"),
        new("REJECTED", "Rejected")
    ];
}
