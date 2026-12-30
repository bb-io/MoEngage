using Apps.MoEngage.Events.Polling;
using Apps.MoEngage.Models.Polling;
using Apps.MoEngage.Models.Requests;
using Blackbird.Applications.Sdk.Common.Polling;
using Tests.MoEngage.Base;

namespace Tests.MoEngage;

[TestClass]
public class PollingTests : TestBase
{
    [TestMethod]
    public async Task OnContentCreatedOrUpdated_FirstRun_DoesNotFly()
    {
        var events = new ContentPollingList(InvocationContext);

        var result = await events.OnContentCreatedOrUpdated(
            new PollingEventRequest<DateMemory>(), new SearchContentRequest());

        Assert.IsFalse(result.FlyBird);
        Assert.IsNotNull(result.Memory);
    }

    [TestMethod]
    public async Task OnContentCreatedOrUpdated_OldMemory_ReturnsContent()
    {
        var events = new ContentPollingList(InvocationContext);
        var request = new PollingEventRequest<DateMemory>
        {
            Memory = new DateMemory { LastPollingTime = DateTime.UnixEpoch }
        };

        var result = await events.OnContentCreatedOrUpdated(request, new SearchContentRequest());

        PrintJsonResult(result);
        Assert.IsTrue(result.FlyBird);
    }

    [TestMethod]
    public async Task OnTagAdded_FirstRun_RemembersTags()
    {
        var events = new ContentPollingList(InvocationContext);

        var result = await events.OnTagAdded(new PollingEventRequest<TagMemory>(), new TagPollingFilter());

        PrintJsonResult(result);
        Assert.IsFalse(result.FlyBird);
        Assert.IsNotNull(result.Memory);
    }

    [TestMethod]
    public async Task OnTagAdded_OldMemory_ReturnsTaggedContent()
    {
        var events = new ContentPollingList(InvocationContext);
        var request = new PollingEventRequest<TagMemory>
        {
            Memory = new TagMemory { LastPollingTime = DateTime.UnixEpoch }
        };

        var result = await events.OnTagAdded(request, new TagPollingFilter());

        PrintJsonResult(result);
        Assert.IsTrue(result.FlyBird);
    }
}
