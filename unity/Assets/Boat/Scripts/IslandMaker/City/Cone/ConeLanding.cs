using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The plan of the smoking cone's landing quarter (docs/design/studies/city-from-ground/quarters/cone/plan.md): its forty-nine buildings on their terraces (ConeLandingData), its streets (a level one a terrace, each wide where the row below has no roof), the one stair straight up from the quay to the fire temple in eight flights, two lesser stairs either side of it, the cart ramp and the goat ramp, the two roads out by the standing stones, the walk about the temple and round the crater's lip; its squares, greens, fountains and lamps; and the shortest walk between any two of its places along them.
public enum ConeWay { Quay, Stair, Street, Steps, Ramp, Lane, Door, Road }

public readonly struct ConeFlight
{
    public readonly int from;
    public readonly float s, half;
    public readonly bool main;

    public ConeFlight(int from, float s, float half, bool main = false)
    {
        this.from = from;
        this.s = s;
        this.half = half;
        this.main = main;
    }

    public float Head => ConeLandingGround.Backs[from];
    public float Foot => Head + ConeLanding.FlightRun;
}

public sealed class ConePath
{
    public readonly string name;
    public readonly ConeWay kind;
    public readonly Vector2[] line;
    public readonly float half;
    public readonly float[] level;

    public ConePath(string name, ConeWay kind, float half, IEnumerable<Vector2> line, Func<Vector2, float> level)
    {
        this.name = name;
        this.kind = kind;
        this.half = half;
        this.line = line.ToArray();
        this.level = this.line.Select(level).ToArray();
    }
}

public static class ConeLanding
{
    public const string Key = "cone-landing";
    public const float FlightRun = 8.9f, MoleHalf = 3.4f, MoleEnd = 342f, MoleHigh = 1.5f, Edge = 62f;
    public const int FlightSteps = 32, LongSteps = 82;

    public static readonly ConeFlight[] Flights =
    {
        new(0, 0f, 3.2f, true), new(1, 0f, 3.2f, true), new(2, 0f, 3.2f, true), new(3, 0f, 3.2f, true), new(4, 0f, 3.2f, true), new(5, 0f, 3.2f, true),
        new(0, -23.8f, 1.3f), new(1, -26.9f, 1.05f), new(2, -19.7f, 1.15f), new(3, -19.7f, 1.15f), new(4, -19.7f, 1.15f), new(5, -19.7f, 1.15f),
        new(2, 31.4f, 1.3f), new(3, 31.4f, 1.3f), new(4, 31.4f, 1.3f), new(5, 34.6f, 1.3f),
    };

    public static readonly (string name, int terrace, float r, float s, float along, float deep)[] Greens =
    {
        ("the shore green", 1, 259.5f, -50f, 16f, 11f), ("the callers' green", 4, 189f, -54f, 11f, 11f), ("the petrel green", 5, 175.5f, 45f, 17f, 11f),
    };

    public static readonly (string name, int terrace, float r, float s)[] Waters =
    {
        ("the landing trough", 0, 279f, -5.6f), ("the works' trough", 1, 259f, 5.8f), ("the market basin", 2, 232f, -9f), ("the spring street basin", 3, 206.6f, 28.4f), ("the callers' basin", 4, 191.4f, -22.4f), ("the lamplighter's basin", 5, 177.3f, 28.6f), ("the Cold Spring", 6, 154f, -44f), ("the upper basin", 6, 162f, 6.4f),
    };

    public static readonly Vector2 Vane = ConeLandingGround.At(188.6f, 11.4f), MarketTree = ConeLandingGround.At(234.5f, 21f);

    static readonly Lazy<SettlementPlan> plan = new(Made);
    static readonly Lazy<List<ConePath>> paths = new(Laid);

    public static SettlementPlan Settlement() => plan.Value;

    public static List<ConePath> Paths => paths.Value;

    public static ConeHome Home(SettlementBuilding b) => ConeLandingData.All[b.seed];

    static SettlementBuilding Building(int i)
    {
        var h = ConeLandingData.All[i];
        Vector2 at, front;
        float floor;
        if (h.terrace > 6)
        {
            bool temple = h.kit == ConeLandingData.Temple;
            at = temple ? ConeLandingGround.At(ConeLandingGround.PlatformAt - 1f, 0f) : ConeLandingGround.At(90f, h.s);
            front = temple ? ConeLandingGround.Out(100f, 0f) : (ConeLandingGround.At(97f, 0f) - at).normalized;
            floor = ConeLandingGround.Platform;
        }
        else
        {
            float r = ConeLandingGround.Backs[h.terrace] + h.deep * 0.5f;
            at = ConeLandingGround.At(r, h.s * r / (r + h.deep * 0.5f));
            front = ConeLandingGround.Out(r, h.s * r / (r + h.deep * 0.5f));
            floor = ConeLandingGround.Level(h.terrace);
        }
        return new SettlementBuilding(at, front, h.wide, h.deep, floor, 5f, 0.5f, ConePen.Lava, ConePen.Pumice, false, false, i, new SettlementHousehold(h.people > 0 ? "home" : "works", h.name, h.people > 0, CottageTrade.Fisher, h.terrace == 6 ? Standing.High : h.kit == ConeLandingData.Hut ? Standing.Low : Standing.Middle), VillageWalling.Rubble, h.kit, h.flipped);
    }

    public static Vector3 World(SettlementBuilding b, Vector3 local)
    {
        if (b.mirrored) local.x = b.wide - local.x;
        return CottageDress.World(b, local);
    }

    static SettlementPlan Made()
    {
        var p = new SettlementPlan(Key);
        for (int i = 0; i < ConeLandingData.All.Length; i++) p.buildings.Add(Building(i));
        foreach (var w in Paths)
        {
            if (w.kind != ConeWay.Door) p.ways.Add((w.line, w.half));
            if (w.kind is ConeWay.Stair or ConeWay.Steps or ConeWay.Quay) p.decks.Add((w.line, w.half, w.level));
        }
        ConeLandingWorks.Lay(p);
        return p;
    }

    public static ITestGround Drawn() => new ConeDrawnGround(new ConeLandingGround(Worn), () => TestGroundVillages.Plan(Key));

    static readonly Lazy<WornLines> trod = new(() => new WornLines(Paths.Where(w => w.kind is ConeWay.Road or ConeWay.Lane).Select(w => (w.line, w.half * 0.8f))));

    static float Worn(float x, float z) => trod.Value.Worn(x, z);

    static IEnumerable<Vector2> Arc(float r, float from, float to, float r1 = -1f)
    {
        int n = Mathf.Max(2, Mathf.CeilToInt(Mathf.Abs(to - from) / 4f));
        for (int k = 0; k <= n; k++) yield return ConeLandingGround.At(r1 < 0f ? r : Mathf.Lerp(r, r1, (float)k / n), Mathf.Lerp(from, to, (float)k / n));
    }

    static readonly string[] Streets = { "the Landing", "Furnace Street", "the Market", "Spring Street", "Lookup Street", "Lamp Street", "High Street" };

    public static float StreetInner(int k) => ConeLandingGround.Backs[k] + (k == 0 ? 11f : k == 1 ? 12.6f : k == 2 ? 11.6f : k == 6 ? 10.4f : 9.6f);

    public static float StreetMiddle(int k) => k == 0 ? 286f : (StreetInner(k) + ConeLandingGround.Front(k)) * 0.5f;

    static List<ConePath> Laid()
    {
        var all = new List<ConePath>();
        Func<Vector2, float> ground = q => ConeLandingGround.HeightAt(q.x, q.y);
        Func<Vector2, float> At(float level) => _ => level;
        Func<Vector2, float> Along(float r0, float h0, float r1, float h1) => q => Mathf.Lerp(h0, h1, Mathf.InverseLerp(r0, r1, ConeLandingGround.Of(q.x, q.y).r));
        IEnumerable<Vector2> Line(float r0, float s0, float r1, float s1) => new[] { ConeLandingGround.At(r0, s0), ConeLandingGround.At(r1, s1) };
        float Level(int k) => ConeLandingGround.Level(k);
        all.Add(new ConePath("the mole", ConeWay.Quay, MoleHalf, Line(MoleEnd, 0f, ConeLandingGround.QuayEdge, 0f), At(MoleHigh)));
        for (int k = 0; k < 7; k++)
        {
            float mid = StreetMiddle(k), half = k == 0 ? 3f : k == 2 ? 3.2f : Mathf.Min(2.4f, (ConeLandingGround.Front(k) - StreetInner(k)) * 0.45f);
            all.Add(new ConePath(Streets[k], ConeWay.Street, half, Arc(mid, -Edge + 2f, Edge - 2f), At(Level(k))));
        }
        for (int i = 0; i < Flights.Length; i++)
        {
            var f = Flights[i];
            string name = f.main ? "the Stair" : f.s < 0f ? "Needle Steps" : "Goat Steps";
            all.Add(new ConePath(name, f.main ? ConeWay.Stair : ConeWay.Steps, f.half, Line(f.Foot, f.s, f.Head, f.s), Along(f.Foot, Level(f.from), f.Head, Level(f.from + 1))));
            all.Add(new ConePath(name, f.main ? ConeWay.Stair : ConeWay.Steps, f.half, Line(StreetMiddle(f.from), f.s, f.Foot, f.s), At(Level(f.from))));
            all.Add(new ConePath(name, f.main ? ConeWay.Stair : ConeWay.Steps, f.half, Line(f.Head, f.s, StreetMiddle(f.from + 1), f.s), At(Level(f.from + 1))));
        }
        all.Add(new ConePath("the Stair", ConeWay.Stair, 3.2f, Line(ConeLandingGround.QuayEdge, 0f, StreetMiddle(0), 0f), At(ConeLandingGround.Landing)));
        float a = ConeLandingGround.FlightLow, b = a - ConeLandingGround.FlightRun, c = b - ConeLandingGround.RestLong, d = c - ConeLandingGround.FlightRun, mid2 = ConeLandingGround.FlightLevel(b);
        all.Add(new ConePath("the Long Flight", ConeWay.Stair, 2.6f, Line(StreetMiddle(6), 0f, a, 0f), At(Level(6))));
        all.Add(new ConePath("the Long Flight", ConeWay.Stair, 2.6f, Line(a, 0f, b, 0f), Along(a, Level(6), b, mid2)));
        all.Add(new ConePath("the Long Flight", ConeWay.Stair, 2.6f, Line(b, 0f, c, 0f), At(mid2)));
        all.Add(new ConePath("the Long Flight", ConeWay.Stair, 2.6f, Line(c, 0f, d, 0f), Along(c, mid2, d, ConeLandingGround.Platform)));
        all.Add(new ConePath("the temple's yard", ConeWay.Lane, 1.6f, Line(d, 0f, 91.8f, 0f), At(ConeLandingGround.Platform)));
        all.Add(new ConePath("the lip", ConeWay.Lane, 1.2f, Enumerable.Range(0, 19).Select(k => TemplePoint(20f, 180f + 20f * k)), At(ConeLandingGround.Platform)));
        foreach (var (inner, outer, from, to, low) in ConeLandingGround.Ramps)
        {
            float r = (inner + outer) * 0.5f;
            all.Add(new ConePath(low == 0 ? "the Cart Ramp" : "the Goat Ramp", ConeWay.Ramp, (outer - inner) * 0.42f, Arc(r, from, to), ground));
            all.Add(new ConePath(low == 0 ? "the Cart Ramp" : "the Goat Ramp", ConeWay.Ramp, 1.5f, new[] { ConeLandingGround.At(r, to), ConeLandingGround.At(inner + 0.3f, to + Mathf.Sign(to) * 2f), ConeLandingGround.At(StreetMiddle(low + 1), Mathf.Sign(to) * (Edge - 2f)) }, At(Level(low + 1))));
            all.Add(new ConePath(low == 0 ? "the Cart Ramp" : "the Goat Ramp", ConeWay.Ramp, 1.5f, Line(StreetMiddle(low), from - Mathf.Sign(to) * 2f, r, from), At(Level(low))));
        }
        foreach (float s in new[] { -1f, 1f }) all.Add(new ConePath(s < 0f ? "the ash road" : "the fern road", ConeWay.Road, 1.8f, Arc(StreetMiddle(2), s * (Edge - 2f), s * 150f, StreetMiddle(2) + 14f), ground));
        for (int i = 0; i < ConeLandingData.All.Length; i++)
        {
            var building = Building(i);
            var h = ConeLandingData.All[i];
            var door = DoorOut(building);
            if (h.terrace > 6)
            {
                all.Add(new ConePath(h.name, ConeWay.Door, 0.7f, new[] { door, h.kit == ConeLandingData.Temple ? ConeLandingGround.At(91.8f, 0f) : ConeLandingGround.At(95.5f, 1f) }, At(ConeLandingGround.Platform)));
                continue;
            }
            var (r, s) = ConeLandingGround.Of(door.x, door.y);
            all.Add(new ConePath(h.name, ConeWay.Door, 0.55f, new[] { door, ConeLandingGround.At(StreetMiddle(h.terrace), s) }, At(Level(h.terrace))));
        }
        foreach (var (name, terrace, r, s, _, _) in Greens) all.Add(new ConePath(name, ConeWay.Lane, 0.9f, Line(StreetMiddle(terrace), s, r, s), At(Level(terrace))));
        foreach (var (name, terrace, r, s) in Waters)
        {
            float short_ = terrace is 0 or 2 || s < -40f ? 2.75f : 1.95f;
            all.Add(new ConePath(name, ConeWay.Lane, 0.6f, Line(StreetMiddle(terrace), s, r + Mathf.Sign(StreetMiddle(terrace) - r) * short_, s), At(Level(terrace))));
        }
        return all;
    }

    public static Vector2 TemplePoint(float reach, float degrees)
    {
        var c = ConeLandingGround.At(ConeLandingGround.PlatformAt - 1f, 0f);
        return c + new Vector2(Mathf.Sin(degrees * Mathf.Deg2Rad), Mathf.Cos(degrees * Mathf.Deg2Rad)) * reach;
    }

    public static float DoorX(ConeHome h) => h.kit == ConeLandingData.House ? ConeHouseKit.DoorAt(h) : h.kit == ConeLandingData.Bath ? 12.5f : h.kit == ConeLandingData.Kilns ? (4.3f + h.wide - 4.1f) * 0.5f : h.wide * 0.5f;

    public static float DoorZ(ConeHome h) => h.kit == ConeLandingData.Temple ? h.deep * 0.5f - ConeTempleKit.Drum - 1.2f : h.kit == ConeLandingData.Tower ? h.deep * 0.5f - 3.2f : -0.7f;

    public static Vector2 DoorOut(SettlementBuilding b)
    {
        var h = Home(b);
        var w = World(b, new Vector3(DoorX(h), 0f, DoorZ(h)));
        return new Vector2(w.x, w.z);
    }

    public static bool Roofed(int terrace, float s, float past = 0f) => ConeLandingData.All.Any(h => h.terrace == terrace && Mathf.Abs(s - h.s) < h.wide * 0.5f + past);

    public static bool Walked(int terrace, float s) => ConeLandingData.All.Any(h => h.terrace == terrace && h.kit == ConeLandingData.House && Mathf.Abs(s - h.s) < h.wide * 0.5f);

    public static bool Climbed(int terrace, float s, float past = 0f) => Flights.Any(f => f.from == terrace && Mathf.Abs(s - f.s) < f.half + past);

    public static readonly (Vector3 at, float reach, float rise, float lean, float dark, float glow)[] Smokes = SmokesOf().ToArray();

    static IEnumerable<(Vector3, float, float, float, float, float)> SmokesOf()
    {
        var c = ConeLandingGround.Middle;
        yield return (new Vector3(c.x, 52f, c.y), 25f, 330f, 0.62f, 0.55f, 1f);
        foreach (int i in Enumerable.Range(0, ConeLandingData.All.Length))
        {
            var h = ConeLandingData.All[i];
            var b = Building(i);
            Vector3 W(float x, float y, float z) { var q = World(b, new Vector3(x, 0f, z)); return new Vector3(q.x, b.floor + y, q.z); }
            if (h.name == "the great glasshouse") yield return (W(h.wide * 0.5f, 14.4f, h.deep * 0.62f), 0.7f, 26f, 0.8f, 0.5f, 0.35f);
            if (h.name == "the forge") yield return (W(h.wide * 0.5f + 1.2f, 9.9f, h.deep * 0.7f), 0.45f, 16f, 0.85f, 0.4f, 0.3f);
            if (h.name == "the pottery") yield return (W(2.1f, 8.1f, h.deep * 0.5f), 0.6f, 20f, 0.85f, 0.35f, 0.25f);
            if (h.name == "the hot spring") yield return (W(12.5f, 8.6f, 4.2f), 0.6f, 11f, 0.7f, 0.95f, 0f);
            if (h.name is "Man's bakery" or "the weaver's house" or "the healer's house" or "the potter's daughter's house" or "the fire-keepers' house") yield return (W(h.wide - 1.15f, 7f, h.deep - 1.05f), 0.28f, 8f, 0.8f, 0.8f, 0f);
        }
    }

    public static (float metres, List<int> through) Walk(Vector2 from, Vector2 to) => ConeWalks.Walk(from, to);
}

public sealed class ConeDrawnGround : ITestGround
{
    readonly ConeLandingGround ground;
    readonly Func<SettlementPlan> plan;

    public ConeDrawnGround(ConeLandingGround ground, Func<SettlementPlan> plan)
    {
        this.ground = ground;
        this.plan = plan;
    }

    public string Key => ConeLanding.Key;
    public float Size => ground.Size;
    public float Water => ground.Water;
    public float WaterAt(float x, float z) => ground.WaterAt(x, z);
    public TestPalette Palette => ground.Palette;
    public float Height(float x, float z) => ground.Height(x, z);
    public TestLook Look(float x, float z, float height, float slope, float hollow) => ground.Look(x, z, height, slope, hollow);
    public float Folded(float v) => v;
    public TestGroundScatter Scatter() => ground.Scatter();
    public float MeshStep => 0.5f;
    public KitMesh Built() => QuarterPieces.Village(plan(), Height, Key);
    public KitMesh Built(KitLevel level) => KitMesh.LaidAs(level, () => QuarterPieces.Village(plan(), Height, Key));
}

public static class ConeWalks
{
    sealed class Net
    {
        public readonly List<Vector2> at = new();
        public readonly List<float> up = new();
        public readonly List<List<(int to, float metres, int path)>> links = new();
    }

    const float Step = 1.5f, Joins = 1.7f;
    static readonly Lazy<Net> net = new(Made);

    public static int Nodes => net.Value.at.Count;

    public static Vector2 Node(int i) => net.Value.at[i];

    static Net Made()
    {
        var n = new Net();
        var ways = ConeLanding.Paths;
        var of = new List<int>();
        for (int w = 0; w < ways.Count; w++)
        {
            int last = -1;
            for (int i = 1; i < ways[w].line.Length; i++)
            {
                float l = Vector2.Distance(ways[w].line[i - 1], ways[w].line[i]);
                int parts = Mathf.Max(1, Mathf.CeilToInt(l / Step));
                for (int k = i == 1 ? 0 : 1; k <= parts; k++)
                {
                    float t = (float)k / parts;
                    n.at.Add(Vector2.Lerp(ways[w].line[i - 1], ways[w].line[i], t));
                    n.up.Add(Mathf.Lerp(ways[w].level[i - 1], ways[w].level[i], t));
                    n.links.Add(new());
                    of.Add(w);
                    int here = n.at.Count - 1;
                    if (last >= 0) Join(n, last, here, w);
                    last = here;
                }
            }
        }
        for (int i = 0; i < n.at.Count; i++)
            for (int j = i + 1; j < n.at.Count; j++)
                if (of[i] != of[j] && Mathf.Abs(n.up[i] - n.up[j]) < 0.8f && (n.at[i] - n.at[j]).sqrMagnitude < Joins * Joins) Join(n, i, j, of[j]);
        return n;
    }

    static void Join(Net n, int a, int b, int path)
    {
        float d = Vector2.Distance(n.at[a], n.at[b]), rise = Mathf.Abs(n.up[a] - n.up[b]), metres = Mathf.Sqrt(d * d + rise * rise) + 0.01f;
        n.links[a].Add((b, metres, path));
        n.links[b].Add((a, metres, path));
    }

    public static int Nearest(Vector2 p)
    {
        int best = 0;
        for (int i = 1; i < net.Value.at.Count; i++)
            if ((net.Value.at[i] - p).sqrMagnitude < (net.Value.at[best] - p).sqrMagnitude) best = i;
        return best;
    }

    public static (float[] metres, int[] before) From(int start)
    {
        var n = net.Value;
        var far = Enumerable.Repeat(float.MaxValue, n.at.Count).ToArray();
        var before = Enumerable.Repeat(-1, n.at.Count).ToArray();
        var open = new SortedSet<(float metres, int at)> { (0f, start) };
        far[start] = 0f;
        while (open.Count > 0)
        {
            var (d, i) = open.Min;
            open.Remove((d, i));
            foreach (var (to, metres, _) in n.links[i])
            {
                if (d + metres >= far[to]) continue;
                open.Remove((far[to], to));
                far[to] = d + metres;
                before[to] = i;
                open.Add((far[to], to));
            }
        }
        return (far, before);
    }

    public static (float metres, List<int> through) Walk(Vector2 from, Vector2 to)
    {
        int a = Nearest(from), b = Nearest(to);
        var (far, before) = From(a);
        var through = new List<int>();
        if (far[b] < float.MaxValue)
            for (int i = b; i >= 0; i = before[i]) through.Add(i);
        through.Reverse();
        return (far[b], through);
    }
}
