// The home village as the great storm leaves it (S10): every torn thing that lies about came from a house, no more of it than that house lost; no two houses broken alike; nothing lies through anything else, nor in the air, nor under the ground; what still stands of a house stands on something; a body walks from the dock to the fire and in at every door that is left and out again; the fire's stones and the children's stones are where they were; laid twice it is the same village; never broken, a house is its own recipe to the last corner; and it costs less to draw than the village it was.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class HomeVillageAfterTests
{
    static HomeVillagePlan plan;
    static HomeVillageAfter after;

    [OneTimeSetUp]
    public void Laid()
    {
        plan = HomeIslandGround.Made.Plan;
        after = HomeVillageAfter.Morning;
    }

    static float Ground(Vector2 local) => plan.Ground(plan.site.At(local.x, local.y));

    static string Of(HomePart part) => part switch { HomePart.Thatch => "thatch", HomePart.Rafter => "a rafter", HomePart.Mat => "a wall mat", HomePart.Post => "a post", HomePart.Board => "a floor board", _ => "" };

    [Test]
    public void EveryTornThingCameFromAHouseThatLostAsMuch()
    {
        foreach (var s in after.stood)
            foreach (var part in new[] { HomePart.Thatch, HomePart.Rafter, HomePart.Mat, HomePart.Post, HomePart.Board })
                Assert.LessOrEqual(after.lain.Count(l => l.house == s.building.seed && l.what == Of(part)), s.broken.taken.Count(t => t.part == part), $"{Of(part)} of {s.building.household.name}");
        foreach (var l in after.lain.Where(l => l.house != HomeVillageAfter.OfTheVillage)) Assert.IsTrue(after.stood.Exists(s => s.building.seed == l.house), l.what);
        Assert.Greater(after.lain.Count(l => l.what == "thatch"), 100);
        Assert.AreEqual(3, after.lain.Count(l => l.what == "a side of its roof"), "the three long houses' roofs");
    }

    [Test]
    public void TheRuinIsTheRulesAndNoTwoHousesAreBrokenAlike()
    {
        foreach (var s in after.stood.Where(s => s.building.seed >= 0))
        {
            var b = after.ruin.buildings[s.building.seed];
            Assert.AreEqual(b.left, s.broken.left, b.hut.name);
            Assert.AreEqual(b.left <= HomeLeft.Torn, s.recipe.near.Exists(k => k.look == CityLooks.Drift) && s.recipe.grown.Exists(g => (g.look == CityLooks.HomeThatch || g.look == CityLooks.HomeStrands) && g.shown == GrownShown.Whole && !g.within), b.hut.name + " keeps thatch");
        }
        var posts = after.stood.Where(s => s.broken.Down && s.building.seed != HomeVillageData.Shed).Select(s => string.Join(",", Enumerable.Range(0, 12).Select(k => Mathf.RoundToInt(s.broken.Post(k).share * 10f)))).ToList();
        CollectionAssert.AllItemsAreUnique(posts);
        CollectionAssert.AllItemsAreUnique(after.stood.Select(s => KitMesh.Of(s.recipe).Triangles));
    }

    static float Between(HomeLain a, HomeLain b)
    {
        float best = float.MaxValue;
        for (int k = 0; k <= 24; k++)
        {
            best = Mathf.Min(best, HomeWay.Segment(Vector2.Lerp(a.a, a.b, k / 24f), b.a, b.b));
            best = Mathf.Min(best, HomeWay.Segment(Vector2.Lerp(b.a, b.b, k / 24f), a.a, a.b));
        }
        return best;
    }

    [Test]
    public void NothingLiesThroughAnythingElse()
    {
        var bad = new List<string>();
        for (int i = 0; i < after.lain.Count; i++)
            for (int j = i + 1; j < after.lain.Count; j++)
            {
                HomeLain a = after.lain[i], b = after.lain[j];
                if (((a.a + a.b) - (b.a + b.b)).magnitude > 40f || Between(a, b) >= a.half + b.half - 0.05f) continue;
                bad.Add($"{a.what} of {a.house} at {a.a} and {b.what} of {b.house} at {b.a}: {Between(a, b):0.00}");
            }
        Assert.IsEmpty(bad.Take(10));
        foreach (var l in after.lain)
            foreach (var h in plan.huts)
                for (int k = 0; k <= 10; k++) Assert.Greater(h.Outside(plan.site.At(Mathf.Lerp(l.a.x, l.b.x, k / 10f), Mathf.Lerp(l.a.y, l.b.y, k / 10f))), 0.2f, $"{l.what} in {h.name}");
    }

    static readonly string[] LaidDown = { "torn from ", "the sea's highest line", "straw and leaves", "petals", "the roof of ", "found in the morning", "palms down" };

    [Test]
    public void WhatFellLiesOnTheGround()
    {
        var bad = new List<string>();
        int seen = 0;
        foreach (var (recipe, _, _) in after.Between.Where(p => LaidDown.Any(p.recipe.type.StartsWith)))
        {
            foreach (var g in recipe.grown)
                foreach (var v in g.vertices)
                {
                    float over = v.y - Ground(new Vector2(v.x, v.z));
                    seen++;
                    if (over > 1.75f || over < -0.45f) bad.Add($"{recipe.type}: {g.look} {over:0.00} over the ground at {v}");
                }
            foreach (var s in recipe.near)
            {
                float most = Mathf.Max(s.size.x, Mathf.Max(s.size.y, s.size.z)), least = float.MaxValue;
                var along = s.turn * (most == s.size.y ? Vector3.up : most == s.size.x ? Vector3.right : Vector3.forward) * most;
                for (int k = 0; k <= 16; k++)
                {
                    var p = s.at + along * (k / 16f - 0.5f);
                    least = Mathf.Min(least, p.y - Ground(new Vector2(p.x, p.z)));
                }
                seen++;
                if (least > (recipe.type == "palms down" ? 1.8f : 0.6f)) bad.Add($"{recipe.type}: a {s.shape} of {s.look} {least:0.00} over the ground at {s.at}");
            }
        }
        Assert.Greater(seen, 20000);
        Assert.IsEmpty(bad.Take(10));
    }

    [Test]
    public void WhatStandsOfAHouseStandsOnSomething()
    {
        foreach (var s in after.stood.Where(s => !s.broken.Furnished))
        {
            var pieces = s.recipe.near.Select(k =>
            {
                float most = Mathf.Max(k.size.x, Mathf.Max(k.size.y, k.size.z));
                var along = k.turn * (most == k.size.y ? Vector3.up : most == k.size.x ? Vector3.right : Vector3.forward) * most;
                return (k, points: Enumerable.Range(0, 13).Select(i => k.at + along * (i / 12f - 0.5f)).ToArray(), thick: (k.size.x + k.size.y + k.size.z - most) * 0.25f);
            }).ToList();
            var below = CottageDress.Below(s.building, (x, z) => plan.Ground(new Vector2(x, z)));
            bool Rests((KitSolid k, Vector3[] points, float thick) p) => p.points.Any(v => v.y - p.thick < Mathf.Max(s.building.kit == HomeVillageKit.Shed || s.building.seed >= 0 && plan.huts[s.building.seed].raise == HomeRaise.Stilts ? -9f : 0.12f, below(new Vector2(v.x, v.z)) + 0.15f));
            var held = new HashSet<int>(Enumerable.Range(0, pieces.Count).Where(i => Rests(pieces[i])));
            Assert.IsNotEmpty(held);
            for (bool more = true; more;)
            {
                more = false;
                for (int i = 0; i < pieces.Count; i++)
                    if (!held.Contains(i) && held.Any(h => pieces[h].points.Any(a => pieces[i].points.Any(b => (a - b).magnitude < pieces[h].thick + pieces[i].thick + 0.36f)))) more |= held.Add(i);
            }
            var loose = Enumerable.Range(0, pieces.Count).Where(i => !held.Contains(i)).Select(i => $"{pieces[i].k.look} {pieces[i].k.shape} at {pieces[i].k.at}").ToList();
            Assert.IsEmpty(loose.Take(6), $"{s.building.household.name}: {loose.Count} of {pieces.Count} in the air");
        }
    }

    [Test]
    public void ABodyWalksFromTheDockToTheFireAndToEveryDoor()
    {
        const float step = 0.25f, body = 0.25f, stepsOver = 0.42f;
        int n = Mathf.RoundToInt(120f / step);
        var shut = new bool[n, n];
        (int, int) Cell(Vector2 l) => (Mathf.FloorToInt((l.x + 60f) / step), Mathf.FloorToInt((l.y + 60f) / step));
        void Shut(Vector3 p, float round)
        {
            float over = p.y - Ground(new Vector2(p.x, p.z));
            if (over < stepsOver || over > 1.8f) return;
            for (float x = -round - body; x <= round + body; x += step * 0.5f)
                for (float z = -round - body; z <= round + body; z += step * 0.5f)
                {
                    if (x * x + z * z > (round + body) * (round + body)) continue;
                    var (i, j) = Cell(new Vector2(p.x + x, p.z + z));
                    if (i >= 0 && j >= 0 && i < n && j < n) shut[i, j] = true;
                }
        }
        void Solids(IEnumerable<KitSolid> all, System.Func<Vector3, Vector3> to, System.Func<Vector3, bool> counts)
        {
            foreach (var s in all)
            {
                float most = Mathf.Max(s.size.x, Mathf.Max(s.size.y, s.size.z)), round = (s.size.x + s.size.y + s.size.z - most) * 0.25f;
                var along = s.turn * (most == s.size.y ? Vector3.up : most == s.size.x ? Vector3.right : Vector3.forward) * most;
                int m = Mathf.CeilToInt(most / 0.15f);
                for (int k = 0; k <= m; k++)
                {
                    var p = s.at + along * ((float)k / Mathf.Max(1, m) - 0.5f);
                    if (counts(p)) Shut(to(p), Mathf.Max(0.02f, round));
                }
            }
        }
        foreach (var (recipe, corner, _) in after.Between.Where(p => p.corner.y == 0f && p.recipe.type != "dock")) Solids(recipe.near, p => p, _ => true);
        foreach (var s in after.stood)
        {
            var corner = CottageDress.Corner(s.building);
            var turn = Quaternion.Euler(0f, s.building.Turn, 0f);
            bool stilts = s.building.seed >= 0 && plan.huts[s.building.seed].raise == HomeRaise.Stilts;
            Vector3 To(Vector3 p)
            {
                var w = new Vector3(corner.x, s.building.floor, corner.y) + turn * p;
                var l = plan.site.Local(new Vector2(w.x, w.z));
                return new Vector3(l.x, stilts ? Ground(l) + p.y : w.y, l.y);
            }
            Solids(s.recipe.near, To, p => !stilts || p.y > 0.3f);
        }
        var from = Cell(plan.site.Local(plan.site.dockFrom) + new Vector2(0f, -0.6f));
        var reached = new HashSet<(int, int)> { from };
        var next = new Queue<(int, int)>(reached);
        while (next.Count > 0)
        {
            var (i, j) = next.Dequeue();
            foreach (var (a, b) in new[] { (i + 1, j), (i - 1, j), (i, j + 1), (i, j - 1) })
                if (a >= 0 && b >= 0 && a < n && b < n && !shut[a, b] && Ground(new Vector2(a * step - 60f, b * step - 60f)) > 0f && reached.Add((a, b))) next.Enqueue((a, b));
        }
        bool At(Vector2 local, float within)
        {
            for (float x = -within; x <= within; x += step)
                for (float z = -within; z <= within; z += step)
                    if (reached.Contains(Cell(local + new Vector2(x, z)))) return true;
            return false;
        }
        Assert.IsTrue(At(new Vector2(0f, 3.9f), 1f), "the fire");
        foreach (var h in plan.huts.Where(h => h.form != HomeForm.Shed)) Assert.IsTrue(At(plan.site.Local(h.DoorOut), 0.5f), h.name + "'s door");
        foreach (var h in plan.huts.Where(h => h.form != HomeForm.Shed)) Assert.IsTrue(At(plan.site.Local(h.World(new Vector2(0.75f, h.deep * 0.24f))), 0.5f), "inside " + h.name);
    }

    [Test]
    public void TheStonesAreWhereTheyWere()
    {
        var was = HomeVillageMade.Settlement(plan).pieces;
        foreach (string name in new[] { "the children's green", "round the fire" })
        {
            var stones = was.Where(p => p.recipe.type == name).SelectMany(p => p.recipe.grown).Where(g => g.look is CityLooks.Coral or CityLooks.OldCoral).Sum(g => g.vertices.Count);
            Assert.Greater(stones, 0);
            Assert.AreEqual(stones, after.Between.Where(p => p.recipe.type == name).SelectMany(p => p.recipe.grown).Where(g => g.look is CityLooks.Coral or CityLooks.OldCoral).Sum(g => g.vertices.Count), name);
        }
        Assert.IsFalse(after.Between.SelectMany(p => p.recipe.glows).Concat(after.stood.SelectMany(s => s.recipe.glows)).Any(), "no fire burns and no lamp");
    }

    [Test]
    public void TheEyeShowsNothingGoneThatTheMorningHas()
    {
        var eye = HomeVillageAfter.Eye;
        foreach (var s in after.stood)
        {
            var then = eye.stood.Find(e => e.building.seed == s.building.seed);
            Assert.LessOrEqual(then.broken.left, s.broken.left);
            foreach (var part in new[] { HomePart.Thatch, HomePart.Rafter, HomePart.Mat }) Assert.LessOrEqual(then.broken.taken.Count(t => t.part == part), s.broken.taken.Count(t => t.part == part), $"{part} of {s.building.household.name}");
        }
        Assert.Less(eye.lain.Count(l => l.what == "a palm"), after.lain.Count(l => l.what == "a palm"));
    }

    static int Triangles(IEnumerable<KitRecipe> all) => all.Sum(r => KitMesh.Of(r).Triangles);

    [Test]
    public void ItCostsLessToDrawThanTheVillageItWas()
    {
        var made = HomeVillageMade.Settlement(plan);
        int was = Triangles(made.pieces.Select(p => p.recipe).Concat(made.buildings.Select(b => HomeVillageKit.Make(b, CottageDress.Below(b, plan.Ground))))), now = Triangles(after.Between.Select(p => p.recipe).Concat(after.stood.Select(s => s.recipe)));
        TestContext.Out?.WriteLine($"{was} triangles before, {now} after");
        Assert.Less(now, was);
    }

    [Test]
    public void LaidTwiceItIsTheSameAndAHouseNeverBrokenIsItsOwnRecipe()
    {
        var again = HomeVillageAfter.Of(plan, after.ruin, false, null);
        CollectionAssert.AreEqual(after.lain.Select(l => (l.what, l.house, l.a, l.b)), again.lain.Select(l => (l.what, l.house, l.a, l.b)));
        foreach (var b in HomeVillageMade.Settlement(plan).buildings)
        {
            var below = CottageDress.Below(b, plan.Ground);
            KitMesh one = KitMesh.Of(HomeVillageKit.Make(b, below)), two = KitMesh.Of(HomeVillageKit.Make(b, plan, below, null));
            Assert.AreEqual(one.Triangles, two.Triangles);
            for (int k = 0; k < one.skins.Count; k++) CollectionAssert.AreEqual(one.skins[k].vertices, two.skins[k].vertices);
        }
    }

    [Test]
    public void ItsShapesLetGoAreLaidAgainTheSame()
    {
        static long Print(HomeVillageAfter of) => of.stood.Select(s => KitPrint.Of(s.recipe)).Concat(of.Between.Select(b => KitPrint.Of(b.recipe))).Aggregate(17L, KitPrint.With);
        var one = HomeVillageAfter.Of(plan, after.ruin);
        long was = Print(one);
        var place = one.lain[0].a;
        bool open = one.Walkable(plan.site.At(place.x, place.y));
        Assert.AreSame(one, one.Shaped());
        one.LetShapesGo();
        Assert.IsEmpty(one.stood);
        Assert.IsEmpty(one.Between);
        Assert.AreEqual(open, one.Walkable(plan.site.At(place.x, place.y)));
        Assert.AreEqual(was, Print(one.Shaped()));
    }
}
