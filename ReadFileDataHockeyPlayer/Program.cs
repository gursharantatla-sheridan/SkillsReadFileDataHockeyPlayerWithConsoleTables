using ConsoleTables;

namespace ReadFileDataHockeyPlayer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // place the txt/csv file in the same folder as C# executable (bin/Debug)
            //string txtFilePath = "players.txt";
            string csvFilePath = "players.csv";

            //List<Player> players = LoadPlayersFromTxtFile(txtFilePath);
            List<Player> players = LoadPlayersFromCsvFile(csvFilePath);

            if (players.Count == 0)
            {
                Console.WriteLine("No player data found.");
                return;
            }

            int choice;
            do
            {
                ShowMenu();

                // keeps looping until the user enters a valid integer choice
                do
                {
                    Console.Write("Enter your choice: ");
                } while (!int.TryParse(Console.ReadLine(), out choice));

                switch (choice)
                {
                    case 1:
                        ShowMostGoals(players);
                        break;
                    case 2:
                        ShowMostMatches(players);
                        break;
                    case 3:
                        SortByName(players);
                        break;
                    case 4:
                        ShowAllPlayers(players);
                        break;
                    case 0:
                        Console.WriteLine("\nExiting program...");
                        break;
                    default:
                        Console.WriteLine("\nInvalid choice.");
                        break;
                }
            }
            while (choice != 0);
        }

        static List<Player> LoadPlayersFromTxtFile(string filePath)
        {
            List<Player> players = new List<Player>();

            if (!File.Exists(filePath))
                return players;

            // read each line into a string array
            string[] lines = File.ReadAllLines(filePath);

            foreach (string line in lines)
            {
                // split the line into parts using comma as the delimiter
                string[] parts = line.Split(',');

                // create a new Player object and populate its properties
                Player p = new Player();
                p.Name = parts[0];
                p.JerseyNumber = int.Parse(parts[1]);
                p.MatchesPlayed = int.Parse(parts[2]);
                p.Goals = int.Parse(parts[3]);

                // add the player to the list
                players.Add(p);
            }

            return players;
        }

        // this approach reads line‑by‑line instead of loading the entire file at once
        // good if csv file is large
        static List<Player> LoadPlayersFromCsvFile(string filePath)
        {
            List<Player> players = new List<Player>();

            using (StreamReader reader = new StreamReader(filePath))
            {
                string? line;
                bool isHeader = true;

                // read each line if it is not null
                while ((line = reader.ReadLine()) != null)
                {
                    // and skip the first line (header)
                    if (isHeader)
                    {
                        isHeader = false;
                        continue;
                    }

                    // split the line into parts using comma as the delimiter
                    string[] parts = line.Split(',');

                    // create a new Player object and populate its properties
                    Player p = new Player();
                    p.Name = parts[0];
                    p.JerseyNumber = int.Parse(parts[1]);
                    p.MatchesPlayed = int.Parse(parts[2]);
                    p.Goals = int.Parse(parts[3]);

                    // add the player to the list
                    players.Add(p);
                }
            }

            return players;
        }

        static void ShowMenu()
        {
            Console.Clear();

            Console.WriteLine("Hockey Player Stats");
            Console.WriteLine("-------------------");
            Console.WriteLine("1 - Player(s) with Most Goals");
            Console.WriteLine("2 - Player(s) with Most Matches Played");
            Console.WriteLine("3 - Sort Players by Name");
            Console.WriteLine("4 - Display All Players");
            Console.WriteLine("0 - Exit\n");
        }

        static void ShowMostGoals(List<Player> players)
        {
            // find the maximum number of goals scored by any player
            int maxGoals = players.Max(p => p.Goals);

            // find the player with the maximum number of goals
            var playersWithMaxGoals = players.Where(p => p.Goals == maxGoals).ToList();

            Console.WriteLine("\nPlayers with Most Goals:\n");

            // create a console table to display the players with most goals
            ConsoleTable table = new ConsoleTable("Name", "Jersey #", "Matches", "Goals");
            foreach (var p in playersWithMaxGoals)
            {
                table.AddRow(p.Name, p.JerseyNumber, p.MatchesPlayed, p.Goals);
            }

            table.Write(Format.MarkDown);
            
            Console.WriteLine("\n\nPress any key to continue...");
            Console.ReadKey();
        }

        static void ShowMostMatches(List<Player> players)
        {
            // find the maximum number of matches played by any player
            int maxMatches = players.Max(p => p.MatchesPlayed);

            // find the player with the maximum number of matches played
            var playersWithMaxMatches = players.Where(p => p.MatchesPlayed == maxMatches).ToList();

            Console.WriteLine("\nPlayers with Most Matches Played:\n");

            // create a console table to display the players with most matches played
            ConsoleTable table = new ConsoleTable("Name", "Jersey #", "Matches", "Goals");
            foreach (var p in playersWithMaxMatches)
            {
                table.AddRow(p.Name, p.JerseyNumber, p.MatchesPlayed, p.Goals);
            }

            table.Write(Format.MarkDown);

            Console.WriteLine("\n\nPress any key to continue...");
            Console.ReadKey();
        }

        static void SortByName(List<Player> players)
        {
            // sort the players by name using LINQ
            var sortedPlayers = players.OrderBy(p => p.Name).ToList();

            Console.WriteLine("\nPlayers Sorted by Name:\n");

            // create a console table to display the players sorted by name
            ConsoleTable table = new ConsoleTable("Name", "Jersey #", "Matches", "Goals");
            foreach (var p in sortedPlayers)
            {
                table.AddRow(p.Name, p.JerseyNumber, p.MatchesPlayed, p.Goals);
            }

            table.Write(Format.MarkDown);

            Console.WriteLine("\n\nPress any key to continue...");
            Console.ReadKey();
        }

        static void ShowAllPlayers(List<Player> players)
        {
            Console.WriteLine("\nAll Players:\n");

            // create a console table to display all the players
            ConsoleTable table = new ConsoleTable("Name", "Jersey #", "Matches", "Goals");
            foreach (var p in players)
            {
                table.AddRow(p.Name, p.JerseyNumber, p.MatchesPlayed, p.Goals);
            }

            table.Write(Format.MarkDown);

            Console.WriteLine("\n\nPress any key to continue...");
            Console.ReadKey();
        }
    }
}
