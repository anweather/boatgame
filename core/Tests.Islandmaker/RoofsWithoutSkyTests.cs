// The roofs of open halls (#1821): the chalk city's thatch is closed all along its ends, its cut face standing on the very edge of its underside.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class RoofsWithoutSkyTests
{
    static (int, int, int) Spot(Vector3 p) => (Mathf.RoundToInt(p.x * 1000f), Mathf.RoundToInt(p.y * 1000f), Mathf.RoundToInt(p.z * 1000f));

    static List<Vector3> OpenEdges(KitRecipe r, GrownShown shown, Predicate<Vector3> on)
    {
        var met = new Dictionary<((int, int, int), (int, int, int)), (int times, Vector3 at)>();
        foreach (var g in r.grown.Where(g => g.shown == shown && !g.within))
            for (int t = 0; t < g.triangles.Count; t += 3)
                for (int c = 0; c < 3; c++)
                {
                    Vector3 a = g.vertices[g.triangles[t + c]], b = g.vertices[g.triangles[t + (c + 1) % 3]];
                    if (!on(a) || !on(b)) continue;
                    var key = Spot(a).CompareTo(Spot(b)) < 0 ? (Spot(a), Spot(b)) : (Spot(b), Spot(a));
                    met[key] = (met.TryGetValue(key, out var was) ? was.times + 1 : 1, (a + b) * 0.5f);
                }
        return met.Values.Where(m => m.times == 1).Select(m => m.at).ToList();
    }

    [Test]
    public void AHippedThatchIsClosedAlongBothItsEnds([Values(GrownShown.Whole, GrownShown.Plain)] GrownShown shown, [Values(true, false)] bool alongZ)
    {
        var r = new KitRecipe("chalk", "roof", BuildingRole.Market, true, 12f, 8f, 1);
        var t = new ChalkParts.Thatch { alongZ = alongZ, a0 = 0.4f, a1 = 7.6f, l0 = 0.4f, l1 = 11.6f, y = 3.15f, rise = 3.6f, over = 0.7f, before = 0.7f, after = 0.7f, hipBefore = 0.85f, hipAfter = 0.85f, hipRun = 2.8f, thick = 0.4f };
        t.Lay(r, 5, false, 0.8f);
        foreach (float end in new[] { t.From, t.To })
        {
            var open = OpenEdges(r, shown, p => Mathf.Abs((alongZ ? p.z : p.x) - end) < 1e-3f);
            Assert.That(open, Is.Empty, $"sky through the thatch at the end {end:0.0}");
        }
    }

    [Test]
    public void TheMarketHallsThatchIsClosedAlongItsEnds([Values(1, 2, 3)] int seed)
    {
        var hall = ChalkSquares.Make(new SquareThing(SquareKind.Hall, new SquareOblong(Vector2.zero, Vector2.up, 11f, 7f), seed)).recipe;
        float lo = hall.grown.SelectMany(g => g.vertices).Min(p => p.x), hi = hall.grown.SelectMany(g => g.vertices).Max(p => p.x);
        foreach (float end in new[] { lo, hi }) Assert.That(OpenEdges(hall, GrownShown.Whole, p => Mathf.Abs(p.x - end) < 1e-3f), Is.Empty);
    }
}
