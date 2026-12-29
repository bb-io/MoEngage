using Newtonsoft.Json;

namespace Apps.MoEngage.Models.Dtos;

public class EmailTemplateAttachmentDto
{
    [JsonProperty("url")]
    public string? Url { get; set; }
}
