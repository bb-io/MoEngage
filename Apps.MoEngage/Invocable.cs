using Apps.MoEngage.Api;
using Apps.MoEngage.Constants;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Authentication;
using Blackbird.Applications.Sdk.Common.Invocation;
using Blackbird.Applications.Sdk.Utils.Extensions.Sdk;

namespace Apps.MoEngage;

public class Invocable : BaseInvocable
{
    protected AuthenticationCredentialsProvider[] Creds =>
        InvocationContext.AuthenticationCredentialsProviders.ToArray();

    protected MoEngageClient CampaignsClient { get; }

    protected MoEngageClient ContentClient { get; }

    protected MoEngageClient DataClient { get; }

    protected string UserEmail => Creds.Get(CredsNames.UserEmail).Value.Trim();

    protected string DashboardUrl => $"https://dashboard-{Creds.Get(CredsNames.DataCenter).Value}.moengage.com";

    public Invocable(InvocationContext invocationContext) : base(invocationContext)
    {
        CampaignsClient = new(Creds, CredsNames.CampaignsApiKey);
        ContentClient = new(Creds, CredsNames.ContentApiKey);
        DataClient = new(Creds, CredsNames.DataApiKey);
    }
}
