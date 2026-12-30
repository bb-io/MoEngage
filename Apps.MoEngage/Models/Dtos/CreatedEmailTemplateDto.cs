using Newtonsoft.Json;

namespace Apps.MoEngage.Models.Dtos;

public class CreatedEmailTemplateDto
{
    [JsonProperty("id")]
    public string Id { get; set; } = string.Empty;
}
