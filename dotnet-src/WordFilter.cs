using System.Globalization;
using System.Text;
using System.Text.Json;
using CsvHelper;

namespace Crosswords;

public class WordFilter
{
    public static void Launch()
    {
        Console.WriteLine("Starting");

        using var reader = new StreamReader("boardgames_ranks.csv");
        using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
        var records = csv.GetRecords<Game>().ToList();
        Console.WriteLine(records.Count);
        var noExpansion = records.Where(x => !x.is_expansion).ToList();
        Console.WriteLine(noExpansion.Count);
        var sanityzedTitle = noExpansion.Where(FilterTitle).ToList();
        Console.WriteLine(sanityzedTitle.Count);

        foreach (var se in sanityzedTitle.Select(x => x.name.Split(":")[0].ToUpperInvariant()).Where(x => x.Length == 2).Distinct())
        {
            Console.WriteLine(se);
        }


        var json = JsonSerializer.Serialize(sanityzedTitle.OrderByDescending(x => x.usersrated).Select(x => RemoveDiacritics(x.name.Split(":")[0].ToUpperInvariant())).Where(x => !string.IsNullOrWhiteSpace(x) && x.Count(c => c == ' ') <= 1 && !x.Contains("DUEL") && x.Length is > 3 and < 10).Distinct().Take(10000).Concat(["LILLE", "CANNES", "MEEPLE", "ESSEN", "DE", "CARTE", "AS", "AI", "GO", "RA", "UR", "YS", "MU", "OZ", "HR"]).ToArray());

        // File.WriteAllText("result.json", json);
    }

    private static bool FilterTitle(Game g)
    {
        foreach (var c in RemoveDiacritics(g.name.Split(":")[0]).ToUpperInvariant())
        {
            if (c == ' ') continue;
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.UppercaseLetter) return false;
            if (c is < 'A' or > 'Z') return false;
        }

        return true;
    }

    private static string RemoveDiacritics(string str)
    {
        var chars =
            from c in str.Normalize(NormalizationForm.FormD).ToCharArray()
            let uc = CharUnicodeInfo.GetUnicodeCategory(c)
            where uc != UnicodeCategory.NonSpacingMark
            select c;

        var cleanStr = new string(chars.ToArray()).Normalize(NormalizationForm.FormC);

        return cleanStr;
    }
}

class Game
{
    public long id { get; set; }
    public string name { get; set; }
    public int yearpublished { get; set; }
    public double bayesaverage { get; set; }
    public double average { get; set; }
    public double usersrated { get; set; }
    public bool is_expansion { get; set; }
    public double? abstracts_rank { get; set; }
    public double? cgs_rank { get; set; }
    public double? childrensgames_rank { get; set; }
    public double? familygames_rank { get; set; }
    public double? partygames_rank { get; set; }
    public double? strategygames_rank { get; set; }
    public double? thematic_rank { get; set; }
    public double? wargames_rank { get; set; }

    public override string ToString()
    {
        return $"{id} - {name}";
    }
}