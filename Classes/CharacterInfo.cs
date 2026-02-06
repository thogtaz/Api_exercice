using System.Text.Json.Serialization;

namespace api_exerice.Classes;

public class CharacterInfo
{
    [JsonPropertyName("age")]
    public string Age { get; set; }


    [JsonPropertyName("size")]
    public string Size { get; set; }


    [JsonPropertyName("bounty")]
    public string Bounty { get; set; }


    [JsonPropertyName("job")]
    public string Job { get; set; }


    [JsonPropertyName("status")]
    public string Status { get; set; }
}
