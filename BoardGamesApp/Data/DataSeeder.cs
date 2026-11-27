using System.Text.Json;
using BoardGamesApp.Models;

namespace BoardGamesApp.Data
{
    public static class DataSeeder
    {
        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            WriteIndented = true
        };

        private static List<Publisher> GetInitialPublishers()
        {
            return new List<Publisher>
            {
                new Publisher
                {
                    Id = 1,
                    Name = "FryxGames",
                    Country = "Szwecja",
                    FoundedYear = 2011,
                    Website = "https://www.fryxgames.se",
                    Description = "Rodzinne wydawnictwo znane przede wszystkim z serii Terraformacja Marsa."
                },
                new Publisher
                {
                    Id = 2,
                    Name = "Feuerland Spiele",
                    Country = "Niemcy",
                    FoundedYear = 2012,
                    Website = "https://www.feuerland-spiele.de",
                    Description = "Wydawca ciężkich gier euro o głębokiej strategii i asymetrycznych frakcjach."
                },
                new Publisher
                {
                    Id = 3,
                    Name = "Dire Wolf",
                    Country = "USA",
                    FoundedYear = 2010,
                    Website = "https://www.direwolfdigital.com",
                    Description = "Studio tworzące hybrydowe gry planszowe z mechaniką budowania talii."
                },
                new Publisher
                {
                    Id = 4,
                    Name = "Rio Grande Games",
                    Country = "USA",
                    FoundedYear = 1998,
                    Website = "https://www.riograndegames.com",
                    Description = "Klasyczny wydawca gier karcianych i ekonomicznych budujących silniczki."
                }
            };
        }

        private static List<BoardGame> GetInitialGames()
        {
            return new List<BoardGame>
            {
                // FryxGames (Id = 1)
                new BoardGame { Id = 1, Title = "Terraformacja Marsa", Mechanic = "Engine Building", ReleaseYear = 2016, Rating = 8.4m, Description = "Korporacje rywalizują o uczynienie Marsa zdatnym do życia.", PublisherId = 1 },
                new BoardGame { Id = 2, Title = "Terraformacja Marsa: Ekspedycja Ares", Mechanic = "Engine Building", ReleaseYear = 2021, Rating = 7.7m, Description = "Szybsza, karciana wersja Terraformacji Marsa z jednoczesnym wyborem faz.", PublisherId = 1 },
                new BoardGame { Id = 3, Title = "Terraformacja Marsa: Gra Kościana", Mechanic = "Dice Management", ReleaseYear = 2023, Rating = 7.2m, Description = "Kościana adaptacja słynnego hitu ekonomicznego.", PublisherId = 1 },
                new BoardGame { Id = 4, Title = "After the Virus", Mechanic = "Deck Building", ReleaseYear = 2017, Rating = 7.3m, Description = "Kooperacyjna gra survivalowa o przetrwaniu apokalipsy zombie.", PublisherId = 1 },

                // Feuerland Spiele (Id = 2)
                new BoardGame { Id = 5, Title = "Ark Nova", Mechanic = "Tableau Building", ReleaseYear = 2021, Rating = 8.5m, Description = "Planowanie i budowa nowoczesnego, naukowego ogrodu zoologicznego.", PublisherId = 2 },
                new BoardGame { Id = 6, Title = "Terra Mystica", Mechanic = "Area Control", ReleaseYear = 2012, Rating = 8.1m, Description = "Asymetryczna gra euro o kształtowaniu terenu i rozwoju frakcji.", PublisherId = 2 },
                new BoardGame { Id = 7, Title = "Projekt Gaja", Mechanic = "Engine Building", ReleaseYear = 2017, Rating = 8.4m, Description = "Kosmiczny następca Terry Mystiki z modularną planszą galaktyki.", PublisherId = 2 },
                new BoardGame { Id = 8, Title = "Uczta dla Odyna", Mechanic = "Worker Placement", ReleaseYear = 2016, Rating = 8.2m, Description = "Rozbudowana gra o wikingach łącząca zarządzanie robotnikami z układanką.", PublisherId = 2 },

                // Dire Wolf (Id = 3)
                new BoardGame { Id = 9, Title = "Diuna: Imperium", Mechanic = "Deck Building", ReleaseYear = 2020, Rating = 8.4m, Description = "Połączenie budowania talii i wysyłania agentów w uniwersum Arrakis.", PublisherId = 3 },
                new BoardGame { Id = 10, Title = "Diuna: Imperium – Powstanie", Mechanic = "Deck Building", ReleaseYear = 2023, Rating = 8.7m, Description = "Samodzielna kontynuacja wprowadzająca czerwie pustyni i tryb drużynowy.", PublisherId = 3 },
                new BoardGame { Id = 11, Title = "Brzdęk! Nie drażnij smoka", Mechanic = "Deck Building", ReleaseYear = 2016, Rating = 7.8m, Description = "Wyścig złodziei do podziemi po artefakty strzeżone przez smoka.", PublisherId = 3 },
                new BoardGame { Id = 12, Title = "Brzdęk! Katakumby", Mechanic = "Deck Building", ReleaseYear = 2022, Rating = 8.2m, Description = "Wersja z losowo odkrywanymi kafelkami lochów podczas rozgrywki.", PublisherId = 3 },

                // Rio Grande Games (Id = 4)
                new BoardGame { Id = 13, Title = "Race for the Galaxy", Mechanic = "Tableau Building", ReleaseYear = 2007, Rating = 7.8m, Description = "Dynamiczna karcianka o budowaniu galaktycznego imperium.", PublisherId = 4 },
                new BoardGame { Id = 14, Title = "Roll for the Galaxy", Mechanic = "Dice Management", ReleaseYear = 2014, Rating = 7.6m, Description = "Kościana wariacja na temat wyścigu cywilizacji w kosmosie.", PublisherId = 4 },
                new BoardGame { Id = 15, Title = "Dominion", Mechanic = "Deck Building", ReleaseYear = 2008, Rating = 7.6m, Description = "Kultowa gra, która zapoczątkowała gatunek deck-buildingu.", PublisherId = 4 },
                new BoardGame { Id = 16, Title = "Puerto Rico", Mechanic = "Action Selection", ReleaseYear = 2002, Rating = 7.9m, Description = "Klasyczna strategia ekonomiczna o rozwoju kolonialnej wyspy.", PublisherId = 4 },

                // Nieprzypisane gry (idealne do pokazania przypisywania w Blazorze na obronie)
                new BoardGame { Id = 17, Title = "Ziemia (Earth)", Mechanic = "Engine Building", ReleaseYear = 2023, Rating = 7.7m, Description = "Budowanie samowystarczalnego ekosystemu z setek unikalnych kart.", PublisherId = null },
                new BoardGame { Id = 18, Title = "Fantastyczne Fabryki", Mechanic = "Engine Building", ReleaseYear = 2019, Rating = 7.4m, Description = "Kościana gra o budowie zoptymalizowanej linii produkcyjnej.", PublisherId = null }
            };
        }

        public static void SeedSql(ApplicationDbContext context)
        {
            if (context.Publishers.Any() || context.BoardGames.Any())
            {
                return;
            }

            context.Publishers.AddRange(GetInitialPublishers());
            context.BoardGames.AddRange(GetInitialGames());
            context.SaveChanges();
        }

        public static void SeedFiles(string contentRootPath)
        {
            string directory = Path.Combine(contentRootPath, "DataFiles");
            Directory.CreateDirectory(directory);

            string publishersPath = Path.Combine(directory, "publishers.json");
            string gamesPath = Path.Combine(directory, "boardgames.json");

            if (!File.Exists(publishersPath) || File.ReadAllText(publishersPath).Trim() == "[]")
            {
                string json = JsonSerializer.Serialize(GetInitialPublishers(), _jsonOptions);
                File.WriteAllText(publishersPath, json);
            }

            if (!File.Exists(gamesPath) || File.ReadAllText(gamesPath).Trim() == "[]")
            {
                string json = JsonSerializer.Serialize(GetInitialGames(), _jsonOptions);
                File.WriteAllText(gamesPath, json);
            }
        }
    }
}