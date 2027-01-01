using System.Collections.Generic;
using UnityEngine;

// The homes of the starting village as the land is handed them (HomeVillageDrawn, VillageHomes): the five round huts in the order play counts them, the walk-in one third, each with its beds, and the room of each long house, by its plan alone.
public static class HomeVillageRooms
{
    public const float LampIn = 0.45f, WallThick = HomeVillageSolids.WallThick;
    static readonly int[] RoundOrder = { HomeVillageData.Weaver, HomeVillageData.NetMender, HomeVillageData.Kept, HomeVillageData.Elders, HomeVillageData.ReefFamily };

    public static List<HutPlan.Hut> Huts(HomeVillagePlan plan)
    {
        var huts = new List<HutPlan.Hut>();
        foreach (int i in RoundOrder) huts.Add(Round(plan, plan.huts[i]));
        return huts;
    }

    static HutPlan.Hut Round(HomeVillagePlan plan, HomeHut h)
    {
        var middle = new Vector3(h.at.x, h.floor - HutPlan.FloorUp, h.at.y);
        var beds = new List<(Vector3, float)>();
        foreach (var (at, y, facing) in plan.Beds(h.index)) beds.Add((new Vector3(at.x, y, at.y), facing));
        return new HutPlan.Hut(middle, h.Radius, h.wall, h.peak - h.eaves, h.eaves, h.doorTo, beds);
    }

    public static List<VillageRoom> Rooms(HomeVillagePlan plan)
    {
        var rooms = new List<VillageRoom>();
        foreach (var h in plan.huts)
        {
            if (h.form != HomeForm.Long) continue;
            var room = new VillageRoom { floor = new Vector3(h.at.x, h.floor, h.at.y), turn = h.doorTo, halfWide = h.wide * 0.5f - WallThick, halfDeep = h.deep * 0.5f - WallThick, high = h.peak, wall = h.wall, hearth = h.HasHearth, lamp = !h.HasHearth };
            var fire = h.HasHearth ? h.at : h.World(new Vector2(h.wide * 0.5f - LampIn, -h.deep * 0.5f + LampIn));
            room.fire = new Vector3(fire.x, h.floor, fire.y);
            room.door = new Vector3(h.Door.x, h.floor, h.Door.y);
            foreach (var (at, y, facing) in plan.Beds(h.index)) room.beds.Add((new Vector3(at.x, y, at.y), facing));
            rooms.Add(room);
        }
        return rooms;
    }
}
