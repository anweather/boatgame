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

    static IEnumerable<(string key, WorkedGround ground, VillageDrawing drawing)> Villages()
    {
        yield return (CoastalVillageDrawn.Key, CoastalVillageDrawn.Make(), CoastalVillageDrawn.Of(CoastalVillage.Plan()));
        yield return (FieldVillageDrawn.Key, FieldVillageDrawn.Make(), FieldVillageDrawn.Of(FieldVillage.Make()));
        yield return (FjordVillageDrawn.Key, FjordVillageDrawn.Make(), FjordVillageDrawn.Of(FjordVillage.Plan));
        yield return (ForestVillageDrawn.Key, ForestVillageDrawn.Make(), ForestVillageDrawn.Of());
        yield return (MountainVillageDrawn.Key, MountainVillageDrawn.Make(), MountainVillageDrawn.Of());
    }

    [Test]
    public void EveryHouseKeepsItsPlinthAndFaceStonesOnceItsGroundIsCleared()
    {
        var kinds = new HashSet<VillageWalling>();
        foreach (var (key, ground, drawing) in Villages())
        {
            var laid = new TestGroundScatter();
            CottageDress.Scatter(laid, drawing.houses, ground.Height);
            var kept = new HashSet<Vector3>(ground.Scatter().stones.Select(s => s.at));
            int lost = laid.stones.Count(s => !kept.Contains(s.at));
            Assert.Greater(laid.stones.Count, 0, key);
            Assert.AreEqual(0, lost, $"{key}: {lost} of {laid.stones.Count} of the houses' stones cleared away");
            foreach (var h in drawing.houses) kinds.Add(h.walling);
        }
        Assert.GreaterOrEqual(kinds.Count, 4, "the villages hold most house kinds");
    }

    [Test]
    public void ARowHousesGableAgainstItsNeighbourHasNoVergeThereAndAFreeGableKeepsIt()
    {
        var houses = FieldVillageDrawn.Of(FieldVillage.Make()).houses;
        int joined = 0, free = 0;
        foreach (var h in houses)
            foreach (float x in new[] { -QuarterPieces.ShingleVerge, h.wide + QuarterPieces.ShingleVerge })
                if (QuarterPieces.Abuts(h, houses, x)) joined++;
                else free++;
        Assert.Greater(joined, 0, "no gable in the field village's rows meets a neighbour");
        Assert.Greater(free, joined, "most gables stand free");
        var alone = new VillageHouse[] { houses[0] };
        Assert.IsFalse(QuarterPieces.Abuts(houses[0], alone, -QuarterPieces.ShingleVerge));
    }
}
