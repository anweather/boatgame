using System.Collections.Generic;
using UnityEngine;

// What a great city's streets and places are floored with (#1790, brief 503), picked in one place from the city's kind, a street's rank, how high over the sea it lies and how it is kept: Worn is no thing at all but the island's own ground, trodden bare by the map the villages have (CityTrodden); Boards a walk of planks level from post to post (City/Look/CityBoardwalks); Decks the hulks' rafts and hatch covers; Stones the bone city's cobbles; Flags the material library's paving. A village may ask it the same question by its kind.
public enum CityFloor { Worn, Boards, Decks, Stones, Flags }

public sealed class KitFloors
{
    public const float Dry = 100f;
    public readonly CityFloor main, street, lane, low;
    public readonly float lowUnder;

    public KitFloors(CityFloor street, CityFloor lane, CityFloor low = CityFloor.Worn, float lowUnder = float.NegativeInfinity, CityFloor? main = null)
    {
        this.main = main ?? street;
        this.street = street;
        this.lane = lane;
        this.low = low;
        this.lowUnder = lowUnder;
    }

    public static readonly KitFloors Earth = new(CityFloor.Worn, CityFloor.Worn), AllFlags = new(CityFloor.Flags, CityFloor.Flags), FlaggedMain = new(CityFloor.Worn, CityFloor.Worn, main: CityFloor.Flags);

    public CityFloor Of(bool isLane, float overTheSea) => overTheSea < lowUnder ? low : isLane ? lane : street;
}

public readonly struct FloorRun
{
    public readonly CityFloor floor;
    public readonly List<Vector3> line;

    public FloorRun(CityFloor floor, List<Vector3> line)
    {
        this.floor = floor;
        this.line = line;
    }
}

public static class CityFloors
{
    public const string Flag = "-paved-streets";
    public const float ShortestRun = 10f, KeptWear = 1f, LeftWear = 0.62f;

    public static bool On => CommandLine.Has(Flag);

    public static bool Earthen(CityPlan plan) => On && plan?.theme != null && FloorsOf(plan) != KitFloors.AllFlags;

    static KitFloors FloorsOf(CityPlan plan) => CityThemes.KitOf(plan.theme)?.floors ?? KitFloors.Earth;

    public static bool Flagged(CityPlan plan, CityStreet s) => Of(plan, s, KitFloors.Dry) == CityFloor.Flags;

    static bool Main(CityPlan plan, CityStreet s) => s.main || s.kind == CityStreetKind.Main || s == plan.Main;

    public static CityFloor Of(CityPlan plan, CityStreet s, float overTheSea)
    {
        var floors = FloorsOf(plan);
        return Main(plan, s) && overTheSea >= floors.lowUnder ? floors.main : floors.Of(StreetUpkeep.Lane(s), overTheSea);
    }

    public static bool Paved(CityPlan plan, CityArea a) => !Earthen(plan) || FloorsOf(plan).main == CityFloor.Flags && OnAMainStreet(plan, a);

    static bool OnAMainStreet(CityPlan plan, CityArea a) => plan.wornEdges && a.radius > 0f && plan.streets.Exists(s => s.kind != CityStreetKind.Bridge && Main(plan, s) && s.way.Nearest(a.at, out _) < a.radius);

    public static CityFloor Of(CityPlan plan, CityArea a)
    {
        if (Earthen(plan) && Paved(plan, a)) return CityFloor.Flags;
        return FloorsOf(plan).Of(a.kind == CityJoins.LaneJoint, a.radius > 0f && a.top > float.MinValue ? Mathf.Max(a.top, KitFloors.Dry) : KitFloors.Dry);
    }

    public static float Wear(float upkeep) => Mathf.Lerp(LeftWear, KeptWear, upkeep);

    public static List<FloorRun> Runs(CityPlan plan, CityStreet s, System.Func<Vector2, float> ground)
    {
        var pts = s.way.points;
        var runs = new List<FloorRun>();
        if (pts.Count < 2) return runs;
        var floors = new CityFloor[pts.Count - 1];
        for (int k = 0; k < floors.Length; k++)
        {
            var mid = (pts[k] + pts[k + 1]) * 0.5f;
            floors[k] = Of(plan, s, ground(new Vector2(mid.x, mid.z)));
        }
        var ends = new List<(CityFloor floor, int from, int to)>();
        for (int k = 0; k < floors.Length; k++)
            if (ends.Count > 0 && ends[^1].floor == floors[k]) ends[^1] = (floors[k], ends[^1].from, k + 1);
            else ends.Add((floors[k], k, k + 1));
        for (int r = 0; r < ends.Count && ends.Count > 1;)
        {
            if (Length(pts, ends[r].from, ends[r].to) >= ShortestRun)
            {
                r++;
                continue;
            }
            int into = r == 0 ? 1 : r - 1, low = Mathf.Min(into, r);
            ends[low] = (ends[into].floor, ends[low].from, ends[low + 1].to);
            ends.RemoveAt(low + 1);
            if (low + 1 < ends.Count && ends[low + 1].floor == ends[low].floor)
            {
                ends[low] = (ends[low].floor, ends[low].from, ends[low + 1].to);
                ends.RemoveAt(low + 1);
            }
            r = low;
        }
        foreach (var (floor, from, to) in ends) runs.Add(new FloorRun(floor, pts.GetRange(from, to - from + 1)));
        return runs;
    }

    static float Length(List<Vector3> pts, int from, int to)
    {
        float sum = 0f;
        for (int k = from + 1; k <= to; k++) sum += new Vector2(pts[k].x - pts[k - 1].x, pts[k].z - pts[k - 1].z).magnitude;
        return sum;
    }
}
