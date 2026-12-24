using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// A made island's path as it is drawn (IslandPlantsHanded.Rounded, #1709): a bend's point is worn round, nothing of the line moves farther than it may, and its ends stay.
public class TrailRoundedTests
{
    static readonly List<Vector2> Bends = new() { Vector2.zero, new(12f, 0f), new(8f, 11f), new(20f, 11f) };

    static float Sharpest(List<Vector2> line)
    {
        float most = 0f;
        for (int k = 1; k + 1 < line.Count; k++) most = Mathf.Max(most, Vector2.Angle(line[k] - line[k - 1], line[k + 1] - line[k]));
        return most;
    }

    [Test]
    public void ABendIsRoundedAndTheLineStaysWhereItWas()
    {
        var rounded = IslandPlantsHanded.Rounded(Bends);
        Assert.Greater(Sharpest(Bends), 100f);
        Assert.Less(Sharpest(rounded), 60f);
        Assert.AreEqual(Bends[0], rounded[0]);
        Assert.AreEqual(Bends[^1], rounded[^1]);
        foreach (var p in rounded)
        {
            float from = float.MaxValue;
            for (int k = 1; k < Bends.Count; k++) from = Mathf.Min(from, ForestTrees.FromLine(p, Bends[k - 1], Bends[k]));
            Assert.LessOrEqual(from, IslandPlantsHanded.BendMoves + 0.01f);
        }
    }
}
