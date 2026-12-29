using Apps.MoEngage.Constants;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.MoEngage.Handlers;

public abstract class ContentDataHandlerBase(InvocationContext invocationContext, string? contentType)
    : Invocable(invocationContext), IAsyncDataSourceItemHandler
{
    public Task<IEnumerable<DataSourceItem>> GetDataAsync(DataSourceContext context, CancellationToken cancellationToken)
    {
        IAsyncDataSourceItemHandler handler = contentType switch
        {
            ContentTypes.EmailCampaign => new CampaignDataHandler(InvocationContext),
            ContentTypes.EmailTemplate => new EmailTemplateDataHandler(InvocationContext),
            ContentTypes.ContentBlock => new ContentBlockDataHandler(InvocationContext),
            _ => throw new PluginMisconfigurationException("Please select a 'Content type' first.")
        };

        return handler.GetDataAsync(context, cancellationToken);
    }
}
