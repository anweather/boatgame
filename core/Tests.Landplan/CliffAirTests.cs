// What moves before the Evening Door's cliffs and breaks at their foot held to plain rules (#1660): its birds are of a bird's size, thin upward, turn without a jump and stay off the rock's crest and the village's side; its falls run from lip to lip down to the sea and are gone before it in a wind; its great blocks stand in the shallows, clear of the way in, with the sea breaking round them; and the shaders move all of it by the same numbers.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

public class CliffAirTests
{
    static string Found(params string[] at)
    {
        for (var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory); d != null; d = d.Parent)
        {
            var path = Path.Combine(at.Prepend(d.FullName).ToArray());
            if (File.Exists(path) || Directory.Exists(path)) return path;
        }
        throw new FileNotFoundException(string.Join("/", at));
    }

    static readonly Lazy<DoorRock> rock = new(() => DoorRock.Read(Found("unity", "Assets", "StreamingAssets", EveningDoorHanded.FolderName)));
    static readonly Lazy<List<CliffBirds.Bird>> birds = new(() => CliffBirds.Of(rock.Value));

    [Test]
    public void TheBirdsAreManyAndThinUpward()
    {
        var all = birds.Value;
        int[] by = Enumerable.Range(0, 4).Select(k => all.Count(b => (int)(b.middle.y / 60f) == k)).ToArray();
        TestContext.Out.WriteLine($"{all.Count} birds, {all.Count(b => b.Sits)} of them sitting; by sixty metres of height {string.Join(", ", by)}");
        Assert.That(all, Has.Count.InRange(1800, CliffBirds.Flying + CliffBirds.Sitting));
        for (int k = 2; k < by.Length; k++) Assert.That(by[k], Is.LessThan(0.7f * by[k - 1]).Or.LessThan(30));
        Assert.That(by[2] + by[3], Is.LessThan(all.Count / 4));
        Assert.That(all.Select(b => b.size), Is.All.InRange(CliffBirds.Least, CliffBirds.Most));
    }

    [Test]
    public void ABirdTurnsWithoutAJumpAlsoWhenItsClockComesRound()
    {
        const float Step = 0.05f;
        foreach (var b in birds.Value.Where(b => !b.Sits).Take(300))
        {
            foreach (float from in new[] { 0f, 917.3f, CliffBirds.Period - Step })
            {
                var at = CliffBirds.At(b, from, out var ahead);
                var next = CliffBirds.At(b, (from + Step) % CliffBirds.Period, out _);
                float speed = (next - at).magnitude / Step;
                Assert.That(speed, Is.InRange(2f, 18f));
                Assert.That(Vector3.Dot(new Vector3(next.x - at.x, 0f, next.z - at.z).normalized, ahead), Is.GreaterThan(0.95f));
            }
        }
    }

    [Test]
    public void ItIsAllOneSmallMesh()
    {
        var p = CliffBirds.Laid(birds.Value);
        Assert.That(p.tris.Length / 3, Is.LessThan(15000));
        Assert.That(p.middle.Length, Is.LessThan(65000));
        Assert.That(p.tris.Max(), Is.EqualTo(p.middle.Length - 1));
        var falls = BlownFalls.Of(rock.Value);
        TestContext.Out.WriteLine($"{p.tris.Length / 3} faces of birds, {falls.tris.Count / 3} of falls and spray");
        Assert.That(falls.tris.Count / 3, Is.LessThan(4000));
    }

    [Test]
    public void AFallComesDownFromLipToLipToTheSea()
    {
        foreach (var t in BlownFalls.Threads)
        {
            var rows = BlownFalls.Fallen(rock.Value, t);
            Assert.That(rows[0].at.y, Is.GreaterThan(0.7f * t.to));
            Assert.That(rows[^1].at.y, Is.LessThan(0.1f));
            for (int k = 1; k < rows.Count; k++)
            {
                Assert.That(rows[k].at.y, Is.LessThanOrEqualTo(rows[k - 1].at.y + 1e-3f));
                Assert.That(Vector3.Dot(rows[k].at - rows[k - 1].at, new Vector3(t.outward.x, 0f, t.outward.y)), Is.GreaterThan(-1e-3f));
            }
            float longest = rows.Max(r => r.age);
            TestContext.Out.WriteLine($"{rows.Count} rows, {rows.Count(r => r.strikes)} lips and landings, {longest:0.0} s its longest fall");
            Assert.That(longest, Is.GreaterThan(1.5f));
        }
    }

    [Test]
    public void AWindTakesAFallBeforeTheSeaAndACalmLeavesIt()
    {
        Assert.That(BlownFalls.Left(0f, 4f), Is.EqualTo(1f));
        Assert.That(BlownFalls.Left(2f, 3f), Is.GreaterThan(0.85f));
        Assert.That(BlownFalls.Left(12f, 3f), Is.Zero);
        var outward = Vector3.right;
        Assert.That(BlownFalls.Carried(Vector3.left * 10f, outward, 3f).magnitude, Is.LessThan(0.12f * BlownFalls.Carried(Vector3.forward * 10f, outward, 3f).magnitude), "no fall is blown into the rock");
        for (float age = 0.1f; age < 5f; age += 0.1f) Assert.That(BlownFalls.Carried(Vector3.right * 5f, outward, age).x, Is.GreaterThan(BlownFalls.Carried(Vector3.right * 5f, outward, age - 0.1f).x));
    }

    [Test]
    public void TheGreatBlocksStandInTheShallowsClearOfTheWayIn()
    {
        var blocks = RockShoals.Blocks(rock.Value).Where(s => rock.Value.Round(s) > 3.5f).ToList();
        TestContext.Out.WriteLine($"{blocks.Count} blocks, the largest {2f * blocks.Max(s => rock.Value.Round(s)):0.0} m across");
        Assert.That(blocks, Has.Count.InRange(12, 70));
        Assert.That(blocks.Max(s => rock.Value.Round(s)), Is.GreaterThan(5f));
        foreach (var s in blocks) Assert.That(s.at.x > 40f || Mathf.Abs(s.at.z - RockColumns.North) > DoorIslandHalf + rock.Value.Round(s), $"{s.at}");
    }

    const float DoorIslandHalf = 50f;

    [Test]
    public void TheSeaShoalsAtTheWallsFootAndTheWayInStaysDeep()
    {
        const float Half = EveningDoorPlace.Half;
        var isle = EveningDoorHanded.Read(Found("unity", "Assets", "StreamingAssets", EveningDoorHanded.FolderName), rock.Value);
        int n = new IslandPlan { half = Half }.GridPoints(out float step), more = 0;
        var heights = new float[n * n];
        for (int k = 0; k < heights.Length; k++) heights[k] = isle.Height(new Vector2(k % n * step - Half, k / n * step - Half));
        var bed = RockShoals.Laid(heights, n, step, Half, rock.Value);
        for (int k = 0; k < bed.Length; k++)
        {
            Assert.That(bed[k], Is.GreaterThanOrEqualTo(heights[k]));
            if (heights[k] < -3f && bed[k] > -2f) more++;
            float x = k % n * step - Half, z = k / n * step - Half;
            if (x < 30f && Mathf.Abs(z - RockColumns.North) < 36f) Assert.That(bed[k], Is.EqualTo(heights[k]));
        }
        TestContext.Out.WriteLine($"{more * step * step:0} m2 of deep water made to break");
        Assert.That(more, Is.GreaterThan(60));
    }

    static List<float> Numbers(string file, string line) => Regex.Matches(Regex.Match(File.ReadAllText(Found("unity", "Assets", "Boat", "Scripts", file)), line).Value, @"(?<name>[A-Z]\w+) = (?<v>-?[\d.]+)f?").Select(m => float.Parse(m.Groups["v"].Value, CultureInfo.InvariantCulture)).ToList();

    [TestCase("CliffBirds", @"static const float Period[^;]*;", new[] { CliffBirds.Period, CliffBirds.Shallow, CliffBirds.Rises, CliffBirds.Beat, CliffBirds.Stroke, CliffBirds.Sat, CliffBirds.Level, CliffBirds.Banked, CliffBirds.SeenAt, CliffBirds.SeenMost })]
    [TestCase("BlownFalls", @"static const float Takes[^;]*;", new[] { BlownFalls.Takes, BlownFalls.HoldsFor, BlownFalls.Narrow, BlownFalls.Widens, BlownFalls.Runs })]
    public void TheShaderMovesThemByTheSameNumbers(string shader, string line, float[] plain) => Assert.That(Numbers($"Land/Shaders/{shader}.shader", line), Is.EqualTo(plain));
}
