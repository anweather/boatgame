// Where hold the rope stands in the city above the clouds (-hold-the-rope, brief 389): the kerb it is counted from, how one goes from there to the town's own metres and back, where on the beam somebody's feet are, how the loose gutter hangs, and how high the street is under a place. The numbers are the place's own (PeakHanging.Rope*, PeakWays).
using System.Collections.Generic;
using UnityEngine;

public static class RopeGround
{
    public const float Swings = -1.02f, NearlyUp = 0.985f, OffTheWay = 1.2f, StepsOver = 1.3f, OffTheRope = 0.34f;

    public static Vector3 Edge => PeakHanging.RopeEdge;

    public static Vector3 Town(float aside, float high, float back) => Edge + new Vector3(aside, high, back);

    public static Vector3 Inside => Town(0.85f, 0.05f, 1.1f);

    public static RopeOne One(int who, Vector3 inTown, float yaw) => new() { who = who, aside = inTown.x - Edge.x, high = inTown.y - Edge.y, back = inTown.z - Edge.z, yaw = yaw };

    public static float Soft(float u) => PersonTurns.Soft(u);

    public static float BeamHigh(float outBy) => Mathf.Lerp(Edge.y, PeakHanging.RopeBeamTop, Soft((outBy + 0.35f) / 0.35f));

    public static Vector3 Feet(RopeKeeping k)
    {
        var r = k.round;
        float hangs = Soft(r.drop * 1.6f), sways = 0.3f * Mathf.Sin(r.now * 2.1f) * Mathf.Clamp01(r.drop - 0.3f);
        return new Vector3(Edge.x + k.falls * 0.56f * Soft(r.drop * 2.2f) + sways, BeamHigh(r.outBy) - r.drop - 0.95f * hangs, Edge.z - r.outBy - 0.25f * Soft(r.drop));
    }

    public static Vector3 OutFeet(RopeKeeping k)
    {
        Vector3 feet = Feet(k), from = Bend(k);
        var away = new Vector3(feet.x - from.x, 0f, feet.z - from.z);
        return away.sqrMagnitude < 1e-6f ? feet : feet + away.normalized * (OffTheRope * Soft(k.round.drop * 1.6f));
    }

    public static Vector3 Bend(RopeKeeping k) => new(Edge.x + 0.17f * k.falls, PeakHanging.RopeBeamTop + 0.015f, Edge.z - k.round.outBy);

    public static Quaternion GutterTurn(float hung, float clock)
    {
        Vector3 d = PeakHanging.RopeHook - PeakHanging.RopeSwings;
        float flat = Mathf.Sqrt(d.x * d.x + d.z * d.z), top = Mathf.Atan2(d.y, flat), a = Mathf.Lerp(Swings + 0.03f * Mathf.Sin(clock * 0.9f) * (1f - hung), top, hung >= 1f ? 1f : Soft(hung) * NearlyUp);
        return Quaternion.LookRotation(new Vector3(d.x / flat * Mathf.Cos(a), Mathf.Sin(a), d.z / flat * Mathf.Cos(a)), Vector3.up);
    }

    public static float GutterLong => (PeakHanging.RopeHook - PeakHanging.RopeSwings).magnitude;

    public static Vector3 GutterEnd(float hung, float clock) => PeakHanging.RopeSwings + GutterTurn(hung, clock) * Vector3.forward * GutterLong;

    public static float Street(float x, float z, float from)
    {
        float best = OffTheWay, high = from;
        foreach (var w in PeakWays.All)
        {
            float off = Mathf.Max(0f, PeakWays.Near(w, new Vector3(x, from, z), out float floor) - w.half);
            if (off >= best || Mathf.Abs(floor - from) > StepsOver) continue;
            (best, high) = (off, floor);
        }
        return high;
    }

    public static readonly Vector3[] Home = { new(122.4f, 12.04f, 92.7f), new(130.8f, 7.4f, 92.6f), new(135.4f, 7.4f, 92.9f) };

    public static (Vector3 at, bool ended) Along(Vector3 from, float gone)
    {
        var at = from;
        foreach (var to in Home)
        {
            float dx = to.x - at.x, dz = to.z - at.z, d = Mathf.Sqrt(dx * dx + dz * dz);
            if (gone < d) return (new Vector3(at.x + dx * gone / d, at.y, at.z + dz * gone / d), false);
            gone -= d;
            at = new Vector3(to.x, at.y, to.z);
        }
        return (at, true);
    }

    public static readonly float[] WaterAt = { 0f, 5.6f, 9.8f, 10.8f };

    public static List<(Vector3 at, float gone)> Course()
    {
        var all = new List<(Vector3, float)> { (PeakHanging.RopeHook, 0f), (PeakHanging.RopeSwings, WaterAt[1]), (PeakHanging.RopeHead, WaterAt[2]) };
        float gone = WaterAt[3];
        var street = PeakHanging.Runnels[PeakHanging.StreetRunnel].line;
        for (int i = 0; i < street.Length; i++)
        {
            if (i > 0) gone += (street[i] - street[i - 1]).magnitude;
            all.Add((street[i], gone));
        }
        return all;
    }
}
