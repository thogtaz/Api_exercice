using System.Text.Json.Serialization;

namespace api_exercice.Classes;

public class CrewInfo
{
    //Nom de l'équipage
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}