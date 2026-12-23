using System.Collections.Generic;
using UnityEngine;

// The streets of one herd (K44): its water and its stands of trees, a few places to stand at each, and the worn ways between them. The herd never leaves them, so the wood is laid beside them and no trunk is ever in its way; walked for a hundred years they are as wide as a street. Each place to stand at a stand has the tree it browses before it, and at the water the drinking is.
public sealed class HerdWays
{
    public const int MostStands = 6;
    public const float StreetHalf = 5.4f, ClearRound = 11f, LeastApart = 17f, ExitAt = 24f, BrowseReach = 22f, DrinkReach = 20.5f, TailReach = 15f, Longer = 1.35f, Corner = 2f;
    const int Easing = 40, Looks = 44;

    public sealed class Place
    {
        public int cell;
        public Vector2 at;
        public readonly List<Spot> spots = new();
    }

    public struct Spot
    {
        public Vector2 at, facing;
        public Vector2? tree;
        public List<Vector2> toPlace;
        public Dictionary<int, List<Vector2>> exits;

        public IEnumerable<List<Vector2>> Lines
        {
            get
            {
                yield return toPlace;
                foreach (var line in exits.Values) yield return line;
            }
        }
    }

    public readonly List<Place> places = new();
    public readonly List<List<Vector2>> ways = new();
    public readonly bool stream;
    readonly DinosaurRange range;
    readonly Dictionary<(int, int), (List<Vector2> line, float length)> direct = new();
    readonly Dictionary<(int, int), List<Vector2>> joined = new();
    float[,] far;
    int[,] next;

    public HerdWays(DinosaurRange range, int water, List<int> stands, int count, bool stream)
    {
        this.range = range;
        this.stream = stream;
        places.Add(new Place { cell = water, at = range.wide.At(water) });
        foreach (int s in stands) places.Add(new Place { cell = s, at = range.wide.At(s) });
        Join();
        foreach (var p in places) Stand(p, count);
    }

    (List<Vector2> line, float length) Direct(int a, int b)
    {
        var key = a < b ? (a, b) : (b, a);
        if (direct.TryGetValue(key, out var known)) return known;
        var way = range.wide.Route(places[key.Item1].at, places[key.Item2].at);
        var line = way == null ? null : range.wide.Eased(way);
        return direct[key] = (line, line == null ? 1e6f : new Trail(line).length);
    }

    void Join()
    {
        int n = places.Count;
        var used = new HashSet<int> { 0 };
        while (used.Count < n)
        {
            (int a, int b) best = (-1, -1);
            float least = float.MaxValue;
            foreach (int a in used)
                for (int b = 0; b < n; b++)
                {
                    if (used.Contains(b) || Direct(a, b).length >= least) continue;
                    least = Direct(a, b).length;
                    best = (a, b);
                }
            if (best.b < 0) break;
            used.Add(best.b);
            joined[best] = Direct(best.a, best.b).line;
        }
        Measure();
        for (int k = 1; k < n; k++)
        {
            if (Direct(0, k).line == null || far[0, k] < Direct(0, k).length * Longer) continue;
            joined[(0, k)] = Direct(0, k).line;
            Measure();
        }
        foreach (var line in joined.Values) ways.Add(line);
    }

    void Measure()
    {
        int n = places.Count;
        far = new float[n, n];
        next = new int[n, n];
        for (int a = 0; a < n; a++)
            for (int b = 0; b < n; b++)
            {
                bool on = joined.ContainsKey((a, b)) || joined.ContainsKey((b, a));
                far[a, b] = a == b ? 0f : on ? Direct(a, b).length : 1e6f;
                next[a, b] = b;
            }
        for (int k = 0; k < n; k++)
            for (int a = 0; a < n; a++)
                for (int b = 0; b < n; b++)
                {
                    if (far[a, k] + far[k, b] >= far[a, b]) continue;
                    far[a, b] = far[a, k] + far[k, b];
                    next[a, b] = next[a, k];
                }
    }

    public float Far(int a, int b) => far[a, b];

    public int PlaceOf(int cell)
    {
        for (int k = places.Count - 1; k > 0; k--)
            if (places[k].cell == cell) return k;
        return 0;
    }

    static readonly float[] clears = { 9f, 7.5f, 6f, 4f, 0f };

    void Stand(Place p, int count)
    {
        bool banks = p == places[0] && stream;
        int place = places.IndexOf(p), turned = (int)(Seeded.Unit(range.Mix(banks ? 21 : 20), range.key, p.cell) * 97f);
        var tried = new List<Spot>();
        var seen = new HashSet<int>();
        for (int k = 0; k < Looks; k++)
        {
            float a = (k + turned) * 2.39996f, r = Mathf.Lerp(banks ? 5f : 12f, 32f, Mathf.Sqrt((k + 0.5f) / Looks));
            int c = range.wide.NearestOpen(p.at + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r, range.wide.cell * 2f);
            if (c < 0 || banks && !range.wide.Bank(c) || !seen.Add(c)) continue;
            var at = range.wide.At(c);
            var way = range.wide.Route(at, p.at);
            if (way == null) continue;
            var spot = new Spot { at = at, facing = Vector2.up, exits = Exits(place, at), toPlace = range.wide.Eased(way) };
            if (new Trail(spot.toPlace).length < r * 2.5f + 12f) tried.Add(spot);
        }
        foreach (float clear in clears)
            foreach (var spot in tried)
            {
                if (p.spots.Count >= count) return;
                bool fits = clear <= 0f || OffWays(spot.at) >= clear;
                foreach (var o in p.spots) fits &= (o.at - spot.at).magnitude > Mathf.Max(LeastApart * clear / clears[0], 1f) && OffLines(o, spot.at) >= clear && OffLines(spot, o.at) >= clear;
                if (fits) p.spots.Add(spot);
            }
        int nearest = range.wide.NearestOpen(p.at, range.wide.cell * 6f);
        while (p.spots.Count < count) p.spots.Add(new Spot { at = range.wide.At(nearest), facing = Vector2.up, exits = Exits(place, range.wide.At(nearest)), toPlace = new List<Vector2> { range.wide.At(nearest), p.at } });
    }

    float OffWays(Vector2 at)
    {
        float best = 1e9f;
        foreach (var way in ways) best = Mathf.Min(best, Off(way, at));
        return best;
    }

    static float OffLines(Spot spot, Vector2 at)
    {
        float best = 1e9f;
        foreach (var line in spot.Lines) best = Mathf.Min(best, Off(line, at));
        return best;
    }

    List<Vector2> From(int place, int to)
    {
        var way = joined.TryGetValue((place, to), out var forward) ? forward : joined[(to, place)];
        if ((way[0] - places[place].at).sqrMagnitude <= (way[way.Count - 1] - places[place].at).sqrMagnitude) return way;
        var back = new List<Vector2>(way);
        back.Reverse();
        return back;
    }

    static float Cut(Trail way) => Mathf.Min(ExitAt, way.length * 0.42f);

    Dictionary<int, List<Vector2>> Exits(int place, Vector2 at)
    {
        var exits = new Dictionary<int, List<Vector2>>();
        for (int to = 0; to < places.Count; to++)
        {
            if (!joined.ContainsKey((place, to)) && !joined.ContainsKey((to, place))) continue;
            var trail = new Trail(From(place, to));
            var way = range.wide.Route(at, trail.At(Cut(trail)));
            if (way != null) exits[to] = range.wide.Eased(way);
        }
        return exits;
    }

    public static float Off(List<Vector2> line, Vector2 p)
    {
        float best = 1e9f;
        for (int k = 1; k < line.Count; k++)
        {
            var ab = line[k] - line[k - 1];
            best = Mathf.Min(best, (line[k - 1] + ab * Mathf.Clamp01(Vector2.Dot(p - line[k - 1], ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f)) - p).magnitude);
        }
        return best;
    }

    public void Face(System.Func<Vector2, float> offTheStreets, List<Vector2> trees)
    {
        for (int k = 0; k < places.Count; k++)
            for (int s = 0; s < places[k].spots.Count; s++)
            {
                var spot = places[k].spots[s];
                var out_ = spot.at - places[k].at;
                out_ = out_.sqrMagnitude > 0.01f ? out_.normalized : Vector2.up;
                float best = float.MinValue, here = range.wide.height(spot.at);
                for (int turn = 0; turn < 32; turn++)
                {
                    float a = turn * Mathf.PI / 16f;
                    var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                    float score = k == 0 ? Drinks(spot.at, way, places[k].at, here) : Browses(spot.at, way, out_, here, offTheStreets, trees);
                    foreach (var o in places[k].spots)
                        if (o.at != spot.at)
                            for (float d = 6f; d <= TailReach + 6f; d += 5f) score -= Mathf.Max(0f, 9f - (spot.at - way * d - o.at).magnitude) * 0.35f;
                    if (score <= best) continue;
                    best = score;
                    spot.facing = way;
                }
                if (k > 0 && best > -4f)
                {
                    spot.tree = spot.at + spot.facing * BrowseReach;
                    trees.Add(spot.tree.Value);
                }
                places[k].spots[s] = spot;
            }
    }

    float Drinks(Vector2 at, Vector2 way, Vector2 middle, float here)
    {
        if (!stream) return -(at + way * DrinkReach - middle).magnitude;
        float score = 0f;
        for (float d = DrinkReach - 2f; d <= DrinkReach + 2f; d += 1f)
            if (range.wide.fresh(at + way * d)) score += 3f;
        return score - Mathf.Abs(range.wide.height(at + way * DrinkReach) - here) * 0.8f - Mathf.Abs(range.wide.height(at + way * 5f) - range.wide.height(at - way * 4f));
    }

    float Browses(Vector2 at, Vector2 way, Vector2 out_, float here, System.Func<Vector2, float> offTheStreets, List<Vector2> trees)
    {
        var tree = at + way * BrowseReach;
        float h = range.wide.height(tree), score = 1f - Mathf.Abs(Vector2.Dot(way, out_) - 0.35f);
        if (h < 1.2f || range.wide.fresh(tree) || range.wide.InASolid(tree, 1f) || range.wide.Gone(tree)) score -= 10f;
        score -= Mathf.Max(0f, Mathf.Abs(h - here) - 1.5f) * 0.5f + Mathf.Abs(range.wide.height(at + way * 5f) - range.wide.height(at - way * 5f)) * 0.35f;
        score -= Mathf.Max(0f, StreetHalf + 1.8f - offTheStreets(tree)) * 2f;
        if (range.wide.height(at - way * TailReach) < 0.4f) score -= 2f;
        foreach (var t in trees) score -= Mathf.Max(0f, 6f - (t - tree).magnitude);
        return score;
    }

    public Trail Between(int fromPlace, int fromSpot, int toPlace, int toSpot)
    {
        var a = places[fromPlace].spots[fromSpot];
        var b = places[toPlace].spots[toSpot];
        if (fromPlace == toPlace && fromSpot == toSpot) return new Trail(new List<Vector2> { a.at });
        var hops = new List<int> { fromPlace };
        while (hops[hops.Count - 1] != toPlace) hops.Add(next[hops[hops.Count - 1], toPlace]);
        int last = hops.Count - 1;
        var line = new List<Vector2>();
        List<Vector2> leaves = null, comes = null;
        if (last == 0 || !a.exits.TryGetValue(hops[1], out leaves)) line.AddRange(a.toPlace);
        else line.AddRange(leaves);
        if (last > 0) b.exits.TryGetValue(hops[last - 1], out comes);
        for (int k = 0; k < last; k++)
        {
            var way = new Trail(From(hops[k], hops[k + 1]));
            float cut = Cut(way), from = k == 0 && leaves != null ? cut : 0f, till = k == last - 1 && comes != null ? way.length - cut : way.length;
            for (float s = from; s < till; s += Corner) line.Add(way.At(s));
            line.Add(way.At(till));
        }
        var end = comes ?? b.toPlace;
        for (int k = end.Count - 1; k >= 0; k--) line.Add(end[k]);
        return new Trail(Rounded(line));
    }

    static List<Vector2> Rounded(List<Vector2> line)
    {
        var along = new Trail(line);
        int parts = Mathf.Max(2, Mathf.CeilToInt(along.length / Corner));
        var p = new Vector2[parts + 1];
        for (int k = 0; k <= parts; k++) p[k] = along.At(along.length * k / parts);
        var was = new Vector2[parts + 1];
        for (int pass = 0; pass < Easing; pass++)
        {
            System.Array.Copy(p, was, p.Length);
            for (int k = 1; k < parts; k++) p[k] = (was[k - 1] + was[k] * 2f + was[k + 1]) * 0.25f;
        }
        return new List<Vector2>(p);
    }
}
