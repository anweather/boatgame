using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// A generated island tells the game what its ground looks like (K16): the biome's look of each of its grounds, and of the ground at a point, through the islands' plan's face for made ground, so the raising and the far view can colour it by its biome without knowing the island maker.
[NonParallelizable, Property("Alone", "puts the made islands in place of the hand-made ones (IslandPlan.Source), which every island fixture reads")]
public class MadeLookTests
{
    [TearDown]
    public void Stop() => MadeIslands.Stop();

    [Test]
    public void TheGreenDownsTellTheirBiomesLooks()
    {
        MadeIslands.Use();
        var city = new Vector2(-11471f, 18858f);
        var near = new List<IslandPlan>();
        IslandPlan.Near(1, city, 100f, near);
        var plan = near.Find(p => (p.centre - city).magnitude < 1f);
        Assert.That(plan, Is.Not.Null);
        var ground = (MadeGround)(plan.made is BrookGround brooks ? brooks.before : plan.made);
        var biome = ground.shape.recipe.biome;
        Assert.That(ground.Look(MadeLook.Beach), Is.EqualTo(biome.beach.colour));
        Assert.That(ground.Look(MadeLook.Low), Is.EqualTo(biome.low.colour));
        Assert.That(ground.Look(MadeLook.High), Is.EqualTo(biome.Look(IslandGround.High).colour));
        Assert.That(ground.Look(MadeLook.Cliff), Is.EqualTo(biome.Look(IslandGround.Cliff).colour));
        Assert.That(ground.LookAt(new Vector2(plan.half + 3000f, 0f)), Is.EqualTo(Biomes.DeepWater.colour));
        var land = new HashSet<Color>();
        foreach (IslandGround g in System.Enum.GetValues(typeof(IslandGround)))
            if (g != IslandGround.Deep && g != IslandGround.Shallows && g != IslandGround.Reef) land.Add(biome.Look(g).colour);
        Assert.That(land, Does.Contain(ground.LookAt(Vector2.zero)), "the island's middle is one of its biome's land looks");
        Assert.That(ground.Peak, Is.GreaterThan(1f));
    }

    [Test]
    public void TheDownsGrassIsTonedAndItsChalkKeptWhite()
    {
        var downs = Biomes.All.First(b => b.id == "downs");
        foreach (var green in new[] { downs.low, downs.mid, downs.high })
        {
            var toned = MadeLooks.Toned(green.colour);
            var was = green.colour.linear;
            Assert.That(MadeLooks.Pale(green.colour), Is.False, green.name);
            Assert.That(Bright(toned), Is.EqualTo(Bright(was) * MadeLooks.TonedBright).Within(1e-4f), green.name);
            Assert.That(Spread(toned), Is.EqualTo(Spread(was) * MadeLooks.TonedBright * MadeLooks.TonedColour).Within(1e-4f), green.name);
            Assert.That(MadeLooks.Grained(MadeLook.Low, green.colour), Is.True, green.name);
        }
        foreach (var white in new[] { downs.cliff, downs.road })
        {
            Assert.That(MadeLooks.Pale(white.colour), Is.True, white.name);
            Assert.That(MadeLooks.Toned(white.colour), Is.EqualTo(white.colour.linear), white.name);
            Assert.That(MadeLooks.Grained(MadeLook.Cliff, white.colour), Is.False, white.name);
        }
        Assert.That(MadeLooks.Grained(MadeLook.Beach, downs.low.colour), Is.False, "the beach");
        Assert.That(MadeLooks.Grained(MadeLook.Lake, downs.low.colour), Is.False, "a lake");
        var pale = Biomes.All.SelectMany(b => new[] { b.low, b.mid, b.high, b.cliff, b.road }).Where(g => g != null && MadeLooks.Pale(g.colour)).Select(g => g.name).ToList();
        TestContext.Out?.WriteLine($"kept white: {string.Join(", ", pale)}");
    }

    [Test]
    public void TheBladesTakeTheGroundsLook()
    {
        MadeIslands.Use();
        var city = new Vector2(-11471f, 18858f);
        var near = new List<IslandPlan>();
        IslandPlan.Near(1, city, 100f, near);
        var plan = near.Find(p => (p.centre - city).magnitude < 1f);
        var ground = (MadeGround)(plan.made is BrookGround brooks ? brooks.before : plan.made);
        int grained = 0, tried = 0;
        foreach (var at in new[] { new Vector2(plan.half * 0.3f, 0f), new Vector2(0f, -plan.half * 0.3f), new Vector2(-plan.half * 0.3f, plan.half * 0.2f) })
            foreach (var (local, look) in BladeLooks(plan, at))
            {
                var drawn = MadeLooks.Drawn(ground, local, out _, out _);
                Assert.That(look, Is.EqualTo(new Vector4(drawn.r, drawn.g, drawn.b, drawn.a)), $"the blades' look at {local}");
                tried++;
                if (drawn.a > 1.5f) grained++;
            }
        TestContext.Out?.WriteLine($"{tried} blade points on {ground.shape.recipe.biome.id}, {grained} in a toned look");
        Assert.That(tried, Is.GreaterThan(0));
        Assert.That(grained, Is.GreaterThan(tried / 2), "most of the grass stands on a toned look");
        MadeIslands.Stop();
        var home = IslandPlan.Home(1);
        var homeLooks = BladeLooks(home, new Vector2(home.half * 0.2f, 0f));
        Assert.That(homeLooks.Count, Is.GreaterThan(0));
        Assert.That(homeLooks.All(l => l.look.Equals(Vector4.zero)), "the hand-made islands' blades keep their own colours");
    }

    static List<(Vector2 local, Vector4 look)> BladeLooks(IslandPlan plan, Vector2 at)
    {
        int n = plan.GridPoints(out float step);
        var heights = new float[n * n];
        var colors = new Color32[n * n];
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                heights[j * n + i] = plan.Shape(plan.centre + new Vector2(-plan.half + i * step, -plan.half + j * step), out _, out _, out _);
                colors[j * n + i] = new Color32(0, 0, 0, 255);
            }
        var patch = GrassPlan.Near(plan, heights, colors, n, step, plan.centre + at, GrassPlan.Reach);
        Assert.That(patch.looks.Length, Is.EqualTo(patch.verts.Length));
        var looks = new List<(Vector2, Vector4)>();
        for (int k = 0; k < patch.verts.Length; k++) looks.Add((new Vector2(patch.verts[k].x, patch.verts[k].z), patch.looks[k]));
        return looks;
    }

    static float Bright(Color c) => 0.2126f * c.r + 0.7152f * c.g + 0.0722f * c.b;

    static float Spread(Color c) => Mathf.Max(c.r, Mathf.Max(c.g, c.b)) - Mathf.Min(c.r, Mathf.Min(c.g, c.b));

    static HashSet<Color> StonesAsDrawn(Nature nature) => new(nature.stones.Where(s => !Nature.Loose(s)).Select(s => (s.kind is StoneKind.Boulders or StoneKind.Slabs or StoneKind.Scree ? MadeGround.Weathered(s.colour) : s.colour).linear));

    static bool InAStoneOf(HashSet<Color> stones, IslandRocks.Made made, IslandRocks.Rock rock) => made.looks != null && stones.Any(stone => Enumerable.Range(0, rock.count).All(k => made.looks[rock.first + k].Equals(AsToned(stone, rock.told, k))));

    static Vector4 AsToned(Color stone, CragTold told, int corner)
    {
        var look = new Vector4(stone.r, stone.g, stone.b, 1f);
        return told == null ? look : RockCrag.Toned(look, told.tone[corner]);
    }

    [Test]
    public void EveryRockOfEveryBiomeIsAStoneOfItsOwn()
    {
        foreach (var nature in Biomes.All.Select(b => Natures.Of(b.id)))
            foreach (IslandRocks.Kind kind in System.Enum.GetValues(typeof(IslandRocks.Kind)))
            {
                var stone = MadeGround.RockOf(nature, kind);
                Assert.That(stone, Is.Not.Null, $"{nature.biome}: {kind}");
                Assert.That(Nature.Loose(stone), Is.False, $"{nature.biome}: {kind} is {stone.name}");
            }
    }

    [Test, Category("Long")]
    public void NothingOnTheFirstCrossingsAndCitiesIsDrawnWithoutItsLook()
    {
        const int Seed = 1;
        MadeIslands.Use();
        var home = IslandPlan.Home(Seed);
        var avoid = IslandWorld.Current.HandMade(Seed);
        var placed = IslandLayout.All(Seed, avoid);
        var sites = WorldSites.Make(Seed, placed);
        var cities = sites.cityKeys.Take(4).Select(k => placed.Find(p => p.key == k)).ToList();
        var reached = new HashSet<PlacedIsland> { cities.OrderBy(c => World.Distance(c.centre, home.centre)).First() };
        var islands = new List<PlacedIsland>(cities);
        var wreck = IslandPlan.Wreck(Seed).centre;
        bool wreckReached = false;
        var at = home.centre;
        for (int n = 0; n < 10; n++)
        {
            var next = placed.Where(p => !reached.Contains(p)).OrderBy(p => World.Distance(at, p.centre)).First();
            if (!wreckReached && World.Distance(at, wreck) < World.Distance(at, next.centre))
            {
                wreckReached = true;
                at = wreck;
                continue;
            }
            reached.Add(next);
            if (!islands.Contains(next)) islands.Add(next);
            at = next.centre;
        }
        int unlookedRocks = 0, workedCliffs = 0;
        foreach (var island in islands)
        {
            var near = new List<IslandPlan>();
            IslandPlan.Near(Seed, island.centre, 100f, near);
            var plan = near.Find(p => (p.centre - island.centre).magnitude < 1f);
            Assert.That(plan?.made, Is.Not.Null, $"island {island.key}");
            var ground = (MadeGround)(plan.made is BrookGround brooks ? brooks.before : plan.made);
            var stones = StonesAsDrawn(Natures.Of(ground.shape.recipe.biome.id));
            var heights = BeachPlants.Heights(plan, out int cells, out float cell);
            var rocks = IslandRocks.Build(plan, heights, cells, cell, null);
            int rocksHere = 0, cliffsHere = 0;
            foreach (var r in rocks.rocks)
                if (!InAStoneOf(stones, rocks, r)) rocksHere++;
            int points = plan.GridPoints(out float step);
            for (int j = 0; j < points; j++)
                for (int i = 0; i < points; i++)
                {
                    var local = new Vector2(-plan.half + i * step, -plan.half + j * step);
                    if (ground.GroundAt(local) == MadeLook.Cliff && ground.shape.UnworkedSlope(local, step) <= IslandShape.CliffSlope) cliffsHere++;
                }
            TestContext.Out?.WriteLine($"{(sites.names.TryGetValue(island.key, out var name) ? name : island.key.ToString())} ({ground.shape.recipe.biome.id}): {rocks.rocks.Count} rocks, {rocksHere} not in a stone of the biome; {cliffsHere} points of worked ground drawn as cliff");
            unlookedRocks += rocksHere;
            workedCliffs += cliffsHere;
        }
        Assert.That(unlookedRocks, Is.Zero, "rocks drawn in no stone of their biome");
        Assert.That(workedCliffs, Is.Zero, "worked ground (a terrace's bank, a cut) drawn as a cliff");
    }

    [Test]
    public void TheGroundOnTheMeshsGridIsTheMakersGround()
    {
        MadeIslands.Use();
        var gorge = new Vector2(29635f, 260f);
        var near = new List<IslandPlan>();
        IslandPlan.Near(1, gorge, 100f, near);
        var plan = near.Find(p => (p.centre - gorge).magnitude < 1f);
        Assert.That(plan, Is.Not.Null);
        var ground = (MadeGround)(plan.made is BrookGround brooks ? brooks.before : plan.made);
        int n = plan.GridPoints(out float step);
        int asked = 0, same = 0, wet = 0, sea = 0, land = 0;
        for (int j = 0; j < n; j += 3)
            for (int i = 0; i < n; i += 3)
            {
                var local = new Vector2(-plan.half + i * step, -plan.half + j * step);
                var exact = MadeGround.LookOf(ground.shape.GroundAt(local, step));
                var read = ground.GroundAt(local);
                asked++;
                if (read == exact) same++;
                Assert.That(read == MadeLook.Sea, Is.EqualTo(exact == MadeLook.Sea), $"sea or land at {local}");
                Assert.That(read == MadeLook.Lake, Is.EqualTo(exact == MadeLook.Lake), $"a lake at {local}");
                var drawn = MadeLooks.Drawn(ground, local, out bool water, out var over);
                var under = ground.UnderAt(local, out float sand);
                if (water) wet++;
                if (read == MadeLook.Sea) sea++;
                else land++;
                bool grained = MadeLooks.Grained(under, ground.Look(under));
                Assert.That(drawn.a, Is.EqualTo(read == MadeLook.Sea ? 0f : grained ? 2f : 1f));
                var shown = grained ? MadeLooks.Toned(ground.Look(under)) : ground.Look(under).linear;
                Assert.That(drawn, Is.EqualTo(new Color(shown.r, shown.g, shown.b, drawn.a)));
                Assert.That(under, Is.Not.EqualTo(MadeLook.Beach), $"a beach is drawn over the ground under it at {local}");
                if (read == MadeLook.Beach) Assert.That(sand, Is.GreaterThan(0f), $"the beach at {local} is drawn as sand");
                if (read == MadeLook.Low || read == MadeLook.Mid || read == MadeLook.High || read == MadeLook.Field) Assert.That(sand, Is.LessThanOrEqualTo(0f), $"no sand drawn on {read} at {local}");
                if (read == MadeLook.Cliff && under != MadeLook.Cliff) Assert.That(under, Is.AnyOf(MadeLook.Low, MadeLook.Mid, MadeLook.High, MadeLook.Field, MadeLook.Road, MadeLook.River), $"a cliff too gentle to draw is drawn as its land or its river at {local}");
                else if (read != MadeLook.Road && read != MadeLook.Beach) Assert.That(under, Is.EqualTo(read));
                Assert.That(over.w, Is.GreaterThan(0f));
            }
        TestContext.Out?.WriteLine($"{asked} points: {same} the maker's own ground, {land} land, {sea} sea, {wet} river or lake");
        Assert.That(same, Is.GreaterThan(asked * 0.97f), "the grid's ground is the maker's but for a cliff's edge");
        Assert.That(wet, Is.GreaterThan(0), "the gorge island's river is drawn as water");
        Assert.That(land, Is.GreaterThan(0));
        Assert.That(ground.Look(MadeLook.Sea), Is.EqualTo(Biomes.DeepWater.colour));
        foreach (MadeLook look in System.Enum.GetValues(typeof(MadeLook)))
            Assert.That(MadeGround.LookOf(MadeGround.GroundOf(look)), Is.EqualTo(look));
    }

    static IslandPlan Sus()
    {
        MadeIslands.Use();
        var sus = new Vector2(5911f, 5963f);
        var near = new List<IslandPlan>();
        IslandPlan.Near(1, sus, 100f, near);
        var plan = near.Find(p => (p.centre - sus).magnitude < 1f);
        Assert.That(plan, Is.Not.Null);
        return plan;
    }

    sealed class Drawing
    {
        readonly IslandPlan plan;
        readonly MadeGround ground;
        readonly float step;
        readonly int n;
        readonly PathNear paths;
        readonly Dictionary<int, (MadeLook ground, Vector4 over)> points = new();

        public Drawing(IslandPlan plan)
        {
            this.plan = plan;
            ground = (MadeGround)plan.made;
            n = plan.GridPoints(out step);
            paths = PathNear.Of(ground.WornPaths(plan.seed), Vector2.zero);
        }

        (MadeLook ground, Vector4 over) At(int i, int j)
        {
            int k = j * n + i;
            if (points.TryGetValue(k, out var known)) return known;
            var local = new Vector2(-plan.half + i * step, -plan.half + j * step);
            MadeLooks.Drawn(ground, local, out _, out var over);
            return points[k] = (ground.GroundAt(local), over);
        }

        public bool Inside(Vector2 local) => Mathf.Abs(local.x) < plan.half - step && Mathf.Abs(local.y) < plan.half - step;

        float Mix(Vector2 local, System.Func<(MadeLook ground, Vector4 over), float> of)
        {
            float fx = (local.x + plan.half) / step, fy = (local.y + plan.half) / step;
            int i = (int)fx, j = (int)fy;
            return IslandPlan.Between(of(At(i, j)), of(At(i + 1, j)), of(At(i, j + 1)), of(At(i + 1, j + 1)), fx - i, fy - j);
        }

        public bool WayDrawn(Vector2 local)
        {
            if (paths != null && paths.At(local) < paths.WideAt(local)) return true;
            var o = new Vector4(Mix(local, p => p.over.x), Mix(local, p => p.over.y), Mix(local, p => p.over.z), 0f);
            return o.z - MadeLooks.WayShown - new Vector2(o.x, o.y).magnitude > 0f;
        }

        public bool WayDrawnBefore(Vector2 local) => Mix(local, p => p.ground == MadeLook.Road ? 1f : 0f) > 0.5f;

        public bool SandDrawn(Vector2 local) => Mix(local, p => p.over.w) > MadeLooks.SandShown;

        public bool SandDrawnBefore(Vector2 local) => Mix(local, p => p.ground == MadeLook.Beach ? 1f : 0f) > 0.5f;

        public bool NearSandEdge(Vector2 local)
        {
            float fx = (local.x + plan.half) / step, fy = (local.y + plan.half) / step;
            int i = (int)fx, j = (int)fy;
            bool a = At(i, j).ground == MadeLook.Beach, b = At(i + 1, j).ground == MadeLook.Beach, c = At(i, j + 1).ground == MadeLook.Beach, d = At(i + 1, j + 1).ground == MadeLook.Beach;
            bool land = At(i, j).ground != MadeLook.Sea && At(i + 1, j).ground != MadeLook.Sea && At(i, j + 1).ground != MadeLook.Sea && At(i + 1, j + 1).ground != MadeLook.Sea;
            return land && !(a == b && b == c && c == d);
        }
    }

    [Test]
    public void SussWaysAreDrawnWholeNotDotted()
    {
        var plan = Sus();
        var shape = ((MadeGround)plan.made).shape;
        var drawing = new Drawing(plan);
        int asked = 0, now = 0, before = 0;
        foreach (var way in shape.ways)
        {
            if (way.kind == WayKind.Bridge) continue;
            for (int k = 1; k < way.points.Count; k++)
            {
                var a = new Vector2(way.points[k - 1].x, way.points[k - 1].z);
                var b = new Vector2(way.points[k].x, way.points[k].z);
                int steps = Mathf.CeilToInt((b - a).magnitude / 0.25f);
                for (int s = 0; s < steps; s++)
                {
                    var p = Vector2.Lerp(a, b, s / (float)steps);
                    if (!drawing.Inside(p) || shape.GroundAt(p) != IslandGround.Road) continue;
                    asked++;
                    if (drawing.WayDrawn(p)) now++;
                    if (drawing.WayDrawnBefore(p)) before++;
                }
            }
        }
        TestContext.Out?.WriteLine($"Sus: {asked} points along its ways' middles; drawn as way {now} ({100f * now / asked:0.0}%), before F41 {before} ({100f * before / asked:0.0}%)");
        Assert.That(asked, Is.GreaterThan(200), "Sus has ways");
        int beside = 0, besideDrawn = 0;
        for (float y = -plan.half; y < plan.half; y += 0.5f)
            for (float x = -plan.half; x < plan.half; x += 0.5f)
            {
                var p = new Vector2(x + 0.11f, y + 0.37f);
                if (!drawing.Inside(p) || shape.GroundAt(p) == IslandGround.Road) continue;
                float nearest = float.MaxValue;
                foreach (var way in shape.ways) if (way.kind != WayKind.Bridge && way.Near(p)) nearest = Mathf.Min(nearest, way.Nearest(p, out _) - way.halfWidth);
                if (nearest < 2f || nearest > 12f) continue;
                beside++;
                if (drawing.WayDrawn(p)) besideDrawn++;
            }
        TestContext.Out?.WriteLine($"Sus: {beside} points 2 to 12 m off its ways; drawn as way {besideDrawn}");
        Assert.That(besideDrawn, Is.Zero, "no way is drawn off its ways");
        Assert.That(now, Is.GreaterThanOrEqualTo(asked * 0.99f), "a way is drawn all along its middle, not as dots");
    }

    [Test]
    public void SussSandBorderFollowsTheMakersGroundBetweenTheGridsPoints()
    {
        var plan = Sus();
        var shape = ((MadeGround)plan.made).shape;
        var drawing = new Drawing(plan);
        int asked = 0, nowWrong = 0, beforeWrong = 0;
        for (float y = -plan.half; y < plan.half; y += 0.5f)
            for (float x = -plan.half; x < plan.half; x += 0.5f)
            {
                var p = new Vector2(x + 0.13f, y + 0.29f);
                if (!drawing.Inside(p) || !drawing.NearSandEdge(p)) continue;
                var exact = shape.GroundAt(p);
                if (exact != IslandGround.Beach && exact != IslandGround.Low && exact != IslandGround.Mid && exact != IslandGround.High && exact != IslandGround.Field) continue;
                bool sand = exact == IslandGround.Beach;
                asked++;
                if (drawing.SandDrawn(p) != sand) nowWrong++;
                if (drawing.SandDrawnBefore(p) != sand) beforeWrong++;
            }
        TestContext.Out?.WriteLine($"Sus: {asked} points by its sand's edge; drawn on the wrong side {nowWrong} ({100f * nowWrong / asked:0.0}%), before F41 {beforeWrong} ({100f * beforeWrong / asked:0.0}%)");
        Assert.That(asked, Is.GreaterThan(500), "Sus has a sand border");
        Assert.That(nowWrong, Is.LessThan(asked * 0.05f), "the sand's edge is drawn where the maker's ground turns, not in the grid's steps");
    }
}
