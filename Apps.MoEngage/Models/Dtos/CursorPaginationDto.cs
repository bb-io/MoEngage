using Newtonsoft.Json;

namespace Apps.MoEngage.Models.Dtos;

public class CursorPaginationDto
{
    [JsonProperty("has_more")]
    public bool HasMore { get; set; }

    [JsonProperty("next_cursor")]
    public string? NextCursor { get; set; }
}
