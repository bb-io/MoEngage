using Apps.MoEngage.Models.Requests;
using Apps.MoEngage.Models.Responses;
using Apps.MoEngage.Services;
using Apps.MoEngage.Services.Content.Concrete;
using Blackbird.Applications.SDK.Extensions.FileManagement.Interfaces;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Actions;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.MoEngage.Actions;

[ActionList("Email templates")]
public class EmailTemplateActions(InvocationContext invocationContext, IFileManagementClient fileManagementClient)
    : Invocable(invocationContext)
{
    private readonly EmailTemplateContentService _contentService = new(invocationContext);
    private readonly ContentFileService _contentFileService = new(invocationContext, fileManagementClient);

    [Action("Search email templates", Description = "Search email templates by name, editor and creation date.")]
    public async Task<SearchContentResponse> SearchEmailTemplates([ActionParameter] SearchEmailTemplatesRequest input) =>
        new(await _contentService.SearchContent(input));

    [Action("Download email template", Description = "Download an email template as an HTML file for translation.")]
    public async Task<DownloadContentResponse> DownloadEmailTemplate([ActionParameter] DownloadEmailTemplateRequest input) =>
        await _contentFileService.Save(await _contentService.DownloadContent(input));

    [Action("Upload email template", Description = "Save a translated file as an email template. A template with the same name is overwritten, otherwise a new one is created.")]
    public Task<UploadContentResponse> UploadEmailTemplate([ActionParameter] UploadEmailTemplateRequest input) =>
        _contentFileService.Upload(input, content => _contentService.UploadContent(content, input));
}
