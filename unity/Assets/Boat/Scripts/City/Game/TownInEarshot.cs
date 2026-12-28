using System.Collections.Generic;
using UnityEngine;

// What a town of the list hands to the ears (-town with -town-sound), for the places that have sounds of their own (Lists): its rooms with their doors, how far it is to anything solid, so its wind is the shape's (WindByShape), the storm's wind where it blows harder than the hour's, the cloud round one, its lift; what one's feet fall on; and that high over the sea neither the sea nor the open wind all round is heard, for the town brings its own.
public static class TownInEarshot
{
    public const float SeaFades = 80f, SeaGone = 420f, WindFrom = 5f, WindWhole = 16f, WindMost = 1.4f, Round = 420f;

    static readonly Dictionary<string, (Vector3 middle, System.Func<Vector3, bool> boards)> Lists = new() { [PeakHanging.Key] = (new Vector3(110f, 12f, 92f), PeakWays.OnBoards) };

    public static float SeaAt(float over)
    {
        float t = Mathf.InverseLerp(SeaFades, SeaGone, over);
        return 1f - t * t * (3f - 2f * t);
    }

    static float Reach(Vector3 from, Vector3 way, float most) => Physics.Raycast(from, way, out var hit, most, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) ? hit.distance : most;

    static float Storms(Vector3 at)
    {
        var sea = SeaInScene.Handed;
        return sea.Here ? Mathf.InverseLerp(WindFrom, WindWhole, sea.InScene.weather.Wind.magnitude) * WindMost : 0f;
    }

    static float Grey(Vector3 at) => SkyInScene.Handed.Here ? SkyInScene.Handed.InScene.GreyAt(at) : 0f;

    const float Below = 0.3f;

    static bool Within(TownHeard.Room room, Vector3 feet)
    {
        var p = Quaternion.Euler(0f, -room.turn, 0f) * (feet - room.at);
        return Mathf.Abs(p.x) <= room.size.x && Mathf.Abs(p.z) <= room.size.z && p.y >= -Below && p.y <= room.size.y;
    }

    public static TownHeard Of(string key, Vector3 corner, IEnumerable<TownRoom> rooms, TownLift lift)
    {
        if (!NewSounds.Town || !Lists.TryGetValue(key, out var list)) return null;
        var heard = new TownHeard { town = key, corner = corner, middle = list.middle, within = Round, reach = Reach, wind = Storms, grey = Grey };
        foreach (var r in rooms)
        {
            var room = new TownHeard.Room { at = r.middle, size = r.half, turn = r.turn };
            room.doors.AddRange(r.doors);
            heard.rooms.Add(room);
        }
        if (lift != null) (heard.gone, heard.stirred) = (() => lift.SinceItLeft, () => lift.Hurries);
        bool Near(Vector3 at) => new Vector2(at.x - corner.x - list.middle.x, at.z - corner.z - list.middle.z).sqrMagnitude < Round * Round;
        heard.outside = at => Near(at) ? new TownHeard.Reaching(SeaAt(at.y), 0f, 1f) : null;
        heard.under = at =>
        {
            if (!Near(at)) return TownHeard.Footing.Unsaid;
            var feet = at - corner;
            foreach (var r in heard.rooms) if (Within(r, feet)) return TownHeard.Footing.Boards;
            return list.boards(feet) ? TownHeard.Footing.OverNothing : TownHeard.Footing.Rock;
        };
        return TownHeard.Here = heard;
    }

    public static void Gone(TownHeard heard)
    {
        if (heard != null && TownHeard.Here == heard) TownHeard.Here = null;
    }
}
