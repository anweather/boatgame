using System;
using System.Collections.Generic;
using UnityEngine;

// Nobody walks through anybody (-village-weather): a place's whole day (VillageLife) looked through before it is lived, and wherever two bodies would be in one spot the one who walks sets out a little sooner or later, or bends round, over ground a body can stand on (WayGround); a seat is come to once whoever sat there has gone, one who only stands steps aside while another goes by, though not out from under the roof they shelter under (LivePost.keepsWithin), and where two would still touch one of them goes well sooner or later and the rest is looked through again. Worked out from the day alone, so every machine has the same day and nothing is sent; PeopleMakeWay is what is done for a player, on top of it. A child in a lap is let be (Held).
public sealed class NoneThrough
{
    public const float Tick = 0.1f, Apart = 0.5f, Wants = 0.55f, Clear = 0.14f, Knit = 0.25f, HighApart = 1.5f, Ramp = 1.3f, WouldTouch = 0.44f, LapWithin = 0.5f, SoonestStay = 3f;
    public const float Farthest = 23f;
    public const int Rounds = 40, StuckFrom = 3, WideFrom = 7, Tries = 16;
    public const float HandsOver = 1.5f, StepSeconds = 0.6f, StepsEarly = 0.3f;
    static readonly float[] bends = { 0.45f, -0.45f, 0.62f, -0.62f, 0.8f, -0.8f, 1.05f, -1.05f, 1.35f, -1.35f, 1.7f, -1.7f, 2.2f, -2.2f, 2.8f, -2.8f }, holds = { 0.6f, 1.6f, 3.2f };
    static readonly float[] stretches = { 0.7f, -0.7f, 1.4f, -1.4f, 2.4f, -2.4f, 4f, -4f };
    static readonly float[] along = { 0f, -0.5f, 0.5f, -1.2f, 1.2f, -2.4f, 2.4f }, ramps = { Ramp, 0.7f }, shortHolds = { 0.15f, 0.6f }, slight = { 0.12f, -0.12f, 0.2f, -0.2f, 0.3f, -0.3f, 0.45f, -0.45f, 0.62f, -0.62f };
    static readonly float[] others = { 7f, 7f, -7f, -7f, 12f, 12f, -12f, -12f };
    static readonly float[] nudges = { 0.12f, 0.22f, 0.34f, 0.48f, 0.66f, 0.86f };
    static readonly float[] shifts = { 0.6f, -0.6f, 1.1f, -1.1f, 1.7f, -1.7f, 2.4f, -2.4f, 3.2f, -3.2f, 4.2f, -4.2f, 5.5f, -5.5f, 7f, -7f, 9f, -9f, 12f, -12f, 16f, -16f, 22f, -22f };

    readonly VillageLife life;
    readonly WayGround ground;
    readonly List<LivePerson> people;
    readonly Vector3[][] at;
    readonly int ticks;
    Func<float, float, float, bool> may;
    Func<Vector3, bool> sheltered;
    readonly HashSet<(int, int)> held = new();
    readonly HashSet<LiveStay> steps = new();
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

    public static NoneThrough Settle(VillageLife life, WayGround ground, float seconds, Func<float, float, float, bool> may = null, bool timed = false, Func<Vector3, bool> sheltered = null)
    {
        var all = new NoneThrough(life, ground, seconds) { may = may, sheltered = sheltered };
        all.Laps();
        var met = all.Met();
        all.Found = met.Count;
        met = all.Parted(met, timed, 0);
        if (!timed) met = all.Unsettled(met);
        all.Left = met.Count;
        foreach (var m in met) all.left.Add($"{all.Told(m.a, m)} and {all.Told(m.b, m)}, {m.least:0.00} m apart at {(m.from + m.to) / 2 * Tick:0.0} s");
        life.Again();
        return all;
    }

    List<Meeting> Parted(List<Meeting> met, bool timed, int from)
    {
        for (int round = from; round < Rounds && met.Count > 0; round++)
        {
            bool any = false;
            foreach (var m in met) any |= Mended(m, timed, round);
            met = Met();
            if (!any && round > WideFrom) break;
        }
        return met;
    }

    static float PartOf(List<Meeting> met)
    {
        float sum = 0f;
        foreach (var m in met) sum += 0.1f + Apart - m.least;
        return sum;
    }

    List<Meeting> Unsettled(List<Meeting> met)
    {
        for (int k = 0; k < Tries; k++)
        {
            var close = met.FindAll(x => x.least < WouldTouch);
            if (close.Count == 0) break;
            var kept = Kept();
            var m = close[k / others.Length % close.Count];
            float t = (m.from + m.to) * 0.5f * Tick;
            int who = k % 2 == 0 ? m.a : m.b, walk = WalkBy(who, t);
            if (walk < 0 || !Late(who, walk, others[k % others.Length])) continue;
            var now = Parted(Met(), false, StuckFrom);
            if (PartOf(now) < PartOf(met)) met = now;
            else Put(kept);
        }
        return met;
    }

    bool Late(int who, int walk, float by)
    {
        var stays = people[who].stays;
        var s = stays[walk];
        LiveStay before = walk > 0 ? stays[walk - 1] : null, after = walk + 1 < stays.Count ? stays[walk + 1] : null;
        if (before == null || after == null || before.Walks || after.Walks || before.to < s.from - 0.05f || after.from > s.to + 0.05f) return false;
        if (before.to + by - before.from < SoonestStay || after.to - after.from - by < SoonestStay || may != null && !may(s.from, s.to, by)) return false;
        (before.to, s.from, s.to, after.from) = (before.to + by, s.from + by, s.to + by, after.from + by);
        Stood(who, 0, ticks);
        return true;
    }

    List<(LiveStay stay, float from, float to, LivePost post, Vector3[] path, float[] along)>[] Kept()
    {
        var kept = new List<(LiveStay, float, float, LivePost, Vector3[], float[])>[people.Count];
        for (int i = 0; i < kept.Length; i++) kept[i] = people[i].stays.ConvertAll(s => (s, s.from, s.to, s.post, s.path, s.along));
        return kept;
    }

    void Put(List<(LiveStay stay, float from, float to, LivePost post, Vector3[] path, float[] along)>[] kept)
    {
        for (int i = 0; i < kept.Length; i++)
        {
            people[i].stays.Clear();
            foreach (var (stay, from, to, post, path, along) in kept[i])
            {
                (stay.from, stay.to, stay.post, stay.path, stay.along) = (from, to, post, path, along);
                people[i].stays.Add(stay);
            }
            Stood(i, 0, ticks);
        }
    }

    string Told(int who, Meeting m)
    {
        float t = (m.from + m.to) / 2 * Tick;
        var s = people[who].StayAt(t);
        return $"{people[who].name} ({(s == null ? "in" : s.Walks ? $"{s.going} {s.Metres:0.0} m, {s.from:0.0} to {s.to:0.0}" : $"{s.post.posture} at {s.post.place}, {s.from:0.0} to {s.to:0.0}")})";
    }

    public const float Slower = 0.72f, Faster = 1.35f;
    readonly Dictionary<LiveStay, float> paces = new();

    float Usual(LiveStay s)
    {
        if (!paces.TryGetValue(s, out float pace)) paces[s] = pace = s.Pace;
        return pace;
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

    int WalkBy(int i, float t, float within = 0f)
    {
        var s = people[i].stays;
        int best = -1;
        float near = people[i].StayAt(t) is { Walks: false } now && now.post.Rings ? VillageLife.Joins + 3f : 4f * VillageLife.Settles;
        near = Mathf.Max(near, within);
        for (int k = 0; k < s.Count; k++)
        {
            if (!s[k].Walks || s[k].rides || s[k].backward || steps.Contains(s[k])) continue;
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
            if (walk >= 0 && Tried(who, walk, t, round, timed)) return true;
        }
        return Nudged(m.a, m.b, t) || Nudged(m.b, m.a, t) || StepsAside(m.a, m) || StepsAside(m.b, m) || HandedOver(m, t, round, timed);
    }

    bool StepsAside(int who, Meeting m)
    {
        float t = (m.from + m.to) * 0.5f * Tick, goes = m.from * Tick - StepsEarly, back = m.to * Tick + StepsEarly;
        if (people[who].StayAt(t) is not { Walks: false } s || s.post.Rings || s.post.roofed || s.post.stool || s.post.firstActWith >= 0 || s.post.posture != Posture.Stand) return false;
        if (goes - StepSeconds - s.from < SoonestStay || s.to - back - StepSeconds < SoonestStay) return false;
        var stays = people[who].stays;
        var was = s.post;
        int k = stays.IndexOf(s), lo = Mathf.FloorToInt((goes - 1f) / Tick), hi = Mathf.CeilToInt((back + 1f) / Tick);
        float to = s.to, best = Score(who, lo, hi);
        List<LiveStay> found = null;
        for (int a = 0; a < 12; a++)
            foreach (float by in nudges)
            {
                var aside = was.at + new Vector3(Mathf.Sin(a * Mathf.PI / 6f), 0f, Mathf.Cos(a * Mathf.PI / 6f)) * by;
                if (!Stands(was.at, aside) || !KeepsDry(was, aside)) continue;
                var parts = new List<LiveStay> { Step(was, was.at, aside, goes - StepSeconds), new() { from = goes, to = back, post = was.At(aside) }, Step(was, aside, was.at, back), new() { from = back + StepSeconds, to = to, post = was } };
                s.to = goes - StepSeconds;
                stays.InsertRange(k + 1, parts);
                float score = Score(who, lo, hi) + by * 0.02f;
                stays.RemoveRange(k + 1, parts.Count);
                s.to = to;
                if (score < best - 1e-3f) (best, found) = (score, parts);
            }
        if (found == null) return false;
        s.to = goes - StepSeconds;
        stays.InsertRange(k + 1, found);
        steps.Add(found[0]);
        steps.Add(found[2]);
        Stood(who, lo, hi);
        return true;
    }

    bool KeepsDry(LivePost post, Vector3 to) => sheltered == null || !post.place.StartsWith("under roof") || sheltered(to) || !sheltered(post.at);

    bool Stands(Vector3 was, Vector3 to)
    {
        if (ground == null) return true;
        float clear = ground.Clear(new Vector2(to.x, to.z));
        return clear >= Clear || clear >= ground.Clear(new Vector2(was.x, was.z)) - 0.02f;
    }

    static LiveStay Step(LivePost post, Vector3 a, Vector3 b, float from)
    {
        float metres = new Vector2(b.x - a.x, b.z - a.z).magnitude;
        return new LiveStay { from = from, to = from + StepSeconds, path = new[] { a, b }, along = new[] { 0f, metres }, backward = (b.x - a.x) * post.heading.x + (b.z - a.z) * post.heading.y < 0f };
    }

    bool HandedOver(Meeting m, float t, int round, bool timed)
    {
        float lasts = (m.to - m.from) * Tick;
        if (timed || lasts < HandsOver) return false;
        foreach (int who in new[] { m.a, m.b })
        {
            int walk = WalkBy(who, t, lasts * 0.5f + 2f * VillageLife.Settles);
            if (walk >= 0 && Tried(who, walk, t, round, false, lasts)) return true;
        }
        return false;
    }

    bool Nudged(int who, int from, float t)
    {
        if (people[who].StayAt(t) is not { Walks: false } s || s.post.Rings || s.post.stool || s.post.firstActWith >= 0 || s.post.posture is Posture.Seat or Posture.Own) return false;
        int k = Mathf.Clamp(Mathf.RoundToInt(t / Tick), 0, ticks - 1);
        if (at[from][k].y < -1e4f) return false;
        var stays = people[who].stays;
        var was = s.post;
        int a0 = stays.IndexOf(s), a1 = a0;
        while (a0 > 0 && stays[a0 - 1].post == was) a0--;
        while (a1 + 1 < stays.Count && stays[a1 + 1].post == was) a1++;
        LiveStay comes = a0 > 0 && stays[a0 - 1].Walks ? stays[a0 - 1] : null, goes = a1 + 1 < stays.Count && stays[a1 + 1].Walks ? stays[a1 + 1] : null;
        float farthest = a0 > 0 && comes == null || a1 + 1 < stays.Count && goes == null ? 0.35f : 1f;
        if (comes is { rides: true } || goes is { rides: true }) return false;
        var (inTo, inAlong, outTo, outAlong) = (comes?.path, comes?.along, goes?.path, goes?.along);
        int lo = Mathf.FloorToInt(((comes ?? stays[a0]).from - 2f) / Tick), hi = Mathf.CeilToInt(((goes ?? stays[a1]).to + 2f) / Tick);
        void Put(LivePost post)
        {
            for (int n = a0; n <= a1; n++) stays[n].post = post;
            var by = post.at - was.at;
            if (comes != null) (comes.path, comes.along) = post == was ? (inTo, inAlong) : Ended(inTo, by, true);
            if (goes != null) (goes.path, goes.along) = post == was ? (outTo, outAlong) : Ended(outTo, by, false);
        }
        float best = Score(who, lo, hi);
        LivePost found = null;
        for (int a = 0; a < 12; a++)
            foreach (float by in nudges)
            {
                if (by > farthest) break;
                var to = was.at + new Vector3(Mathf.Sin(a * Mathf.PI / 6f), 0f, Mathf.Cos(a * Mathf.PI / 6f)) * by;
                var flat = new Vector2(to.x, to.z);
                if (!was.Holds(flat) || !KeepsDry(was, to)) continue;
                if (ground != null && by > 0.4f && ground.Clear(flat) < Clear || ground != null && ground.Clear(flat) < Clear && ground.Clear(flat) < ground.Clear(new Vector2(was.at.x, was.at.z)) - 0.02f) continue;
                var post = was.At(to);
                Put(post);
                float score = Score(who, lo, hi) + by * 0.02f;
                if (score < best - 1e-3f) (best, found) = (score, post);
            }
        Put(found ?? was);
        if (found == null) return false;
        Stood(who, lo, hi);
        return true;
    }

    static (Vector3[] path, float[] along) Ended(Vector3[] path, Vector3 by, bool last)
    {
        var made = (Vector3[])path.Clone();
        int n = made.Length, over = Mathf.Min(3, n - 1);
        for (int k = 0; k <= over; k++) made[last ? n - 1 - k : k] += by * (1f - k / (float)(over + (n > over + 1 ? 1 : 0) + 1e-4f));
        var along = new float[n];
        for (int k = 1; k < n; k++) along[k] = along[k - 1] + Mathf.Max(1e-3f, new Vector2(made[k].x - made[k - 1].x, made[k].z - made[k - 1].z).magnitude);
        return (made, along);
    }

    bool Still(Meeting m)
    {
        for (int k = m.from; k <= m.to; k++)
            if (Off(at[m.a][k], at[m.b][k]) < Apart * Apart && !Lap(m.a, m.b, k)) return true;
        return false;
    }

    bool Tried(int who, int walk, float t, int round, bool timed, float lasts = 0f)
    {
        var stays = people[who].stays;
        var s = stays[walk];
        LiveStay before = walk > 0 ? stays[walk - 1] : null, after = walk + 1 < stays.Count ? stays[walk + 1] : null;
        bool joinedBefore = before != null && before.to > s.from - 0.05f, joinedAfter = after != null && after.from < s.to + 0.05f;
        float reach = Farthest + lasts + VillageLife.Joins, lo = s.from - reach, hi = s.to + reach;
        int from = Mathf.FloorToInt(lo / Tick), to = Mathf.CeilToInt(hi / Tick);
        var was = (s.from, s.to, before: before?.to ?? 0f, after: after?.from ?? 0f, s.path, s.along);
        (float score, Action does) best = (Score(who, from, to), null);
        void Undone()
        {
            (s.from, s.to, s.path, s.along) = (was.from, was.to, was.path, was.along);
            if (before != null) before.to = was.before;
            if (after != null) after.from = was.after;
        }
        bool Shifts(float by)
        {
            if (may != null && !may(was.from, was.to, by)) return false;
            if (joinedBefore && (before.Walks || was.before + by - before.from < SoonestStay) || joinedAfter && (after.Walks || after.to - was.after - by < SoonestStay)) return false;
            return (joinedBefore || before == null || was.from + by >= was.before) && (joinedAfter || after == null || was.to + by <= was.after);
        }
        void Shifted(float by)
        {
            s.from = was.from + by;
            s.to = was.to + by;
            if (joinedBefore) before.to = was.before + by;
            if (joinedAfter) after.from = was.after + by;
        }
        bool Weigh(Action does, float costs)
        {
            does();
            float score = Score(who, from, to) + costs * 0.002f;
            Undone();
            if (score < best.score - 1e-4f) best = (score, does);
            return score < 0.06f;
        }
        float usual = Usual(s), most = Mathf.Max(usual * Faster * (s.to - s.from), s.Metres + 0.05f);
        bool done = false;
        bool Slight()
        {
            float met = (t - was.from) * s.Pace;
            foreach (float ramp in ramps)
                foreach (float a in along)
                    foreach (float off in slight)
                        foreach (float hold in shortHolds)
                            if (Bent(was.path, was.along, Mathf.Clamp(met + a, 0f, s.Metres), hold, off, most, ramp) is { } bent && Weigh(() => (s.path, s.along) = bent, Mathf.Abs(off))) return true;
            return false;
        }
        if (s.Metres > 1.2f)
        {
            float middle = Mathf.Clamp((t - s.from) * s.Pace, 0f, s.Metres);
            foreach (float hold in holds)
            {
                foreach (float off in bends)
                {
                    if (done) break;
                    if (Bent(was.path, was.along, middle, hold, off, most) is not { } bent) continue;
                    done = Weigh(() => (s.path, s.along) = bent, Mathf.Abs(off) + hold * 0.2f);
                }
                if (done) break;
            }
        }
        if (!done && !timed)
            foreach (float by in lasts > 0f ? Past(lasts) : shifts)
            {
                if (Shifts(by) && Weigh(() => Shifted(by), 1f + Mathf.Abs(by))) break;
            }
        if (!done && s.Metres > 4f)
            foreach (float by in stretches)
            {
                float pace = s.Metres / Mathf.Max(0.1f, was.to + by - was.from);
                if (pace < usual * Slower || pace > usual * Faster || may != null && !may(s.from, s.to, by)) continue;
                if (joinedAfter ? after.Walks || after.to - after.from - by < SoonestStay : after != null && s.to + by > after.from) continue;
                if (Weigh(() =>
                    {
                        s.to = was.to + by;
                        if (joinedAfter) after.from = was.after + by;
                    }, 1.5f + Mathf.Abs(by))) break;
            }
        if (!done && round >= WideFrom && best.score > 0.5f && s.Metres > 1.2f) done = Slight();
        if (!done && round >= StuckFrom && !timed && best.score > 0.5f && s.Metres > 1.2f)
        {
            float middle = Mathf.Clamp((t - s.from) * s.Pace, 0f, s.Metres);
            foreach (float off in bends)
                foreach (float hold in holds)
                {
                    if (Bent(was.path, was.along, middle, hold, off, most) is not { } bent) continue;
                    for (int k = 0; k < 14 && !done; k++)
                    {
                        float by = shifts[k];
                        if (!Shifts(by)) continue;
                        done = Weigh(() =>
                        {
                            (s.path, s.along) = bent;
                            Shifted(by);
                        }, 2f + Mathf.Abs(by) + Mathf.Abs(off));
                    }
                }
        }
        if (best.does == null) return false;
        best.does();
        Stood(who, from, to);
        return true;
    }

    static float[] Past(float lasts)
    {
        var by = new float[shifts.Length];
        for (int k = 0; k < by.Length; k++) by[k] = shifts[k] + Mathf.Sign(shifts[k]) * lasts;
        return by;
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

    (Vector3[] path, float[] along)? Bent(Vector3[] path, float[] along, float middle, float hold, float off, float most, float ramp = Ramp)
    {
        float all = along[along.Length - 1], lo = middle - hold - ramp, hi = middle + hold + ramp;
        var made = new List<Vector3>();
        int seg = 0;
        void Put(float d)
        {
            while (seg < along.Length - 2 && along[seg + 1] < d) seg++;
            float len = along[seg + 1] - along[seg], u = len > 1e-5f ? (d - along[seg]) / len : 0f;
            var p = Vector3.Lerp(path[seg], path[seg + 1], u);
            float m = Mathf.Abs(d - middle), ends = Mathf.Min(1f, Mathf.Min(d, all - d) / ramp), share = PersonTurns.Soft((hold + ramp - m) / ramp) * PersonTurns.Soft(ends);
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
        return lens[^1] < 0.05f || lens[^1] > most ? null : (made.ToArray(), lens);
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
