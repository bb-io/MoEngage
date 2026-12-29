using Apps.MoEngage.Actions;
using Apps.MoEngage.Constants;
using Apps.MoEngage.Models.Requests;
using Blackbird.Applications.Sdk.Common.Files;
using Tests.MoEngage.Base;

namespace Tests.MoEngage;

[TestClass]
public class ContentActionsTests : TestBase
{
    [TestMethod]
    public async Task SearchContent_WithoutFilters_ReturnsContent()
    {
        var actions = new ContentActions(InvocationContext, FileManager);

        var result = await actions.SearchContent(new ContentFilterRequest());

        PrintJsonResult(result);
        Assert.IsTrue(result.Items.Any());
    }

    [TestMethod]
    [DataRow(ContentTypes.EmailCampaign)]
    [DataRow(ContentTypes.EmailTemplate)]
    [DataRow(ContentTypes.ContentBlock)]
    public async Task DownloadContent_FirstFoundContent_ReturnsFile(string contentType)
    {
        var actions = new ContentActions(InvocationContext, FileManager);
        var content = await actions.SearchContent(new ContentFilterRequest { ContentTypes = [contentType] });

        var result = await actions.DownloadContent(new DownloadContentRequest
        {
            ContentType = contentType,
            ContentId = content.Items.First().Id
        });

        PrintJsonResult(result);
        Assert.IsTrue(result.Content.Name.EndsWith(".html"));
    }

    [TestMethod]
    [Ignore("Creates real data. Run manually against a disposable test account.")]
    public async Task UploadContent_TranslatedFile_ReturnsUploadedContent()
    {
        var actions = new ContentActions(InvocationContext, FileManager);

        var result = await actions.UploadContent(new UploadContentRequest
        {
            Content = new FileReference { Name = "content.html", ContentType = "text/html" },
            Locale = "es-MX"
        });

        PrintJsonResult(result);
        Assert.IsFalse(string.IsNullOrEmpty(result.ContentId));
    }
}
