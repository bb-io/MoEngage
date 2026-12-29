using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Apps.MoEngage.Models.Dtos;

public class CampaignDto
{
    [JsonProperty("id")]
    public string? CampaignId { get; set; }

    [JsonProperty("campaign_id")]
    public string? SearchCampaignId { get; set; }

    [JsonProperty("status")]
    public string? OriginalStatus { get; set; }

    [JsonProperty("channel")]
    public string Channel { get; set; } = string.Empty;

    [JsonProperty("campaign_delivery_type")]
    public string DeliveryType { get; set; } = string.Empty;

    [JsonProperty("updated_by")]
    public string? UpdatedBy { get; set; }

    [JsonProperty("created_at")]
    public DateTime? CreatedAt { get; set; }

    [JsonProperty("updated_at")]
    public DateTime? UpdatedAt { get; set; }

    [JsonProperty("basic_details")]
    public JObject? BasicDetails { get; set; }

    [JsonProperty("campaign_content")]
    public JObject? CampaignContent { get; set; }

    [JsonIgnore]
    public string Id => CampaignId ?? SearchCampaignId ?? string.Empty;

    [JsonIgnore]
    public string? Status => OriginalStatus?.ToUpperInvariant();

    [JsonIgnore]
    public string Name => BasicDetails?["name"]?.ToString() ?? string.Empty;

    [JsonIgnore]
    public List<string> Tags => BasicDetails?["tags"] is JArray tags
        ? tags.Select(x => x.ToString()).ToList()
        : [];
}
