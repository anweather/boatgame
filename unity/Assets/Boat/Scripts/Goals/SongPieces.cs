// The old song kept in pieces (docs/design/studies/ship-to-the-door.md), behind SongPieces.Flag, a part of -all-new: every city knows its whole tune, and each has kept the words of one line. The city nearest home, where the ship is built, has the line about her sail; the second the last line, the third the stone's, and the fourth and the fifth both the first line, which says which way to go, so four cities of the five are enough and one may be left out. The words of a far city's line live in one singer there, who asks to come home with the crew; only at the village's own fire is a singer's line learned. A crew knows it lacks a line because the fire falls silent where its words should be (Sung), and the village has had the shipwright's line itself from of old (VillageLine), so it falls silent from the first evening; each singer names the nearest city that still has one it wants (Next). SongHeard is what one crew knows, the same for every player, with its text for the save.
using System.Collections.Generic;

public static class SongPieces
{
    public const string Flag = "-song-in-pieces";
    public const int MorningLine = 0, StoneLine = 1, SailLine = 2, EveningLine = 3, Lines = 4, VillageLine = FireSong.Villages;

    public static string[] Words => OldSong.Words;

    static readonly int[] ByNearness = { SailLine, EveningLine, StoneLine, MorningLine };

    public static bool InPlay => CommandLine.Has(Flag);

    public static int Given => (int)CommandLine.Strength(CommandLine.Given, Flag, 0f);

    public static int KeptBy(int citiesNearer) => ByNearness[System.Math.Min(citiesNearer, ByNearness.Length - 1)];

    public static int LineOf(List<SongKeeper> keepers, int place) => keepers.Find(k => k.place == place).line;

    public static List<SongKeeper> Of(IEnumerable<(int place, float metresFromHome)> cities)
    {
        var near = new List<(int place, float metresFromHome)>(cities);
        near.Sort((a, b) => a.metresFromHome != b.metresFromHome ? a.metresFromHome.CompareTo(b.metresFromHome) : a.place.CompareTo(b.place));
        var keepers = new List<SongKeeper>();
        for (int k = 0; k < near.Count; k++) keepers.Add(new SongKeeper(near[k].place, KeptBy(k), k > 0));
        return keepers;
    }
}

public readonly struct SongKeeper
{
    public readonly int place, line;
    public readonly bool comesHome;

    public SongKeeper(int place, int line, bool comesHome)
    {
        this.place = place;
        this.line = line;
        this.comesHome = comesHome;
    }
}

public sealed class SongHeard
{
    readonly List<SongKeeper> keepers;
    readonly bool[] known = new bool[SongPieces.Lines];
    readonly SortedDictionary<int, int> aboard = new();
    readonly List<int> placesAboard = new();
    bool placesKnown;

    public SongHeard(List<SongKeeper> keepers) => this.keepers = keepers;

    public bool Knows(int line) => known[line];

    public int Known
    {
        get
        {
            int n = 0;
            foreach (bool k in known) if (k) n++;
            return n;
        }
    }

    public bool Whole => Known == SongPieces.Lines;

    public bool SaysWhereToSail => known[SongPieces.MorningLine] && known[SongPieces.StoneLine];

    public IReadOnlyDictionary<int, int> Aboard => aboard;

    public List<int> PlacesAboard
    {
        get
        {
            if (placesKnown) return placesAboard;
            placesAboard.Clear();
            placesAboard.AddRange(aboard.Values);
            placesKnown = true;
            return placesAboard;
        }
    }

    bool Wants(SongKeeper k) => !known[k.line] && !aboard.ContainsKey(k.line);

    public SongKeeper? KeeperAt(int place)
    {
        foreach (var k in keepers)
            if (k.place == place) return k;
        return null;
    }

    public SongKeeper? Wanted(int place) => KeeperAt(place) is { } k && Wants(k) ? k : null;

    public bool StaysBehind(int place)
    {
        placesKnown = false;
        foreach (var a in aboard)
            if (a.Value == place) return aboard.Remove(a.Key);
        return false;
    }

    public SongKeeper? Heard(int place)
    {
        foreach (var k in keepers)
        {
            if (k.place != place || !Wants(k)) continue;
            placesKnown = false;
            if (k.comesHome) aboard[k.line] = place;
            else known[k.line] = true;
            return k;
        }
        return null;
    }

    public List<int> CameHome()
    {
        var learned = new List<int>(aboard.Keys);
        foreach (int line in learned) known[line] = true;
        placesKnown = false;
        aboard.Clear();
        return learned;
    }

    public string[] Sung()
    {
        var sung = new string[SongPieces.Lines];
        for (int line = 0; line < sung.Length; line++) sung[line] = known[line] ? SongPieces.Words[line] : null;
        return sung;
    }

    public int Next(int from, System.Func<int, int, float> metresBetween)
    {
        int next = -1;
        float least = float.PositiveInfinity;
        foreach (var k in keepers)
        {
            if (k.place == from || !Wants(k)) continue;
            float metres = metresBetween(from, k.place);
            if (metres >= least) continue;
            least = metres;
            next = k.place;
        }
        return next;
    }

    public string Text()
    {
        var parts = new List<string>();
        for (int line = 0; line < known.Length; line++)
            if (known[line]) parts.Add($"{line}");
        foreach (var a in aboard) parts.Add($"{a.Key}@{a.Value}");
        return string.Join(" ", parts);
    }

    public static SongHeard Read(string text, List<SongKeeper> keepers)
    {
        var heard = new SongHeard(keepers);
        foreach (var part in (text ?? "").Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries))
        {
            var at = part.Split('@');
            if (!int.TryParse(at[0], out int line) || line < 0 || line >= SongPieces.Lines) continue;
            if (at.Length == 1) heard.known[line] = true;
            else if (int.TryParse(at[1], out int place)) (heard.aboard[line], heard.placesKnown) = (place, false);
        }
        return heard;
    }
}
