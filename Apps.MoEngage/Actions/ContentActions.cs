using Apps.MoEngage.Constants;
using Apps.MoEngage.Models.Identifiers;
using Apps.MoEngage.Models.Requests;
using Apps.MoEngage.Models.Responses;
using Apps.MoEngage.Services;
using Apps.MoEngage.Services.Content;
using Blackbird.Applications.SDK.Blueprints;
using Blackbird.Applications.SDK.Extensions.FileManagement.Interfaces;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Actions;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.MoEngage.Actions;

[ActionList("Content")]
public class ContentActions(InvocationContext invocationContext, IFileManagementClient fileManagementClient)
    : Invocable(invocationContext)
{
    private readonly ContentServiceFactory _contentServiceFactory = new(invocationContext);
    private readonly ContentFileService _contentFileService = new(invocationContext, fileManagementClient);

    [BlueprintActionDefinition(BlueprintAction.SearchContent)]
    [Action("Search content", Description = "Search email campaigns, email templates and content blocks.")]
    public async Task<SearchContentResponse> SearchContent([ActionParameter] SearchContentRequest input)
    {
        var contentTypes = input.ContentTypes?.Any() == true ? input.ContentTypes : ContentTypes.All;
        var items = new List<ContentItemResponse>();

        foreach (var contentType in contentTypes)
            items.AddRange(await _contentServiceFactory.GetContentService(contentType).SearchContent(input));

        return new(items);
    }

    [BlueprintActionDefinition(BlueprintAction.DownloadContent)]
    [Action("Download content", Description = "Download an email campaign, email template or content block as an HTML file for translation.")]
    public async Task<DownloadContentResponse> DownloadContent(
        [ActionParameter] ContentTypeIdentifier contentType,
        [ActionParameter] DownloadContentRequest input)
    {
        var content = await _contentServiceFactory.GetContentService(contentType.ContentType).DownloadContent(input);

        return await _contentFileService.Save(content);
    }

    [BlueprintActionDefinition(BlueprintAction.UploadContent)]
    [Action("Upload content", Description = "Upload a translated file to an email campaign, email template or content block.")]
    public Task<UploadContentResponse> UploadContent([ActionParameter] UploadContentRequest input) =>
        _contentFileService.Upload(input, content =>
        {
            var contentType = string.IsNullOrWhiteSpace(input.ContentType) ? content.ContentType : input.ContentType;
            if (contentType is null)
                throw new PluginMisconfigurationException(
                    "The file does not say where it was downloaded from. Please select a 'Content type'.");

            return _contentServiceFactory.GetContentService(contentType).UploadContent(content, input);
        });
}
