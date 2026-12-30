namespace Apps.MoEngage.Models.Polling;

public class TagMemory
{
    public DateTime LastPollingTime { get; set; }

    public Dictionary<string, List<string>> TagsByContent { get; set; } = [];
}
