using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The ordinary islands' hills shaped by thousands of years of water (OldLand, #1770): the plain sums tell the maker's own hills, the shore, the sea's bed and the beaches do not move, the peak still stands, one answer to the bit, and with no years the island is the one it was.
public class OldLandTests
{
    static IslandRecipe Recipe(string biome, Landform form, int seed, float radius, float peak, bool old = true)
    {
        var r = IslandRecipe.Of(Biomes.Find(biome), seed, IslandScale.Large);
        (r.form, r.radius, r.peak, r.stretch) = (form, radius, peak, Mathf.Min(r.stretch, 1.4f));
        if (old) r.Years = OldLandKind.YearsOf(r);
        return r;
    }

    static readonly (string, Landform, int, float, float)[] Kinds =
    {
        ("jungle", Landform.Dome, 537, 551f, 255f), ("jungle", Landform.Ridge, 12, 300f, 150f), ("jungle", Landform.Mesa, 5, 281f, 159f), ("thorn", Landform.Mesa, 3, 338f, 60f),
        ("downs", Landform.Rolling, 8, 343f, 60f), ("cone", Landform.Dome, 2, 300f, 220f), ("palms", Landform.Twins, 6, 300f, 60f), ("palms", Landform.Crescent, 7, 300f, 50f), ("organ", Landform.Mesa, 4, 350f, 90f), ("rust", Landform.Ridge, 6, 400f, 110f),
    };

    static readonly Lazy<List<IslandShape>> Worn = new(() => Kinds.Select(k => Old(Recipe(k.Item1, k.Item2, k.Item3, k.Item4, k.Item5))).ToList());

    static IslandShape Old(IslandRecipe r)
    {
        YoungLand.Know(r);
        return new IslandShape(r);
    }

    static IEnumerable<Vector2> Over(IslandShape s, float step)
    {
        float reach = s.recipe.OwnReach;
        for (float y = -reach; y <= reach; y += step)
            for (float x = -reach; x <= reach; x += step) yield return new Vector2(x, y);
    }

    [Test]
    public void ThePlainSumsTellTheMakersOwnHills()
    {
        foreach (var k in Kinds)
        {
            var r = Recipe(k.Item1, k.Item2, k.Item3, k.Item4, k.Item5, false);
            var shape = new IslandShape(r);
            var plain = new PlainHills(r);
            float most = 0f;
            foreach (var p in Over(shape, 17f))
            {
                float h = shape.Natural(p, out float inland, out _);
                if (p.magnitude > IslandShape.MiddleWithin && inland > 0.1f) most = Mathf.Max(most, Mathf.Abs((float)plain.Height(p.x, p.y, out _, out _) - h));
            }
            Assert.Less(most, 0.25f, r.Line());
        }
    }

    [Test]
    public void TheShoreTheSeaAndTheSandStayWhereTheyWere()
    {
        for (int i = 0; i < Kinds.Length; i++)
        {
            var now = Worn.Value[i];
            var was = new IslandShape(now.recipe.Young());
            foreach (var p in Over(was, 11f))
            {
                float h = was.Natural(p, out float inland, out bool lake), worn = now.Natural(p, out _, out bool laked);
                Assert.AreEqual(lake, laked);
                if (inland <= OldLand.ShoreHeld - 6f || (inland <= OldLand.SandHeld - 6f && was.BeachAt(p) >= 1f)) Assert.AreEqual(h, worn, 0.011f, $"{was.recipe.Line()} moved at {p}, {inland} m from the sea");
                else if (!lake) Assert.GreaterOrEqual(worn, Mathf.Min(h, h > IslandShape.LandFloor ? OldLand.Dry : IslandShape.LandFloor) - 1e-4f, "green ground was worn down to sand");
            }
        }
    }

    [Test]
    public void AHillIsCutAndItsPeakStillStands()
    {
        for (int i = 0; i < Kinds.Length; i++)
        {
            var now = Worn.Value[i];
            var was = new IslandShape(now.recipe.Young());
            float top = 0f, before = 0f, cut = 0f;
            foreach (var p in Over(was, 9f))
            {
                float h = was.Natural(p), worn = now.Natural(p);
                (top, before, cut) = (Mathf.Max(top, worn), Mathf.Max(before, h), Mathf.Max(cut, h - worn));
            }
            Assert.That(top, Is.InRange(before * 0.7f, before * 1.62f), now.recipe.Line());
            if (now.recipe.biome.id != "cone") Assert.Greater(cut, before * 0.08f, now.recipe.Line());
        }
    }

    [Test]
    public void TheSameRecipeIsTheSameLandToTheBit()
    {
        uint sum = 2166136261;
        foreach (var s in Worn.Value)
        {
            Assert.AreEqual(s.Old.Print, Old(s.recipe.Copied()).Old.Print);
            sum = unchecked((sum ^ s.Old.Print) * 16777619);
        }
        Assert.AreEqual(Kept, sum, "every worn island is another: say so, and keep the new sum");
    }

    const uint Kept = 2190147668;

    [Test]
    public void TheYoungTheLowAndTheStrangeKeepTheirHills()
    {
        foreach (string id in new[] { "salt", "glass", "giant", "mangrove", "dryreef", "geode", "whalefall", "ice" }) Assert.IsNull(OldLandKind.Of(Biomes.Find(id)), id);
        Assert.IsNull(new IslandShape(Recipe("jungle", Landform.Dome, 1, 300f, 100f, false)).Old);
        Assert.AreEqual(0, OldLandKind.YearsOf(Recipe("cone", Landform.Caldera, 1, 300f, 200f)));
        Assert.AreEqual(0, OldLandKind.YearsOf(Recipe("palms", Landform.Dome, 1, 30f, 15f)));
    }

    [Test]
    public void ARustTablelandStandsAsItDoesToday() => Assert.AreEqual(0, OldLandKind.YearsOf(Recipe("rust", Landform.Mesa, 1, 300f, 90f)));

    [Test]
    public void NoLakeSpillsOverAGorgesWall()
    {
        var r = IslandLayout.All(1, IslandWorld.Current.HandMade(1)).Find(p => p.key == 537591840).recipe;
        (r.Years, r.Granted) = (OldLandKind.YearsOf(r), SiteGrant.None);
        var shape = Old(r);
        IslandMaker.Settle(shape, SiteGrant.None);
        Assert.Greater(shape.Water.lakes.Count, 0, "world 1's palm twins hold no lake over their gorge any more: name another");
        foreach (var river in shape.rivers.Where(x => x.plan != shape.gorge)) Assert.IsFalse(OldStreams.Plunges(river.plan));
    }

    [Test]
    public void TheBrokenCliffsSpareTheTrailUpWornLand()
    {
        var r = IslandLayout.All(1, IslandWorld.Current.HandMade(1)).Find(p => p.key == 537460770).recipe;
        Assert.IsNull(CliffsKept.TrailOver(IslandGrowth.For(IslandMaker.Fitted(r, out _), null, 1, Vector2.up), null), "today's land is not changed by it");
        (r.Years, r.Granted) = (OldLandKind.YearsOf(r), SiteGrant.None);
        var ground = IslandGrowth.GroundOf(Old(r));
        var trail = CliffsKept.TrailOver(IslandGrowth.For(ground.shape, null, 1, Vector2.up, ground), null);
        float step = 2f;
        var kept = CliffsKept.Of(ground, ground, null, new(), null, null, Mathf.CeilToInt(2f * ground.reach / step) + 1, step, trail);
        for (int k = 1; k < trail.Count; k++)
            for (float t = 0f; t <= 1f; t += 0.1f)
            {
                var q = Vector3.Lerp(trail[k - 1], trail[k], t);
                Assert.IsTrue(kept.Exists(x => new Vector2(x.x - q.x, x.z - q.z).magnitude <= x.whole), $"nothing keeps the cliffs off the trail at {q}");
            }
    }

    [Test]
    public void AGorgeKeepsItsFallsItsBridgeAndTheGroundRoundIt()
    {
        var r = IslandLayout.All(1, IslandWorld.Current.HandMade(1)).Find(p => p.key == 537722816).recipe;
        (r.Years, r.Granted) = (OldLandKind.YearsOf(r), SiteGrant.None);
        var shape = Old(r);
        var young = new IslandShape(r.Young());
        Assert.IsNotNull(shape.Old.gorge, "world 1's bamboo island has a gorge no more: name another");
        IslandMaker.Settle(shape, SiteGrant.None);
        Assert.IsTrue(shape.gorge.HasGorge);
        Assert.AreEqual(shape.Old.gorge.bridgeA, shape.gorge.bridgeA);
        foreach (var q in shape.gorge.river) Assert.AreEqual(young.Natural(q.at), shape.Natural(q.at), 0.05f, $"the ground of the gorge at {q.at}");
        Assert.Greater(Over(shape, 23f).Max(p => Mathf.Abs(young.Natural(p) - shape.Natural(p))), 5f);
    }

    [Test]
    public void NoHomeIsLostAndNoneStandsOnASlope()
    {
        foreach (var k in Kinds)
        {
            var r = Recipe(k.Item1, k.Item2, k.Item3, k.Item4, k.Item5);
            IslandShape was = new(r.Young()), now = Old(r);
            var before = IslandMaker.Settle(was, SiteGrant.None);
            var after = IslandMaker.Settle(now, SiteGrant.None);
            int Homes(IslandSites s) => s.sites.Count(x => x.type.kind == SiteKind.Settlement && x.type.tier > SiteTier.Minor);
            Assert.GreaterOrEqual(Homes(after), Homes(before), r.Line());
            Assert.Greater(IslandCheck.Landings(now).Count, 0, r.Line());
            foreach (var s in after.sites.Where(x => x.type.kind == SiteKind.Settlement && x.type.tier > SiteTier.Minor)) Assert.Less(now.UnworkedSlope(s.at, 6f), 0.3f, $"{s.type.id} of {r.Line()}");
        }
    }

    [Test]
    public void ReadBackFromTheIslandsKeptItIsTheSameLand()
    {
        var r = Recipe("moor", Landform.Ridge, 9, 200f, 60f);
        var shape = IslandMaker.Fitted(r, out _);
        var sites = IslandMaker.Settle(shape, SiteGrant.None);
        Assert.IsTrue(IslandsKept.FromBytes("p", IslandsKept.Bytes("p", shape, sites), out var kept));
        foreach (var p in Over(shape, 13f)) Assert.AreEqual(shape.Height(p), kept.shape.Height(p));
    }

    [Test]
    public void OnlyWithItsSwitchAndNeverOnACitysIslandOrTheDinosaurs()
    {
        bool had = IslandWorld.Current.OldLand;
        try
        {
            foreach (bool on in new[] { false, true })
            {
                IslandWorld.Current.OldLand = on;
                var placed = IslandLayout.All(1);
                var w = WorldSites.Make(1, placed);
                Assert.AreEqual(on, placed.Any(p => p.recipe.Years > 0));
                Assert.IsFalse(placed.Any(p => p.recipe.Years > 0 && w.GrantOf(p) is SiteGrant.City or SiteGrant.Wild));
            }
        }
        finally { IslandWorld.Current.OldLand = had; }
    }

    [Test]
    public void ThePlainSumsAreTheMachinesToTwelvePlaces()
    {
        for (double a = -7.0; a < 7.0; a += 0.137)
        {
            Assert.AreEqual(Math.Sin(a), PlainSums.Sin(a), 1e-12);
            Assert.AreEqual(Math.Cos(a), PlainSums.Cos(a), 1e-12);
            Assert.AreEqual(Math.Exp(a), PlainSums.Exp(a), 1e-12 * Math.Max(1.0, Math.Exp(a)));
            Assert.AreEqual(Math.Pow(Math.Abs(a) + 0.001, 0.8), PlainSums.Pow(Math.Abs(a) + 0.001, 0.8), 1e-11);
            Assert.AreEqual(Math.Atan2(Math.Sin(a), Math.Cos(a * 1.7)), PlainSums.Atan2(Math.Sin(a), Math.Cos(a * 1.7)), 1e-10);
        }
    }
}
