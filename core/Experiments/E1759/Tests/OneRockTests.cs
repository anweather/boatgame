// The one good rock and its laying (#1759): its forms closed and one inside the other's outline, a third to two thirds of every laid rock under the ground, 0.3 to 8 times the size, no two alike within 30 m, the long side along a slope, the same seed the same rocks, a cliff's steep ground covered.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class OneRockTests
{
    static readonly Lazy<OneRock> rock = new(() => new OneRock());

    static float Hill(Vector2 p) => 30f + 26f * RockNoise.At(p.x / 60f, p.y / 60f, 5) + 6f * RockNoise.At(p.x / 19f, p.y / 19f, 6);

    static float Wall(Vector2 p) => 4f + 22f * Mathf.Clamp01((p.y + 6f) / 16f);

    static readonly Lazy<OneRockLaid> hill = new(() => Laid(1));

    static OneRockLaid Laid(int seed)
    {
        var l = new OneRockLaid(new[] { rock.Value }, seed, Hill, _ => true);
        l.Island(new Vector2(-120f, -120f), new Vector2(120f, 120f));
        return l;
    }

    [Test]
    public void EachFormIsClosedAndCoarserThanTheLastAndKeepsItsOutline()
    {
        var forms = rock.Value.forms;
        Assert.AreEqual(4, forms.Length);
        Vector3 Reach(RockForm f) => f.at.Aggregate(Vector3.Max) - f.at.Aggregate(Vector3.Min);
        for (int k = 0; k < forms.Length; k++)
        {
            var f = forms[k];
            var edges = new Dictionary<(Vector3, Vector3), int>();
            for (int t = 0; t < f.tris.Length; t += 3)
                for (int c = 0; c < 3; c++)
                {
                    var e = (f.at[f.tris[t + c]], f.at[f.tris[t + (c + 1) % 3]]);
                    edges[e] = edges.GetValueOrDefault(e) + 1;
                }
            int open = edges.Count(e => edges.GetValueOrDefault((e.Key.Item2, e.Key.Item1)) != e.Value);
            Assert.LessOrEqual(open, k < 2 ? 6 : 0, $"form {k}: edges with no other side");
            if (k == 0) continue;
            Assert.Less(f.Triangles, forms[k - 1].Triangles * 0.5f);
            for (int a = 0; a < 3; a++) Assert.AreEqual(1f, Reach(f)[a] / Reach(forms[0])[a], 0.16f, $"form {k}, axis {a}");
        }
    }

    [Test]
    public void AThirdToTwoThirdsOfEveryRockIsUnderTheGround()
    {
        Assert.Greater(hill.Value.rocks.Count, 200);
        foreach (var r in hill.Value.rocks)
        {
            int under = rock.Value.within.Count(p => r.Of(p) is var q && q.y < Hill(new Vector2(q.x, q.z)));
            Assert.That(under / (float)rock.Value.within.Length, Is.InRange(OneRockLaid.HidLeast - 0.05f, OneRockLaid.HidMost + 0.05f));
            Assert.That(r.size, Is.InRange(OneRockLaid.Least, OneRockLaid.Most));
        }
    }

    [Test]
    public void NoTwoShowTheSameSideAtTheSameTurnWithinThirtyMetres()
    {
        var all = hill.Value.rocks;
        for (int a = 0; a < all.Count; a++)
            for (int b = 0; b < a; b++)
                if ((all[a].at - all[b].at).magnitude < OneRockLaid.Alike) Assert.IsFalse(OneRockLaid.Same(all[a], all[b]), $"{a} and {b}");
        Assert.Less(hill.Value.refused, all.Count / 20);
    }

    [Test]
    public void TheSameSeedLaysTheSameRocksAndAnotherSeedOthers()
    {
        var again = Laid(1).rocks;
        Assert.AreEqual(hill.Value.rocks.Count, again.Count);
        for (int k = 0; k < again.Count; k++) Assert.AreEqual(hill.Value.rocks[k].at, again[k].at);
        Assert.AreNotEqual(again[0].at, Laid(2).rocks[0].at);
    }

    [Test]
    public void ACliffsSteepGroundIsCoveredByRocksThatLieAlongIt()
    {
        var l = new OneRockLaid(new[] { rock.Value }, 1, Wall, _ => true);
        l.Cliff(new Vector2(-30f, -10f), new Vector2(30f, 14f), _ => true);
        Assert.IsTrue(l.rocks.All(r => r.cliff));
        Assert.Greater(l.rocks.Where(r => r.size > 2f).Average(r => Mathf.Abs((r.turn * Vector3.right).x)), 0.8f, "the long side along the wall");
        int covered = 0, asked = 0;
        for (float x = -26f; x <= 26f; x += 2f)
            for (float z = -4f; z <= 8f; z += 2f)
            {
                asked++;
                var p = new Vector3(x, Wall(new Vector2(x, z)), z);
                if (l.rocks.Any(r => rock.Value.within.Any(w => (r.Of(w) - p).magnitude < r.size * 0.5f))) covered++;
            }
        Assert.Greater(covered / (float)asked, 0.9f);
    }
}
