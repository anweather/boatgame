using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The parts of a great city's worn streets (#1790, brief 503): grass takes a little-walked street in from both sides, a stair's treads make a landing without losing height or length, a deck's walked strips lie on it, and the things along a street are each made in every city's own stuffs.
public class WornStreetsTests
{
    [Test]
    public void GrassTakesALittleWalkedStreetInAndAWellKeptOneKeepsItsWidth()
    {
        var shares = Enumerable.Range(0, 400).Select(k => TroddenMap.Grown(new Vector2(k * 1.7f, k * 0.9f), 0.45f)).ToArray();
        Assert.That(shares.Min(), Is.GreaterThanOrEqualTo(0.45f).And.LessThan(0.5f));
        Assert.That(shares.Max(), Is.LessThanOrEqualTo(1f).And.GreaterThan(0.7f));
        Assert.That(shares.Zip(shares.Skip(1), (a, b) => Mathf.Abs(a - b)).Max(), Is.LessThan(0.25f), "no sudden step in the edge");
        Assert.That(TroddenMap.Grown(new Vector2(3f, 8f), 1f), Is.EqualTo(1f));
    }

    [TestCase(4.5f, 2f, true)]
    [TestCase(3f, 1.9f, true)]
    [TestCase(1.5f, 1.4f, false)]
    [TestCase(9f, 0.7f, true)]
    public void AStairMakesALandingWithoutLosingItsHeightOrItsLength(float run, float rise, bool lands)
    {
        int count = Mathf.RoundToInt(rise / StreetSteps.Riser);
        var treads = StreetSteps.Treads(run, rise, ref count, true);
        Assert.That(treads.Length, Is.EqualTo(count));
        Assert.That(treads.Sum(), Is.EqualTo(run).Within(1e-3f));
        Assert.That(rise / count, Is.LessThanOrEqualTo(StreetSteps.TallestRiser + 1e-3f));
        if (lands) Assert.That(treads.Take(count - 1).Min(), Is.GreaterThanOrEqualTo(StreetSteps.LeastTread - 1e-3f));
        Assert.That(treads[^1] > 0.8f, Is.EqualTo(lands));
    }

    [Test]
    public void AWorkedFaceLeavesItsGrainToTheStuffItIsMadeOf()
    {
        foreach (var city in KitBuildings.All)
        {
            var r = EarthworkFace.Make(city.id, city.earthwork, 3f, new System.Collections.Generic.List<float> { 1.5f, 1.8f, 2f, 1.9f, 1.6f }, 0f, 0f, new EarthworkWear(0.7f, 0.4f), 7, Vector2.zero);
            foreach (var g in r.grown.Where(g => g.uvs.Count > 0)) Assert.That(KitPaintings.Of(g.look), Is.Not.Null, $"{g.look} in {city.id} would be drawn flat");
        }
    }

    [Test]
    public void ADecksWalkedStripsReachFromEndToEndAndNeverPastItsSides([Values(0, 1, 2, 3)] int kind)
    {
        const float wide = 7f, deep = 3.6f;
        var strips = HulkDecks.Walked(kind, wide, deep).OrderBy(s => s.from).ToList();
        Assert.That(strips[0].from, Is.LessThanOrEqualTo(0f));
        Assert.That(strips.Max(s => s.to), Is.GreaterThanOrEqualTo(wide));
        for (int k = 1; k < strips.Count; k++) Assert.That(strips[k].from, Is.EqualTo(strips[k - 1].to).Within(1e-3f), "no gap to fall through");
        Assert.That(strips.Max(s => s.half), Is.LessThanOrEqualTo(deep * 0.5f + HulkDecks.WalkedPast + 1e-3f));
        if (kind == 3) Assert.That(strips[0].half, Is.LessThan(deep * 0.4f), "an old hull narrows to its bow");
    }

    [Test]
    public void EachThingAlongAStreetIsMadeInEveryEarthenCitysOwnStuffs([Values(StreetBeside.Stones, StreetBeside.Log, StreetBeside.Pot, StreetBeside.Basket, StreetBeside.Mat)] string kind)
    {
        foreach (var city in KitBuildings.All.Where(c => c.beside != null))
            for (int seed = 0; seed < 6; seed++)
            {
                var r = city.beside(kind, seed);
                var mesh = new KitMesh();
                mesh.Add(r, Vector3.zero, Quaternion.identity);
                Assert.That(mesh.Triangles, Is.InRange(8, 420), $"{kind} in {city.id}");
                var all = mesh.skins.SelectMany(k => k.vertices).ToList();
                Assert.That(all.Max(v => v.y), Is.LessThan(0.85f), $"{kind} in {city.id} is small enough to step round");
                Assert.That(all.Min(v => v.y), Is.LessThanOrEqualTo(0.01f), $"{kind} in {city.id} stands on the ground");
            }
    }
}
