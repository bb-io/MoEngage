using Newtonsoft.Json;

namespace Apps.MoEngage.Models.Dtos;

public class EmailTemplateDto
{
    [JsonProperty("template_id")]
    public string Id { get; set; } = string.Empty;

    [JsonProperty("template_name")]
    public string Name { get; set; } = string.Empty;

    [JsonProperty("is_archived")]
    public bool IsArchived { get; set; }

    [JsonProperty("editor")]
    public string? Editor { get; set; }

    [JsonProperty("subject")]
    public string? Subject { get; set; }

    [JsonProperty("sender_name")]
    public string? SenderName { get; set; }

    [JsonProperty("template_content")]
    public string? Content { get; set; }

    [JsonProperty("attachments")]
    public List<EmailTemplateAttachmentDto>? Attachments { get; set; }

    [JsonProperty("source")]
    public string? Source { get; set; }

    [JsonProperty("created_date")]
    public DateTime? CreatedAt { get; set; }

    [JsonProperty("updated_at")]
    public DateTime? UpdatedAt { get; set; }

    [JsonProperty("updated_by")]
    public string? UpdatedBy { get; set; }
}
