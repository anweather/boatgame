using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// A generated island not yet made is drawn by its outline (I12); from the deck its outline stands a pixel over the horizon wherever the made island stands clearly over it (I15): six of I11's islands, sailed toward from 15 km to 0.5 km off their reach, the coarse island standing for it within MadeIslands.MakeWithin as in play (I14); and it stands no more than a tenth taller than its made island, so an island never shrinks as it comes in (I16).
[Category("Long")]
[NonParallelizable, Property("Alone", "puts the made islands in place of the hand-made ones (IslandPlan.Source), which every island fixture reads")]
public class MadeIslandsOutlineSeenTests
{
    public const float NoTallerBy = 0.1f, Eye = 3f, FieldOfView = 60f, Rows = 720f, Pixel = 1f, Clearly = 1.5f, Every = 250f, From = 15000f, To = 500f;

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
        var avoid = new List<Vector3>();
        foreach (var p in new[] { IslandPlan.Home(1), IslandPlan.Wreck(1), IslandPlan.Forest(1) }) avoid.Add(new Vector3(p.centre.x, p.centre.y, p.half));
        var placed = IslandLayout.All(1, avoid);
        var unseen = new List<string>();
        var taller = new List<string>();
        for (int k = 0; k < Six.Length; k++)
        {
            var o = outlines[k];
            var made = Ahead(Six[k].halfKm, near);
            Assert.That(made.outline, Is.False, Six[k].name);
            var outlineFar = IslandFar.For(o, 1);
            var madeFar = IslandFar.For(made, 1);
            var at = placed.Find(q => (q.centre - o.centre).sqrMagnitude < 1f);
            var coarseFar = IslandFar.For(MadeIslands.CoarseOf(at, IslandMaker.Fitted(at.recipe, out _)), 1);
            int seen = 0, both = 0;
            for (float off = To; off <= From + 1f; off += Every)
            {
                if (Pixels(madeFar, off) < Clearly) continue;
                seen++;
                if (Pixels(off < MadeIslands.MakeWithin ? coarseFar : outlineFar, off) >= Pixel) both++;
                else unseen.Add($"{Six[k].name} at {off / 1000f:0.00} km");
            }
            if (outlineFar.highest > madeFar.highest * (1f + NoTallerBy)) taller.Add($"{Six[k].name} {outlineFar.highest:0.0} m against {madeFar.highest:0.0} m");
            TestContext.Out?.WriteLine($"{Six[k].name}: made {made.half:0} m half, its far shape {madeFar.highest:0.0} m high; the outline {outlineFar.highest:0.0} m, the coarse island {coarseFar.highest:0.0} m; seen at {seen} of the samples, the outline (the coarse island within {MadeIslands.MakeWithin / 1000f:0} km) at {both}");
        }
        Assert.That(unseen, Is.Empty, "the outline unseen where the made island is seen");
        Assert.That(taller, Is.Empty, "the outline taller than its made island, so it would shrink as it comes in (I16)");
    }
}
