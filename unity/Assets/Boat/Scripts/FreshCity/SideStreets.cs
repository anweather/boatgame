using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Step 6 of a fresh city (#1792): the side streets and lanes that tie the terraces to the main ways and to each other, so that a block can be walked round: first every loose end goes on to the next way if the hill lets it, then lanes climb between the rows where they lie far apart from another crossing, by steps where it is steep, then whatever is still apart is joined by the easiest walk. An end left over is kept only for a reason (a view, a yard) or cut back. Where ways meet there is a corner, and each corner is given its reason: water first, so that no door is far from it, then a tree to sit under, a shrine, a bench, a view of the great house.
public sealed class FreshCorner
{
    public Vector2 at;
    public float y;
    public int arms;
    public string reason;
    public readonly List<FreshWay> ways = new();
}

public sealed class SideStreets
{
    public const float EndSees = 58f, CornerRound = 4.2f, EvenWithin = 0.5f, PastTheEdge = 0.4f, OneStep = 0.7f, SteepestStair = 0.78f, OverTheRim = 1.2f, LedOn = 22f;
    public const string ToTheFields = "out to the fields", HallSeen = "view of the hall", GoesOn = "goes on to the next street";
    public static readonly string[] CornerReasons = { "tree", "bench", "shop", "shrine", "well" };

    StreetsRecipe Asked => level.Recipe.streets;
    float LaneHalf => Asked.laneHalf;
    float CrossEvery => Asked.crossEvery;
    float CrossApart => Asked.crossApart;
    float CrossMost => Asked.crossMost;
    float CrossLeast => Asked.crossLeast;
    float Steepest => Asked.steepest;
    float WaterWithin => Asked.waterWithin;
    float StairsFrom => Asked.stairsFrom;

    public readonly Levelled level;
    public readonly List<FreshCorner> corners = new();
    public readonly List<(Vector2 at, string reason)> ends = new();
    public readonly int leftOut;
    int lanes;

    public SideStreets(Levelled level)
    {
        this.level = level;
        bool grid = DikeGrid.Of(level.Recipe) || StemRows.Of(level);
        if (!grid) LooseEnds();
        if (Storeyed) JoinedUp();
        if (!grid) Crossed();
        JoinedUp();
        if (!grid) LooseEnds();
        leftOut = StreetsLeftOut.All(level);
        EndsHeld();
        Corners();
        Reasons();
        Squared();
        MeetingHeights.WithLandings(level);
        level.Again();
    }

    public bool Clear(Vector2 a, Vector2 b, params FreshWay[] but)
    {
        float far = (b - a).magnitude;
        for (float t = 2f; t < far - 2f; t += 2f)
        {
            var p = Vector2.Lerp(a, b, t / far);
            if (!Lies(p)) return false;
            foreach (var w in level.ways)
                if (System.Array.IndexOf(but, w) < 0 && w.Within(p, w.half + LaneHalf + 2f)) return false;
            if (level.courts.Exists(c => c.Off(p) < (level.read.living.Any && Mathf.Abs(level.before[p] - c.YAt(p)) > OverTheRim ? LaneHalf + 2f : 0f))) return false;
        }
        return true;
    }

    bool Lies(Vector2 p) => level.read.Dry(p) && (level.OnBoards || level.read.toStream[p] >= 4f) && level.before[p] >= level.read.WavesReach && !level.ByTheHall(p, LaneHalf + 1.5f) && !level.read.living.OnRoots(p);

    public bool MayCut(Vector2 p, float y) => Lies(p) && !level.courts.Exists(c => c.Off(p) < LaneHalf + 1f && Mathf.Abs(c.YAt(p) - y) > EvenWithin);

    public FreshWay Stair(List<Vector3> line, string why)
    {
        var w = new FreshWay { name = level.Recipe.RowName(lanes++ * 5 + 2, Mathf.Abs(line[0].y - line[line.Count - 1].y) > OneStep * 2f ? "Steps" : "Lane"), why = why, rank = RoadRank.Lane, kind = CityStreetKind.Lane, half = LaneHalf, landed = true };
        foreach (var p in line) w.line.Add(p);
        return w;
    }

    public FreshWay Lane(Vector2 a, float ya, Vector2 b, float yb, string why)
    {
        float far = (b - a).magnitude;
        bool steep = Mathf.Abs(ya - yb) / Mathf.Max(1f, far) > StairsFrom;
        var w = new FreshWay { name = level.Recipe.RowName(lanes++ * 5 + 2, steep ? "Steps" : "Lane"), why = why, rank = RoadRank.Lane, kind = CityStreetKind.Lane, half = LaneHalf };
        var line = new List<Vector2> { a };
        int n = Mathf.Max(2, Mathf.RoundToInt(far / 3f));
        var side = new Vector2((b - a).y, -(b - a).x) / Mathf.Max(far, 1f);
        float bend = far > 24f ? (Seeded.Unit(1792, Mathf.RoundToInt(a.x), Mathf.RoundToInt(b.y)) - 0.5f) * 5f : 0f;
        for (int k = 1; k <= n; k++) line.Add(Vector2.Lerp(a, b, k / (float)n) + side * (bend * Mathf.Sin(k * Mathf.PI / n)));
        float from = 0f, to = 1f;
        if (steep && level.Recipe.ground.rock) (from, to) = (Mathf.Min(0.4f, OnTheStreet(a) / far), Mathf.Max(0.6f, 1f - OnTheStreet(b) / far));
        for (int k = 0; k < line.Count; k++)
        {
            float t = k / (float)n, before = (k - 1) / (float)n;
            foreach (float turns in new[] { from, to })
                if (k > 0 && turns > before && turns < t && turns is > 0f and < 1f) At(turns, Vector2.Lerp(line[k - 1], line[k], (turns - before) * n));
            At(t, line[k]);
        }
        void At(float t, Vector2 p) => w.line.Add(new Vector3(p.x, Mathf.Lerp(ya, yb, Mathf.Clamp01((t - from) / (to - from))), p.y));
        return w;
    }

    static float Grade(FreshWay w)
    {
        float most = 0f;
        for (int k = 1; k < w.line.Count; k++) most = Mathf.Max(most, Mathf.Abs(w.line[k].y - w.line[k - 1].y) / Mathf.Max(0.05f, (w.Flat(k) - w.Flat(k - 1)).magnitude));
        return most;
    }

    float OnTheStreet(Vector2 p)
    {
        float half = 0f;
        foreach (var w in level.ways)
            if (w.Within(p, 1f) && (w.Flat(0) - p).magnitude > 1f && (w.Flat(w.line.Count - 1) - p).magnitude > 1f) half = Mathf.Max(half, w.half + PastTheEdge);
        return half;
    }

    bool Meets(FreshWay w, Vector2 p)
    {
        if (level.CourtAt(p, 2f) != null) return true;
        foreach (var o in level.ways)
            if (o != w && o.Nearest(p, out float y) < o.half + 1.6f && (!level.Recipe.ground.rock || !w.terrace || w.Nearest(p, out float own) > 1f || Mathf.Abs(own - y) < OneStep)) return true;
        return false;
    }

    void LooseEnds()
    {
        foreach (var w in level.ways.ToArray())
            foreach (bool first in new[] { true, false })
            {
                int k = first ? 0 : w.line.Count - 1;
                var end = w.Flat(k);
                if (w.outward && !first || Meets(w, end)) continue;
                if (level.Recipe.ground.rock)
                {
                    if (StairRooms.Between(this, new List<FreshWay> { w }, level.ways.FindAll(o => o != w), null, (_, at) => at == k, LedOn) is { } room) level.ways.Add(room);
                    continue;
                }
                var on = (end - w.Flat(first ? 2 : w.line.Count - 3)).normalized;
                float least = float.MaxValue;
                Vector2 to = default;
                float y = 0f;
                bool ontoAStair = false;
                for (int turn = -10; turn <= 10; turn++)
                {
                    float a = turn * 10f * Mathf.Deg2Rad;
                    var way = new Vector2(on.x * Mathf.Cos(a) - on.y * Mathf.Sin(a), on.x * Mathf.Sin(a) + on.y * Mathf.Cos(a));
                    if (!Hit(w, end, way, EndSees, out var at, out float high, out var other)) continue;
                    float far = (at - end).magnitude, climbs = Mathf.Abs(high - w.line[k].y) / Mathf.Max(1f, far), cost = far * (1f + Mathf.Abs(turn) * 0.09f) * (1f + climbs * 3f) * StairLandings.Slanted(level, other, at, way);
                    if (climbs > Steepest || cost >= least || !level.OnBoards && climbs > StairsFrom && climbs * far > (far - Aslant.Over(other, at, way, LaneHalf)) * SteepestStair || !Clear(end, at, w, other)) continue;
                    (least, to, y, ontoAStair) = (cost, at, high, StairLandings.Climbing(level, other, at));
                }
                if (least == float.MaxValue) continue;
                var more = Lane(end, w.line[k].y, to, y, GoesOn);
                more.half = Mathf.Min(w.half, ontoAStair || (to - end).magnitude > 30f ? LaneHalf : w.half);
                more.kind = more.half > 1.5f && Mathf.Abs(y - w.line[k].y) / (to - end).magnitude < 0.1f ? CityStreetKind.Street : CityStreetKind.Lane;
                more.rank = more.kind == CityStreetKind.Lane ? RoadRank.Lane : w.rank;
                level.ways.Add(more);
            }
    }

    bool Hit(FreshWay from, Vector2 at, Vector2 way, float most, out Vector2 to, out float y, out FreshWay other)
    {
        float best = float.MaxValue;
        (to, y, other) = (default, 0f, null);
        foreach (var o in level.ways)
        {
            if (o == from) continue;
            for (int k = 1; k < o.line.Count; k++)
            {
                if (!FreshLines.Cross(at + way * 1.5f, at + way * most, o.Flat(k - 1), o.Flat(k), out float t) || t >= best) continue;
                best = t;
                to = Vector2.Lerp(at + way * 1.5f, at + way * most, t);
                o.Nearest(to, out y);
                other = o;
            }
        }
        return other != null;
    }

    bool Storeyed => level.Recipe.terraces.storey > 0f;

    void Crossed()
    {
        if (Storeyed)
        {
            LedgeStairs.Climb(this);
            return;
        }
        var made = new List<(Vector2 a, Vector2 b)>();
        foreach (var w in level.ways.ToArray())
        {
            if (w.kind == CityStreetKind.Lane) continue;
            float along = 0f, last = -CrossEvery * 0.45f;
            for (int k = 1; k < w.line.Count - 1; k++)
            {
                along += (w.Flat(k) - w.Flat(k - 1)).magnitude;
                if (along - last < CrossEvery) continue;
                bool any = false;
                for (int side = 0; side < 2; side++)
                {
                    var way = Levelled.Side(w, k, side);
                    if (!Hit(w, w.Flat(k), way, CrossMost, out var to, out float y, out var other)) continue;
                    float far = (to - w.Flat(k)).magnitude;
                    if (far < CrossLeast || Mathf.Abs(y - w.line[k].y) / far > Steepest || !Clear(w.Flat(k), to, w, other)) continue;
                    var mid = (w.Flat(k) + to) * 0.5f;
                    if (made.Exists(m => ((m.a + m.b) * 0.5f - mid).magnitude < CrossApart) || level.ways.Exists(o => o != w && o != other && o.Within(mid, CrossApart * 0.7f))) continue;
                    level.ways.Add(Lane(w.Flat(k), w.line[k].y, to, y, "a way through between the rows"));
                    made.Add((w.Flat(k), to));
                    any = true;
                }
                if (any) last = along;
            }
        }
    }

    public int[] Pieces() => StreetPieces.Of(level);

    void JoinedUp()
    {
        for (int tries = 0; tries < (Storeyed ? 60 : 24); tries++)
        {
            var piece = Pieces();
            int main = piece[0];
            var apart = Enumerable.Range(0, piece.Length).Where(k => piece[k] != main).ToList();
            if (apart.Count == 0) return;
            int which = piece[apart[0]];
            var mine = apart.Where(k => piece[k] == which).Select(k => level.ways[k]).ToList();
            var rest = Enumerable.Range(0, piece.Length).Where(k => piece[k] == main).Select(k => level.ways[k]).ToList();
            var link = Storeyed ? StairRooms.Between(this, mine, rest) ?? StairRooms.Between(this, mine, rest, most: StairRooms.MostOfAll) ?? Walked(mine, rest, true) : Walked(mine, rest);
            if (link == null) foreach (var w in mine) level.ways.Remove(w);
            else level.ways.Add(link);
        }
    }

    FreshWay Walked(List<FreshWay> from, List<FreshWay> to, bool offTheRest = false)
    {
        var d = level.main.districts;
        var h = level.read.land.worn;
        var came = new int[h.v.Length];
        var ends = new HashSet<int>();
        foreach (var w in to)
            for (int k = 0; k < w.line.Count; k++) ends.Add(h.CellOf(w.Flat(k)));
        int reached = -1;
        var starts = from.SelectMany(w => Enumerable.Range(0, w.line.Count).Select(k => (h.CellOf(w.Flat(k)), 0f))).ToList();
        h.Walked(starts, (a, b, step) => offTheRest && Aslant.OverAnother(level, h.At(b), h.v[b], LaneHalf) || !level.OnBoards && level.read.toStream.v[b] < 3f || level.ByTheHall(h.At(b), 4f) || level.read.living.OnRoots(h.At(b)) || level.read.living.OnAStem((h.At(a) + h.At(b)) * 0.5f, LaneHalf + 0.3f) ? float.MaxValue : level.Recipe.ground.rock ? Stairways.Cost(level.read, a, b, step) : d.Cost(a, b, step), came, 420f, c =>
        {
            if (!ends.Contains(c)) return false;
            reached = c;
            return true;
        });
        if (reached < 0) return null;
        var at = new HashSet<int>(starts.Select(s => s.Item1));
        var cells = new List<Vector2>();
        int c = reached;
        for (; !at.Contains(c); c = came[c]) cells.Add(h.At(c));
        cells.Add(h.At(c));
        cells.Reverse();
        cells[0] = On(from, cells[0], out float ya);
        cells[cells.Count - 1] = On(to, cells[cells.Count - 1], out float yb);
        var link = new FreshWay { name = level.Recipe.RowName(lanes++ * 5 + 2, "Lane"), why = "joins rows that lay apart", rank = RoadRank.Lane, kind = CityStreetKind.Lane, half = LaneHalf + 0.3f };
        foreach (var p in FreshLines.Even(level.read.living.Eased(cells, 3, link.half), 3f)) link.line.Add(new Vector3(p.x, level.before[p], p.y));
        level.Graded(link, 0.16f);
        return offTheRest && (Grade(link) > SteepestStair || Aslant.CrossesAnother(level, link)) ? null : link;
    }

    static Vector2 On(List<FreshWay> ways, Vector2 p, out float y)
    {
        float best = float.MaxValue;
        var at = p;
        y = 0f;
        foreach (var w in ways)
            if (w.Nearest(p, out float high, out int k, out float share) is var d && d < best) (best, y, at) = (d, high, Vector2.Lerp(w.Flat(k - 1), w.Flat(k), share));
        return at;
    }

    void EndsHeld()
    {
        foreach (var w in level.ways.ToArray())
            foreach (bool first in new[] { true, false })
            {
                int k = first ? 0 : w.line.Count - 1;
                var end = w.Flat(k);
                if (w.ring || Meets(w, end) || Mathf.Abs(end.x) + Mathf.Abs(end.y) < 1f) continue;
                if (w.outward)
                {
                    ends.Add((end, ToTheFields));
                    continue;
                }
                var on = (end - w.Flat(first ? 2 : w.line.Count - 3)).normalized;
                float falls = level.before[end] - level.before[end + on * 26f];
                ends.Add((end, falls > 3.5f ? "a seat and the view" : level.read.toStream[end] < 26f ? "down to the water" : "a yard with a well"));
            }
    }

    public static bool Square(FreshCorner c) => c.reason is "well" or "tree" or "shrine";

    bool Even(FreshCorner c)
    {
        foreach (var w in level.ways)
            for (int k = 0; k < w.line.Count; k++)
                if ((w.Flat(k) - c.at).magnitude < CornerRound + 1.5f && Mathf.Abs(w.line[k].y - c.y) > EvenWithin) return false;
        if (level.Recipe.ground.rock && level.ways.Exists(w => StairLandings.ClimbsWithin(w, c.at, c.y, CornerRound + 1.5f))) return false;
        for (int k = 0; k < 16; k++)
        {
            float a = k * Mathf.PI / 8f;
            var p = c.at + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * CornerRound;
            if (Mathf.Abs(level.before[p] - c.y) > level.WallHigh || level.read.toStream[p] < 5f || level.ByTheHall(p, 1f)) return false;
        }
        return level.CourtAt(c.at, CornerRound + 2f) == null && !(level.read.living.Any && corners.Exists(o => o != c && Square(o) && (o.at - c.at).magnitude < CornerRound * 2f + 0.5f));
    }

    void Squared()
    {
        foreach (var c in corners)
        {
            if (!Square(c)) continue;
            level.corners.Add(new FreshCourt { kind = c.reason, name = c.ways[0].name + " corner", at = c.at, radius = CornerRound, y = c.y });
            foreach (var w in level.ways) Flat(w, c);
        }
        foreach (var w in level.ways) Eased(w);
    }

    static void Flat(FreshWay w, FreshCorner c)
    {
        for (int k = 0; k < w.line.Count; k++)
            if ((w.Flat(k) - c.at).magnitude < CornerRound + 1.5f) w.line[k] = new Vector3(w.line[k].x, c.y, w.line[k].z);
    }

    void Eased(FreshWay w)
    {
        if (w.landed) return;
        int n = w.line.Count;
        var held = new bool[n];
        bool any = false;
        for (int k = 0; k < n; k++)
        {
            bool flat = level.corners.Exists(c => (w.Flat(k) - c.at).magnitude < CornerRound + 1.5f);
            any |= flat;
            held[k] = flat || k == 0 || k == n - 1 || level.CourtAt(w.Flat(k), 1.5f) != null || level.ways.Exists(o => o != w && ((o.Flat(0) - w.Flat(k)).magnitude < o.half + 2.5f || (o.Flat(o.line.Count - 1) - w.Flat(k)).magnitude < o.half + 2.5f)) || level.main.bridges.Exists(b => FreshLines.Off(w.Flat(k), b.from, b.to) < w.half + 1f);
        }
        if (!any) return;
        for (int from = 0; from < n - 1;)
        {
            int to = from + 1;
            while (!held[to]) to++;
            MeetingHeights.Straight(w, from, to, p => level.read.land.worn[p]);
            from = to;
        }
    }

    void Corners()
    {
        foreach (var w in level.ways)
            foreach (int k in new[] { 0, w.line.Count - 1 })
            {
                if (w.ring) break;
                var p = w.Flat(k);
                if (level.CourtAt(p, 4f) != null) continue;
                var by = level.ways.Where(o => o != w && o.Within(p, o.half + 1.6f)).ToList();
                if (by.Count == 0) continue;
                var c = corners.Find(o => (o.at - p).magnitude < 7f);
                if (c == null) corners.Add(c = new FreshCorner { at = p, y = w.line[k].y });
                if (!c.ways.Contains(w)) c.ways.Add(w);
                foreach (var o in by)
                    if (!c.ways.Contains(o)) c.ways.Add(o);
            }
        foreach (var c in corners) c.arms = c.ways.Sum(w => (w.Flat(0) - c.at).magnitude < 7f || (w.Flat(w.line.Count - 1) - c.at).magnitude < 7f ? 1 : 2);
        corners.RemoveAll(c => c.arms < 3);
    }

    void Reasons()
    {
        var d = level.main.districts;
        var wells = level.courts.Select(c => c.at).ToList();
        foreach (var (at, reason) in ends)
            if (reason == "a yard with a well") wells.Add(at);
        while (true)
        {
            var far = level.ways.Where(w => w.half < level.Recipe.streets.mainHalf || w.main).SelectMany(w => Enumerable.Range(0, w.line.Count).Select(k => w.Flat(k))).Where(p => d.At(p) != null).Select(p => (p, off: wells.Min(q => (q - p).magnitude))).OrderByDescending(o => o.off).FirstOrDefault();
            if (far.off < WaterWithin) break;
            var c = corners.Where(o => o.reason == null && Even(o) && (o.at - far.p).magnitude < WaterWithin * 0.9f).OrderByDescending(o => o.arms * 10f + wells.Min(q => (q - o.at).magnitude) * 0.3f).FirstOrDefault();
            if (c == null)
            {
                wells.Add(far.p);
                continue;
            }
            c.reason = "well";
            wells.Add(c.at);
        }
        string[] rest = Asked.corners;
        int n = 0;
        foreach (var c in corners.Where(c => c.reason == null).OrderBy(c => (c.at - d.market).magnitude))
        {
            bool sees = d.SeenFrom(c.at, d.great, 9f) && (c.at - d.great).magnitude > 60f;
            c.reason = sees && n % 2 == 1 ? HallSeen : Even(c) ? rest[n % rest.Length] : sees ? HallSeen : level.Recipe.streets.unevenCorner;
            n++;
        }
    }
}
