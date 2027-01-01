// No volcano holds a player in its shaft or its crater (brief 708): twenty of them, the two that did among them, raised as the game raises them and asked by HeldWide; and where a crater closes round, a ledge leads from its water or floor over the rim, no step of it higher than a stair, much of it seen by whoever is down there.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable, Category("Long")]
public class VolcanoesHoldNobodyTests
{
    const float StairMost = 0.5f, SeenShare = 0.25f, EyeOver = 1.4f;

    static IEnumerable<TestCaseData> Volcanoes() => File.ReadAllLines(Path.Combine(PlayedStart.Root(), "core/Tests.Integration.Holds/volcanoes.txt")).Where(l => l.Length > 0 && l[0] != '#').Select(l => l.Split(' ')).Select(w => new TestCaseData(w[0], w.Contains("crater")));

    [TestCaseSource(nameof(Volcanoes))]
    public void NobodyIsHeld(string place, bool crater)
    {
        var w = place.Split('/');
        int world = int.Parse(w[0]);
        var island = HeldIsland.Raised(HeldAsked.Plan(world, w[1]), world);
        var held = new HeldWide(HeldIsland.Asked(island, place, HeldAsked.Fine), HeldAsked.Fine);
        TestContext.Out?.WriteLine(HeldAsked.Said(held));
        Assert.That(held.held, Is.Empty, "places that hold a player");
        Assert.That(held.through, Is.Empty, "one falls through the ground");
        var rock = BrokenCliffs.In(island.Of<BrokenCliffsStep.Made>().rock);
        if (crater) Assert.That(rock.WaysOut, Is.Not.Empty, "a way out of the crater");
        foreach (var way in rock.WaysOut) SeenAndGentle(rock, way);
    }

    static void SeenAndGentle(BrokenCliffs rock, List<Vector3> way)
    {
        for (int k = 1; k < way.Count; k++) Assert.That(Mathf.Abs(way[k].y - way[k - 1].y), Is.LessThanOrEqualTo(StairMost));
        var foot = way[way.Count - 1];
        var middle = way.Aggregate(Vector3.zero, (sum, p) => sum + p) / way.Count;
        var eye = new Vector3(Mathf.Lerp(foot.x, middle.x, 0.5f), Mathf.Max(foot.y, 0f) + EyeOver, Mathf.Lerp(foot.z, middle.z, 0.5f));
        eye.y = Mathf.Max(eye.y, rock.TopAt(eye.x, eye.z) + EyeOver);
        int seen = way.Count(p => Seen(rock, eye, p + Vector3.up * StairMost));
        TestContext.Out?.WriteLine($"a way of {way.Count} m from {foot} to {way[0]}, {seen} of it seen from {eye}");
        Assert.That(seen, Is.GreaterThan(SeenShare * way.Count));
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
