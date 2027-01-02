using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// Feet on broken cliffs when the solid under them changes from the 2 m skin to the 1 m one (#1660): nobody is left inside rock, whoever stood clear is not moved, and the big stones are solids of their own near by.
public sealed class CliffFeetTests
{
    static List<CliffSolid> Solids(BrokenCliffs of, int level) => CliffHeadland.Leaves(of, level).AsParallel().AsOrdered().Select(k => CliffSolid.Made(of, k)).ToList();

    static List<(float up, bool top)> Column(List<CliffSolid> skins, float x, float z)
    {
        var all = new List<(float, bool)>();
        foreach (var s in skins)
        {
            if (x < s.lo.x || z < s.lo.z || x > s.hi.x || z > s.hi.z) continue;
            for (int t = 0; t < s.tris.Length; t += 3)
            {
                Vector3 a = s.at[s.tris[t]], b = s.at[s.tris[t + 1]], c = s.at[s.tris[t + 2]], n = Vector3.Cross(b - a, c - a);
                if (Mathf.Abs(n.y) < 1e-7f) continue;
                var p = new Vector3(x, a.y - (n.x * (x - a.x) + n.z * (z - a.z)) / n.y, z);
                if (Vector3.Dot(Vector3.Cross(b - a, p - a), n) < 0f || Vector3.Dot(Vector3.Cross(c - b, p - b), n) < 0f || Vector3.Dot(Vector3.Cross(a - c, p - c), n) < 0f) continue;
                all.Add((p.y, n.y > 0f));
            }
        }
        all.Sort();
        return all;
    }

    [Test]
    public void HowFarTheChangeWouldMoveSomebodyIsToldBeforehand()
    {
        var of = CliffHeadland.Made();
        List<CliffSolid> before = Solids(of, CliffKey.Feet), after = Solids(of, CliffKey.Near);
        int stood = 0, far = 0;
        for (int k = 0; k < 1500; k++)
        {
            float a = Seeded.Unit(k, 1, 78) * 6.2832f, r = 38f + 26f * Seeded.Unit(k, 2, 78), x = r * Mathf.Cos(a), z = r * Mathf.Sin(a);
            if (!of.InHole(x, z)) continue;
            var column = Column(before, x, z);
            if (column.Count == 0 || !column[^1].top) continue;
            var feet = new Vector3(x, column[^1].up, z);
            float told = CliffFeet.Moves(before, after, feet);
            var freed = CliffFeet.Freed(after, feet);
            var under = Column(after, freed.x, freed.z).FindAll(h => h.top && h.up <= freed.y + 0.3f);
            float moved = under.Count == 0 ? float.MaxValue : new Vector3(freed.x - x, under[^1].up - feet.y, freed.z - z).magnitude;
            Assert.That(told, Is.EqualTo(moved).Within(0.02f), $"at {feet}");
            stood++;
            if (told > CliffFeet.MovesMost) far++;
        }
        Assert.That(CliffFeet.Moves(before, after, new Vector3(0f, 500f, 0f)), Is.Zero, "in the air");
        TestContext.Out.WriteLine($"{stood} tops stood on, {far} of them move by more than {CliffFeet.MovesMost} m");
        Assert.That(stood, Is.GreaterThan(300));
        Assert.That(far, Is.GreaterThan(0));
    }

    [Test]
    public void NobodyIsLeftInsideRockWhenTheSkinChanges()
    {
        var of = CliffHeadland.Made();
        List<CliffSolid> before = Solids(of, CliffKey.Feet), after = Solids(of, CliffKey.Near);
        int stood = 0, lifted = 0, still = 0;
        float most = 0f;
        for (int k = 0; k < 6000; k++)
        {
            float a = Seeded.Unit(k, 1, 77) * 6.2832f, r = 38f + 26f * Seeded.Unit(k, 2, 77), x = r * Mathf.Cos(a), z = r * Mathf.Sin(a);
            if (!of.InHole(x, z)) continue;
            var column = Column(before, x, z);
            for (int c = 0; c < column.Count; c++)
            {
                if (!column[c].top || c + 1 < column.Count && column[c + 1].up - column[c].up < CliffFeet.Head) continue;
                var feet = new Vector3(x, column[c].up, z);
                var freed = CliffFeet.Freed(after, feet);
                stood++;
                var now = Column(after, freed.x, freed.z);
                int over = now.FindIndex(h => h.up > freed.y + 0.001f);
                bool clear = over < 0 || !now[over].top && now[over].up - freed.y >= CliffFeet.Head - 0.01f;
                Assert.That(clear, $"at {feet} lifted to {freed.y:0.00}: {string.Join(" ", now)}");
                most = Mathf.Max(most, (freed - feet).magnitude);
                if (freed != feet) lifted++;
                else still++;
            }
        }
        TestContext.Out.WriteLine($"{stood} places stood on at 2 m: {lifted} moved, the farthest {most:0.00} m, {still} left where they were");
        Assert.That(stood, Is.GreaterThan(1000));
        Assert.That(still, Is.GreaterThan(stood / 5));
    }

    [Test]
    public void EveryBigStoneIsASolidOfItsOwnNearByAndInTheSkinFarOff()
    {
        var of = CliffHeadland.Made();
        var stones = CliffStones.Near(of, -CliffHeadland.Half, -CliffHeadland.Half, CliffHeadland.Half, CliffHeadland.Half);
        var near = Solids(of, CliffKey.Near);
        Assert.That(stones.All(s => s.size >= CliffStones.Solid));
        var left = stones.Where(s => !near.Any(n => n.stones.Any(o => o.at == s.at))).ToList();
        TestContext.Out.WriteLine($"{left.Count} of {stones.Count} big stones lie in no chunk, from {left.Select(s => s.at.y).DefaultIfEmpty(0f).Min():0.0} to {left.Select(s => s.at.y).DefaultIfEmpty(0f).Max():0.0} m up");
        Assert.That(left.Count, Is.LessThan(stones.Count / 10));
        Assert.That(left.All(s => s.at.y < 0f), "only on the sea's bed");
        Assert.That(Solids(of, CliffKey.Feet).All(s => s.stones.Count == 0));
    }
}
