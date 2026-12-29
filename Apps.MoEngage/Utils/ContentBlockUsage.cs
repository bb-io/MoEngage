using Apps.MoEngage.Models.Dtos;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.MoEngage.Utils;

public static class ContentBlockUsage
{
    private const int MaxListedBlocks = 3;

    public static IEnumerable<DataSourceItem> CreateItems(
        IEnumerable<ContentBlockDto> blocks, Func<ContentBlockDto, List<string>?> getIds, string? searchString) =>
        blocks
            .SelectMany(block => (getIds(block) ?? []).Select(id => (Id: id, block.Name)))
            .GroupBy(x => x.Id, x => x.Name)
            .Select(x => new DataSourceItem(x.Key, $"{x.Key} (used by {string.Join(", ", x.Take(MaxListedBlocks))})"))
            .Where(x => x.DisplayName.Contains(searchString ?? string.Empty, StringComparison.OrdinalIgnoreCase));
}
