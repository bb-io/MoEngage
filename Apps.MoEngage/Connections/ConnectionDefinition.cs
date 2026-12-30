using Apps.MoEngage.Constants;
using Blackbird.Applications.Sdk.Common.Authentication;
using Blackbird.Applications.Sdk.Common.Connections;

namespace Apps.MoEngage.Connections;

public class ConnectionDefinition : IConnectionDefinition
{
    public IEnumerable<ConnectionPropertyGroup> ConnectionPropertyGroups => new List<ConnectionPropertyGroup>
    {
        new()
        {
            Name = "API keys",
            AuthenticationType = ConnectionAuthenticationType.Undefined,
            ConnectionProperties = new List<ConnectionProperty>
            {
                new(CredsNames.DataCenter)
                {
                    DisplayName = "Data center",
                    Description = "The number in your dashboard address. For https://dashboard-01.moengage.com it is 01.",
                    DataItems =
                    [
                        new("01", "DC-01"),
                        new("02", "DC-02"),
                        new("03", "DC-03"),
                        new("04", "DC-04"),
                        new("05", "DC-05"),
                        new("06", "DC-06"),
                        new("101", "DC-101")
                    ]
                },
                new(CredsNames.WorkspaceId)
                {
                    DisplayName = "Workspace ID",
                    Description = "Found under Settings > Account > API keys."
                },
                new(CredsNames.CampaignsApiKey)
                {
                    DisplayName = ApiKeyLabels.Campaigns,
                    Description = "A key made with 'Create new key' that can read and manage campaigns.",
                    Sensitive = true
                },
                new(CredsNames.ContentApiKey)
                {
                    DisplayName = ApiKeyLabels.Content,
                    Description = "The 'Campaign report/Business events/Custom templates/Catalog API/Inform Report' key. Used for locales and content blocks.",
                    Sensitive = true
                },
                new(CredsNames.DataApiKey)
                {
                    DisplayName = ApiKeyLabels.Data,
                    Description = "The 'Data' key. Used for email templates.",
                    Sensitive = true
                },
                new(CredsNames.UserEmail)
                {
                    DisplayName = "User email",
                    Description = "Shown in MoEngage as the author of everything created or updated through this connection."
                }
            }
        }
    };

    public IEnumerable<AuthenticationCredentialsProvider> CreateAuthorizationCredentialsProviders(
        Dictionary<string, string> values) =>
        values.Select(x => new AuthenticationCredentialsProvider(x.Key, x.Value)).ToList();
}
