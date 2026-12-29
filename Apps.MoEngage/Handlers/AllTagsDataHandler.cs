using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.MoEngage.Handlers;

public class AllTagsDataHandler(InvocationContext invocationContext)
    : Invocable(invocationContext), IAsyncDataSourceItemHandler
{
    public async Task<IEnumerable<DataSourceItem>> GetDataAsync(DataSourceContext context, CancellationToken cancellationToken)
    {
        var campaignTags = await new CampaignTagDataHandler(InvocationContext).GetDataAsync(context, cancellationToken);
        var contentBlockTags = await new ContentBlockTagDataHandler(InvocationContext).GetDataAsync(context, cancellationToken);

        return campaignTags.Concat(contentBlockTags);
    }
}
