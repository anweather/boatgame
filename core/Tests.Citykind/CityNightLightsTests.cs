// The nine towns' own nights (#1671): each kind has one, with rows of lights and one light no other town has; the switch is off and today's night is as it was; laid on a town each keeps to its most lights and the skyline's bar of triangles, the same twice, its doubles mirrored under the sea; and the light that never goes out is lit all night.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CityNightLightsTests
{
    static CityNight OwnOf(string kind) => CityKinds.NightOf(CityKinds.Find(kind), CityNights.OwnOf(kind));

    static CityPlan Drawn(string kind)
    {
        var plan = new CityPlan { theme = CityThemes.Find(kind), quay = new Vector2(0f, 200f), seaward = Vector2.up };
        for (int k = 0; k < 5; k++)
            foreach (CityStreetKind of in System.Enum.GetValues(typeof(CityStreetKind)))
            {
                var way = new Way();
                for (int i = 0; i <= 40; i++) way.points.Add(new Vector3(-200f + i * 10f, 0f, -150f + 60f * k + 4f * (int)of));
                plan.streets.Add(new CityStreet { kind = of, way = way });
            }
        for (int k = 0; k < plan.theme.buildings.Length * 6; k++) plan.plots.Add(new CityPlot { type = plan.theme.buildings[k % plan.theme.buildings.Length], at = new Vector2(-180f + k % 12 * 32f, -160f + k / 12 * 32f), front = Vector2.up, width = 12f, depth = 14f });
        plan.great = plan.plots.Find(p => p.type.role == BuildingRole.Great) ?? plan.plots[0];
        for (int k = 0; k < 40; k++) plan.furniture.Add(new CityThing { kind = "lantern", at = new Vector2(k * 9f - 180f, 20f), facing = Vector2.up });
        return plan;
    }

    static float Hill(Vector2 p) => Mathf.Max(-3f, 45f - (p - new Vector2(0f, -60f)).magnitude * 0.18f);

    static IEnumerable<string> Kinds => CityKinds.All.Select(k => k.id);

    [Test]
    public void EveryKindHasANightOfItsOwnAndOneLightNoOtherTownHas()
    {
        CollectionAssert.AreEquivalent(Kinds, CityNights.Own.Select(n => n.id));
        foreach (var n in CityNights.Own) Assert.AreEqual(1, n.rows.Count(r => r.onlyHere), n.id);
        CollectionAssert.AllItemsAreUnique(CityNights.Own.Select(n => n.farLamp));
        CollectionAssert.AllItemsAreUnique(CityNights.Own.SelectMany(n => n.rows).Select(r => r.name));
    }

    [Test]
    public void TheSwitchIsOffAndTodaysNightHasNoRows()
    {
        Assert.IsFalse(CityNights.OwnNights);
        Assert.IsEmpty(CityNights.Warm.rows);
        foreach (var k in CityKinds.All) Assert.AreSame(CityNights.Warm, CityKinds.Night(k));
    }

    [Test, TestCaseSource(nameof(Kinds))]
    public void ItsRowsAreLaidWithinTheMostAndTheSameTwice(string kind)
    {
        var plan = Drawn(kind);
        var lights = CityNightLights.Of(plan, Hill, 0f, OwnOf(kind));
        Assert.That(lights.Count, Is.InRange(10, CityNightLights.Most));
        for (int r = 0; r < CityNights.OwnOf(kind).rows.Length; r++) Assert.IsTrue(lights.Any(l => l.row == r), CityNights.OwnOf(kind).rows[r].name);
        CollectionAssert.AreEqual(lights, CityNightLights.Of(plan, Hill, 0f, OwnOf(kind)));
        var s = CitySkyline.Of(plan, Hill, 0f, true, OwnOf(kind));
        Assert.That(s.lights.Count, Is.LessThanOrEqualTo(CityNightLights.Most));
        Assert.AreEqual(s.lights.Count, s.lightMoves.Count);
        Assert.AreEqual(s.lights.Count, s.lightHours.Count);
        Assert.That(s.Triangles + s.lights.Count * 2, Is.LessThanOrEqualTo(CitySkyline.MostTriangles));
    }

    [Test]
    public void TodaysSkylineCarriesNoMoves() => Assert.IsEmpty(CitySkyline.Of(Drawn("bone"), Hill, 0f, true, CityKinds.NightOf(CityKinds.Find("bone"))).lightMoves);

    [Test]
    public void AStiltTownsLampsAreEachDoubledUnderTheSea()
    {
        var lights = CityNightLights.Of(Drawn("stilt"), Hill, 0f, OwnOf("stilt"));
        for (int i = 0; i < lights.Count; i += 2)
        {
            Assert.That(lights[i].at.y, Is.GreaterThan(0f));
            Assert.AreEqual(-lights[i].at.y, lights[i + 1].at.y, 1e-4f);
        }
        Assert.AreEqual(1f, CityNightLights.DoubleSeen(3000f));
        Assert.AreEqual(0f, CityNightLights.DoubleSeen(8000f));
    }

    [Test, TestCaseSource(nameof(Kinds))]
    public void TheLightThatIsNowhereElseNeverGoesOut(string kind)
    {
        var rows = CityNights.OwnOf(kind).rows;
        foreach (var l in CityNightLights.Of(Drawn(kind), Hill, 0f, OwnOf(kind)).Where(l => rows[l.row].onlyHere)) Assert.AreEqual(Vector2.zero, l.hours);
    }

    [Test]
    public void TheConesRingsGoOutFromTheBottomUp()
    {
        var rings = CityNightLights.Of(Drawn("cone"), Hill, 0f, OwnOf("cone")).Where(l => l.row == 1).OrderBy(l => l.at.y).ToArray();
        for (int i = 1; i < rings.Length; i++) Assert.That(rings[i].hours.y, Is.GreaterThanOrEqualTo(rings[i - 1].hours.y - 1e-4f));
        Assert.That(rings[^1].hours.y, Is.GreaterThan(rings[0].hours.y + 1f));
    }

    [Test]
    public void ALightMovesWithinItsDepthAndComesBack()
    {
        var breath = new Vector4(0.75f, 25f, 0f, 0f);
        var seen = Enumerable.Range(0, 250).Select(i => CityNightLights.BrightAt(breath, i * 0.1f)).ToArray();
        Assert.That(seen.Min(), Is.InRange(0.24f, 0.4f));
        Assert.That(seen.Max(), Is.InRange(0.85f, 1.01f));
        Assert.AreEqual(1f, CityNightLights.BrightAt(Vector4.zero, 7f));
        Assert.AreEqual(5f, CityNightLights.LiftAt(new Vector4(0f, 60f, 0f, 5f), 15f), 1e-3f);
    }
}
