using Apps.MoEngage.Models.Requests;
using Apps.MoEngage.Models.Responses;
using Apps.MoEngage.Services;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Actions;
using Blackbird.Applications.Sdk.Common.Invocation;
using Blackbird.Applications.SDK.Extensions.FileManagement.Interfaces;

namespace Apps.MoEngage.Actions;

[ActionList("Campaign emails")]
public class CampaignEmailActions(InvocationContext invocationContext, IFileManagementClient fileManagementClient)
    : Invocable(invocationContext)
{
    private readonly CampaignEmailService campaignEmails = new(invocationContext);
    private readonly ContentFileService contentFiles = new(invocationContext, fileManagementClient);

    [Action("Search campaign emails", Description = "Search email campaigns by name, status, type, tags and creation date.")]
    public async Task<SearchContentResponse> SearchCampaignEmails([ActionParameter] SearchCampaignEmailsRequest input) =>
        new(await campaignEmails.Search(input));

    [Action("Download campaign email", Description = "Download the email of a campaign as an HTML file for translation.")]
    public async Task<DownloadContentResponse> DownloadCampaignEmail([ActionParameter] DownloadCampaignEmailRequest input) =>
        await contentFiles.Save(await campaignEmails.Download(input));

    [Action("Upload campaign email", Description = "Add a translated email to a draft campaign under the selected locale, or update it when the locale is already there.")]
    public Task<UploadContentResponse> UploadCampaignEmail([ActionParameter] UploadCampaignEmailRequest input) =>
        contentFiles.Upload(input, content => campaignEmails.Upload(content, input));
}
