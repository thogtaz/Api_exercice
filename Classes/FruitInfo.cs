using System.Text.Json.Serialization;

namespace api_exercice.Classes;

public class FruitInfo
{
    //nom du fruit
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
    //type du fruit
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;
    //Image du fruit (URL complète)
    [JsonPropertyName("filename")]
    public string Filename { get; set; } = string.Empty;
    //Description du fruit (URL complète)
    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;
}