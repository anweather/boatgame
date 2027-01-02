// Whoever stands on an island's rock as it is before the fallen-stone pass, where the pass then lays stone (CliffsLater.TakeFirst): when a block's own piece takes the place of the first they end on top of it, never inside or under it, and nobody is moved whom the change did not bury. No stone is laid where a boat floats.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public sealed class StoodOnFirstTests
{
    const float Keel = 0.6f;

    static CliffSolid Slab(float low, float high)
    {
        var at = new List<Vector3>();
        var tris = new List<int>();
        foreach (var (y, up) in new[] { (low, false), (high, true) })
        {
            int k = at.Count;
            at.AddRange(new[] { new Vector3(-9f, y, -9f), new Vector3(-9f, y, 9f), new Vector3(9f, y, 9f), new Vector3(9f, y, -9f) });
            tris.AddRange(up ? new[] { k, k + 1, k + 2, k, k + 2, k + 3 } : new[] { k, k + 2, k + 1, k, k + 3, k + 2 });
        }
        return new CliffSolid { at = at.ToArray(), tris = tris.ToArray(), stones = new(), lo = new Vector3(-9f, low, -9f), hi = new Vector3(9f, high, 9f) };
    }

    [Test]
    public void StoneLaidOverTheFeetLiftsThemOntoIt()
    {
        List<CliffSolid> before = new() { Slab(-5f, 0f) }, now = new() { Slab(-5f, 2f) };
        Assert.That(CliffFeet.Buried(before, now, Vector3.zero).Value.y, Is.EqualTo(2f + CliffFeet.Over).Within(1e-3f));
        Assert.That(CliffFeet.Buried(before, before, Vector3.zero), Is.Null);
        Assert.That(CliffFeet.Buried(now, before, Vector3.up * 2f), Is.Null, "nobody is pulled down");
    }

    [Test]
    public void WhoeverStandsInACaveStaysThere()
    {
        List<CliffSolid> before = new() { Slab(-5f, 0f), Slab(6f, 20f) }, now = new() { Slab(-5f, 0f), Slab(5f, 21f) };
        Assert.That(CliffFeet.Buried(before, now, Vector3.zero), Is.Null);
    }

    static List<CliffSolid> Solids(BrokenCliffs of) => new CliffChunks(of).At(CliffKey.Feet).AsParallel().AsOrdered().Select(k => CliffSolid.Made(of, k)).ToList();

    static List<CliffSolid> Near(List<CliffSolid> all, Vector3 at, float round = 4f) => all.Where(s => !s.Empty && s.lo.x - round < at.x && at.x < s.hi.x + round && s.lo.z - round < at.z && at.z < s.hi.z + round).ToList();

    static List<float> Tops(List<CliffSolid> solids, float x, float z)
    {
        var tops = new List<float>();
        foreach (var s in solids)
            for (int t = 0; t < s.tris.Length; t += 3)
            {
                Vector3 a = s.at[s.tris[t]], b = s.at[s.tris[t + 1]], c = s.at[s.tris[t + 2]], n = Vector3.Cross(b - a, c - a);
                if (n.y < 1e-6f) continue;
                var p = new Vector3(x, a.y - (n.x * (x - a.x) + n.z * (z - a.z)) / n.y, z);
                if (Vector3.Dot(Vector3.Cross(b - a, p - a), n) >= 0f && Vector3.Dot(Vector3.Cross(c - b, p - b), n) >= 0f && Vector3.Dot(Vector3.Cross(a - c, p - c), n) >= 0f) tops.Add(p.y);
            }
        tops.Sort();
        return tops;
    }

    const int Beam = 1;

    static HashSet<(int x, int z)> Sailed(BrokenCliffs of, float half)
    {
        int reach = Mathf.FloorToInt(half) - 1, n = 2 * reach + 1;
        var deep = new bool[n * n];
        System.Threading.Tasks.Parallel.For(0, n, j =>
        {
            for (int i = 0; i < n; i++) deep[j * n + i] = (of.InHole(i - reach, j - reach) ? of.TopAt(i - reach, j - reach) : of.Ground(i - reach, j - reach)) < -Keel;
        });
        bool Floats(int i, int j)
        {
            for (int b = Mathf.Max(0, j - Beam); b <= Mathf.Min(n - 1, j + Beam); b++)
                for (int a = Mathf.Max(0, i - Beam); a <= Mathf.Min(n - 1, i + Beam); a++)
                    if (!deep[b * n + a]) return false;
            return true;
        }
        var been = new HashSet<(int x, int z)>();
        var next = new Stack<(int i, int j)>();
        void To(int i, int j)
        {
            if (i >= 0 && j >= 0 && i < n && j < n && Floats(i, j) && been.Add((i - reach, j - reach))) next.Push((i, j));
        }
        for (int k = 0; k < n; k++) { To(k, 0); To(k, n - 1); To(0, k); To(n - 1, k); }
        while (next.Count > 0)
        {
            var (i, j) = next.Pop();
            To(i - 1, j);
            To(i + 1, j);
            To(i, j - 1);
            To(i, j + 1);
        }
        return been;
    }

    [Test]
    public void TheRockRemembersNothingOfWhatOneStoodOnFirst()
    {
        var of = RockMassesTests.WithHeaps(RockMassesTests.Birds, out _);
        (int stones, int tiles) Known() => (of.stones.Count, of.Hold(CliffKey.CellOf(CliffKey.Feet)).Tiles);
        var before = Known();
        var after = of.Aside();
        Solids(of);
        Assert.That(Known(), Is.Not.EqualTo(before));
        after();
        Assert.That(Known(), Is.EqualTo(before), "a stone laid or rock fallen before the pass would stay so after it: two of the cliff city's 917 blocks ended otherwise");
    }

    [Test]
    public void WhereThePassLaysStoneOneEndsOnTop()
    {
        var of = RockMassesTests.WithHeaps(RockMassesTests.Birds, out float half);
        var sailed = Sailed(of, half);
        var before = Solids(of);
        of.LookAgain();
        var now = Solids(of);
        var told = of.Worked();
        int stood = 0, moved = 0, boats = 0, filled = 0;
        float most = 0f;
        for (int k = 0; 2 * k < told.wedged.Length; k++)
        {
            float x = told.wedged[2 * k] + 0.1f, z = told.wedged[2 * k + 1] + 0.1f;
            var at = new Vector3(x, 0f, z);
            List<CliffSolid> was = Near(before, at), its = Near(now, at);
            var tops = Tops(was, x, z);
            if (Enumerable.Range(-Beam, 2 * Beam + 1).Any(a => Enumerable.Range(-Beam, 2 * Beam + 1).Any(b => sailed.Contains((told.wedged[2 * k] + a, told.wedged[2 * k + 1] + b)))))
            {
                boats++;
                if (Tops(its, x, z).Exists(t => t > -Keel)) filled++;
            }
            foreach (float top in tops)
            {
                var feet = new Vector3(x, top, z);
                if ((CliffFeet.Freed(was, feet) - feet).magnitude > 0.05f) continue;
                stood++;
                if (CliffFeet.Buried(was, its, feet) is not { } freed) freed = feet;
                else moved++;
                most = Mathf.Max(most, (freed - feet).magnitude);
                Assert.That((CliffFeet.Freed(its, freed) - freed).magnitude, Is.LessThan(0.08f), $"from {feet} to {freed}, still inside");
            }
        }
        TestContext.Out.WriteLine($"{told.wedged.Length / 2} stones, {stood} places stood on, {moved} moved, the farthest {most:0.0} m; {sailed.Count} m2 a boat sails to, over {boats} of the stones, {filled} of them filled");
        Assert.That(stood, Is.GreaterThan(20));
        Assert.That(moved, Is.GreaterThan(5));
        Assert.That(filled, Is.Zero, "no stone rises where a boat floats");
    }
}
