using System.Collections.Generic;
using UnityEngine;

// Where the fish taken on a line are (G03, D2): the sea in squares of Cell, each square's middle fixed by the seed, holding at most one shoal of a kind its water lists (IFishingWater: the bed's depth, the names of the fish there, the biome's, and how many times as likely a shoal is there, the open sea's gathering by its currents, FishGathering), chosen by the seed among the kinds that suit its depth and, for reef fish, a drop-off; a shoal feeds at its kind's hours, shifted each day by the seed, and swims at its kind's depth for the hour. All fixed, only hidden. Plain C#, built in the core.
public interface IFishingWater
{
    float Bed(Vector2 xz);
    IReadOnlyList<string> Fish(Vector2 xz);
    float Gathering(Vector2 xz);
}

public enum WaterShade { Pale, Green, Blue, Deep }

public sealed class LineShoal
{
    public int id, seed;
    public LineFishKind kind;
    public Vector2 at;
    public float radius, bed;

    public const float DayShift = 1.5f;

    public float Shift(int day) => (Seeded.Unit(seed, id, day + 1000) - 0.5f) * DayShift;

    public bool Feeding(float hour, int day) => kind.FeedsAt(hour, Shift(day));

    public float SwimsAt(float hour, int day)
    {
        bool feeding = Feeding(hour, day);
        var w = kind.ways;
        float off = feeding ? w.feedingDepth : w.restingDepth;
        return w.nearBed ? Mathf.Max(0.5f, bed - off) : Mathf.Min(off, bed - 0.5f);
    }

    public bool Holds(Vector2 xz) => (xz - at).magnitude <= radius;
}

public sealed class FishingGrounds
{
    public const float Cell = 50f;
    public const float EdgeStep = 20f, EdgeRise = 4f, EdgeFrom = 2f, EdgeTo = 18f;

    public readonly int seed;
    public readonly IFishingWater water;
    readonly Dictionary<long, LineShoal> cells = new();
    readonly Dictionary<IReadOnlyList<string>, List<LineFishKind>> kindsOf = new();
    static readonly LineShoal Empty = new();

    public FishingGrounds(int seed, IFishingWater water)
    {
        this.seed = seed;
        this.water = water;
    }

    public float Depth(Vector2 xz) => Mathf.Max(0f, -water.Bed(xz));

    public static WaterShade ShadeOf(float depth) => depth < 4f ? WaterShade.Pale : depth < 12f ? WaterShade.Green : depth < 60f ? WaterShade.Blue : WaterShade.Deep;

    public WaterShade Shade(Vector2 xz) => ShadeOf(Depth(xz));

    public bool DropOff(Vector2 xz)
    {
        float d = Depth(xz);
        if (d < EdgeFrom || d > EdgeTo) return false;
        for (int k = 0; k < 4; k++)
        {
            var way = new Vector2(k == 0 ? 1f : k == 1 ? -1f : 0f, k == 2 ? 1f : k == 3 ? -1f : 0f);
            if (Depth(xz + way * EdgeStep) - d > EdgeRise) return true;
        }
        return false;
    }

    public void Near(Vector2 xz, float within, List<LineShoal> into)
    {
        into.Clear();
        float reach = within + 60f;
        int i0 = Mathf.FloorToInt((xz.x - reach) / Cell), i1 = Mathf.FloorToInt((xz.x + reach) / Cell);
        int j0 = Mathf.FloorToInt((xz.y - reach) / Cell), j1 = Mathf.FloorToInt((xz.y + reach) / Cell);
        for (int j = j0; j <= j1; j++)
            for (int i = i0; i <= i1; i++)
            {
                var s = In(i, j);
                if (s != null && (s.at - xz).magnitude - s.radius <= within) into.Add(s);
            }
    }

    public LineShoal In(int i, int j)
    {
        long key = ((long)i << 32) ^ (uint)j;
        if (!cells.TryGetValue(key, out var s))
        {
            s = Make(i, j) ?? Empty;
            cells[key] = s;
        }
        return s == Empty ? null : s;
    }

    public static int CellId(int i, int j) => unchecked(i * 73856093 ^ j * 19349663);

    LineShoal Make(int i, int j)
    {
        int id = CellId(i, j);
        var at = new Vector2((i + 0.2f + 0.6f * Seeded.Unit(seed, id, 1)) * Cell, (j + 0.2f + 0.6f * Seeded.Unit(seed, id, 2)) * Cell);
        float depth = Depth(at);
        if (depth <= 0.5f) return null;
        var names = water.Fish(at);
        if (names == null || names.Count == 0) return null;
        if (!kindsOf.TryGetValue(names, out var kinds)) kindsOf[names] = kinds = LineFishKind.OnALine(names);
        if (kinds.Count == 0) return null;
        bool edge = EdgeNear(at, out var edgeAt);
        float times = water.Gathering(at);
        int first = (int)(Seeded.Unit(seed, id, 3) * kinds.Count);
        for (int n = 0; n < kinds.Count; n++)
        {
            var kind = kinds[(first + n) % kinds.Count];
            var where = kind.ways.edge ? edgeAt : at;
            float d = kind.ways.edge ? Depth(edgeAt) : depth;
            if (!kind.Suits(d, edge)) continue;
            if (Seeded.Unit(seed, id, 10 + System.Array.IndexOf(LineFishKind.All, kind)) >= kind.ways.share * times) continue;
            return new LineShoal { id = id, seed = seed, kind = kind, at = where, radius = kind.ways.radius, bed = d };
        }
        return null;
    }

    bool EdgeNear(Vector2 at, out Vector2 edge)
    {
        edge = at;
        for (float r = 0f; r <= Cell * 0.5f; r += 8f)
        {
            int around = r == 0f ? 1 : 8;
            for (int k = 0; k < around; k++)
            {
                float a = k * Mathf.PI * 0.25f;
                var p = at + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * r;
                if (!DropOff(p)) continue;
                edge = p;
                return true;
            }
        }
        return false;
    }
}

public sealed class PlanWater : IFishingWater
{
    public const float OpenBed = -200f, IslandWaters = 400f, Slope = 0.1f;

    readonly int worldSeed;
    readonly string[] near, open;
    readonly List<IslandPlan> islands = new();
    Vector2 focus;
    bool focused;

    public PlanWater(int worldSeed, IReadOnlyList<string> islandFish, IReadOnlyList<string> openFish)
    {
        this.worldSeed = worldSeed;
        open = new List<string>(openFish).ToArray();
        var all = new List<string>(islandFish);
        foreach (var f in openFish) if (!all.Contains(f)) all.Add(f);
        near = all.ToArray();
    }

    void Look(Vector2 xz)
    {
        if (focused && (xz - focus).magnitude < 300f) return;
        focus = xz;
        focused = true;
        IslandPlan.Near(worldSeed, xz, 300f + IslandWaters, islands);
    }

    public float Bed(Vector2 xz)
    {
        Look(xz);
        float bed = OpenBed;
        foreach (var p in islands)
        {
            float past = (p.centre - xz).magnitude - p.half;
            bed = Mathf.Max(bed, past < 0f ? p.Height(xz) : -p.deep - past * Slope);
        }
        return bed;
    }

    public bool InIslandWaters(Vector2 xz)
    {
        Look(xz);
        return Inside(islands, xz);
    }

    public static bool Inside(List<IslandPlan> islands, Vector2 xz)
    {
        foreach (var p in islands)
            if ((p.centre - xz).magnitude < p.half + IslandWaters) return true;
        return false;
    }

    public IReadOnlyList<string> Fish(Vector2 xz) => InIslandWaters(xz) ? near : open;

    public float Gathering(Vector2 xz) => InIslandWaters(xz) ? 1f : FishGathering.At(worldSeed, World.Of(xz));
}
