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

    static float WideAt(SeaRockBody body, float y, float toward)
    {
        float half = body.shape.wide * 1.7f + 3f, least = float.MaxValue, most = float.MinValue;
        Vector3 along = new(Mathf.Cos(toward), 0f, Mathf.Sin(toward)), deep = new(-along.z, 0f, along.x);
        for (float a = -half; a <= half; a += 0.12f)
            for (float b = -half; b <= half; b += 0.35f)
                if (body.Solid(along * a + deep * b + Vector3.up * y))
                {
                    (least, most) = (Mathf.Min(least, a), Mathf.Max(most, a));
                    break;
                }
        return Mathf.Max(0f, most - least);
    }

    [Test]
    public void TheSeaCutsANotchAndNotAStem([ValueSource(nameof(Forms))] SeaRockForm form, [Values(3, 14, 29, 41, 58, 77)] int seed)
    {
        var body = new SeaRockBody(form, (SeaStone)(seed % SeaStones.Count), seed);
        body.shape.fallen.Clear();
        System.Threading.Tasks.Parallel.For(0, 4, k =>
        {
            float toward = k * Mathf.PI / 4f, foot = float.MaxValue, over = 0f;
            for (float y = 0f; y < Mathf.Min(1.5f, 0.4f * body.shape.top); y += 0.15f) foot = Mathf.Min(foot, WideAt(body, y, toward));
            for (float y = Mathf.Min(1.5f, 0.4f * body.shape.top); y < body.shape.top; y += 0.4f) over = Mathf.Max(over, WideAt(body, y, toward));
            Assert.GreaterOrEqual(foot, 0.9f * over, $"{form} {seed} seen from {45 * k} degrees");
        });
    }

    [Test]
    public void NoBoardFloatsBesideTheFoot([ValueSource(nameof(Forms))] SeaRockForm form, [Values(3, 14, 29)] int seed)
    {
        if (form is SeaRockForm.Shelf or SeaRockForm.SealRock) return;
        var body = new SeaRockBody(form, (SeaStone)(seed % SeaStones.Count), seed);
        float half = body.shape.wide * 1.7f + 3f;
        int thin = 0, all = 0;
        for (float x = -half; x <= half; x += 0.2f)
            for (float z = -half; z <= half; z += 0.2f)
            {
                if (!body.Solid(new Vector3(x, 0.05f, z))) continue;
                float low = 0.05f, high = 0.05f;
                while (low > -0.6f && body.Solid(new Vector3(x, low, z))) low -= 0.05f;
                while (high < 0.6f && body.Solid(new Vector3(x, high, z))) high += 0.05f;
                (thin, all) = (thin + (high - low < 0.3f ? 1 : 0), all + 1);
            }
        Assert.Less(thin, 0.02f * all, "share of the stone at the water that is a thin board");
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
    public void TheArchIsOneMassTheSeaHasCutThrough([Values(3, 14, 29, 77)] int seed)
    {
        var shape = SeaRockForms.Of(SeaRockForm.Arch, seed);
        float Wide(float y, float side)
        {
            int inside = 0;
            for (float x = 0f; x < 20f; x += 0.1f)
                if (shape.At(new Vector3(side * x, y, 0f), out _) < 0f) inside++;
            return inside * 0.1f;
        }
        float left = Wide(1f, -1f), right = Wide(1f, 1f), heavy = Mathf.Max(left, right), light = Mathf.Min(left, right);
        Assert.Greater(light, 1.8f);
        Assert.Greater(heavy, light * 1.4f, "one leg is heavier than the other");
        float RoofAt(float x) => Enumerable.Range(0, 120).Select(k => 1f + 0.1f * k).First(y => shape.At(new Vector3(x, y, 0f), out _) < 0f);
        Assert.Greater(RoofAt(0f), RoofAt(2.6f) + 0.7f, "the roof's underside is round");
        Assert.Greater(RoofAt(0f), RoofAt(-2.6f) + 0.7f);
        Assert.Greater(Wide(5f, -1f) + Wide(5f, 1f), 5f, "thick shoulders");
    }

    [Test]
    public void NoThinSlabLiesOnATop([Values(SeaRockForm.BrokenTooth, SeaRockForm.Stair, SeaRockForm.Anvil, SeaRockForm.SplitLoaf)] SeaRockForm form, [Values(3, 14, 29)] int seed)
    {
        foreach (SeaStone stone in System.Enum.GetValues(typeof(SeaStone)))
        {
            var body = new SeaRockBody(form, stone, seed);
            int tops = 0, thin = 0;
            body.shape.flare = 0f;
            for (int k = 0; k < 600; k++)
            {
                var at = new Vector3((Seeded.Unit(seed, k, 1) - 0.5f) * 2f * body.shape.wide, body.shape.top + 1f, (Seeded.Unit(seed, k, 2) - 0.5f) * 2f * body.shape.wide);
                while (at.y > 1.8f && body.shape.At(at, out _) > 0f) at.y -= 0.02f;
                var under = at + Vector3.down * 0.3f;
                if (at.y <= 1.8f || body.shape.At(under, out _) > -0.1f) continue;
                tops++;
                if (body.In(at).bed != body.In(under).bed) thin++;
            }
            Assert.Greater(tops, 15);
            Assert.Less(thin / (float)tops, 0.15f, $"{form} {stone}: {thin} of {tops}");
        }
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
    public void NoSliverStandsInTheSplitLoafsGap([Values(3, 14, 29, 41, 58, 77)] int seed)
    {
        var shape = SeaRockForms.Of(SeaRockForm.SplitLoaf, seed);
        var aside = Vector3.right * 0.12f;
        Assert.IsFalse(Of(SeaRockForm.SplitLoaf, seed).levels[0].corners.Any(c => c.at.y > 0.2f && shape.InACut(c.at - aside) && shape.InACut(c.at + aside)));
    }

    [Test]
    public void SprayBurstsAllRoundTheStoneAtTheWater([ValueSource(nameof(Forms))] SeaRockForm form)
    {
        var foot = Of(form, 14).foot;
        for (int level = 0; level < SeaRockFoam.Levels; level++)
        {
            var all = SeaRockFoam.Bursts(foot, level);
            Assert.GreaterOrEqual(all.Count, form == SeaRockForm.Arch ? 3 : 5);
            Assert.LessOrEqual(all.Count, SeaRockFoam.MostBursts);
            foreach (var (at, _) in all) Assert.Less(SeaRockFoam.Off(foot, at.x, at.y), 0.6f, "at the stone's edge");
        }
    }

    [Test]
    public void TheWhiteWaterIsLighterTheFartherOffItIs([ValueSource(nameof(Forms))] SeaRockForm form)
    {
        var sheets = SeaRockFoam.Sheets(Of(form, 14).foot, form == SeaRockForm.Shelf);
        Assert.AreEqual(SeaRockFoam.Levels, sheets.Length);
        Assert.Less(sheets[1].corners.Length, sheets[0].corners.Length * 0.6f);
        Assert.Less(sheets[2].corners.Length, sheets[0].corners.Length * 0.4f);
        Assert.AreEqual(0, SeaRockFoam.LevelAt(60f));
        Assert.AreEqual(2, SeaRockFoam.LevelAt(500f));
        if (form == SeaRockForm.Shelf) Assert.IsTrue(sheets.All(s => s.corners.Any(c => c.at.y == 1f)), "spray stands on the shelf from afar too");
    }

    [Test]
    public void BirdsStandOnTheShelfUntilABoatComesAndComeBack([Values(3, 14, 29)] int seed)
    {
        var perches = Of(SeaRockForm.Shelf, seed).foot.Perches(SeaBirds.OnAShelf);
        Assert.AreEqual(SeaBirds.OnAShelf, perches.Count);
        for (int b = 0; b < perches.Count; b++)
        {
            Assert.Greater(perches[b].y, 0.2f);
            var stands = SeaBirds.Standing(seed, b, 50.0, 1f, perches[b], 190f);
            Assert.AreEqual(perches[b], stands.at);
            Assert.AreEqual(1f, stands.stands);
            var flies = SeaBirds.Standing(seed, b, 50.0, 1f, perches[b], 10f);
            Assert.AreEqual(0f, flies.stands);
            Assert.AreEqual(SeaBirds.Keeps(seed, b, 50.0, 1f).at.y, flies.at.y, 0.01f);
            Assert.Less(SeaBirds.UpFrom(seed, b) - SeaBirds.UpFor, SeaBirds.UpFirst);
        }
    }

    [Test]
    public void AGullIsRoundAndLeansIntoItsTurn()
    {
        var gull = new GullShape();
        Assert.IsTrue(gull.tris.All(t => t < gull.at.Count));
        Assert.That(gull.tris.Count / 3, Is.InRange(100, 220));
        Assert.AreEqual(1f, gull.at.Max(p => p.x) - gull.at.Min(p => p.x), 0.01f);
        for (int b = 0; b < 6; b++)
        {
            var one = SeaBirds.Keeps(7, b, 40.0, 3f);
            var up = SeaBirds.Leans(one);
            Assert.Less(Vector3.Dot(new Vector3(up.x, 0f, up.z), new Vector3(one.at.x, 0f, one.at.z)), 0f, "toward the middle of its round");
        }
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
    public void AVoiceIsAHailAndAShoutCarriesFarther()
    {
        Assert.IsTrue(FisherAtNight.Hailed(150f, true, 0f));
        Assert.IsFalse(FisherAtNight.Hailed(200f, true, 0f));
        Assert.IsFalse(FisherAtNight.Hailed(20f, false, 0f));
        Assert.IsFalse(FisherAtNight.Hailed(20f, false, 0.05f), "a breath in the microphone is no hail");
        Assert.IsTrue(FisherAtNight.Hailed(60f, false, 0.25f));
        Assert.IsFalse(FisherAtNight.Hailed(120f, false, 0.25f));
        Assert.IsTrue(FisherAtNight.Hailed(120f, false, 1f));
    }

    static SeaFolk folk;

    static SeaFolk Folk()
    {
        string under = System.AppContext.BaseDirectory;
        while (!System.IO.Directory.Exists(System.IO.Path.Combine(under, "unity/Assets/Resources"))) under = System.IO.Path.GetDirectoryName(under);
        return folk ??= new SeaFolk(System.IO.File.ReadAllBytes(System.IO.Path.Combine(under, "unity/Assets/Resources", SeaFolk.File + ".bytes")));
    }

    [Test]
    public void TheFisherSitsInTheBoatAndHoldsTheLine([Values(3, 14, 29)] int seed, [Values(true, false)] bool near)
    {
        var body = new FisherBody(Folk(), seed, near);
        var at = body.At(FisherAtNight.Now(30.0, new Vector3(0f, 1.6f, 200f), 200f, 0f, 100.0, 0f));
        Assert.IsTrue(at.corners.All(c => !float.IsNaN(c.at.x + c.at.y + c.at.z)));
        Assert.That(at.corners.Max(c => c.at.y), Is.InRange(1f, 1.75f));
        Assert.Greater(at.corners.Min(c => c.at.y), -0.3f);
        Assert.Less(at.tris.Length / 3, near ? 8200 : 2300);
        Assert.AreEqual(FisherBody.LineIn.x, at.corners.Max(c => c.at.x), 0.05f, "the line goes into the water beside the boat");
        Assert.Less(at.corners.Length, 65535);
    }

    [Test]
    public void TheFisherTurnsToACrewAndLiftsTheLamp()
    {
        var body = new FisherBody(Folk(), 3, false);
        Vector3[] Of(Vector3 crew, double since) => body.At(FisherAtNight.Now(30.0, crew, new Vector2(crew.x, crew.z).magnitude, FisherAtNight.Bearing(crew), since, 0f)).corners.Select(c => c.at).ToArray();
        Vector3[] far = Of(new Vector3(-300f, 1.6f, 0f), 100.0), near = Of(new Vector3(-12f, 1.6f, 0f), 100.0), other = Of(new Vector3(12f, 1.6f, 0f), 100.0), lifts = Of(new Vector3(-12f, 1.6f, 0f), 1.85);
        float Most(Vector3[] a, Vector3[] b) => Enumerable.Range(0, a.Length).Max(k => (a[k] - b[k]).magnitude);
        Assert.Greater(Most(far, near), 0.1f, "the head turns to who comes near");
        Assert.Greater(Most(near, other), 0.1f);
        Assert.Greater(Most(near, lifts), SeatedAt.LiftsBy * 0.9f, "the staff goes up");
        Assert.AreEqual(0f, FisherAtNight.Minds(300f));
        Assert.AreEqual(1f, FisherAtNight.Minds(20f));
        Assert.AreEqual(0f, FisherAtNight.Grips(100.0));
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
