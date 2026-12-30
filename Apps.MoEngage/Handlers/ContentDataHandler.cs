using Apps.MoEngage.Constants;
using Apps.MoEngage.Models.Identifiers;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.MoEngage.Handlers;

public class ContentDataHandler(InvocationContext invocationContext, [ActionParameter] ContentTypeIdentifier input)
    : Invocable(invocationContext), IAsyncDataSourceItemHandler
{
    public Task<IEnumerable<DataSourceItem>> GetDataAsync(DataSourceContext context, CancellationToken cancellationToken)
    {
        IAsyncDataSourceItemHandler handler = input.ContentType switch
        {
            ContentTypes.EmailCampaign => new CampaignDataHandler(InvocationContext),
            ContentTypes.EmailTemplate => new EmailTemplateDataHandler(InvocationContext),
            ContentTypes.ContentBlock => new ContentBlockDataHandler(InvocationContext),
            _ => throw new PluginMisconfigurationException("Please select a 'Content type' first.")
        };

        return handler.GetDataAsync(context, cancellationToken);
    }
}
