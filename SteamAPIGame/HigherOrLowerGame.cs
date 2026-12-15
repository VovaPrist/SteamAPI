

namespace SteamAPI;

public static class HigherOrLower
{
    private static List<SteamGame>? _games;
    private static readonly Random _random = new Random();
    private static HashSet<int> _usedGameIds = new();
    private static int _score = 0;

    public static void Initialise(List<SteamGame> games)
    {
        _games = games;
        _usedGameIds.Clear();
        _score = 0;
    }
    public static void Start()
    {
        if (_games == null) return;
        Console.Clear();
        Console.WriteLine("Higher or Lower, Steam Playtime Edition");
        Console.WriteLine("Guess if Game A has MORE or LESS hours player than game B.\n");
        SteamGame currentGame = PickRandomGame(_games);

        bool isPlaying = true;

        while (isPlaying)
        {
            if (_usedGameIds.Count >= _games.Count)
            {
                Console.WriteLine($"\nIncredible! You went through all {_games.Count} games! Final score: {_score}");
                break;
            }

            SteamGame nextGame = PickRandomGame(_games);
            while (nextGame.GameId == currentGame.GameId)
            {
                nextGame = PickRandomGame(_games);
            }

            Console.WriteLine("-----");
            Console.WriteLine($"Score: {_score}");
            Console.WriteLine($"Game A: {currentGame.Name} ({currentGame.GetHours()} hours)");
            Console.WriteLine($"Game B: {nextGame.Name}");
            Console.WriteLine("Does Game B have MORE or LESS hours?");

            string guess = (Console.ReadLine() ?? "").Trim().ToUpper();

            while (guess != "M" && guess != "L" && guess != "MORE" && guess != "LESS" && guess != currentGame.Name.Trim().ToUpper() && guess != nextGame.Name.Trim().ToUpper())
            {
                Console.WriteLine("Type M or L or More or Less");
                guess = (Console.ReadLine() ?? "").Trim().ToUpper();
            }

            bool actualIsMore = nextGame.PlaytimeForever >= currentGame.PlaytimeForever;
            bool guessedCorrectly = (guess == "M" && actualIsMore) || (guess == "MORE" && actualIsMore) || (guess == nextGame.Name.Trim().ToUpper() && actualIsMore) ||
            (guess == "L" && !actualIsMore) || (guess == "LESS" && !actualIsMore) || (guess == currentGame.Name.Trim().ToUpper() && !actualIsMore);

            if (guessedCorrectly)
            {
                _score++;
                if (actualIsMore) Console.WriteLine($"Correct! {nextGame.Name} has {nextGame.GetHours()} hours which is {Math.Round(nextGame.GetHours()-currentGame.GetHours(), 1)} hours more than {currentGame.Name}");
                else Console.WriteLine($"Correct! {nextGame.Name} has {nextGame.GetHours()} hours which is {Math.Round(currentGame.GetHours()-nextGame.GetHours(), 1)} less than {currentGame.Name}");
                currentGame = nextGame;
            }
            else
            {
                if (actualIsMore) Console.WriteLine($"Wrong! {nextGame.Name} has {nextGame.GetHours()} hours which is {Math.Round(nextGame.GetHours()-currentGame.GetHours(), 1)} hours more than {currentGame.Name}");
                else Console.WriteLine($"Wrong! {nextGame.Name} has {nextGame.GetHours()} hours which is {Math.Round(currentGame.GetHours()-nextGame.GetHours(), 1)} less than {currentGame.Name}");
                Console.WriteLine($"\nGame Over. Your score: {_score}");
                isPlaying = false;
            }

        }
    }

    private static SteamGame PickRandomGame(List<SteamGame> games)
    {
        // Only pick from games whose ID is not in _usedGameIds
        List<SteamGame> availableGames = games
            .Where(g => !_usedGameIds.Contains(g.GameId))
            .ToList();

        int index = _random.Next(availableGames.Count);
        SteamGame chosen = availableGames[index];

        _usedGameIds.Add(chosen.GameId); // Mark this game as used
        return chosen;
    }
}