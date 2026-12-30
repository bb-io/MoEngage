using Apps.MoEngage.Models.Requests;
using Apps.MoEngage.Services.Content.Concrete;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.MoEngage.Handlers;

public class EmailTemplateDataHandler(InvocationContext invocationContext)
    : Invocable(invocationContext), IAsyncDataSourceItemHandler
{
    public async Task<IEnumerable<DataSourceItem>> GetDataAsync(DataSourceContext context, CancellationToken cancellationToken)
    {
        var templates = await new EmailTemplateContentService(InvocationContext).SearchContent(
            new SearchEmailTemplatesRequest { NameContains = context.SearchString });

        return templates.Select(x => new DataSourceItem(x.Id, x.Name));
    }
}
