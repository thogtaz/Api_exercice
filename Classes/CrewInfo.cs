using System.Text.Json.Serialization;

public class CrewInfo
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}