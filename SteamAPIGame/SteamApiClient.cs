using System.Text.Json;

namespace SteamAPI;

static class SteamApiClient
{
    private static string _apiKey = "0";
    private const string API_KEY_PATH = "api_key.txt"; // a path to a txt file containing the api key because i dont wanna leak mine
    private static readonly HttpClient _httpClient = new(); 
    private static readonly JsonSerializerOptions _jsonOptions = new() // json options for translation between steam json naming and my own
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower // when used translates json properties of the used class from AnyCase to snake_case_lower unless its of course ovveriden
    };

    public static void LoadApiKey() // Loads api key from a api_key.txt file
    {
        _apiKey = File.Exists(API_KEY_PATH) ? File.ReadAllText(API_KEY_PATH).Trim() : "0"; // if apikey file exists save its contents
        if (_apiKey == "0") Program.Exit("API Key doesn't exist"); // exit program if it doesn't exist
    }

    public static async Task<string> GetSteamIdAsync(string input) // returns a string with users SteamID64
    {
        input = input.Trim().TrimEnd('/'); // tar bort spaces och "/" tecken i slutet
        if (input.Contains('/')) // om input har "/" tecken betyder det att det är länken till steam profil
        {
            input = input.Split('/').Last(); // "/" splittar länken i olika delar och .Last() sparar bara den sista biten/delen
        }

        if (input.Length == 17 && ulong.TryParse(input, out _)) // check if it is already a 17 digit SteamID64
        {
            return input; // return the SteamID
        }

        string url = $"https://api.steampowered.com/ISteamUser/ResolveVanityURL/v1/?key={_apiKey}&vanityurl={input}"; // otherwise if its not 17 digit number treat the input as custom url and send api request to get SteamID64

        HttpResponseMessage response = await _httpClient.GetAsync(url); // send http api request using the link above
        if (!response.IsSuccessStatusCode) // if responce code isnt success throw exeption with status code
        {
            throw new Exception($"Steam API error {response.StatusCode}");
        }

        string json = await response.Content.ReadAsStringAsync(); // save responce
        VanityResponce? result = JsonSerializer.Deserialize<VanityResponce>(json, _jsonOptions); // deserialise the responce into Json

        if (result?.Response?.Success == 1 && !string.IsNullOrEmpty(result.Response.SteamID)) // if responce is succesfull and not null or empty return it
        {
            return result.Response.SteamID;
        }

        throw new Exception("Couldn't find a steam account with that username"); // else throw and exeption
    }
    public static async Task<List<SteamGame>> GetUserGamesAsync(string steamId) // get games and played hours of a user with this steamId
    {
        string url = $"https://api.steampowered.com/IPlayerService/GetOwnedGames/v1/?key={_apiKey}&steamid={steamId}&include_appinfo=true"; // url for getting games data

        HttpResponseMessage response = await _httpClient.GetAsync(url); // send a request to fetch games

        if (!response.IsSuccessStatusCode) // if responce isnt successfull throw an exeption
        {
            throw new Exception($"Failed to fetch games: {response.StatusCode}");
        }

        string json = await response.Content.ReadAsStringAsync(); // save data from the responce
        OwnedGamesResponse? result = JsonSerializer.Deserialize<OwnedGamesResponse>(json, _jsonOptions); // deserialice responce data into json

        if (result?.Response?.Games == null) // if no games are found
        {
            throw new Exception("No games are found, might be a good idea to check if your profile is private");
        }

        List<SteamGame> playedGames = new List<SteamGame>(); // empty list that will store played games

        foreach (SteamGame game in result.Response.Games) // foreach existing game in the response
        {
            if (game.PlaytimeForever > 0) // if the playtime is greater than 0
            {
                playedGames.Add(game); // add game to the played games list
            }
        }
        if (playedGames.Count < 2) // if played games count is less than 2 throw an exeption
        {
            throw new Exception("Yo need at least 2 'PLAYED' games to start the game");
        }

        return playedGames; // return list with played games
    }
}