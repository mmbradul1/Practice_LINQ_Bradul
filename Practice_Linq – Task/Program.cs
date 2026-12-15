using Newtonsoft.Json;

namespace Practice_Linq___Task
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string path = Path.Combine(
                AppContext.BaseDirectory, "data", "results_2010.json");

            List<FootballGame> games = ReadFromFileJson(path);

            int test_count = games.Count();
            Console.WriteLine($"Test value = {test_count}.");    // 13049

            Query1(games);
            Query2(games);
            Query3(games);
            Query4(games);
            Query5(games);
            Query6(games);
            Query7(games);
            Query8(games);
            Query9(games);
            Query10(games);
            Query11(games);
            Query12(games);
            Query13(games);
            Query14(games);
            Query15(games);
        }

        // Десеріалізація json-файлу у колекцію List<FootballGame>
        static List<FootballGame> ReadFromFileJson(string path)
        {

            var reader = new StreamReader(path);
            string jsondata = reader.ReadToEnd();

            List<FootballGame> games = JsonConvert.DeserializeObject<List<FootballGame>>(jsondata);


            return games;

        }


        // Запит 1

        static void Query1(List<FootballGame> games)
        {
            //Query 1: Вивести всі матчі, які відбулися в Україні у 2012 році.

            var selectedGames = games
                .Where(g => g.Country == "Ukraine" && g.Date.Year == 2012)
                .ToList();

            // Результат
            Console.WriteLine("\n======================== QUERY 1 ========================");

            foreach (var g in selectedGames)
            {
                Console.WriteLine(
                    $"{g.Date:dd.MM.yyyy} {g.Home_team} - {g.Away_team}, " +
                    $"Score: {g.Home_score} - {g.Away_score}, Country: {g.Country}");
            }
        }


        // Запит 2

        static void Query2(List<FootballGame> games)
        {
            //Query 2: Вивести Friendly матчі збірної Італії,
            //які вона провела з 2020 року.

            var selectedGames = games
                .Where(g => g.Tournament == "Friendly"
                    && g.Date.Year >= 2020
                    && (g.Home_team == "Italy" || g.Away_team == "Italy"))
                .ToList();

            // Результат
            Console.WriteLine("\n======================== QUERY 2 ========================");

            foreach (var g in selectedGames)
            {
                Console.WriteLine(
                    $"{g.Date:dd.MM.yyyy} {g.Home_team} - {g.Away_team}, " +
                    $"Score: {g.Home_score} - {g.Away_score}, Country: {g.Country}");
            }
        }


        // Запит 3

        static void Query3(List<FootballGame> games)
        {
            //Query 3: Вивести всі домашні матчі збірної Франції
            //за 2021 рік, де вона зіграла у нічию.

            var selectedGames = games
                .Where(g => g.Home_team == "France"
                    && g.Country == "France"
                    && g.Date.Year == 2021
                    && g.Home_score == g.Away_score)
                .ToList();

            // Результат
            Console.WriteLine("\n======================== QUERY 3 ========================");

            foreach (var g in selectedGames)
            {
                Console.WriteLine(
                    $"{g.Date:dd.MM.yyyy} {g.Home_team} - {g.Away_team}, " +
                    $"Score: {g.Home_score} - {g.Away_score}, Country: {g.Country}");
            }
        }


        // Запит 4

        static void Query4(List<FootballGame> games)
        {
            //Query 4: Вивести всі матчі збірної Германії
            //з 2018 року по 2020 рік (включно),
            //в яких вона на виїзді програла.

            var selectedGames = games
                .Where(g => g.Date.Year >= 2018
                    && g.Date.Year <= 2020
                    && g.Country != "Germany"
                    && ((g.Home_team == "Germany"
                        && g.Home_score < g.Away_score)
                    || (g.Away_team == "Germany"
                        && g.Away_score < g.Home_score)))
                .ToList();

            // Результат
            Console.WriteLine("\n======================== QUERY 4 ========================");

            foreach (var g in selectedGames)
            {
                Console.WriteLine(
                    $"{g.Date:dd.MM.yyyy} {g.Home_team} - {g.Away_team}, " +
                    $"Score: {g.Home_score} - {g.Away_score}, Country: {g.Country}");
            }
        }


        // Запит 5

        static void Query5(List<FootballGame> games)
        {
            //Query 5: Вивести всі кваліфікаційні матчі
            //(UEFA Euro qualification), які відбулися
            //у Києві чи у Харкові, за умови перемоги України.

            var selectedGames = games
                .Where(g => g.Tournament == "UEFA Euro qualification"
                    && (g.City == "Kyiv" || g.City == "Kharkiv")
                    && ((g.Home_team == "Ukraine"
                        && g.Home_score > g.Away_score)
                    || (g.Away_team == "Ukraine"
                        && g.Away_score > g.Home_score)))
                .ToList();

            // Результат
            Console.WriteLine("\n======================== QUERY 5 ========================");

            foreach (var g in selectedGames)
            {
                Console.WriteLine(
                    $"{g.Date:dd.MM.yyyy} {g.Home_team} - {g.Away_team}, " +
                    $"Score: {g.Home_score} - {g.Away_score}, Country: {g.Country}");
            }
        }


        // Запит 6

        static void Query6(List<FootballGame> games)
        {
            //Query 6: Вивести останні 8 матчів
            //чемпіонату світу у зворотній послідовності.

            var selectedGames = games
                .Where(g => g.Tournament == "FIFA World Cup")
                .TakeLast(8)
                .Reverse()
                .ToList();

            // Результат
            Console.WriteLine("\n======================== QUERY 6 ========================");

            foreach (var g in selectedGames)
            {
                Console.WriteLine(
                    $"{g.Date:dd.MM.yyyy} {g.Home_team} - {g.Away_team}, " +
                    $"Score: {g.Home_score} - {g.Away_score}, Country: {g.Country}");
            }
        }


        // Запит 7

        static void Query7(List<FootballGame> games)
        {
            //Query 7: Вивести перший матч у 2023 році,
            //в якому збірна України виграла.

            FootballGame? g = games
                .Where(g => g.Date.Year == 2023
                    && ((g.Home_team == "Ukraine"
                        && g.Home_score > g.Away_score)
                    || (g.Away_team == "Ukraine"
                        && g.Away_score > g.Home_score)))
                .OrderBy(g => g.Date)
                .FirstOrDefault();

            // Результат
            Console.WriteLine("\n======================== QUERY 7 ========================");

            if (g != null)
            {
                Console.WriteLine(
                    $"{g.Date:dd.MM.yyyy} {g.Home_team} - {g.Away_team}, " +
                    $"Score: {g.Home_score} - {g.Away_score}, Country: {g.Country}");
            }
        }


        // Запит 8

        static void Query8(List<FootballGame> games)
        {
            //Query 8: Перетворити всі матчі Євро-2012,
            //які відбулися в Україні, на матчі
            //з властивостями MatchYear, Team1, Team2, Goals.

            var selectedGames = games
                .Where(g => g.Tournament == "UEFA Euro"
                    && g.Date.Year == 2012
                    && g.Country == "Ukraine")
                .Select(g => new
                {
                    MatchYear = g.Date.Year,
                    Team1 = g.Home_team,
                    Team2 = g.Away_team,
                    Goals = g.Home_score + g.Away_score
                })
                .ToList();

            // Результат
            Console.WriteLine("\n======================== QUERY 8 ========================");

            foreach (var g in selectedGames)
            {
                Console.WriteLine(
                    $"{g.MatchYear} {g.Team1} - {g.Team2}, Goals: {g.Goals}");
            }
        }



        // Запит 9

        static void Query9(List<FootballGame> games)
        {
            //Query 9: Перетворити всі матчі UEFA Nations League
            //у 2023 році на матчі з властивостями
            //MatchYear, Game, Result.

            var selectedGames = games
                .Where(g => g.Tournament == "UEFA Nations League"
                    && g.Date.Year == 2023)
                .Select(g => new
                {
                    MatchYear = g.Date.Year,
                    Game = $"{g.Home_team}-{g.Away_team}",
                    Result = g.Home_score > g.Away_score ? "Win"
                        : g.Home_score < g.Away_score ? "Loss"
                        : "Draw"
                })
                .ToList();

            // Результат
            Console.WriteLine("\n======================== QUERY 9 ========================");

            foreach (var g in selectedGames)
            {
                Console.WriteLine(
                    $"{g.MatchYear} {g.Game}, Result for team1: {g.Result}");
            }
        }


        // Запит 10

        static void Query10(List<FootballGame> games)
        {
            //Query 10: Вивести з 5-го по 10-тий (включно)
            //матчі Gold Cup, які відбулися у липні 2023 р.

            var selectedGames = games
                .Where(g => g.Tournament == "Gold Cup"
                    && g.Date.Year == 2023
                    && g.Date.Month == 7)
                .Skip(4)
                .Take(6)
                .ToList();

            // Результат
            Console.WriteLine("\n======================== QUERY 10 ========================");

            foreach (var g in selectedGames)
            {
                Console.WriteLine(
                    $"{g.Date:dd.MM.yyyy} {g.Home_team} - {g.Away_team}, " +
                    $"Score: {g.Home_score} - {g.Away_score}, Country: {g.Country}");
            }
        }


        // Запит 11

        static void Query11(List<FootballGame> games)
        {
            //Query 11: Вивести 10 країн без повторів
            //з сортуванням від A до Z,
            //в яких проводилися матчі у 2020 році.

            var selectedGames = games
                .Where(g => g.Date.Year == 2020)
                .Select(g => g.Country)
                .Distinct()
                .OrderBy(country => country)
                .Take(10)
                .ToList();

            // Результат
            Console.WriteLine("\n======================== QUERY 11 ========================");

            foreach (var country in selectedGames)
            {
                Console.WriteLine(country);
            }
        }


        // Запит 12

        static void Query12(List<FootballGame> games)
        {
            //Query 12: Вивести назви турнірів,
            //кількість ігор яких з 2022 року більша за 200.
            //Турніри відсортувати за кількістю ігор за спаданням.

            var selectedGames = games
                .Where(g => g.Date.Year >= 2022)
                .GroupBy(g => g.Tournament)
                .Select(group => new
                {
                    Tournament = group.Key,
                    Count = group.Count()
                })
                .Where(g => g.Count > 200)
                .OrderByDescending(g => g.Count)
                .ToList();

            // Результат
            Console.WriteLine("\n======================== QUERY 12 ========================");

            foreach (var g in selectedGames)
            {
                Console.WriteLine($"{g.Tournament} - {g.Count}");
            }
        }


        // Запит 13

        static void Query13(List<FootballGame> games)
        {
            //Query 13: Вивести ТОП-3 найпопулярніші країни
            //для проведення матчів на нейтральному полі.

            var selectedGames = games
                .Where(g => g.Neutral)
                .GroupBy(g => g.Country)
                .Select(group => new
                {
                    Country = group.Key,
                    Count = group.Count()
                })
                .OrderByDescending(g => g.Count)
                .Take(3)
                .ToList();

            // Результат
            Console.WriteLine("\n======================== QUERY 13 ========================");

            foreach (var g in selectedGames)
            {
                Console.WriteLine($"{g.Country} - {g.Count}");
            }
        }



        // Запит 14

        static void Query14(List<FootballGame> games)
        {
            //Query 14: Вивести ТОП-5 турнірів
            //за середньою результативністю.

            var selectedGames = games
                .GroupBy(g => g.Tournament)
                .Select(group => new
                {
                    Tournament = group.Key,
                    AvgGoals = group.Average(g => g.Home_score + g.Away_score)
                })
                .OrderByDescending(g => g.AvgGoals)
                .Take(5)
                .ToList();

            // Результат
            Console.WriteLine("\n======================== QUERY 14 ========================");

            foreach (var g in selectedGames)
            {
                Console.WriteLine($"{g.Tournament} - {g.AvgGoals:F2}");
            }
        }



        // Запит 15 (**)

        static void Query15(List<FootballGame> games)
        {
            //Query 15: Вивести команди відсортовані
            //за алфавітом, які за весь час зіграли всього 1 гру.

            var selectedGames = games
                .SelectMany(g => new[] { g.Home_team, g.Away_team })
                .GroupBy(team => team)
                .Select(group => new
                {
                    Team = group.Key,
                    Count = group.Count()
                })
                .Where(g => g.Count == 1)
                .OrderBy(g => g.Team)
                .ToList();

            // Результат
            Console.WriteLine("\n======================== QUERY 15 ========================");

            foreach (var g in selectedGames)
            {
                Console.WriteLine($"{g.Team} - {g.Count}");
            }
        }


    }
}

