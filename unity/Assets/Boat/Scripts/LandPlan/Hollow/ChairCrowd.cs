// The hollow's people who go with the Light while there is a chair to carry (brief 373): they hurry in along the first street and the gate quay past the old one, stand about the spot in small circles and go on with it, make way for a chair and for nothing else, turn to the wall at the end and go home when it is over; a child points where it will fall. Worked out on each machine by itself and never sent. The first is the child who points.
using System.Collections.Generic;
using UnityEngine;

public enum ChairDoes { Walks, Stands, Sits, Points, Plays }

public sealed class ChairCrowd
{
    public const int Salt = 37311, Children = 6;
    public const float Hurries = 1.55f, Goes = 1.05f, Closer = 0.94f, ComesBy = 70f, LeavesAt = 23f, WestEnd = -8.4f, EastEnd = 27f, South = 12.6f, NorthMost = 35f, PartsAhead = 3.4f, PartsOne = 1.25f, PartsTwo = 1.9f, Apart = 0.52f, Halts = 0.05f, PointsTill = -14f;

    public sealed class One
    {
        public Vector2 at, off, hub;
        public float yaw, metres, pace, waits, comes, faces;
        public bool child, sits, here, goes, parts;
        public ChairDoes does;
        public int number;
        internal Vector2? goal;
        internal Vector2[] way;
        internal int leg;
    }

    static readonly (float x, float z, int many)[] hubs = { (3.6f, 3.2f, 4), (-5.6f, -2.6f, 3), (1.2f, -4.8f, 5), (5.9f, -1.2f, 2), (-6.2f, 2.8f, 3), (0.6f, 6.2f, 4), (3.1f, -0.9f, 3), (-4.2f, 6.4f, 2), (6.4f, 5f, 3), (4.9f, -5.6f, 2) };
    static readonly Vector2[] west = { new(-90f, 43.6f), new(-70f, 38.6f), new(-50f, 34.1f), new(-35f, 31.4f), new(-19f, 27.6f), new(-10f, 24.6f), new(-5f, 23.4f) }, south = { new(38f, -36f), new(16f, -26f), new(3f, -9f), new(-1f, 4f), new(-1f, 14f) };
    public static readonly Vector2 Pointing = new(-17.2f, 24.2f);

    public readonly List<One> all = new();
    readonly List<(Vector2 at, float round)> keeps = new();
    bool begun;

    static float U(int n, int k) => Seeded.Unit(n, k, Salt);

    public ChairCrowd()
    {
        Add(new One { child = true });
        for (int h = 0; h < hubs.Length; h++)
            for (int i = 0; i < hubs[h].many; i++)
            {
                float a = U(h, 1) * 6.28f + (float)i / hubs[h].many * 6.28f + 0.5f * U(h * 5 + i, 2), r = hubs[h].many == 2 ? 0.55f : 0.62f + 0.12f * hubs[h].many;
                var hub = new Vector2(hubs[h].x, hubs[h].z);
                Add(new One { hub = hub, off = hub + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r, sits = h % 4 == 1 });
            }
        for (int i = 0; i < Children; i++) Add(new One { child = true, off = Vector2.zero });
    }

    void Add(One o)
    {
        o.number = all.Count;
        o.pace = Goes * (0.9f + 0.2f * U(o.number, 3));
        o.waits = 1.2f + 0.9f * U((int)(o.hub.x * 10f), 4);
        o.comes = ComesBy * U(o.number, 5);
        o.faces = (U(o.number, 6) - 0.5f) * 0.5f;
        all.Add(o);
    }

    static Vector2 Hub(float minutes)
    {
        var s = HollowSun.Spot(Mathf.Clamp(minutes, HollowChair.From, HollowChair.To), HollowChair.Floor);
        return new Vector2(minutes < HollowChair.From ? -2.4f : Mathf.Clamp(s.x, WestEnd, EastEnd), s.z);
    }

    static Vector2 Wall => new(HollowChair.SeatX - Mathf.Sin(HollowChair.SeatFaces) * HollowChair.WallBehind, HollowChair.SeatZ - Mathf.Cos(HollowChair.SeatFaces) * HollowChair.WallBehind);

    void Begins(One o, float seconds)
    {
        o.way = o.number % 4 == 3 ? south : west;
        float side = (U(o.number, 7) - 0.5f) * 1.6f, gone = Mathf.Max(0f, seconds - o.comes) * Hurries;
        o.leg = 1;
        o.at = o.way[0] + new Vector2(side * 0.3f, side);
        if (o.number == 0 && seconds < HollowChair.Before + HollowChair.Lasts * 0.5f) (o.at, o.way) = (Pointing, null);
        for (; o.way != null && gone > 0f; o.leg++)
        {
            if (o.leg >= o.way.Length)
            {
                o.way = null;
                break;
            }
            float leg = (o.way[o.leg] - o.at).magnitude;
            o.at += Vector2.ClampMagnitude(o.way[o.leg] - o.at, gone);
            gone -= leg;
            if (gone <= 0f) break;
        }
        (o.here, o.goal, o.goes) = (true, null, false);
        o.yaw = 1.8f;
    }

    public void Step(float dt, float seconds, ChairKeeping k, IReadOnlyList<ChairOne> crew)
    {
        float minutes = HollowChair.Minutes(seconds);
        if (!ChairHour.Within(seconds))
        {
            foreach (var o in all) o.here = false;
            begun = false;
            return;
        }
        var hub = Hub(minutes);
        bool leaves = minutes > LeavesAt, first = !begun;
        begun = true;
        Keeps(k, crew, minutes);
        foreach (var o in all)
        {
            if (first || !o.here && !leaves && seconds >= o.comes && seconds < o.comes + 1f) o.here = false;
            if (!o.here)
            {
                if (leaves || seconds < o.comes && o.number > 0) continue;
                Begins(o, seconds);
                if (first && o.way == null && o.number > 0) o.at = Wanted(o, hub, minutes, seconds);
            }
            if (o.number == 0 && minutes < PointsTill) Points(o, dt);
            else if (leaves) Leaves(o, dt);
            else if (o.way != null) Comes(o, dt, k);
            else With(o, dt, hub, minutes, seconds, k);
        }
    }

    void Keeps(ChairKeeping k, IReadOnlyList<ChairOne> crew, float minutes)
    {
        keeps.Clear();
        var c = k.chair;
        keeps.Add((new Vector2(c.x + Mathf.Sin(c.yaw) * 0.5f, c.z + Mathf.Cos(c.yaw) * 0.5f), 1.5f));
        keeps.Add((new Vector2(c.oldX, c.oldZ), 0.85f));
        foreach (var o in crew) keeps.Add((new Vector2(o.at.x, o.at.z), o.sits ? 1.5f : 1.1f));
        keeps.Add((Wall, 1.5f));
    }

    Vector2 Wanted(One o, Vector2 hub, float minutes, float seconds)
    {
        if (o.child)
        {
            float a = seconds * 0.55f * (o.number % 2 == 0 ? 1f : -1f) + o.number * 0.7f, r = 2.4f + o.number % 3 * 0.6f;
            o.off = Mathf.Abs(minutes) < 20f ? new Vector2(Mathf.Cos(a) * r - 0.4f, Mathf.Sin(a) * r * 0.8f + 0.6f) : new Vector2(-4f + o.number % 6 * 1.3f, 7.4f + 0.6f * (o.number % 2));
        }
        var want = hub + o.off * Closer;
        want = new Vector2(Mathf.Clamp(want.x, WestEnd - 0.9f, EastEnd + 2.3f), Mathf.Clamp(want.y, South, NorthMost));
        if (minutes > HollowChair.ClosesFrom - 1.5f) want = Round(want);
        foreach (var (at, round) in keeps)
        {
            var d = want - at;
            if (d.magnitude < round) want = at + (d.sqrMagnitude < 1e-4f ? Vector2.up : d.normalized) * (round + 0.15f);
        }
        return want;
    }

    static Vector2 Round(Vector2 want)
    {
        float s = Mathf.Sin(HollowChair.SeatFaces), c = Mathf.Cos(HollowChair.SeatFaces);
        var d = want - Wall;
        float on = d.x * s + d.y * c, aside = d.x * c - d.y * s;
        if (on < 3.4f) on = 3.4f + Mathf.Abs(on - 3.4f) * 0.45f;
        if (on < 5f && Mathf.Abs(aside) < 0.8f) aside = aside < 0f ? -1.1f : 1.1f;
        return Wall + new Vector2(s * on + c * aside, c * on - s * aside);
    }

    static Vector2 Parted(One o, ChairKeeping k)
    {
        if (!k.chair.carried && !k.Borne) return Vector2.zero;
        float faces = k.chair.yaw + Mathf.PI, wx = Mathf.Sin(faces), wz = Mathf.Cos(faces), back = k.Borne ? ChairKeeping.CarriesFrom : HollowChair.HoldsAhead;
        return HollowChair.Aside(o.at.x, o.at.y, k.chair.x - wx * back, k.chair.z - wz * back, wx, wz, PartsAhead, k.Borne ? PartsTwo : PartsOne);
    }

    bool Toward(One o, Vector2 to, float pace, float dt, float near)
    {
        var d = to - o.at;
        float far = d.magnitude;
        if (far <= near) return true;
        float go = Mathf.Min(far, pace * dt);
        o.at += d / far * go;
        o.metres += go;
        o.yaw += HollowChair.Turn(o.yaw, Mathf.Atan2(d.x, d.y)) * Mathf.Min(1f, dt * 6f);
        o.does = ChairDoes.Walks;
        o.goes = true;
        return false;
    }

    void Comes(One o, float dt, ChairKeeping k)
    {
        o.parts = false;
        var by = Parted(o, k);
        foreach (var (at, round) in keeps)
        {
            var d = o.at - at;
            if (d.magnitude < round * 0.8f) by += (d.sqrMagnitude < 1e-4f ? Vector2.up : d.normalized) * (round * 0.8f - d.magnitude);
        }
        o.at += Vector2.ClampMagnitude(by, Hurries * 1.2f * dt);
        if (Toward(o, o.way[o.leg], Hurries, dt, 0.8f) && ++o.leg >= o.way.Length) o.way = null;
    }

    void Leaves(One o, float dt)
    {
        if (o.goal != null || o.way == null)
        {
            o.way = o.number % 4 == 3 ? south : west;
            o.goal = null;
            o.leg = -o.way.Length;
        }
        else if (o.leg > 0) o.leg = -o.leg;
        if (o.leg < 0 && Toward(o, o.way[-o.leg - 1], Hurries * 0.8f, dt, 0.8f) && ++o.leg == 0) o.here = false;
    }

    void With(One o, float dt, Vector2 hub, float minutes, float seconds, ChairKeeping k)
    {
        var by = Parted(o, k);
        if (by == Vector2.zero)
            foreach (var (at, round) in keeps)
            {
                var d = o.at - at;
                if (d.magnitude < round) by = (d.sqrMagnitude < 1e-4f ? Vector2.up : d.normalized) * (round + 0.1f - d.magnitude);
            }
        o.parts = by != Vector2.zero;
        if (!o.parts && !o.child)
            foreach (var p in all)
            {
                if (p == o || p.child || !p.here) continue;
                var d = o.at - p.at;
                if (d.magnitude < Apart) by = (d.sqrMagnitude < 1e-4f ? new Vector2(o.number % 2 - 0.5f, 0.3f) : d.normalized) * 0.3f;
            }
        bool now = by != Vector2.zero;
        var want = now ? o.at + by : Wanted(o, hub, minutes, seconds);
        bool lit = Mathf.Abs(minutes) < 20f;
        if (o.goal == null && (want - o.at).magnitude > (now ? Halts : o.child && lit ? 0.3f : o.waits)) o.goal = want;
        if (o.goal != null) o.goal = want;
        if (o.goal is { } goal && !Toward(o, goal, o.pace * (o.child || now ? 2f : 1f), dt, Halts)) return;
        (o.goal, o.goes) = (null, false);
        o.does = o.child ? ChairDoes.Plays : o.sits ? ChairDoes.Sits : ChairDoes.Stands;
        float face = o.child ? o.yaw : Mathf.Atan2(o.hub.x - o.off.x, o.hub.y - o.off.y) + o.faces;
        if (o.parts) face = Mathf.Atan2(k.chair.x - o.at.x, k.chair.z - o.at.y);
        else if (minutes > HollowChair.ClosesFrom - 1.5f) face = Mathf.Atan2(Wall.x - o.at.x, Wall.y - o.at.y);
        o.yaw += HollowChair.Turn(o.yaw, face) * Mathf.Min(1f, dt * 4f);
    }

    static void Points(One o, float dt)
    {
        (o.goes, o.does) = (false, ChairDoes.Points);
        o.yaw += HollowChair.Turn(o.yaw, 1.85f) * Mathf.Min(1f, dt * 4f);
    }
}
