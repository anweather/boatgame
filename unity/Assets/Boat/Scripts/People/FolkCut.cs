using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What one of a great city's people wears (#566): which outfit, which of its looks, and whether the hat is left at home; and the outfits of a whole crowd handed out so that no two of one cut (the same outfit, both with a hat or both without) stand within Apart of each other wherever the day puts them (Handed): whoever stands among most others chooses first, a trade's own clothes before another's. Those of one age and no hat to take off can run out of cuts; then they stay, each in cloth as unlike the others' as their place has (three children side by side in three colours). Worked out from places alone, so it is the same on every machine.
public readonly struct FolkCut
{
    public const float Apart = 6f;
    const float Tells = 50f;

    public readonly int build, look;
    public readonly bool bare;

    public FolkCut(int build, int look, bool bare = false) => (this.build, this.look, this.bare) = (build, look, bare);

    public static FolkCut Of(CityWardrobe w, in FolkAsked p)
    {
        if (p.outfit == null && p.wears == null) return CityActs.Outfit(w, p.who, p.age, p.trade, p.poor) is var (build, look) ? new FolkCut(build, look) : default;
        return new FolkCut(Own(w, p)[0], CityActs.LookOf(p.who, p.poor));
    }

    static List<int> Own(CityWardrobe w, FolkAsked p)
    {
        if (p.outfit != null && w.builds.FindIndex(b => b.name == p.outfit) is var own && own >= 0) return new List<int> { own };
        var may = CityActs.Wearable(w, p.who, p.age, p.trade);
        if (p.wears is not { } cloth) return may;
        float Off(int b)
        {
            var row = w.builds[b].looks[0];
            float Far(Color32 c) => Mathf.Abs(c.r - cloth.r) + Mathf.Abs(c.g - cloth.g) + Mathf.Abs(c.b - cloth.b);
            return Mathf.Min(Far(row.upper ?? row.crew), Far(row.lower ?? row.crew) + 20f);
        }
        return may.OrderBy(Off).Take(2).ToList();
    }

    static bool HasAHat(CityWardrobe.Build b) => !b.loaded && b.hatted;

    static (int, int) Cell(Vector3 at) => (Mathf.FloorToInt(at.x / Apart), Mathf.FloorToInt(at.z / Apart));

    static IEnumerable<FolkAsked> Round(Dictionary<(int, int), List<FolkAsked>> cells, Vector3 at)
    {
        var (x, z) = Cell(at);
        for (int k = 0; k < 9; k++)
            if (cells.TryGetValue((x + k % 3 - 1, z + k / 3 - 1), out var near))
                foreach (var q in near) yield return q;
    }

    static void Beside(IReadOnlyList<FolkAsked> all, Dictionary<int, FolkAsked> who, Dictionary<int, HashSet<int>> beside)
    {
        var cells = new Dictionary<(int, int), List<FolkAsked>>();
        foreach (var p in all)
        {
            if (!cells.TryGetValue(Cell(p.at), out var here)) cells[Cell(p.at)] = here = new List<FolkAsked>();
            here.Add(p);
        }
        foreach (var p in all)
        {
            who.TryAdd(p.who, p);
            beside.TryAdd(p.who, new HashSet<int>());
            foreach (var q in Round(cells, p.at))
                if (q.who != p.who && (q.at - p.at).sqrMagnitude < Apart * Apart) beside[p.who].Add(q.who);
        }
    }

    public static Dictionary<int, FolkCut> Handed(CityWardrobe w, IEnumerable<IReadOnlyList<FolkAsked>> moments)
    {
        var who = new Dictionary<int, FolkAsked>();
        var beside = new Dictionary<int, HashSet<int>>();
        foreach (var all in moments) Beside(all, who, beside);
        var cuts = new Dictionary<int, FolkCut>();
        foreach (int id in who.Keys.OrderByDescending(k => beside[k].Count).ThenBy(k => k)) cuts[id] = Best(w, who[id], beside[id].Where(k => cuts.ContainsKey(k)).Select(k => cuts[k]).ToList());
        return cuts;
    }

    static FolkCut Best(CityWardrobe w, FolkAsked p, List<FolkCut> worn)
    {
        var own = Own(w, p);
        var any = p.outfit != null ? own : own.Concat(CityActs.Wearable(w, p.who, p.age, null)).Distinct().ToList();
        int first = p.poor ? CityWardrobe.Better : 0, looks = p.poor ? CityWardrobe.Looks - CityWardrobe.Better : CityWardrobe.Better, look = CityActs.LookOf(p.who, p.poor);
        float Same(FolkCut a, FolkCut o) => a.look == o.look ? 1f : 1f / (1f + CityWardrobe.Off(w.builds[a.build].looks[a.look], w.builds[o.build].looks[o.look]) / Tells);
        float Alike(FolkCut a) => (own.Contains(a.build) ? 0f : 1f) + (a.bare ? 0.6f : 0f) + (a.look == look ? 0f : 0.2f) + 0.5f * Seeded.Unit(p.who, a.build, 5663) + worn.Where(o => o.build == a.build).Sum(o => (o.bare != a.bare ? 1.2f : 100f) + 60f * Same(a, o));
        return any.SelectMany(b => Enumerable.Range(first, looks).SelectMany(l => HasAHat(w.builds[b]) ? new[] { new FolkCut(b, l), new FolkCut(b, l, true) } : new[] { new FolkCut(b, l) })).OrderBy(Alike).First();
    }
}
