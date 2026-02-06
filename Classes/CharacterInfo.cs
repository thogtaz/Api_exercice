using System.Text.Json.Serialization;

namespace api_exercice.Classes;  

public class CharacterInfo
{
    //age du personnage
    [JsonPropertyName("age")]
    public string Age { get; set; }
    //Taille du personnage
    [JsonPropertyName("size")]
    public string Size { get; set; }
    //Prime du personnage
    [JsonPropertyName("bounty")]
    public string Bounty { get; set; }
    //Poste du personnage
    [JsonPropertyName("job")]
    public string Job { get; set; }
    //Personnage vivant ou mort
    [JsonPropertyName("status")]
    public string Status { get; set; }
}