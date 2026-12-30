using System.Collections.Generic;
using UnityEngine;

// One animal's day (#99): what it does where from midnight to midnight, in the village's own seconds, and the ways between, laid once for the day from the seed and the people's own day; where it is at any second is read off it (At), the same on every machine and for whoever joins late.
public enum BeastDoes { Stand, Feed, Lie, Sleep, Sit, Beg, Crow, Eat, Lean, Settle, Rear, Scratch }

public sealed class BeastStay
{
    public float from, to, faces, pace, before;
    public BeastDoes does;
    public Vector3[] path;
    public float[] along;
    public bool flaps, leaps, perched;
    public int lies;
    public string why;

    public bool Goes => path.Length > 1;

    public float Metres => along[along.Length - 1];

    public Vector3 Last => path[path.Length - 1];
}

public struct BeastAt
{
    public Vector3 at;
    public float facing, speed, walked, into, left;
    public BeastStay stay, was, next;
}

public sealed class BeastDay
{
    public const float Ramp = 0.5f;

    public readonly List<BeastStay> stays = new();
    public readonly YardGround ground;
    public int sleeps;
    public float hops = YardGround.Hops;
    float clock, facing, walked;
    Vector3 place;

    public BeastDay(YardGround ground, Vector3 from, float facing, float clock = 0f)
    {
        this.ground = ground;
        this.facing = facing;
        this.clock = clock;
        place = from;
    }

    public float Clock => clock;
    public Vector3 Place => place;
    public Vector2 Flat => new(place.x, place.z);
    public float Facing => facing;

    public BeastDay Until(float to, BeastDoes does, float? faces = null, string why = null, int? lies = null)
    {
        if (to <= clock) return this;
        if (faces is { } f) facing = f;
        stays.Add(new BeastStay { from = clock, to = to, faces = facing, before = walked, does = does, path = new[] { place }, along = new[] { 0f }, why = why, lies = lies ?? (does == BeastDoes.Sleep ? sleeps : 0), perched = Mathf.Abs(place.y - ground.On(Flat).y) > 0.15f });
        clock = to;
        return this;
    }

    public BeastDay For(float seconds, BeastDoes does, float? faces = null, string why = null, int? lies = null) => Until(clock + seconds, does, faces, why, lies);

    public bool Go(Vector2 to, float pace, bool flaps = false, string why = null)
    {
        if ((to - Flat).magnitude < 0.05f) return true;
        var way = ground.Way(Flat, to, hops);
        if (way == null || ground.ThroughAStep(way, hops)) return false;
        Along(Laid(ground, way), pace, flaps, false, why);
        return true;
    }

    public static List<Vector3> Laid(YardGround ground, IReadOnlyList<Vector2> way)
    {
        var path = new List<Vector3>();
        for (int k = 0; k < way.Count; k++)
        {
            if (k > 0)
            {
                int parts = Mathf.CeilToInt((way[k] - way[k - 1]).magnitude / 0.25f);
                for (int p = 1; p < parts; p++) Stepped(ground, path, Vector2.Lerp(way[k - 1], way[k], p / (float)parts));
                Stepped(ground, path, way[k]);
            }
            else path.Add(ground.On(way[k]));
        }
        return path;
    }

    const float Ledge = 0.22f;

    static void Stepped(YardGround ground, List<Vector3> path, Vector2 to)
    {
        var next = ground.On(to);
        var last = path[path.Count - 1];
        if (Mathf.Abs(next.y - last.y) > Ledge)
        {
            bool up = next.y > last.y;
            Vector2 low = up ? new Vector2(last.x, last.z) : to, high = up ? to : new Vector2(last.x, last.z);
            float half = (next.y + last.y) * 0.5f, top = Mathf.Max(next.y, last.y);
            for (int k = 0; k < 8; k++)
            {
                var mid = (low + high) * 0.5f;
                if (ground.height(mid) > half) high = mid;
                else low = mid;
            }
            path.Add(new Vector3(low.x, top, low.y));
        }
        path.Add(next);
    }

    public void Along(IReadOnlyList<Vector3> path, float pace, bool flaps = false, bool leaps = false, string why = null)
    {
        var kept = new List<Vector3> { place };
        foreach (var p in path)
            if ((p - kept[kept.Count - 1]).sqrMagnitude > 1e-4f) kept.Add(p);
        if (kept.Count < 2) return;
        var along = new float[kept.Count];
        for (int k = 1; k < along.Length; k++) along[k] = along[k - 1] + (kept[k] - kept[k - 1]).magnitude;
        float metres = along[along.Length - 1], takes = leaps ? Mathf.Max(0.35f + metres * 0.14f, metres / pace) : metres / pace + Ramp;
        stays.Add(new BeastStay { from = clock, to = clock + takes, pace = pace, before = walked, path = kept.ToArray(), along = along, flaps = flaps, leaps = leaps, does = BeastDoes.Stand, faces = facing, why = why });
        clock += takes;
        walked += metres;
        place = kept[kept.Count - 1];
        var way = place - kept[kept.Count - 2];
        if (new Vector2(way.x, way.z).sqrMagnitude > 1e-6f) facing = Mathf.Atan2(way.x, way.z);
    }

    int last;

    int Index(float t)
    {
        int k = Mathf.Clamp(last, 0, stays.Count - 1);
        if (t >= stays[k].from && t < stays[k].to) return k;
        int lo = 0, hi = stays.Count - 1;
        while (lo < hi)
        {
            int mid = (lo + hi + 1) / 2;
            if (stays[mid].from <= t) lo = mid;
            else hi = mid - 1;
        }
        return last = lo;
    }

    static float Gone(BeastStay s, float t)
    {
        float takes = s.to - s.from, into = Mathf.Clamp(t - s.from, 0f, takes);
        if (s.leaps) return into / takes * s.Metres;
        float full = s.Metres / Mathf.Max(takes - Ramp, 1e-3f);
        if (into < Ramp) return full * into * into / (2f * Ramp);
        if (into > takes - Ramp) return s.Metres - full * (takes - into) * (takes - into) / (2f * Ramp);
        return full * (into - Ramp * 0.5f);
    }

    static Vector3 Point(BeastStay s, float gone, out Vector3 way)
    {
        int lo = 0, hi = s.along.Length - 1;
        while (hi - lo > 1)
        {
            int mid = (lo + hi) / 2;
            if (s.along[mid] <= gone) lo = mid;
            else hi = mid;
        }
        way = s.path[hi] - s.path[lo];
        return Vector3.Lerp(s.path[lo], s.path[hi], (gone - s.along[lo]) / Mathf.Max(s.along[hi] - s.along[lo], 1e-5f));
    }

    static float Heading(BeastStay s, float gone)
    {
        Vector3 a = Point(s, Mathf.Max(0f, gone - 0.18f), out _), b = Point(s, Mathf.Min(s.Metres, gone + 0.28f), out var way), d = b - a;
        return new Vector2(d.x, d.z).sqrMagnitude > 1e-5f ? Mathf.Atan2(d.x, d.z) : Mathf.Atan2(way.x, way.z);
    }

    const float Turns = 0.7f;

    public BeastAt At(float t)
    {
        int k = Index(t);
        var s = stays[k];
        var n = new BeastAt { stay = s, was = k > 0 ? stays[k - 1] : null, next = k + 1 < stays.Count ? stays[k + 1] : null, into = t - s.from, left = s.to - t };
        if (s.Goes)
        {
            float gone = Gone(s, t);
            n.at = Point(s, gone, out _);
            if (s.leaps) n.at.y += Mathf.Sin(Mathf.PI * Mathf.Clamp01(gone / s.Metres)) * (s.flaps ? 0.16f : 0.28f);
            n.speed = (Gone(s, t + 0.05f) - Gone(s, t - 0.05f)) / 0.1f;
            n.walked = s.before + gone;
            n.facing = Heading(s, gone);
            if (n.was != null && !n.was.Goes) n.facing = Turned(n.was.faces, n.facing, n.into / Turns);
            return n;
        }
        n.at = s.path[0];
        n.walked = s.before;
        n.facing = s.faces;
        if (n.was == null) return n;
        n.facing = Turned(n.was.Goes ? Heading(n.was, n.was.Metres) : n.was.faces, s.faces, n.into / Turns);
        return n;
    }

    public static float Turned(float from, float to, float part)
    {
        part = Mathf.Clamp01(part);
        return from + Mathf.DeltaAngle(from * Mathf.Rad2Deg, to * Mathf.Rad2Deg) * Mathf.Deg2Rad * (part * part * (3f - 2f * part));
    }
}
