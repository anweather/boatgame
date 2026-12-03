using System.Collections.Generic;
using UnityEngine;

// A bone city's terrace stairs laid in play (C91): each of the plan's stairs (CityPlan.stairs) as the switchback TerraceFlights lays down its terrace's face on the ground as drawn, every flight the bone city's vertebra stair (BoneKit.Flight: the arch at the first one's head, the fan and bollards at the last one's foot, a rib rail on its outer side where it stands over RailOver above the ground) and every landing its floor of vertebrae (BoneKit.Landing), each added to the city's buildings from their recipes, carried down to the ground under it (TerraceFlights.CarryDown: as the plots' are, but a landing's support not where it would end on the face), its collider a ramp along each flight and a floor under each landing (CityBlocks.held), so a walker goes down it to the foot.
public static class CityStairs
{
    public const int SeedFrom = 9100;

    public static bool Lays(CityPlan plan) => plan != null && plan.theme != null && plan.theme.kit == BoneKit.City.id;

    public static List<TerraceFlights.Way> Lay(CityPlan plan, CityBlocks blocks, System.Func<Vector2, float> ground)
    {
        var ways = new List<TerraceFlights.Way>();
        if (!Lays(plan)) return ways;
        foreach (var t in plan.stairs)
        {
            var w = TerraceFlights.Lay(t, ground);
            ways.Add(w);
            if (!w.Fits) continue;
            int seed = Mathf.FloorToInt(Seeded.Unit(SeedFrom, Mathf.RoundToInt(t.top.x * 4f), Mathf.RoundToInt(t.top.z * 4f)) * 1e6f);
            for (int i = 0; i < w.flights.Count; i++)
            {
                var f = w.flights[i];
                Add(blocks, BoneKit.Flight(f.steps, seed + i, f.head, f.foot, f.rail), f.Corner, f.Turn, TerraceFlights.RampOf(f), ground, false);
            }
            for (int i = 0; i < w.landings.Count; i++)
            {
                var l = w.landings[i];
                var r = BoneKit.Landing(l.wide, l.deep, seed + 50 + i, l.rail);
                Add(blocks, r, l.Corner, l.Turn, TerraceFlights.FloorOf(l), ground, true);
            }
        }
        return ways;
    }

    static void Add(CityBlocks blocks, KitRecipe r, Vector3 corner, Quaternion turn, List<(Vector3 centre, Vector3 size, Quaternion turn)> solid, System.Func<Vector2, float> ground, bool onlyWhereItStands)
    {
        blocks.carried += TerraceFlights.CarryDown(r, corner, turn, ground, onlyWhereItStands);
        blocks.kits.Add(new CityBlocks.Laid(r, corner, turn, false));
        blocks.held[blocks.kits.Count - 1] = solid;
    }
}
