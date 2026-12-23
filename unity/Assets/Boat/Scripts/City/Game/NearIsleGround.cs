using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The near isle as a ground the kit bench and the test grounds' tools can draw (ITestGround), in the near village's own turn (z to the sea and to home, x the shore's west), shifted so all of it lies at positive places (Fire is where the village's fire stands): the isle's own heights (NearIsle), its own palms as the isles' growth stands them, less those in the village's ways, and the palms planted along the rope walk; its sand, turf, trodden ground and clay to colour by; and the lines where the sea breaks on its reef, white on the windward side. Fill puts it among the grounds and the settlements under the key near-village.
public sealed class NearIsleGround : ITestGround
{
    public const float Span = 700f, Step = 1f;
    public const int Seed = 1;
    public static readonly Vector2 Fire = new(350f, 484f);

    static readonly TestPalette colours = new(new Color(0.24f, 0.4f, 0.14f), new Color(0.44f, 0.5f, 0.2f), new Color(0.62f, 0.58f, 0.36f), new Color(0.74f, 0.63f, 0.46f), new Color(0.2f, 0.34f, 0.12f), new Color(0.8f, 0.77f, 0.7f), new Color(0.72f, 0.78f, 0.66f),
        new Color(0.4f, 0.37f, 0.31f), new Color(0.9f, 0.91f, 0.92f), new Color(0.81f, 0.74f, 0.58f));

    readonly NearIsle isle = NearIsle.Isle;
    readonly HomeVillagePlan plan;
    readonly WornLines worn;
    readonly float[] coarse;
    readonly int n;
    readonly List<(Vector2[] line, float wide)> breaks = new();
    static NearIsleGround made;

    public static void Fill()
    {
        if (made != null) return;
        made = new NearIsleGround();
        NearVillageMade.Hand(() => made.plan, made, () => made.breaks, Home);
    }

    public static NearIsleGround Made
    {
        get
        {
            Fill();
            return made;
        }
    }

    static IEnumerable<(Vector3 a, Vector3 b, Vector3 c, Color colour)> Home()
    {
        HomeIslandGround.Fill();
        var home = HomeIslandGround.Made;
        var site = NearIsle.Isle.site;
        Vector2 Seen(Vector2 p) => site.ToSite(p + HomeIslandGround.Corner - IslandPlan.NearIsleCentre) + Fire;
        const float step = 20f;
        int n = Mathf.FloorToInt(home.Size / step);
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
            {
                Vector3 At(int x, int y)
                {
                    var p = new Vector2(x, y) * step;
                    var s = Seen(p);
                    return new Vector3(s.x, home.Height(p.x, p.y), s.y);
                }
                Vector3 a = At(i, j), b = At(i + 1, j), c = At(i + 1, j + 1), d = At(i, j + 1);
                if (Mathf.Max(Mathf.Max(a.y, b.y), Mathf.Max(c.y, d.y)) < 0f) continue;
                var colour = a.y < 3f ? colours.sand : a.y > 120f ? colours.rock : colours.lush;
                yield return (a, b, c, colour);
                yield return (a, c, d, colour);
            }
    }

    sealed class Shifted : ISettlementGround
    {
        readonly ISettlementGround of;
        public Shifted(ISettlementGround of) => this.of = of;
        public int Seed => of.Seed;
        public SettlementBounds Bounds => new(of.Bounds.min + Fire, of.Bounds.max + Fire);
        public float Water => of.Water;
        public float Height(float x, float z) => NearIsle.Isle.Height(NearIsle.Isle.site.ToIsland(new Vector2(x, z) - Fire));
        public Vector2 Weather => of.Weather;
        public float WaterAt(float x, float z) => of.WaterAt(x - Fire.x, z - Fire.y);
        public bool Wet(float x, float z) => of.Wet(x - Fire.x, z - Fire.y);
        public TestLook Look(float x, float z) => of.Look(x - Fire.x, z - Fire.y);
        public SiteMarks Marks { get; init; }
    }

    static SiteMarks Marks() => new SiteMarks().Point(NearVillage.Fire, Fire).Point(NearVillage.SeaWay, Vector2.up).Number(NearVillage.Level, NearVillageGround.Level).Number(NearVillage.Round, NearVillageGround.Round)
        .Point(NearVillage.Landing, Fire + new Vector2(0f, NearVillageGround.Shore - 4f)).Point(NearVillage.Pans, Fire + NearVillageGround.Pans);

    NearIsleGround()
    {
        plan = NearVillageMade.Lay(new Shifted(isle.VillageGround(Seed)) { Marks = Marks() });
        n = Mathf.CeilToInt(Span / Step) + 2;
        coarse = new float[n * n];
        _ = isle.Height(Vector2.zero);
        LowWork.For(0, n, j =>
        {
            for (int i = 0; i < n; i++) coarse[j * n + i] = isle.Height(ToIsle(new Vector2(i, j) * Step));
        });
        worn = new WornLines(plan.ways.Select(w => (w.line, w.wide * 0.42f)));
        Breaks();
    }

    Vector2 ToIsle(Vector2 p) => isle.site.ToIsland(p - Fire);

    public HomeVillagePlan Plan => plan;
    public string Key => NearVillageMade.Key;
    public float Size => Span;
    public float Water => 0f;
    public float WaterAt(float x, float z) => float.NegativeInfinity;
    public float Folded(float v) => v;
    public TestPalette Palette => colours;

    public float Height(float x, float z)
    {
        var p = new Vector2(x, z);
        if ((p - Fire).sqrMagnitude < 75f * 75f) return plan.Ground(p);
        float u = Mathf.Clamp(x / Step, 0f, n - 1.001f), v = Mathf.Clamp(z / Step, 0f, n - 1.001f);
        int i = (int)u, j = (int)v;
        u -= i;
        v -= j;
        return Mathf.Lerp(Mathf.Lerp(coarse[j * n + i], coarse[j * n + i + 1], u), Mathf.Lerp(coarse[(j + 1) * n + i], coarse[(j + 1) * n + i + 1], u), v);
    }

    static float Smooth(float v)
    {
        v = Mathf.Clamp01(v);
        return v * v * (3f - 2f * v);
    }

    static float Within(Vector2 p, float u0, float v0, float u1, float v1, float edge) => Smooth(Mathf.Min(Mathf.Min(p.x - u0, u1 - p.x), Mathf.Min(p.y - v0, v1 - p.y)) / edge);

    public TestLook Look(float x, float z, float height, float slope, float hollow)
    {
        float broken = TestGround.Noise(x / 4f, z / 4f, 8451), broad = TestGround.Noise(x / 17f, z / 17f, 8452), fine = TestGround.Noise(x / 0.7f, z / 0.7f, 8453);
        if (height < -0.02f)
        {
            bool reef = height > -0.75f && (new Vector2(x, z) - Fire - NearIsleFinds.Middle).magnitude > 190f;
            return reef ? new TestLook(0.35f + 0.3f * broken, 0f, 0.2f, 0f, 0f, rock: 0.35f - 0.3f * broken) : new TestLook(0.15f, 0f, 0f, 0f, 0f, sand: 0.85f);
        }
        var p = new Vector2(x, z);
        var at = p - Fire;
        float sand = Smooth((2.05f + 0.5f * broken + 0.2f * fine - height) / 0.5f);
        float rock = Smooth((slope - 0.7f + 0.2f * broken) / 0.3f);
        float pans = Within(at, -46.5f, -14.5f, -26.8f, 29.5f, 1.6f);
        float beds = Mathf.Max(Within(at, 42.6f, -23.6f, 57.6f, -9.6f, 1.2f) * 0.75f, Mathf.Max(Within(at, 26.8f, -22.2f, 39.2f, -11.8f, 0.8f), Within(at, 43.4f, -7.8f, 55.6f, 3.6f, 0.8f)) * 0.8f);
        sand *= 1f - pans;
        float left = Mathf.Max(0f, 1f - sand - rock), trod = Mathf.Max(pans, beds);
        if (at.magnitude < 80f)
        {
            foreach (var h in plan.huts)
                if (h.Outside(p) < 0.35f) return new TestLook(0f, 0f, 0f, 1f, 0f);
            trod = Mathf.Max(trod, HomeVillageGround.Cleared(plan, p) * (0.85f + 0.3f * fine));
            var green = at - NearVillageMade.Green;
            trod = Mathf.Max(trod, Smooth((3.6f + 0.8f * broken - green.magnitude) / 1.4f) * 0.9f);
        }
        trod = Mathf.Clamp01(Mathf.Max(trod, worn.Worn(x, z)));
        float earth = left * trod, shells = 0.3f * earth * Smooth((fine - 0.1f) * 2f) * (1f - pans) * (1f - beds);
        float high = Smooth((height - 14f) / 7f);
        return new TestLook(0f, 0f, shells, earth - shells, Mathf.Clamp01(0.5f - 0.35f * high + 0.25f * broad + 0.2f * broken), 0.3f * Mathf.Clamp01(broad) + 0.45f * high, rock, 0f, sand);
    }

    bool Clear(Vector2 foot, float height)
    {
        var at = foot - Fire;
        float lean = 1f + 0.12f * height;
        if (at.magnitude < HomeVillage.FireClear + 3f || plan.ways.Exists(w => w.Distance(foot) < w.wide * 0.5f + 1.1f)) return false;
        if (plan.huts.Exists(h => h.Outside(foot) < 2.6f) || plan.pieces.Exists(p => p.Outside(foot) < 2.5f) || plan.shore.Exists(s => s.Outside(foot) < 1.5f)) return false;
        bool In(float u0, float v0, float u1, float v1) => at.x > u0 - lean && at.x < u1 + lean && at.y > v0 - lean && at.y < v1 + lean;
        if (In(-46f, -20f, -26f, 30f) || In(26f, -23f, 58f, 4f) || In(-43f, -35f, 23f, -24f) || In(6.5f, 18f, 16.5f, 25f) || In(-7f, 5f, 8f, 46f) || In(-22f, -66f, 24f, -36f) || (at - NearVillageMade.Green).magnitude < 5f || (at - NearVillageMade.Well).magnitude < 4f) return false;
        if ((at - NearVillageMade.Summit).magnitude < 17f) return false;
        foreach (float bearing in new[] { NearIsleFinds.RaftBearing, NearIsleFinds.ShellsBearing, NearIsleFinds.ClamBearing, NearIsleFinds.HammockBearing })
            if ((at - NearIsleFinds.Ashore(plan, bearing, 1.2f)).magnitude < 9.5f) return false;
        return true;
    }

    public TestGroundScatter Scatter()
    {
        var s = new TestGroundScatter();
        void Palm(Vector2 foot, float height, float crown, float lean, float turn, int k) =>
            s.trees.Add(new TestTree(new Vector3(foot.x, Height(foot.x, foot.y) - 0.12f, foot.y), height, crown, height * 0.03f + 0.08f, lean, turn, 0.5f + 0.5f * TestGround.Hash(k, k / 7, 8461), TestTreeKind.Broadleaf, TestSpecies.Palm, 1f));
        int k = 0;
        foreach (var tile in IslandGrowth.For(isle.shape, new IslandSites(), Seed, WorldSites.WeatherFrom(Seed)).Every())
            foreach (var p in tile.palms)
            {
                k++;
                var foot = isle.site.ToSite(p.Foot) + Fire;
                if (!Clear(foot, p.height)) continue;
                float turn = p.leanTurn * Mathf.Rad2Deg + NearIsle.HomeBearing + 180f;
                Palm(foot, p.height, 2.5f + 0.13f * p.height, Mathf.Min(0.3f * p.height, p.lean * p.height * 0.3f), turn, k);
            }
        foreach (var at in NearVillageWorks.WalkPalms) Palm(at + Fire, 8.4f + 1.8f * TestGround.Hash(k, 3, 8463), 3.6f, 0.9f, at.y < -30f ? 0f : 180f, k++);
        foreach (var (u, v, h, turn) in new[] { (-13.5f, 27.5f, 8.8f, 20f), (-15.6f, 29.4f, 7.2f, 330f), (23.4f, 26.5f, 9.2f, 40f), (25.4f, 28.4f, 6.8f, 350f), (21.8f, 17.6f, 9.6f, 60f), (-22.4f, 24.8f, 9f, 300f), (29.6f, 4f, 9.4f, 30f), (31.5f, 6.3f, 7.4f, 80f), (-9.6f, -5.1f, 9.8f, 250f) })
            Palm(new Vector2(u, v) + Fire, h, 3.5f, 0.26f * h, turn, k++);
        for (int i = 0; i < 260; i++)
            for (int j = 0; j < 260; j++)
            {
                float a = TestGround.Hash(i, j, 8471), roll = 0.5f + 0.5f * TestGround.Hash(i, j, 8473), big = 0.5f + 0.5f * TestGround.Hash(i, j, 8474);
                if (roll > 0.075f) continue;
                var p = Fire + NearIsleFinds.Middle + new Vector2((i - 130 + a) * 1.5f, (j - 130 + TestGround.Hash(i, j, 8472)) * 1.5f);
                float h = Height(p.x, p.y);
                if (h < 0.15f || h > 2.1f || worn.Worn(p.x, p.y) > 0.05f || plan.huts.Exists(o => o.Outside(p) < 1f)) continue;
                var off = p - Fire;
                bool windward = Vector2.Dot((off - NearIsleFinds.Middle).normalized, HomeVillageSite.Compass(290f)) > 0.55f;
                s.stones.Add(BiomeGrounds.Stone(new Vector3(p.x, h, p.y), Mathf.Lerp(0.07f, windward ? 0.8f : 0.4f, big * big * big), 0.6f, 180f * TestGround.Hash(i, j, 8475), 0.7f + 0.3f * TestGround.Hash(i, j, 8476), i + j));
            }
        return s;
    }

    void Breaks()
    {
        var middle = Fire + NearIsleFinds.Middle;
        Vector2? Edge(float bearing, float past, float under)
        {
            var way = HomeVillageSite.Compass(bearing);
            for (float r = 340f; r > 205f; r -= 1f)
            {
                var p = middle + way * r;
                if (p.x < 0f || p.y < 0f || p.x > Span || p.y > Span || Height(p.x, p.y) < under) continue;
                return middle + way * (r + past);
            }
            return null;
        }
        void Line(float past, float wide, float share, int salt)
        {
            var run = new List<Vector2>();
            void Close()
            {
                if (run.Count > 3) breaks.Add((run.ToArray(), wide));
                run = new List<Vector2>();
            }
            for (float a = 0f; a <= 360f; a += 0.7f)
            {
                float windward = Mathf.Clamp01(0.62f + 0.75f * Mathf.Cos((a - 292f) * Mathf.Deg2Rad));
                bool here = 0.5f + 0.5f * TestGround.Noise(a / 5f, salt * 3.1f, 8481) < share * windward + 0.08f;
                var p = here ? Edge(a, past, -1f) : null;
                bool gap = p is { } q && Mathf.Abs(q.x - Fire.x) < NearIsleFinds.GapHalf && q.y > Fire.y + 100f;
                if (p == null || gap || run.Count > 0 && (p.Value - run[^1]).magnitude > 9f) Close();
                if (p != null && !gap) run.Add(p.Value);
            }
            Close();
        }
        Line(1.5f, 2.6f, 1f, 1);
        Line(-3f, 3.4f, 0.9f, 2);
        Line(-9f, 2.2f, 0.7f, 3);
        Line(7f, 1.5f, 0.6f, 4);
    }
}
