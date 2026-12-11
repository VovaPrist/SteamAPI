namespace SteamAPI;

static class SteamApiClient
{
    private static string API_KEY;
    private const string API_KEY_PATH = "api_key.txt"; //a path to a txt file containing the api key because i dont wanna leak mine

    public static void LoadApiKey()
    {
        API_KEY = File.Exists(API_KEY_PATH) ? File.ReadAllText(API_KEY_PATH) : "0";
        Console.WriteLine(API_KEY);
        Console.Read();
    }
}