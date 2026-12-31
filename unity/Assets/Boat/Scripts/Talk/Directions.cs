using System.Collections.Generic;
using UnityEngine;

// The way to a place (D50): in a town, by its streets as the plan lays them (a point every few metres along each street, streets joined where they meet, the cheapest walk by the major roads first, cut into legs a street each, each leg's end told by the place nearest it); to another island, by its bearing said by the sun, a nearer island on the way as its seamark, and the days' sail in the slowest boat that can reach it (AskPace).
public sealed class TalkLeg
{
    public TalkStreet street;
    public readonly List<Vector2> path = new();
    public readonly List<TalkStreet> on = new();

    public void Add(Vector2 p, TalkStreet st)
    {
        path.Add(p);
        on.Add(st);
    }

    public void Append(TalkLeg other)
    {
        for (int j = 1; j < other.path.Count; j++) Add(other.path[j], other.on[j]);
    }
    public TalkSpot mark;
    public int toward;

    public Vector2 From => path[0];

    public Vector2 To => path[path.Count - 1];

    public float Metres
    {
        get
        {
            float m = 0f;
            for (int k = 1; k < path.Count; k++) m += (path[k] - path[k - 1]).magnitude;
            return m;
        }
    }
}

public sealed class TalkRoute
{
    public readonly List<TalkLeg> legs = new();
    public Vector2 start, target;
    public bool found, here;

    public Vector2 End => legs.Count > 0 ? legs[legs.Count - 1].To : start;

    public Vector2 LastWay
    {
        get
        {
            if (legs.Count == 0) return target - start;
            var p = legs[legs.Count - 1].path;
            for (int k = p.Count - 2; k >= 0; k--)
                if ((p[p.Count - 1] - p[k]).magnitude > 4f) return p[p.Count - 1] - p[k];
            return p[p.Count - 1] - p[0];
        }
    }

    public int Side
    {
        get
        {
            var d = LastWay;
            var o = target - End;
            float cross = d.x * o.y - d.y * o.x;
            return cross > 0f ? -1 : 1;
        }
    }
}

public sealed class StreetGraph
{
    public readonly List<Vector2> nodes = new();
    public readonly List<TalkStreet> streetOf = new();
    readonly List<List<(int to, float cost)>> edges = new();
    readonly TalkSettings s;
    readonly float meet, endMeet;
    readonly List<float> heights = new();
    readonly HashSet<int> climbing = new();
    readonly List<(Vector2 at, float y)> floors;
    public const float StepsAcross = 0.3f, AtAnEnd = 1.3f, Gentle = 0.1f, ALedgeApart = 6f, FloorWithin = 7f, OneLedge = 0.6f, Climbs = 0.2f, ClimbsEvery = 0.6f, StairMeets = 2.2f;

    public StreetGraph(TalkTown town, TalkSettings settings)
    {
        s = settings;
        floors = town.floors;
        meet = town.waysMeetWithin > 0f ? town.waysMeetWithin : s.joinMetres;
        endMeet = town.waysMeetWithin > 0f ? town.waysMeetWithin : s.endJoinMetres;
        var ends = new List<int>();
        foreach (var st in town.streets)
        {
            int first = nodes.Count;
            float High(int k, float t) => st.heights.Count == st.points.Count ? k + 1 < st.points.Count ? Mathf.Lerp(st.heights[k], st.heights[k + 1], t) : st.heights[k] : float.NaN;
            for (int k = 0; k < st.points.Count; k++)
            {
                if (k > 0)
                {
                    var a = st.points[k - 1];
                    var b = st.points[k];
                    bool climbs = floors.Count > 0 && Mathf.Abs(High(k, 0f) - High(k - 1, 0f)) > (b - a).magnitude * Climbs;
                    int steps = Mathf.Max(1, Mathf.CeilToInt((b - a).magnitude / (climbs ? ClimbsEvery : s.nodeEvery)));
                    for (int j = 1; j < steps; j++)
                    {
                        if (climbs) climbing.Add(nodes.Count);
                        Add(Vector2.Lerp(a, b, j / (float)steps), st, High(k - 1, j / (float)steps));
                    }
                }
                if (floors.Count > 0 && k > 0 && k + 1 < st.points.Count && Mathf.Abs(High(k, 0f) - High(k - 1, 0f)) > (st.points[k] - st.points[k - 1]).magnitude * Climbs && Mathf.Abs(High(k + 1, 0f) - High(k, 0f)) > (st.points[k + 1] - st.points[k]).magnitude * Climbs) climbing.Add(nodes.Count);
                Add(st.points[k], st, High(k, 0f));
            }
            for (int k = first + 1; k < nodes.Count; k++) Link(k - 1, k, CostOf(st));
            if (nodes.Count > first)
            {
                ends.Add(first);
                ends.Add(nodes.Count - 1);
            }
        }
        var cells = new Dictionary<(int, int), List<int>>();
        float cell = meet;
        for (int k = 0; k < nodes.Count; k++)
        {
            var key = ((int)Mathf.Floor(nodes[k].x / cell), (int)Mathf.Floor(nodes[k].y / cell));
            if (!cells.TryGetValue(key, out var l)) cells[key] = l = new List<int>();
            l.Add(k);
        }
        for (int k = 0; k < nodes.Count; k++)
        {
            int ci = (int)Mathf.Floor(nodes[k].x / cell), cj = (int)Mathf.Floor(nodes[k].y / cell);
            for (int di = -1; di <= 1; di++)
                for (int dj = -1; dj <= 1; dj++)
                {
                    if (!cells.TryGetValue((ci + di, cj + dj), out var l)) continue;
                    foreach (int m in l)
                        if (m > k && streetOf[m] != streetOf[k] && (nodes[m] - nodes[k]).magnitude <= (climbing.Contains(k) || climbing.Contains(m) ? Mathf.Min(meet, StairMeets) : meet) && Up(k, m) <= StepsAcross) Link(k, m, Mathf.Max(CostOf(streetOf[k]), CostOf(streetOf[m])));
                }
        }
        foreach (int e in ends)
        {
            bool joined = false;
            foreach (var (m, _) in edges[e])
                if (streetOf[m] != streetOf[e]) joined = true;
            if (joined) continue;
            int best = -1;
            float d = endMeet;
            for (int m = 0; m < nodes.Count; m++)
            {
                if (streetOf[m] == streetOf[e] || Up(e, m) > AtAnEnd) continue;
                float f = (nodes[m] - nodes[e]).magnitude;
                if (f < d)
                {
                    d = f;
                    best = m;
                }
            }
            if (best >= 0) Link(e, best, Mathf.Max(CostOf(streetOf[e]), CostOf(streetOf[best])));
        }
        JoinApart();
    }

    public int Joins { get; private set; }
    public float LongestJoin { get; private set; }
    public int Unjoined { get; private set; }

    int[] Parts(out int biggest)
    {
        var part = new int[nodes.Count];
        for (int k = 0; k < part.Length; k++) part[k] = -1;
        var sizes = new List<int>();
        var stack = new Stack<int>();
        for (int k = 0; k < part.Length; k++)
        {
            if (part[k] >= 0) continue;
            int id = sizes.Count, size = 0;
            part[k] = id;
            stack.Push(k);
            while (stack.Count > 0)
            {
                int n = stack.Pop();
                size++;
                foreach (var (m, _) in edges[n])
                    if (part[m] < 0)
                    {
                        part[m] = id;
                        stack.Push(m);
                    }
            }
            sizes.Add(size);
        }
        biggest = 0;
        for (int k = 1; k < sizes.Count; k++)
            if (sizes[k] > sizes[biggest]) biggest = k;
        return part;
    }

    void JoinApart()
    {
        while (true)
        {
            var part = Parts(out int main);
            int bestA = -1, bestB = -1;
            float d = s.apartJoinMetres * (floors.Count > 0 ? ALedgeApart : 1f);
            bool any = false;
            for (int a = 0; a < nodes.Count; a++)
            {
                if (part[a] == main) continue;
                any = true;
                for (int b = 0; b < nodes.Count; b++)
                {
                    if (part[b] != main) continue;
                    float e = (nodes[a] - nodes[b]).magnitude;
                    if (e < s.apartJoinMetres && Up(a, b) is var up && up > Mathf.Max(StepsAcross, e * Gentle)) e += up * ALedgeApart;
                    if (e < d)
                    {
                        d = e;
                        bestA = a;
                        bestB = b;
                    }
                }
            }
            if (!any || bestA < 0)
            {
                Unjoined = 0;
                if (any)
                    for (int k = 0; k < nodes.Count; k++)
                        if (part[k] != main) Unjoined++;
                return;
            }
            Link(bestA, bestB, Mathf.Max(CostOf(streetOf[bestA]), CostOf(streetOf[bestB])));
            Joins++;
            LongestJoin = Mathf.Max(LongestJoin, d);
        }
    }

    float CostOf(TalkStreet st) => st.rank <= 0 ? 1f : st.rank == 1 ? s.minorCost : s.laneCost;

    float Up(int a, int b) => float.IsNaN(heights[a]) || float.IsNaN(heights[b]) ? 0f : Mathf.Abs(heights[a] - heights[b]);

    public bool Ledges => floors.Count > 0;

    public List<Vector2> AlongTheLedge(Vector2 p, float within)
    {
        float y = HeightOf(p);
        var found = new List<Vector2>();
        for (int k = 0; k < nodes.Count; k++)
            if (Mathf.Abs(heights[k] - y) <= OneLedge && !climbing.Contains(k) && (nodes[k] - p).magnitude <= within) found.Add(nodes[k]);
        found.Sort((a, b) => (a - p).sqrMagnitude != (b - p).sqrMagnitude ? (a - p).sqrMagnitude.CompareTo((b - p).sqrMagnitude) : a.x.CompareTo(b.x));
        return found;
    }

    public float HeightOf(Vector2 p) => FloorAt(p) is var y && !float.IsNaN(y) || nodes.Count == 0 ? y : heights[Nearest(p)];

    public bool OnOneLedge(Vector2 a, Vector2 b) => OnOneLedge(Ledges ? HeightOf(a) : 0f, b);

    public bool OnOneLedge(float y, Vector2 b) => !Ledges || !(Mathf.Abs(y - HeightOf(b)) > OneLedge);

    float FloorAt(Vector2 p)
    {
        float y = float.NaN, least = FloorWithin * FloorWithin;
        foreach (var f in floors)
            if ((f.at - p).sqrMagnitude is var off && off < least) (least, y) = (off, f.y);
        if (floors.Count > 0)
            for (int k = 0; k < nodes.Count; k++)
                if (!float.IsNaN(heights[k]) && !climbing.Contains(k) && (nodes[k] - p).sqrMagnitude is var off && off < least) (least, y) = (off, heights[k]);
        return y;
    }

    void Add(Vector2 p, TalkStreet st, float y)
    {
        heights.Add(y);
        nodes.Add(p);
        streetOf.Add(st);
        edges.Add(new List<(int, float)>());
    }

    void Link(int a, int b, float factor)
    {
        float c = (nodes[a] - nodes[b]).magnitude * factor;
        edges[a].Add((b, c));
        edges[b].Add((a, c));
    }

    public int Nearest(Vector2 p)
    {
        int best = -1;
        float d = float.PositiveInfinity, floor = FloorAt(p);
        for (int k = 0; k < nodes.Count; k++)
        {
            float e = (nodes[k] - p).sqrMagnitude;
            if (!float.IsNaN(floor) && !float.IsNaN(heights[k]) && Mathf.Abs(heights[k] - floor) is var up && up > StepsAcross) e = Mathf.Pow(Mathf.Sqrt(e) + up * ALedgeApart, 2f);
            if (e < d)
            {
                d = e;
                best = k;
            }
        }
        return best;
    }

    public float[] Costs(int from, int to, out int[] prev)
    {
        var dist = new float[nodes.Count];
        prev = new int[nodes.Count];
        for (int k = 0; k < dist.Length; k++)
        {
            dist[k] = float.PositiveInfinity;
            prev[k] = -1;
        }
        var open = new SortedSet<(float d, int n)>();
        dist[from] = 0f;
        open.Add((0f, from));
        while (open.Count > 0)
        {
            var (d, n) = open.Min;
            open.Remove(open.Min);
            if (n == to) break;
            foreach (var (m, c) in edges[n])
            {
                float e = d + c;
                if (e >= dist[m]) continue;
                if (!float.IsPositiveInfinity(dist[m])) open.Remove((dist[m], m));
                dist[m] = e;
                prev[m] = n;
                open.Add((e, m));
            }
        }
        return dist;
    }

    public List<int> Path(int from, int to)
    {
        var dist = Costs(from, to, out var prev);
        if (float.IsPositiveInfinity(dist[to])) return null;
        var path = new List<int>();
        for (int n = to; n >= 0; n = prev[n]) path.Add(n);
        path.Reverse();
        return path;
    }
}

public static class Directions
{
    public static TalkRoute Way(TalkTown town, StreetGraph graph, Vector2 from, Vector2 to, TalkSettings s)
    {
        var r = new TalkRoute { start = from, target = to };
        if ((to - from).magnitude <= s.hereMetres)
        {
            r.found = r.here = true;
            return r;
        }
        int a = graph.Nearest(from), b = graph.Nearest(to);
        if (a < 0 || b < 0) return r;
        var path = graph.Path(a, b);
        if (path == null) return r;
        for (int k = 0; k < path.Count; k++)
            if ((graph.nodes[path[k]] - to).magnitude <= s.reachMetres)
            {
                path.RemoveRange(k + 1, path.Count - k - 1);
                break;
            }
        TalkLeg leg = null;
        foreach (int n in path)
        {
            var st = graph.streetOf[n];
            if (leg == null || leg.street != st)
            {
                var next = new TalkLeg { street = st };
                if (leg != null) next.Add(leg.To, leg.on[leg.on.Count - 1]);
                leg = next;
                r.legs.Add(leg);
            }
            leg.Add(graph.nodes[n], st);
        }
        for (int k = r.legs.Count - 1; k >= 0 && r.legs.Count > 1; k--)
        {
            var l = r.legs[k];
            if (l.Metres >= s.shortLegMetres) continue;
            if (k > 0)
            {
                r.legs[k - 1].Append(l);
            }
            else
            {
                var after = r.legs[1];
                for (int j = l.path.Count - 2; j >= 0; j--)
                {
                    after.path.Insert(0, l.path[j]);
                    after.on.Insert(0, l.on[j]);
                }
            }
            r.legs.RemoveAt(k);
        }
        for (int k = 1; k < r.legs.Count; k++)
            if (r.legs[k].street == r.legs[k - 1].street || r.legs[k].street.name == null && r.legs[k - 1].street.name == null && r.legs[k].street.word == r.legs[k - 1].street.word || Mathf.Abs(Turn(r.legs[k - 1], r.legs[k])) < s.straightDegrees)
            {
                var whole = new TalkLeg { street = r.legs[k - 1].street };
                whole.path.AddRange(r.legs[k - 1].path);
                whole.on.AddRange(r.legs[k - 1].on);
                whole.Append(r.legs[k]);
                if (r.legs[k].street != r.legs[k - 1].street && System.Math.Max(r.legs[k].Metres, r.legs[k - 1].Metres) < whole.Metres * s.namedShare) continue;
                if (r.legs[k].Metres > r.legs[k - 1].Metres && (r.legs[k].street.name != null || r.legs[k - 1].street.name == null)) r.legs[k - 1].street = r.legs[k].street;
                r.legs[k - 1].Append(r.legs[k]);
                r.legs.RemoveAt(k--);
            }
        var great = town.Spot(TalkSpotKind.Great);
        foreach (var l in r.legs)
        {
            l.street = MostOf(l, town, s);
            l.mark = town.NearestSpot(l.To, s.markMetres, sp => sp.kind != TalkSpotKind.Works && sp.kind != TalkSpotKind.Store);
            if (great != null)
            {
                float d = (great.at - l.To).magnitude - (great.at - l.From).magnitude;
                l.toward = d < -s.towardMetres ? 1 : d > s.towardMetres ? -1 : 0;
            }
        }
        var aim = town.NearestSpot(to, 1f);
        if (aim != null)
            foreach (var l in r.legs)
                if ((l.To - to).magnitude <= s.markMetres)
                {
                    l.mark = aim;
                    break;
                }
        for (int k = 0; k < r.legs.Count - 1; k++)
            if (r.legs[k].mark != null && (r.legs[k].mark.at - to).magnitude < 1f)
            {
                r.legs.RemoveRange(k + 1, r.legs.Count - k - 1);
                break;
            }
        r.found = (r.End - to).magnitude <= s.arriveMetres;
        return r;
    }

    public static TalkStreet MostOf(TalkLeg leg, TalkTown town, TalkSettings s)
    {
        var metres = new Dictionary<TalkStreet, float>();
        for (int j = 1; j < leg.path.Count; j++)
        {
            var mid = (leg.path[j] + leg.path[j - 1]) * 0.5f;
            float step = (leg.path[j] - leg.path[j - 1]).magnitude;
            foreach (var st in town.streets)
                if (st.Distance(mid) < s.onStreetMetres) metres[st] = (metres.TryGetValue(st, out var x) ? x : 0f) + step;
        }
        TalkStreet best = leg.street;
        float most = metres.TryGetValue(leg.street, out var own) ? own : 0f;
        foreach (var kv in metres)
            if (kv.Value > most + 0.01f || kv.Value > most - 0.01f && kv.Key.name != null && best.name == null)
            {
                most = kv.Value;
                best = kv.Key;
            }
        return best;
    }


    public static Vector2 Heading(List<Vector2> path, bool atEnd, float over)
    {
        if (path.Count < 2) return Vector2.up;
        if (atEnd)
        {
            var end = path[path.Count - 1];
            for (int k = path.Count - 2; k >= 0; k--)
                if ((end - path[k]).magnitude >= over) return end - path[k];
            return end - path[0];
        }
        var start = path[0];
        for (int k = 1; k < path.Count; k++)
            if ((path[k] - start).magnitude >= over) return path[k] - start;
        return path[path.Count - 1] - start;
    }

    public static float Turn(TalkLeg a, TalkLeg b) => Vector2.SignedAngle(Heading(a.path, true, 12f), Heading(b.path, false, 12f));

    public static string Sun(float bearing)
    {
        int sector = (int)Mathf.Repeat(Mathf.Round(bearing / 45f), 8f);
        return sector switch
        {
            0 => "away from the noon sun",
            1 => "left of the sunrise",
            2 => "into the sunrise",
            3 => "right of the sunrise",
            4 => "toward the noon sun",
            5 => "left of the sunset",
            6 => "into the sunset",
            _ => "right of the sunset",
        };
    }

    public static TalkNeighbour Past(TalkTown town, TalkNeighbour to, TalkSettings s)
    {
        TalkNeighbour best = null;
        foreach (var n in town.neighbours)
        {
            if (n == to || n.Km >= to.Km * s.pastShare) continue;
            if (Mathf.Abs(Mathf.DeltaAngle(n.Bearing, to.Bearing)) > s.pastDegrees) continue;
            if (best == null || n.Km > best.Km) best = n;
        }
        return best;
    }

    public static double Days(float km, TalkSettings s) => s.pace.Seconds(km) / s.daySeconds;

    public static string Sail(float km, TalkSettings s)
    {
        double days = Days(km, s);
        string boat = s.pace.SlowestThatCan(km) switch
        {
            AskBoat.Raft => "on a raft",
            AskBoat.Canoe => "by canoe",
            _ => "by ship",
        };
        string time = days < s.morningDays ? "a morning's sail" : days < s.halfDays ? "half a day" : days < s.oneDays ? "a day" : TalkWords.Number((int)System.Math.Round(days)) + " days";
        return time + " " + boat;
    }
}
