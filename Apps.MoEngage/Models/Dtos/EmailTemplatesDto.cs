using Newtonsoft.Json;

namespace Apps.MoEngage.Models.Dtos;

public class EmailTemplatesDto
{
    [JsonProperty("templates")]
    public List<EmailTemplateDto> Templates { get; set; } = [];
}
