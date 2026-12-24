using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The flat stones laid as steps across a path where it climbs (PathStones.Steps, #1709): only on a path that asks for them, none on level ground, some runs of a climb and not all of it, each lying on the ground with its top up.
public class PathStepsTests
{
    static WornPath Climb(bool steps) => new() { wear = 0.8f, seed = 5, steps = steps, line = { Vector2.zero, new Vector2(60f, 0f), new Vector2(60f, 40f) }, halfWide = { 0.5f, 0.5f, 0.5f } };

    static float Hill(Vector2 p) => p.x * 0.5f;

    static PathStones Of(bool steps, System.Func<Vector2, float> ground) => PathStones.Of(new List<WornPath> { Climb(steps) }, ground, Vector2.zero);

    [Test]
    public void StepsLieWhereAPathClimbsAndNowhereElse()
    {
        Assert.AreEqual(Of(false, _ => 0f).verts.Count, Of(true, _ => 0f).verts.Count, "level ground");
        var bare = Of(false, Hill);
        var stepped = Of(true, Hill);
        var steps = stepped.verts.Skip(bare.verts.Count).ToList();
        Assert.Greater(steps.Count, 7 * 9 * 10);
        Assert.Less(steps.Max(v => v.z), 2f, "none on the leg that runs level along the hill");
        for (int k = 0; k < steps.Count; k += 9)
        {
            Assert.Greater(stepped.normals[bare.verts.Count + k].y, 0.9f, "its top is up");
            Assert.That(steps[k].y, Is.EqualTo(Hill(new Vector2(steps[k].x, steps[k].z))).Within(0.2f));
        }
        Assert.Greater(steps.Select(v => Mathf.FloorToInt(v.x / 9f)).Distinct().Count(), 1);
        Assert.Less(steps.Select(v => Mathf.FloorToInt(v.x / 9f)).Distinct().Count(), 7, "not the whole climb");
    }
}
