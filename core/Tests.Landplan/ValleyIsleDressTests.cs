// The island maker's dress of the valley isle (I23, D55): nothing laid inside the valley (every place's footprint, and the looks there the file's own), each of the user's five circles holding its site or sight with its footprint inside the circle, on land and fitting its need, the biome the place calls for and its nature, the same dress every time, and the valley's ground blending into the dress over a band outside its square with no step (I30).
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ValleyIsleDressTests
{
    static ValleyIsleDress dress;

    static ValleyIsleDress Dress() => dress ??= ValleyIsleDress.Of(IsleFileGroundTests.Isle());

    static Vector2 Round(Vector2 at, float radius, int k) => at + new Vector2(Mathf.Cos(k * Mathf.PI / 8f), Mathf.Sin(k * Mathf.PI / 8f)) * radius;

    [Test]
    public void NothingIsLaidInsideTheValley()
    {
        var d = Dress();
        foreach (var p in d.places)
            for (int k = 0; k < 16; k++)
                Assert.That(ValleyIsleDress.InTheValley(Round(p.at, p.radius, k)), Is.False, $"{p.Name} in circle {p.circle + 1} reaches into the valley");
        var ground = d.Ground;
        var plain = IsleFileGroundTests.Isle();
        int inside = 0, outside = 0;
        for (float y = -1290f; y <= 1290f; y += 30f)
            for (float x = -1290f; x <= 1290f; x += 30f)
            {
                var at = new Vector2(x, y);
                var look = plain.GroundAt(at);
                if (ValleyIsleDress.InTheValley(at))
                {
                    Assert.That(ground.LookAt(at), Is.EqualTo(plain.LookAt(at)), $"the valley's look at {at} is the file's");
                    inside++;
                }
                else if (look != MadeLook.Sea && !InTheBand(at))
                {
                    var want = ValleyIsleDress.Dressed(look) ? d.biome.Look(MadeGround.GroundOf(look)).colour : plain.LookAt(at);
                    Assert.That(ground.LookAt(at), Is.EqualTo(want), $"the land's look at {at}");
                    outside++;
                }
                Assert.That(ground.HeightAt(at), Is.EqualTo(plain.HeightAt(at)), "the dress shapes no ground");
            }
        TestContext.Out?.WriteLine($"looks checked: {inside} in the valley, {outside} on the land outside it");
    }

    static bool InTheBand(Vector2 at) => Mathf.Max(Mathf.Abs(at.x), Mathf.Abs(at.y)) < ValleyIsleDress.ValleyHalf + ValleyIsleDress.Blend;

    [Test]
    public void TheValleysGroundBlendsIntoTheDressOverABand()
    {
        var d = Dress();
        var ground = d.Ground;
        var plain = IsleFileGroundTests.Isle();
        var file = plain.Look(MadeLook.Field);
        var dressed = d.biome.Look(MadeGround.GroundOf(MadeLook.Field)).colour;
        float far = ValleyIsleDress.ValleyHalf + ValleyIsleDress.Blend, most = 0f;
        Color before = ground.Look(MadeLook.Field, new Vector2(-ValleyIsleDress.ValleyHalf, 0f));
        Assert.That(before, Is.EqualTo(file), "the file's at the valley's edge");
        for (float x = ValleyIsleDress.ValleyHalf; x <= far + 10f; x += 1f)
        {
            var c = ground.Look(MadeLook.Field, new Vector2(-x, 0f));
            most = Mathf.Max(most, Mathf.Max(Mathf.Abs(c.r - before.r), Mathf.Max(Mathf.Abs(c.g - before.g), Mathf.Abs(c.b - before.b))));
            before = c;
        }
        Assert.That(ground.Look(MadeLook.Field, new Vector2(-far, 0f)), Is.EqualTo(dressed), "the dress's at the band's far side");
        Assert.That(ground.Look(MadeLook.Field, new Vector2(-far, far * 0.5f)), Is.EqualTo(dressed), "the band runs round the valley's square");
        float jump = Mathf.Max(Mathf.Abs(file.r - dressed.r), Mathf.Max(Mathf.Abs(file.g - dressed.g), Mathf.Abs(file.b - dressed.b)));
        TestContext.Out?.WriteLine($"BAND {ValleyIsleDress.Blend:0} m: the green's step was {jump:0.000} a channel at once, now at most {most:0.0000} a metre");
        Assert.That(jump, Is.GreaterThan(0.01f), "the file's green and the dress's differ");
        Assert.That(most, Is.LessThan(jump / ValleyIsleDress.Blend * 2f), "no step: at most twice the even share a metre");
    }

    [Test]
    public void EachCircleHasItsSiteOrSight()
    {
        var d = Dress();
        TestContext.Out?.WriteLine($"BIOME {d.biome.id} ({d.biome.name}), warmth {ValleyIsleDress.Warmth:0.00}, wetness {ValleyIsleDress.IsleWetness:0.00}, strangeness {ValleyIsleDress.Strangeness:0.00}; nature: {d.nature.plants.Count} plants, {d.nature.stones.Count} stones, {d.nature.animals.Count} animals");
        foreach (var p in d.places)
            TestContext.Out?.WriteLine($"circle {p.circle + 1}: {(p.site != null ? "site" : "sight")} {p.Id}, {p.Name}, at ({p.at.x:0}, {p.at.y:0}), {p.radius:0} m round");
        Assert.That(d.places.Select(p => p.circle), Is.EqualTo(Enumerable.Range(0, ValleyIsleDress.Circles.Length)), "one place in each circle, in order");
        Assert.That(d.places.Select(p => p.Id).Distinct().Count(), Is.EqualTo(d.places.Count), "no kind twice");
        var ground = IsleFileGroundTests.Isle();
        foreach (var p in d.places)
        {
            var circle = ValleyIsleDress.Circles[p.circle];
            bool water = p.sight != null && (p.sight.place == SightPlace.Lake || p.sight.place == SightPlace.River) || p.site != null && p.site.need == SiteNeed.Lake;
            for (int k = 0; k <= 16; k++)
            {
                var at = k == 16 ? p.at : Round(p.at, p.radius, k);
                Assert.That(circle.Holds(at), Is.True, $"{p.Name}'s footprint inside circle {p.circle + 1}");
                var look = ground.GroundAt(at);
                Assert.That(look, Is.Not.EqualTo(MadeLook.Sea), $"{p.Name} on land");
                if (!water) Assert.That(MadeLooks.Water(look), Is.False, $"{p.Name} off the water");
            }
            if (p.site != null) Assert.That(p.site.Suits(d.biome, ValleyIsleDress.Strangeness, SiteSize.Large), Is.True, $"{p.Name} belongs to {d.biome.id}");
            else Assert.That(p.sight.biomes.Length == 0 || p.sight.biomes.Contains(d.biome.id), Is.True, $"{p.Name} belongs to {d.biome.id}");
        }
    }

    [Test]
    public void TheBiomeIsThePlacesAndTheDressTheSameEveryTime()
    {
        var a = Dress();
        var b = ValleyIsleDress.Of(IsleFileGroundTests.Isle());
        Assert.That(b.biome, Is.SameAs(a.biome));
        Assert.That(b.places.Select(p => (p.Id, p.at)), Is.EqualTo(a.places.Select(p => (p.Id, p.at))));
        foreach (var other in Biomes.All)
            Assert.That(other.Fit(ValleyIsleDress.Warmth, ValleyIsleDress.IsleWetness, ValleyIsleDress.Strangeness), Is.LessThanOrEqualTo(a.biome.Fit(ValleyIsleDress.Warmth, ValleyIsleDress.IsleWetness, ValleyIsleDress.Strangeness)), other.id);
        Assert.That(a.nature.of, Is.SameAs(Natures.Of(a.biome.id)));
        Assert.That(a.nature.plants, Is.Not.Empty);
    }
    [Test]
    public void HandedInTheWorldHandsOutTheDressedIsleWithItsFivePlaces()
    {
        var world = new IslandWorld();
        Assert.That(world.Valley(1), Is.Null, "no isle before its ground is handed in");
        var handed = ValleyIsleDress.HandIn(world, IsleFileGroundTests.Folder());
        var valley = world.Valley(1);
        Assert.That(valley, Is.Not.Null, "the isle once handed in");
        Assert.That(valley.made, Is.SameAs(world.ValleyGround));
        Assert.That(handed.places.Select(p => (p.Id, p.at)), Is.EqualTo(Dress().places.Select(p => (p.Id, p.at))), "its five places as dressed");
        Assert.That(handed.places.Count(p => p.site != null && p.site.tier == SiteTier.Major), Is.EqualTo(ValleyIsleDress.Circles.Length), "a major site in each circle");
        var ground = ValleyIsleDress.Of(IsleFileGroundTests.Isle().Eased()).Ground;
        foreach (var at in new[] { new Vector2(-900f, 0f), new Vector2(0f, 0f), new Vector2(385f, -380f), new Vector2(-729f, -498f) })
        {
            Assert.That(valley.made.LookAt(at), Is.EqualTo(ground.LookAt(at)), $"the dressed look at {at}");
            Assert.That(valley.Height(valley.centre + at), Is.EqualTo(IslandPlan.MakeValley(1, ground).Height(valley.centre + at)), $"the height at {at}");
        }
    }
}
