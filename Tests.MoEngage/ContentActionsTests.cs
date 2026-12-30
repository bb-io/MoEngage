using Apps.MoEngage.Actions;
using Apps.MoEngage.Constants;
using Apps.MoEngage.Models.Identifiers;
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

        var result = await actions.SearchContent(new SearchContentRequest());

        PrintJsonResult(result);
        Assert.IsTrue(result.Items.Any());
    }

    [TestMethod]
    [DataRow(ContentTypes.EmailCampaign)]
    [DataRow(ContentTypes.EmailTemplate)]
    [DataRow(ContentTypes.ContentBlock)]
    public async Task DownloadContent_LastFoundContent_ReturnsFile(string contentType)
    {
        var actions = new ContentActions(InvocationContext, FileManager);
        var content = await actions.SearchContent(new SearchContentRequest { ContentTypes = [contentType] });

        var result = await actions.DownloadContent(
            new ContentTypeIdentifier { ContentType = contentType },
            new DownloadContentRequest { ContentId = content.Items.Last().Id });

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
            Locale = "es-ES"
        });

        PrintJsonResult(result);
        Assert.IsFalse(string.IsNullOrEmpty(result.ContentId));
    }
}
