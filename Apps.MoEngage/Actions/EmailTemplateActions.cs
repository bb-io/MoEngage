using Apps.MoEngage.Models.Requests;
using Apps.MoEngage.Models.Responses;
using Apps.MoEngage.Services;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Actions;
using Blackbird.Applications.Sdk.Common.Invocation;
using Blackbird.Applications.SDK.Extensions.FileManagement.Interfaces;

namespace Apps.MoEngage.Actions;

[ActionList("Email templates")]
public class EmailTemplateActions(InvocationContext invocationContext, IFileManagementClient fileManagementClient)
    : Invocable(invocationContext)
{
    private readonly EmailTemplateService emailTemplates = new(invocationContext);
    private readonly ContentFileService contentFiles = new(invocationContext, fileManagementClient);

    [Action("Search email templates", Description = "Search email templates by name, editor and creation date.")]
    public async Task<SearchContentResponse> SearchEmailTemplates([ActionParameter] SearchEmailTemplatesRequest input) =>
        new(await emailTemplates.Search(input));

    [Action("Download email template", Description = "Download an email template as an HTML file for translation.")]
    public async Task<DownloadContentResponse> DownloadEmailTemplate([ActionParameter] DownloadEmailTemplateRequest input) =>
        await contentFiles.Save(await emailTemplates.Download(input));

    [Action("Upload email template", Description = "Save a translated file as an email template. A template with the same name is overwritten, otherwise a new one is created.")]
    public Task<UploadContentResponse> UploadEmailTemplate([ActionParameter] UploadEmailTemplateRequest input) =>
        contentFiles.Upload(input, content => emailTemplates.Upload(content, input));
}
