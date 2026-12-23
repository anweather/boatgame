// The giant landing held as a town and as a living thing (docs/design/studies/city-from-ground/quarters/giant/town/, inside.md, alive.md): fresh water and a children's green within 100 m of every home and a green in every quarter where people live; lamps no more than 12 m apart along the main street and none of it dark; no goods through the poorest lane, and that lane never busier than the main street; under a third at work at home and somebody at every work; the skin line falling all the way; nothing of the town's in a way, and nothing of it running through anybody's room; every home furnished for who lives there, with a fire, a lamp where they sit and a floor to stand on, no two alike; every loft with its ladder; and the breath, the spout and the eye as sums of the clock: slow enough to stand in, nothing at the quay, each with its sign before it.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class GiantTownTests
{
    static readonly GiantLandingPlan plan = TestGroundVillages.Giant;
    static readonly SettlementPlan settlement = TestGroundVillages.Plan(GiantLanding.Key);
    static readonly GiantTown town = new(plan, settlement);

    static float Ground(float x, float z) => GiantLandingGround.HeightAt(x, z);

    static KitRecipe Made(SettlementBuilding b) => GiantLandingKit.Make(b, CottageDress.Below(b, Ground));

    [Test]
    public void FreshWaterAndAGreenAreAShortWalkFromEveryHome()
    {
        Assert.AreEqual(plan.buildings.Count(b => b.household.lived), town.homes.Count, "a household for every home");
        foreach (var h in town.homes)
        {
            Assert.Less(h.walks[GiantWalk.Water], 100f, $"{h.building.household.name} to fresh water");
            Assert.Less(h.walks[GiantWalk.Green], 100f, $"{h.building.household.name} to a children's green");
        }
        var greens = plan.places.Where(o => o.use == GiantUse.Green).ToList();
        foreach (var quarter in town.homes.GroupBy(h => GiantLanding.QuarterOf(h.building.at))) Assert.IsTrue(greens.Any(g => quarter.Min(h => Vector2.Distance(h.building.at, g.at)) < 25f), $"{quarter.Key} has no green beside its homes");
    }

    [Test]
    public void TheMainStreetIsLitFromTheHandToTheHall()
    {
        foreach (var w in plan.ways.Where(GiantTown.Main)) Assert.LessOrEqual(town.WidestLampGap(w.line, 5f), 12f, w.name);
        Assert.Greater(town.Lit(GiantTown.Main, 7.5f).share, 0.97f);
        Assert.Greater(town.Lit(GiantTown.Lane, 12.5f).share, 0.97f);
    }

    [Test]
    public void TheFoldCarriesItsOwnPeopleAndNobodysGoods()
    {
        var fold = plan.Way(GiantLanding.FoldName);
        Assert.IsTrue(fold.stiled);
        float Main(GiantHour hour) => plan.ways.Where(GiantTown.Main).Max(w => town.Busiest(hour, w));
        foreach (var hour in new[] { GiantHour.Dawn, GiantHour.Noon, GiantHour.Dusk })
            foreach (var w in plan.ways.Where(w => GiantTown.Lane(w))) Assert.LessOrEqual(town.Busiest(hour, w), Main(hour), $"{w.name} is walked more than the main street at {hour}");
        Assert.Less(town.Busiest(GiantHour.Noon, fold), 0.5f * town.Busiest(GiantHour.Noon, plan.Way(GiantLanding.ArmName)));
    }

    [Test]
    public void FewWorkAtHomeAndEveryWorkIsWorked()
    {
        var works = town.homes.SelectMany(h => h.works).ToList();
        Assert.Less(works.Count(w => w == GiantHousehold.Home), works.Count / 3f);
        foreach (string work in new[] { GiantTown.Rope, GiantTown.Scales, GiantTown.Boats, GiantTown.FishLanding }) CollectionAssert.Contains(works, work);
    }

    [Test]
    public void NothingOfTheTownsStandsInAWayOrAHouse()
    {
        string[] standing = { "a water spout", "a rain scale", "a washing scale", "a seat", "a weed bed", "a street lamp", "the scale bench", "the boat in the yard", "the fish table", "an inn table", "the back's watch", "a play thing: swing", "a play thing: net", "a play thing: slide", "a play thing: climb", "a play thing: ladder" };
        foreach (string kind in standing)
        {
            var laid = settlement.pieces.Where(p => p.recipe.type == kind).Select(p => new Vector2(p.corner.x, p.corner.z)).ToList();
            Assert.IsNotEmpty(laid, kind);
            foreach (var at in laid)
            {
                Assert.Greater(plan.Off(at), 0.02f, $"{kind} at {at} stands in a way");
                Assert.Greater(plan.OffWalls(at), 0.5f, $"{kind} at {at} stands in a house");
            }
        }
    }

    [Test]
    public void TheSkinLineFallsAllTheWay()
    {
        var tops = settlement.pieces.Where(p => p.recipe.type == "the skin line").OrderBy(p => p.recipe.seed).Skip(1).Select(p => p.corner.y + p.recipe.grown.Where(g => g.look == CityLooks.Dulse && g.shown != GrownShown.Plain).SelectMany(g => g.vertices).Select(v => v.y).DefaultIfEmpty(float.NaN).Max()).Where(y => !float.IsNaN(y)).ToList();
        Assert.Greater(tops.Count, 6);
        for (int k = 1; k < tops.Count; k++) Assert.Less(tops[k], tops[k - 1], $"post {k}");
    }

    [Test]
    public void NothingRunsThroughAnybodysRoom()
    {
        foreach (var b in plan.buildings.Where(b => b.kit != GiantLandingKit.WellHouse))
        {
            var room = Made(b).storeys.First();
            var corner = CottageDress.Corner(b);
            var back = Quaternion.Inverse(Quaternion.Euler(0f, b.Turn, 0f));
            foreach (var (recipe, at, turn) in settlement.pieces.Where(p => Vector2.Distance(new Vector2(p.corner.x, p.corner.z), b.at) < 24f && p.recipe.type != "a house's lashings"))
                foreach (var g in recipe.grown)
                    foreach (var v in g.vertices)
                    {
                        var p = back * (at + Quaternion.Euler(0f, turn, 0f) * v - new Vector3(corner.x, b.floor, corner.y));
                        Assert.IsFalse(p.x > room.lo.x + 0.45f && p.x < room.hi.x - 0.45f && p.z > room.lo.z + 0.25f && p.z < room.hi.z - 0.4f && p.y > 0.12f && p.y < 1.9f, $"{recipe.type} runs through {b.household.name} at {p}");
                    }
        }
    }

    [Test]
    public void EveryDoorwayIsOpenToABodyAndAStepUpFromTheHide()
    {
        foreach (var b in plan.buildings.Where(b => b.kit != GiantLandingKit.WellHouse))
        {
            var r = Made(b);
            var door = r.doors.Single();
            foreach (float x in new[] { -0.28f, 0f, 0.28f })
                foreach (float y in new[] { 0.3f, 0.75f, 1.2f, 1.5f, 1.85f })
                {
                    Vector3 from = new(door.at.x + x, GiantLandingKit.FloorTop + y, door.at.z - 0.7f), way = new(0f, 0f, 1.3f);
                    foreach (var g in r.grown.Where(g => g.shown != GrownShown.Plain))
                        for (int i = 0; i < g.triangles.Count; i += 3) Assert.IsFalse(Met(from, way, g.vertices[g.triangles[i]], g.vertices[g.triangles[i + 1]], g.vertices[g.triangles[i + 2]]), $"{b.household.name}: {g.look} across its doorway, {y} m up, near {g.vertices[g.triangles[i]]}, the door at {door.at}, within {g.within}");
                }
        }
        var hall = plan.buildings.Single(b => b.kit == GiantLandingKit.BrowHouse);
        float lowest = Made(hall).grown.Where(g => g.look.StartsWith(GiantGrowth.Thicket) && !g.within).SelectMany(g => g.vertices).Where(v => v.z < 0.6f && Mathf.Abs(v.x - hall.wide * 0.5f) < 1f && v.y < 0.5f).Min(v => v.y - CottageDress.Below(hall, Ground)(new Vector2(v.x, v.z)));
        Assert.Less(lowest, 0.25f, "the hall's lowest step is by the hide");
    }

    static bool Met(Vector3 from, Vector3 way, Vector3 a, Vector3 b, Vector3 c)
    {
        Vector3 e = b - a, f = c - a, h = Vector3.Cross(way, f), s = from - a;
        float d = Vector3.Dot(e, h);
        if (Mathf.Abs(d) < 1e-9f) return false;
        float u = Vector3.Dot(s, h) / d;
        var q = Vector3.Cross(s, e);
        float v = Vector3.Dot(way, q) / d, t = Vector3.Dot(f, q) / d;
        return u >= 0f && v >= 0f && u + v <= 1f && t is >= 0f and <= 1f;
    }

    [Test]
    public void EveryHomeIsFurnishedForWhoLivesThereAndNoTwoAreAlike()
    {
        var seen = new Dictionary<string, string>();
        foreach (var h in town.homes)
        {
            string name = h.building.household.name;
            var r = Made(h.building);
            var room = r.storeys.Single();
            Assert.IsNotNull(room.fire, $"{name} has no fire");
            Assert.IsNotEmpty(room.small, $"{name} has no lamp");
            Assert.Greater(r.grown.Where(g => g.within).Sum(g => g.triangles.Count / 3), 5000, $"{name} is bare");
            string sort = $"{h.who.work} {h.who.lay} {h.who.cover} {h.who.second} {h.who.own}";
            Assert.IsFalse(seen.TryGetValue(sort, out var other), $"{name} is {other}'s twin");
            seen[sort] = name;
        }
        Assert.AreEqual(town.homes.Count, town.homes.Select(h => h.who.own).Distinct().Count(), "one thing in each that is only theirs");
        Assert.GreaterOrEqual(plan.buildings.Where(b => b.kit == GiantLandingKit.FlankHut).Select(GiantLandingKit.Form).Distinct().Count(), 4, "the hut's forms");
    }

    [Test]
    public void TheBreathIsSlowEnoughToStandInAndNeverReachesTheQuay()
    {
        float fastest = 0f, highest = 0f;
        for (float t = 0f; t < GiantBreath.Period * GiantBreath.SpoutEvery; t += 0.1f)
        {
            if (GiantBreath.Spouts(t)) continue;
            fastest = Mathf.Max(fastest, Mathf.Abs(GiantBreath.Lift(300f, 300f, t + 0.1f) - GiantBreath.Lift(300f, 300f, t)) / 0.1f);
            highest = Mathf.Max(highest, GiantBreath.Lift(300f, 300f, t));
        }
        TestContext.Out?.WriteLine($"the back rises {highest:0.00} m at the Drum, {fastest:0.000} m a second at the fastest");
        foreach (var (name, at) in new[] { ("the hand", GiantLanding.Palm), ("the quay", GiantLanding.QuayHead), ("the Shoulder", GiantLanding.Knot), ("the market", plan.Market), ("the forecourt", GiantLanding.Forecourt), ("the elbow", new Vector2(273f, 212f)) }) TestContext.Out?.WriteLine($"{name}: {GiantBreath.Rise * GiantBreath.Share(at.x, at.y):0.00} m");
        float girth = plan.ropes.Where(r => r.kind == GiantRopeKind.Great).Max(r => GiantBreath.Stretch(r.line));
        var tilts = plan.buildings.Select(b => (b.household.name, tilt: GiantBreath.TiltAt(b.at.x, b.at.y))).OrderByDescending(t => t.tilt).ToList();
        TestContext.Out?.WriteLine($"the longest girth is drawn {girth * 100f:0} cm longer; {tilts[0].name} leans most, {tilts[0].tilt:0.00} degrees, the middle house {tilts[tilts.Count / 2].tilt:0.00}");
        Assert.That(highest, Is.InRange(0.5f, 1f));
        Assert.Less(fastest, 0.15f);
        Assert.AreEqual(0f, GiantBreath.Share(GiantLanding.QuayHead.x, GiantLanding.QuayHead.y));
        Assert.Less(GiantBreath.Rise * GiantBreath.Share(GiantLanding.Palm.x, GiantLanding.Palm.y), 0.02f);
        Assert.Less(tilts[0].tilt, 1.5f);
    }

    [Test]
    public void TheSpoutAndTheEyeEachGiveTheirSignBeforehand()
    {
        int spouts = 0, eyes = 0;
        float drawn = 0f, stirred = 0f;
        bool spouting = false, open = false;
        for (float t = 0.05f; t < GiantBreath.Day; t += 0.05f)
        {
            bool now = GiantBreath.Spout(GiantBreath.SinceSpout(t)).Count > 0, wide = GiantBreath.EyeOpen(t) > 0.05f;
            if (GiantBreath.WellDrop(t) > 0.05f && GiantBreath.Drawn(t) < 0f) drawn += 0.05f;
            if (GiantBreath.EyeOpen(t) is > 0.001f and <= 0.05f && !open) stirred += 0.05f;
            if (now && !spouting)
            {
                spouts++;
                Assert.Greater(drawn, 4f, "the water sinks and the garlands lean before the spout");
            }
            if (wide && !open)
            {
                eyes++;
                Assert.Greater(stirred, 4f, "the lashes stir before the eye opens");
            }
            if (spouting && !now) drawn = 0f;
            Assert.IsFalse(now && wide, $"never both at once, as at {t:0}");
            (spouting, open) = (now, wide);
        }
        Assert.AreEqual(1, eyes, "the eye opens once a day");
        Assert.AreEqual(3, spouts);
        Assert.AreEqual(GiantBreath.Level(5f), GiantBreath.Level(5f + GiantBreath.Period), 1e-3f, "the same every breath");
    }
}
