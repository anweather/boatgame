using System.Collections.Generic;
using UnityEngine;

// Where somebody who sails along sits on the raft (-somebody-comes): never where an oar, the rudder, the mast or the line of the sail needs room, nor on what lies there or in anybody's place, but the freest place left of her logs, the bow's port side first; the child's place by the rudder is beside whoever holds it. In the raft's own frame, x to starboard and z to the bow.
public static class PassengerSeats
{
    public const float HalfWide = 1.2f, HalfLong = 2f, Edge = 0.22f, Room = 0.42f, Every = 0.1f, OarsFrom = 0.32f, OarsHalf = 0.42f, MastAt = 1.4f, MastRoom = 0.4f, TillerTo = -1.05f, TillerHalf = 0.4f, PassesOff = 26f;
    public static readonly Vector2 ByTheRudder = new(0.44f, -1.25f), Rather = new(-0.7f, 0.95f);

    public static readonly (Vector2 at, float round)[] OfTheRaftMade =
    {
        (new(0.67f, 0.71f), 0.34f), (new(-0.71f, 0.7f), 0.34f), (new(-1f, -1.55f), 0.42f), (new(-1f, -0.85f), 0.42f), (new(1f, -1.55f), 0.42f), (new(1f, -0.85f), 0.42f), (new(0f, 1.8f), 0.1f),
    };

    public static bool InTheWay(Vector2 p) =>
        Mathf.Abs(p.x) > HalfWide - Edge || Mathf.Abs(p.y) > HalfLong - Edge
        || Mathf.Abs(p.y) < OarsHalf && Mathf.Abs(p.x) > OarsFrom
        || Mathf.Abs(p.x) < Room && p.y < OarsHalf && p.y > -OarsHalf - Room
        || Mathf.Abs(p.x) < TillerHalf && p.y < TillerTo
        || (p - new Vector2(0f, MastAt)).magnitude < MastRoom;

    public static Vector2 Free(IReadOnlyList<(Vector2 at, float round)> taken, Vector2? kept = null)
    {
        float Clear(Vector2 p)
        {
            float clear = Room;
            foreach (var (at, round) in taken) clear = Mathf.Min(clear, (p - at).magnitude - round);
            return clear;
        }
        if (kept is { } same && !InTheWay(same) && Clear(same) >= Room * 0.8f) return same;
        var best = Rather;
        float most = float.NegativeInfinity;
        for (float x = -HalfWide + Edge; x <= HalfWide - Edge + 1e-3f; x += Every)
            for (float z = -HalfLong + Edge; z <= HalfLong - Edge + 1e-3f; z += Every)
            {
                var p = new Vector2(x, z);
                if (InTheWay(p)) continue;
                float score = Clear(p) - 0.03f * (p - Rather).magnitude;
                if (score > most) (most, best) = (score, p);
            }
        return best;
    }
}
