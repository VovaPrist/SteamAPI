using System.Text.Json.Serialization;

namespace SteamAPI;

// turn username into steamid modules
public class VanityResponce // this class is the outer wrapper because ResolveVanityURL returns something like {"response": {"steamid": "17 digits", "success": 1}} nullable just in case
{
    public VanityData? Response {get; set;}
}

public class VanityData // the data inside the VanityResponce
{
    [JsonPropertyName("steamid")] // ovverides snake lower case json policy used in SteamApiClient so it doesn't become steam_id
    public string? SteamID {get; set;} // stores 17 digit steam id number, null in case fetch fails
    public int Success {get; set;} // 1 when responce is successful, 42 when no id were found
}

// get owned games

public class OwnedGamesResponse // outer wrapper just like the VanityResponce but this one holds games and its data
{
    public GamesData? Response {get; set;} // stores the response object with the list of the game
}

public class GamesData
{
    public List<SteamGame>? Games {get;set;} // list of individual games, each game has SteamGame class properties
}

public class SteamGame
{
    [JsonPropertyName("appid")] // steam uses appid, i wanna call it gameid for convenience
    public int GameId {get;set;}
    public string Name {get;set;} = "Unknown";
    public int PlaytimeForever {get;set;} // total playtime on this game in minutes
    public double GetHours() // turns minutes to hours
    {
        return Math.Round(PlaytimeForever / 60.0, 1);
    }
}