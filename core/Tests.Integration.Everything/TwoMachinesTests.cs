using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

// Two friends' machines in the play build's whole game: each works its islands out by itself, in whatever order its player comes near them and on however many workers, and nothing of the land is ever sent. So one machine here takes the islands from the nearest out, point by point, and the other from the farthest in, from afar first and on all its workers, and every height, tree and stream must be the same to the last bit.
[NonParallelizable]
public class TwoMachinesTests
{
    const int World1 = 1, Many = 5;

    sealed class Machine
    {
        public readonly SortedDictionary<int, IslandPlan> islands = new();
        public List<PlacedIsland> placed;
        public WorldSites sites;
    }

    static Machine Plays(bool otherWay)
    {
        IslandWorld.Use(EverythingOn.Tell(new IslandWorld { OldLand = true }));
        var source = MadeIslands.Use();
        (source.rivered, source.brooked) = (true, true);
        var m = new Machine();
        if (otherWay) m.sites = WorldSites.Make(World1, IslandLayout.All(World1, IslandWorld.Current.HandMade(World1)));
        m.placed = source.PlacedIn(World1).OrderBy(p => World.Distance(p.centre, World.HomeCentre)).ToList();
        m.sites ??= WorldSites.Make(World1, IslandLayout.All(World1, IslandWorld.Current.HandMade(World1)));
        var near = m.placed.Take(Many).ToList();
        if (otherWay) near.Reverse();
        foreach (var p in near)
        {
            var into = new List<IslandPlan>();
            source.Only = p.key;
            source.In(World1, p.i, p.j, into);
            m.islands[p.key] = into.Single();
        }
        return m;
    }

    static float[] Heights(IslandPlan p, bool otherWay)
    {
        int n = p.GridPoints(out float step);
        var h = new float[n * n];
        void Row(int j)
        {
            for (int i = 0; i < n; i++) h[j * n + i] = p.made.Shape(new Vector2(i * step - p.half, j * step - p.half), out _, out _, out _);
        }
        if (otherWay) Parallel.For(0, n, j => Row(n - 1 - j));
        else for (int j = 0; j < n; j++) Row(j);
        return h;
    }

    static List<(IslandPlant, byte, Vector3, float)> Trees(IslandPlan p, float[] heights)
    {
        int n = p.GridPoints(out float step);
        return p.planted == null ? new() : IslandPlanting.Lay(p.planted, p.made, heights, n, step, p.half, new List<Vector3>(), true)?.pieces.ConvertAll(t => (t.kind, t.shape, t.at, t.high)) ?? new();
    }

    [Test]
    public void TheIslandsAreTheSameWhoeverComesNearWhichOneFirst()
    {
        var host = Plays(false);
        var hosts = host.islands.ToDictionary(i => i.Key, i => Heights(i.Value, false));
        var friend = Plays(true);
        Assert.That(friend.placed.Select(p => (p.key, p.centre, p.recipe.seed, p.recipe.Years)), Is.EqualTo(host.placed.Select(p => (p.key, p.centre, p.recipe.seed, p.recipe.Years))));
        Assert.That(friend.sites.cityKeys, Is.EquivalentTo(host.sites.cityKeys));
        int rivers = 0, trees = 0;
        foreach (var (key, plan) in friend.islands)
        {
            var other = host.islands[key];
            float[] a = hosts[key], b = Heights(plan, true);
            int apart = Enumerable.Range(0, a.Length).Count(k => BitConverter.SingleToInt32Bits(a[k]) != BitConverter.SingleToInt32Bits(b[k]));
            Assert.That(apart, Is.Zero, $"island {key}: {apart} of {a.Length} heights differ, by {Enumerable.Range(0, a.Length).Max(k => Mathf.Abs(a[k] - b[k]))} m at most");
            Assert.That(Trees(plan, b), Is.EqualTo(Trees(other, a)), $"island {key}: its trees");
            trees += Trees(other, a).Count;
            var (mine, theirs) = (RiverGround.In(plan.made), RiverGround.In(other.made));
            Assert.That(mine != null, Is.EqualTo(theirs != null), $"island {key}: its river");
            rivers += mine != null ? 1 : 0;
        }
        Assert.That((rivers, trees), Is.GreaterThan((0, 1000)));
        TestContext.Out.WriteLine($"{friend.islands.Count} islands, {rivers} with a river, {trees} trees, {hosts.Values.Sum(h => h.Length)} heights the same to the last bit");
    }

    [Test]
    public void TheTwoCastlesAreTheSameOnBothMachines()
    {
        IslandWorld a = EverythingOn.Tell(new IslandWorld()), b = EverythingOn.Tell(new IslandWorld());
        var isle = b.Beside<CastleIslesHanded>().Of(World1);
        var town = b.Beside<CastleHanded>().Of(World1);
        var (hosts, hostsIsle) = (a.Beside<CastleHanded>().Of(World1), a.Beside<CastleIslesHanded>().Of(World1));
        Assert.That((town.centre, isle.place.centre), Is.EqualTo((hosts.centre, hostsIsle.place.centre)));
        foreach (var (mine, theirs, half, name) in new (IMadeGround, IMadeGround, float, string)[] { (town.Ground, hosts.Ground, CastleIsleLand.Half, "the castle town"), (isle.Ground, hostsIsle.Ground, CastleIslesHanded.Reach, "the castle island") })
        {
            const int n = 240;
            var h = new float[n * n];
            Parallel.For(0, n * n, k => h[k] = mine.Shape(At(k), out _, out _, out _));
            Vector2 At(int k) => new((k % n + 0.37f) / n * 2f * half - half, (k / n + 0.61f) / n * 2f * half - half);
            for (int k = 0; k < n * n; k++) Assert.That(theirs.Shape(At(k), out _, out _, out _), Is.EqualTo(h[k]), $"{name} at {At(k)}");
        }
    }
}
