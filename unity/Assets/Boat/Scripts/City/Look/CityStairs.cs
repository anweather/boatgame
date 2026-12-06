using System.Collections.Generic;
using UnityEngine;

// A city's terrace stairs laid in play (C91, C137): each of the plan's stairs (CityPlan.stairs) as the switchback TerraceFlights lays down its terrace's face, every flight and landing drawn as its city's kit draws a stair (KitStair, the kit's data: KitBuildings.Own, else the missing look's stone stair). A kit whose stair is laid (the bone city's vertebra stair, BoneKit.Flight and BoneKit.Landing: the arch at the first one's head, the fan and bollards at the last one's foot, a rib rail on its outer side where it stands over RailOver above the ground, and its floor of vertebrae) lays it on the ground as drawn, each piece carried down to the ground under it (TerraceFlights.CarryDown: as the plots' are, but a landing's support not where it would end on the face). A kit whose stair is cut into the bank (chalk's flint and chalk) draws the very flights the plan cut the ground for (CityStair.laid, StairBed), its treads, cheeks and landings down to the ground as drawn, and a stone ramp (its collider with it) from the street up to the head landing and from the foot down to the ground where the ground as drawn lies lower (KitStair.MeetTheGround, FootRamp: a ledge of 0.2 to 0.8 m there stopped the walker). Each is added to the city's buildings from its recipe, its collider a ramp along each flight and a floor under each landing (CityBlocks.held), so a walker goes down it to the foot.
public static class CityStairs
{
    public const int SeedFrom = 9100;

    public static List<TerraceFlights.Way> Lay(CityPlan plan, CityBlocks blocks, System.Func<Vector2, float> ground)
    {
        var ways = new List<TerraceFlights.Way>();
        var kit = plan?.theme?.kit;
        var stair = KitStair.Of(kit);
        if (stair == null) return ways;
        foreach (var t in plan.stairs)
        {
            var w = stair.cut ? t.laid : TerraceFlights.Lay(t, ground);
            if (w == null) continue;
            ways.Add(w);
            if (!w.Fits) continue;
            if (stair.cut) KitStair.MeetTheGround(w, ground);
            int seed = Mathf.FloorToInt(Seeded.Unit(SeedFrom, Mathf.RoundToInt(t.top.x * 4f), Mathf.RoundToInt(t.top.z * 4f)) * 1e6f);
            for (int i = 0; i < w.flights.Count; i++)
            {
                var f = w.flights[i];
                var ramps = TerraceFlights.RampOf(f);
                if (stair.cut && KitStair.FootRamp(f, ground) is var (from, to)) ramps.Add(KitStair.RampBox(from, to, KitStair.Wide));
                Add(blocks, stair.Flight(kit, f, seed + i, ground), f.Corner, f.Turn, ramps, ground, false, stair.cut);
            }
            for (int i = 0; i < w.landings.Count; i++)
            {
                var l = w.landings[i];
                Add(blocks, stair.Landing(kit, l, seed + 50 + i, ground), l.Corner, l.Turn, TerraceFlights.FloorOf(l), ground, true, stair.cut);
            }
        }
        return ways;
    }

    static void Add(CityBlocks blocks, KitRecipe r, Vector3 corner, Quaternion turn, List<(Vector3 centre, Vector3 size, Quaternion turn)> solid, System.Func<Vector2, float> ground, bool onlyWhereItStands, bool cut)
    {
        if (!cut) blocks.carried += TerraceFlights.CarryDown(r, corner, turn, ground, onlyWhereItStands);
        blocks.kits.Add(new CityBlocks.Laid(r, corner, turn, false));
        blocks.held[blocks.kits.Count - 1] = solid;
    }
}
