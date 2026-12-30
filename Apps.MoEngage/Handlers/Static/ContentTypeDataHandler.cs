using Apps.MoEngage.Constants;
using Blackbird.Applications.Sdk.Common.Dictionaries;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.MoEngage.Handlers.Static;

public class ContentTypeDataHandler : IStaticDataSourceItemHandler
{
    public IEnumerable<DataSourceItem> GetData() =>
    [
        new(ContentTypes.EmailCampaign, "Email campaign"),
        new(ContentTypes.EmailTemplate, "Email template"),
        new(ContentTypes.ContentBlock, "Content block")
    ];
}
