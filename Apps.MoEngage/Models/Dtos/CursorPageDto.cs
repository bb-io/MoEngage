using Newtonsoft.Json;

namespace Apps.MoEngage.Models.Dtos;

public class CursorPageDto<T>
{
    [JsonProperty("data")]
    public List<T> Data { get; set; } = [];

    [JsonProperty("pagination")]
    public CursorPaginationDto? Pagination { get; set; }
}
