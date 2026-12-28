using System.Collections.Generic;
using UnityEngine;

// The open places of the city in the cave and of the two ways to it as its sounds need them (WaysHeard): every passage along its middle at the height of an ear, or over its water; every hall; and in the great hall, which is taken as the one open place it is, the town's own ways and a few places high under the roof. And how close the rock stands round one, from nothing in the hall to all in a squeeze (Close), and whether one is in the ways at all.
public static class HollowEarshot
{
    public const float EarHigh = 1.4f, OverWater = 0.8f, CloseFrom = 7f, CloseAll = 0.5f, HallApart = 16f, WayApart = 2.4f, UnderTheLake = 1f, UnderTheTop = 88f;

    static readonly Vector3[] underTheRoof = { new(-90f, 24f, -30f), new(-40f, 24f, -20f), new(-40f, 26f, 60f), new(10f, 26f, 10f), new(10f, 26f, 70f), new(60f, 26f, 20f), new(90f, 22f, -30f), new(-70f, 24f, 50f), new(-96f, 33f, -48f) };

    static Vector3 High(PassagePoint p, float water) => new(p.at.x, water > PassageRock.Dry ? water + OverWater : p.at.y + Mathf.Min(EarHigh, p.high * 0.5f), p.at.z);

    static float Hall(Vector3 p) => Mathf.Min(HollowSolid.Within(p.x, p.z), Mathf.Min(p.y + UnderTheLake, UnderTheTop - p.y));

    public static WaysHeard Of(HollowWays ways)
    {
        var places = new List<WaysHeard.Point>();
        int run = 0;
        void Add(IEnumerable<Vector3> line, float sees, float apart) => places.AddRange(WaysHeard.Along(new List<Vector3>(line).ToArray(), sees, apart, run++));
        foreach (var way in HollowPlan.Ways) Add(System.Array.ConvertAll(way.at, p => p + Vector3.up * 3f), WaysHeard.HallSees, HallApart);
        foreach (var p in underTheRoof) Add(new[] { p }, WaysHeard.HallSees, HallApart);
        if (ways == null)
        {
            foreach (var tube in HollowPlan.Tubes) Add(System.Array.ConvertAll(tube.at, p => p + Vector3.up * EarHigh), WaysHeard.NarrowSees, WayApart);
            return new WaysHeard((x, y, z) => Mathf.Max(Hall(new Vector3(x, y, z)), InATube(new Vector3(x, y, z))), places);
        }
        foreach (var passage in ways.rock.net.passages) Add(System.Array.ConvertAll(passage.points, p => HollowWays.ToHall(High(p, p.deep > 0f ? p.at.y + p.deep : PassageRock.Dry))), WaysHeard.NarrowSees, WayApart);
        foreach (var h in ways.rock.net.halls) Add(new[] { HollowWays.ToHall(h.at + Vector3.up * Mathf.Min(h.high * 0.4f, 6f)) }, WaysHeard.NarrowSees * 1.5f, WayApart);
        return new WaysHeard((x, y, z) => Free(ways, new Vector3(x, y, z)), places);
    }

    static float Free(HollowWays ways, Vector3 p)
    {
        var w = HollowWays.ToWays(p);
        float air = ways.rock.Air(w.x, w.y, w.z);
        return w.x < HollowWays.HallFrom ? air : Mathf.Max(air, Hall(p));
    }

    static float InATube(Vector3 p)
    {
        float most = -1f;
        foreach (var tube in HollowPlan.Tubes)
        {
            float off = HollowPlan.Off(tube.at, p.x, p.z, out float up);
            most = Mathf.Max(most, Mathf.Min(tube.half - off, Mathf.Min(p.y - up + 0.2f, up + tube.high - p.y)));
        }
        return most;
    }

    public static float CloseAt(HollowWays ways, Vector3 inTheHall) => Close(Mathf.Max(ways == null || HollowWays.ToWays(inTheHall).x >= HollowWays.HallFrom ? HollowSolid.Within(inTheHall.x, inTheHall.z) : -1f, ways == null ? InATube(inTheHall) : Air(ways, HollowWays.ToWays(inTheHall))));

    static float Air(HollowWays ways, Vector3 p) => ways.rock.Air(p.x, p.y, p.z);

    public static float Close(float open) => Mathf.InverseLerp(CloseFrom, CloseAll, open);
}
