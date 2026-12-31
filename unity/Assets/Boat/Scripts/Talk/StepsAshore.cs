using System;
using System.Collections.Generic;
using UnityEngine;

// Where somebody who sails along steps off a boat onto any shore, and how (-somebody-comes): a search over the ground round her, a step of Step at a time from her sides out, on foot where it is no steeper than Steepest, wading where one can stand, swimming no farther than SwimsTo in all, a jump from her logs onto a ledge or up out of the water where it is low enough, and round every rock, trunk and wall. It ends where one can stand and sit: level, clear of what stands there, over the wash of the waves where such a place is near (Dry, OverTheWash). From there on dry ground alone to where each kind of errand is done. With no such place it says why: too steep, too far to swim, or grown shut. The ground, what stands on it and the sea's level are handed in, so that every shore of the game and any made one is asked the same way.
public sealed class StepsAshore
{
    public const float Step = 0.7f, Reach = 46f, Steepest = 0.95f, SwimsTo = 34f, ReachOfAShip = 84f, ShipSwimsTo = 72f, Shallow = 0.5f, Dry = 0.2f, OverTheWash = 0.95f, Level = 0.55f, Room = 0.34f, JumpsTo = 1.9f, JumpsUp = 0.8f, JumpsDown = 1.2f, UpFromHer = 1.15f, HandsReach = 1.1f, ClimbsOut = 0.75f, SwimsDeep = 0.62f, Beside = 0.3f, WetCosts = 22f, StepsUp = 0.3f, Looks = 0.175f, Wall = 0.9f, AtAWall = 0.001f, OnFor = 15f;
    static readonly (int x, int z, float far)[] round = { (1, 0, 1f), (-1, 0, 1f), (0, 1, 1f), (0, -1, 1f), (1, 1, 1.4142f), (1, -1, 1.4142f), (-1, 1, 1.4142f), (-1, -1, 1.4142f) };

    readonly Func<Vector2, float> ground, free;
    readonly float sea, tall;
    readonly Vector2 middle;
    readonly int Side, Half;
    readonly float mostSwum;
    readonly bool ship;
    readonly float[] highs, frees, costs, swum;
    readonly int[] cameFrom;
    readonly ShoreMove[] how;
    readonly List<(float cost, int cell)> next = new();
    int steep, grown;

    public ShoreNo Why { get; private set; }

    public ShoreWay Up { get; private set; }

    public readonly ShoreWay[] on = new ShoreWay[3];

    public int Asked { get; private set; }

    public StepsAshore(Func<Vector2, float> ground, Func<Vector2, float> free, float sea, float tall, Vector2 middle, bool ship = false)
    {
        (this.ground, this.free, this.sea, this.tall, this.middle) = (ground, free, sea, tall, middle);
        this.ship = ship;
        mostSwum = ship ? ShipSwimsTo : SwimsTo;
        Half = (int)((ship ? ReachOfAShip : Reach) / Step);
        Side = 2 * Half + 1;
        int all = Side * Side;
        (highs, frees, costs, swum, cameFrom, how) = (new float[all], new float[all], new float[all], new float[all], new int[all], new ShoreMove[all]);
        Array.Fill(highs, float.NaN);
        Array.Fill(frees, float.NaN);
    }

    Vector2 At(int cell) => middle + new Vector2(cell % Side - Half, cell / Side - Half) * Step;

    float High(int cell)
    {
        if (!float.IsNaN(highs[cell])) return highs[cell];
        Asked++;
        return highs[cell] = ground(At(cell));
    }

    float Free(int cell) => float.IsNaN(frees[cell]) ? frees[cell] = ByAWall(At(cell), High(cell)) ? AtAWall : free(At(cell)) : frees[cell];

    bool ByAWall(Vector2 p, float high)
    {
        float most = Feet(high) + Wall;
        return ground(p + Vector2.right * Room) > most || ground(p - Vector2.right * Room) > most || ground(p + Vector2.up * Room) > most || ground(p - Vector2.up * Room) > most;
    }

    float Deep => SwimsDeep * tall;

    bool Swum(float high) => high < sea - Deep;

    float Feet(float high) => Mathf.Max(high, sea - Deep);

    void Clears()
    {
        Array.Fill(costs, float.PositiveInfinity);
        next.Clear();
    }

    void Comes(int cell, int from, float cost, float swims, ShoreMove by)
    {
        if (cost >= costs[cell]) return;
        (costs[cell], cameFrom[cell], swum[cell], how[cell]) = (cost, from, swims, by);
        next.Add((cost, cell));
        for (int i = next.Count - 1; i > 0 && next[(i - 1) / 2].cost > next[i].cost; i = (i - 1) / 2) (next[i], next[(i - 1) / 2]) = (next[(i - 1) / 2], next[i]);
    }

    (float cost, int cell) Nearest()
    {
        var first = next[0];
        next[0] = next[next.Count - 1];
        next.RemoveAt(next.Count - 1);
        for (int i = 0; ;)
        {
            int least = i;
            for (int k = 2 * i + 1; k <= 2 * i + 2 && k < next.Count; k++)
                if (next[k].cost < next[least].cost) least = k;
            if (least == i) return first;
            (next[i], next[least]) = (next[least], next[i]);
            i = least;
        }
    }

    public bool Find(Vector2 heading, float halfWide, float halfLong, float deck, Vector2 inland, Vector2? to = null)
    {
        Clears();
        (steep, grown, Up, Why) = (0, 0, null, ShoreNo.None);
        FromHerSides(heading, halfWide, halfLong, deck);
        int end = Search(true, OutsideHer(heading, halfWide, halfLong), to);
        if (end < 0)
        {
            Why = steep + grown == 0 ? ShoreNo.Far : steep >= grown ? ShoreNo.Steep : ShoreNo.Grown;
            return false;
        }
        Up = WayTo(end, NearestOfHer(heading, halfWide, halfLong, At(First(end))));
        if (to is { } goal) Up.points.Add((goal, ShoreMove.Walks));
        if (to == null) Errands(end, inland);
        return true;
    }

    Vector2 NearestOfHer(Vector2 heading, float halfWide, float halfLong, Vector2 p)
    {
        var side = new Vector2(heading.y, -heading.x);
        var off = p - middle;
        return middle + side * Mathf.Clamp(Vector2.Dot(off, side), -halfWide, halfWide) + heading * Mathf.Clamp(Vector2.Dot(off, heading), -halfLong, halfLong);
    }

    Func<int, bool> OutsideHer(Vector2 heading, float halfWide, float halfLong) => cell => (At(cell) - NearestOfHer(heading, halfWide, halfLong, At(cell))).magnitude > Beside * 0.5f;

    void FromHerSides(Vector2 heading, float halfWide, float halfLong, float deck)
    {
        for (int cell = 0; cell < Side * Side; cell++)
        {
            var off = At(cell) - middle;
            if (off.magnitude > halfLong + halfWide + JumpsTo) continue;
            float far = (At(cell) - NearestOfHer(heading, halfWide, halfLong, At(cell))).magnitude;
            if (far < Beside || far > JumpsTo || Free(cell) < Room) continue;
            float high = High(cell), rise = high - sea - deck;
            bool dry = high > sea + 0.05f;
            if (dry && rise < JumpsUp && rise > -JumpsDown && Bears(cell, At(cell) - NearestOfHer(heading, halfWide, halfLong, At(cell)))) Comes(cell, -1, 2f + far, 0f, ShoreMove.Jumps);
            else if (!dry && far < Beside + Step) Comes(cell, -1, 1f + far, 0f, ship ? ShoreMove.Swims : high < sea - Shallow ? ShoreMove.Climbs : ShoreMove.Jumps);
            else if (dry && rise > 0f && rise < UpFromHer && far < HandsReach && Bears(cell, At(cell) - NearestOfHer(heading, halfWide, halfLong, At(cell)))) Comes(cell, -1, 4f + far, 0f, ShoreMove.Climbs);
            else if (dry && rise >= JumpsUp) steep++;
        }
    }

    float Slope(int cell)
    {
        var p = At(cell);
        float x = ground(p + Vector2.right * 0.4f) - ground(p - Vector2.right * 0.4f), z = ground(p + Vector2.up * 0.4f) - ground(p - Vector2.up * 0.4f);
        return new Vector2(x, z).magnitude / 0.8f;
    }

    bool Bears(int cell, Vector2 ahead) => Mathf.Abs(ground(At(cell) + ahead.normalized * 0.5f) - High(cell)) < 0.5f;

    bool Stands(int cell)
    {
        if (High(cell) < sea + Dry || Free(cell) < Room + 0.1f || Slope(cell) > Level) return false;
        foreach (var (x, z, far) in round)
            if (Mathf.Abs(ground(At(cell) + new Vector2(x, z) * (0.35f / far)) - High(cell)) > StepsUp) return false;
        return true;
    }

    bool SharpBetween(Vector2 a, Vector2 b, float highest)
    {
        for (float t = 0.2f; t < 0.9f; t += 0.2f)
            if (ground(Vector2.Lerp(a, b, t)) > highest + StepsUp) return true;
        return false;
    }

    bool NoStepBetween(Vector2 a, Vector2 b)
    {
        float far = (b - a).magnitude, last = Feet(ground(a));
        int parts = Mathf.CeilToInt(far / Looks);
        for (int i = 1; i <= parts; i++)
        {
            float high = Feet(ground(Vector2.Lerp(a, b, i / (float)parts)));
            if (Mathf.Abs(high - last) > StepsUp) return false;
            last = high;
        }
        return true;
    }

    int Search(bool wet, Func<int, bool> outside, Vector2? to, float within = float.PositiveInfinity)
    {
        int best = -1;
        float least = float.PositiveInfinity;
        while (next.Count > 0)
        {
            var (cost, cell) = Nearest();
            if (cost > costs[cell]) continue;
            if (cost >= least || cost > within) break;
            if (to is { } goal ? (At(cell) - goal).magnitude < Step * 0.8f : wet && Stands(cell))
            {
                float worth = cost + (to == null && High(cell) < sea + OverTheWash ? WetCosts : 0f);
                if (worth < least) (least, best) = (worth, cell);
            }
            foreach (var (x, z, far) in round) Goes(cell, x, z, far * Step, wet, outside);
        }
        return best;
    }

    void Goes(int cell, int x, int z, float far, bool wet, Func<int, bool> outside)
    {
        int cx = cell % Side + x, cz = cell / Side + z;
        if (cx < 0 || cz < 0 || cx >= Side || cz >= Side) return;
        int to = cz * Side + cx;
        if (!outside(to)) return;
        float a = High(cell), b = High(to), rise = Feet(b) - Feet(a);
        bool dry = b > sea, swims = Swum(b);
        if (!wet && b < sea + Dry) return;
        if (Free(to) < Room || free((At(cell) + At(to)) * 0.5f) < Room - 0.1f)
        {
            if (dry && Free(to) == AtAWall) steep++;
            else if (dry) grown++;
            return;
        }
        var by = swims ? ShoreMove.Swims : b < sea - 0.08f ? ShoreMove.Wades : ShoreMove.Walks;
        if (Mathf.Abs(rise) > Steepest * far)
        {
            bool out_ = a < sea && b < sea + ClimbsOut && Bears(to, At(to) - At(cell));
            if (rise < 0f || !out_)
            {
                if (dry && rise > 0f) steep++;
                return;
            }
            by = ShoreMove.Climbs;
        }
        else if (swims || Swum(a) ? SharpBetween(At(cell), At(to), Mathf.Max(Feet(a), Feet(b))) : !NoStepBetween(At(cell), At(to)))
        {
            steep++;
            return;
        }
        float swam = swum[cell] + (swims ? far : 0f);
        if (swam > mostSwum) return;
        Comes(to, cell, costs[cell] + far * (swims ? 1.6f : by == ShoreMove.Wades ? 1.2f : 1f + Mathf.Abs(rise)) + (by == ShoreMove.Climbs ? 3f : 0f), swam, by);
    }

    int First(int end)
    {
        while (cameFrom[end] >= 0) end = cameFrom[end];
        return end;
    }

    ShoreWay WayTo(int end, Vector2 from)
    {
        var cells = new List<int>();
        for (int k = end; k >= 0; k = cameFrom[k]) cells.Add(k);
        cells.Reverse();
        var way = new ShoreWay();
        way.points.Add((from, ShoreMove.Walks));
        way.points.Add((At(cells[0]), how[cells[0]]));
        for (int i = 0; i < cells.Count - 1;)
        {
            int k = i + 1;
            while (k + 1 < cells.Count && how[cells[k + 1]] == how[cells[i + 1]] && how[cells[i + 1]] != ShoreMove.Climbs && Straight(At(cells[i]), At(cells[k + 1]), how[cells[i + 1]])) k++;
            way.points.Add((At(cells[k]), how[cells[i + 1]]));
            i = k;
        }
        return way;
    }

    bool Straight(Vector2 a, Vector2 b, ShoreMove by)
    {
        float far = (b - a).magnitude, last = Feet(ground(a));
        int parts = Mathf.CeilToInt(far / Looks);
        for (int i = 1; i <= parts; i++)
        {
            var p = Vector2.Lerp(a, b, i / (float)parts);
            float high = ground(p);
            if (free(p) < Room || Mathf.Abs(Feet(high) - last) > StepsUp || ByAWall(p, high)) return false;
            if (by == ShoreMove.Walks ? high < sea - 0.12f : by == ShoreMove.Swims ? high > sea - Deep + 0.1f : high > sea + 0.05f || Swum(high + 0.05f)) return false;
            last = Feet(high);
        }
        return true;
    }

    void Errands(int from, Vector2 inland)
    {
        Clears();
        Comes(from, -1, 0f, 0f, ShoreMove.Walks);
        Search(false, _ => true, null, OnFor);
        var stood = At(from);
        var best = new[] { from, from, from };
        var most = new[] { 0f, 0f, 0f };
        for (int cell = 0; cell < Side * Side; cell++)
        {
            if (costs[cell] > OnFor || !Stands(cell)) continue;
            var off = At(cell) - stood;
            float far = off.magnitude, up = Vector2.Dot(off, inland), over = High(cell) - High(from);
            var worth = new[] { far - Mathf.Abs(up) * 0.5f, 3f - Mathf.Abs(far - 3f) - up * 0.4f - over, Mathf.Min(up, 8f) + over };
            for (int kind = 0; kind < 3; kind++)
                if (worth[kind] > most[kind]) (most[kind], best[kind]) = (worth[kind], cell);
        }
        for (int kind = 0; kind < 3; kind++)
        {
            on[kind] = WayTo(best[kind], stood);
            on[kind].points.RemoveAt(0);
        }
    }
}
