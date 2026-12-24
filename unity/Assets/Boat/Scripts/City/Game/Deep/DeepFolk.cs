using System.Collections.Generic;
using UnityEngine;

// What the people of the city under the sea do as the day goes (brief 361), as on its page (tools/deep-page/page/lives.js): at their work by day and tied to a kelp by night, their places changed only while nobody looks; carriers on errands, two who quarrel by turns, children through their hoops, somebody feeding the lamps at dusk, the herd's driver in the morning, and those the currents carry; one who is come near turns, is glad and greets. In the reef's own metres.
public sealed class DeepFolk
{
    public const string Asleep = "asleep, wrapped in a leaf", Swimming = "swimming", Greeting = "greeting", Still = "hanging still", Bell = "holding out a bell", Load = "carrying a load";
    const int Head = PersonBones.Head;
    public const float FolkTo = 60f, LooksTo = 5f, MeetsAt = 2.4f, AwaitsAt = 5f, SeenTo = 28f, Pace = 1.9f, Middle = 0.55f;

    static readonly Vector3[] Pasture = { new(49f, -8.4f, -40f), new(47f, -5.4f, -35.5f), new(44f, -7.4f, -27f), new(37f, -7.7f, -18f), new(26f, -7.7f, -15.5f) };

    readonly DeepFolkKept kept;
    readonly DeepCast cast;
    readonly DeepSolid solid;
    readonly float[] longs;
    DeepPerson met, grower, herder;
    readonly DeepHands hands = new();
    readonly System.Func<Vector3, Vector3, bool> sees;

    public readonly List<DeepPerson> about = new();
    public ThirdFolk third;

    public DeepPerson Met => met;

    public DeepHands Hands => hands;

    public DeepFolk(DeepFolkKept kept, DeepSolid solid, System.Func<Vector3, Vector3, bool> sees = null)
    {
        this.sees = sees ?? ((a, b) => solid.Clear(a, b, DeepHands.Room));
        (this.kept, cast, this.solid) = (kept, kept.cast, solid);
        foreach (var some in new[] { cast.souls, cast.carried, cast.playing, cast.walking, new[] { cast.feeder, cast.driver, cast.helper } }) foreach (var p in some) p.Begins();
        longs = new float[solid.lines.Length];
        for (int l = 0; l < longs.Length; l++) for (int i = 0; i + 1 < solid.lines[l].Length; i++) longs[l] += Vector3.Distance(solid.lines[l][i], solid.lines[l][i + 1]);
        foreach (var p in cast.souls)
        {
            if (p.pose == DeepPose.QuarrelsGrower) grower = p;
            if (p.pose == DeepPose.QuarrelsHerder) herder = p;
        }
    }

    DeepFolkKept.Build Of(DeepPerson p) => kept.builds[p.build];

    void Does(DeepPerson p, string act, float over = 0.7f) => p.Does(Of(p).Of(act), over);

    public void Raises(bool raised, int evening, float h, bool storm, Vector3 eye, Vector3 way, float dt)
    {
        if (hands.Whom is { } w && (w.asleep || Vector3.Distance(w.now.at + Vector3.up, eye) > DeepHands.KeepsTo)) hands.LetsGo();
        if (hands.Raised(raised) && DeepHands.Meant(about, eye, way, p => !Of(p).ours && p.usual != DeepFeeling.Angry && System.Array.IndexOf(cast.souls, p) >= 0 && sees(eye, p.now.at + Vector3.up * Of(p).eyeHigh)) is { } meant) hands.Answers(meant);
        hands.Goes(raised, evening, h, storm, hands.Whom != null ? Of(hands.Whom).name : "", dt);
    }

    void Signs(DeepPerson p)
    {
        if (hands.Whom != p) return;
        if (hands.Says is not { } s)
        {
            if (!p.sits) Does(p, hands.Greets ? Greeting : Still, 0.6f);
            p.feels = hands.Greets ? DeepFeeling.Glad : DeepFeeling.Calm;
            p.gazes = null;
            return;
        }
        p.feels = s.feels;
        if (!p.sits) Does(p, s.act, 0.5f);
        p.gazes = s.up > 0f ? p.now.at + Vector3.up * 9f + Turned(p.now) * Vector3.forward * 4f : null;
    }

    public static bool Night(float h) => h > 0.8f || h < -0.86f;

    public void Goes(float time, float dt, float h, Vector3 eye, Vector3 way)
    {
        about.Clear();
        foreach (var p in cast.souls)
        {
            if (p.away) continue;
            Sleeps(p, h, eye, way);
            if (p.hasErrand && !p.asleep) Runs(p, time);
            about.Add(p);
        }
        Quarrels(time);
        for (int i = 0; i < cast.carried.Length; i++)
        {
            if (Mathf.Abs(h) > 0.8f && i >= 7) break;
            Carried(cast.carried[i], time);
            about.Add(cast.carried[i]);
        }
        Busy(time, h);
        third?.Goes(dt, eye, about);
        foreach (var p in about) p.far = Vector3.Distance(p.now.at + Vector3.up, eye);
        Meets(eye, dt);
        foreach (var p in about) if (p.far < FolkTo) Lives(p, eye, dt);
    }

    void Lives(DeepPerson p, Vector3 eye, float dt)
    {
        p.Goes(dt);
        float turn = 0f, up = 0f;
        string act = Of(p).clips[p.act].act;
        var other = p == grower ? herder : p == herder ? grower : null;
        bool looks = !p.asleep && Mathf.Abs(p.now.tilt) < 0.9f && act != Swimming && act != "darting" && act != "turning" && !p.keeps && (other != null || p.gazes != null || p.far < LooksTo);
        if (looks)
        {
            var to = Quaternion.Inverse(Turned(p.now)) * ((other != null ? other.now.at + Vector3.up * (Of(other).height * 0.92f) : p.gazes ?? eye) - p.now.at) - Vector3.up * Of(p).eyeHigh;
            int row = (int)DeepFolkTold.Rows(Of(p).clips[p.act], p.time).x;
            var faces = kept.Joint(Of(p), row, Head, Vector3.forward) - kept.Joint(Of(p), row, Head, Vector3.zero);
            turn = Mathf.Atan2(to.x, to.z) - Mathf.Atan2(faces.x, faces.z);
            up = Rises(to) - Rises(faces);
            if (Mathf.Abs(turn) > 2.2f) turn = up = 0f;
        }
        p.Looks(turn, up, dt);
    }

    public static Quaternion Turned(DeepLying l) => Quaternion.AngleAxis(l.yaw * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(l.tilt * Mathf.Rad2Deg, Vector3.right);

    static float Rises(Vector3 v) => Mathf.Asin(Mathf.Clamp(v.y / Mathf.Max(v.magnitude, 1e-4f), -1f, 1f));

    void Sleeps(DeepPerson p, float h, Vector3 eye, Vector3 way)
    {
        bool night = Night(h);
        if (p.asleep == night || !p.hasBed) return;
        var to = p.now.at + Vector3.up - eye;
        float far = to.magnitude;
        if (p.clock > p.off * 5f && far < SeenTo && Vector3.Dot(to, way) > 0.35f * far) return;
        p.asleep = night;
        p.now = night ? p.bed : p.day;
        p.Does(night ? Of(p).Of(Asleep) : p.rests, 0.01f);
        p.feels = night ? DeepFeeling.Calm : p.usual;
    }

    void Along(DeepPerson p, Vector3 at, Vector3 way, bool upright) => Along(p, Of(p), at, way, upright);

    public static void Along(DeepPerson p, DeepFolkKept.Build b, Vector3 at, Vector3 way, bool upright)
    {
        float high = b.height * Middle;
        var w = way.normalized;
        p.now.yaw = Mathf.Atan2(w.x, w.z);
        p.now.tilt = upright ? 0f : -Mathf.Asin(Mathf.Clamp(w.y, -1f, 1f)) * 0.9f;
        float leans = Mathf.Sin(p.now.tilt) * high;
        p.now.at = new Vector3(at.x - Mathf.Sin(p.now.yaw) * leans, at.y - Mathf.Cos(p.now.tilt) * high, at.z - Mathf.Cos(p.now.yaw) * leans);
        p.flow = w * -0.4f;
    }

    void Runs(DeepPerson p, float time)
    {
        const float Waits = 5f;
        var e = p.errand;
        float goes = e.long_ / 0.85f, comes = e.long_ / 1.5f, whole = goes + comes + Waits * 2f, t = Mathf.Repeat(time + e.off, whole);
        p.brings = t < goes + Waits * 0.6f || t > whole - Waits * 0.5f;
        if (p == met) return;
        var way = e.to - e.from;
        if (t < goes) Runs(p, Load, Vector3.Lerp(e.from, e.to, t / goes), way, true);
        else if (t < goes + Waits) Runs(p, p.brings ? Bell : Greeting, e.to, way, true);
        else if (t < goes + Waits + comes) Runs(p, Swimming, Vector3.Lerp(e.to, e.from, (t - goes - Waits) / comes), -way, false);
        else Runs(p, Still, e.from, way, true);
    }

    void Runs(DeepPerson p, string act, Vector3 at, Vector3 way, bool upright)
    {
        Does(p, act);
        Along(p, at, way, upright);
    }

    void Quarrels(float time)
    {
        foreach (var p in new[] { grower, herder })
        {
            if (p == null || p.asleep || p == met) continue;
            bool mine = Mathf.FloorToInt(time / 4.4f) % 2 == (p == herder ? 1 : 0);
            Does(p, !mine ? "taking it badly" : p == herder ? "shouting, arms flung" : "shouting, pointing at it", 0.35f);
            p.mouth = mine ? 0.55f + 0.6f * Mathf.Abs(Mathf.Sin(time * 7.1f) * Mathf.Sin(time * 2.3f + 1f)) : 0f;
        }
    }

    void Carried(DeepPerson p, float time)
    {
        var line = solid.lines[p.line];
        int n = line.Length - 2;
        float s = Mathf.Repeat(p.from + time * Pace / longs[p.line], 1f) * n;
        int i = Mathf.Min((int)s, n - 1);
        var way = (line[Mathf.Min(i + 2, n)] - line[Mathf.Max(i - 1, 0)]).normalized;
        float flat = Mathf.Max(Mathf.Sqrt(way.x * way.x + way.z * way.z), 1e-4f);
        Along(p, Vector3.Lerp(line[i], line[i + 1], s - i) + new Vector3(way.z / flat * p.aside, p.above, -way.x / flat * p.aside), way, false);
    }

    static Vector3 Ring(Vector3[] by, float share, out Vector3 way)
    {
        int n = by.Length;
        float s = Mathf.Repeat(share, 1f) * n;
        int i = Mathf.Min((int)s, n - 1);
        float t = s - i;
        Vector3 a = by[(i + n - 1) % n], b = by[i], c = by[(i + 1) % n], d = by[(i + 2) % n], two = 2f * a - 5f * b + 4f * c - d, three = 3f * b - a - 3f * c + d;
        way = 0.5f * (c - a + 2f * t * two + 3f * t * t * three);
        return 0.5f * (2f * b + t * (c - a) + t * t * two + t * t * t * three);
    }

    void Busy(float time, float h)
    {
        if (h > -0.72f && h < 0.62f)
            foreach (var p in cast.playing)
            {
                var at = Ring(cast.round, p.from + time / 38f, out var way);
                Along(p, at, way, false);
                about.Add(p);
            }
        if (Mathf.Abs(h) < 0.8f)
            foreach (var p in cast.walking)
            {
                var at = Ring(cast.errands, p.from + time / 150f, out var way);
                Along(p, at + Vector3.up * p.aside, way, false);
                about.Add(p);
            }
        if (DeepHours.Feeding(h)) Feeds(time, h);
        if (Herded(h, out var herd, out var on, out _)) Drives(herd, on);
    }

    void Feeds(float time, float h)
    {
        var p = cast.feeder;
        float x = DeepHours.FeederAt(h), lamp = DeepHours.LampFrom - DeepHours.LampEvery * Mathf.Round((DeepHours.LampFrom - x) / DeepHours.LampEvery);
        bool rests = Mathf.Abs(lamp - x) < 0.01f;
        Runs(p, rests ? Bell : Swimming, new Vector3(x + 0.9f, -41.5f + 0.25f * Mathf.Sin(time * 0.7f), DeepRock.Edge(x) + 7.4f), Vector3.left, true);
        p.now.yaw = rests ? Mathf.Atan2(lamp - x - 0.9f, 2.6f) : -Mathf.PI * 0.5f;
        about.Add(p);
    }

    void Drives(Vector3 herd, Vector3 on)
    {
        Along(cast.driver, herd - on * 2.6f + Vector3.up * 0.9f, on, false);
        about.Add(cast.driver);
    }

    static float Soft(float a, float b, float v)
    {
        float t = Mathf.Clamp01((v - a) / (b - a));
        return t * t * (3f - 2f * t);
    }

    public static bool Herded(float h, out Vector3 at, out Vector3 way, out float out_)
    {
        float goes = Soft(-0.8f, -0.62f, h), back = Soft(-0.3f, -0.12f, h), u = (goes - back) * (Pasture.Length - 1);
        int i = Mathf.Min(Pasture.Length - 2, Mathf.FloorToInt(u));
        at = Vector3.Lerp(Pasture[i], Pasture[i + 1], u - i);
        way = (Pasture[i + 1] - Pasture[i]).normalized * (back > 0f ? -1f : 1f);
        out_ = Soft(0f, 0.5f, u);
        return u > 0.02f && (h < -0.6f || h > -0.32f);
    }

    void Meets(Vector3 eye, float dt)
    {
        DeepPerson p = null;
        foreach (var s in cast.souls) if (!s.away && s.far < (s.pose == DeepPose.Awaits ? AwaitsAt : MeetsAt) && !s.asleep && !Of(s).ours && (p == null || s.far < p.far)) p = s;
        if (hands.Whom is { } answers && !answers.asleep) p = answers;
        if (p != met)
        {
            if (met != null && !met.asleep)
            {
                met.Does(met.rests);
                met.feels = met.usual;
                met.gazes = null;
            }
            met = p;
            if (p == null || p.usual == DeepFeeling.Angry) return;
            if (!p.sits) Does(p, Greeting, 0.6f);
            p.feels = DeepFeeling.Glad;
        }
        if (p == null) return;
        Signs(p);
        if (p.sits || Mathf.Abs(p.now.tilt) >= 1f) return;
        float to = Mathf.Atan2(eye.x - p.now.at.x, eye.z - p.now.at.z) - p.now.yaw;
        p.now.yaw += (Mathf.Repeat(to + Mathf.PI, 2f * Mathf.PI) - Mathf.PI) * (1f - Mathf.Exp(-dt * 1.6f));
    }

    public Vector4[] Pens => cast.pens;

    public void Helps(DeepRescue hand, float dt)
    {
        const int Left = 17;
        var p = cast.helper;
        var w = hand.way;
        var aside = new Vector3(w.z, 0f, -w.x).normalized;
        var wrist = hand.eye + w * 0.72f + aside * 0.12f + Vector3.down * 0.33f;
        Does(p, hand.Near < 0.96f ? Swimming : "leading by the wrist", 0.4f);
        p.Goes(dt);
        p.now.yaw = Mathf.Atan2(w.x, w.z) + 0.34f;
        p.now.tilt = -Mathf.Asin(Mathf.Clamp(w.y, -1f, 1f)) * 0.8f;
        var holds = kept.Joint(Of(p), (int)DeepFolkTold.Rows(Of(p).clips[p.act], p.time).x, Left, Of(p).left + Vector3.down * 0.02f);
        p.now.at = Vector3.Lerp(hand.from, wrist, hand.Near) - Turned(p.now) * holds;
        p.far = Vector3.Distance(p.now.at + Vector3.up, hand.eye);
        about.Add(p);
    }
}
