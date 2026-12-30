using Apps.MoEngage.Constants;
using Apps.MoEngage.Handlers;
using Apps.MoEngage.Models.Identifiers;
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
    [DataRow(ContentTypes.EmailCampaign)]
    [DataRow(ContentTypes.EmailTemplate)]
    [DataRow(ContentTypes.ContentBlock)]
    public Task ContentDataHandler_ReturnsItems(string contentType) => AssertReturnsItems(
        new ContentDataHandler(InvocationContext, new ContentTypeIdentifier { ContentType = contentType }));

    [TestMethod]
    [DataRow(ContentTypes.EmailCampaign)]
    [DataRow(ContentTypes.ContentBlock)]
    public Task TagDataHandler_ReturnsItems(string contentType) => AssertReturnsItems(
        new TagDataHandler(InvocationContext, new ContentTypeIdentifier { ContentType = contentType }));

    private static async Task AssertReturnsItems(IAsyncDataSourceItemHandler handler)
    {
        var result = (await handler.GetDataAsync(new DataSourceContext(), CancellationToken.None)).ToList();

        PrintDataHandlerResult(result);
        Assert.IsTrue(result.Count > 0);
    }
}
