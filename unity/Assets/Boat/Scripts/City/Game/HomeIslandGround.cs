using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The grown home island as a ground the kit bench and the test grounds' tools can draw (ITestGround), shifted so all of it lies at positive places (Corner): its own heights (IslandPlan), its own palms and forest where the game stands them, less the palms under the flame tree, its beach, turf and trodden ground as a cover to colour by, and the home village (HomeVillageMade) laid on it by the starting village's own laying (HomeVillageLaid.Site moved by the same shift). Fill puts it among the grounds and the settlements under the key home-village.
public sealed class HomeIslandGround : ITestGround
{
    public const float Span = 1740f, TreeClear = 8f;
    public System.Func<Vector2, float> alsoBare;
    public static readonly Vector2 Corner = new(-1180f, -550f);

    static readonly TestPalette colours = new(new Color(0.21f, 0.36f, 0.12f), new Color(0.36f, 0.45f, 0.17f), new Color(0.6f, 0.55f, 0.34f), new Color(0.72f, 0.6f, 0.42f), new Color(0.2f, 0.34f, 0.12f), new Color(0.74f, 0.7f, 0.62f), new Color(0.7f, 0.72f, 0.58f),
        new Color(0.36f, 0.33f, 0.28f), new Color(0.86f, 0.88f, 0.9f), new Color(0.9f, 0.8f, 0.6f));

    readonly IslandPlan island;
    readonly HomeVillagePlan plan;
    readonly WornLines worn;
    readonly float[] coarse;
    const float Step = 2f;
    readonly int n;

    static HomeIslandGround made;

    public static void Fill()
    {
        if (made != null) return;
        HomeVillageLaid.Fill();
        made = new HomeIslandGround(IslandPlan.Home(1));
        HomeVillageMade.Hand(() => made.plan, made);
        var after = new AfterTheStorm(made, false);
        HomeVillageAfter.Hand(after.Village, after, new AfterTheStorm(made, true));
    }

    sealed class AfterTheStorm : ITestGround
    {
        readonly HomeIslandGround was;
        readonly List<TestTree> palms;

        readonly bool inTheEye;

        public AfterTheStorm(HomeIslandGround was, bool inTheEye)
        {
            this.was = was;
            this.inTheEye = inTheEye;
            palms = was.Scatter().trees.FindAll(t => t.species == TestSpecies.Palm);
        }

        public HomeVillageAfter Village(bool eye)
        {
            var standing = palms.ConvertAll(t => (new Vector2(t.foot.x, t.foot.z), t.height));
            var ruin = HomeVillageRuin.Of(was.plan, new HomeRuinStorm { way = RuiningStorm.Way(1), wind = RuiningStorm.WindSpeed }, standing);
            return HomeVillageAfter.Of(was.plan, ruin, eye, standing);
        }

        public string Key => inTheEye ? HomeVillageAfter.EyeKey : HomeVillageAfter.Key;
        public float Size => was.Size;
        public float Water => was.Water;
        public float WaterAt(float x, float z) => was.WaterAt(x, z);
        public float Folded(float v) => v;
        public TestPalette Palette => was.Palette;
        public float Height(float x, float z) => was.Height(x, z);
        public TestLook Look(float x, float z, float height, float slope, float hollow) => was.Look(x, z, height, slope, hollow);

        public TestGroundScatter Scatter()
        {
            var s = was.Scatter();
            var down = (inTheEye ? HomeVillageAfter.Eye : HomeVillageAfter.Morning).ruin.palms.FindAll(p => !inTheEye || !p.second);
            s.trees.RemoveAll(t => t.species == TestSpecies.Palm && down.Exists(p => (p.foot - new Vector2(t.foot.x, t.foot.z)).sqrMagnitude < 0.01f));
            return s;
        }
    }

    public static HomeIslandGround Made
    {
        get
        {
            Fill();
            return made;
        }
    }

    HomeIslandGround(IslandPlan island)
    {
        this.island = island;
        var at = HomeVillageLaid.Site(island);
        var site = HomeVillageSite.Of(at.seed, at.middle - Corner, at.toSea, at.level, at.round, at.dockFrom - Corner, at.dockLength, (x, z) => at.height(x + Corner.x, z + Corner.y));
        foreach (var way in at.keptWays) site.keptWays.Add(way.Select(p => p - Corner).ToArray());
        foreach (var p in at.washUp) site.washUp.Add(p - Corner);
        plan = HomeVillage.Lay(site, HomeVillageLayout.Made);
        n = Mathf.CeilToInt(Span / Step) + 2;
        coarse = new float[n * n];
        LowWork.For(0, n, j =>
        {
            for (int i = 0; i < n; i++) coarse[j * n + i] = island.Height(new Vector2(i * Step, j * Step) + Corner);
        });
        worn = new WornLines(plan.ways.Select(w => (w.line, w.wide * 0.42f)).Concat(plan.site.keptWays.Select(w => (w, 0.6f))));
    }

    public HomeVillagePlan Plan => plan;
    public string Key => HomeVillageMade.Key;
    public float Size => Span;
    public float Water => 0f;
    public float WaterAt(float x, float z) => float.NegativeInfinity;
    public float Folded(float v) => v;
    public TestPalette Palette => colours;

    public float Height(float x, float z)
    {
        var p = new Vector2(x, z);
        if ((p - plan.site.middle).sqrMagnitude < 90f * 90f) return plan.Ground(p);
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

    public TestLook Look(float x, float z, float height, float slope, float hollow)
    {
        if (height < -0.02f) return new TestLook(0.35f, 0f, 0f, 0f, 0f, sand: 0.65f);
        float broken = TestGround.Noise(x / 4f, z / 4f, 8411), broad = TestGround.Noise(x / 17f, z / 17f, 8412), fine = TestGround.Noise(x / 0.7f, z / 0.7f, 8413);
        var p = new Vector2(x, z);
        float off = (p - plan.site.middle).magnitude;
        float sand = Smooth((2.35f + 0.55f * broken + 0.2f * fine - height) / 0.5f);
        float rock = Smooth((slope - 0.95f + 0.2f * broken) / 0.35f);
        float left = Mathf.Max(0f, 1f - sand - rock), trod = 0f;
        if (off < 75f)
        {
            float bare = Mathf.Max(HomeVillageGround.Cleared(plan, p) * (0.85f + 0.3f * fine), Mathf.Max(worn.Worn(x, z), alsoBare == null ? 0f : alsoBare(p)));
            float shade = Mathf.Clamp01(1.25f - Vector2.Distance(p, plan.site.At(HomeVillageWorks.Tree.x, HomeVillageWorks.Tree.y)) / 11f);
            trod = Mathf.Clamp01(Mathf.Max(bare, shade * (0.55f + 0.5f * broken)));
        }
        if (off < 60f)
        {
            foreach (var h in plan.huts)
                if (h.Outside(p) < 0.35f) return new TestLook(0f, 0f, 0f, 1f, 0f);
            var yard = plan.site.Local(p) - new Vector2(11.2f, 7f);
            trod = Mathf.Max(trod, Smooth((4.6f + 0.9f * broken - new Vector2(yard.x, yard.y * 1.1f).magnitude) / 1.6f) * 0.95f);
        }
        float earth = left * trod;
        float shells = 0.35f * earth * Smooth((fine - 0.1f) * 2f);
        return new TestLook(0f, 0f, shells, earth - shells, Mathf.Clamp01((off < 60f ? 0.28f + 0.006f * off : 0.64f) + 0.25f * broad + 0.2f * broken), 0.25f * Mathf.Clamp01(broad), rock, 0f, sand);
    }

    public TestGroundScatter Scatter()
    {
        var s = new TestGroundScatter();
        var tree = plan.site.At(HomeVillageWorks.Tree.x, HomeVillageWorks.Tree.y);
        foreach (var t in PalmGroves.Place(island, 1))
        {
            var foot = island.centre + t.Foot - Corner;
            if (UnderTheTree(foot, tree)) continue;
            s.trees.Add(new TestTree(new Vector3(foot.x, Height(foot.x, foot.y) - 0.1f, foot.y), t.height, t.crown, t.height * 0.03f + 0.08f, t.lean, t.leanTurn, 0.5f + 0.5f * TestGround.Hash(t.number, t.grove, 8421), TestTreeKind.Broadleaf, TestSpecies.Palm, 1f));
        }
        const float step = 8f;
        int m = Mathf.CeilToInt(island.half * 2f / step) + 1;
        var heights = new float[m * m];
        LowWork.For(0, m, j =>
        {
            for (int i = 0; i < m; i++) heights[j * m + i] = island.Height(island.centre + new Vector2(i * step - island.half, j * step - island.half));
        });
        foreach (var t in GrownForest.Place(island, heights, m, step))
        {
            var foot = island.centre + t.Local - Corner;
            if (ForestTrees.Low(t.kind) || foot.x < 0f || foot.y < 0f || foot.x > Span || foot.y > Span) continue;
            s.trees.Add(new TestTree(new Vector3(foot.x, Height(foot.x, foot.y) - 0.2f, foot.y), t.height, t.height * 0.62f, t.girth / 3f, t.lean, t.turn, Mathf.Repeat(t.turn * 7.31f, 1f), TestTreeKind.Broadleaf, TestSpecies.Breadfruit, 1f));
        }
        for (int i = 0; i < 90; i++)
            for (int j = 0; j < 90; j++)
            {
                var p = plan.site.At((i - 45 + 0.8f * TestGround.Hash(i, j, 8431)) * 1.6f, (j - 40 + 0.8f * TestGround.Hash(i, j, 8432)) * 1.6f);
                float h = Height(p.x, p.y), roll = 0.5f + 0.5f * TestGround.Hash(i, j, 8433), big = 0.5f + 0.5f * TestGround.Hash(i, j, 8434);
                if (h < 0.1f || h > 2.4f || roll > 0.13f || plan.Bare(p) > 0.1f) continue;
                s.stones.Add(BiomeGrounds.Stone(new Vector3(p.x, h, p.y), Mathf.Lerp(0.07f, 0.45f, big * big * big), 0.6f, 180f * TestGround.Hash(i, j, 8435), 0.7f + 0.3f * TestGround.Hash(i, j, 8436), i + j));
            }
        return s;
    }

    public static bool UnderTheTree(Vector2 foot, Vector2 tree) => (foot - tree).magnitude < TreeClear;
}
