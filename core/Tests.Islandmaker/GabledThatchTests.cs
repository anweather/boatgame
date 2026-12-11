// A cottage's thatch and turf (GabledThatch) and its foot: the courses uneven and wandering, every course's top lapped by the one above, a sag between the rafters, a thick cut butt at the eave with its underside back to the wall, turf laid in its own shades with blades and a fringe; and every village house keeping the stones of its plinth and faces once the ground is cleared inside it (the curator on homes-r5: the limewashed cottage lost its plinth).
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class GabledThatchTests
{
    static readonly GabledThatch.Laid Straw = new(7f, 5f, 2.2f, 2.4f, CottageRoof.Eave, CottageRoof.Verge, 41, false);
    static readonly GabledThatch.Laid Turf = new(7f, 5f, 2.2f, 2.0f, CottageRoof.Eave, CottageRoof.Verge, 41, false, true);

    [Test]
    public void TheCoursesAreUnevenAndWanderAlongTheRidge()
    {
        int courses = Straw.Courses;
        Assert.That(courses, Is.InRange(5, 8));
        var deeps = Enumerable.Range(1, courses - 2).Select(c => GabledThatch.Edge(Straw, 0, c) - GabledThatch.Edge(Straw, 0, c + 1)).ToList();
        Assert.Greater(deeps.Max() - deeps.Min(), 0.1f, "courses of different depths");
        for (int c = 1; c < courses; c++)
        {
            var lows = Enumerable.Range(0, 140).Select(i => GabledThatch.Low(Straw, 0, c, -0.3f + i * 0.055f)).ToList();
            Assert.Greater(lows.Max() - lows.Min(), 0.12f, $"course {c}'s edge wanders");
        }
    }

    [Test]
    public void SomeCoursesRunOutShortOfAVergeAndTheLipFadesInPlaces()
    {
        int runOut = 0, courses = 0;
        float bare = 0f, all = 0f;
        foreach (int seed in new[] { 41, 42, 43, 44 })
        {
            var l = new GabledThatch.Laid(7f, 5f, 2.2f, 2.4f, CottageRoof.Eave, CottageRoof.Verge, seed, false);
            for (int side = 0; side < 2; side++)
                for (int c = 1; c < l.Courses; c++)
                {
                    courses++;
                    if (GabledThatch.RunsOut(l, side, c, -l.verge) > 0.9f || GabledThatch.RunsOut(l, side, c, l.wide + l.verge) > 0.9f) runOut++;
                    for (float x = -l.verge; x <= l.wide + l.verge; x += 0.05f)
                    {
                        all++;
                        if (GabledThatch.LipAt(l, side, c, x) < GabledThatch.LipBare) bare++;
                    }
                }
        }
        Assert.Greater(runOut, courses / 4, "courses running out at a verge");
        Assert.Less(runOut, courses * 3 / 4, "most courses still run whole");
        Assert.Greater(bare / all, 0.15f, "the lip fades to nothing in places");
        Assert.Less(bare / all, 0.6f, "the lip shows over most of a course");
    }

    [Test]
    public void EveryCoursesTopIsLappedByTheCourseAbove()
    {
        foreach (var l in new[] { Straw, Turf })
            for (int side = 0; side < 2; side++)
                for (int c = 0; c < l.Courses - 1; c++)
                    for (float x = -l.verge; x <= l.wide + l.verge; x += 0.013f)
                        Assert.GreaterOrEqual(GabledThatch.Low(l, side, c + 1, x), GabledThatch.Top(l, side, c) + GabledThatch.Overlap - 1e-4f, $"course {c} at {x}");
    }

    [Test]
    public void StrawSagsBetweenTheRaftersAndTurfDoesNot()
    {
        var sags = Enumerable.Range(0, 200).Select(i => GabledThatch.SagAt(Straw, 0, i * 0.035f)).ToList();
        Assert.Less(sags.Min(), 0.005f);
        Assert.Greater(sags.Max(), GabledThatch.Sag * 0.9f);
        Assert.AreEqual(0f, GabledThatch.SagAt(Turf, 0, 1.3f));
    }

    [Test]
    public void TheEaveIsAThickCutButtWithItsUndersideBackToTheWall()
    {
        float deep = GabledThatch.StrawButt.Max(p => p.y) - GabledThatch.StrawButt.Min(p => p.y);
        Assert.GreaterOrEqual(deep, GabledThatch.Body, "the butt as deep as the thatch");
        var thatch = GabledThatch.Of(Straw);
        float wall = 0f, under = Straw.eaves + 0.05f;
        var soffit = thatch.vertices.Where(p => p.z > -0.05f && p.z < 0.08f && p.y < under && p.y > Straw.eaves - 0.15f).ToList();
        Assert.Greater(soffit.Count, 100, "the underside reaches the wall's face");
        Assert.GreaterOrEqual(soffit.Min(p => p.z), wall - 0.05f);
    }

    [Test]
    public void TurfIsLaidInItsOwnShadesWithBladesAndAFringe()
    {
        var turf = GabledThatch.Of(Turf);
        float from = (float)GabledThatch.TurfRow / GabledThatch.StrawRows;
        Assert.IsTrue(turf.uvs.All(uv => uv.y > from), "turf's rows only");
        Assert.Greater(turf.triangles.Count / 3, 8000, "blades standing out of the sods");
        Assert.IsTrue(turf.vertices.Any(p => p.y < Turf.eaves - 0.25f), "a fringe hanging over the eave");
        var r = new KitRecipe("plain", "cottage", BuildingRole.PoorHouse, false, 7f, 5f, 41);
        CottageRoof.Thatched(r, CityLooks.Turf, CityLooks.Rubble, CityLooks.Lining, 7f, 5f, 2.2f, 2.0f, 0.5f, 41, false);
        Assert.IsTrue(r.thatches.Single().turf);
        Assert.AreEqual(2, r.near.Count(s => s.look == CityLooks.OldLog), "a log along each eave holding the turf");
    }

    static IEnumerable<(string key, WorkedGround ground, SettlementPlan drawing)> Villages()
    {
        yield return (CoastalVillage.Key, (WorkedGround)TestGrounds.Of(CoastalVillage.Key), TestGroundVillages.Plan(CoastalVillage.Key));
        yield return (FieldVillage.Key, (WorkedGround)TestGrounds.Of(FieldVillage.Key), TestGroundVillages.Plan(FieldVillage.Key));
        yield return (FjordVillage.Key, (WorkedGround)TestGrounds.Of(FjordVillage.Key), TestGroundVillages.Plan(FjordVillage.Key));
        yield return (ForestVillage.Key, (WorkedGround)TestGrounds.Of(ForestVillage.Key), TestGroundVillages.Plan(ForestVillage.Key));
        yield return (MountainVillage.Key, (WorkedGround)TestGrounds.Of(MountainVillage.Key), TestGroundVillages.Plan(MountainVillage.Key));
        yield return (TundraVillage.Key, (WorkedGround)TestGrounds.Of(TundraVillage.Key), TestGroundVillages.Plan(TundraVillage.Key));
    }

    [Test]
    public void EveryHouseKeepsItsPlinthAndFaceStonesOnceItsGroundIsCleared()
    {
        var kinds = new HashSet<VillageWalling>();
        foreach (var (key, ground, drawing) in Villages())
        {
            var laid = new TestGroundScatter();
            CottageDress.Scatter(laid, drawing.buildings, ground.Height);
            var kept = new HashSet<Vector3>(ground.Scatter().stones.Select(s => s.at));
            int lost = laid.stones.Count(s => !kept.Contains(s.at));
            Assert.Greater(laid.stones.Count, 0, key);
            Assert.AreEqual(0, lost, $"{key}: {lost} of {laid.stones.Count} of the houses' stones cleared away");
            foreach (var h in drawing.buildings) kinds.Add(h.walling);
        }
        Assert.GreaterOrEqual(kinds.Count, 4, "the villages hold most house kinds");
    }

    [Test]
    public void TheQuartersCottagesStandOnLaidPlinthStonesCutAtTheirDoors()
    {
        var ground = FishingQuarterDrawn.Make();
        var plan = TestGroundVillages.Quarter;
        foreach (var q in plan.houses)
        {
            var h = CottageDress.Of(q);
            var corner = q.pad.World(new Vector2(-q.wide * 0.5f, -q.pad.deep * 0.5f + FishingQuarter.Apron));
            Assert.Less(Vector2.Distance(CottageDress.Corner(h), corner), 0.01f, "the stones' corner is the kit's");
            Assert.Less(Mathf.Abs(Mathf.DeltaAngle(h.Turn, q.pad.turn)), 0.01f, "the stones' turn is the kit's");
        }
        var laid = new TestGroundScatter();
        CottageDress.Plinths(laid, plan.houses, ground.Height);
        Assert.Greater(laid.stones.Count, plan.houses.Count * 20, "a course of stones round every cottage");
        var kept = new HashSet<Vector3>(ground.Scatter().stones.Select(s => s.at));
        Assert.AreEqual(0, laid.stones.Count(s => !kept.Contains(s.at)), "no plinth stone cleared away");
        foreach (var q in plan.houses)
            foreach (var st in laid.stones)
                if (st.at.y > q.pad.floor + 0.1f && st.at.y < q.pad.floor + 0.6f)
                    Assert.Greater(Vector2.Distance(new Vector2(st.at.x, st.at.z), q.Door), 0.4f, "a plinth stone in a doorway");
    }

    [Test]
    public void TheForestsAFramesHaveTheirDoorAndWindowInTheirGablesUnderTheRidge()
    {
        var frames = TestGroundVillages.Plan(ForestVillage.Key).buildings.Where(h => h.AFrame).ToList();
        Assert.AreEqual(2, frames.Count, "the burners' two huts");
        foreach (var h in frames)
        {
            var openings = CottageDress.Openings(h, CottageDress.DoorAt(h));
            Assert.IsTrue(openings.All(p => p.side < 2), "openings only in the gables");
            float half = h.wide * 0.5f;
            foreach (var (side, o) in openings)
                foreach (float x in new[] { o.at, o.at + o.wide })
                    Assert.Greater(h.eaves + (half - Mathf.Abs(x - half)) * h.rise / half, o.sill + o.high + 0.15f, $"{side}: the opening's head under the roof");
        }
        var inside = CottageInteriors.Of(ForestVillage.Key);
        foreach (var h in frames) Assert.IsFalse(inside.Any(l => Vector2.Distance(l.cottage.corner, CottageDress.Corner(h)) < 0.05f), "an A-frame is a shelter, not furnished");
    }

    [Test]
    public void JoinedHousesMeetAtOneEaveLine()
    {
        int pairs = 0;
        foreach (var (key, _, drawing) in Villages())
        {
            var houses = drawing.buildings;
            for (int i = 0; i < houses.Count; i++)
                foreach (int j in QuarterPieces.Joined(houses[i], houses))
                {
                    var a = houses[i];
                    var b = houses[j];
                    if (a.lean || b.lean || a.AFrame || b.AFrame) continue;
                    float step = Mathf.Abs(a.floor + a.eaves - b.floor - b.eaves);
                    if (step >= SettlementPlan.EavesMatchMost) continue;
                    pairs++;
                    Assert.Less(step, 0.02f, $"{key}: joined houses' eaves {step:0.00} m apart");
                }
        }
        Assert.Greater(pairs, 0, "rows of joined houses");
    }

    [Test]
    public void ARowHousesGableAgainstItsNeighbourHasNoVergeThereAndAFreeGableKeepsIt()
    {
        var houses = TestGroundVillages.Plan(FieldVillage.Key).buildings;
        int joined = 0, free = 0;
        foreach (var h in houses)
            foreach (float x in new[] { -QuarterPieces.ShingleVerge, h.wide + QuarterPieces.ShingleVerge })
                if (QuarterPieces.Abuts(h, houses, x)) joined++;
                else free++;
        Assert.Greater(joined, 0, "no gable in the field village's rows meets a neighbour");
        Assert.Greater(free, joined, "most gables stand free");
        var alone = new SettlementBuilding[] { houses[0] };
        Assert.IsFalse(QuarterPieces.Abuts(houses[0], alone, -QuarterPieces.ShingleVerge));
    }
}
