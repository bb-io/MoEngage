using Blackbird.Applications.Sdk.Common.Dictionaries;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.MoEngage.Handlers.Static;

public class DeliveryTypeDataHandler : IStaticDataSourceItemHandler
{
    public IEnumerable<DataSourceItem> GetData() =>
    [
        new("ONE_TIME", "One time"),
        new("PERIODIC", "Periodic"),
        new("EVENT_TRIGGERED", "Event triggered"),
        new("BUSINESS_EVENT_TRIGGERED", "Business event triggered"),
        new("API_TRIGGERED", "API triggered")
    ];
}
