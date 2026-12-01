using System;
using System.Collections.Generic;
using System.Globalization;

// The numbers of a meteor's strike past the chemistry cells (D41) and of the rogue wave (X23, rogue: its reach, its group's length, peak height, start, depth, sector and its tapered sides, focus, fade, rise, end, the steepness it breaks over and the depth, as a share of its length, under which the shallows take it down; how near the focus its crests bend from the way in to the way out; its front's share of a wave length, the steep face from its crest down to the trough ahead (X23's steeper wall: 0.5 is a plain swell); and its break on a deck: the water a metre of gunwale facing it takes in a second, how far over a gunwale it comes, its surge's share of its crests' speed and how high its spray is thrown; wave.shallowShare the same for the meteor's ring) and of the lightning (X24, lightning: its reach, the ticks it gathers, its striking distance and how far over the sea a thing must stand to take it, the water's knock-down and jolt, how high on a mast throws one down, the side flash at its foot, and how long a jolt holds the hands open) and of the iceberg (X25, iceberg: its reach, its waterline's length and width, its top over the sea and keel under it, its spur's depth and reach, its rise, how far clear of a boat or swimmer it must rise, its drift's share of the wind, how long it lasts and when it cracks, how long its pieces take to sink and how many, its growlers and how far off, its rise's ring and its calving's, how much of a boat's closing speed she comes off it with, the speed lost that throws down those standing, and how many bergs at once) and of a meteor's tearing (tear: the radius round the burst's middle on the deck it lands on inside which a boat's patches break, and each material's share of it, a material it does not name never torn), read from strikes.json beside the chemistry rules (StreamingAssets/Chemistry): how far a cast reaches, the burst's heat and blow on a boat's patches, the splash, the steam and the ring wave in the sea (a smaller ring from a boat struck, boatShare of a sea hit's height). Every number is the file's: one missing, one the rules do not know, or one out of its range is a fault. The meteor's own numbers (its radius, power, push and fall) are the spell's, in the chemistry rules (StrikeSpell).
public sealed class StrikeRules
{
    public const string FileName = "strikes.json";

    public double CellMetres { get; private set; }
    public double PatchHeatPerCoreHeat { get; private set; }
    public double Reach { get; private set; }
    public double BurstHeatSeconds { get; private set; }
    public double BurstEdgeShare { get; private set; }
    public double BlowPerPush { get; private set; }
    public double BlowEdgeShare { get; private set; }
    public double SplashHeight { get; private set; }
    public double SplashSeconds { get; private set; }
    public double SteamLevel { get; private set; }
    public double SteamSeconds { get; private set; }
    public double WaveHeight { get; private set; }
    public double WaveLength { get; private set; }
    public double WaveRingLengths { get; private set; }
    public double WaveFadeSeconds { get; private set; }
    public double WaveEndsBelow { get; private set; }
    public double WaveBoatShare { get; private set; }
    public double WaveShallowShare { get; private set; }
    public double RogueReach { get; private set; }
    public double RogueLength { get; private set; }
    public double RogueHeight { get; private set; }
    public double RogueStartRadius { get; private set; }
    public double RogueRingLengths { get; private set; }
    public double RogueSectorDegrees { get; private set; }
    public double RogueTaperDegrees { get; private set; }
    public double RogueFocusRadius { get; private set; }
    public double RogueFadeSeconds { get; private set; }
    public double RogueRiseSeconds { get; private set; }
    public double RogueEndsBelow { get; private set; }
    public double RogueBreaksOver { get; private set; }
    public double RogueShallowShare { get; private set; }
    public double RogueFrontShare { get; private set; }
    public double RogueBendRadius { get; private set; }
    public double RogueWaistWidth { get; private set; }
    public double RogueDeckInflow { get; private set; }
    public double RogueDeckReach { get; private set; }
    public double RogueDeckSurge { get; private set; }
    public double RogueDeckSpray { get; private set; }
    public double LightningReach { get; private set; }
    public double LightningGatherTicks { get; private set; }
    public double LightningStrikingDistance { get; private set; }
    public double LightningStandsOver { get; private set; }
    public double LightningKnockDown { get; private set; }
    public double LightningJolt { get; private set; }
    public double LightningThrowsDownOver { get; private set; }
    public double LightningSideFlash { get; private set; }
    public double LightningJoltSeconds { get; private set; }
    public double IcebergReach { get; private set; }
    public double IcebergLength { get; private set; }
    public double IcebergWidth { get; private set; }
    public double IcebergTop { get; private set; }
    public double IcebergKeel { get; private set; }
    public double IcebergSpurDepth { get; private set; }
    public double IcebergSpurReach { get; private set; }
    public double IcebergRiseSeconds { get; private set; }
    public double IcebergClearOf { get; private set; }
    public double IcebergDriftShare { get; private set; }
    public double IcebergLastsSeconds { get; private set; }
    public double IcebergCracksFrom { get; private set; }
    public double IcebergSinkSeconds { get; private set; }
    public double IcebergPieces { get; private set; }
    public double IcebergGrowlers { get; private set; }
    public double IcebergGrowlersWithin { get; private set; }
    public double IcebergRingHeight { get; private set; }
    public double IcebergRingLength { get; private set; }
    public double IcebergCalveHeight { get; private set; }
    public double IcebergBounce { get; private set; }
    public double IcebergThrowsDownOver { get; private set; }
    public double IcebergMost { get; private set; }
    public double TearRadius { get; private set; }
    public IReadOnlyDictionary<string, double> TearShares => tearShares;

    public const string TearMaterials = "tear.materials.";

    readonly Dictionary<string, double> tearShares = new Dictionary<string, double>();

    public double TearRadiusOf(string material) => material != null && tearShares.TryGetValue(material, out double share) ? TearRadius * share : 0.0;

    sealed class Row
    {
        public string Path;
        public double Least, Most;
        public Action<StrikeRules, double> Put;
    }

    static readonly Row[] Rows =
    {
        new Row { Path = "cellMetres", Least = 0.01, Most = 100, Put = (r, v) => r.CellMetres = v },
        new Row { Path = "patchHeatPerCoreHeat", Least = 0.001, Most = 1e6, Put = (r, v) => r.PatchHeatPerCoreHeat = v },
        new Row { Path = "reach", Least = 1, Most = 10000, Put = (r, v) => r.Reach = v },
        new Row { Path = "burst.heatSeconds", Least = 0.01, Most = 3600, Put = (r, v) => r.BurstHeatSeconds = v },
        new Row { Path = "burst.edgeShare", Least = 0, Most = 1, Put = (r, v) => r.BurstEdgeShare = v },
        new Row { Path = "blow.perPush", Least = 0, Most = 1e7, Put = (r, v) => r.BlowPerPush = v },
        new Row { Path = "blow.edgeShare", Least = 0, Most = 1, Put = (r, v) => r.BlowEdgeShare = v },
        new Row { Path = "splash.height", Least = 0, Most = 1000, Put = (r, v) => r.SplashHeight = v },
        new Row { Path = "splash.seconds", Least = 0.01, Most = 3600, Put = (r, v) => r.SplashSeconds = v },
        new Row { Path = "steam.level", Least = 0, Most = 1000, Put = (r, v) => r.SteamLevel = v },
        new Row { Path = "steam.seconds", Least = 0.01, Most = 3600, Put = (r, v) => r.SteamSeconds = v },
        new Row { Path = "wave.height", Least = 0, Most = 100, Put = (r, v) => r.WaveHeight = v },
        new Row { Path = "wave.length", Least = 0.5, Most = 1000, Put = (r, v) => r.WaveLength = v },
        new Row { Path = "wave.ringLengths", Least = 0.25, Most = 20, Put = (r, v) => r.WaveRingLengths = v },
        new Row { Path = "wave.fadeSeconds", Least = 0.1, Most = 36000, Put = (r, v) => r.WaveFadeSeconds = v },
        new Row { Path = "wave.endsBelow", Least = 0.000001, Most = 100, Put = (r, v) => r.WaveEndsBelow = v },
        new Row { Path = "wave.boatShare", Least = 0, Most = 1, Put = (r, v) => r.WaveBoatShare = v },
        new Row { Path = "wave.shallowShare", Least = 0, Most = 1, Put = (r, v) => r.WaveShallowShare = v },
        new Row { Path = "rogue.reach", Least = 1, Most = 10000, Put = (r, v) => r.RogueReach = v },
        new Row { Path = "rogue.length", Least = 0.5, Most = 1000, Put = (r, v) => r.RogueLength = v },
        new Row { Path = "rogue.height", Least = 0, Most = 100, Put = (r, v) => r.RogueHeight = v },
        new Row { Path = "rogue.startRadius", Least = 1, Most = 10000, Put = (r, v) => r.RogueStartRadius = v },
        new Row { Path = "rogue.ringLengths", Least = 0.25, Most = 20, Put = (r, v) => r.RogueRingLengths = v },
        new Row { Path = "rogue.sectorDegrees", Least = 1, Most = 80, Put = (r, v) => r.RogueSectorDegrees = v },
        new Row { Path = "rogue.taperDegrees", Least = 0, Most = 80, Put = (r, v) => r.RogueTaperDegrees = v },
        new Row { Path = "rogue.focusRadius", Least = 1, Most = 1000, Put = (r, v) => r.RogueFocusRadius = v },
        new Row { Path = "rogue.fadeSeconds", Least = 0.1, Most = 36000, Put = (r, v) => r.RogueFadeSeconds = v },
        new Row { Path = "rogue.riseSeconds", Least = 0, Most = 600, Put = (r, v) => r.RogueRiseSeconds = v },
        new Row { Path = "rogue.endsBelow", Least = 0.000001, Most = 100, Put = (r, v) => r.RogueEndsBelow = v },
        new Row { Path = "rogue.breaksOver", Least = 0.01, Most = 2, Put = (r, v) => r.RogueBreaksOver = v },
        new Row { Path = "rogue.shallowShare", Least = 0, Most = 1, Put = (r, v) => r.RogueShallowShare = v },
        new Row { Path = "rogue.bendRadius", Least = 0.5, Most = 1000, Put = (r, v) => r.RogueBendRadius = v },
        new Row { Path = "rogue.waistWidth", Least = 1, Most = 2000, Put = (r, v) => r.RogueWaistWidth = v },
        new Row { Path = "rogue.frontShare", Least = 0.02, Most = 0.5, Put = (r, v) => r.RogueFrontShare = v },
        new Row { Path = "rogue.deckInflow", Least = 0, Most = 20, Put = (r, v) => r.RogueDeckInflow = v },
        new Row { Path = "rogue.deckReach", Least = 0, Most = 20, Put = (r, v) => r.RogueDeckReach = v },
        new Row { Path = "rogue.deckSurge", Least = 0, Most = 5, Put = (r, v) => r.RogueDeckSurge = v },
        new Row { Path = "rogue.deckSpray", Least = 0, Most = 50, Put = (r, v) => r.RogueDeckSpray = v },
        new Row { Path = "lightning.reach", Least = 1, Most = 10000, Put = (r, v) => r.LightningReach = v },
        new Row { Path = "lightning.gatherTicks", Least = 1, Most = 3600, Put = (r, v) => r.LightningGatherTicks = Math.Round(v) },
        new Row { Path = "lightning.strikingDistance", Least = 0, Most = 1000, Put = (r, v) => r.LightningStrikingDistance = v },
        new Row { Path = "lightning.standsOver", Least = 0, Most = 1000, Put = (r, v) => r.LightningStandsOver = v },
        new Row { Path = "lightning.knockDown", Least = 0, Most = 1000, Put = (r, v) => r.LightningKnockDown = v },
        new Row { Path = "lightning.jolt", Least = 0, Most = 1000, Put = (r, v) => r.LightningJolt = v },
        new Row { Path = "lightning.throwsDownOver", Least = 0, Most = 100, Put = (r, v) => r.LightningThrowsDownOver = v },
        new Row { Path = "lightning.sideFlash", Least = 0, Most = 100, Put = (r, v) => r.LightningSideFlash = v },
        new Row { Path = "lightning.joltSeconds", Least = 0, Most = 60, Put = (r, v) => r.LightningJoltSeconds = v },
        new Row { Path = "iceberg.reach", Least = 1, Most = 10000, Put = (r, v) => r.IcebergReach = v },
        new Row { Path = "iceberg.length", Least = 1, Most = 2000, Put = (r, v) => r.IcebergLength = v },
        new Row { Path = "iceberg.width", Least = 1, Most = 2000, Put = (r, v) => r.IcebergWidth = v },
        new Row { Path = "iceberg.top", Least = 0.5, Most = 500, Put = (r, v) => r.IcebergTop = v },
        new Row { Path = "iceberg.keel", Least = 0.5, Most = 1000, Put = (r, v) => r.IcebergKeel = v },
        new Row { Path = "iceberg.spurDepth", Least = 0, Most = 50, Put = (r, v) => r.IcebergSpurDepth = v },
        new Row { Path = "iceberg.spurReach", Least = 0, Most = 200, Put = (r, v) => r.IcebergSpurReach = v },
        new Row { Path = "iceberg.riseSeconds", Least = 0, Most = 600, Put = (r, v) => r.IcebergRiseSeconds = v },
        new Row { Path = "iceberg.clearOf", Least = 0, Most = 1000, Put = (r, v) => r.IcebergClearOf = v },
        new Row { Path = "iceberg.driftShare", Least = 0, Most = 1, Put = (r, v) => r.IcebergDriftShare = v },
        new Row { Path = "iceberg.lastsSeconds", Least = 1, Most = 36000, Put = (r, v) => r.IcebergLastsSeconds = v },
        new Row { Path = "iceberg.cracksFrom", Least = 0, Most = 36000, Put = (r, v) => r.IcebergCracksFrom = v },
        new Row { Path = "iceberg.sinkSeconds", Least = 0.1, Most = 3600, Put = (r, v) => r.IcebergSinkSeconds = v },
        new Row { Path = "iceberg.pieces", Least = 1, Most = 12, Put = (r, v) => r.IcebergPieces = Math.Round(v) },
        new Row { Path = "iceberg.growlers", Least = 0, Most = 200, Put = (r, v) => r.IcebergGrowlers = Math.Round(v) },
        new Row { Path = "iceberg.growlersWithin", Least = 0, Most = 2000, Put = (r, v) => r.IcebergGrowlersWithin = v },
        new Row { Path = "iceberg.ringHeight", Least = 0, Most = 100, Put = (r, v) => r.IcebergRingHeight = v },
        new Row { Path = "iceberg.ringLength", Least = 0.5, Most = 1000, Put = (r, v) => r.IcebergRingLength = v },
        new Row { Path = "iceberg.calveHeight", Least = 0, Most = 100, Put = (r, v) => r.IcebergCalveHeight = v },
        new Row { Path = "iceberg.bounce", Least = 0, Most = 1, Put = (r, v) => r.IcebergBounce = v },
        new Row { Path = "iceberg.throwsDownOver", Least = 0, Most = 100, Put = (r, v) => r.IcebergThrowsDownOver = v },
        new Row { Path = "iceberg.most", Least = 1, Most = 50, Put = (r, v) => r.IcebergMost = Math.Round(v) },
        new Row { Path = "tear.radius", Least = 0, Most = 50, Put = (r, v) => r.TearRadius = v },
    };

    public static IEnumerable<string> Names
    {
        get
        {
            foreach (var row in Rows) yield return row.Path;
        }
    }

    public static StrikeRules FromJson(string text)
    {
        var numbers = new Dictionary<string, double>();
        foreach (var (path, v) in StrikeJson.Numbers(text))
        {
            if (numbers.ContainsKey(path)) throw new FormatException($"{FileName}: {path} is given twice");
            numbers[path] = v;
        }
        var rules = new StrikeRules();
        var known = new HashSet<string>();
        foreach (var row in Rows)
        {
            known.Add(row.Path);
            if (!numbers.TryGetValue(row.Path, out double v)) throw new FormatException($"{FileName}: {row.Path} is missing");
            if (double.IsNaN(v) || v < row.Least || v > row.Most) throw new FormatException($"{FileName}: {row.Path} is {v.ToString(CultureInfo.InvariantCulture)}, not between {row.Least.ToString(CultureInfo.InvariantCulture)} and {row.Most.ToString(CultureInfo.InvariantCulture)}");
            row.Put(rules, v);
        }
        foreach (var pair in numbers)
        {
            string path = pair.Key;
            double v = pair.Value;
            if (!path.StartsWith(TearMaterials, StringComparison.Ordinal) || path.Length == TearMaterials.Length) continue;
            if (double.IsNaN(v) || v < 0 || v > 1) throw new FormatException($"{FileName}: {path} is {v.ToString(CultureInfo.InvariantCulture)}, not between 0 and 1");
            rules.tearShares[path.Substring(TearMaterials.Length)] = v;
            known.Add(path);
        }
        foreach (var path in numbers.Keys)
            if (!known.Contains(path)) throw new FormatException($"{FileName}: {path} is not a number the strike knows");
        return rules;
    }
}

public static class StrikeJson
{
    public static List<(string path, double value)> Numbers(string text)
    {
        var output = new List<(string, double)>();
        int at = 0;
        Space(text, ref at);
        Object(text, ref at, "", output);
        Space(text, ref at);
        if (at != text.Length) throw Fault(text, at, "text after the end");
        return output;
    }

    static void Object(string text, ref int at, string prefix, List<(string, double)> output)
    {
        Expect(text, ref at, '{');
        Space(text, ref at);
        if (Peek(text, at) == '}')
        {
            at++;
            return;
        }
        while (true)
        {
            Space(text, ref at);
            string key = Key(text, ref at);
            Space(text, ref at);
            Expect(text, ref at, ':');
            Space(text, ref at);
            string path = prefix.Length == 0 ? key : prefix + "." + key;
            if (Peek(text, at) == '{') Object(text, ref at, path, output);
            else output.Add((path, Number(text, ref at)));
            Space(text, ref at);
            char next = Peek(text, at);
            at++;
            if (next == '}') return;
            if (next != ',') throw Fault(text, at - 1, "a ',' or '}'");
        }
    }

    static string Key(string text, ref int at)
    {
        Expect(text, ref at, '"');
        int start = at;
        while (at < text.Length && text[at] != '"')
        {
            if (text[at] == '\\') throw Fault(text, at, "a plain key");
            at++;
        }
        if (at >= text.Length) throw Fault(text, at, "the key's closing '\"'");
        string key = text.Substring(start, at - start);
        at++;
        return key;
    }

    static double Number(string text, ref int at)
    {
        int start = at;
        while (at < text.Length && "+-0123456789.eE".IndexOf(text[at]) >= 0) at++;
        if (start == at || !double.TryParse(text.Substring(start, at - start), NumberStyles.Float, CultureInfo.InvariantCulture, out double v))
            throw Fault(text, start, "a number or an object");
        return v;
    }

    static char Peek(string text, int at) => at < text.Length ? text[at] : '\0';

    static void Expect(string text, ref int at, char c)
    {
        if (Peek(text, at) != c) throw Fault(text, at, $"'{c}'");
        at++;
    }

    static void Space(string text, ref int at)
    {
        while (at < text.Length && char.IsWhiteSpace(text[at])) at++;
    }

    static FormatException Fault(string text, int at, string wanted) =>
        new FormatException($"{StrikeRules.FileName}: {wanted} at character {at}");
}
