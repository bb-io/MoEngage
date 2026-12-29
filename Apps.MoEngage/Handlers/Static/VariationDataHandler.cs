using Blackbird.Applications.Sdk.Common.Dictionaries;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.MoEngage.Handlers.Static;

public class VariationDataHandler : IStaticDataSourceItemHandler
{
    public IEnumerable<DataSourceItem> GetData() =>
    [
        new("variation_1", "Variation 1"),
        new("variation_2", "Variation 2"),
        new("variation_3", "Variation 3"),
        new("variation_4", "Variation 4"),
        new("variation_5", "Variation 5")
    ];
}
