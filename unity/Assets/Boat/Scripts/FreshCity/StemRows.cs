using System.Collections.Generic;
using UnityEngine;

// The streets of a city that lives among great stems (#1794). From the landing the wood is open toward the queen, a ride that widens to her (HidesHer), so that a stranger sees her first: round each stem where people live a ring lane, its houses facing in over it as round a yard, one great cap over all; and from each ring the shortest ways out between two houses, to the main way or to the next ring, two at the least where the ground has them, so a yard is walked through and is no dead end. The stems nearest the market are taken first, until every home has its place. No ring lies where a square, the hall's ground, water or a main way is.
public static class StemRows
{
    public const int Parts = 26;
    public const float FromAWay = 0.6f, RingApart = 2.4f, Longest = 50f, TurnedApart = 75f, HomesARing = 3.9f, AlongTheMainWays = 0.22f, FarFromTheMarket = 0.3f, Within = 260f, KeepsOffAStem = 2.6f, GroundBeside = 4f, MarketShade = 46f, MarketClear = 5f, BeforeHer = 1.5f, HerGround = 36f, RingOff = 27f, HerFoot = 14f, HerSlope = 1.4f, HerLevel = 14f, RideFrom = 12f, RideOpens = 0.1f, RideClear = 0.45f;

    public static bool Of(Levelled l) => l.read.caps.Count > 0;

    public static List<FreshWay> Rows(Levelled l)
    {
        var d = l.main.districts;
        var rings = new List<(FreshWay way, GreatCap cap)>();
        foreach (var c in l.read.caps)
            if ((c.At - d.market).magnitude < Within && (c.At - l.hallAt).magnitude > HerGround && Ring(l, c) is { } way) rings.Add((way, c));
        var asked = Asked(l, rings);
        var taken = new HashSet<int>();
        var links = new List<FreshWay>();
        var ends = new List<Vector2>[rings.Count];
        for (int k = 0; k < ends.Length; k++) ends[k] = new List<Vector2>();
        bool Free(int ring, Vector2 at) => ring < 0 || ends[ring].TrueForAll(e => Vector2.Angle(e - rings[ring].cap.At, at - rings[ring].cap.At) > TurnedApart);
        bool Rounds(int ring) => ring < 0 || taken.Contains(ring) || links.TrueForAll(w => w.Nearest(rings[ring].cap.At, out _) > LaneOff(rings[ring].cap) + RingApart);
        bool Through(Link q)
        {
            foreach (int k in taken)
                if (k != q.a && k != q.b && FreshLines.Off(rings[k].cap.At, q.from, q.to) < LaneOff(rings[k].cap) + RingApart) return true;
            return false;
        }
        bool May(Link q) => !Crosses(links, q.from, q.to) && Free(q.a, q.from) && Free(q.b, q.to) && Rounds(q.a) && Rounds(q.b) && !Through(q);
        void Laid(Link q)
        {
            links.Add(Lane(l, q.from, q.to, links.Count));
            ends[q.a].Add(q.from);
            if (q.b >= 0) ends[q.b].Add(q.to);
            taken.Add(q.a);
        }
        float Dear(Link q, int into) => q.far + d.fromMarket[rings[into].cap.At] * FarFromTheMarket;
        float held = AlongTheMainWays * l.Recipe.Homes;
        while (held < l.Recipe.Homes)
        {
            Link? best = null;
            float least = float.MaxValue;
            foreach (var q in asked)
            {
                bool a = taken.Contains(q.a), b = q.b < 0 || taken.Contains(q.b);
                if (a == b || !May(q)) continue;
                float cost = Dear(q, a ? q.b : q.a);
                if (cost < least) (least, best) = (cost, a ? new Link { far = q.far, a = q.b, b = q.a, from = q.to, to = q.from } : q);
            }
            if (best is not { } next) break;
            Laid(next);
            held += HomesARing;
        }
        foreach (var q in asked)
            if (taken.Contains(q.a) && (q.b < 0 || taken.Contains(q.b)) && (ends[q.a].Count < 2 || q.b >= 0 && ends[q.b].Count < 2) && May(q)) Laid(q);
        var all = new List<FreshWay>();
        for (int k = 0; k < rings.Count; k++)
        {
            if (!taken.Contains(k)) continue;
            rings[k].way.name = l.Recipe.RowName(all.Count, l.Recipe.terraces.word);
            all.Add(rings[k].way);
            l.stems.Add((rings[k].cap, rings[k].way));
        }
        all.AddRange(links);
        return all;
    }

    struct Link
    {
        public float far;
        public int a, b;
        public Vector2 from, to;
    }

    static List<Link> Asked(Levelled l, List<(FreshWay way, GreatCap cap)> rings)
    {
        var asked = new List<Link>();
        void Ask(int a, int b, Vector2 from, Vector2 to, FreshWay into)
        {
            float far = (to - from).magnitude;
            if (far < Longest && Clear(l, from, to, into)) asked.Add(new Link { far = far, a = a, b = b, from = from, to = to });
        }
        for (int a = 0; a < rings.Count; a++)
        {
            var c = rings[a].cap;
            foreach (var w in l.ways)
                for (int k = 0; k < w.line.Count; k++) Ask(a, -1, c.At + (w.Flat(k) - c.At).normalized * LaneOff(c), w.Flat(k), w);
            for (int b = 0; b < a; b++)
            {
                var along = (rings[b].cap.At - c.At).normalized;
                Ask(a, b, c.At + along * LaneOff(c), rings[b].cap.At - along * LaneOff(rings[b].cap), null);
            }
        }
        asked.Sort((p, q) => p.far != q.far ? p.far.CompareTo(q.far) : p.a != q.a ? p.a.CompareTo(q.a) : p.b != q.b ? p.b.CompareTo(q.b) : p.from.x.CompareTo(q.from.x));
        return asked;
    }

    public static FreshWay HerRing(Levelled l)
    {
        const int parts = 60;
        var on = new List<(Vector2 at, bool lies)>();
        for (int i = 0; i < parts; i++)
        {
            float a = i * Mathf.PI * 2f / parts;
            var p = l.hallAt + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * RingOff;
            on.Add((p, l.read.Dry(p) && l.read.toStream[p] > 4f && l.read.slope[p] < GreatCap.Steepest));
        }
        int from = on.FindIndex(q => !q.lies), most = 0, best = 0;
        if (from < 0) (best, most) = (0, parts + 1);
        for (int i = 0, run = 0; from >= 0 && i <= parts; i++)
        {
            run = on[(from + i) % parts].lies ? run + 1 : 0;
            if (run > most) (most, best) = (run, from + i - run + 1);
        }
        if (most < parts / 3) return null;
        var way = new FreshWay { name = "The Ring", why = "round the queen cap's edge, where her roof ends", main = true, rank = RoadRank.Major, half = l.Recipe.streets.sideHalf, ring = most > parts };
        for (int i = 0; i < most; i++)
        {
            var p = on[(best + i) % parts].at;
            way.line.Add(new Vector3(p.x, l.before[p], p.y));
        }
        return way;
    }

    static float LaneOff(GreatCap c) => c.Round + GreatCap.LaneOff;

    static FreshWay Ring(Levelled l, GreatCap cap)
    {
        var way = new FreshWay { why = l.Recipe.terraces.why, rank = RoadRank.Minor, half = l.Recipe.streets.rowHalf, terrace = true, ring = true };
        for (int i = 0; i <= Parts; i++)
        {
            float a = i % Parts * Mathf.PI * 2f / Parts;
            var outward = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            var p = cap.At + outward * LaneOff(cap);
            if (!Lies(l, p, way.half) || !l.read.Dry(cap.At + outward * (LaneOff(cap) + GroundBeside))) return null;
            way.line.Add(new Vector3(p.x, l.before[p], p.y));
        }
        return way;
    }

    static bool Lies(Levelled l, Vector2 p, float half) => l.read.Dry(p) && l.read.toStream[p] > half + 1.5f && l.CourtAt(p, half + 1f) == null && !l.ByTheHall(p, half + 2f) && !l.BeforeTheShips(p) && !l.ways.Exists(w => w.Nearest(p, out _) < w.half + half + FromAWay);

    public static District Of(Levelled l, FreshWay ring, Vector2 at)
    {
        if (!ring.ring || !ring.terrace) return null;
        var d = l.main.districts;
        var cap = l.stems.Find(s => s.ring == ring).cap;
        if (d.At(cap.At) is { } own && own.kind is not (Districts.Great or Districts.Gardens)) return own;
        float up = (cap.At - d.Kind(Districts.Upper).at).magnitude, later = (cap.At - d.Kind(Districts.Later).at).magnitude, core = (cap.At - d.Kind(Districts.Core).at).magnitude;
        return d.Kind(core <= up && core <= later ? Districts.Core : up <= later ? Districts.Upper : Districts.Later);
    }

    static bool Crosses(List<FreshWay> links, Vector2 from, Vector2 to)
    {
        foreach (var w in links)
            if (FreshLines.Cross(from, to, w.Flat(0), w.Flat(w.line.Count - 1), out _) || w.Nearest(Vector2.Lerp(from, to, 0.5f), out _) < RingApart + w.half) return true;
        return false;
    }

    static bool Clear(Levelled l, Vector2 from, Vector2 to, FreshWay into)
    {
        float far = (to - from).magnitude;
        for (float s = 0f; s <= far; s += 1.5f)
        {
            var p = Vector2.Lerp(from, to, far < 0.1f ? 0f : s / far);
            if (!l.read.Dry(p) || l.read.toStream[p] < 3f || l.ByTheHall(p, 2f) || s < far - 2f && l.CourtAt(p, 0f) != null) return false;
            foreach (var c in l.read.caps)
                if ((c.At - p).magnitude < c.Round + KeepsOffAStem) return false;
            if (s < far - 3f && l.ways.Exists(w => w != into && w.Nearest(p, out _) < w.half + 1f)) return false;
        }
        return true;
    }

    static FreshWay Lane(Levelled l, Vector2 from, Vector2 to, int k)
    {
        var w = new FreshWay { name = l.Recipe.RowName(k * 5 + 2, "Lane"), why = "between two houses out of the yard", rank = RoadRank.Lane, kind = CityStreetKind.Lane, half = l.Recipe.streets.laneHalf };
        foreach (var p in FreshLines.Even(new List<Vector2> { from, to }, 3f)) w.line.Add(new Vector3(p.x, l.before[p], p.y));
        return w;
    }

    public static float AsAMarket(LandRead read, Vector2 p, float radius)
    {
        if (read.caps.Count == 0) return 0f;
        float off = GreatCap.Off(read.caps, p);
        return Mathf.Max(0f, radius + MarketClear - off) * 60f - Mathf.Min(3f, GreatCap.Shade(read.caps, p, MarketShade)) * 80f;
    }

    static float Fall(LandRead read, Vector2 at, float round)
    {
        float low = read.land.worn[at], high = low;
        for (int k = 0; k < 48; k++)
        {
            float a = k * Mathf.PI / 12f, y = read.land.worn[at + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (k < 24 ? round * 0.7f : round)];
            (low, high) = (Mathf.Min(low, y), Mathf.Max(high, y));
        }
        return high - low;
    }

    public static bool HidesHer(Vector2 quay, GreatCap queen, GreatCap c)
    {
        Vector2 to = queen.At - quay, way = to.normalized, off = c.At - quay;
        float along = Vector2.Dot(off, way);
        return along > RideFrom && along < to.magnitude && Mathf.Abs(way.x * off.y - way.y * off.x) < along * RideOpens + c.tree.reach * RideClear;
    }

    public static GreatCap TheQueen(Districts d, System.Func<Vector2, bool> may, System.Func<Vector2, float> cost)
    {
        GreatCap best = null;
        float least = float.MaxValue;
        foreach (var c in d.read.caps)
        {
            if (!may(c.At)) continue;
            float s = cost(c.At) - c.worth * 1.2f + Mathf.Max(0f, Fall(d.read, c.At, HerFoot) - HerSlope) * HerLevel;
            if (s < least) (least, best) = (s, c);
        }
        return best;
    }
}
