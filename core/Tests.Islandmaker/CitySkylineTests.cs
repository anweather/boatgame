// A great city's skyline (F46, D53): made from its plan and its kit's recipes, Rik's holds C31's far bar (at most 2,000 triangles), every building of its plan stands in it as a roof on its block's height, the largest with crossed walls, its great building as its recipe's blocks, its lamps and fires as points; and it is shown by degrees over its first two kilometres from 12 km in.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CitySkylineTests
{
    [Test]
    public void RiksSkylineHoldsTheFarBarWithEveryBuildingInIt()
    {
        var (shape, sites) = CityPlanTests.Settle(1, "bone");
        var plan = sites.city;
        var s = CitySkyline.Of(plan, p => shape.Height(p), 0f);
        int standing = plan.plots.Count(p => p.type.role != BuildingRole.Street && p.type.role != BuildingRole.Furniture && p.BuildingWidth >= 0.5f && p.BuildingDepth >= 0.5f);
        TestContext.Out?.WriteLine($"{plan.name}: {s.buildings} buildings of {standing} plots and its market, {s.crossed} with walls, {s.landmarks} landmarks, {s.Triangles} triangles, {s.vertices.Count} vertices, {s.lights.Count} lights, highest {s.highest:0.0} m");
        Assert.That(s.Triangles + s.lights.Count * 2, Is.LessThanOrEqualTo(KitCityCost.FarTrisBar), "its buildings, landmarks and lights (two triangles a point)");
        Assert.That(s.buildings, Is.GreaterThanOrEqualTo(standing));
        Assert.That(s.landmarks, Is.GreaterThanOrEqualTo(1), "its great building as blocks");
        Assert.That(s.crossed, Is.GreaterThan(s.buildings / 2), "most buildings stand out of the sea with walls");
        Assert.That(s.lights.Count, Is.GreaterThan(0), "its lamp posts, its inns' lamps or fires");
        Assert.That(s.vertices.Count, Is.EqualTo(s.normals.Count).And.EqualTo(s.colours.Count));
        Assert.That(s.triangles.All(t => t >= 0 && t < s.vertices.Count));
    }

    [Test]
    public void EveryRoofStandsOverItsGround()
    {
        var (shape, sites) = CityPlanTests.Settle(1, "bone");
        var s = CitySkyline.Of(sites.city, p => shape.Height(p), 0f);
        int under = 0;
        for (int i = 0; i < s.vertices.Count; i++)
        {
            if (s.normals[i] != Vector3.up) continue;
            var v = s.vertices[i];
            if (v.y < Mathf.Max(0f, shape.Height(new Vector2(v.x, v.z))) - 0.5f) under++;
        }
        Assert.That(under, Is.Zero, "roof corners under the ground");
    }

    [Test]
    public void ItIsShownByDegreesOverItsFirstTwoKilometres()
    {
        Assert.That(CitySkyline.Shown(CitySkyline.From + 1f), Is.Zero);
        Assert.That(CitySkyline.Shown(CitySkyline.From), Is.Zero);
        Assert.That(CitySkyline.Shown(CitySkyline.From - CitySkyline.FadesOver * 0.5f), Is.EqualTo(0.5f).Within(1e-4f));
        Assert.That(CitySkyline.Shown(CitySkyline.From - CitySkyline.FadesOver), Is.EqualTo(1f));
        Assert.That(CitySkyline.Shown(2000f), Is.EqualTo(1f));
        Assert.That(CitySkyline.From, Is.EqualTo(12000f), "the user, 2026-11-30: from 12 km");
        Assert.That(CitySkyline.FadesOver, Is.EqualTo(2000f), "the user, 2026-11-30: fading in over the first 2 km");
    }
}
