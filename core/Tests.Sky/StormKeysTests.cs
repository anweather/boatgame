// A storm cell's lightning is keyed by the cell itself, not by its place in the list each eye gathers, so every player sees the same flash (#1355).
using NUnit.Framework;
using UnityEngine;

public sealed class StormKeysTests
{
    static readonly Vector2[] Eyes = { Vector2.zero, new(30000f, 0f), new(-60000f, 20000f), new(20000f, -70000f), new(80000f, 50000f) };

    static bool Tower(Vector2 eye, double time, out int index, out int key)
    {
        var s = new WeatherCells.Systems();
        WeatherCells.Now(1, time, eye, s);
        for (int i = 0; i < s.cellCount; i++)
            if (s.cells[i].storm > 0.35f)
            {
                index = i;
                key = s.cells[i].key;
                return true;
            }
        index = key = -1;
        return false;
    }

    [Test]
    public void TheFirstStormsTowerHasOneKeyForEveryEyeThatSeesIt()
    {
        int seen = 0, firstKey = 0;
        var indexes = new System.Collections.Generic.HashSet<int>();
        foreach (var time in new[] { 700.0, 900.0, 1200.0 })
            foreach (var eye in Eyes)
            {
                if (!Tower(eye, time, out int index, out int key)) continue;
                if (seen++ == 0) firstKey = key;
                indexes.Add(index);
                Assert.That(key, Is.EqualTo(firstKey), "the eye at " + eye + " at " + time + " s");
            }
        Assert.That(seen, Is.GreaterThan(3), "the tower is seen");
        Assert.That(indexes.Count, Is.GreaterThan(1), "the eyes gather it at different places in their lists");
    }
}
