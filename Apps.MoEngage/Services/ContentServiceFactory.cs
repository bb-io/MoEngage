using Apps.MoEngage.Constants;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.MoEngage.Services;

public class ContentServiceFactory(InvocationContext invocationContext)
{
    public IContentService Create(string contentType) => contentType switch
    {
        ContentTypes.EmailCampaign => new CampaignEmailService(invocationContext),
        ContentTypes.EmailTemplate => new EmailTemplateService(invocationContext),
        ContentTypes.ContentBlock => new ContentBlockService(invocationContext),
        _ => throw new PluginMisconfigurationException(
            $"Please select a valid 'Content type'. Supported values: {string.Join(", ", ContentTypes.All)}.")
    };

    public ITaggableContentService CreateTaggable(string contentType) =>
        Create(contentType) as ITaggableContentService
        ?? throw new PluginMisconfigurationException(
            "Email templates do not support tags. Select an email campaign or a content block instead.");
}
