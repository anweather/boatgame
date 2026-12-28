// Who throws a shade in the three cities (#1647, brief 444): in the cave nobody but near where the sun falls and in reach of the one torch that has a shadow; above the clouds the people lie in parts by where they stand, the same people and the same shapes as in one; and under the sea the box round a handful holds all of it wherever the water leans it.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ShadeOfThePeopleTests
{
    static readonly Vector3 Half = new(0.4f, 0.9f, 0.4f);

    static bool Throws(Vector3 at, Vector3? spot, Vector4 torch) => HollowLaying.FolkShade(at - Half, at + Half, spot, torch);

    [Test]
    public void InTheCaveNobodyThrowsAShadeWhereNoSunComes()
    {
        var market = HollowSun.Spot(0f, HollowPlan.MarketHigh);
        for (float x = -150f; x <= 150f; x += 10f)
            for (float z = -150f; z <= 150f; z += 10f)
            {
                var at = new Vector3(x, 3f, z);
                Assert.IsFalse(Throws(at, null, Vector4.zero));
                float off = new Vector2(x - market.x, z - market.z).magnitude;
                Assert.AreEqual(off < HollowLaying.ShadesTo, Throws(at, market, Vector4.zero), $"{off} m from the light");
                Assert.AreEqual(HollowLaying.SunShades(at, market), Throws(at, market, Vector4.zero), "the houses' own rule");
            }
        Assert.Greater(HollowLaying.ShadesTo, HollowSun.MouthRadius * 2f + HollowLaying.FolkCell * 0.75f, "nobody in the light is in a part that throws none");
    }

    [Test]
    public void AllTheWhileTheChairIsInTheLightWhoeverIsLitThrowsAShade()
    {
        var beam = HollowLaying.Beam;
        int lit = 0;
        for (float s = 0f; s <= ChairHour.Whole; s += 0.5f)
        {
            float minutes = HollowChair.Minutes(s);
            var falls = ChairHour.Thrown(s);
            if (falls.open <= 0f) continue;
            var spot = beam.Open(falls.toSun) > 0f ? beam.Spot(falls.toSun, HollowPlan.MarketHigh) : (Vector3?)null;
            for (float x = -60f; x <= 60f; x += 1f)
                for (float z = -60f; z <= 60f; z += 1f)
                {
                    var at = new Vector3(x, HollowPlan.MarketHigh, z);
                    if (ChairHour.Lit(at, minutes) <= 0f) continue;
                    lit++;
                    Assert.IsTrue(Throws(at, spot, Vector4.zero), $"{s} s, {minutes} minutes from noon, at {at}");
                }
        }
        Assert.Greater(lit, 5000);
    }

    [Test]
    public void WhoeverStandsInReachOfTheTorchThrowsItsShade()
    {
        var torch = new Vector4(10f, 2f, 10f, 9f);
        Assert.IsTrue(Throws(new Vector3(14f, 1f, 10f), null, torch));
        Assert.IsFalse(Throws(new Vector3(24f, 1f, 10f), null, torch));
        Assert.IsTrue(HollowLaying.FolkShade(new Vector3(12f, 0f, 4f), new Vector3(44f, 3f, 36f), null, torch), "a part of which one is near");
    }

    static readonly MadePlace Plain = new("a town", () => null, () => null) { body = (p, into, step) => PersonBody.Drawn(p, into, step, PersonDress.Tunic) };

    static List<TownPerson> Folk() => Enumerable.Range(0, 90).Select(i => new TownPerson(new PlacePerson(new Vector3(i * 37 % 211, i * 53 % 97, i * 71 % 173), i * 40f, i % 3 == 0 ? PlacePose.Sit : PlacePose.Stand, i, 1.7f))).ToList();

    [Test]
    public void APartOfATownsPeopleStandsTogetherAndNobodyIsLostOrTwice()
    {
        var folk = Folk();
        var parts = TownFolkMade.ByPlace(folk, TownFolkMade.Cell, TownFolkMade.Cell, TownFolkMade.InAPart);
        CollectionAssert.AreEquivalent(folk.Select(p => p.who.number), parts.SelectMany(p => p).Select(p => p.who.number));
        foreach (var part in parts.Skip(1))
        {
            Assert.That(part.Count, Is.InRange(1, TownFolkMade.InAPart));
            foreach (int axis in new[] { 0, 1, 2 }) Assert.LessOrEqual(part.Max(p => p.who.at[axis]) - part.Min(p => p.who.at[axis]), TownFolkMade.Cell);
        }
    }

    [Test]
    public void InPartsTheyAreTheSameShapesInTheSameColours()
    {
        var folk = Folk();
        static IEnumerable<string> Corners(TownFolkMade made) => made.still.vertices.Select((v, i) => $"{v} {made.still.normals[i]} {made.palette[Mathf.FloorToInt(made.still.uvs[i].x * made.palette.Count)]}");
        var whole = new TownFolkMade(Plain, folk);
        var parts = TownFolkMade.Parted(Plain, folk);
        Assert.Greater(parts.Length, 10);
        Assert.AreEqual(whole.still.triangles.Count, parts.Sum(p => p.still.triangles.Count));
        CollectionAssert.AreEqual(Corners(whole).OrderBy(c => c, System.StringComparer.Ordinal), parts.SelectMany(Corners).OrderBy(c => c, System.StringComparer.Ordinal));
    }

    [Test]
    public void TheBoxRoundAHandfulHoldsAllOfItWhereverTheWaterLeansIt()
    {
        foreach (var shape in DeepShapes.All())
            foreach (var level in new[] { shape.near, shape.far, shape.speck })
                foreach (float size in new[] { 0.1f, 1f, 9f })
                {
                    bool kelp = DeepPicked.Kelp(shape.name);
                    float reaches = DeepPicked.Reaches(DeepPicked.Round(level.at), size, kelp);
                    float leans = kelp ? size * (1.4f * new Vector2(0.62f, 0.2f).magnitude + 0.075f * Mathf.Sqrt(2f)) : 0.18f * size + 0.5f;
                    foreach (var at in level.at) Assert.LessOrEqual(at.magnitude * size + leans, reaches, shape.name);
                }
        var within = new DeepWithin();
        within.Take(new Vector3(4f, 1f, 2f), 1f);
        within.Take(new Vector3(-6f, 1f, 2f), 2f);
        Assert.AreEqual((new Vector3(-1.5f, 1f, 2f), new Vector3(13f, 4f, 4f)), (within.Middle, within.Size));
        within.Clear();
        within.Take(Vector3.one, 1f);
        Assert.AreEqual((Vector3.one, Vector3.one * 2f), (within.Middle, within.Size), "nothing of the last handful is left");
    }
}
