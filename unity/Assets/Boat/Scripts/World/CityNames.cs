using System.Collections.Generic;

// Names in the world's manner (C30): a city's, a town's, a quarter's, a street's or a shop's name, made from the world's syllables by its key, by the loop prototype's own rule (`tools/loop/rules.js`, `nameFor`) so the prototype's chart and the game name a place alike; a book of names keeps any two places of one world from sharing one.
public static class CityNames
{
    public const int Salt = 77, MostTries = 40;
    public const float NoMiddleBelow = 0.35f, OneMiddleBelow = 0.85f;

    static readonly string[] Starts = { "ka", "ta", "mo", "ri", "ne", "ha", "lo", "vi", "su", "ke", "po", "ra", "to", "ma", "sa", "ni", "pe", "wo", "fa", "ze" };
    static readonly string[] Middles = { "ra", "ne", "lo", "mu", "ki", "ta", "wa", "ri", "no", "pa", "se", "ho", "li", "va", "du", "me", "go", "ru" };
    static readonly string[] Ends = { "", "", "n", "r", "l", "s", "th", "k" };

    public static string For(int key) => Made(k => Seeded.Loop(key, k, Salt));

    public static string For(int key, int salt) => salt == 0 ? For(key) : Made(k => Seeded.Loop(key, salt, k, Salt));

    static string Made(System.Func<int, double> u)
    {
        var parts = new List<string> { Starts[(int)System.Math.Floor(u(1) * Starts.Length)] };
        string end = Ends[(int)System.Math.Floor(u(6) * Ends.Length)];
        int mids = u(2) < NoMiddleBelow && end != "" ? 0 : u(2) < OneMiddleBelow ? 1 : 2;
        for (int k = 0; k < mids; k++) parts.Add(Middles[(int)System.Math.Floor(u(3 + k) * Middles.Length)]);
        parts.Add(end);
        string n = string.Concat(parts);
        return char.ToUpperInvariant(n[0]) + n.Substring(1);
    }
}

public sealed class NameBook
{
    readonly HashSet<string> used = new();

    public bool Has(string name) => used.Contains(name);

    public string Take(int key, int salt = 0)
    {
        for (int k = 0; k < CityNames.MostTries; k++)
        {
            string n = CityNames.For(key, salt + k * 1009);
            if (used.Add(n)) return n;
        }
        string last = CityNames.For(key, salt) + " " + used.Count;
        used.Add(last);
        return last;
    }
}
