using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace EntityFrameworkDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SqliteConnection connection = new("Filename=:memory:");
            connection.Open();
            DbContextOptions contextOptions = new DbContextOptionsBuilder<VideoGameContext>().UseSqlite(connection).Options;
            VideoGameContext context = new VideoGameContext(contextOptions);

            if (context.Database.EnsureCreated()) {
                Console.WriteLine("Adding Main Mario games in order by release date...\n");
                AddMarioGames(context);

                Console.WriteLine("Querying all games:");
                PrintGamesList(context.VideoGames.ToList());

                Console.WriteLine("\nQuerying all games with \"New\" in the title:");
                PrintGamesList(context.VideoGames.Where(g => g.Title.Contains("New")).ToList());
                
                Console.WriteLine("\nQuerying all games with \"Bros.\" in the title:");
                PrintGamesList(context.VideoGames.Where(g => g.Title.Contains("Bros.")).ToList());

                Console.WriteLine("\nQuerying all games in alphabetical order by title:");
                PrintGamesList(context.VideoGames.OrderBy(g => g.Title).ToList());

                Console.WriteLine("\nCounting how many games each console has:");
                List<ConsoleCount> consoleCount = context.VideoGames.GroupBy(g => g.Console).Select(c => new ConsoleCount() { Name = c.Key, Count = c.Count() }).ToList();
                PrintConsoleCountList(consoleCount);
            }

            connection.Close();
            connection.Dispose();
        }

        // Adds all main Super Mario games in order by release date.
        private static void AddMarioGames(VideoGameContext context) {
            context.AddRange(
                new VideoGame() { Id = 1, Title = "Super Mario Bros.", Console = "NES", ReleaseYear = 1985},
                new VideoGame() { Id = 2, Title = "Super Mario Bros. 2", Console = "NES", ReleaseYear = 1988 },
                new VideoGame() { Id = 3, Title = "Super Mario Bros. 3", Console = "NES", ReleaseYear = 1988 },
                new VideoGame() { Id = 4, Title = "Super Mario World", Console = "SNES", ReleaseYear = 1990 },
                new VideoGame() { Id = 5, Title = "Super Mario World 2", Console = "SNES", ReleaseYear = 1995 },
                new VideoGame() { Id = 6, Title = "Super Mario 64", Console = "N64", ReleaseYear = 1996 },
                new VideoGame() { Id = 7, Title = "Super Mario Sunshine", Console = "NGC", ReleaseYear = 2002 },
                new VideoGame() { Id = 8, Title = "New Super Mario Bros.", Console = "DS", ReleaseYear = 2006 },
                new VideoGame() { Id = 9, Title = "Super Mario Galaxy", Console = "Wii", ReleaseYear = 2007 },
                new VideoGame() { Id = 10, Title = "New Super Mario Bros. Wii", Console = "Wii", ReleaseYear = 2009 },
                new VideoGame() { Id = 11, Title = "Super Mario Galaxy 2", Console = "Wii", ReleaseYear = 2010 },
                new VideoGame() { Id = 12, Title = "Super Mario 3D Land", Console = "3DS", ReleaseYear = 2011 },
                new VideoGame() { Id = 13, Title = "New Super Mario Bros. 2", Console = "3DS", ReleaseYear = 2012 },
                new VideoGame() { Id = 14, Title = "New Super Mario Bros. U", Console = "Wii U", ReleaseYear = 2012 },
                new VideoGame() { Id = 15, Title = "Super Mario 3D World", Console = "Wii U", ReleaseYear = 2013 },
                new VideoGame() { Id = 16, Title = "Super Mario Maker", Console = "Wii U", ReleaseYear = 2015 },
                new VideoGame() { Id = 17, Title = "Super Mario Odyssey", Console = "Switch", ReleaseYear = 2017 },
                new VideoGame() { Id = 18, Title = "Super Mario Maker 2", Console = "Switch", ReleaseYear = 2019 },
                new VideoGame() { Id = 19, Title = "Super Mario Bros. Wonder", Console = "Switch", ReleaseYear = 2023 }
                );
            context.SaveChanges();
        }

        private class ConsoleCount {
            public string Name { get; set; }
            public int Count { get; set; }

            public override string ToString() {
                return "{ " + string.Format("Name: {0,-6} | Count: {1,-1}", Name, Count) + " }";
            }
        }

        private static void PrintGamesList(List<VideoGame> list) {
            foreach (VideoGame game in list)
                Console.WriteLine(game.ToString());
        }

        private static void PrintConsoleCountList(List<ConsoleCount> list) {
            foreach (ConsoleCount count in list)
                Console.WriteLine(count.ToString());
        }
    }
}