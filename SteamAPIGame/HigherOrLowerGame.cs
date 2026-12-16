// upgrade idea: when picking a game check first for the games with at least minimum gap of hours so its not too hard if the hours count are similar

namespace SteamAPI;

public static class HigherOrLower
{
    private static List<SteamGame> _games = []; // a pool of currently available games to draw from
    private static int _totalGamesCount; // a number of total games
    private static readonly Random _random = new Random(); 
    private static int _score = 0;

    public static void Initialise(List<SteamGame> games) // saves games into a private list
    {
        _games = games;
        _score = 0;
        _totalGamesCount = games.Count;
    }
    public static void Start()
    {
        if (_games == null || _games.Count == 0) return; 

        Console.Clear();
        Console.WriteLine("Higher or Lower, Steam Playtime Edition");
        Console.WriteLine("Guess if Game A has MORE or LESS hours player than game B.");
        Console.WriteLine("M/L MORE/LESS (case insensitive)");
        Console.WriteLine("Typing the game name of the most hours work aswell\n\n");

        SteamGame currentGame = PickRandomGame(); // picks the first random game

        bool isPlaying = true;

        while (isPlaying)
        {
            if (_games.Count == 0) // if none games left in the _games list
            {
                Console.Clear();
                Console.WriteLine($"congrats u went through all of the {_totalGamesCount} games. Your score is: {_score}");
                break;
            }

            SteamGame nextGame = PickRandomGame(); // picks the second random game
            while (nextGame.GameId == currentGame.GameId) // shouldn't be possible but check anyway
            {
                nextGame = PickRandomGame(); // picks another second game if Ids on the first and second games match
            }

            Console.WriteLine("-----");
            Console.WriteLine($"Score: {_score}"); 
            Console.WriteLine($"Game A: {currentGame.Name} ({currentGame.GetHours()} hours)"); // prints first game name and its hours
            Console.WriteLine($"Game B: {nextGame.Name}"); // only prints the name of the second game
            Console.WriteLine("Does Game B have MORE or LESS hours?");

            string guess = (Console.ReadLine() ?? "").Trim().ToUpper(); //trims any whitespaces and makes input uppercase

            while (guess != "M" && guess != "L" && guess != "MORE" && guess != "LESS" && guess != currentGame.Name.Trim().ToUpper() && guess != nextGame.Name.Trim().ToUpper()) // secures that the input is something the code able to work with 
            {
                Console.WriteLine("Type M or L or More or Less"); 
                guess = (Console.ReadLine() ?? "").Trim().ToUpper(); 
            }

            bool actualIsMore = nextGame.PlaytimeForever >= currentGame.PlaytimeForever; // true only if game A has more than the game B
            bool guessedCorrectly = (guess == "M" && actualIsMore) || (guess == "MORE" && actualIsMore) || (guess == nextGame.Name.Trim().ToUpper() && actualIsMore) ||
            (guess == "L" && !actualIsMore) || (guess == "LESS" && !actualIsMore) || (guess == currentGame.Name.Trim().ToUpper() && !actualIsMore); // true only if user guesses correctly

            if (guessedCorrectly) // user guessed correctly
            {
                _score++;
                if (actualIsMore) Console.WriteLine($"Correct! {nextGame.Name} has {nextGame.GetHours()} hours which is {Math.Round(nextGame.GetHours()-currentGame.GetHours(), 1)} hours more than {currentGame.Name}"); // game B has more hours
                else Console.WriteLine($"Correct! {nextGame.Name} has {nextGame.GetHours()} hours which is {Math.Round(currentGame.GetHours()-nextGame.GetHours(), 1)} less than {currentGame.Name}"); // game B has less hours
                currentGame = nextGame; // game B becomes game A and the loop continues
            }
            else // incorrecyly
            {
                if (actualIsMore) Console.WriteLine($"Wrong! {nextGame.Name} has {nextGame.GetHours()} hours which is {Math.Round(nextGame.GetHours()-currentGame.GetHours(), 1)} hours more than {currentGame.Name}"); // game B has more hours
                else Console.WriteLine($"Wrong! {nextGame.Name} has {nextGame.GetHours()} hours which is {Math.Round(currentGame.GetHours()-nextGame.GetHours(), 1)} less than {currentGame.Name}"); // game B has less hours
                Console.WriteLine($"\nGame Over. Your score: {_score}");
                isPlaying = false; // game ends here
            }

        }
    }

    private static SteamGame PickRandomGame() // pulls a random game out of the _games list
    {
        int index = _random.Next(_games.Count); // random index from 0 to _games.Count
        SteamGame game = _games[index]; // saves this game into a temporary variable before deleting it
        _games.RemoveAt(index); // removes this game from the list
        return game; // returns the picked game
    }
}