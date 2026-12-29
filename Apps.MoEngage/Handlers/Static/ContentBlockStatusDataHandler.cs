using Apps.MoEngage.Constants;
using Blackbird.Applications.Sdk.Common.Dictionaries;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.MoEngage.Handlers.Static;

public class ContentBlockStatusDataHandler : IStaticDataSourceItemHandler
{
    public IEnumerable<DataSourceItem> GetData() =>
    [
        new(ContentStatuses.Draft, "Draft"),
        new(ContentStatuses.Active, "Active")
    ];
}
