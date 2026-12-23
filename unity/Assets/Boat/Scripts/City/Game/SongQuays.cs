using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// Where on a quay a singer of the old song sits, and where by the gangway (behind -song-in-pieces): at a town laid by -town, by the stand and the berth it is kept with; at a great city of the world, by the middle of its quay and the berth beside it. Both places are felt for on the ground as it is drawn, clear of what stands there, the same way round on every machine.
public static class SongQuays
{
    public const float Near = 1600f, SitsFrom = 2.5f, SitsTo = 7f, InFromTheEdge = 0.8f, Steps = 0.35f, Level = 0.45f, Tall = 1.5f, Round = 0.32f;

    static readonly Dictionary<string, string> kindOf = new()
    {
        ["cap-landing"] = "caps", ["stilt-quarter"] = "stilt", ["hulk-landing"] = "hulks", ["giant-landing"] = "giant", ["rookery-landing"] = "cliff", ["cone-landing"] = "cone", ["chalk-quarter"] = "chalk", ["salt-quarter"] = "grid", ["bone-landing"] = "bone",
    };

    static int keptPlace = -1;
    static SingerStand kept;
    static float again;

    public static (int place, SingerStand stand)? Here(List<SongCity> cities)
    {
        if (Found(cities) is not { } at)
        {
            keptPlace = -1;
            kept = null;
            return null;
        }
        if (at.place != keptPlace) (keptPlace, kept, again) = (at.place, null, 0f);
        if (kept == null && GameClock.Reached(again))
        {
            again = GameClock.Next(1f);
            kept = Felt(at.stand, at.berth);
            if (kept != null) Debug.Log(string.Format(CultureInfo.InvariantCulture, "SONG the singer of {0} sits at {1:0.0}, by the gangway at {2:0.0}", cities.Find(c => c.place == at.place).name, kept.seat, kept.gangway));
        }
        return kept != null ? (keptPlace, kept) : null;
    }

    static (int place, Vector3 stand, Vector3 berth)? Found(List<SongCity> cities)
    {
        var town = TownInWorld.Instance;
        if (town != null && town.Laid && Kind(TownInWorld.Asked) is { } kind)
        {
            int i = cities.FindIndex(c => c.kind == kind);
            if (i >= 0) return (cities[i].place, town.Corner + town.Begins.stand, town.Corner + town.Begins.berth);
        }
        var laid = CitiesInWorld.Instance != null && CitiesInWorld.Instance.LaidHere ? CitiesInWorld.Instance.Laid : null;
        if (laid == null || laid.Plan == null) return null;
        var at = World.Of(new Vector2(laid.Centre.x, laid.Centre.y));
        foreach (var c in cities)
            if (World.Distance(c.centre, at) < Near)
            {
                var berth = laid.Berth(1f, out _);
                var middle = laid.QuayMiddle();
                return (c.place, middle, new Vector3(berth.x, middle.y, berth.z));
            }
        return null;
    }

    static string Kind(string town)
    {
        foreach (var k in kindOf)
            if (town != null && town.StartsWith(k.Key)) return k.Value;
        return null;
    }

    static Vector3? Ground(Vector3 at)
    {
        if (!Physics.Raycast(at + Vector3.up * Tall, Vector3.down, out var hit, Tall + 1f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) || Mathf.Abs(hit.point.y - at.y) > Level) return null;
        return hit.point;
    }

    static bool Clear(Vector3 at) => !Physics.CheckCapsule(at + Vector3.up * (Round + 0.1f), at + Vector3.up * Tall, Round, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);

    static float Turn(Vector3 from, Vector3 to) => Mathf.Atan2(to.x - from.x, to.z - from.z) * Mathf.Rad2Deg;

    static SingerStand Felt(Vector3 stand, Vector3 berth)
    {
        if (Ground(stand) is not { } from) return null;
        var way = new Vector3(berth.x - from.x, 0f, berth.z - from.z);
        var edge = from;
        for (float d = Steps; d < way.magnitude; d += Steps)
        {
            if (Ground(from + way.normalized * d) is not { } on) break;
            if (Clear(on)) edge = on;
        }
        edge = Ground(edge - way.normalized * InFromTheEdge) ?? edge;
        for (float r = SitsFrom; r <= SitsTo; r += 0.5f)
            for (int k = 0; k < 16; k++)
            {
                var out_ = Quaternion.Euler(0f, k * 22.5f, 0f) * -way.normalized;
                if (Ground(from + out_ * r) is { } seat && Clear(seat) && (seat - edge).magnitude > SitsFrom) return new SingerStand { seat = seat, seatTurn = Turn(seat, berth), gangway = edge, gangwayTurn = Turn(edge, from) };
            }
        return null;
    }
}
