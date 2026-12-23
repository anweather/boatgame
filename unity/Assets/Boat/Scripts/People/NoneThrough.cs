using System;
using System.Collections.Generic;
using UnityEngine;

// Nobody walks through anybody (-village-weather): a place's whole day (VillageLife) looked through before it is lived, and wherever two bodies would be in one spot the one who walks sets out a little sooner or later, or bends round, over ground a body can stand on (WayGround). Worked out from the day alone, so every machine has the same day and nothing is sent; PeopleMakeWay is what is done for a player, on top of it. A child in a lap is let be (Held).
public sealed class NoneThrough
{
    public const float Tick = 0.1f, Apart = 0.46f, Wants = 0.5f, Clear = 0.14f, Knit = 0.25f, HighApart = 1.5f, Ramp = 1.3f, LapWithin = 0.5f, SoonestStay = 3f;
    public const int Rounds = 14;
    static readonly float[] bends = { 0.45f, -0.45f, 0.62f, -0.62f, 0.8f, -0.8f, 1.05f, -1.05f, 1.35f, -1.35f }, holds = { 0.6f, 1.6f, 3.2f };
    static readonly float[] nudges = { 0.12f, 0.22f, 0.34f, 0.48f };
    static readonly float[] shifts = { 0.6f, -0.6f, 1.1f, -1.1f, 1.7f, -1.7f, 2.4f, -2.4f, 3.2f, -3.2f, 4.2f, -4.2f, 5.5f, -5.5f, 7f, -7f, 9f, -9f };

    readonly VillageLife life;
    readonly WayGround ground;
    readonly List<LivePerson> people;
    readonly Vector3[][] at;
    readonly int ticks;
    readonly HashSet<(int, int)> held = new();
    static readonly Vector3 away = Vector3.down * 1e5f;

    public int Found { get; private set; }

    public int Left { get; private set; }

    public readonly List<string> left = new();

    NoneThrough(VillageLife life, WayGround ground, float seconds)
    {
        this.life = life;
        this.ground = ground;
        people = life.people;
        ticks = Mathf.CeilToInt(seconds / Tick);
        at = new Vector3[people.Count][];
        for (int i = 0; i < at.Length; i++)
        {
            at[i] = new Vector3[ticks];
            Stood(i, 0, ticks);
        }
    }

    public static NoneThrough Settle(VillageLife life, WayGround ground, float seconds, bool timed = false)
    {
        var all = new NoneThrough(life, ground, seconds);
        all.Laps();
        for (int round = 0; round < Rounds; round++)
        {
            var met = all.Met();
            if (round == 0) all.Found = met.Count;
            all.Left = met.Count;
            if (met.Count == 0) break;
            bool any = false;
            foreach (var m in met) any |= all.Mended(m, timed, round);
            if (!any) break;
        }
        var last = all.Met();
        all.Left = last.Count;
        foreach (var m in last) all.left.Add($"{all.people[m.a].name} and {all.people[m.b].name}, {m.least:0.00} m apart at {(m.from + m.to) / 2 * Tick:0.0} s");
        life.Again();
        return all;
    }

    public static bool Held(LivePerson a, LivePerson b, float t) => InLap(a, b, t) || InLap(b, a, t);

    static bool InLap(LivePerson holds, LivePerson child, float t)
    {
        if (holds.StayAt(t) is not { Walks: false } s || s.post.firstActWith != child.index) return false;
        return child.StayAt(t) is { Walks: false } c && c.post.place == s.post.place;
    }

    void Laps()
    {
        foreach (var p in people)
            foreach (var s in p.stays)
                if (!s.Walks && s.post.firstActWith >= 0) held.Add((Math.Min(p.index, s.post.firstActWith), Math.Max(p.index, s.post.firstActWith)));
    }

    bool Lap(int a, int b, int k)
    {
        if (!held.Contains((Math.Min(a, b), Math.Max(a, b)))) return false;
        float t = k * Tick;
        return Held(people[a], people[b], t) || Held(people[a], people[b], t - VillageLife.Settles) || Held(people[a], people[b], t + VillageLife.Settles);
    }

    void Stood(int i, int from, int to)
    {
        for (int k = Mathf.Max(0, from); k < Mathf.Min(ticks, to); k++) at[i][k] = life.PlaceAt(people[i], k * Tick) ?? away;
    }

    struct Meeting
    {
        public int a, b, from, to;
        public float least;
    }

    static float Off(Vector3 p, Vector3 q)
    {
        if (Mathf.Abs(p.y - q.y) > HighApart) return float.MaxValue;
        float x = p.x - q.x, z = p.z - q.z;
        return x * x + z * z;
    }

    List<Meeting> Met()
    {
        var met = new List<Meeting>();
        for (int a = 0; a < at.Length; a++)
            for (int b = a + 1; b < at.Length; b++)
            {
                var p = at[a];
                var q = at[b];
                for (int k = 0; k < ticks; k++)
                {
                    float d = Off(p[k], q[k]);
                    if (d >= Apart * Apart)
                    {
                        if (d < float.MaxValue && d > 25f) k += (int)Mathf.Min(40f, (MathF.Sqrt(d) - 4f) / 0.9f);
                        continue;
                    }
                    if (p[k].y < -1e4f || Lap(a, b, k)) continue;
                    var m = new Meeting { a = a, b = b, from = k, to = k, least = d };
                    while (k < ticks && Off(p[k], q[k]) < Apart * Apart && p[k].y > -1e4f)
                    {
                        m.least = Mathf.Min(m.least, Off(p[k], q[k]));
                        m.to = k++;
                    }
                    m.least = MathF.Sqrt(m.least);
                    met.Add(m);
                }
            }
        met.Sort((x, y) => x.from != y.from ? x.from.CompareTo(y.from) : (x.a * 100 + x.b).CompareTo(y.a * 100 + y.b));
        return met;
    }

    int WalkBy(int i, float t)
    {
        var s = people[i].stays;
        int best = -1;
        float near = people[i].StayAt(t) is { Walks: false } now && now.post.Rings ? VillageLife.Joins + 3f : 4f * VillageLife.Settles;
        for (int k = 0; k < s.Count; k++)
        {
            if (!s[k].Walks || s[k].rides || s[k].backward) continue;
            float off = t < s[k].from ? s[k].from - t : t > s[k].to ? t - s[k].to : 0f;
            if (off < near) (best, near) = (k, off);
        }
        return best;
    }

    bool Mended(Meeting m, bool timed, int round)
    {
        float t = (m.from + m.to) * 0.5f * Tick;
        if (!Still(m)) return true;
        int wa = WalkBy(m.a, t), wb = WalkBy(m.b, t);
        bool first = wb < 0 || wa >= 0 && (round & 1) == 0 && people[m.a].stays[wa].from >= people[m.b].stays[wb].from || wa >= 0 && (round & 1) == 1 && people[m.a].stays[wa].from < people[m.b].stays[wb].from;
        foreach (bool mine in new[] { first, !first })
        {
            int who = mine ? m.a : m.b, walk = mine ? wa : wb;
            if (walk >= 0 && Tried(who, walk, t, m.least, timed)) return true;
        }
        return Nudged(m.a, m.b, t) || Nudged(m.b, m.a, t);
    }

    bool Nudged(int who, int from, float t)
    {
        if (people[who].StayAt(t) is not { Walks: false } s || s.post.Rings || s.post.stool || s.post.firstActWith >= 0 || s.post.posture is Posture.Seat or Posture.Own) return false;
        int k = Mathf.Clamp(Mathf.RoundToInt(t / Tick), 0, ticks - 1), lo = Mathf.FloorToInt((s.from - 2f) / Tick), hi = Mathf.CeilToInt((s.to + 2f) / Tick);
        if (at[from][k].y < -1e4f) return false;
        var was = s.post;
        float best = Score(who, lo, hi);
        LivePost found = null;
        for (int a = 0; a < 12; a++)
            foreach (float by in nudges)
            {
                var to = was.at + new Vector3(Mathf.Sin(a * Mathf.PI / 6f), 0f, Mathf.Cos(a * Mathf.PI / 6f)) * by;
                var flat = new Vector2(to.x, to.z);
                if (ground != null && ground.Clear(flat) < Clear && ground.Clear(flat) < ground.Clear(new Vector2(was.at.x, was.at.z)) - 0.02f) continue;
                s.post = was.At(to);
                float score = Score(who, lo, hi) + by * 0.02f;
                if (score < best - 1e-3f) (best, found) = (score, s.post);
            }
        s.post = found ?? was;
        if (found == null) return false;
        Stood(who, lo, hi);
        return true;
    }

    bool Still(Meeting m)
    {
        for (int k = m.from; k <= m.to; k++)
            if (Off(at[m.a][k], at[m.b][k]) < Apart * Apart && !Lap(m.a, m.b, k)) return true;
        return false;
    }

    bool Tried(int who, int walk, float t, float least, bool timed)
    {
        var stays = people[who].stays;
        var s = stays[walk];
        LiveStay before = walk > 0 ? stays[walk - 1] : null, after = walk + 1 < stays.Count ? stays[walk + 1] : null;
        bool joinedBefore = before != null && before.to > s.from - 0.05f, joinedAfter = after != null && after.from < s.to + 0.05f;
        float reach = Mathf.Max(9f, 0f) + VillageLife.Joins, lo = s.from - reach, hi = s.to + reach;
        int from = Mathf.FloorToInt(lo / Tick), to = Mathf.CeilToInt(hi / Tick);
        var was = (s.from, s.to, before: before?.to ?? 0f, after: after?.from ?? 0f, s.path, s.along);
        (float score, Action does) best = (Score(who, from, to), null);
        void Undone()
        {
            (s.from, s.to, s.path, s.along) = (was.from, was.to, was.path, was.along);
            if (before != null) before.to = was.before;
            if (after != null) after.from = was.after;
        }
        bool Weigh(Action does, float costs)
        {
            does();
            float score = Score(who, from, to) + costs * 0.002f;
            Undone();
            if (score < best.score - 1e-4f) best = (score, does);
            return score < 0.05f;
        }
        bool done = false;
        if (s.Metres > 1.2f)
        {
            float middle = Mathf.Clamp((t - s.from) * s.Pace, 0f, s.Metres);
            foreach (float hold in holds)
            {
                foreach (float off in bends)
                {
                    if (done) break;
                    if (Bent(was.path, was.along, middle, hold, off) is not { } bent) continue;
                    done = Weigh(() => (s.path, s.along) = bent, Mathf.Abs(off) + hold * 0.2f);
                }
                if (done) break;
            }
        }
        if (!done && !timed)
            foreach (float by in shifts)
            {
                if (joinedBefore && (before.Walks || before.to + by - before.from < SoonestStay) || joinedAfter && (after.Walks || after.to - after.from - by < SoonestStay)) continue;
                if (!joinedBefore && before != null && s.from + by < before.to || !joinedAfter && after != null && s.to + by > after.from) continue;
                if (Weigh(() =>
                    {
                        s.from = was.from + by;
                        s.to = was.to + by;
                        if (joinedBefore) before.to = was.before + by;
                        if (joinedAfter) after.from = was.after + by;
                    }, 1f + Mathf.Abs(by))) break;
            }
        if (best.does == null) return false;
        best.does();
        Stood(who, from, to);
        return true;
    }

    float Score(int who, int from, int to)
    {
        float sum = 0f;
        for (int k = Mathf.Max(0, from); k < Mathf.Min(ticks, to); k++)
        {
            if (life.PlaceAt(people[who], k * Tick) is not { } p) continue;
            for (int j = 0; j < at.Length; j++)
            {
                if (j == who) continue;
                float d = Off(p, at[j][k]);
                if (d >= Wants * Wants || Lap(who, j, k)) continue;
                d = MathF.Sqrt(d);
                sum += (d < Apart ? 1f : 0f) + (Wants - d) * 0.2f;
            }
        }
        return sum;
    }

    (Vector3[] path, float[] along)? Bent(Vector3[] path, float[] along, float middle, float hold, float off)
    {
        float all = along[along.Length - 1], lo = middle - hold - Ramp, hi = middle + hold + Ramp;
        var made = new List<Vector3>();
        int seg = 0;
        void Put(float d)
        {
            while (seg < along.Length - 2 && along[seg + 1] < d) seg++;
            float len = along[seg + 1] - along[seg], u = len > 1e-5f ? (d - along[seg]) / len : 0f;
            var p = Vector3.Lerp(path[seg], path[seg + 1], u);
            float m = Mathf.Abs(d - middle), ends = Mathf.Min(1f, Mathf.Min(d, all - d) / Ramp), share = PersonTurns.Soft((hold + Ramp - m) / Ramp) * PersonTurns.Soft(ends);
            if (share > 0f)
            {
                var way = Heading(path, along, d);
                p += new Vector3(way.y, 0f, -way.x) * (off * share);
                if (ground != null) p.y = ground.Floor(new Vector2(p.x, p.z), p.y);
            }
            made.Add(p);
        }
        int next = 0;
        for (; next < along.Length && along[next] < lo; next++) made.Add(path[next]);
        for (float d = Mathf.Max(0f, lo); d < Mathf.Min(all, hi); d += Knit)
        {
            Put(d);
            if (ground == null) continue;
            var p = made[^1];
            var q = new Vector2(p.x, p.z);
            if (ground.Clear(q) < Clear && ground.Clear(q) < ground.Clear(Flat(path, along, d)) - 0.02f) return null;
        }
        for (; next < along.Length; next++)
            if (along[next] > hi) made.Add(path[next]);
        if (hi >= all) made.Add(path[path.Length - 1]);
        if (made.Count < 2) return null;
        var lens = new float[made.Count];
        for (int i = 1; i < lens.Length; i++) lens[i] = lens[i - 1] + new Vector2(made[i].x - made[i - 1].x, made[i].z - made[i - 1].z).magnitude;
        return lens[^1] < 0.05f ? null : (made.ToArray(), lens);
    }

    static Vector2 Flat(Vector3[] path, float[] along, float d)
    {
        int i = 0;
        while (i < along.Length - 2 && along[i + 1] < d) i++;
        float len = along[i + 1] - along[i];
        var p = Vector3.Lerp(path[i], path[i + 1], len > 1e-5f ? (d - along[i]) / len : 0f);
        return new Vector2(p.x, p.z);
    }

    static Vector2 Heading(Vector3[] path, float[] along, float d)
    {
        var way = Flat(path, along, Mathf.Min(along[along.Length - 1], d + 0.5f)) - Flat(path, along, Mathf.Max(0f, d - 0.5f));
        return way.sqrMagnitude < 1e-8f ? Vector2.up : way.normalized;
    }
}
