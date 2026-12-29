using Apps.MoEngage.Constants;
using Apps.MoEngage.Handlers;
using Apps.MoEngage.Models.Requests;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Tests.MoEngage.Base;

namespace Tests.MoEngage;

[TestClass]
public class HandlerTests : TestBase
{
    [TestMethod]
    public Task LocaleDataHandler_ReturnsItems() => AssertReturnsItems(new LocaleDataHandler(InvocationContext));

    [TestMethod]
    public Task CampaignDataHandler_ReturnsItems() => AssertReturnsItems(new CampaignDataHandler(InvocationContext));

    [TestMethod]
    public Task EmailTemplateDataHandler_ReturnsItems() => AssertReturnsItems(new EmailTemplateDataHandler(InvocationContext));

    [TestMethod]
    public Task ContentBlockDataHandler_ReturnsItems() => AssertReturnsItems(new ContentBlockDataHandler(InvocationContext));

    [TestMethod]
    public Task CampaignTagDataHandler_ReturnsItems() => AssertReturnsItems(new CampaignTagDataHandler(InvocationContext));

    [TestMethod]
    public Task ContentBlockTagDataHandler_ReturnsItems() => AssertReturnsItems(new ContentBlockTagDataHandler(InvocationContext));

    [TestMethod]
    public Task AllTagsDataHandler_ReturnsItems() => AssertReturnsItems(new AllTagsDataHandler(InvocationContext));

    [TestMethod]
    public Task ContentBlockTeamDataHandler_ReturnsItems() => AssertReturnsItems(new ContentBlockTeamDataHandler(InvocationContext));

    [TestMethod]
    public Task DownloadContentDataHandler_ReturnsItems() => AssertReturnsItems(
        new DownloadContentDataHandler(InvocationContext, new DownloadContentRequest { ContentType = ContentTypes.EmailCampaign }));

    [TestMethod]
    public Task UploadContentDataHandler_ReturnsItems() => AssertReturnsItems(
        new UploadContentDataHandler(InvocationContext, new UploadContentRequest { ContentType = ContentTypes.EmailTemplate }));

    [TestMethod]
    public Task TaggableContentDataHandler_ReturnsItems() => AssertReturnsItems(
        new TaggableContentDataHandler(InvocationContext, new TagsRequest { ContentType = ContentTypes.ContentBlock }));

    [TestMethod]
    public Task TagDataHandler_ReturnsItems() => AssertReturnsItems(
        new TagDataHandler(InvocationContext, new TagsRequest { ContentType = ContentTypes.EmailCampaign }));

    private static async Task AssertReturnsItems(IAsyncDataSourceItemHandler handler)
    {
        var result = (await handler.GetDataAsync(new DataSourceContext(), CancellationToken.None)).ToList();

        PrintDataHandlerResult(result);
        Assert.IsTrue(result.Count > 0);
    }
}
