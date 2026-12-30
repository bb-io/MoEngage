using Newtonsoft.Json;

namespace Apps.MoEngage.Models.Dtos;

public class ContentBlockDto
{
    [JsonProperty("id")]
    public string Id { get; set; } = string.Empty;

    [JsonProperty("name")]
    public string Name { get; set; } = string.Empty;

    [JsonProperty("label")]
    public string? Label { get; set; }

    [JsonProperty("description")]
    public string? Description { get; set; }

    [JsonProperty("content_type")]
    public string ContentType { get; set; } = string.Empty;

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("raw_content")]
    public string? RawContent { get; set; }

    [JsonProperty("tag_ids")]
    public List<string>? TagIds { get; set; }

    [JsonProperty("team_ids")]
    public List<string>? TeamIds { get; set; }

    [JsonProperty("created_at")]
    public DateTime? CreatedAt { get; set; }

    [JsonProperty("updated_at")]
    public DateTime? UpdatedAt { get; set; }

    [JsonProperty("updated_by")]
    public string? UpdatedBy { get; set; }
}
