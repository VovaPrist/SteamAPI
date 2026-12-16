namespace SteamAPI;

static class Program
{
    static async Task Main() // https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/await
    {
        bool _shouldExit = false;
        int loopCounter = 0;
        while (!_shouldExit)
        {
            SteamApiClient.LoadApiKey();

            string? steamId = null;
            List<SteamGame>? games = null;

            while (steamId == null)
            {
                Console.Write("Enter a Steam username, SteamID64, or profile URL: ");

                string userInput = Console.ReadLine() ?? string.Empty; // if readline is null make string empty, just to avoid possible null
                while (string.IsNullOrWhiteSpace(userInput)) // while user doesn't give us any piece of information 
                {
                    if (loopCounter >= 5) // easter egg for not so bright users
                    {
                        System.Console.WriteLine("This is crazy..");
                        Console.ReadLine();
                        while(true)
                        {
                            System.Console.WriteLine("Crazy??");
                            System.Console.WriteLine("I was crazy once..");
                            System.Console.WriteLine("They locked me in a room.");
                            System.Console.WriteLine("A rubber room.");
                            System.Console.WriteLine("A rubber room with rats.");
                            System.Console.WriteLine("The rats make me crazy..");
                            Console.ReadLine();
                        }
                    }
                    Console.Write("Write a valid Steam username, SteamID64, or profile URL: "); //
                    userInput = Console.ReadLine() ?? string.Empty;
                    loopCounter++;
                }

                try
                {
                    steamId = await SteamApiClient.GetSteamIdAsync(userInput); // function that returns SteamID64 (17 digits) no matter what user turned in a username an id or url.
                    
                    if (steamId.Length == 17) // extra check
                    Console.WriteLine("Loading games..."); // if the funciton above didn't crash and has something inside this will run.
                    games = await SteamApiClient.GetUserGamesAsync(steamId); // fetch the games of the given user.
                }
                catch (HttpRequestException) // when the HTTP request fails - most likely connectivity issues
                {
                    Console.WriteLine("network error");
                    steamId = null;
                }
                catch (Exception ex) // unexpected errors
                {
                    Console.WriteLine($"errror: {ex.Message}");
                    steamId = null;
                }
            }
                if (games != null)
                {
                HigherOrLower.Initialise(games); // initialise the HILO game, feed all the games
                HigherOrLower.Start(); // start the higher or lower games
                }
                else System.Console.WriteLine("games are null");

                Console.WriteLine("wanna restart? Y/N");

                string restartInput = (Console.ReadLine() ?? string.Empty).Trim().ToUpper();
                while (restartInput != "Y" && restartInput != "N")
                {
                    Console.WriteLine("write 'Y' or 'N'");
                    restartInput = (Console.ReadLine() ?? string.Empty).Trim().ToUpper();
                }
                if (restartInput == "N") Exit("User choice");
                else continue;
                loopCounter = 0;
        }
    }
    public static void Exit(string exitReason)
    {
        System.Diagnostics.Debug.WriteLine(exitReason); // only visible when run through Run And Debug
        Environment.Exit(0);
    }
}