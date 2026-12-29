using Apps.MoEngage.Models.Requests;
using Apps.MoEngage.Models.Responses;
using Apps.MoEngage.Services;
using Apps.MoEngage.Services.Content.Concrete;
using Blackbird.Applications.SDK.Extensions.FileManagement.Interfaces;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Actions;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.MoEngage.Actions;

[ActionList("Content blocks")]
public class ContentBlockActions(InvocationContext invocationContext, IFileManagementClient fileManagementClient)
    : Invocable(invocationContext)
{
    private readonly ContentBlockContentService _contentService = new(invocationContext);
    private readonly ContentFileService _contentFileService = new(invocationContext, fileManagementClient);

    [Action("Search content blocks", Description = "Search content blocks by name, status, tags, teams and creation date.")]
    public async Task<SearchContentResponse> SearchContentBlocks([ActionParameter] SearchContentBlocksRequest input) =>
        new(await _contentService.SearchContent(input));

    [Action("Download content block", Description = "Download a content block as an HTML file for translation.")]
    public async Task<DownloadContentResponse> DownloadContentBlock([ActionParameter] DownloadContentBlockRequest input) =>
        await _contentFileService.Save(await _contentService.DownloadContent(input));

    [Action("Upload content block", Description = "Save a translated file as a content block. A content block with the same name is overwritten, otherwise a new one is created.")]
    public Task<UploadContentResponse> UploadContentBlock([ActionParameter] UploadContentBlockRequest input) =>
        _contentFileService.Upload(input, content => _contentService.UploadContent(content, input));
}
