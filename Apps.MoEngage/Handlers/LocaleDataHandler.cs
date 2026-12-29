using Apps.MoEngage.Constants;
using Apps.MoEngage.Models.Dtos;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Invocation;
using RestSharp;

namespace Apps.MoEngage.Handlers;

public class LocaleDataHandler(InvocationContext invocationContext)
    : Invocable(invocationContext), IAsyncDataSourceItemHandler
{
    private const int PageSize = 20;

    public async Task<IEnumerable<DataSourceItem>> GetDataAsync(DataSourceContext context, CancellationToken cancellationToken)
    {
        var locales = await GetLocales();

        return locales
            .Select(x => x.Name)
            .Prepend(SystemInfo.DefaultLocale)
            .Distinct()
            .Where(x => x.Contains(context.SearchString ?? string.Empty, StringComparison.OrdinalIgnoreCase))
            .Select(x => new DataSourceItem(x, x));
    }

    private async Task<List<LocaleDto>> GetLocales()
    {
        var locales = new List<LocaleDto>();
        string? cursor = null;

        do
        {
            var request = new RestRequest("v5/locales").AddQueryParameter("limit", PageSize);
            if (cursor is not null)
                request.AddQueryParameter("cursor", cursor);

            var page = await ContentClient.ExecuteWithErrorHandling<LocalesPageDto>(request);
            locales.AddRange(page.Data);
            cursor = page.Pagination?.HasMore == true ? page.Pagination.NextCursor : null;
        } while (!string.IsNullOrEmpty(cursor));

        return locales;
    }
}
