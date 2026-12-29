using Apps.MoEngage.Actions;
using Apps.MoEngage.Constants;
using Apps.MoEngage.Models.Requests;
using Tests.MoEngage.Base;

namespace Tests.MoEngage;

[TestClass]
public class TagActionsTests : TestBase
{
    private const string TestTag = "blackbird-test";

    [TestMethod]
    [Ignore("Creates real data. Run manually against a disposable test account.")]
    public async Task AddTags_FirstDraftCampaign_AddsTag()
    {
        var actions = new TagActions(InvocationContext);

        var result = await actions.AddTags(await CreateRequest());

        PrintJsonResult(result);
        CollectionAssert.Contains(result.AllTags, TestTag);
    }

    [TestMethod]
    [Ignore("Creates real data. Run manually against a disposable test account.")]
    public async Task RemoveTags_FirstDraftCampaign_RemovesTag()
    {
        var actions = new TagActions(InvocationContext);

        var result = await actions.RemoveTags(await CreateRequest());

        PrintJsonResult(result);
        CollectionAssert.DoesNotContain(result.AllTags, TestTag);
    }

    private async Task<TagsRequest> CreateRequest()
    {
        var campaigns = await new CampaignEmailActions(InvocationContext, FileManager)
            .SearchCampaignEmails(new SearchCampaignEmailsRequest { Statuses = [ContentStatuses.Draft] });

        return new()
        {
            ContentType = ContentTypes.EmailCampaign,
            ContentId = campaigns.Items.First().Id,
            Tags = [TestTag]
        };
    }
}
