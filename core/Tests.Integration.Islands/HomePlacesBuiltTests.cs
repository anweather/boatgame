// The home island's five places as built on their ground (#1555, HomePlaceRecipes, GreatTreeShape): each level under its triangles, inside its place and on the drawn ground, in looks the kit knows; the pole star in the notched stone's slot from the flat stone at its foot, every hour of every seed; the islands the cairn's flat stones point to over no horizon in clear air; the great old tree 25 m high over the trees round it, its room walked into by its gaps; and (long) the island dressed with the places as without them but where a place now stands.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class HomePlacesBuiltTests
{
    static readonly Lazy<(IslandPlan plan, float[] heights, int n, float step, Dictionary<HomePlaceKind, HomePlaceBuilt> built)> Home = new(() =>
    {
        var plan = IslandPlan.MakeGrownHome(1, true);
        var heights = BeachPlants.Heights(plan, out int n, out float step);
        float Drawn(Vector2 xz) => BeachPlants.GroundAt(heights, n, step, plan.half, xz - plan.centre);
        return (plan, heights, n, step, HomePlaces.Kinds.ToDictionary(k => k, k => HomePlaceRecipes.Of(plan, k, Drawn)));
    });

    static float Drawn(Vector2 xz) => BeachPlants.GroundAt(Home.Value.heights, Home.Value.n, Home.Value.step, Home.Value.plan.half, xz - Home.Value.plan.centre);

    [Test]
    public void EveryLevelIsUnderItsTriangles()
    {
        foreach (var b in Home.Value.built.Values)
        {
            int whole, plain, block;
            if (b.IsTree) (whole, plain, block) = (b.treeWhole.Tris, b.treePlain.Tris, b.treeBlock.Tris);
            else
            {
                var p = new KitMesh { plain = true };
                p.Add(b.plain, Vector3.zero, Quaternion.identity);
                var k = new KitMesh();
                k.AddBlock(b.whole, Vector3.zero, Quaternion.identity);
                (whole, plain, block) = (KitMesh.Of(b.whole).Triangles, p.Triangles, k.Triangles);
            }
            TestContext.Out?.WriteLine($"BUILT {b.place.kind}: {whole} whole, {plain} plain, {block} block");
            Assert.That(whole, Is.InRange(100, b.IsTree ? 12000 : 4000), $"{b.place.kind} whole");
            Assert.That(plain, Is.InRange(20, 400), $"{b.place.kind} plain");
            Assert.That(block, Is.InRange(6, 60), $"{b.place.kind} block");
        }
    }

    [Test]
    public void OnThePlantedHillKassTreeIsTallerThanTheGreatOldOne()
    {
        var plan = IslandPlan.MakeGrownHome(1, true, true);
        var b = HomePlaceRecipes.Of(plan, HomePlaceKind.GreatOldTree, Drawn);
        foreach (var s in new[] { b.treeWhole, b.treePlain, b.treeBlock })
            Assert.That(s.verts.Max(v => v.y), Is.GreaterThan(HomePlaces.ForestHigh).And.LessThan(HomePlanted.TallTree));
    }

    [Test]
    public void EverySolidIsInItsPlaceAndNoneFloats()
    {
        var plan = Home.Value.plan;
        foreach (var b in Home.Value.built.Values.Where(b => !b.IsTree))
            foreach (var r in new[] { b.whole, b.plain })
            {
                foreach (string look in r.Looks) Assert.That(CityLooks.Known(look), look);
                foreach (var s in r.All)
                {
                    var points = s.Points().Select(p => b.Corner(plan) + b.Turn * p).ToList();
                    foreach (var p in points) Assert.That((new Vector2(p.x, p.z) - b.place.World(plan)).magnitude, Is.LessThan(b.place.clear), $"{b.place.kind}: a {s.look} out of its place");
                }
                var lowest = r.All.Where(s => s.look != CityLooks.Opening).Min(s => s.Points().Min(p =>
                {
                    var w = b.Corner(plan) + b.Turn * p;
                    return w.y - Drawn(new Vector2(w.x, w.z));
                }));
                Assert.That(lowest, Is.LessThan(0.02f), $"{b.place.kind} stands in the ground");
            }
    }

    [Test]
    public void ThePoleStarStandsInTheSlotEveryHourOfEverySeed()
    {
        var b = Home.Value.built[HomePlaceKind.NotchedStone];
        Assert.That(b.place.turn, Is.EqualTo(0f), "the slot looks due north");
        float most = 0f;
        var solids = b.whole.All.Concat(b.plain.All).ToList();
        var half = new Vector3(b.plot * 0.5f, 0f, b.plot * 0.5f);
        for (int seed = 1; seed <= 20; seed++)
            for (float hour = 0f; hour < 24f; hour += 1f)
            {
                var way = NightStars.ToWorld(NightStars.Plan(seed).pole.place, hour, NightStars.HomeLatitude);
                foreach (float face in new[] { -0.5f, 0.5f })
                {
                    var at = b.eye + way * ((b.slotAt.z + face * b.slotSize.z - b.eye.z) / way.z);
                    most = Mathf.Max(most, Mathf.Max(Mathf.Abs(at.x - b.slotAt.x) / (b.slotSize.x * 0.5f), Mathf.Abs(at.y - b.slotAt.y) / (b.slotSize.y * 0.5f)));
                }
                for (float t = 1.4f; t < 3.4f; t += 0.05f)
                    foreach (var s in solids)
                    {
                        var p = Quaternion.Inverse(s.turn) * (b.eye + half + way * t - s.at);
                        Assert.IsFalse(Mathf.Abs(p.x) < Mathf.Abs(s.size.x) * 0.5f && Mathf.Abs(p.y) < Mathf.Abs(s.size.y) * 0.5f && Mathf.Abs(p.z) < Mathf.Abs(s.size.z) * 0.5f, $"seed {seed} at {hour}: a {s.look} before the star, {t:0.00} m off");
                    }
            }
        TestContext.Out?.WriteLine($"STAR in the slot at both its faces, at most {most * 100f:0}% of the way from its middle to its edge");
        Assert.That(most, Is.LessThan(1f));
        var plan = Home.Value.plan;
        float skyline = HomePlaces.SkylineToTheNorth(plan.Height, b.place.World(plan) - new Vector2(0f, HomePlaces.StoneFoot));
        var trees = GrownForest.Place(plan, Home.Value.heights, Home.Value.n, Home.Value.step);
        int without = GrownForest.Place(IslandPlan.MakeGrownHome(1), Home.Value.heights, Home.Value.n, Home.Value.step).Count(t => plan.Places.InTheStarsWay(t.foot, t.height));
        TestContext.Out?.WriteLine($"STAR over a skyline {skyline:0.0} degrees up; {without} trees taken out of its way");
        Assert.That(skyline, Is.LessThan(HomePlaces.StarHigh - HomePlaces.StarClear));
        Assert.That(trees.Any(t => plan.Places.InTheStarsWay(t.foot, t.height)), Is.False);
    }

    [Test]
    public void TheIslandsTheCairnPointsToAreThereToBeSeen()
    {
        var plan = Home.Value.plan;
        var b = Home.Value.built[HomePlaceKind.LookoutCairn];
        var at = b.place.World(plan);
        float eye = plan.Height(at) + HomePlaces.EyeHigh;
        var clear = Air.Of(Air.Clear, 0f, 0f, 0f, 0f, 0f, 0f, 0f, Color.white);
        Assert.That(plan.Places.sights.Length, Is.EqualTo(3));
        foreach (var sight in plan.Places.sights)
        {
            var to = sight.centre - at;
            float horizon = Reach.OverHorizon(eye, 0f), air = Reach.AirSeenTo(clear);
            var way = to.normalized;
            float hidden = float.MinValue;
            for (float d = 5f; d < to.magnitude && d < 1600f; d += 3f)
            {
                var p = at + way * d;
                if (plan.Height(p) > 0f) hidden = Mathf.Max(hidden, eye + (plan.Height(p) - eye) * to.magnitude / d);
            }
            TestContext.Out?.WriteLine($"SIGHT {sight.name}: {to.magnitude:0} m off, bearing {HomePlaces.Facing(to):0}; the horizon for a thing at the sea's level {horizon:0} m, clear air {air:0} m; home's own ground hides it below {Mathf.Max(0f, hidden):0} m");
            Assert.That(to.magnitude, Is.LessThan(horizon));
            Assert.That(to.magnitude, Is.LessThan(air));
            Assert.That(hidden, Is.LessThan(1f), $"{sight.name} behind home's own ground");
            var turned = Quaternion.Inverse(b.Turn) * new Vector3(way.x, 0f, way.y);
            var tips = b.whole.near.Where(s => s.shape == SolidShape.Box).Select(s => s.at - new Vector3(b.plot * 0.5f, 0f, b.plot * 0.5f)).Where(p => new Vector2(p.x, p.z).magnitude > HomePlaceRecipes.SightFrom);
            Assert.That(tips.Count(p => Vector2.Angle(new Vector2(p.x, p.z), new Vector2(turned.x, turned.z)) < 1f), Is.EqualTo(2), $"the flat stone toward {sight.name}");
        }
    }

    [Test]
    public void TheGreatTreeIsOverItsNeighboursAndItsRoomIsWalkedInto()
    {
        var plan = Home.Value.plan;
        var b = Home.Value.built[HomePlaceKind.GreatOldTree];
        foreach (var s in new[] { b.treeWhole, b.treePlain, b.treeBlock })
        {
            Assert.That(s.verts.Max(v => v.y), Is.EqualTo(GreatTreeShape.High).Within(0.01f));
            Assert.That(s.colors.Count, Is.EqualTo(s.verts.Count));
            Assert.That(s.normals.Count, Is.EqualTo(s.verts.Count));
            Assert.That(s.sway.Count, Is.EqualTo(s.verts.Count));
            Assert.That(s.tris.Max(), Is.LessThan(s.verts.Count));
        }
        var trees = GrownForest.Place(plan, Home.Value.heights, Home.Value.n, Home.Value.step).Where(t => !ForestTrees.Low(t.kind) && (t.Local - b.place.local).magnitude < 30f).ToList();
        Assert.That(trees.Count, Is.GreaterThan(5));
        Assert.That(trees.Max(t => t.foot.y + t.height), Is.LessThan(b.level + GreatTreeShape.High), "its crown over the forest's");
        const float cell = 0.1f, body = 0.3f;
        const int n = 201;
        bool Free(int i, int j)
        {
            var p = new Vector2((i - n / 2) * cell, (j - n / 2) * cell);
            foreach (var s in b.stems)
                foreach (float up in new[] { 0.2f, 1f, 1.7f })
                {
                    float t = up / (s.top.y - s.foot.y), flare = 1f + 0.7f * Mathf.Pow(1f - t, 6f);
                    var q = Vector3.Lerp(s.foot, s.top, t);
                    if ((new Vector2(q.x, q.z) - p).magnitude < s.round * flare * 1.08f + body) return false;
                }
            return true;
        }
        var seen = new HashSet<int> { 0 };
        var next = new Queue<int>(seen);
        while (next.Count > 0)
        {
            int c = next.Dequeue();
            foreach (var (di, dj) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
            {
                int i = c % n + di, j = c / n + dj;
                if (i < 0 || j < 0 || i >= n || j >= n || seen.Contains(j * n + i) || !Free(i, j)) continue;
                seen.Add(j * n + i);
                next.Enqueue(j * n + i);
            }
        }
        Assert.That(seen.Contains(n / 2 * n + n / 2), "a body walks from outside the pillars to the middle of the room");
        float room = seen.Count(c => new Vector2(c % n - n / 2, c / n - n / 2).magnitude * cell < GreatTreeShape.RoomReach) * cell * cell;
        TestContext.Out?.WriteLine($"TREE room: a body's middle has {room:0.0} m2 inside the strands");
        Assert.That(room, Is.GreaterThan(5f));
    }

    static (RaisedIsland island, List<ForestTrees.Tree> trees) Dressed(int seed, bool places)
    {
        var island = new RaisedIsland(IslandPlan.MakeGrownHome(seed, places), seed);
        List<ForestTrees.Tree> trees = null;
        foreach (var s in RaisingStep.ByMake)
        {
            if (trees == null && s.MakeOrder > 20)
            {
                trees = GrownForest.Place(island.plan, island.heights, island.n, island.step);
                foreach (var t in trees)
                    if (!ForestTrees.Low(t.kind)) island.standing.Add(new Vector2(t.foot.x, t.foot.z));
            }
            s.Make(island);
        }
        return (island, trees);
    }

    [TestCase(1), TestCase(13), Category("Long")]
    public void TheRestOfTheIslandIsDressedAsItWas(int seed)
    {
        (RaisedIsland island, List<ForestTrees.Tree> trees) was = default, now = default;
        System.Threading.Tasks.Parallel.Invoke(() => was = Dressed(seed, false), () => now = Dressed(seed, true));
        var places = now.island.plan.Places;
        void Same(string what, IEnumerable<Vector3> before, IEnumerable<Vector3> after, Func<Vector2, bool> alsoGone = null)
        {
            var a = before.ToList();
            var c = after.ToHashSet();
            var b = a.ToHashSet();
            var gone = a.Where(p => !c.Contains(p)).ToList();
            var come = c.Where(p => !b.Contains(p)).ToList();
            float farGone = gone.Count == 0 ? 0f : gone.Max(p => places.Outside(new Vector2(p.x, p.z), out _)), farCome = come.Count == 0 ? 0f : come.Max(p => places.Outside(new Vector2(p.x, p.z), out _));
            TestContext.Out?.WriteLine($"DRESSED seed {seed} {what}: {a.Count} before, {gone.Count} gone (the farthest {farGone:0.0} m past a place's clear ground), {come.Count} come (the farthest {farCome:0.0} m)");
            Assert.That(come.Count, Is.EqualTo(0), $"{what} come");
            Assert.That(gone.All(p => places.Outside(new Vector2(p.x, p.z), out _) < 6f || alsoGone != null && alsoGone(new Vector2(p.x, p.z))), $"{what} gone from elsewhere");
        }
        var star = places.starEye;
        Same("trees", was.trees.Select(t => t.foot), now.trees.Select(t => t.foot), p => p.y > star.z && p.y < star.z + 60f && Mathf.Abs(p.x - star.x) < 9f);
        Same("palms", was.island.Of<PalmsStep.Made>().palms.Select(p => p.at), now.island.Of<PalmsStep.Made>().palms.Select(p => p.at));
        Same("rocks", was.island.Of<RocksStep.Made>().rocks.rocks.Select(r => r.at), now.island.Of<RocksStep.Made>().rocks.rocks.Select(r => r.at));
        var before = was.island.Of<PlantsStep.Made>();
        var after = now.island.Of<PlantsStep.Made>();
        Same("beach plants", before.beach.Select(p => p.at), after.beach.Select(p => p.at));
        Same("flora", before.flora.Select(p => p.at), after.flora.Select(p => p.at));
        Same("inland plants", before.inland.Select(p => p.at), after.inland.Select(p => p.at));
        Same("fallen palms", before.fallen.Select(p => p.middle), after.fallen.Select(p => p.middle));
        var rocks = now.island.Of<RocksStep.Made>().rocks;
        Assert.That(rocks.rocks.Sum(r => r.count), Is.EqualTo(rocks.verts.Length));
        Assert.That(rocks.tris.Length, Is.EqualTo(rocks.verts.Length));
        Assert.That(rocks.lichen.Length, Is.EqualTo(rocks.rocks.Count));
        Assert.That(now.island.heights, Is.EqualTo(was.island.heights), "the ground itself untouched");
    }
}
