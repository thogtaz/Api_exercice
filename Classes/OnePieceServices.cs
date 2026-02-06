using System.Net;
using System.Text.Json;

namespace api_exercice.Classes;

public class OnePieceServices
{
    private static readonly HttpClient _http = new HttpClient();

    public async Task<OnePieceResponse> GetOnePieceCharacterAsync(string characterName)
    {
        if (string.IsNullOrWhiteSpace(characterName))
            throw new ArgumentException("Vous devez entrer un nom !");

        string url = $"https://api.api-onepiece.com/v2/characters/fr/search?name={characterName}";

        var response = await _http.GetAsync(url);

        if (response.StatusCode == HttpStatusCode.NotFound)
            throw new Exception("Personnage non trouvé. (404)");

        response.EnsureSuccessStatusCode();

        string json = await response.Content.ReadAsStringAsync();

        var dataArray = JsonSerializer.Deserialize<List<OnePieceResponse>>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        if (dataArray == null || dataArray.Count == 0)
            throw new Exception($"Aucun personnage trouvé avec le nom '{characterName}'.");

        return dataArray[0];
    }
}