using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The islands shaped by thousands of years of water (OldLand, #1770): the plain sums tell the maker's own hills and coves, the shore, the sea's bed and the sand stay where the coast laid them, the peak still stands with rock breaking through beside it, most of the water comes out in bays, each lake it made holds water and runs over one lip, no other water stands, a great island wears too, a cone only on its wet side, one answer to the bit, and with no years the island is the one it was.
public class OldLandTests
{
    static IslandRecipe Recipe(string biome, Landform form, int seed, float radius, float peak, bool old = true)
    {
        var r = IslandRecipe.Of(Biomes.Find(biome), seed, IslandScale.Large);
        (r.form, r.radius, r.peak, r.stretch) = (form, radius, peak, Mathf.Min(r.stretch, 1.4f));
        if (old) r.Aged();
        return r;
    }

    static readonly (string, Landform, int, float, float)[] Kinds =
    {
        ("jungle", Landform.Dome, 537, 551f, 255f), ("jungle", Landform.Ridge, 12, 300f, 150f), ("jungle", Landform.Mesa, 5, 281f, 159f), ("thorn", Landform.Mesa, 3, 338f, 60f),
        ("downs", Landform.Rolling, 8, 343f, 60f), ("cone", Landform.Dome, 2, 300f, 220f), ("palms", Landform.Twins, 6, 300f, 60f), ("palms", Landform.Crescent, 7, 300f, 50f), ("moor", Landform.Mesa, 4, 350f, 90f), ("rust", Landform.Ridge, 6, 400f, 110f),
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
            var r = Recipe(k.Item1, k.Item2, k.Item3, k.Item4, k.Item5);
            var shape = new IslandShape(r.Young());
            var plain = new PlainHills(r);
            float most = 0f;
            foreach (var p in Over(shape, 17f))
            {
                float h = shape.Natural(p, out float inland, out _);
                if (p.magnitude > IslandShape.MiddleWithin && inland > 0.1f) most = Mathf.Max(most, Mathf.Abs((float)plain.Height(p.x, p.y, out _, out _) - h));
            }
            Assert.Less(most, 0.35f, r.Line());
        }
    }

    [Test]
    public void TheShoreTheSeaAndTheSandStayWhereTheyWere()
    {
        for (int i = 0; i < Kinds.Length; i++)
        {
            var now = Worn.Value[i];
            var was = new IslandShape(now.recipe.Young());
            int held = 0, moved = 0;
            foreach (var p in Over(was, 11f))
            {
                float h = was.Natural(p, out float inland, out bool lake), worn = now.Natural(p, out _, out bool laked);
                Assert.AreEqual(h > 0f, worn > 0f, $"{was.recipe.Line()} at {p}");
                if (inland <= 0f) Assert.AreEqual(h, worn, $"{was.recipe.Line()} at {p}");
                if (inland <= 0f || lake || laked || inland > OldLand.ShoreHeld - 6f && (inland > OldLand.SandHeld - 6f || was.BeachAt(p) < 1f)) continue;
                if (h > IslandShape.LandFloor && !lake) Assert.GreaterOrEqual(worn, Mathf.Min(h, OldLand.Dry) - 1e-4f, "green ground was worn down to sand");
                held++;
                if (Mathf.Abs(h - worn) > 0.05f) moved++;
            }
            Assert.Less(moved, held * 0.12f, $"{was.recipe.Line()}: more than the outlets' notches");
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
            Assert.That(top, Is.InRange(before * 0.6f, before * 1.62f), now.recipe.Line());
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

    const uint Kept = 3699542935;

    [Test]
    public void TheYoungTheLowAndTheStrangeKeepTheirHills()
    {
        foreach (string id in new[] { "salt", "glass", "giant", "mangrove", "dryreef", "geode", "whalefall", "ice", "organ" }) Assert.IsNull(OldLandKind.Of(Biomes.Find(id)), id);
        Assert.IsNull(new IslandShape(Recipe("jungle", Landform.Dome, 1, 300f, 100f, false)).Old);
        Assert.AreEqual(0, OldLandKind.YearsOf(Recipe("cone", Landform.Caldera, 1, 300f, 200f)));
        Assert.AreEqual(0, OldLandKind.YearsOf(Recipe("palms", Landform.Dome, 1, 30f, 15f)));
    }

    [Test]
    public void ARustTablelandStandsAsItDoesToday() => Assert.AreEqual(0, OldLandKind.YearsOf(Recipe("rust", Landform.Mesa, 1, 300f, 90f)));

    const int Looked = 60;

    [Test]
    public void NoLakeSpillsOverAGorgesWall()
    {
        int both = 0;
        foreach (var placed in IslandLayout.All(1, IslandWorld.Current.HandMade(1)).Where(p => p.recipe.form != Landform.Valleys).Take(Looked))
        {
            var r = placed.recipe;
            r.Granted = SiteGrant.None;
            r.Aged();
            if (!r.aged) continue;
            r.brooks = true;
            var shape = Old(r);
            IslandMaker.Settle(shape, SiteGrant.None);
            if (shape.gorge == null || shape.Water.lakes.Count == 0) continue;
            both++;
            foreach (var river in shape.rivers.Where(x => x.plan != shape.gorge)) Assert.IsFalse(OldStreams.Plunges(river.plan), placed.key.ToString());
        }
        Assert.Greater(both, 0, "no island of these holds a lake and a gorge any more: look at more");
    }

    [Test]
    public void TheBrokenCliffsSpareTheTrailUpWornLand()
    {
        var r = IslandLayout.All(1, IslandWorld.Current.HandMade(1)).Find(p => p.key == 537460770).recipe;
        Assert.IsNull(CliffsKept.TrailOver(IslandGrowth.For(IslandMaker.Fitted(r, out _), null, 1, Vector2.up), null), "today's land is not changed by it");
        r.Granted = SiteGrant.None;
        r.Aged();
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
        r.Granted = SiteGrant.None;
        r.Aged();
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
    public void MostOfTheWaterComesOutInBaysAndTheBeachesLieThere()
    {
        double bays = 0.0, all = 0.0;
        foreach (var s in Worn.Value)
        {
            Assert.IsNotNull(s.Told, s.recipe.Line());
            foreach (double bay in s.Told.bearings) Assert.AreNotEqual(ShorePlace.Point, s.Told.PlaceAt(bay), s.recipe.Line());
            foreach (var line in s.Old.streams)
            {
                var mouth = line[line.Count - 1];
                double water = mouth.z * mouth.z;
                all += water;
                if (s.Told.PlaceAt(IslandShape.Bearing(new Vector2(mouth.x, mouth.y))) != ShorePlace.Point) bays += water;
            }
        }
        Assert.Greater(bays / all, 0.75);
    }

    static IslandShape Wet(string biome, Landform form, int seed, float radius, float peak)
    {
        var r = Recipe(biome, form, seed, radius, peak, false);
        r.wetness = 0.9f;
        r.Aged();
        return Old(r);
    }

    [Test]
    public void TheLakesTheyMadeHoldWaterAndNoOtherWaterStands()
    {
        int made = 0, held = 0;
        foreach (var s in new[] { Wet("moor", Landform.Ridge, 21, 420f, 90f), Wet("jungle", Landform.Dome, 22, 450f, 180f), Wet("pines", Landform.Ridge, 23, 400f, 110f), Wet("palms", Landform.Dome, 24, 420f, 48f), Wet("bamboo", Landform.Dome, 25, 430f, 55f) })
        {
            HillWater.Lay(s, true);
            made += s.Old.lakes.Count;
            Assert.LessOrEqual(s.Water.lakes.Count, s.Old.lakes.Count, s.recipe.Line());
            foreach (var l in s.Old.lakes)
            {
                var at = s.Old.At((int)(l.x * 256.0), (int)(l.y * 256.0));
                var lake = s.LakeOn(at);
                if (lake == null) continue;
                held++;
                Assert.AreEqual(l.surface, lake.surface, 1.2f, s.recipe.Line());
                Assert.Greater(lake.area, HillWater.LakeLeast);
            }
        }
        Assert.GreaterOrEqual(made, 5);
        Assert.GreaterOrEqual(held, made - 1);
    }

    [Test]
    public void RockBreaksThroughTheTopsAndTheHighestPlaceIsLeftToStandOn()
    {
        foreach (var s in Worn.Value)
        {
            var tors = s.Old.Tors().ToList();
            if (TurfHolds.On(s.recipe))
            {
                Assert.IsEmpty(tors, s.recipe.Line());
                continue;
            }
            Assert.GreaterOrEqual(tors.Count, 2, s.recipe.Line());
            foreach (var t in tors)
            {
                var at = new Vector2(t.x, t.y);
                float round = 0f, steepest = 0f;
                for (int k = 0; k < 12; k++)
                {
                    var way = IslandShape.Compass(k * 30f);
                    round += s.Natural(at + way * (t.z * 1.4f)) / 12f;
                    for (float d = 0f; d < t.z * 1.3f; d += 1f) steepest = Mathf.Max(steepest, Mathf.Abs(s.Natural(at + way * (d + 1f)) - s.Natural(at + way * d)));
                }
                Assert.Greater(s.Natural(at), round + 0.4f, s.recipe.Line());
                Assert.Greater(steepest, 0.5f, s.recipe.Line());
            }
        }
    }

    [Test]
    public void ALowPalmIslandIsGreenToItsTopWithNoRockInItsGrass()
    {
        const float Step = 4f, Inland = 60f;
        var r = IslandRecipe.Of(Biomes.Find("palms"), 5, IslandScale.Large);
        (r.form, r.radius, r.peak, r.stretch) = (Landform.Dome, 420f, 70f, 1.1f);
        r.Aged();
        var shape = Old(r);
        for (float y = -500f; y < 500f; y += Step)
            for (float x = -500f; x < 500f; x += Step)
            {
                var p = new Vector2(x, y);
                if (shape.Inland(p, out _) < Inland) continue;
                float h = shape.Natural(p), dx = shape.Natural(p + Vector2.right * Step) - h, dy = shape.Natural(p + Vector2.up * Step) - h;
                Assert.Less(Mathf.Sqrt(dx * dx + dy * dy) / Step, BrokenCliffs.Steep, $"steep enough for broken rock at {p}");
            }
    }

    [Test]
    public void WornLandLaysNoStreamOfItsOwnButWhereStreamsAreRiversToFollow()
    {
        int with = 0, lines = 0;
        foreach (var placed in IslandLayout.All(1, IslandWorld.Current.HandMade(1)).Where(p => p.recipe.form == Landform.Dome && p.recipe.wetness > OldLand.LakesWet && p.recipe.peak > 40f).Take(4))
            foreach (bool brooks in new[] { false, true })
            {
                var r = placed.recipe.Copied();
                r.Granted = SiteGrant.None;
                r.Aged();
                if (!r.aged) continue;
                r.brooks = brooks;
                var shape = Old(r);
                IslandMaker.Settle(shape, SiteGrant.None);
                int own = shape.rivers.Count(x => x.plan != shape.gorge);
                if (brooks) with += own;
                else Assert.LessOrEqual(own, 1, $"{placed.key} has streams nobody can follow");
                lines += shape.Old.streams.Count;
            }
        Assert.Greater(with, 3);
        Assert.Greater(lines, with, "the lines are handed on whether or not a stream is drawn");
    }

    [Test]
    public void TheOrganPipesStandAsTheyWereMade()
    {
        var r = Recipe("organ", Landform.Mesa, 4, 350f, 90f);
        Assert.That((r.Years, r.aged, r.coast), Is.EqualTo((0, false, 0f)), "its wall of columns at the beach is the island");
    }

    [Test]
    public void AValleysFloorBendsUpIntoItsSidesWithNoStepAlongIt()
    {
        const float Step = 4f;
        float most = 0f;
        foreach (var shape in new[] { Old(Recipe("pines", Landform.Dome, 21, 420f, 120f)), Old(Recipe("jungle", Landform.Ridge, 12, 380f, 150f)) })
        {
            int steps = 0, looked = 0;
            foreach (var p in Over(shape, 6f))
            {
                float h = shape.Natural(p);
                if (h < 4f || shape.Inland(p, out _) < 90f) continue;
                float Slope(Vector2 q, Vector2 d) => (shape.Natural(q + d * Step) - shape.Natural(q)) / Step;
                foreach (var d in new[] { Vector2.right, Vector2.up })
                {
                    float before = Slope(p - d * 3f * Step, d), here = Slope(p, d), after = Slope(p + d * 3f * Step, d);
                    looked++;
                    if (Mathf.Abs(before) < 0.12f && Mathf.Abs(after) < 0.12f && Mathf.Abs(here) > 0.4f) steps++;
                }
            }
            most = Mathf.Max(most, steps / (float)looked);
        }
        TestContext.Out?.WriteLine($"a riser between two flats at {most * 1000f:0.0} looks in a thousand");
        Assert.Less(most, 0.002f);
    }

    [Test]
    public void AWornLakeHasWaterComingInFromAbove()
    {
        int lakes = 0, fed = 0;
        foreach (var shape in Worn.Value.Where(s => s.Old != null))
        {
            lakes += shape.Old.lakes.Count;
            fed += shape.Old.inlets.Count;
            foreach (var line in shape.Old.inlets)
            {
                Vector2 rises = line[0], ends = line[^1];
                Assert.Greater(shape.Natural(rises), shape.Natural(ends) + 1f, $"{shape.recipe.Line()}: the way into the lake comes down");
            }
        }
        TestContext.Out?.WriteLine($"{fed} of {lakes} lakes have a way in");
        Assert.GreaterOrEqual(fed * 3, lakes * 2);
    }

    [Test]
    public void AConeIsGulliedOnItsWetSideAndWholeOnItsDry()
    {
        foreach (int seed in new[] { 2, 3, 4 })
        {
            var now = Old(Recipe("cone", Landform.Dome, seed, 400f, 230f));
            var was = new IslandShape(now.recipe.Young());
            var gullies = new YoungGullies(now.recipe);
            float wet = 0f, dry = 0f;
            foreach (var p in Over(was, 9f))
            {
                if (was.Inland(p, out _) < 90f) continue;
                float off = Mathf.Abs(was.Natural(p) - now.Natural(p));
                bool tor = now.Old.Tors().Any(t => (new Vector2(t.x, t.y) - p).magnitude < t.z * 1.5f + 4f);
                if (gullies.Wet(p.x, p.y) <= 0.0 && !tor) dry = Mathf.Max(dry, off);
                else wet = Mathf.Max(wet, off);
            }
            Assert.Greater(wet, 15f, now.recipe.Line());
            Assert.Less(dry, 5f, now.recipe.Line());
        }
    }

    [Test]
    public void AnIslandHandsOnTheLinesItsValleysRunIn()
    {
        var s = Worn.Value[1];
        IMadeGround ground = new MadeGround(s, s.recipe.Reach, 4f);
        var lines = ((IValleyLines)ground).ValleyLines;
        Assert.AreEqual(s.Old.streams.Count, lines.Count);
        Assert.Greater(lines.Count, 0);
        foreach (var line in lines) Assert.Greater(s.Natural(new Vector2(line[0].x, line[0].y)), s.Natural(new Vector2(line[line.Count - 1].x, line[line.Count - 1].y)) - 0.5f);
        Assert.AreEqual(0, ((IValleyLines)new MadeGround(new IslandShape(s.recipe.NeverWorn()), s.recipe.Reach, 4f)).ValleyLines.Count);
    }

    static IslandRecipe Great(string biome, int seed)
    {
        var r = IslandRecipe.Of(Biomes.Find(biome), seed, IslandScale.Broad);
        r.Aged();
        return r;
    }

    [Test]
    public void AGreatIslandWearsTooAndKeepsItsHeightItsShoreAndItsLandings()
    {
        foreach (var (biome, seed) in new[] { ("jungle", 5), ("downs", 6) })
        {
            var r = Great(biome, seed);
            Assert.AreEqual(Landform.Valleys, r.form);
            Assert.Greater(r.Years, 0);
            var now = Old(r);
            var was = new IslandShape(r.Young());
            float top = 0f, before = 0f;
            foreach (var p in Over(was, 41f))
            {
                float a = was.Natural(p), b = now.Natural(p);
                (before, top) = (Mathf.Max(before, a), Mathf.Max(top, b));
                Assert.AreEqual(a > 0f, b > 0f, $"{r.Line()} at {p}");
            }
            Assert.That(top, Is.InRange(before * 0.6f, before * 1.4f), r.Line());
            Assert.GreaterOrEqual(IslandCheck.Landings(now).Count, IslandMaker.LandingsOnBig);
            Assert.AreEqual(now.Old.Print, Old(r.Copied()).Old.Print);
        }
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
