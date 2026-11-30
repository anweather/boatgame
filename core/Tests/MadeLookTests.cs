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
        var ground = (MadeGround)plan.made;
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

    [Test, Category("Long")]
    public void NothingOnTheFirstCrossingsAndCitiesIsDrawnWithoutItsLook()
    {
        const int Seed = 1;
        MadeIslands.Use();
        var home = IslandPlan.Home(Seed);
        var avoid = new List<Vector3>();
        foreach (var p in new[] { home, IslandPlan.Wreck(Seed), IslandPlan.Forest(Seed) }) avoid.Add(new Vector3(p.centre.x, p.centre.y, p.half));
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
            var ground = (MadeGround)plan.made;
            var stones = new HashSet<Color>(Natures.Of(ground.shape.recipe.biome.id).stones.Select(s => s.colour.linear));
            var heights = BeachPlants.Heights(plan, out int cells, out float cell);
            var rocks = IslandRocks.Build(plan, heights, cells, cell, null);
            int rocksHere = 0, cliffsHere = 0;
            foreach (var r in rocks.rocks)
                if (rocks.looks == null || !stones.Contains(new Color(rocks.looks[r.first].x, rocks.looks[r.first].y, rocks.looks[r.first].z, 1f))) rocksHere++;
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
        var ground = (MadeGround)plan.made;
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
                Assert.That(drawn.a, Is.EqualTo(read == MadeLook.Sea ? 0f : 1f));
                Assert.That(drawn, Is.EqualTo(new Color(ground.Look(under).linear.r, ground.Look(under).linear.g, ground.Look(under).linear.b, drawn.a)));
                Assert.That(under, Is.Not.EqualTo(MadeLook.Beach), $"a beach is drawn over the ground under it at {local}");
                if (read == MadeLook.Beach) Assert.That(sand, Is.GreaterThan(0f), $"the beach at {local} is drawn as sand");
                if (read == MadeLook.Low || read == MadeLook.Mid || read == MadeLook.High || read == MadeLook.Field) Assert.That(sand, Is.LessThanOrEqualTo(0f), $"no sand drawn on {read} at {local}");
                if (read != MadeLook.Road && read != MadeLook.Beach) Assert.That(under, Is.EqualTo(read));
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
        readonly Dictionary<int, (MadeLook ground, Vector4 over)> points = new();

        public Drawing(IslandPlan plan)
        {
            this.plan = plan;
            ground = (MadeGround)plan.made;
            n = plan.GridPoints(out step);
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
