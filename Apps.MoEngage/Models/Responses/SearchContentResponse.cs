using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.SDK.Blueprints.Interfaces.CMS;

namespace Apps.MoEngage.Models.Responses;

public class SearchContentResponse(List<ContentItemResponse> items) : ISearchContentOutput<ContentItemResponse>
{
    [Display("Content")]
    public IEnumerable<ContentItemResponse> Items { get; } = items;

    [Display("Total count")]
    public int TotalCount { get; } = items.Count;
}
