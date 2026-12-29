using Newtonsoft.Json;

namespace Apps.MoEngage.Models.Dtos;

public class LocalesPageDto
{
    [JsonProperty("data")]
    public List<LocaleDto> Data { get; set; } = [];

    [JsonProperty("pagination")]
    public CursorPaginationDto? Pagination { get; set; }
}
