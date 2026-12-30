using Apps.MoEngage.Constants;
using Apps.MoEngage.Services.Content.Concrete;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.MoEngage.Services.Content;

public class ContentServiceFactory(InvocationContext invocationContext)
{
    public IContentService GetContentService(string contentType) => contentType switch
    {
        ContentTypes.EmailCampaign => new CampaignEmailContentService(invocationContext),
        ContentTypes.EmailTemplate => new EmailTemplateContentService(invocationContext),
        ContentTypes.ContentBlock => new ContentBlockContentService(invocationContext),
        _ => throw new PluginMisconfigurationException(
            $"Please select a valid 'Content type'. Supported values: {string.Join(", ", ContentTypes.All)}.")
    };

    public ITaggableContentService GetTaggableContentService(string contentType) =>
        GetContentService(contentType) as ITaggableContentService
        ?? throw new PluginMisconfigurationException(
            "Email templates do not support tags. Select an email campaign or a content block instead.");
}
