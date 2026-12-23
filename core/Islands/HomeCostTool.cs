// The island tool's `home-cost <settlement key> [kind ...]`: what one building of each kind costs laid light by itself on flat ground (TownLight), whole inside at its door, from 9 m, 20 m, 45 m and 100 m; how a kind is chosen for a small place that may have few triangles.
using System;
using System.Linq;
using UnityEngine;

[PlaceTool("home-cost")]
public static class HomeCostTool
{
    public static int Run(string[] args)
    {
        HomeIslandGround.Fill();
        IslandHomesHanded.Fill();
        var place = PlaceList.Find(args[1]);
        Console.WriteLine("| kind | form | size | at the door | 9 m | 20 m | 45 m | 100 m |\n|---|---|---|---|---|---|---|---|");
        foreach (var b in place.Plan.buildings.Where(b => b.kit != null && (args.Length < 3 || args.Skip(2).Contains(b.kit))).GroupBy(b => (b.kit, b.household.use)).Select(g => g.First()))
        {
            var plan = new SettlementPlan(args[1]);
            plan.buildings.Add(new SettlementBuilding(Vector2.zero, Vector2.up, b.wide, b.deep, 0f, b.eaves, b.rise, b.wall, b.roof, b.lean, b.chimney, b.seed, b.household, b.walling, b.kit, b.mirrored, b.sideOn, b.doorOff, b.porch));
            var town = new TownLight(plan, (_, _) => 0f);
            string At(float off) => $"{town.InSight(new Vector3(0f, 1.7f, b.deep * 0.5f + off), Vector3.back, 1f).triangles:n0}";
            Console.WriteLine($"| {b.kit} | {b.household.use} | {b.wide:0.0} x {b.deep:0.0} x {b.eaves:0.0} | {At(1f)} | {At(9f)} | {At(20f)} | {At(45f)} | {At(100f)} |");
        }
        return 0;
    }
}
