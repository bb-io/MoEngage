using Apps.MoEngage.Actions;
using Apps.MoEngage.Models.Requests;
using Blackbird.Applications.Sdk.Common.Files;
using Tests.MoEngage.Base;

namespace Tests.MoEngage;

[TestClass]
public class CampaignEmailActionsTests : TestBase
{
    [TestMethod]
    public async Task SearchCampaignEmails_WithoutFilters_ReturnsCampaignEmails()
    {
        var actions = new CampaignEmailActions(InvocationContext, FileManager);

        var result = await actions.SearchCampaignEmails(new SearchCampaignEmailsRequest());

        PrintJsonResult(result);
        Assert.IsTrue(result.Items.Any());
        Assert.AreEqual(result.TotalCount, result.Items.Select(x => x.Id).Distinct().Count());
    }

    [TestMethod]
    public async Task DownloadCampaignEmail_FirstFoundCampaignEmail_ReturnsFile()
    {
        var actions = new CampaignEmailActions(InvocationContext, FileManager);
        var campaigns = await actions.SearchCampaignEmails(new SearchCampaignEmailsRequest());

        var result = await actions.DownloadCampaignEmail(new DownloadCampaignEmailRequest
        {
            CampaignId = campaigns.Items.First().Id
        });

        PrintJsonResult(result);
        Assert.IsTrue(result.Content.Name.EndsWith(".html"));
    }

    [TestMethod]
    [Ignore("Creates real data. Run manually against a disposable test account.")]
    public async Task UploadCampaignEmail_TranslatedFile_ReturnsUploadedContent()
    {
        var actions = new CampaignEmailActions(InvocationContext, FileManager);

        var result = await actions.UploadCampaignEmail(new UploadCampaignEmailRequest
        {
            Content = new FileReference { Name = "campaign-email.html", ContentType = "text/html" },
            Locale = "es-MX"
        });

        PrintJsonResult(result);
        Assert.IsFalse(string.IsNullOrEmpty(result.ContentId));
    }
}
