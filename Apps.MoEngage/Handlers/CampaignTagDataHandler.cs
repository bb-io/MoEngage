using Apps.MoEngage.Models.Requests;
using Apps.MoEngage.Services.Content.Concrete;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.MoEngage.Handlers;

public class CampaignTagDataHandler(InvocationContext invocationContext)
    : Invocable(invocationContext), IAsyncDataSourceItemHandler
{
    private const int MaximumCampaigns = 150;

    public async Task<IEnumerable<DataSourceItem>> GetDataAsync(DataSourceContext context, CancellationToken cancellationToken)
    {
        var campaigns = await new CampaignEmailContentService(InvocationContext).SearchContent(
            new SearchCampaignEmailsRequest(), MaximumCampaigns);

        return campaigns
            .SelectMany(x => x.Tags)
            .Distinct()
            .Where(x => x.Contains(context.SearchString ?? string.Empty, StringComparison.OrdinalIgnoreCase))
            .Order()
            .Select(x => new DataSourceItem(x, x));
    }
}
