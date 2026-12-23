using System.Collections.Generic;
using UnityEngine;

// How the fish of one school swim as one body (#1603, from experiment #1157's fifth round): each finds its six true nearest through a grid sorted in space, keeps apart from them, matches their heading as strongly as its kind does (FishKind.align) and steers toward them, with a weak pull to the school's set middle (Shoal.Middle) that keeps it in its home water. A hunter near the school raises its alarm: the fish near the hunter flee and pass the fright on, the rest close in and rise. The surface and the bed are walls. No chance: the same steps give the same fish. A kind that keeps to a patch (FishKind.streams false) is not swum by this. Plain C#, built in the core.
public sealed class Schooling
{
    public const int Neighbours = 6;
    public const float HunterWithin = 5.5f, SwimmerWithin = 3f, AlarmWithin = 12f;
    public const float UnderSurface = 0.45f, OverBed = 0.4f, Give = 0.2f;
    const float ApartPush = 2.5f, Toward = 0.5f, ToMiddle = 0.25f, KeepPace = 1f, PassedOn = 0.8f, Frightened = 4f;
    const float AlarmRise = 0.5f, AlarmFall = 4f;
    const float AlarmToward = 3f, AlarmCloser = 0.4f, AlarmCentre = 3f, AlarmPace = 1f, Rise = 1.2f, RiseTo = 1.5f;

    public readonly FishKind kind;
    public float Alarm { get; private set; }

    readonly SchoolGrid grid = new(Neighbours);
    readonly int[] mates, mateCount;
    float[] fear, wasFear;

    public Schooling(FishKind kind)
    {
        this.kind = kind;
        mates = new int[kind.count * Neighbours];
        mateCount = new int[kind.count];
        fear = new float[kind.count];
        wasFear = new float[kind.count];
    }

    public void Place(Vector3[] at, Vector3[] going, Vector3 middle, Vector3 way, float level, float bed)
    {
        way.y = 0f;
        way = way.sqrMagnitude > 1e-6f ? way.normalized : Vector3.forward;
        for (int i = 0; i < at.Length; i++)
        {
            float a = i * 2.39996f, r = kind.apart * Mathf.Sqrt(i + 0.5f) * 0.5f;
            var p = middle + new Vector3(Mathf.Cos(a) * r, Mathf.Sin(i * 1.7f) * r * 0.35f, Mathf.Sin(a) * r);
            p.y = Mathf.Min(Mathf.Max(p.y, bed + OverBed), level - UnderSurface);
            at[i] = p;
            going[i] = way * kind.cruise;
        }
    }

    public void Swim(Vector3[] at, Vector3[] going, Vector3 middle, float level, float bed, List<Vector3> hunters, bool inWater, Vector3 swimmer, float dt)
    {
        int n = at.Length;
        float top = level - UnderSurface, bottom = bed + OverBed;
        (fear, wasFear) = (wasFear, fear);
        var centre = Vector3.zero;
        for (int i = 0; i < n; i++) centre += at[i];
        centre /= n;
        bool near = false;
        foreach (var h in hunters) near |= (h - centre).sqrMagnitude < AlarmWithin * AlarmWithin;
        Alarm = Mathf.MoveTowards(Alarm, near ? 1f : 0f, dt / (near ? AlarmRise : AlarmFall));

        float keep = kind.apart * (1f - AlarmCloser * Alarm);
        float hold = Mathf.Max(kind.apart * Mathf.Sqrt(n) * 0.75f, 0.1f);
        float align = kind.align * (1f - Alarm), toward = Toward * (1f + AlarmToward * Alarm);
        float pace = kind.cruise * (1f + AlarmPace * Alarm), riseTo = top - RiseTo;
        float slowing = 1f - Mathf.Exp(-dt / 0.3f);

        grid.Sort(at, n, kind.apart * 2f);
        for (int i = 0; i < n; i++)
        {
            grid.Nearest(at[i], i, LastSeen(at, i));
            mateCount[i] = grid.Found;
            for (int k = 0; k < grid.Found; k++) mates[i * Neighbours + k] = grid[k];
        }

        for (int i = 0; i < n; i++)
        {
            var p = at[i];
            var v = going[i];
            Vector3 places = Vector3.zero, ways = Vector3.zero, want = Vector3.zero;
            float heard = 0f;
            int count = mateCount[i];
            for (int k = 0; k < count; k++)
            {
                int o = mates[i * Neighbours + k];
                places += at[o];
                ways += going[o];
                heard = Mathf.Max(heard, wasFear[o]);
                var away = p - at[o];
                float d = away.magnitude;
                if (d < keep && d > 1e-4f) want += away * ((keep - d) / (keep * d) * ApartPush);
            }
            if (count > 0) want += (ways / count - v) * align + (places / count - p) * toward;
            var toMiddle = middle - p;
            want += toMiddle * (ToMiddle * Mathf.Max(toMiddle.magnitude / hold - 0.5f, 0f));
            want += (centre - p) * (AlarmCentre * Alarm);
            if (p.y < riseTo) want.y += (riseTo - p.y) * Rise * Alarm;
            float speed = v.magnitude;
            if (speed > 1e-3f) want += v * ((pace - speed) / speed * KeepPace);

            float own = 0f;
            foreach (var h in hunters) Flee(p, h, HunterWithin, ref want, ref own);
            if (inWater) Flee(p, swimmer, SwimmerWithin, ref want, ref own);
            float fright = Mathf.Max(own, heard * PassedOn);
            fear[i] = fright;
            if (fright > own && speed > 1e-3f) want += v * (fright * Frightened / speed);

            v += want * (dt * Mathf.Lerp(1.6f, 6f, fright));
            if (p.y > top) v.y -= (p.y - top) * 8f * dt + 0.5f * dt;
            if (p.y < bottom) v.y += (bottom - p.y) * 8f * dt + 0.5f * dt;
            v.y *= 1f - 1.5f * dt;
            speed = v.magnitude;
            float fastest = Mathf.Lerp(kind.cruise * 1.6f, kind.burst, fright);
            if (speed > fastest) v *= Mathf.Lerp(1f, fastest / speed, slowing);
            if (speed < kind.cruise * 0.5f) v += (speed > 1e-3f ? v / speed : Vector3.forward) * (kind.cruise * dt);

            var next = p + v * dt;
            KeepInWater(ref next, ref v, level, bed);
            going[i] = v;
            at[i] = next;
        }
    }

    public static void KeepInWater(ref Vector3 at, ref Vector3 going, float level, float bed)
    {
        float lowest = bed + OverBed - Give, highest = level - UnderSurface + Give;
        if (at.y < lowest)
        {
            at.y = lowest;
            going.y = Mathf.Max(going.y, 0f);
        }
        if (at.y > highest)
        {
            at.y = highest;
            going.y = Mathf.Min(going.y, 0f);
        }
    }

    float LastSeen(Vector3[] at, int i)
    {
        if (mateCount[i] < Neighbours) return float.MaxValue;
        float furthest = 0f;
        for (int k = 0; k < Neighbours; k++) furthest = Mathf.Max(furthest, (at[mates[i * Neighbours + k]] - at[i]).sqrMagnitude);
        return furthest * 1.0001f + 1e-6f;
    }

    static void Flee(Vector3 p, Vector3 from, float within, ref Vector3 want, ref float fear)
    {
        var away = p - from;
        float d = away.magnitude;
        if (d >= within || d < 1e-4f) return;
        float near = 1f - d / within;
        want += away * (near * 9f / d);
        fear = Mathf.Max(fear, near);
    }
}
