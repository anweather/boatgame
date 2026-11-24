using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// A generated island not yet made is drawn by its outline (I12); from the deck its outline stands a pixel over the horizon wherever the made island stands clearly over it (I15): six of I11's islands, sailed toward from 15 km to 0.5 km off their reach.
[Category("Long")]
public class MadeIslandsOutlineSeenTests
{
    public const float Eye = 3f, FieldOfView = 60f, Rows = 720f, Pixel = 1f, Clearly = 1.5f, Every = 250f, From = 15000f, To = 500f;

    static readonly (string name, Vector2 halfKm)[] Six =
    {
        ("city", new Vector2(-10164f, 17123f)),
        ("gorge", new Vector2(30506f, -896f)),
        ("islet", new Vector2(-4943f, -6891f)),
        ("downs", new Vector2(1102f, 11239f)),
        ("mangrove", new Vector2(6451f, 5246f)),
        ("pines", new Vector2(23269f, 8828f)),
    };

    static readonly Vector2 Toward = new(-0.6f, 0.8f);

    [TearDown]
    public void Stop() => MadeIslands.Stop();

    static IslandPlan Ahead(Vector2 from, List<IslandPlan> near)
    {
        IslandPlan.Near(1, from, 3000f, near);
        IslandPlan best = null;
        float off = float.MaxValue;
        foreach (var p in near)
        {
            var d = p.centre - from;
            float across = Mathf.Abs(d.x * Toward.y - d.y * Toward.x);
            if (Vector2.Dot(d, Toward) > 0f && across < off)
            {
                off = across;
                best = p;
            }
        }
        return best;
    }

    static float Pixels(ForestFar.Shape s, float offReach) => Reach.PixelsOver(WorldShapes.Of(WorldShapes.NewGameKm), s.highest, offReach, Eye, FieldOfView, Rows);

    [Test]
    public void AnOutlineIsSeenWhereverItsMadeIslandIs()
    {
        var outlines = new List<IslandPlan>();
        var near = new List<IslandPlan>();
        MadeIslands.Use(true);
        IslandPlan.Focus = new Vector2(1e7f, 1e7f);
        foreach (var (name, at) in Six)
        {
            var o = Ahead(at, near);
            Assert.That(o, Is.Not.Null, name);
            Assert.That(o.outline, Is.True, name);
            outlines.Add(o);
        }
        MadeIslands.Stop();
        MadeIslands.Use();
        var unseen = new List<string>();
        for (int k = 0; k < Six.Length; k++)
        {
            var o = outlines[k];
            var made = Ahead(Six[k].halfKm, near);
            Assert.That(made.outline, Is.False, Six[k].name);
            var outlineFar = IslandFar.For(o, 1);
            var madeFar = IslandFar.For(made, 1);
            int seen = 0, both = 0;
            for (float off = To; off <= From + 1f; off += Every)
            {
                if (Pixels(madeFar, off) < Clearly) continue;
                seen++;
                if (Pixels(outlineFar, off) >= Pixel) both++;
                else unseen.Add($"{Six[k].name} at {off / 1000f:0.00} km");
            }
            TestContext.Out?.WriteLine($"{Six[k].name}: made {made.half:0} m half, its far shape {madeFar.highest:0.0} m high; the outline {outlineFar.highest:0.0} m; seen at {seen} of the samples, the outline at {both}");
        }
        Assert.That(unseen, Is.Empty, "the outline unseen where the made island is seen");
    }
}
