using Apps.MoEngage.Actions;
using Apps.MoEngage.Constants;
using Apps.MoEngage.Models.Requests;
using Tests.MoEngage.Base;

namespace Tests.MoEngage;

[TestClass]
public class TagActionsTests : TestBase
{
    [TestMethod]
    [Ignore("Creates real data. Run manually against a disposable test account.")]
    public async Task AddTags_TaggedDraftCampaign_AddsTag()
    {
        var actions = new TagActions(InvocationContext);

        var request = await CreateRequest();

        var result = await actions.AddTags(request);

        PrintJsonResult(result);
        CollectionAssert.Contains(result.AllTags, request.Tags.Single());
    }

    [TestMethod]
    [Ignore("Creates real data. Run manually against a disposable test account.")]
    public async Task RemoveTags_TaggedDraftCampaign_RemovesTag()
    {
        var actions = new TagActions(InvocationContext);

        var request = await CreateRequest();
        await actions.AddTags(request);

        var result = await actions.RemoveTags(request);

        PrintJsonResult(result);
        CollectionAssert.DoesNotContain(result.AllTags, request.Tags.Single());
    }

    private async Task<TagsRequest> CreateRequest()
    {
        var campaigns = await new CampaignEmailActions(InvocationContext, FileManager)
            .SearchCampaignEmails(new SearchCampaignEmailsRequest { Statuses = [ContentStatuses.Draft] });
        var campaign = campaigns.Items.First(x => x.Tags.Any());
        var otherTag = campaigns.Items.SelectMany(x => x.Tags).Except(campaign.Tags).First();

        return new()
        {
            ContentType = ContentTypes.EmailCampaign,
            ContentId = campaign.Id,
            Tags = [otherTag]
        };
    }
}
