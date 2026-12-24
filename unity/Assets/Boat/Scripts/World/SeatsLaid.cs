using System.Collections.Generic;
using UnityEngine;

// The benches, logs and beds of whatever village stands drawn just now, in the world's place (#1667): who draws a village lays its own here as it is stood up and takes them away with it, and a sailor who may sit asks which are near. A great city's are asked of TownWalk.
public readonly struct LaidSeat
{
    public readonly Vector3 at;
    public readonly float facing;
    public readonly bool lying;
    public readonly int takes;

    public LaidSeat(Vector3 at, float facing, bool lying, int takes)
    {
        this.at = at;
        this.facing = facing;
        this.lying = lying;
        this.takes = takes;
    }
}

public static class SeatsLaid
{
    public const float Within = 6f;

    sealed class Laid
    {
        public object by;
        public List<LaidSeat> rests;
        public Vector3 low, high;
    }

    static readonly List<Laid> all = new();
    static readonly List<LaidSeat> near = new();

    public static void Lay(object by, IReadOnlyList<LaidSeat> rests, Matrix4x4 to)
    {
        Take(by);
        if (rests.Count == 0) return;
        var l = new Laid { by = by, rests = new List<LaidSeat>(), low = Vector3.positiveInfinity, high = -Vector3.positiveInfinity };
        var ahead = to.MultiplyVector(Vector3.forward);
        float turn = Mathf.Atan2(ahead.x, ahead.z) * Mathf.Rad2Deg;
        foreach (var r in rests)
        {
            var at = to.MultiplyPoint3x4(r.at);
            l.rests.Add(new LaidSeat(at, r.facing + turn, r.lying, r.takes));
            l.low = Vector3.Min(l.low, at);
            l.high = Vector3.Max(l.high, at);
        }
        all.Add(l);
    }

    public static void Take(object by)
    {
        for (int i = all.Count - 1; i >= 0; i--)
            if (all[i].by == by) all.RemoveAt(i);
    }

    public static IReadOnlyList<LaidSeat> Near(Vector3 at)
    {
        near.Clear();
        foreach (var l in all)
        {
            if (at.x < l.low.x - Within || at.x > l.high.x + Within || at.z < l.low.z - Within || at.z > l.high.z + Within) continue;
            foreach (var r in l.rests)
                if ((r.at - at).sqrMagnitude < Within * Within) near.Add(r);
        }
        return near;
    }
}
