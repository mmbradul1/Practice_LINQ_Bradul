<Query Kind="Program" />


void Main()
{
    string path = Path.Combine(
        Path.GetDirectoryName(Util.CurrentQueryPath),
        "data", "results_2010.json");

    List<FootballGame> games = ReadFromFileJson(path);

    games.Count().Dump("Test value");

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

// Десеріалізація JSON
static List<FootballGame> ReadFromFileJson(string path)
{
    string json = File.ReadAllText(path);

    return System.Text.Json.JsonSerializer
        .Deserialize<List<FootballGame>>(json,
            new System.Text.Json.JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
}

// Запит 1
void Query1(List<FootballGame> games)
{
    games
        .Where(g => g.Country == "Ukraine"
            && g.Date.Year == 2012)
        .Dump("QUERY 1");
}

// Запит 2
void Query2(List<FootballGame> games)
{
    games
        .Where(g => g.Tournament == "Friendly"
            && g.Date.Year >= 2020
            && (g.Home_team == "Italy"
                || g.Away_team == "Italy"))
        .Dump("QUERY 2");
}

// Запит 3
void Query3(List<FootballGame> games)
{
    games
        .Where(g => g.Home_team == "France"
            && g.Country == "France"
            && g.Date.Year == 2021
            && g.Home_score == g.Away_score)
        .Dump("QUERY 3");
}

// Запит 4
void Query4(List<FootballGame> games)
{
    games
        .Where(g => g.Date.Year >= 2018
            && g.Date.Year <= 2020
            && g.Country != "Germany"
            && ((g.Home_team == "Germany"
                && g.Home_score < g.Away_score)
            || (g.Away_team == "Germany"
                && g.Away_score < g.Home_score)))
        .Dump("QUERY 4");
}

// Запит 5
void Query5(List<FootballGame> games)
{
    games
        .Where(g => g.Tournament == "UEFA Euro qualification"
            && (g.City == "Kyiv" || g.City == "Kharkiv")
            && ((g.Home_team == "Ukraine"
                && g.Home_score > g.Away_score)
            || (g.Away_team == "Ukraine"
                && g.Away_score > g.Home_score)))
        .Dump("QUERY 5");
}

// Запит 6
void Query6(List<FootballGame> games)
{
    games
        .Where(g => g.Tournament == "FIFA World Cup")
        .TakeLast(8)
        .Reverse()
        .Dump("QUERY 6");
}

// Запит 7
void Query7(List<FootballGame> games)
{
    games
        .Where(g => g.Date.Year == 2023
            && ((g.Home_team == "Ukraine"
                && g.Home_score > g.Away_score)
            || (g.Away_team == "Ukraine"
                && g.Away_score > g.Home_score)))
        .OrderBy(g => g.Date)
        .FirstOrDefault()
        .Dump("QUERY 7");
}

// Запит 8
void Query8(List<FootballGame> games)
{
    games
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
        .Dump("QUERY 8");
}

// Запит 9
void Query9(List<FootballGame> games)
{
    games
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
        .Dump("QUERY 9");
}

// Запит 10
void Query10(List<FootballGame> games)
{
    games
        .Where(g => g.Tournament == "Gold Cup"
            && g.Date.Year == 2023
            && g.Date.Month == 7)
        .Skip(4)
        .Take(6)
        .Dump("QUERY 10");
}

// Запит 11
void Query11(List<FootballGame> games)
{
    games
        .Where(g => g.Date.Year == 2020)
        .Select(g => g.Country)
        .Distinct()
        .OrderBy(country => country)
        .Take(10)
        .Dump("QUERY 11");
}

// Запит 12
void Query12(List<FootballGame> games)
{
    games
        .Where(g => g.Date.Year >= 2022)
        .GroupBy(g => g.Tournament)
        .Select(group => new
        {
            Tournament = group.Key,
            Count = group.Count()
        })
        .Where(g => g.Count > 200)
        .OrderByDescending(g => g.Count)
        .Dump("QUERY 12");
}

// Запит 13
void Query13(List<FootballGame> games)
{
    games
        .Where(g => g.Neutral)
        .GroupBy(g => g.Country)
        .Select(group => new
        {
            Country = group.Key,
            Count = group.Count()
        })
        .OrderByDescending(g => g.Count)
        .Take(3)
        .Dump("QUERY 13");
}

// Запит 14
void Query14(List<FootballGame> games)
{
    games
        .GroupBy(g => g.Tournament)
        .Select(group => new
        {
            Tournament = group.Key,
            AvgGoals = group.Average(
                g => g.Home_score + g.Away_score)
        })
        .OrderByDescending(g => g.AvgGoals)
        .Take(5)
        .Select(g => new
        {
            g.Tournament,
            AvgGoals = Math.Round(g.AvgGoals, 2)
        })
        .Dump("QUERY 14");
}

// Запит 15
void Query15(List<FootballGame> games)
{
    games
        .SelectMany(g => new[] { g.Home_team, g.Away_team })
        .GroupBy(team => team)
        .Select(group => new
        {
            Team = group.Key,
            Count = group.Count()
        })
        .Where(g => g.Count == 1)
        .OrderBy(g => g.Team)
        .Dump("QUERY 15");
}

// Клас футбольного матчу
public class FootballGame
{
    public DateTime Date { get; set; }
    public string Home_team { get; set; }
    public string Away_team { get; set; }
    public int Home_score { get; set; }
    public int Away_score { get; set; }
    public string Tournament { get; set; }
    public string City { get; set; }
    public string Country { get; set; }
    public bool Neutral { get; set; }
}
