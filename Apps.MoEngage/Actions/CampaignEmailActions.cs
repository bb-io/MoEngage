using Apps.MoEngage.Models.Requests;
using Apps.MoEngage.Models.Responses;
using Apps.MoEngage.Services;
using Apps.MoEngage.Services.Content.Concrete;
using Blackbird.Applications.SDK.Extensions.FileManagement.Interfaces;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Actions;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.MoEngage.Actions;

[ActionList("Campaign emails")]
public class CampaignEmailActions(InvocationContext invocationContext, IFileManagementClient fileManagementClient)
    : Invocable(invocationContext)
{
    private readonly CampaignEmailContentService _contentService = new(invocationContext);
    private readonly ContentFileService _contentFileService = new(invocationContext, fileManagementClient);

    [Action("Search campaign emails", Description = "Search email campaigns by name, status, type, tags and creation date.")]
    public async Task<SearchContentResponse> SearchCampaignEmails([ActionParameter] SearchCampaignEmailsRequest input) =>
        new(await _contentService.SearchContent(input));

    [Action("Download campaign email", Description = "Download the email of a campaign as an HTML file for translation.")]
    public async Task<DownloadContentResponse> DownloadCampaignEmail([ActionParameter] DownloadCampaignEmailRequest input) =>
        await _contentFileService.Save(await _contentService.DownloadContent(input));

    [Action("Upload campaign email", Description = "Add a translated email to a draft campaign under the selected locale, or update it when the locale is already there.")]
    public Task<UploadContentResponse> UploadCampaignEmail([ActionParameter] UploadCampaignEmailRequest input) =>
        _contentFileService.Upload(input, content => _contentService.UploadContent(content, input));
}
