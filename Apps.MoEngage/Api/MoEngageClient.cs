using System.Net;
using System.Text;
using Apps.MoEngage.Constants;
using Apps.MoEngage.Models.Dtos;
using Blackbird.Applications.Sdk.Common.Authentication;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Blackbird.Applications.Sdk.Utils.Extensions.Sdk;
using Blackbird.Applications.Sdk.Utils.RestSharp;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Polly;
using Polly.Retry;
using RestSharp;

namespace Apps.MoEngage.Api;

public class MoEngageClient : BlackBirdRestClient
{
    private const int MaxErrorMessageLength = 300;
    private const int MaxRetries = 5;
    private const int MaxRetryDelaySeconds = 60;

    private static readonly string[] ErrorMessagePaths =
    [
        "error.message",
        "message",
        "data.description",
        "description",
        "data.title",
        "title"
    ];

    private static readonly AsyncRetryPolicy<RestResponse> RateLimitPolicy = Policy
        .HandleResult<RestResponse>(x => x.StatusCode == HttpStatusCode.TooManyRequests)
        .WaitAndRetryAsync(
            MaxRetries,
            (attempt, result, _) => GetRetryDelay(attempt, result.Result),
            (_, _, _, _) => Task.CompletedTask);

    private readonly string _apiKeyName;

    protected override JsonSerializerSettings JsonSettings => new()
    {
        DateParseHandling = DateParseHandling.None,
        DateTimeZoneHandling = DateTimeZoneHandling.Utc
    };

    public MoEngageClient(IEnumerable<AuthenticationCredentialsProvider> creds, string apiKeyName)
        : base(new RestClientOptions
        {
            BaseUrl = new Uri($"https://api-{creds.Get(CredsNames.DataCenter).Value}.moengage.com"),
            Timeout = TimeSpan.FromSeconds(180)
        })
    {
        _apiKeyName = apiKeyName;

        var workspaceId = creds.Get(CredsNames.WorkspaceId).Value.Trim();
        var apiKey = creds.Get(apiKeyName).Value.Trim();
        var token = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{workspaceId}:{apiKey}"));

        this.AddDefaultHeader("Authorization", $"Basic {token}");
        this.AddDefaultHeader("MOE-APPKEY", workspaceId);
    }

    public override async Task<RestResponse> ExecuteWithErrorHandling(RestRequest request)
    {
        var response = await RateLimitPolicy.ExecuteAsync(() => ExecuteAsync(request));

        if (!response.IsSuccessStatusCode)
            throw ConfigureErrorException(response);

        return response;
    }

    public async Task<List<T>> Paginate<TPage, T>(
        Func<int, RestRequest> createPageRequest,
        Func<TPage, IEnumerable<T>> getPageItems,
        int pageSize,
        int? maximumItems = null)
    {
        var items = new List<T>();

        for (var page = 1; ; page++)
        {
            var response = await ExecuteWithErrorHandling<TPage>(createPageRequest(page));
            var pageItems = getPageItems(response).ToList();
            items.AddRange(pageItems);

            if (pageItems.Count < pageSize || items.Count >= maximumItems)
                return items;
        }
    }

    public async Task<List<T>> PaginateWithCursor<T>(RestRequest request)
    {
        var items = new List<T>();
        CursorPaginationDto? pagination;

        do
        {
            var page = await ExecuteWithErrorHandling<CursorPageDto<T>>(request);
            items.AddRange(page.Data);
            pagination = page.Pagination;

            if (!string.IsNullOrEmpty(pagination?.NextCursor))
                request.AddOrUpdateParameter("cursor", pagination.NextCursor, ParameterType.QueryString);
        } while (pagination?.HasMore == true && !string.IsNullOrEmpty(pagination.NextCursor));

        return items;
    }

    protected override Exception ConfigureErrorException(RestResponse response)
    {
        var message = GetErrorMessage(response);

        return response.StatusCode switch
        {
            HttpStatusCode.Unauthorized => new PluginMisconfigurationException(
                $"MoEngage did not accept the '{ApiKeyLabels.Get(_apiKeyName)}' from your connection: {message}"),
            HttpStatusCode.BadRequest
                or HttpStatusCode.Forbidden
                or HttpStatusCode.NotFound
                or HttpStatusCode.Conflict
                or HttpStatusCode.UnprocessableEntity => new PluginMisconfigurationException(message),
            _ => new PluginApplicationException($"MoEngage request failed: {message}")
        };
    }

    private static TimeSpan GetRetryDelay(int attempt, RestResponse response)
    {
        var retryAfter = response.Headers?
            .FirstOrDefault(x => string.Equals(x.Name, "Retry-After", StringComparison.OrdinalIgnoreCase))?
            .Value?
            .ToString();

        var seconds = int.TryParse(retryAfter, out var requestedSeconds) && requestedSeconds > 0
            ? requestedSeconds
            : Math.Pow(2, attempt);

        return TimeSpan.FromSeconds(Math.Min(seconds, MaxRetryDelaySeconds));
    }

    private static string GetErrorMessage(RestResponse response)
    {
        if (string.IsNullOrWhiteSpace(response.Content))
            return response.ErrorMessage ?? $"the request failed with status code {(int)response.StatusCode}.";

        var message = ReadErrorMessage(response.Content) ?? response.Content;

        return message.Length > MaxErrorMessageLength
            ? message[..MaxErrorMessageLength] + "..."
            : message;
    }

    private static string? ReadErrorMessage(string content)
    {
        try
        {
            var error = JObject.Parse(content);
            var message = ErrorMessagePaths
                .Select(path => error.SelectToken(path)?.ToString())
                .FirstOrDefault(x => !string.IsNullOrWhiteSpace(x));

            var details = error.SelectTokens("error.details[*]")
                .OfType<JObject>()
                .Where(x => x["message"]?.ToString() != message)
                .Select(x => $"{x["target"]} {x["message"]}".Trim())
                .Where(x => x.Length > 0);

            var parts = new[] { message }
                .Concat(details)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .ToList();

            return parts.Count == 0 ? null : string.Join("; ", parts);
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
