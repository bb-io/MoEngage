using Apps.MoEngage.Models.Requests;
using Apps.MoEngage.Services.Content.Concrete;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.MoEngage.Handlers;

public class CampaignDataHandler(InvocationContext invocationContext)
    : Invocable(invocationContext), IAsyncDataSourceItemHandler
{
    private const int MaximumItems = 30;

    public async Task<IEnumerable<DataSourceItem>> GetDataAsync(DataSourceContext context, CancellationToken cancellationToken)
    {
        var campaigns = await new CampaignEmailContentService(InvocationContext).SearchContent(
            new SearchCampaignEmailsRequest { NameContains = context.SearchString }, MaximumItems);

        return campaigns.Select(x => new DataSourceItem(x.Id, x.Name));
    }
}
