using System;
using System.Linq;

// What is done on a place's ground, as read from its plan: `trodden-ground <key ...>` prints a place's pieces and houses with where they stand, and which of them mark the ground (TroddenPlaces).
[PlaceTool("trodden-ground")]
public static class TroddenGroundTool
{
    public static int Run(string[] args)
    {
        foreach (var key in args.Skip(1))
        {
            if (PlaceList.Find(key) == null) IslandHomesHanded.Fill();
            if (PlaceList.Find(key) == null) HomeIslandGround.Fill();
            var plan = PlaceList.Find(key).Plan;
            Console.WriteLine($"## {key} buildings {plan.buildings.Count} pieces {plan.pieces.Count} ways {plan.ways.Count} bounds {plan.bounds.Count} things {plan.things.Count} boats {plan.boats.Count} racks {plan.racks.Count}");
            Console.WriteLine(string.Join("; ", plan.pieces.GroupBy(p => p.recipe.type).Select(g => $"{g.Key} x{g.Count()}")));
            foreach (var p in plan.pieces.Where(p => TroddenPlaces.Of(p.recipe.type) != null && !p.recipe.type.StartsWith("a boat") && p.recipe.type != "a yard thing")) Console.WriteLine($"   {p.recipe.type} {p.corner.x:0.0},{p.corner.z:0.0}");
            foreach (var b in plan.buildings) Console.WriteLine($"   house {b.household.use} {b.at.x:0.0},{b.at.y:0.0} front {b.front.x:0.0},{b.front.y:0.0} {b.wide:0.0}x{b.deep:0.0}");
            Console.WriteLine(" B: " + string.Join("; ", plan.buildings.GroupBy(b => (b.kit, b.household.use)).Select(g => $"{g.Key} x{g.Count()}")));
        }
        return 0;
    }
}
