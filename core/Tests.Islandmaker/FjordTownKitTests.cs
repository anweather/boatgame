// The fjord town's own kinds of building (#1028), every one the plan lays, on the ground it is laid on: each entered by a real doorway in the middle of the front where the plan's way comes to its door, its room reached by its threshold and clear to a figure's head with its door open or shut, its leaf hung and swung clear, nothing but eaves, a hoist, steps and a door hood past its plot, every foot carried down to the ground, its looks known, the same on a second making; and each kind's four shown for the user plainly different.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class FjordTownKitTests
{
    static readonly SettlementPlan plan = TestGroundVillages.Plan(FjordTown.Key);

    static float Ground(float x, float z) => SettlementGrounds.Fjord.Height(x, z);

    static List<SettlementBuilding> Of(string kind) => plan.buildings.Where(b => b.kit == kind).ToList();

    static KitRecipe Made(SettlementBuilding b) => FjordTownKit.Make(b, CottageDress.Below(b, Ground));

    static string Named(SettlementBuilding b) => $"{b.household.name} ({b.kit}, {b.wide:0.0} x {b.deep:0.0})";

    [Test]
    public void TheTownIsBuiltOfItsElevenKindsAndBorrowsNoVillageHouse()
    {
        foreach (var kind in FjordTownKit.Kinds) TestContext.Out?.WriteLine($"{kind}: {Of(kind).Count}");
        Assert.AreEqual(12, Of(FjordTownKit.WharfStore).Count);
        Assert.AreEqual(1, Of(FjordTownKit.Church).Count);
        Assert.Greater(Of(FjordTownKit.TownHouse).Count, 30);
        Assert.Greater(Of(FjordTownKit.Loft).Count, 8);
        Assert.AreEqual(7, Of(FjordTownKit.Boathouse).Count);
        Assert.AreEqual(5, Of(FjordTownKit.Barn).Count);
        Assert.AreEqual(3, Of(FjordTownKit.Byre).Count);
        Assert.AreEqual(3, Of(FjordTownKit.HearthHouse).Count);
        Assert.AreEqual(2, Of(FjordTownKit.Mill).Count);
        Assert.Greater(Of(FjordTownKit.Cottage).Count, 8);
        Assert.Greater(Of(FjordTownKit.Shed).Count, 10);
        Assert.IsEmpty(TestGroundVillages.Town.buildings.Select(b => b.name).Where(n => plan.buildings.Any(b => b.household.name == n && b.kit == null && Vector2.Distance(b.at, TestGroundVillages.Town.buildings.First(t => t.name == n).pad.centre) < 0.1f)), "every building of the town has a recipe of its own");
    }

    [Test]
    public void EveryBuildingIsEnteredWhereThePlansWayComesToItsDoor([ValueSource(typeof(FjordTownKit), nameof(FjordTownKit.Kinds))] string kind)
    {
        var town = TestGroundVillages.Town.buildings.ToDictionary(b => b.name);
        foreach (var b in Of(kind))
        {
            var r = Made(b);
            Assert.AreEqual(1, r.doors.Count, Named(b));
            Assert.GreaterOrEqual(r.doors[0].high, KitRecipe.HeadRoom - 0.02f, Named(b));
            var at = CottageDress.World(b, new Vector3(r.doors[0].at.x, 0f, 0f));
            Assert.Less(Vector2.Distance(new Vector2(at.x, at.z), town[b.household.name].door), 0.1f, $"{Named(b)}: its doorway stands off the plan's door");
            foreach (var room in r.rooms) Assert.IsTrue(KitShell.Reached(r, room), $"{Named(b)}: a room no threshold reaches");
        }
    }

    [Test]
    public void EveryRoomAndDoorwayIsClearWithTheDoorOpenAndShut([ValueSource(typeof(FjordTownKit), nameof(FjordTownKit.Kinds))] string kind)
    {
        foreach (var b in Of(kind))
        {
            var r = Made(b);
            Assert.Greater(r.Leaves.Count, 0, Named(b));
            foreach (var l in r.Leaves) Assert.GreaterOrEqual(l.opens, 80f, $"{Named(b)}: its door opens {l.opens:0} degrees, shut it meets {l.FirstHit(l.Near(r), 0f) ?? "nothing"}, clear to {l.ClearTo(r):0}");
            foreach (var leaves in new[] { KitRoomTests.Leaves.Open, KitRoomTests.Leaves.ShutUnlocked })
            {
                var drawn = KitRoomTests.Drawn(r, leaves);
                foreach (var q in r.rooms)
                {
                    Assert.GreaterOrEqual(Mathf.Min(q.hi.x - q.lo.x, q.hi.z - q.lo.z), 0.6f, $"{Named(b)}: too small a room");
                    float s = KitRecipe.Body;
                    Assert.IsNull(KitRoomTests.FirstInTheWay(drawn, new Vector3(q.lo.x - s, q.lo.y + 0.1f, q.lo.z - s), new Vector3(q.hi.x + s, q.lo.y + KitRecipe.HeadRoom, q.hi.z + s), 0.15f), $"{Named(b)}: in its room, {leaves}");
                }
                if (leaves == KitRoomTests.Leaves.Open)
                    foreach (var t in r.thresholds) Assert.IsNull(KitRoomTests.FirstInTheWay(drawn, new Vector3(t.lo.x, t.lo.y + 0.1f, t.lo.z), new Vector3(t.hi.x, t.hi.y - 0.02f, t.hi.z), 0.1f), $"{Named(b)}: in its doorway");
            }
        }
    }

    [Test]
    public void NothingStandsPastThePlotAtAWalkersHeightButStepsAndEveryFootReachesTheGround()
    {
        foreach (var b in plan.buildings.Where(b => b.kit != null))
        {
            var r = Made(b);
            var below = CottageDress.Below(b, Ground);
            float deepest = 0f;
            foreach (var s in r.near)
            {
                s.Bounds(out var lo, out var hi);
                deepest = Mathf.Min(deepest, lo.y);
                Assert.IsTrue(CityLooks.Known(KitMesh.Outdoors(s.look)), $"{Named(b)}: {s.look}");
                float past = Mathf.Max(Mathf.Max(-lo.x, hi.x - b.wide), Mathf.Max(-lo.z, hi.z - b.deep));
                if (FjordTownSteads.Ramped(b) && -lo.x == past && lo.z > b.deep * 0.5f - 2f && hi.z < b.deep * 0.5f + 2f)
                {
                    Assert.LessOrEqual(past, FjordTownSteads.RampLong + 0.1f, $"{Named(b)}: its ramp");
                    continue;
                }
                if (b.kit == FjordTownKit.Mill && hi.z - b.deep == past)
                {
                    Assert.LessOrEqual(past, 2f, $"{Named(b)}: its wheel");
                    continue;
                }
                Assert.LessOrEqual(past, 2.6f + (-lo.z == past ? b.porch : 0f), $"{Named(b)}: {s.look} stands {past:0.00} m past its plot");
                if (lo.y < 1.8f && hi.y > 0.7f && past > (-lo.z == past ? b.porch : 0f) + 0.35f) Assert.Fail($"{Named(b)}: {s.look} is {past:0.00} m past its plot at a walker's height");
            }
            for (int i = 0; i <= 4; i++)
                for (int j = 0; j <= 4; j++) Assert.LessOrEqual(deepest, below(new Vector2(b.wide * i / 4f, b.deep * j / 4f)) + 0.01f, $"{Named(b)}: its footing hangs over the ground");
        }
    }

    [Test]
    public void EveryBarnsRampRunsOutOnOpenGround()
    {
        foreach (var b in Of(FjordTownKit.Barn))
        {
            bool farm = FjordTownSteads.Ramped(b);
            float half = farm ? FjordTownSteads.RampWide * 0.5f : 1.4f, reach = farm ? FjordTownSteads.RampLong : FjordTownSteads.LowRampLong;
            for (float outBy = 0.4f; outBy <= reach; outBy += 0.4f)
                foreach (float side in new[] { -half, 0f, half })
                {
                    var w = CottageDress.World(b, farm ? new Vector3(-outBy, 0f, b.deep * 0.5f + side) : new Vector3(b.wide * 0.5f + side, 0f, -outBy));
                    var at = new Vector2(w.x, w.z);
                    foreach (var o in TestGroundVillages.Town.buildings) Assert.IsFalse(o.name != b.household.name && o.pad.Holds(at, 0.3f), $"{Named(b)}: {o.name} stands on its ramp");
                    foreach (var (line, kind) in plan.bounds) Assert.Greater(FjordVillage.ToLine(line, at), 0.1f, $"{Named(b)}: a {kind} crosses its ramp at {at}");
                }
        }
    }

    [Test]
    public void TheTownsTrianglesWholeAndPlainAreCountedByKind()
    {
        KitMesh Laid(IEnumerable<SettlementBuilding> some, bool plain)
        {
            var mesh = plain ? new KitMesh { plain = true, leavesWithin = true } : new KitMesh();
            foreach (var b in some) mesh.Add(Made(b), Vector3.zero, Quaternion.identity);
            return mesh;
        }
        int all = 0, far = 0;
        foreach (var kind in FjordTownKit.Kinds)
        {
            var of = Of(kind);
            var whole = Laid(of, false);
            int straw = whole.thatch.triangles.Count / 3, plain = Laid(of, true).Triangles;
            TestContext.Out?.WriteLine($"{kind}: {of.Count}, {whole.Triangles} triangles whole and {straw} of turf, {plain} plain");
            all += whole.Triangles;
            far += plain;
        }
        TestContext.Out?.WriteLine($"the town's eleven kinds: {all} whole, {far} plain");
        Assert.Less(far, all);
        Assert.Less(all, 1450000, "every kind's building whole, the turf's grass apart");
    }

    [Test]
    public void EachKindsShownFourDifferAndTheSameBuildingIsMadeTheSameTwice()
    {
        foreach (var kind in FjordTownKit.Kinds)
        {
            var shown = FjordTownKit.Shown(plan, kind, 4);
            Assert.AreEqual(Mathf.Min(4, Of(kind).Count), shown.Count, kind);
            Assert.AreEqual(shown.Count, shown.Select(i => string.Join("|", FjordTownKit.Features(plan.buildings[i]))).Distinct().Count(), $"{kind}: two shown alike");
            foreach (int i in shown)
            {
                var b = plan.buildings[i];
                Assert.AreEqual(KindPicture.Fingerprint(KitMesh.Of(Made(b))), KindPicture.Fingerprint(KitMesh.Of(Made(b))), Named(b));
            }
        }
    }
}
