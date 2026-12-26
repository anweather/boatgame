using System;
using System.Collections.Generic;
using UnityEngine;

// Nobody walks through anybody (#1631, 206): a village's day, once it is made, gone over a few times, each walk bent a little to the side wherever somebody else stands or walks at that moment (Room metres between two middles), never into a thing, and then, where two would still touch, one of them sets off a few seconds later or sooner: two who go down together go side by side, and who comes to the fire goes round who sits there. Whoever is handed over from the landing that day (handedOver) sets off at their own second, for there is nothing before it that could wait. A walk over midnight is left as it is laid and none is moved over it, for the next day is made by itself and must find them where the last one left them: the others go round it. Where everybody is, is read once every Every seconds. Plain sums in a fixed order, so the same day comes out the same on every machine.
public static class NewHomeApart
{
    public const float Room = 0.62f, Least = 0.36f, Every = 0.25f, Step = 0.3f, Most = 1.5f, KeepsRight = 0.2f, Fastest = 1.75f;
    public const int Times = 9, Settles = 8, Waits = 110;

    static Vector2 Flat(Vector3 p) => new(p.x, p.z);

    static Vector2 On(LiveStay s, float t)
    {
        float gone = Mathf.Clamp(t - s.from, 0f, s.to - s.from) * s.Pace;
        int lo = 0, hi = s.along.Length - 1;
        while (hi - lo > 1)
        {
            int mid = (lo + hi) / 2;
            if (s.along[mid] <= gone) lo = mid;
            else hi = mid;
        }
        return Vector2.Lerp(Flat(s.path[lo]), Flat(s.path[hi]), Mathf.InverseLerp(s.along[lo], s.along[hi], gone));
    }

    static bool OverMidnight(float from, float to, float day) => from < 0f && to > 0f || from < day && to > day;

    static bool OverMidnight(LiveStay s, float day) => OverMidnight(s.from, s.to, day);

    static void Read(LivePerson p, Vector2[] at)
    {
        Array.Fill(at, new Vector2(float.NaN, 0f));
        foreach (var s in p.stays)
            for (int k = Mathf.Max(0, Mathf.CeilToInt(s.from / Every)); k < at.Length && k * Every < s.to; k++) at[k] = s.Walks ? On(s, k * Every) : Vector2.Lerp(Flat(s.post.Approach), Flat(s.post.at), Mathf.Min(k * Every - s.from, s.to - k * Every) / VillageLife.Settles);
    }

    public static void Lay(List<LivePerson> people, float seconds, Func<Vector2, bool> free, Func<Vector2, float> ground, Func<int, bool> handedOver = null)
    {
        int n = Mathf.CeilToInt(seconds / Every) + 1;
        var where = new Vector2[people.Count][];
        for (int i = 0; i < people.Count; i++) Read(people[i], where[i] = new Vector2[n]);
        for (int time = 0; time < Times; time++)
            for (int i = 0; i < people.Count; i++)
            {
                bool moved = false;
                foreach (var s in people[i].stays)
                    if (s.Walks && !s.rides && !s.climbs && !OverMidnight(s, seconds) && Bent(s, i, where, free, ground, time == 0)) moved = true;
                if (moved) Read(people[i], where[i]);
            }
        for (int time = 0; time < 6; time++)
            for (int i = 0; i < people.Count; i++)
                for (int k = 0; k < people[i].stays.Count; k++)
                {
                    if (k > 1 || handedOver == null || !handedOver(i)) Waited(people[i], k, i, where, seconds);
                    Aside(people[i], k, i, where, free, ground, seconds);
                }
    }

    static int Touches(LiveStay s, int who, Vector2[][] where)
    {
        int n = 0;
        for (int k = Mathf.Max(0, Mathf.CeilToInt(s.from / Every)); k < where[who].Length && k * Every < s.to; k++)
        {
            var at = On(s, k * Every);
            for (int o = 0; o < where.Length; o++)
                if (o != who && (where[o][k] - at).sqrMagnitude < Least * Least) n++;
        }
        return n;
    }

    static Vector2 Meets(LiveStay s, int who, Vector2[][] where)
    {
        for (int k = Mathf.Max(0, Mathf.CeilToInt(s.from / Every)); k < where[who].Length && k * Every < s.to; k++)
        {
            var at = On(s, k * Every);
            for (int o = 0; o < where.Length; o++)
                if (o != who && (where[o][k] - at).sqrMagnitude < Least * Least) return at;
        }
        return Flat(s.path[0]);
    }

    static void Waited(LivePerson p, int k, int who, Vector2[][] where, float day)
    {
        LiveStay s = p.stays[k], before = k > 0 ? p.stays[k - 1] : null, first = before;
        if (!s.Walks || s.climbs || OverMidnight(s, day) || Touches(s, who, where) is not (> 0 and var least)) return;
        bool two = before is { Walks: true };
        if (two && OverMidnight(before, day)) return;
        if (two && (before.climbs || k < 2 || p.stays[k - 2].Walks)) return;
        if (two) first = p.stays[k - 2];
        float from = s.from, left = two ? before.from : from, best = 0f;
        var next = k + 1 < p.stays.Count && !p.stays[k + 1].Walks ? p.stays[k + 1] : null;
        float arrives = s.to, arrived = 0f;
        bool Crosses(float by, float then = 0f) => OverMidnight(from + by, arrives + then, day) || two && OverMidnight(left + by, from + by, day);
        void Late(float by, float then = 0f)
        {
            s.from = from + by;
            s.to = arrives + then;
            if (!two) return;
            before.from = left + by;
            before.to = from + by;
        }
        if (two) least += Touches(before, who, where);
        for (int w = 1; w <= Waits && least > 0; w++)
        {
            float by = 0.45f * ((w + 1) / 2) * (w % 2 == 1 ? 1f : -1f), later = from + by;
            if (later >= s.to || s.Metres / (s.to - later) > Fastest || first != null && left + by < first.from + 2f || first == null && later < 0f || Crosses(by)) continue;
            Late(by);
            int touches = Touches(s, who, where) + (two ? Touches(before, who, where) : 0);
            if (touches < least) (least, best) = (touches, by);
        }
        for (int w = 1; w <= Waits && least > 0 && next != null; w++)
        {
            float by = 0.45f * ((w + 1) / 2) * (w % 2 == 1 ? 1f : -1f);
            if (arrives + by > next.to - 8f || first != null && left + by < first.from + 2f || first == null && left + by < 0f || Crosses(by, by)) continue;
            Late(by, by);
            int touches = Touches(s, who, where) + (two ? Touches(before, who, where) : 0);
            if (touches < least) (least, best, arrived) = (touches, by, by);
        }
        Late(best, arrived);
        if (next != null) next.from = s.to;
        if (first != null) first.to = left + best;
        Read(p, where[who]);
    }

    static void Aside(LivePerson p, int k, int who, Vector2[][] where, Func<Vector2, bool> free, Func<Vector2, float> ground, float day)
    {
        var s = p.stays[k];
        if (!s.Walks || s.climbs || OverMidnight(s, day) || Touches(s, who, where) is not (> 0 and var least)) return;
        var (path, along) = (s.path, s.along);
        float from = s.from, best = from;
        var (bestPath, bestAlong) = (path, along);
        var contact = Meets(s, who, where);
        foreach (var (off, only) in Tried)
        {
            int last = path.Length - 1;
            var to = new Vector3[path.Length];
            var far = new float[path.Length];
            for (int i = 0; i <= last; i++)
            {
                to[i] = path[i];
                if (i > 0 && i < last)
                {
                    var way = (Flat(path[i + 1]) - Flat(path[i - 1])).normalized;
                    var at = Flat(path[i]) + new Vector2(way.y, -way.x) * (off * Mathf.Min(1f, Mathf.Min(i, last - i) * 0.5f) * (only ? Mathf.Exp(-(Flat(path[i]) - contact).sqrMagnitude) : 1f));
                    if (!free(at)) at = Vector2.Lerp(Flat(path[i]), at, 0.6f);
                    if (free(at)) to[i] = new Vector3(at.x, ground(at), at.y);
                }
                if (i > 0) far[i] = far[i - 1] + Mathf.Max(1e-3f, (to[i] - to[i - 1]).magnitude);
            }
            (s.path, s.along) = (to, far);
            foreach (float late in lates)
            {
                bool may = k > 0 && !p.stays[k - 1].Walks && from + late > p.stays[k - 1].from + 2f && s.to - from - late > 1f && far[last] / (s.to - from - late) < Fastest;
                if (late != 0f && (!may || OverMidnight(from + late, s.to, day))) continue;
                s.from = from + late;
                int touches = Touches(s, who, where);
                if (touches < least) (least, bestPath, bestAlong, best) = (touches, to, far, s.from);
            }
        }
        (s.path, s.along, s.from) = (bestPath, bestAlong, best);
        if (k > 0 && !p.stays[k - 1].Walks) p.stays[k - 1].to = best;
        Read(p, where[who]);
    }

    static readonly float[] lates = { 0f, 1f, -1f, 2f, -2f, 3.5f, -3.5f, 5f, -5f }, asides = { 0f, 0.2f, -0.2f, 0.35f, -0.35f, 0.5f, -0.5f, 0.75f, -0.75f, 1.05f, -1.05f };

    static IEnumerable<(float off, bool only)> Tried
    {
        get
        {
            foreach (bool only in new[] { false, true })
                foreach (float off in asides) yield return (off, only);
        }
    }

    static bool Bent(LiveStay s, int who, Vector2[][] where, Func<Vector2, bool> free, Func<Vector2, float> ground, bool first)
    {
        bool meets = false;
        for (int k = Mathf.Max(0, Mathf.CeilToInt(s.from / Every)); k < where[who].Length && k * Every < s.to && !meets; k++)
            for (int o = 0; o < where.Length && !meets; o++) meets = o != who && (where[o][k] - where[who][k]).sqrMagnitude < (Room - 0.08f) * (Room - 0.08f);
        if (!meets) return false;
        int parts = Mathf.Max(2, Mathf.CeilToInt(s.Metres / Step));
        var line = new Vector2[parts + 1];
        for (int k = 0; k <= parts; k++) line[k] = On(s, Mathf.Lerp(s.from, s.to, (float)k / parts));
        if (first)
            for (int k = parts - 1; k > 0; k--)
            {
                var way = (line[Mathf.Min(parts, k + 1)] - line[k - 1]).normalized;
                var right = line[k] + new Vector2(way.y, -way.x) * (KeepsRight * Mathf.Min(1f, Mathf.Min(k, parts - k) * 0.25f));
                if (free(right)) line[k] = right;
            }
        var was = (Vector2[])line.Clone();
        for (int again = 0; again < Settles; again++)
        {
            for (int k = 1; k < parts; k++)
            {
                float t = Mathf.Lerp(s.from, s.to, (float)k / parts);
                int near = Mathf.RoundToInt(t / Every);
                var way = (line[k + 1] - line[k - 1]).normalized;
                var side = new Vector2(way.y, -way.x);
                var push = Vector2.zero;
                for (int o = 0; o < where.Length; o++)
                {
                    if (o == who) continue;
                    for (int late = -2; late <= 2; late++)
                    {
                        int c = near + late;
                        if (c < 0 || c >= where[o].Length) continue;
                        var off = line[k] - where[o][c];
                        float d = off.magnitude;
                        if (!(d < Room)) continue;
                        float over = Vector2.Dot(off, side), to = Mathf.Abs(over) > 0.04f ? Mathf.Sign(over) : who > o ? 1f : -1f;
                        push += side * (to * (Room - d) * 0.45f);
                    }
                }
                if (push == Vector2.zero) continue;
                var next = line[k] + Vector2.ClampMagnitude(push, 0.35f);
                if ((next - was[k]).magnitude < Most && (free(next) || !free(line[k]))) line[k] = next;
            }
            for (int k = 1; k < parts; k++)
            {
                var smooth = Vector2.Lerp(line[k], (line[k - 1] + line[k + 1]) * 0.5f, again < Settles - 2 ? 0.3f : 0f);
                if (free(smooth) || !free(line[k])) line[k] = smooth;
            }
        }
        s.path = new Vector3[parts + 1];
        s.along = new float[parts + 1];
        for (int k = 0; k <= parts; k++)
        {
            s.path[k] = new Vector3(line[k].x, ground(line[k]), line[k].y);
            if (k > 0) s.along[k] = s.along[k - 1] + Mathf.Max(1e-3f, (s.path[k] - s.path[k - 1]).magnitude);
        }
        return true;
    }
}
