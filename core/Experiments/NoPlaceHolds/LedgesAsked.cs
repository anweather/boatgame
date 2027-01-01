// What lies by each ledge laid out of an island's craters (brief 716): `ledges <world>/<key> ...` raises the island, walks only the ground round each ledge, and says whether it can be walked by itself and how far one comes on it from its foot; then which blocks of rock the island does not know it has, and every spot on it with no ground under it, where the rock should be there and how the columns stand.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class LedgesAsked
{
    const float Round = 20f, Together = 3f;

    public static void Ask(string place)
    {
        double began = Program.Spent();
        var w = place.Split('/');
        int world = int.Parse(w[0]);
        var island = HeldIsland.Raised(HeldAsked.Plan(world, w[1]), world);
        var rock = BrokenCliffs.In(island.Of<BrokenCliffsStep.Made>().rock);
        var asked = HeldIsland.Asked(island, place, HeldAsked.Fine);
        Console.WriteLine($"{place}: {rock.WaysOut.Count} ledges, raised in {Program.Spent() - began:0} s of work");
        foreach (var way in rock.WaysOut)
        {
            Console.WriteLine($" ledge of {way.Count} m from {way[^1]} to {way[0]}: {(LaidWays.Walked(asked, way) ? "walked" : "NOT walked")}, one comes to {LaidWays.Reached(asked, way)}");
            var near = new HeldPlaces.Asked { name = place, cell = asked.cell, ground = asked.ground, water = asked.water, town = asked.town, edgeIsFree = true, solids = asked.solids };
            near.lo = new Vector2(way.Min(p => p.x), way.Min(p => p.z)) - Vector2.one * Round;
            near.hi = new Vector2(way.Max(p => p.x), way.Max(p => p.z)) + Vector2.one * Round;
            var h = new HeldPlaces(near);
            Console.WriteLine($"  {h.through.Count} spots over nothing; holds {h.Places().Count}");
        }
        var size = BrokenSkin.Size(1f);
        var listed = Rock(island).Chunks;
        foreach (var (x, y, z) in BrokenSkin.Chunks(rock, 1f))
            if (!listed.Listed(new CliffKey(CliffKey.Near, x, y, z))) Console.WriteLine($" a block of rock not listed: from {new Vector3(x, y, z) * size}");
        var wide = new HeldWide(asked, HeldAsked.Fine);
        Console.WriteLine($" whole: {wide.through.Count} spots over nothing, {wide.held.Count} hold, far shores {string.Join(" ", wide.whole.NoWayUp().Select(f => $"{f.at} {f.away:0} m"))}");
        Open(asked, rock, wide.through);
        Console.Out.Flush();
    }

    static IBrokenRock Rock(RaisedIsland island) => island.Of<BrokenCliffsStep.Made>().rock;

    static void Open(HeldPlaces.Asked asked, BrokenCliffs rock, List<Vector3> through)
    {
        var left = through.Distinct().ToList();
        while (left.Count > 0)
        {
            var some = new List<Vector3> { left[0] };
            left.RemoveAt(0);
            for (int at = 0; at < some.Count; at++)
            {
                var by = left.FindAll(p => (p - some[at]).magnitude < Together);
                some.AddRange(by);
                left.RemoveAll(by.Contains);
            }
            var p0 = some[0];
            Console.WriteLine($"  {some.Count} from {some.Aggregate(Vector3.Min)} to {some.Aggregate(Vector3.Max)}");
            var near = new HeldPlaces.Asked { name = "near", cell = asked.cell, ground = asked.ground, water = asked.water, town = asked.town, edgeIsFree = true, solids = asked.solids, lo = new Vector2(p0.x - 8f, p0.z - 8f), hi = new Vector2(p0.x + 8f, p0.z + 8f) };
            var h = new HeldPlaces(near);
            for (int j = -2; j <= 2; j++)
                for (int k = -6; k <= 6; k++)
                {
                    float x = p0.x + k * 0.25f, z = p0.z + j * 0.25f;
                    Console.WriteLine($"    top {rock.TopAt(x, z),6:0.00} drawn {rock.Drawn(x, z),6:0.00} {(rock.InHole(x, z) ? "hole" : "turf")} {h.Column(x, z)}");
                }
        }
    }
}
