using System.Text.Json.Serialization;

namespace api_exercice.Classes;

public class OnePieceResponse
{
    // Propriétés correspondant à la structure JSON de l'API

    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("size")]
    public string Size { get; set; } = string.Empty;

    [JsonPropertyName("age")]
    public string Age { get; set; } = string.Empty;

    [JsonPropertyName("bounty")]
    public string Bounty { get; set; } = string.Empty;

    [JsonPropertyName("job")]
    public string Job { get; set; } = string.Empty;

    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;

    [JsonPropertyName("fruit")]
    public FruitInfo? Fruit { get; set; }

    [JsonPropertyName("crew")]
    public CrewInfo? Crew { get; set; }
}