// The island tool's `parts [ground ...]` (lod-r1): each test ground's village as the kit lays it, its triangles counted by the part of the village they were laid for (KitMesh.Mark: the houses, the furniture inside, the yard things, the walls and fences, the gates, the boats, racks and things), lit outdoors or indoors, its thatch apart; and what the ground's scatter holds (its stones, tufts and trees).
using System;
using System.Linq;

public static class PartsTool
{
    public static readonly string[] Villages = { "coastal-village", "field-village", "fjord-village", "forest-village", "mountain-village", "tundra-village", "valley-quarter" };

    public static int Run(string[] args)
    {
        var keys = args.Length > 1 ? args.Skip(1).ToArray() : Villages;
        foreach (var key in keys)
        {
            var g = TestGrounds.Of(key) ?? throw new ArgumentException($"no ground {key}");
            var built = g.Built();
            var scatter = g.Scatter();
            Console.WriteLine($"{key}: {built.Triangles / 1000f:0.0}k kit triangles in {built.skins.Count} looks, {built.thatch.triangles.Count / 3000f:0.0}k thatch; {scatter.stones.Count} stones, {scatter.tufts.Count} tufts, {scatter.trees.Count} trees");
            foreach (var (part, (outdoors, indoors, thatch)) in built.parts)
                Console.WriteLine($"  {part,-24} {outdoors / 1000f,7:0.0}k lit outdoors {indoors / 1000f,7:0.0}k indoors {thatch / 1000f,7:0.0}k thatch");
        }
        return 0;
    }
}
