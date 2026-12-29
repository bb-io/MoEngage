using Newtonsoft.Json;

namespace Apps.MoEngage.Models.Dtos;

public class DataDto<T>
{
    [JsonProperty("data")]
    public T Data { get; set; } = default!;
}
