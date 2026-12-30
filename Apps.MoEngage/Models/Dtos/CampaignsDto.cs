using Newtonsoft.Json;

namespace Apps.MoEngage.Models.Dtos;

public class CampaignsDto
{
    [JsonProperty("campaigns")]
    public List<CampaignDto> Campaigns { get; set; } = [];
}
