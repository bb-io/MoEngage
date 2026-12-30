using Apps.MoEngage.Constants;
using Apps.MoEngage.Models.Requests;
using Blackbird.Applications.Sdk.Common.Exceptions;

namespace Apps.MoEngage.Utils;

public static class ContentFilter
{
    public static bool Matches(BaseSearchRequest filter, string name, DateTime? createdAt) =>
        (string.IsNullOrWhiteSpace(filter.NameContains)
         || name.Contains(filter.NameContains, StringComparison.OrdinalIgnoreCase))
        && (filter.CreatedAfter is null || createdAt >= filter.CreatedAfter)
        && (filter.CreatedBefore is null || createdAt <= filter.CreatedBefore);

    public static List<string> GetStatuses(
        IEnumerable<string>? requested, IEnumerable<string> all, bool? excludeDrafts)
    {
        var statuses = (requested?.Any() == true ? requested : all)
            .Where(x => excludeDrafts != true || x != ContentStatuses.Draft)
            .ToList();

        return statuses.Count > 0
            ? statuses
            : throw new PluginMisconfigurationException(
                "Only drafts are selected in 'Statuses' while 'Exclude drafts' is on. Please change one of them.");
    }
}
