using System;
using System.Globalization;
using System.Text.RegularExpressions;

// The meteor's own numbers for a strike (StrikeSpell: its radius, power, push, fall and the chemistry's ticks a second), read from the chemistry rules' text (spells.json and sim.json in StreamingAssets/Chemistry) with no Chem type, since the piece is not in the Unity project yet; MeteorSpellTests holds it equal to the piece's own reading. Only the spell's own top-level numbers are read, never a nested one (its crater's radius).
public static class MeteorSpell
{
    public const string SpellsFile = "spells.json", SimFile = "sim.json";

    public static StrikeSpell FromRules(string spells, string sim)
    {
        int tps = Whole(sim, @"""ticksPerSecond""\s*:\s*(-?\d+)", "ticksPerSecond", SimFile);
        var meteors = Regex.Match(sim, @"""meteors""\s*:\s*\{([^{}]*)\}");
        if (!meteors.Success) throw new FormatException($"{SimFile}: no meteors");
        int fall = Whole(meteors.Groups[1].Value, @"""fallTicks""\s*:\s*(-?\d+)", "meteors.fallTicks", SimFile);
        var named = Regex.Match(meteors.Groups[1].Value, @"""spell""\s*:\s*""([^""]+)""");
        string id = named.Success ? named.Groups[1].Value : throw new FormatException($"{SimFile}: meteors names no spell");
        string top = TopLevel(spells, id);
        return new StrikeSpell(id, Whole(top, @"""radius""\s*:\s*(-?\d+)", id + ".radius", SpellsFile), Whole(top, @"""power""\s*:\s*(-?\d+)", id + ".power", SpellsFile), Whole(top, @"""push""\s*:\s*(-?\d+)", id + ".push", SpellsFile), fall, tps);
    }

    static int Whole(string text, string pattern, string what, string file)
    {
        var m = Regex.Match(text, pattern);
        if (!m.Success) throw new FormatException($"{file}: {what} is missing");
        return int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture);
    }

    static string TopLevel(string spells, string id)
    {
        var at = Regex.Match(spells, @"""id""\s*:\s*""" + Regex.Escape(id) + @"""");
        if (!at.Success) throw new FormatException($"{SpellsFile}: no spell {id}");
        int open = spells.LastIndexOf('{', at.Index);
        var kept = new System.Text.StringBuilder();
        int depth = 0;
        bool quoted = false;
        for (int i = open; i < spells.Length; i++)
        {
            char c = spells[i];
            if (quoted)
            {
                if (depth == 1) kept.Append(c);
                if (c == '\\') { i++; continue; }
                if (c == '"') quoted = false;
                continue;
            }
            if (c == '"') quoted = true;
            if (c == '{' || c == '[') depth++;
            if (depth == 1) kept.Append(c);
            if (c == '}' || c == ']')
            {
                depth--;
                if (depth == 0) return kept.ToString();
            }
        }
        throw new FormatException($"{SpellsFile}: spell {id} is not closed");
    }
}
