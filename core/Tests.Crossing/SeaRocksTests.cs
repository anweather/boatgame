// The rocks at sea (Crossing/Rocks): every form has an outline of its own, stands whole on its foot and under its height; the arch lets a raft through; a rock is the same each time; a sea has one stone; the white water's sheet lies round the stone; a fisher is out by night and answers a hail once; the named ones are told in the way.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class SeaRocksTests
{
    static readonly SeaRockForm[] Forms = (SeaRockForm[])System.Enum.GetValues(typeof(SeaRockForm));
    static readonly Dictionary<(SeaRockForm, int), SeaRockMade> made = new();

    static SeaRockMade Of(SeaRockForm form, int seed)
    {
        lock (made) return made.TryGetValue((form, seed), out var known) ? known : made[(form, seed)] = new SeaRockMade(form, (SeaStone)(seed % SeaStones.Count), seed);
    }

    [Test]
    public void EachStandsWholeAndNoHigherThanItsForm([ValueSource(nameof(Forms))] SeaRockForm form, [Values(3, 14, 29)] int seed)
    {
        var rock = Of(form, seed);
        float high = rock.levels[0].corners.Max(c => c.at.y), most = SeaRockForms.HighOf(form).most * (form == SeaRockForm.Shelf ? 1.7f : 1.12f) + (form == SeaRockForm.BushSlab ? 2.4f : 0.6f);
        Assert.Greater(high, rock.top * 0.55f, "it stands as high as it should");
        Assert.Less(high, most);
        Assert.Greater(rock.levels[0].tris.Length, rock.levels[1].tris.Length);
        Assert.Greater(rock.levels[1].tris.Length, rock.levels[2].tris.Length);
        Assert.Less(rock.levels[2].tris.Length / 3, 900, "far off it is light");
        foreach (var level in rock.levels)
        {
            Assert.Less(level.corners.Length, CliffPacked.MostCorners);
            Assert.IsTrue(level.corners.All(c => !float.IsNaN(c.at.x + c.at.y + c.at.z)));
        }
    }

    [Test]
    public void NoneLosesItsHeadToABrokenNeck([ValueSource(nameof(Forms))] SeaRockForm form)
    {
        System.Threading.Tasks.Parallel.For(100, 140, seed =>
        {
            var rock = new SeaRockMade(form, (SeaStone)(seed % SeaStones.Count), seed);
            for (int level = 0; level < SeaRockMade.Levels; level++) Assert.Greater(rock.levels[level].corners.Max(c => c.at.y), rock.top * (form == SeaRockForm.Shelf ? 0.55f : 0.78f), $"{form} {seed} level {level}");
        });
    }

    static float[] Outline(SeaRockMade rock)
    {
        var tops = new float[24];
        foreach (var c in rock.levels[1].corners)
        {
            int k = Mathf.Clamp(Mathf.FloorToInt((c.at.x / rock.wide * 0.5f + 0.5f) * tops.Length), 0, tops.Length - 1);
            tops[k] = Mathf.Max(tops[k], c.at.y);
        }
        return tops;
    }

    [Test]
    public void NoTwoFormsHaveOneOutline()
    {
        Assert.GreaterOrEqual(Forms.Length, 9);
        for (int a = 0; a < Forms.Length; a++)
            for (int b = 0; b < a; b++)
            {
                float[] p = Outline(Of(Forms[a], 14)), q = Outline(Of(Forms[b], 14));
                float same = Enumerable.Range(0, p.Length).Sum(k => Mathf.Abs(p[k] - q[k])), turned = Enumerable.Range(0, p.Length).Sum(k => Mathf.Abs(p[k] - q[p.Length - 1 - k])), whole = Mathf.Max(p.Sum(), q.Sum());
                Assert.Greater(Mathf.Min(same, turned) / whole, 0.14f, $"{Forms[a]} and {Forms[b]}");
            }
    }

    [Test]
    public void ARaftSailsThroughTheArch([Values(3, 14, 29, 77)] int seed)
    {
        var body = new SeaRockBody(SeaRockForm.Arch, (SeaStone)(seed % SeaStones.Count), seed);
        for (float z = -12f; z <= 12f; z += 0.4f)
            for (float x = -2.6f; x <= 2.6f; x += 0.4f)
                for (float y = -1.2f; y <= 5.6f; y += 0.4f) Assert.IsFalse(body.Solid(new Vector3(x, y, z)), $"stone at {x} {y} {z}");
        Assert.IsTrue(Enumerable.Range(0, 40).Any(k => body.Solid(new Vector3(0f, 6.5f + 0.1f * k, 0f))), "and stone over it");
    }

    [Test]
    public void ARockIsTheSameEachTimeAndAnotherSeedsIsNot()
    {
        SeaRockMade one = new(SeaRockForm.Stair, SeaStone.Basalt, 5), again = new(SeaRockForm.Stair, SeaStone.Basalt, 5), other = new(SeaRockForm.Stair, SeaStone.Basalt, 6);
        CollectionAssert.AreEqual(one.levels[0].corners.Select(c => c.at).ToArray(), again.levels[0].corners.Select(c => c.at).ToArray());
        CollectionAssert.AreEqual(one.foot.plan, again.foot.plan);
        CollectionAssert.AreNotEqual(one.foot.plan, other.foot.plan);
    }

    [Test]
    public void ASeaHasOneStoneAndTheWorldAllFour()
    {
        var home = World.HomeCentre;
        int alike = 0, asked = 0;
        for (int k = 0; k < 400; k++)
        {
            var at = home + new Vector2(k * 700f, (k * 7919 % 23) * 2000f - 22000f);
            asked++;
            if (SeaStones.At(1, at) == SeaStones.At(1, at + new Vector2(600f, 300f))) alike++;
            Assert.AreEqual(SeaStones.At(1, at), SeaStones.At(1, at + new Vector2(World.Around, 0f)), "over the seam");
        }
        Assert.Greater(alike, asked * 0.88f);
        Assert.AreEqual(SeaStones.Count, Enumerable.Range(0, 400).Select(k => SeaStones.At(1, home + new Vector2(k * 700f, k % 9 * 5000f - 20000f))).Distinct().Count());
    }

    [Test]
    public void TheWhiteWaterLiesRoundTheStone([ValueSource(nameof(Forms))] SeaRockForm form)
    {
        var rock = Of(form, 14);
        var (corners, tris) = SeaRockFoam.Sheet(rock.foot);
        Assert.Less(tris.Length / 3, 3200);
        Assert.IsTrue(tris.All(t => t >= 0 && t < corners.Length));
        var lying = corners.Where(c => c.at.y == 0f).ToList();
        Assert.Greater(lying.Count, 60);
        Assert.IsTrue(lying.All(c => Mathf.Abs(c.at.x) <= rock.foot.planHalf + 0.01f));
        if (form != SeaRockForm.Shelf) Assert.IsTrue(corners.Any(c => c.at.y == 1f), "a fence at the stone");
    }

    [Test]
    public void TheTideLeavesTheStoneWetAndDriesIt()
    {
        Assert.AreEqual(0.8f, SeaRockFoam.Tide(0.8f, 0.8f, 0.2f, 0f, 5f).y, 1e-4f);
        Assert.Greater(SeaRockFoam.Tide(-0.5f, 0f, 0.8f, 2f, 5f).y, 0.3f);
        Assert.Less(SeaRockFoam.Tide(-0.5f, 0f, 0.8f, 30f, 5f).y, -0.4f);
    }

    [Test]
    public void SealsLieOnStoneOverTheWater([Values(3, 14, 29)] int seed)
    {
        var rock = new SeaRockMade(SeaRockForm.SealRock, SeaStone.Granite, seed, false);
        var perches = rock.foot.Perches(SealsAt.Count);
        Assert.AreEqual(SealsAt.Count, perches.Count);
        Assert.IsTrue(perches.All(p => p.y > 0.6f));
        foreach (var (at, _, _, _) in SealsAt.OnTheRock(seed, 300f, 100.0, perches, (x, z) => rock.foot.TopAt(x, z))) Assert.Greater(at.y, 0.5f);
        foreach (var (at, _, _, _) in SealsAt.OnTheRock(seed, 5f, 100.0, perches, (x, z) => rock.foot.TopAt(x, z))) Assert.Less(at.y, 0f);
    }

    [Test]
    public void WhatStandsAgainstTheSkyIsOnePiece()
    {
        foreach (var part in new[] { SeaThings.Seal(7, true), SeaThings.Mast(7), SeaThings.Fisher(7) })
        {
            Assert.Greater(part.tris.Length, 300);
            Assert.IsTrue(part.tris.All(t => t < part.corners.Length));
        }
        Assert.IsTrue(SeaThings.Mast(7).tris.Length < KitMesh.Of(HalfWayShapes.Wreck(7)).skins.Sum(s => s.triangles.Count));
    }

    [Test]
    public void AFisherIsOutByNightAndAnswersAHailOnce()
    {
        Assert.IsTrue(FisherAtNight.Out(21f) && FisherAtNight.Out(3f));
        Assert.IsFalse(FisherAtNight.Out(12f));
        Assert.AreEqual(0f, FisherAtNight.Lit(12f, 100f));
        Assert.AreEqual(1f, FisherAtNight.Lit(23f, 1500f));
        double answered = double.NegativeInfinity;
        int answers = 0;
        for (double t = 100.0; t < 105.0; t += 0.02)
            if (FisherAtNight.Answers(t, t, answered)) (answered, answers) = (t, answers + 1);
        Assert.AreEqual(1, answers);
        Assert.AreEqual(0f, FisherAtNight.Lifted(0.0));
        Assert.Greater(Enumerable.Range(0, 60).Max(k => FisherAtNight.Lifted(0.1 * k)), 0.9f);
        Assert.AreEqual(0f, FisherAtNight.Lifted(8.0));
    }

    [Test]
    public void TheTallAreRareAndAloneHaveNames()
    {
        int tall = 0, all = 0;
        var seen = new HashSet<SeaRockForm>();
        for (int n = 1; n <= 2000; n++)
        {
            var rock = SeaRockOf.At(1, n, Vector2.zero, LaidThing.Rock, n % 3 == 0);
            all++;
            if (rock.Tall) tall++;
            seen.Add(rock.form);
            Assert.AreEqual(rock.Tall, SeaRockOf.Named(1, rock.form, n) != null);
            Assert.IsFalse(rock.Tall && n % 3 != 0, "only one that leads");
        }
        Assert.That(tall / (float)all, Is.InRange(0.03f, 0.12f));
        Assert.AreEqual(11, seen.Count);
        Assert.AreEqual("Keep the Axe on your left hand.", SeaRockOf.Passed("the Axe", true, false));
    }
}
