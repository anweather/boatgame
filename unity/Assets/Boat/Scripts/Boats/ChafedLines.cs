using System.Collections.Generic;
using UnityEngine;

// The crew's sheets chafing in play (B512, D23): one LineChafe for each sail's sheet of each crewed boat, by her name and the mast it works, its place in the chance book from both (PlaceOf), its strength its own sail's share of her area in a fresh breeze (StrengthOf). The keeper steps each sheet with its pull; a chafed line waiting whose boat is no longer stepped is eased, so its moment passes (as FreakWaves does for a boat left); a renewed line's waiting moment is eased too, so a whole line never parts. Each step says what changed (Told: frayed, straining, parted, held), and a knot or a new line at the village (RenewsAt: tied up within RenewWithin of its hearth) says so as well. The lines are kept and shared as ChafeSaved records (Saved, SavedOf, Load, Shown); a load hands back what the others must be told, the sheets it made whole too, and one who joins a keeper's game leaves their own lines behind (Keeps, #1576). Plain C#, built in the core.
public sealed class ChafedLines
{
    public const float RenewWithin = 90f;

    public enum News { Frayed, Straining, Parted, Held, Knotted, Renewed }

    public struct Hauled
    {
        public string boat;
        public int mast;
        public float strength, pull;
    }

    public struct Told
    {
        public string boat;
        public int mast;
        public News news;
    }

    readonly Dictionary<(string boat, int mast), LineChafe> lines = new();
    readonly List<Told> told = new();
    bool follows;

    public int Count => lines.Count;

    public static long PlaceOf(string boat, int mast)
    {
        ulong h = 1469598103934665603UL ^ 0xB512UL;
        foreach (char c in boat) h = (h ^ c) * 1099511628211UL;
        h = (h ^ (ulong)(mast + 1)) * 1099511628211UL;
        return unchecked((long)(h >> 1));
    }

    public static float StrengthOf(BoatDesign d, int masts) => LineChafe.StrengthOf(d.sailArea / Mathf.Max(1, masts));

    public static bool RenewsAt(Vector3 boat, Vector3 hearth, bool tied) => tied && new Vector2(boat.x - hearth.x, boat.z - hearth.z).magnitude < RenewWithin;

    public LineChafe Find(string boat, int mast) => boat != null && lines.TryGetValue((boat, mast), out var line) ? line : null;

    public LineChafe Of(string boat, int mast, float strength)
    {
        if (!lines.TryGetValue((boat, mast), out var line)) lines[(boat, mast)] = line = new LineChafe(PlaceOf(boat, mast), strength);
        else line.strength = strength;
        return line;
    }

    public bool Frayed(string boat, int mast) => Find(boat, mast) is { } line && line.Frayed && !line.Parted;

    public bool Parted(string boat, int mast) => Find(boat, mast) is { Parted: true };

    public bool Straining(ChanceBook book, string boat, int mast) => book != null && Find(boat, mast) is { } line && !line.Parted && line.Waiting(book);

    public IReadOnlyList<Told> Step(ChanceBook book, IReadOnlyList<Hauled> hauled, double now, float dt)
    {
        told.Clear();
        if (book.IsWaiting && book.Waiting.Kind == ChanceKind.ChafedLine && !Stepped(book.Waiting.place, hauled))
        {
            var left = ByPlace(book.Waiting.place);
            if (book.Step(now, 0f) == ChanceEnd.Passed && left.HasValue) Tell(left.Value.boat, left.Value.mast, News.Held);
        }
        foreach (var h in hauled)
        {
            if (string.IsNullOrEmpty(h.boat)) continue;
            var line = Of(h.boat, h.mast, h.strength);
            bool wasFrayed = line.Frayed, wasWaiting = line.Waiting(book);
            var end = line.Step(book, now, dt, h.pull);
            if (!wasFrayed && line.Frayed) Tell(h.boat, h.mast, News.Frayed);
            if (!wasWaiting && line.Waiting(book)) Tell(h.boat, h.mast, News.Straining);
            if (end == ChanceEnd.Happened) Tell(h.boat, h.mast, News.Parted);
            else if (end == ChanceEnd.Passed && wasWaiting) Tell(h.boat, h.mast, News.Held);
        }
        return told;
    }

    public bool Knot(string boat, int mast) => Find(boat, mast) is { } line && line.Knot();

    public int Renew(ChanceBook book, string boat, double now)
    {
        int renewed = 0;
        foreach (var kv in lines)
        {
            if (kv.Key.boat != boat || !kv.Value.Worn) continue;
            if (book != null && kv.Value.Waiting(book)) book.Step(now, 0f);
            kv.Value.Renew();
            renewed++;
        }
        return renewed;
    }

    public bool Worn(string boat)
    {
        foreach (var kv in lines)
            if (kv.Key.boat == boat && kv.Value.Worn) return true;
        return false;
    }

    public ChafeSaved SavedOf(string boat, int mast)
    {
        var line = Find(boat, mast);
        return new ChafeSaved { boat = boat, mast = mast, chafe = line?.Chafe ?? 0f, parted = line?.Parted ?? false, knots = line?.Knots ?? 0 };
    }

    public List<ChafeSaved> Saved()
    {
        var all = new List<ChafeSaved>();
        foreach (var kv in lines)
            if (kv.Value.Worn) all.Add(SavedOf(kv.Key.boat, kv.Key.mast));
        all.Sort((a, b) => a.boat != b.boat ? string.CompareOrdinal(a.boat, b.boat) : a.mast.CompareTo(b.mast));
        return all;
    }

    public List<ChafeSaved> Load(List<ChafeSaved> saved)
    {
        var worn = Saved();
        lines.Clear();
        if (saved != null)
            foreach (var s in saved) Shown(s);
        var tell = Saved();
        foreach (var w in worn)
            if (Find(w.boat, w.mast) is not { Worn: true }) tell.Add(SavedOf(w.boat, w.mast));
        return tell;
    }

    public void Keeps(bool keeper)
    {
        if (!keeper && !follows) lines.Clear();
        follows = !keeper;
    }

    public void Shown(ChafeSaved s)
    {
        if (string.IsNullOrEmpty(s.boat)) return;
        var line = Find(s.boat, s.mast) ?? Of(s.boat, s.mast, 0f);
        line.Restore(s.chafe, s.parted, s.knots);
    }

    void Tell(string boat, int mast, News news) => told.Add(new Told { boat = boat, mast = mast, news = news });

    static bool Stepped(long place, IReadOnlyList<Hauled> hauled)
    {
        foreach (var h in hauled)
            if (!string.IsNullOrEmpty(h.boat) && PlaceOf(h.boat, h.mast) == place) return true;
        return false;
    }

    (string boat, int mast)? ByPlace(long place)
    {
        foreach (var kv in lines)
            if (kv.Value.place == place) return kv.Key;
        return null;
    }
}
