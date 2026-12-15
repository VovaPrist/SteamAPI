using System.Text.Json.Serialization;

namespace SteamAPI;

// turn username into steamid modules
public class VanityResponce
{
    public VanityData? Response {get; set;}
}

public class VanityData
{
    [JsonPropertyName("steamid")]
    public string? SteamID {get; set;}
    public int Success {get; set;}
}

// get owned games

public class OwnedGamesResponse
{
    public GamesData? Response {get; set;}
}

public class GamesData
{
    public int GameCount {get; set;}
    public List<SteamGame>? Games {get;set;}
}

public class SteamGame
{
    [JsonPropertyName("appid")]
    public int GameId {get;set;}
    public string Name {get;set;} = "Unknown";
    public int PlaytimeForever {get;set;}
    public double GetHours()
    {
        return Math.Round(PlaytimeForever / 60.0, 1);
    }
}