using System.Net;
using Apps.MoEngage.Api;
using Apps.MoEngage.Constants;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Authentication;
using Blackbird.Applications.Sdk.Common.Connections;
using Blackbird.Applications.Sdk.Common.Invocation;
using Blackbird.Applications.Sdk.Utils.Extensions.Http;
using RestSharp;

namespace Apps.MoEngage.Connections;

public class ConnectionValidator(InvocationContext invocationContext)
    : BaseInvocable(invocationContext), IConnectionValidator
{
    public async ValueTask<ConnectionValidationResponse> ValidateConnection(
        IEnumerable<AuthenticationCredentialsProvider> authenticationCredentialsProviders,
        CancellationToken cancellationToken)
    {
        try
        {
            var creds = authenticationCredentialsProviders.ToArray();

            var rejectedKeys = (await Task.WhenAll(
                    GetRejectedKey(creds, CredsNames.CampaignsApiKey, CreateCampaignsRequest()),
                    GetRejectedKey(creds, CredsNames.ContentApiKey, new RestRequest("v5/locales?limit=1")),
                    GetRejectedKey(creds, CredsNames.DataApiKey, new RestRequest("v2/email-templates?page=1"))))
                .OfType<string>()
                .ToList();

            return new()
            {
                IsValid = rejectedKeys.Count == 0,
                Message = rejectedKeys.Count == 0
                    ? "Success"
                    : $"MoEngage did not accept: {string.Join(", ", rejectedKeys)}. Check the data center, the workspace ID and these keys."
            };
        }
        catch (Exception ex)
        {
            InvocationContext.Logger?.LogError($"[MoEngageConnectionValidator] Connection validation failed: {ex.Message}", []);

            return new()
            {
                IsValid = false,
                Message = ex.Message
            };
        }
    }

    private static async Task<string?> GetRejectedKey(
        AuthenticationCredentialsProvider[] creds, string apiKeyName, RestRequest request)
    {
        var response = await new MoEngageClient(creds, apiKeyName).ExecuteAsync(request);

        return response.StatusCode == HttpStatusCode.Unauthorized
            ? ApiKeyLabels.Get(apiKeyName)
            : null;
    }

    private static RestRequest CreateCampaignsRequest() =>
        new RestRequest("v5/campaigns/search", Method.Post)
            .WithJsonBody(new
            {
                request_id = Guid.NewGuid().ToString(),
                limit = 1,
                page = 1
            });
}
