using Apps.MoEngage.Models.Requests;
using Apps.MoEngage.Services.Content.Concrete;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.MoEngage.Handlers;

public class ContentBlockDataHandler(InvocationContext invocationContext)
    : Invocable(invocationContext), IAsyncDataSourceItemHandler
{
    public async Task<IEnumerable<DataSourceItem>> GetDataAsync(DataSourceContext context, CancellationToken cancellationToken)
    {
        var blocks = await new ContentBlockContentService(InvocationContext).SearchContent(
            new SearchContentBlocksRequest { NameContains = context.SearchString });

        return blocks.Select(x => new DataSourceItem(x.Id, x.Name));
    }
}
