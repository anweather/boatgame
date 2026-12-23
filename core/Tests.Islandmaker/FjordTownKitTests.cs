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

    static (int whole, int rooms, int turf, int bare) Counted(KitMesh m)
    {
        int rooms = m.skins.Where(k => k.look.EndsWith(KitMesh.Indoors)).Sum(k => k.Triangles);
        return (m.Triangles - rooms, rooms, m.thatchByCell.Values.Sum(c => c.fringed.triangles.Count / 3), m.thatchByCell.Values.Sum(c => c.bare.triangles.Count / 3));
    }

    static readonly Dictionary<string, SettlementPlan> parts = Parts();

    static Dictionary<string, SettlementPlan> Parts()
    {
        var village = TestGroundVillages.Plan(FjordVillage.Key);
        var made = new Dictionary<string, SettlementPlan>();
        SettlementPlan Part(string name) => made[name] = new SettlementPlan(FjordTown.Key);
        foreach (var kind in FjordTownKit.Kinds) Part(kind).buildings.AddRange(Of(kind));
        var bounds = Part("walls, fences and gates");
        bounds.bounds.AddRange(plan.bounds.Skip(village.bounds.Count));
        bounds.gates.AddRange(plan.gates.Skip(village.gates.Count));
        var things = Part("quay, bridges, boats and things");
        things.pieces.AddRange(plan.pieces);
        things.things.AddRange(plan.things.Skip(village.things.Count));
        return made;
    }

    [Test]
    public void TheWholeTownIsUnderItsBarAtEachDistance()
    {
        var drawn = TestGrounds.Of(FjordTown.Key);
        (int whole, int rooms, int turf, int bare) near = default;
        int plain = 0, far = 0;
        foreach (var (name, part) in parts)
        {
            (int whole, int rooms, int turf, int bare) At(KitLevel level) => Counted(KitMesh.LaidAs(level, () => QuarterPieces.Village(part, drawn.Height)));
            var w = At(QuarterPieces.Near);
            int p = At(QuarterPieces.Middle).whole, f = At(QuarterPieces.Skyline).whole;
            TestContext.Out?.WriteLine($"{name}: whole {w.whole}, its rooms {w.rooms}, its turf {w.turf} ({w.bare} past the blades), plain {p}, far {f}");
            near = (near.whole + w.whole, near.rooms + w.rooms, near.turf + w.turf, near.bare + w.bare);
            plain += p;
            far += f;
        }
        TestContext.Out?.WriteLine($"the town: whole {near.whole}, its rooms {near.rooms}, its turf {near.turf} ({near.bare} past the blades), plain {plain}, far {far}");
        Assert.Less(near.whole, 1450000, "whole");
        Assert.Less(near.turf, 420000, "turf with its blades, near");
        Assert.Less(near.bare, 260000, "turf past its blades");
        Assert.Less(plain, 150000, "plain: D53's bar for a settlement at a distance");
        Assert.Less(far, 12000, "far");
    }

    [Test]
    public void EachBuildingsPlainAndFarShapesKeepItsOutline()
    {
        foreach (var b in plan.buildings.Where(b => b.kit != null))
        {
            var r = Made(b);
            (Vector3 lo, Vector3 hi) Box(KitLevel level)
            {
                var m = KitMesh.LaidAs(level, () => { var k = KitMesh.Made(); k.Add(r, Vector3.zero, Quaternion.identity); return k; });
                var all = m.skins.SelectMany(k => k.vertices).Where(v => v.y > 1.9f).ToList();
                return (all.Aggregate(Vector3.Min), all.Aggregate(Vector3.Max));
            }
            var whole = Box(QuarterPieces.Near);
            float slack = b.kit == FjordTownKit.Church ? 2.6f : 1.1f;
            foreach (var (level, name, sides) in new[] { (QuarterPieces.Middle, "plain", 1.2f), (QuarterPieces.Skyline, "far", 2.4f) })
            {
                var o = Box(level);
                Assert.AreEqual(whole.hi.y, o.hi.y, level == QuarterPieces.Middle ? slack : slack + 0.6f, $"{Named(b)}: its {name} shape's height");
                foreach (var (x, y) in new[] { (whole.lo.x, o.lo.x), (whole.hi.x, o.hi.x), (whole.lo.z, o.lo.z), (whole.hi.z, o.hi.z) }) Assert.AreEqual(x, y, sides, $"{Named(b)}: its {name} shape's side");
            }
        }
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
