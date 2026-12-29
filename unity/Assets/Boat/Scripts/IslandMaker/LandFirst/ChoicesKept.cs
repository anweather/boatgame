using System;
using System.Globalization;
using System.IO;
using System.Text;

// The islands chosen for cities made land first, kept so that a world is made without planning a city (#1794): those handed out with the game (LandFirst.By.Shipped, good as long as a recipe's words are the same) and those found on this machine (one small file each beside the kept islands, good for this build alone). A line is the choice's name, the neighbours it was made among and which turn of the list, then what was grown behind it, in numbers a person can read; "-" says that no island of the list took the city.
public sealed class FirstIsland
{
    public int turn;
    public IslandRecipe recipe;
}

public static class ChoicesKept
{
    public const string Extension = ".choice", None = "-";
    const int Numbers = 11;

    public static string LastRefusal => LandFirst.Memory.refused;

    static string Handed(CityTheme theme, string key) => LandFirst.Memory.handed.TryGetValue(NameOf(theme, key), out var said) ? said : null;

    static string NameOf(CityTheme theme, string key) => $"{key}/{LandFirst.By.WordsOf(theme)}";

    static string PathOf(CityTheme theme, string key) => IslandsKept.Folder is { } folder ? Path.Combine(folder, IslandsKept.Fingerprint, "c" + IslandsKept.Short(key + LandFirst.By.PrintOf(theme)) + Extension) : null;

    public static bool Holds(CityTheme theme, string key) => Handed(theme, key) != null || PathOf(theme, key) is { } path && File.Exists(path);

    public static FirstIsland Of(CityTheme theme, string key, string among, Func<int, IslandRecipe> bare, Func<FirstIsland> choose)
    {
        if (Handed(theme, key) is { } said && Told(said, null, bare, out var handed)) return handed;
        string path = PathOf(theme, key);
        if (path != null && File.Exists(path) && Told(File.ReadAllText(path), among, bare, out var kept)) return kept;
        var made = choose();
        if (path != null) Keep(path, Said(among, made));
        return made;
    }

    public static string Line(CityTheme theme, string key, string among, FirstIsland one) => $"{NameOf(theme, key)} {Said(among, one)}";

    static string Said(string among, FirstIsland one)
    {
        if (one == null) return $"{among} {None}";
        var o = new StringBuilder(among).Append(' ').Append(one.turn).Append(' ').Append(one.recipe.grownSeed);
        foreach (float v in GrownOf(one.recipe)) o.Append(' ').Append(v.ToString("R", CultureInfo.InvariantCulture));
        return o.ToString();
    }

    static float[] GrownOf(IslandRecipe r) => new[] { r.grownX, r.grownY, r.grownRadius, r.grownPeak, r.grownTurn, r.grownStretch, r.grownRough, r.grownLand, r.awayX, r.awayY, r.keepFrom };

    static bool Told(string line, string among, Func<int, IslandRecipe> bare, out FirstIsland one)
    {
        one = null;
        var said = line.Trim().Split(' ');
        if (among != null && said[0] != among) return false;
        if (said.Length == 2 && said[1] == None) return true;
        if (said.Length != Numbers + 3 || !int.TryParse(said[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int turn) || !int.TryParse(said[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out int seed)) return false;
        var v = new float[Numbers];
        for (int k = 0; k < Numbers; k++)
            if (!float.TryParse(said[k + 3], NumberStyles.Float, CultureInfo.InvariantCulture, out v[k])) return false;
        var r = bare(turn);
        r.grownSeed = seed;
        (r.grownX, r.grownY, r.grownRadius, r.grownPeak, r.grownTurn, r.grownStretch, r.grownRough, r.grownLand, r.awayX, r.awayY, r.keepFrom) = (v[0], v[1], v[2], v[3], v[4], v[5], v[6], v[7], v[8], v[9], v[10]);
        one = new FirstIsland { turn = turn, recipe = r };
        return true;
    }

    static void Keep(string path, string said)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            string beside = $"{path}.{Guid.NewGuid():N}";
            File.WriteAllText(beside, said);
            if (File.Exists(path)) File.Delete(path);
            File.Move(beside, path);
        }
        catch (IOException e) { LandFirst.Memory.refused = $"an island's choice is not kept: {e.Message}"; }
        catch (UnauthorizedAccessException e) { LandFirst.Memory.refused = $"an island's choice is not kept: {e.Message}"; }
    }
}
