using System;
using System.Collections.Generic;
using UnityEngine;

// The ways the home village's boats go up before a storm (#1153), worked out from the village's plan with no roll: each boat from where it lies (on the strand, at the dock, at anchor) by the shortest clear way over sand and shallows to the nearest free ground over the storm's sea that will hold it (HighAndDry), its sail and outrigger struck, then keel up and tied down with stones. At says where a boat is and how it lies at a moment (HomeStorm); the same way back after. In the village's own frame, u across and v to the sea.
public sealed class HomeBoatWay
{
    public int boat;
    public float lng;
    public Vector2[] line;
    public float[] along;
    public float turnFrom, turnTo, starts, startsBack;

    public float Metres => along[along.Length - 1];

    public float Seconds => Metres / HomeStorm.Knots + HomeStorm.TurnsOver;

    public Vector2 On(float metres)
    {
        metres = Mathf.Clamp(metres, 0f, Metres);
        for (int i = 1; i < line.Length; i++)
            if (metres <= along[i]) return Vector2.Lerp(line[i - 1], line[i], (metres - along[i - 1]) / Mathf.Max(1e-4f, along[i] - along[i - 1]));
        return line[line.Length - 1];
    }
}

public struct HomeBoatNow
{
    public Vector2 at;
    public float turn, roll, moved;
    public bool rigged, moves, tied, back;
}

public sealed class HomeStormBoats
{
    public const float HighAndDry = 2.45f, Room = 0.95f, Crosses = 1.5f, Rests = 18f, LotRoom = 0.35f, Cell = 0.8f, LeadsBy = 1.5f, FollowsBy = 0.9f;
    const float FromU = -42f, ToU = 34f, FromV = -14f, ToV = 58f;

    readonly HomeVillagePlan plan;
    readonly HomeBoatWay[] ways = new HomeBoatWay[9];
    readonly List<(Vector2 at, float room)> stands = new();
    readonly List<(Vector2 a, Vector2 b, float room)> lots = new();

    static readonly (float u, float v, float room)[] planted =
    {
        (-8.6f, -13f, 2.6f), (-3.75f, 27.2f, 0.9f), (5.4f, 22f, 1.9f), (-2.35f, 30.4f, 0.6f), (2.35f, 30.4f, 0.6f), (13.2f, 27.6f, 0.4f), (14.6f, 23.2f, 0.7f), (9.2f, 19.2f, 0.7f), (12.4f, 11.4f, 0.7f), (13.3f, 12.7f, 0.7f), (-13.6f, 11.6f, 0.7f), (-3.9f, 8.9f, 0.4f), (11.6f, 10.4f, 0.5f), (16.8f, 8.7f, 0.5f), (11.1f, 8.8f, 1.2f), (-26f, 8.5f, 2.2f), (-23f, 13.5f, 0.9f), (-10.2f, -2.6f, 3.4f), (-18f, -5.4f, 0.7f), (-19.3f, -6.6f, 0.7f),
        (-2.75f, 26.4f, 0.5f), (2.75f, 26.4f, 0.5f), (-2.75f, 21.6f, 0.5f), (2.75f, 21.6f, 0.5f), (-2.75f, 16.6f, 0.5f), (2.75f, 16.6f, 0.5f), (-2.75f, 11.4f, 0.5f), (2.75f, 11.4f, 0.5f), (8.4f, 43.6f, 1.2f), (10.6f, 43.6f, 1.4f),
    };

    public IReadOnlyList<HomeBoatWay> Ways => ways;

    HomeStormBoats(HomeVillagePlan plan) => this.plan = plan;

    static readonly System.Runtime.CompilerServices.ConditionalWeakTable<HomeVillagePlan, HomeStormBoats> kept = new();

    public static HomeStormBoats Of(HomeVillagePlan plan) => kept.GetValue(plan, Laid);

    static HomeStormBoats Laid(HomeVillagePlan plan)
    {
        var b = new HomeStormBoats(plan);
        foreach (var (u, v, room) in planted) b.stands.Add((new Vector2(u, v), room));
        foreach (var p in plan.pieces)
            if (p.kind is HomePieceKind.GamePost or HomePieceKind.RaceStake or HomePieceKind.Gong or HomePieceKind.Bench or HomePieceKind.NewMast or HomePieceKind.MouldShelf or HomePieceKind.FlaxRack or HomePieceKind.Seat) b.stands.Add((plan.site.Local(p.at), Mathf.Max(p.half.x, p.half.y) + 0.2f));
        b.lots.Add((new Vector2(-11.4f, 26.4f), new Vector2(-7.6f, 27.6f), 0.35f));
        b.lots.Add((new Vector2(-11.6f, 21.1f), new Vector2(-6.2f, 21.1f), 0.95f));
        var strand = plan.shore.FindAll(s => s.kind == HomeShoreKind.Canoe);
        var from = new (Vector2 at, float turn, float lng)[9];
        for (int k = 0; k < strand.Count && k < 5; k++) from[k] = (plan.site.Local(strand[k].at), strand[k].turn - plan.site.Facing, strand[k].lng);
        from[HomeStorm.Saffron] = (new Vector2(-4.7f, 44f), 6f, 7.2f);
        from[HomeStorm.Indigo] = (new Vector2(3.2f, 47.6f), 176f, 5.6f);
        from[HomeStorm.Red] = (new Vector2(-17.5f, 36f), 140f, 7f);
        var yard = plan.Has(HomePieceKind.CanoeYard) ? plan.site.Local(plan.Piece(HomePieceKind.CanoeYard).at) : Vector2.zero;
        from[HomeStorm.InYard] = (yard + new Vector2(0.4f, -1.6f), 4f, 6.8f);
        foreach (int k in new[] { HomeStorm.Upturned, HomeStorm.InShed, HomeStorm.InYard })
        {
            b.ways[k] = Still(k, from[k]);
            b.Takes(from[k].at, from[k].turn, from[k].lng);
        }
        foreach (int k in new[] { HomeStorm.Young, HomeStorm.Outrigger, HomeStorm.Small, HomeStorm.Saffron, HomeStorm.Indigo, HomeStorm.Red })
        {
            int own = b.lots.Count;
            foreach (int o in StillThere(k)) b.Takes(from[o].at, from[o].turn, from[o].lng);
            int others = b.lots.Count - own;
            b.ways[k] = b.Found(k, from[k]);
            b.lots.RemoveRange(own, others);
        }
        b.Starting(false);
        b.Starting(true);
        return b;
    }

    void Starting(bool after)
    {
        var free = new Dictionary<int, (float at, Vector2 stood)>();
        foreach (var d in HomeStormDeeds.All)
        {
            if (d.boat < 0 || d.after != after || !d.leads) continue;
            var w = ways[d.boat];
            float from = after ? d.from : -d.from;
            Vector2 first = after ? w.line[w.line.Length - 1] : w.line[0], last = after ? w.line[0] : w.line[w.line.Length - 1];
            if (free.TryGetValue(d.who, out var was)) from = Mathf.Max(from, was.at + Rests + ((first - was.stood).magnitude + w.lng) * Crosses / 1.6f);
            if (after) w.startsBack = from;
            else w.starts = -from;
            free[d.who] = (from + w.Seconds + 6f, last);
        }
    }

    public float From(HomeDeed d) => d.boat < 0 ? d.from : d.after ? ways[d.boat].startsBack : ways[d.boat].starts;

    static int[] StillThere(int boat) => boat switch
    {
        HomeStorm.Red or HomeStorm.Saffron => new[] { HomeStorm.Outrigger, HomeStorm.Small, HomeStorm.Young },
        HomeStorm.Outrigger => new[] { HomeStorm.Small, HomeStorm.Young },
        HomeStorm.Small => new[] { HomeStorm.Young },
        _ => System.Array.Empty<int>(),
    };

    static HomeBoatWay Still(int boat, (Vector2 at, float turn, float lng) f) => new() { boat = boat, lng = f.lng, line = new[] { f.at, f.at }, along = new float[2], turnFrom = f.turn, turnTo = f.turn };

    void Takes(Vector2 at, float turn, float lng)
    {
        var way = HomeParts.Way(turn) * (lng * 0.5f);
        lots.Add((at - new Vector2(way.x, way.z), at + new Vector2(way.x, way.z), 1f));
    }

    bool Free(Vector2 p, float room)
    {
        foreach (var (at, r) in stands)
            if ((p - at).sqrMagnitude < (r + room) * (r + room)) return false;
        foreach (var (a, b, r) in lots)
            if (HomeWay.Segment(p, a, b) < r + room) return false;
        if (Mathf.Abs(p.x) < HomeVillageSite.DockWide * 0.5f + room && p.y > 34.6f || Mathf.Abs(p.x) < HomeVillageSite.HeadHalfWide + room && p.y > 51.5f) return false;
        var world = plan.site.At(p.x, p.y);
        foreach (var h in plan.huts)
            if (h.Outside(world) < room + 0.4f) return false;
        return true;
    }

    bool Lies(Vector2 at, float turn, float lng)
    {
        var way3 = HomeParts.Way(turn);
        var way = new Vector2(way3.x, way3.z);
        for (int k = -3; k <= 3; k++)
        {
            var p = at + way * (lng * 0.5f * k / 3f);
            if (Up(p) < HighAndDry || !Free(p, LotRoom + 0.7f)) return false;
            var world = plan.site.At(p.x, p.y);
            foreach (var w in plan.ways)
                if (w.Distance(world) < w.wide * 0.5f + 0.75f) return false;
        }
        return Mathf.Abs(Up(at + way * (lng * 0.5f)) - Up(at - way * (lng * 0.5f))) < 1.1f;
    }

    float Up(Vector2 p) => plan.Ground(plan.site.At(p.x, p.y));

    HomeBoatWay Found(int boat, (Vector2 at, float turn, float lng) f)
    {
        int nu = Mathf.CeilToInt((ToU - FromU) / Cell), nv = Mathf.CeilToInt((ToV - FromV) / Cell);
        Vector2 At(int c) => new(FromU + (c % nu + 0.5f) * Cell, FromV + (c / nu + 0.5f) * Cell);
        var cost = new float[nu * nv];
        var came = new int[nu * nv];
        Array.Fill(cost, float.PositiveInfinity);
        int first = 0;
        for (int c = 1; c < cost.Length; c++)
            if ((At(c) - f.at).sqrMagnitude < (At(first) - f.at).sqrMagnitude) first = c;
        var open = new SortedSet<(float cost, int cell)> { (0f, first) };
        cost[first] = 0f;
        came[first] = -1;
        while (open.Count > 0)
        {
            var (so, c) = open.Min;
            open.Remove((so, c));
            var here = At(c);
            if (Up(here) >= HighAndDry)
            {
                float arrives = came[c] >= 0 ? Mathf.Atan2(here.x - At(came[c]).x, here.y - At(came[c]).y) * Mathf.Rad2Deg : f.turn;
                foreach (float off in new[] { 0f, 25f, -25f, 50f, -50f, 75f, -75f, 90f })
                    if (Lies(here, arrives + off, f.lng))
                    {
                        Takes(here, arrives + off, f.lng);
                        return Smoothed(boat, f, came, c, At, arrives + off);
                    }
            }
            for (int du = -1; du <= 1; du++)
                for (int dv = -1; dv <= 1; dv++)
                {
                    int u = c % nu + du, v = c / nu + dv;
                    if (du == 0 && dv == 0 || u < 0 || v < 0 || u >= nu || v >= nv) continue;
                    int n = v * nu + u;
                    var p = At(n);
                    if (!Free(p, Room) && (p - f.at).magnitude > 2.4f) continue;
                    float next = so + Cell * Mathf.Sqrt(du * du + dv * dv);
                    if (next >= cost[n] - 1e-4f) continue;
                    if (!float.IsInfinity(cost[n])) open.Remove((cost[n], n));
                    cost[n] = next;
                    came[n] = c;
                    open.Add((next, n));
                }
        }
        return Still(boat, f);
    }

    HomeBoatWay Smoothed(int boat, (Vector2 at, float turn, float lng) f, int[] came, int last, Func<int, Vector2> at, float turns)
    {
        var raw = new List<Vector2>();
        for (int c = last; c >= 0; c = came[c]) raw.Add(at(c));
        raw.Reverse();
        raw[0] = f.at;
        var line = new List<Vector2> { raw[0] };
        for (int i = 0; i < raw.Count - 1;)
        {
            int to = raw.Count - 1;
            while (to > i + 1 && !Clear(raw[i], raw[to], f.at)) to--;
            line.Add(raw[to]);
            i = to;
        }
        if (line.Count == 1) line.Add(line[0]);
        var along = new float[line.Count];
        for (int i = 1; i < along.Length; i++) along[i] = along[i - 1] + (line[i] - line[i - 1]).magnitude;
        return new HomeBoatWay { boat = boat, lng = f.lng, line = line.ToArray(), along = along, turnFrom = f.turn, turnTo = turns };
    }

    bool Clear(Vector2 a, Vector2 b, Vector2 start)
    {
        int n = Mathf.CeilToInt((b - a).magnitude / 0.4f);
        for (int k = 0; k <= n; k++)
        {
            var p = Vector2.Lerp(a, b, (float)k / n);
            if (!Free(p, Room) && (p - start).magnitude > 2.4f) return false;
        }
        return true;
    }

    public static float Shown(HomeStorm s, HomeBoatWay w) => !s.Any ? 0f : s.After >= 0f ? Mathf.Clamp(w.Seconds - (s.After - w.startsBack), 0f, w.Seconds) : Mathf.Clamp(w.starts - s.Before, 0f, w.Seconds);

    public HomeBoatNow At(HomeStorm s, int boat)
    {
        var w = ways[boat];
        if (boat == HomeStorm.Upturned) return new HomeBoatNow { at = w.line[0], turn = w.turnFrom, roll = 180f, tied = s.Any && s.Before < 380f && s.After < 200f };
        if (boat == HomeStorm.InShed) return new HomeBoatNow { at = w.line[0], turn = w.turnFrom, tied = s.Any && s.Before < 420f && s.After < 160f };
        if (boat == HomeStorm.InYard)
        {
            float put = s.Put(HomeStorm.Boat(boat));
            return new HomeBoatNow { at = w.line[0], turn = w.turnFrom, roll = 180f * Mathf.Clamp01(put * 2f), tied = put >= 1f };
        }
        float shown = Shown(s, w), metres = Mathf.Min(shown * HomeStorm.Knots, w.Metres), over = Mathf.Clamp01((shown - w.Metres / HomeStorm.Knots) / HomeStorm.TurnsOver);
        var at = w.On(metres);
        Vector2 way = w.On(metres + 0.6f) - w.On(metres - 0.6f);
        float heading = way.sqrMagnitude > 1e-4f ? Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg : w.turnTo, bow = Mathf.Abs(Mathf.DeltaAngle(w.turnFrom, w.line.Length > 1 && w.Metres > 0.1f ? Toward(w) : w.turnFrom)) > 90f ? 180f : 0f;
        float turn = Mathf.LerpAngle(w.turnFrom, heading + bow, Mathf.Clamp01(metres / 2.5f));
        turn = Mathf.LerpAngle(turn, w.turnTo + bow, Mathf.Clamp01(1f - (w.Metres - metres) / 1.8f));
        return new HomeBoatNow { at = at, turn = turn, roll = 180f * over * over * (3f - 2f * over), moved = metres, moves = shown > 0f && shown < w.Seconds, back = s.After >= 0f, rigged = shown <= 0f, tied = over > 0.999f };
    }

    public Vector2 Lead(int boat, HomeBoatNow now)
    {
        var w = ways[boat];
        float m = now.moved + (w.lng * 0.5f + LeadsBy) * (now.back ? -1f : 1f);
        Vector2 first = (w.On(0.8f) - w.line[0]).normalized, end = w.line[w.line.Length - 1], last = (end - w.On(w.Metres - 0.8f)).normalized;
        return m < 0f ? w.line[0] + first * m : m > w.Metres ? end + last * (m - w.Metres) : w.On(m);
    }

    static float Toward(HomeBoatWay w)
    {
        var d = w.On(2f) - w.line[0];
        return Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg;
    }
}
