// The raft made a home (#1656): how she floats, sails, rows and is steered is the design's own to the number; nothing put on her stands in a handle, an oar, the tiller, a sheet, the sail at any trim, who rows or steers, the way down her middle or the helm's sight; every step is told whole; the sea's rules warn before they take; and she stays light.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class RaftMadeTests
{
    static readonly RaftDressed Whole = RaftDressed.After(8, 25f);

    static List<Vector3> Put(RaftDressed d)
    {
        var bare = RaftDressed.After(0);
        bare.boom = d.boom;
        var own = new HashSet<Vector3>(RaftMade.Build(bare).skins.Values.SelectMany(p => p.vertices));
        var points = new List<Vector3>();
        foreach (var p in RaftMade.Build(d).skins.Values)
            for (int t = 0; t < p.triangles.Count; t += 3)
            {
                Vector3 a = p.vertices[p.triangles[t]], b = p.vertices[p.triangles[t + 1]], c = p.vertices[p.triangles[t + 2]];
                if (own.Contains(a) && own.Contains(b) && own.Contains(c)) continue;
                int n = Mathf.Clamp(Mathf.CeilToInt(Mathf.Max((a - b).magnitude, Mathf.Max((b - c).magnitude, (c - a).magnitude)) / 0.04f), 1, 40);
                for (int i = 0; i <= n; i++)
                    for (int j = 0; j <= n - i; j++) points.Add(a + (b - a) * (i / (float)n) + (c - a) * (j / (float)n));
            }
        return points;
    }

    static readonly List<Vector3> OnDeck = Put(Without(RaftStep.PaintedSail));

    static RaftDressed Without(RaftStep step)
    {
        var d = RaftDressed.After(8);
        d.steps.Remove(step);
        return d;
    }

    static bool TheMat(Vector3 p) => RaftSteps.Mat.Holds(p, 0.12f) && p.y < 0.03f;

    static bool ThePost(Vector3 p) => new Vector2(p.x, p.z - RaftSteps.PostZ).magnitude < 0.22f || p.z > RaftSteps.PostZ && Mathf.Abs(p.x) < 0.14f;

    static void NoneIn(IEnumerable<Vector3> points, System.Func<Vector3, bool> inside, string what)
    {
        var bad = points.Where(inside).ToList();
        Assert.That(bad.Count, Is.Zero, bad.Count == 0 ? "" : $"{bad.Count} points of what is put on her stand in {what}, one at {bad[0].x:0.00}, {bad[0].y:0.00}, {bad[0].z:0.00}");
    }

    [Test]
    public void HowSheFloatsSailsRowsAndIsSteeredIsKeptToTheNumber()
    {
        var d = BoatDesign.Raft;
        Assert.That((d.length, d.beam, d.depth, d.mass), Is.EqualTo((4f, 2.4f, 0.4f, 820f)));
        Assert.That((d.centreOfMassHeight, d.windage, d.slips), Is.EqualTo((0.2f, 1.5f, 0.1f)));
        Assert.That((d.rowers, d.pushPerRower, d.strokeSpeed, d.strokePeriod, d.oarsFloor), Is.EqualTo((2, 150f, 2.6f, 2.2f, 1.5f)));
        Assert.That((d.rudderArea, d.sailArea, d.sailHeight, d.mastForward, d.squareSail), Is.EqualTo((0.4f, 12f, 1.9f, 1.4f, true)));
        var hull = RaftKeeps.Hull;
        Assert.That(RaftParts.OarPivot(hull, 1, 1.2f), Is.EqualTo(new Vector3(1.2f, 0.05f, 0f)));
        Assert.That(RaftParts.SteerPivot(hull), Is.EqualTo(new Vector3(0f, 0.05f, -1.95f)));
        Assert.That(RaftCrossBeams.Middle(1, d.length), Is.EqualTo(1.28f).Within(1e-5f));
        Assert.That(d.AnchorPostForward, Is.EqualTo(RaftSteps.PostZ).Within(1e-5f));
    }

    [Test]
    public void WhatSheIsMadeOfUnderHerDressingIsTheSameLogsBeamsAndOars()
    {
        var bare = RaftMade.Build(RaftDressed.After(0));
        var all = new HashSet<Vector3>(bare.skins.Values.SelectMany(p => p.vertices));
        var whole = new HashSet<Vector3>(RaftMade.Build(RaftDressed.After(8)).skins.Values.SelectMany(p => p.vertices));
        var anchorsPost = all.Where(ThePost).ToHashSet();
        Assert.That(all.Except(anchorsPost).Count(v => !whole.Contains(v)), Is.Zero);
    }

    [Test]
    public void NothingStandsInAHandleAnOarTheTillerOrASheet()
    {
        foreach (var line in RaftKeeps.Lines())
            NoneIn(OnDeck, p => line.Off(p) < 0f && !TheMat(p) && !(line.what == "the anchor's line" && ThePost(p)), line.what);
    }

    [Test]
    public void NothingStandsInTheSailAtAnyTrim()
    {
        var deck = OnDeck.Where(p => p.y > RaftKeeps.SailFoot - 0.1f).ToList();
        foreach (float boom in RaftKeeps.Booms)
            foreach (var (fill, aback) in new[] { (0f, false), (0.5f, false), (1f, false), (0.6f, true) })
            {
                var sail = RaftKeeps.Sail(boom, fill, aback);
                var lo = sail.Aggregate(Vector3.Min) - Vector3.one * 0.05f;
                var hi = sail.Aggregate(Vector3.Max) + Vector3.one * 0.05f;
                var near = new RaftRoom(lo, hi);
                foreach (var p in deck.Where(p => near.Holds(p)))
                    foreach (var v in sail)
                        if ((p - v).sqrMagnitude < 0.05f * 0.05f) Assert.Fail($"something put on her at {p.x:0.00}, {p.y:0.00}, {p.z:0.00} stands in the sail braced to {boom} and {fill} full");
            }
    }

    [Test]
    public void WhoRowsWhoSteersTheLogsBayAndTheWayDownHerMiddleAreLeftFree()
    {
        foreach (var (room, what) in new[] { (RaftKeeps.Rower, "the rower's room"), (RaftKeeps.Helmsman, "the helm's room"), (RaftKeeps.WayAft, "the way down her middle"), (RaftKeeps.LogsBay, "the logs' bay") })
            NoneIn(OnDeck, p => room.Holds(p), what);
    }

    [Test]
    public void TheHelmSeesTheSeaAheadAndToBothBowsPastNothingButPosts()
    {
        foreach (float side in new[] { -1f, 1f })
        {
            var eye = RaftKeeps.HelmsEye(side);
            var hidden = new bool[1200];
            foreach (var p in OnDeck)
            {
                var to = p - eye;
                float flat = new Vector2(to.x, to.z).magnitude, way = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg;
                if (flat < 0.15f || Mathf.Abs(way) > 60f || Mathf.Abs(to.y / flat) > 0.035f) continue;
                hidden[Mathf.Clamp(Mathf.FloorToInt((way + 60f) * 10f), 0, 1199)] = true;
            }
            float share = hidden.Count(h => h) / 1200f;
            TestContext.Out.WriteLine($"from {eye.x:0.00}: {share:P0} of the sea's edge within 60 degrees of ahead is hidden");
            Assert.That(share, Is.LessThan(0.2f));
        }
    }

    [Test]
    public void EveryStepsRoomHoldsWhatItPutsOnHerAndMeetsNoOther()
    {
        foreach (var plan in RaftSteps.All.Where(p => p.rooms.Length > 0))
        {
            var alone = RaftDressed.After(0);
            alone.steps.Add(plan.step);
            var points = Put(alone);
            Assert.That(points, Is.Not.Empty, plan.name);
            NoneIn(points, p => !plan.rooms.Any(r => r.Holds(p, 0.1f)), $"a place {plan.name} does not say it takes");
        }
        var rooms = RaftSteps.All.Where(p => p.step is RaftStep.MatAndBox or RaftStep.CargoRack or RaftStep.Shelter or RaftStep.CarvedPost).SelectMany(p => p.rooms).ToList();
        for (int i = 0; i < rooms.Count; i++)
            for (int j = i + 1; j < rooms.Count; j++)
                if (!(i >= 3 && j == i + 1)) Assert.That(rooms[i].Meets(rooms[j]), Is.False, $"rooms {i} and {j} meet");
    }

    [Test]
    public void EveryStepIsToldWholeAndThereAreNoMoreThanEight()
    {
        Assert.That(RaftSteps.All.Length, Is.LessThanOrEqualTo(8));
        Assert.That(RaftSteps.All.Select(p => p.step).Distinct().Count(), Is.EqualTo(RaftSteps.All.Length));
        foreach (var p in RaftSteps.All)
            foreach (string told in new[] { p.name, p.earned, p.use, p.lashed, p.leavesFree }) Assert.That(told, Is.Not.Null.And.Not.Empty, p.name);
        Assert.That(RaftSteps.Gifts.Select(g => g.gift).Distinct().Count(), Is.EqualTo(System.Enum.GetValues(typeof(RaftGift)).Length));
    }

    [Test]
    public void SheStaysUnderTwentyFiveThousandTrianglesWithEverythingOnHer()
    {
        foreach (bool blind in new[] { false, true })
            foreach (float days in new[] { 25f, 200f })
            {
                var d = RaftDressed.After(8, days);
                d.blindDown = blind;
                int n = RaftMade.Build(d).Triangles;
                TestContext.Out.WriteLine($"{n} triangles after {days} days, the blind {(blind ? "down" : "up")}");
                Assert.That(n, Is.LessThan(25000));
            }
    }

    [Test]
    public void EverySkinIsAWholeMeshInAKnownLook()
    {
        foreach (var (look, p) in RaftMade.Build(Whole).skins)
        {
            Assert.That(CityLooks.IsShared(look), look);
            Assert.That(p.normals.Count, Is.EqualTo(p.vertices.Count), look);
            Assert.That(p.uvs.Count, Is.EqualTo(p.vertices.Count), look);
            Assert.That(p.triangles.All(i => i >= 0 && i < p.vertices.Count), look);
            Assert.That(p.normals.All(n => Mathf.Abs(n.magnitude - 1f) < 0.01f), $"{look}: a normal that is not one long");
        }
    }

    [Test]
    public void WhatGrowsUnderHerGrowsByTheDaysAndDiesAshore()
    {
        Assert.That(RaftSea.Weed(1f), Is.Zero);
        for (float day = 2f; day < 80f; day += 1f)
        {
            Assert.That(RaftSea.Weed(day + 1f), Is.GreaterThan(RaftSea.Weed(day)));
            Assert.That(RaftSea.Weed(day), Is.LessThan(RaftSea.WeedLongest));
            Assert.That(RaftSea.FishBeneath(day + 1f, 40f, -0.3f), Is.GreaterThanOrEqualTo(RaftSea.FishBeneath(day, 40f, -0.3f)));
        }
        Assert.That(RaftSea.Weed(RaftSea.DaysAshore(30f, RaftSea.DiesOver)), Is.Zero);
        Assert.That(RaftSea.FishBeneath(30f, 2f, -0.3f), Is.Zero, "none in the shallows");
        Assert.That(RaftSea.FishBeneath(30f, 40f, 0.4f), Is.Zero, "none in a storm");
        Assert.That(RaftSea.Waterline(0f), Is.EqualTo(-0.31f).Within(0.002f), "RaftTests' own waterline");
        Assert.That(RaftSea.Waterline(420f), Is.LessThan(-0.25f), "she floats well with her rack full");
    }

    [Test]
    public void NoSeaTakesWhatIsLashedAndNoneTakesALooseThingThatHasNotSlidFirst()
    {
        foreach (float foot in new[] { 0f, RaftSteps.ShelfHigh })
            foreach (float sea in new[] { 0.05f, 0.1f, 0.2f, 0.45f, 0.8f, 1.5f })
            {
                var lashed = new RaftSea.Loose { name = "a jar", foot = foot, lashed = true };
                var loose = new RaftSea.Loose { name = "a jar", foot = foot };
                var seen = new List<RaftSea.Swept>();
                for (int k = 0; k < 6; k++)
                {
                    Assert.That(RaftSea.Sea(lashed, sea, 1f), Is.EqualTo(RaftSea.Swept.Stays));
                    seen.Add(RaftSea.Sea(loose, sea, 1f));
                }
                int gone = seen.IndexOf(RaftSea.Swept.Gone), slid = seen.IndexOf(RaftSea.Swept.Slid);
                if (gone >= 0) Assert.That(slid, Is.GreaterThanOrEqualTo(0).And.LessThan(gone));
                Assert.That(gone >= 0, Is.EqualTo(sea - foot >= RaftSea.Takes));
            }
        Assert.That(RaftSea.Signs(0.3f).Count, Is.EqualTo(4));
        Assert.That(RaftSea.Signs(-0.3f), Is.Empty);
    }

    [Test]
    public void EveryPointOfHerIsANumber()
    {
        for (int after = 0; after <= 8; after++)
            foreach (var (look, k) in RaftMade.Build(RaftDressed.After(after)).skins) Assert.IsTrue(k.vertices.Concat(k.normals).All(v => float.IsFinite(v.x + v.y + v.z)), $"after {after} steps, her {look}");
    }

    static Vector3 Wind(float strong) => new(strong * 0.6f, 0f, strong * 0.8f);

    [Test]
    public void TheRoofsHemIsStillInACalmHeldAtItsRootsAndNeverFlungFar()
    {
        var hem = RaftMade.Build(Whole).skins[CityLooks.RoofHem];
        var moved = new Vector3[hem.vertices.Count];
        RaftHem.Swayed(hem.vertices, hem.uvs, Vector3.zero, 3f, moved);
        Assert.That(moved, Is.EqualTo(hem.vertices));
        RaftHem.Swayed(hem.vertices, hem.uvs, Wind(30f), 3f, moved);
        float most = 0f;
        for (int i = 0; i < moved.Length; i++)
        {
            float off = (moved[i] - hem.vertices[i]).magnitude;
            most = Mathf.Max(most, off);
            if (hem.uvs[i].y <= 0f) Assert.That(off, Is.Zero, "a root moved");
        }
        Assert.That(most, Is.InRange(0.01f, 0.06f));
    }

    [Test]
    public void ASackIsGatheredAtItsNeckAndClosesOnItself()
    {
        for (int key = 0; key < 12; key++)
        {
            float Round(int row) => Enumerable.Range(0, 24).Average(i => new Vector2(SoftShapes.Sack(i * Mathf.PI / 12f, row, 0.3f, 0.15f, Vector2.zero, key).x, SoftShapes.Sack(i * Mathf.PI / 12f, row, 0.3f, 0.15f, Vector2.zero, key).z).magnitude);
            Assert.That(Round(6), Is.LessThan(0.3f * Round(2)));
            Assert.That(Round(SoftShapes.SackRows), Is.GreaterThan(Round(6)));
            for (int row = 0; row <= SoftShapes.SackRows; row++) Assert.That((SoftShapes.Sack(0f, row, 0.3f, 0.15f, Vector2.zero, key) - SoftShapes.Sack(2f * Mathf.PI, row, 0.3f, 0.15f, Vector2.zero, key)).magnitude, Is.LessThan(1e-4f));
        }
    }

    [Test]
    public void ACoilLiesOnTheDeckInTurnsWithItsEndLeftOut()
    {
        for (int key = 0; key < 20; key++)
        {
            var line = SoftShapes.Coil(0.3f, 4, 0.05f, 10, key);
            Assert.That(line.Min(p => p.y), Is.GreaterThanOrEqualTo(0.0249f));
            Assert.That(line.Max(p => p.y), Is.LessThan(0.25f));
            Assert.That(line[^1].y, Is.EqualTo(0.025f).Within(1e-4f), "its end is in the air");
            Assert.That(new Vector2(line[^1].x, line[^1].z).magnitude, Is.GreaterThan(0.36f), "its end is hidden in the turns");
        }
    }
}
