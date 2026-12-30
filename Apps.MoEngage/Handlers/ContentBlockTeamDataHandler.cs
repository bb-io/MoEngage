using Apps.MoEngage.Services.Content.Concrete;
using Apps.MoEngage.Utils;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.MoEngage.Handlers;

public class ContentBlockTeamDataHandler(InvocationContext invocationContext)
    : Invocable(invocationContext), IAsyncDataSourceItemHandler
{
    public async Task<IEnumerable<DataSourceItem>> GetDataAsync(DataSourceContext context, CancellationToken cancellationToken)
    {
        var blocks = await new ContentBlockContentService(InvocationContext).GetBlocks();

        return ContentBlockUsage.CreateItems(blocks, x => x.TeamIds, context.SearchString);
    }
}
