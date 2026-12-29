using Apps.MoEngage.Actions;
using Apps.MoEngage.Models.Requests;
using Blackbird.Applications.Sdk.Common.Files;
using Tests.MoEngage.Base;

namespace Tests.MoEngage;

[TestClass]
public class ContentBlockActionsTests : TestBase
{
    [TestMethod]
    public async Task SearchContentBlocks_WithoutFilters_ReturnsContentBlocks()
    {
        var actions = new ContentBlockActions(InvocationContext, FileManager);

        var result = await actions.SearchContentBlocks(new SearchContentBlocksRequest());

        PrintJsonResult(result);
        Assert.IsTrue(result.Items.Any());
        Assert.AreEqual(result.TotalCount, result.Items.Select(x => x.Id).Distinct().Count());
    }

    [TestMethod]
    public async Task DownloadContentBlock_FirstFoundContentBlock_ReturnsFile()
    {
        var actions = new ContentBlockActions(InvocationContext, FileManager);
        var blocks = await actions.SearchContentBlocks(new SearchContentBlocksRequest());

        var result = await actions.DownloadContentBlock(new DownloadContentBlockRequest
        {
            ContentBlockId = blocks.Items.First().Id
        });

        PrintJsonResult(result);
        Assert.IsTrue(result.Content.Name.EndsWith(".html"));
    }

    [TestMethod]
    [Ignore("Creates real data. Run manually against a disposable test account.")]
    public async Task UploadContentBlock_TranslatedFile_ReturnsUploadedContent()
    {
        var actions = new ContentBlockActions(InvocationContext, FileManager);

        var result = await actions.UploadContentBlock(new UploadContentBlockRequest
        {
            Content = new FileReference { Name = "content-block.html", ContentType = "text/html" },
            Locale = "es-ES"
        });

        PrintJsonResult(result);
        Assert.IsFalse(string.IsNullOrEmpty(result.ContentId));
    }
}
