// No volcano holds a player in its shaft or its crater (brief 708): twenty of them, the two that did among them, raised as the game raises them and asked by HeldWide; and where a crater closes round, a ledge leads from its water or floor over the rim, no step of it higher than a stair, much of it seen by whoever is down there.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable, Category("Long")]
public class VolcanoesHoldNobodyTests
{
    const float StairMost = 0.5f, SeenShare = 0.25f, EyeOver = 1.4f, EyesApart = 4f, EyesRound = 8f;

    static IEnumerable<TestCaseData> Volcanoes() => File.ReadAllLines(Path.Combine(PlayedStart.Root(), "core/Tests.Integration.Holds/volcanoes.txt")).Where(l => l.Length > 0 && l[0] != '#').Select(l => l.Split(' ')).Select(w => new TestCaseData(w[0], w.Contains("crater")));

    [TestCaseSource(nameof(Volcanoes))]
    public void NobodyIsHeld(string place, bool crater)
    {
        var w = place.Split('/');
        int world = int.Parse(w[0]);
        var island = HeldIsland.Raised(HeldAsked.Plan(world, w[1]), world);
        var asked = HeldIsland.Asked(island, place, HeldAsked.Fine);
        var held = new HeldWide(asked, HeldAsked.Fine);
        TestContext.Out?.WriteLine(HeldAsked.Said(held));
        Assert.That(held.held, Is.Empty, "places that hold a player");
        Assert.That(held.through, Is.Empty, "one falls through the ground");
        var rock = BrokenCliffs.In(island.Of<BrokenCliffsStep.Made>().rock);
        if (crater) Assert.That(rock.WaysOut, Is.Not.Empty, "a way out of the crater");
        foreach (var way in rock.WaysOut)
        {
            Assert.That(LaidWays.Walked(asked, way), "the ledge is walked by itself");
            SeenAndGentle(rock, way);
        }
    }

    static void SeenAndGentle(BrokenCliffs rock, List<Vector3> way)
    {
        for (int k = 1; k < way.Count; k++) Assert.That(Mathf.Abs(way[k].y - way[k - 1].y), Is.LessThanOrEqualTo(StairMost));
        var foot = way[way.Count - 1];
        float most = 0f;
        foreach (var eye in Below(rock, way, foot)) most = Mathf.Max(most, way.Count(p => Seen(rock, eye, p + Vector3.up * StairMost)) / (float)way.Count);
        TestContext.Out?.WriteLine($"a way of {way.Count} m from {foot} to {way[0]}, {100f * most:0}% of it seen from the best place below");
        Assert.That(most, Is.GreaterThan(SeenShare), "one sees the way from below");
    }

    static IEnumerable<Vector3> Below(BrokenCliffs rock, List<Vector3> way, Vector3 foot)
    {
        float floor = Mathf.Max(foot.y, 0f) + 1f;
        for (float z = way.Min(p => p.z) - EyesRound; z <= way.Max(p => p.z) + EyesRound; z += EyesApart)
            for (float x = way.Min(p => p.x) - EyesRound; x <= way.Max(p => p.x) + EyesRound; x += EyesApart)
                if (rock.TopAt(x, z) is var top && top < floor) yield return new Vector3(x, Mathf.Max(top, 0f) + EyeOver, z);
    }

    static bool Seen(BrokenCliffs rock, Vector3 eye, Vector3 at)
    {
        int parts = Mathf.CeilToInt((at - eye).magnitude);
        for (int k = 1; k < parts - 1; k++)
        {
            var p = Vector3.Lerp(eye, at, k / (float)parts);
            if (rock.TopAt(p.x, p.z) > p.y) return false;
        }
        return true;
    }
}
