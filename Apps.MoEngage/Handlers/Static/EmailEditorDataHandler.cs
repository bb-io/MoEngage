using Apps.MoEngage.Constants;
using Blackbird.Applications.Sdk.Common.Dictionaries;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.MoEngage.Handlers.Static;

public class EmailEditorDataHandler : IStaticDataSourceItemHandler
{
    public IEnumerable<DataSourceItem> GetData() =>
    [
        new(EmailEditors.Ace, "Ace editor"),
        new(EmailEditors.Froala, "Froala editor")
    ];
}
