using System.Collections.Generic;
using System.Globalization;
using System.Text;

// Every number of the patches as data (X19, the user: "adjustable in files and data so that we can tune it on the fly and even hot swap config"): the rules' numbers (PatchRule: the step's length, heat up against down, cooling, the ragged front, when a patch smokes, scorches and steams, the paces of fire and drying, how sun and wind dry) and each material's (PatchMaterial), read from patches.json's text (StreamingAssets; PatchRulesFile reads it again when it changes) over the built-in numbers, which are the file's first. Immutable: With gives a new set, and a Patches given it (Patches.Rules) works it into its whole numbers from its next step. The same text gives the same rules on every machine, so the host's text is everyone's.
public sealed class PatchRule
{
    public readonly string name, what;
    public readonly float byDefault;
    public readonly int slot;

    static readonly List<PatchRule> all = new();

    PatchRule(string name, float byDefault, string what)
    {
        this.name = name;
        this.byDefault = byDefault;
        this.what = what;
        slot = all.Count;
        all.Add(this);
    }

    public static readonly PatchRule StepSeconds = new("stepSeconds", 0.25f, "the seconds a step stands for");
    public static readonly PatchRule Up = new("up", 2f, "heat passed straight up against across");
    public static readonly PatchRule Down = new("down", 0.5f, "heat passed straight down against across");
    public static readonly PatchRule CoolShift = new("coolShift", 7f, "a patch keeps all its heat but 1 part in 2 to this a step");
    public static readonly PatchRule RaggedFrom = new("raggedFrom", 0.9375f, "the least share of its material's catch heat a patch catches at (D38: a sixteenth under it)");
    public static readonly PatchRule RaggedSteps = new("raggedSteps", 5f, "how many shares, a 32nd apart, from the least (up to 8; five centre them on the material's heat, an eighth from least to most)");
    public static readonly PatchRule SmokesAt = new("smokesAt", 0.25f, "the share of its catch heat a patch smokes at");
    public static readonly PatchRule ScorchedAt = new("scorchedAt", 0.75f, "the share of its catch heat that scorches it for good");
    public static readonly PatchRule SteamsAt = new("steamsAt", 0.25f, "the share of its catch heat a soaked patch steams at");
    public static readonly PatchRule SoakedHolds = new("soakedHolds", 0.5f, "the share of its catch heat a soaked patch is held under");
    public static readonly PatchRule FirePace = new("firePace", 1f, "how fast fire goes: heat given, burning, a damp patch held off (the debug dial)");
    public static readonly PatchRule DryPace = new("dryPace", 1f, "how fast sun and wind dry (the debug dial)");
    public static readonly PatchRule DryingNight = new("dryingNight", 0.15f, "drying at night in a calm, against full sun and a fresh breeze");
    public static readonly PatchRule DryingSun = new("dryingSun", 0.5f, "drying full sun adds");
    public static readonly PatchRule DryingWind = new("dryingWind", 0.35f, "drying a fresh breeze adds");
    public static readonly PatchRule FreshWind = new("freshWind", 9f, "the wind in m/s that dries fully");
    public static readonly PatchRule RainDamps = new("rainDamps", 120f, "seconds of full rain that make a dry patch open to the sky damp");
    public static readonly PatchRule RainSoaks = new("rainSoaks", 600f, "seconds more of full rain that soak a damp one");
    public static readonly PatchRule SprayBand = new("sprayBand", 0.3f, "how far over the sea's surface its spray damps a patch (m)");
    public static readonly PatchRule BucketReach = new("bucketReach", 0.5f, "how far round where it lands a bucket emptied soaks (m)");
    public static readonly PatchRule TorchHeat = new("torchHeat", 5.5f, "the heat a torch or lantern held to a patch gives it a second");
    public static readonly PatchRule LanternHeat = new("lanternHeat", 120f, "the heat a lantern dropped, or a pot spilt alight, gives the patches it breaks on at once");
    public static readonly PatchRule LanternReach = new("lanternReach", 0.2f, "how far round where it breaks a dropped lantern's oil runs (m)");
    public static readonly PatchRule LanternPool = new("lanternPool", 30f, "the heat its burning oil gives those patches a second");
    public static readonly PatchRule LanternBurns = new("lanternBurns", 20f, "how long its oil burns (s)");
    public static readonly PatchRule PitchReach = new("pitchReach", 0.6f, "how far round where it lands a spilt pitch or oil pot coats (m)");
    public static readonly PatchRule PitchDouses = new("pitchDouses", 2f, "how many buckets a burning pitched patch takes to put out");
    public static readonly PatchRule StrikeHeat = new("strikeHeat", 400f, "the heat a lightning strike gives the patches round where it lands, at once");
    public static readonly PatchRule StrikeReach = new("strikeReach", 0.5f, "how far round where it lands a strike heats (m)");
    public static readonly PatchRule PathHeat = new("pathHeat", 60f, "the heat a bolt gives each dry patch on its path down a mast, at once");
    public static readonly PatchRule PathWidth = new("pathWidth", 3f, "how many patches across a bolt's path down a mast is, on the side toward where it was aimed");
    public static readonly PatchRule BurstsFrom = new("burstsFrom", 1f, "the wetness a patch on a bolt's path bursts from (1 damp, 2 soaked)");
    public static readonly PatchRule TopBursts = new("topBursts", 1f, "how far down from its head a soaked mast struck bursts all round (m)");
    public static readonly PatchRule SpillRoll = new("spillRoll", 25f, "the roll in degrees past which a cooking fire left burning spills its embers");
    public static readonly PatchRule CookReach = new("cookReach", 0.4f, "how far its embers spill (m)");
    public static readonly PatchRule CookHeat = new("cookHeat", 55f, "the heat the spilt embers give at once");
    public static readonly PatchRule CookPool = new("cookPool", 3f, "the heat the embers give a second while they burn");
    public static readonly PatchRule CookBurns = new("cookBurns", 90f, "how long the spilt embers burn (s)");
    public static readonly PatchRule RainDouses = new("rainDouses", 10f, "seconds of full rain on a burning patch open to the sky that put it out");
    public static readonly PatchRule SoakedGrip = new("soakedGrip", 0.45f, "the share of a dry deck's grip a soaked patch gives underfoot, a damp one halfway (1: the grip off)");
    public static readonly PatchRule HarmAfter = new("harmAfter", 60f, "the seconds after a patch first smokes before its burning through harms its thing: a hole in a hull, a sail's pull, a mast");

    public static IReadOnlyList<PatchRule> All => all;

    public static PatchRule ByName(string name) => all.Find(r => r.name == name);

    public override string ToString() => $"{name} ({what})";
}

public sealed class PatchRules : System.IEquatable<PatchRules>
{
    readonly float[] values;
    readonly List<PatchMaterial> materials;

    PatchRules(float[] values, List<PatchMaterial> materials)
    {
        this.values = values;
        this.materials = materials;
    }

    public static readonly PatchRules Default = Built();

    static PatchRules Built()
    {
        var v = new float[PatchRule.All.Count];
        foreach (var r in PatchRule.All) v[r.slot] = r.byDefault;
        return new PatchRules(v, new List<PatchMaterial>(PatchMaterial.All));
    }

    public float this[PatchRule r] => values[r.slot];

    public IReadOnlyList<PatchMaterial> Materials => materials;

    public PatchMaterial Of(PatchMaterial m) => materials.Find(x => x.name == m.name) ?? m;

    public PatchRules With(PatchRule r, float v)
    {
        var copy = (float[])values.Clone();
        copy[r.slot] = v;
        return new PatchRules(copy, materials);
    }

    public PatchRules With(PatchMaterial m)
    {
        var list = new List<PatchMaterial>(materials);
        int at = list.FindIndex(x => x.name == m.name);
        if (at < 0) list.Add(m);
        else list[at] = m;
        return new PatchRules(values, list);
    }

    public PatchRules With(string material, string number, float v)
    {
        var m = materials.Find(x => x.name == material) ?? throw new System.FormatException($"no material \"{material}\"");
        return With(m.With(number, v));
    }

    public float Drying(float sun, float wind) =>
        this[PatchRule.DryingNight] + this[PatchRule.DryingSun] * UnityEngine.Mathf.Clamp01(sun) + this[PatchRule.DryingWind] * UnityEngine.Mathf.Clamp01(wind / this[PatchRule.FreshWind]);

    public bool Equals(PatchRules o)
    {
        if (o is null || o.values.Length != values.Length || o.materials.Count != materials.Count) return false;
        for (int i = 0; i < values.Length; i++)
            if (values[i] != o.values[i]) return false;
        for (int i = 0; i < materials.Count; i++)
            if (!materials[i].Equals(o.materials[i])) return false;
        return true;
    }

    public override bool Equals(object o) => o is PatchRules r && Equals(r);

    public override int GetHashCode()
    {
        var h = new System.HashCode();
        foreach (float v in values) h.Add(v);
        foreach (var m in materials) h.Add(m);
        return h.ToHashCode();
    }

    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    static string Number(float v) => v.ToString("R", Inv);

    public string ToJson()
    {
        var t = new StringBuilder("{\n  \"rules\": {\n");
        for (int i = 0; i < PatchRule.All.Count; i++)
            t.Append("    \"").Append(PatchRule.All[i].name).Append("\": ").Append(Number(values[i])).Append(i + 1 < PatchRule.All.Count ? ",\n" : "\n");
        t.Append("  },\n  \"materials\": {\n");
        for (int m = 0; m < materials.Count; m++)
        {
            var mt = materials[m];
            t.Append("    \"").Append(mt.name).Append("\": { ");
            for (int k = 0; k < PatchMaterial.Numbers.Length; k++)
                t.Append('"').Append(PatchMaterial.Numbers[k]).Append("\": ").Append(Number(mt[PatchMaterial.Numbers[k]])).Append(k + 1 < PatchMaterial.Numbers.Length ? ", " : " ");
            t.Append(m + 1 < materials.Count ? "},\n" : "}\n");
        }
        return t.Append("  }\n}\n").ToString();
    }

    public static PatchRules FromJson(string text, PatchRules over = null)
    {
        var r = over ?? Default;
        foreach (var (path, v) in PatchJson.Numbers(text))
        {
            var parts = path.Split('/');
            if (parts.Length == 2 && parts[0] == "rules")
                r = r.With(PatchRule.ByName(parts[1]) ?? throw new System.FormatException($"no rule \"{parts[1]}\""), (float)v);
            else if (parts.Length == 3 && parts[0] == "materials")
            {
                var m = r.materials.Find(x => x.name == parts[1]);
                r = m != null ? r.With(m.With(parts[2], (float)v)) : r.With(new PatchMaterial(parts[1], 0f, 0f, 0f, 0f, 0f, 0f).With(parts[2], (float)v));
            }
            else throw new System.FormatException($"\"{path}\" is not a rule or a material's number");
        }
        return r;
    }

    public override string ToString() => ToJson();
}

public static class PatchJson
{
    public static List<(string path, double value)> Numbers(string text)
    {
        var found = new List<(string, double)>();
        int i = 0;
        Space(text, ref i);
        Object(text, ref i, "", found);
        Space(text, ref i);
        if (i < text.Length) throw new System.FormatException($"text after the end, at {i}");
        return found;
    }

    static void Space(string t, ref int i)
    {
        while (i < t.Length && char.IsWhiteSpace(t[i])) i++;
    }

    static void Expect(string t, ref int i, char c)
    {
        Space(t, ref i);
        if (i >= t.Length || t[i] != c) throw new System.FormatException($"'{c}' wanted at {i}");
        i++;
    }

    static string Name(string t, ref int i)
    {
        Expect(t, ref i, '"');
        int from = i;
        while (i < t.Length && t[i] != '"') i++;
        if (i >= t.Length) throw new System.FormatException("a name is not closed");
        return t.Substring(from, i++ - from);
    }

    static void Object(string t, ref int i, string at, List<(string, double)> found)
    {
        Expect(t, ref i, '{');
        Space(t, ref i);
        if (i < t.Length && t[i] == '}')
        {
            i++;
            return;
        }
        while (true)
        {
            string name = Name(t, ref i);
            Expect(t, ref i, ':');
            Space(t, ref i);
            string path = at.Length == 0 ? name : at + "/" + name;
            if (i < t.Length && t[i] == '{') Object(t, ref i, path, found);
            else
            {
                int from = i;
                while (i < t.Length && (char.IsDigit(t[i]) || "+-.eE".IndexOf(t[i]) >= 0)) i++;
                if (!double.TryParse(t.Substring(from, i - from), NumberStyles.Float, Inv, out double v)) throw new System.FormatException($"\"{path}\" is not a number");
                found.Add((path, v));
            }
            Space(t, ref i);
            if (i < t.Length && t[i] == ',')
            {
                i++;
                continue;
            }
            Expect(t, ref i, '}');
            return;
        }
    }

    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
}
