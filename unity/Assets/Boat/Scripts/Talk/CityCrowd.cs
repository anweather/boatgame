using System.Collections.Generic;
using UnityEngine;

// The city's people moment by moment (K33): what a scene needs to show them, read from their days (Folk) and never stepped. For a town, a game time and an eye's place, the people within a reach (the nearest CrowdSettings.nearest), each a CrowdFigure: a place on the ground, a heading, a pace and a pose (walking, carrying their trade's thing or what they bought, standing, at work by their trade's place, sitting on a bench or at a door, a child at play on a play green or an open plot, buying or keeping at a market stall, at their home craft before their door (K35: its thing in hand); at home indoors or asleep, and then not shown). A game day is prepared once for the whole town in the people's order, so every machine makes the same from the seed and the time: each stay gets a stand of its own (a cell of a walk grid, cellMetres, no two people in one over the same hours; a bench seat holds every cell whose middle lies within a cell's width of it, Around, so nobody is stood beside a sitter closer than that: C119, two on Tonos at 21:00 0.49 m apart; and one whose walk ends where it began keeps the place meanwhile, HeldWhileAway: brief 491, another sat down on it), each walk its way from stand to stand by Folk's streets, kept to the street's side (each person their own distance from the middle), out of a door to the street, through a gate in the wall, and round a building, the wall or the water where the street's way would cross it; a walk's pace is its way's length over Folk's hours for it. The grid's free cells are the dry ground (TownGround's lattice; the streets always) off every building's footprint, the wall and its ditch, by bodyMetres and half a cell's diagonal. #1556: a village's things are walked round, nobody stands on the ground its town keeps clear (before a door, a mat laid out), its evening sits on the mats round its fire, a household together, and its old work at their craft when CrowdSettings.oldAtTheirCraft says so. Who is near is found from a grid of indexMetres a bucketHours slot.
public enum CrowdPose
{
    Walking,
    Carrying,
    Standing,
    AtWork,
    Sitting,
    Playing,
    Buying,
    Keeping,
    Crafting,
    Indoors,
    Asleep,
}

public struct CrowdFigure
{
    public Person who;
    public Vector2 at, heading;
    public float pace;
    public CrowdPose pose;
    public string thing;

    public bool Shown => pose != CrowdPose.Indoors && pose != CrowdPose.Asleep;

    public static bool Out(CrowdPose p) => p != CrowdPose.Indoors && p != CrowdPose.Asleep;
}

public sealed class CrowdSettings
{
    public float cellMetres = 0.5f, bodyMetres = 0.4f, sideShare = 0.5f, sideGive = 0.3f, standSearchMetres = 30f;
    public float doorStepMetres = 1.3f, doorSpreadMetres = 1.8f, workOutMetres = 1.8f, workSpreadMetres = 6f, worksWideMetres = 15f, stallMetres = 1.2f, keeperMetres = 1f;
    public float thingMetres = 0.15f, fireLean = 2.5f, innMetres = 25f, cupFromMetres = 1.2f, cupSpreadMetres = 2.5f;
    public int tableSeats = 3;
    public float benchSeatMetres = 0.55f, benchMetres = 30f, indexMetres = 32f, bucketHours = 0.25f, indexPadMetres = 4f;
    public float swayDegrees = 35f, swaySeconds = 9f, worldPad = 60f, shiftMetres = 3f, shiftShare = 0.15f, strollGive = 1.1f, borrowShare = 0.5f, leastStayHours = 0.02f;
    public bool oldAtTheirCraft;
    public System.Func<Person, DayPart, CrowdPost?> posted, worksAt;
    public System.Predicate<Vector2> worksOff;
    public int nearest = 300, mostSearch = 200000, indexSamples = 6;

    public static readonly CrowdSettings Default = new();
}

public readonly struct CrowdPost
{
    public readonly Vector2 stand, heading;
    public readonly CrowdPose pose;

    public CrowdPost(Vector2 stand, Vector2 heading, CrowdPose pose)
    {
        this.stand = stand;
        this.heading = heading;
        this.pose = pose;
    }
}

public readonly struct CrowdStay
{
    public readonly float from, to;
    public readonly CrowdPose pose;
    public readonly Vector2 stand, heading;
    public readonly string thing;
    public readonly IReadOnlyList<Vector2> path;
    public readonly DayPart part;

    public CrowdStay(float from, float to, CrowdPose pose, Vector2 stand, Vector2 heading, string thing, IReadOnlyList<Vector2> path, DayPart part)
    {
        this.from = from;
        this.to = to;
        this.pose = pose;
        this.stand = stand;
        this.heading = heading;
        this.thing = thing;
        this.path = path;
        this.part = part;
    }
}

public sealed class CityCrowd
{
    public const int Salt = 7301;

    internal sealed class Piece
    {
        public float from, to, pace, shift;
        public CrowdPose pose;
        public Vector2 stand, heading, toward;
        public bool sways;
        public string thing;
        public List<Vector2> path;
        public float[] along;
        public DayPart part;

        public float Metres => along != null && along.Length > 0 ? along[along.Length - 1] : 0f;
    }

    public sealed class CrowdDay
    {
        public int day;
        public int detours, stuck, benchSeats, borrowed, hurried;
        internal Piece[][] tracks;
        internal Dictionary<long, List<int>>[] index;
    }

    public readonly Folk folk;
    public readonly TalkTown town;
    public readonly CrowdSettings settings;
    public readonly Vector2 origin;
    public readonly int across, up;
    readonly bool[] free, kept;
    readonly List<(int di, int dj)> spiral = new();
    readonly Dictionary<(float, float), int> nodeAt = new();
    readonly Dictionary<string, CrowdDay> days = new();
    readonly object guard = new();
    readonly float secondsAnHour;
    public float SecondsAnHour => secondsAnHour;
    Dictionary<int, List<(float from, float to)>> claims;
    Dictionary<int, List<(float from, float to)>> seats;

    public CityCrowd(Folk folk, CrowdSettings settings = null)
    {
        this.folk = folk;
        town = folk.town;
        this.settings = settings ?? town.standing ?? CrowdSettings.Default;
        var s = this.settings;
        secondsAnHour = (float)(folk.settings.daySeconds / 24.0);
        var g = town.ground;
        Vector2 lo, hi;
        if (g != null && g.dry != null)
        {
            lo = g.origin;
            hi = g.Point(g.across - 1, g.up - 1);
        }
        else
        {
            lo = new Vector2(float.MaxValue, float.MaxValue);
            hi = new Vector2(float.MinValue, float.MinValue);
            foreach (var st in town.streets)
                foreach (var p in st.points)
                {
                    lo = Vector2.Min(lo, p);
                    hi = Vector2.Max(hi, p);
                }
            foreach (var h in town.homes)
            {
                lo = Vector2.Min(lo, h.at);
                hi = Vector2.Max(hi, h.at);
            }
            foreach (var sp in town.spots)
            {
                lo = Vector2.Min(lo, sp.at);
                hi = Vector2.Max(hi, sp.at);
            }
            if (lo.x > hi.x)
            {
                lo = Vector2.zero;
                hi = Vector2.zero;
            }
            lo -= Vector2.one * s.worldPad;
            hi += Vector2.one * s.worldPad;
        }
        origin = lo;
        across = Mathf.Max(1, Mathf.CeilToInt((hi.x - lo.x) / s.cellMetres));
        up = Mathf.Max(1, Mathf.CeilToInt((hi.y - lo.y) / s.cellMetres));
        free = new bool[across * up];
        kept = new bool[across * up];
        Lay();
        int r = Mathf.CeilToInt(s.standSearchMetres / s.cellMetres);
        for (int dj = -r; dj <= r; dj++)
            for (int di = -r; di <= r; di++)
                if (di * di + dj * dj <= r * r) spiral.Add((di, dj));
        spiral.Sort((a, b) =>
        {
            int c = (a.di * a.di + a.dj * a.dj).CompareTo(b.di * b.di + b.dj * b.dj);
            if (c != 0) return c;
            c = a.dj.CompareTo(b.dj);
            return c != 0 ? c : a.di.CompareTo(b.di);
        });
        var nodes = folk.routes.graph.nodes;
        for (int k = 0; k < nodes.Count; k++) nodeAt[(nodes[k].x, nodes[k].y)] = k;
        Prune();
    }

    void Prune()
    {
        var nodes = folk.routes.graph.nodes;
        if (nodes.Count == 0) return;
        var reached = new bool[free.Length];
        var queue = new Queue<int>();
        foreach (var n in nodes)
        {
            int c = Free(n) ? Cell(n) : NearestFree(n);
            if (c < 0 || reached[c]) continue;
            reached[c] = true;
            queue.Enqueue(c);
        }
        while (queue.Count > 0)
        {
            int c = queue.Dequeue();
            int i = c % across, j = c / across;
            if (i > 0) Reach(c - 1);
            if (i < across - 1) Reach(c + 1);
            if (j > 0) Reach(c - across);
            if (j < up - 1) Reach(c + across);
        }
        void Reach(int n)
        {
            if (!free[n] || reached[n]) return;
            reached[n] = true;
            queue.Enqueue(n);
        }
        for (int c = 0; c < free.Length; c++) free[c] = reached[c];
        if (town.ground != null && town.ground.things.Count > 0) OnePiece();
    }

    void OnePiece()
    {
        var piece = new int[free.Length];
        var queue = new Queue<int>();
        int pieces = 0, biggest = 0, most = 0;
        for (int start = 0; start < free.Length; start++)
        {
            if (!free[start] || piece[start] != 0) continue;
            int id = ++pieces, size = 0;
            piece[start] = id;
            queue.Enqueue(start);
            while (queue.Count > 0)
            {
                int c = queue.Dequeue(), i = c % across, j = c / across;
                size++;
                if (i > 0) Join(c - 1);
                if (i < across - 1) Join(c + 1);
                if (j > 0) Join(c - across);
                if (j < up - 1) Join(c + across);
            }
            if (size > most)
            {
                most = size;
                biggest = id;
            }
            void Join(int n)
            {
                if (!free[n] || piece[n] != 0) return;
                piece[n] = id;
                queue.Enqueue(n);
            }
        }
        for (int c = 0; c < free.Length; c++) free[c] = free[c] && piece[c] == biggest;
    }

    public float Pad => settings.bodyMetres + settings.cellMetres * 0.7072f;

    public Vector2 Centre(int c) => origin + new Vector2(c % across + 0.5f, c / across + 0.5f) * settings.cellMetres;

    public int Cell(Vector2 p)
    {
        int i = Mathf.FloorToInt((p.x - origin.x) / settings.cellMetres), j = Mathf.FloorToInt((p.y - origin.y) / settings.cellMetres);
        return i < 0 || j < 0 || i >= across || j >= up ? -1 : j * across + i;
    }

    public bool Free(Vector2 p)
    {
        int c = Cell(p);
        return c >= 0 && free[c];
    }

    public int FreeCells
    {
        get
        {
            int n = 0;
            foreach (bool f in free)
                if (f) n++;
            return n;
        }
    }

    void Box(Vector2 lo, Vector2 hi, System.Action<int, Vector2> each)
    {
        float cm = settings.cellMetres;
        int i0 = Mathf.Max(0, Mathf.FloorToInt((lo.x - origin.x) / cm)), i1 = Mathf.Min(across - 1, Mathf.CeilToInt((hi.x - origin.x) / cm));
        int j0 = Mathf.Max(0, Mathf.FloorToInt((lo.y - origin.y) / cm)), j1 = Mathf.Min(up - 1, Mathf.CeilToInt((hi.y - origin.y) / cm));
        for (int j = j0; j <= j1; j++)
            for (int i = i0; i <= i1; i++)
            {
                int c = j * across + i;
                each(c, Centre(c));
            }
    }

    void Lay()
    {
        var g = town.ground;
        for (int c = 0; c < free.Length; c++) free[c] = g == null || g.Dry(Centre(c));
        if (g == null) return;
        float pad = Pad;
        foreach (var w in g.walls)
            foreach (var (a, b) in w.Segments())
            {
                float r = Mathf.Max(w.inner, w.outer) + pad;
                Box(Vector2.Min(a, b) - Vector2.one * r, Vector2.Max(a, b) + Vector2.one * r, (c, p) =>
                {
                    if (TalkStreet.Segment(p, a, b) < r) free[c] = false;
                });
            }
        foreach (var gate in g.gates)
        {
            float r = gate.width + 20f;
            Box(gate.at - Vector2.one * r, gate.at + Vector2.one * r, (c, p) =>
            {
                if (gate.Along(p) <= gate.width * 0.5f - pad && g.Dry(p)) free[c] = true;
            });
        }
        foreach (var b in g.buildings)
        {
            float r = Mathf.Sqrt(b.width * b.width + b.depth * b.depth) * 0.5f + pad;
            Box(b.at - Vector2.one * r, b.at + Vector2.one * r, (c, p) =>
            {
                if (b.Holds(p, pad) && (g.boards == null || g.decks.Count > 0 || !g.boards(p))) free[c] = false;
            });
        }
        float past = settings.thingMetres + settings.cellMetres * 0.7072f;
        Mark(g.things, past, free, false);
        Mark(g.clear, settings.cellMetres * 0.5f, kept, true);
    }

    void Mark(List<TalkBox> boxes, float pad, bool[] cells, bool to)
    {
        foreach (var b in boxes)
        {
            float r = Mathf.Sqrt(b.width * b.width + b.depth * b.depth) * 0.5f + pad;
            Box(b.at - Vector2.one * r, b.at + Vector2.one * r, (c, p) =>
            {
                if (b.Holds(p, pad)) cells[c] = to;
            });
        }
    }

    float U(Person p, int k) => Seeded.Unit(town.seed, town.place, p.index, Salt + k);

    float U(Person p, int day, int k) => Seeded.Unit(town.seed, town.place, p.index, Salt + day * 173 + k);

    public bool Clear(Vector2 a, Vector2 b)
    {
        float step = settings.cellMetres * 0.4f;
        int n = Mathf.Max(1, Mathf.CeilToInt((b - a).magnitude / step));
        for (int k = 0; k <= n; k++)
            if (!Free(Vector2.Lerp(a, b, k / (float)n))) return false;
        return true;
    }

    int NearestFree(Vector2 p)
    {
        int c0 = Cell(p);
        int i0 = c0 >= 0 ? c0 % across : Mathf.Clamp(Mathf.FloorToInt((p.x - origin.x) / settings.cellMetres), 0, across - 1);
        int j0 = c0 >= 0 ? c0 / across : Mathf.Clamp(Mathf.FloorToInt((p.y - origin.y) / settings.cellMetres), 0, up - 1);
        foreach (var (di, dj) in spiral)
        {
            int i = i0 + di, j = j0 + dj;
            if (i < 0 || j < 0 || i >= across || j >= up) continue;
            if (free[j * across + i]) return j * across + i;
        }
        return -1;
    }

    static bool Overlaps(List<(float from, float to)> l, float from, float to)
    {
        foreach (var (a, b) in l)
            if (a < to && from < b) return true;
        return false;
    }

    bool ByTheWall(Vector2 p)
    {
        var g = town.ground;
        if (g == null) return false;
        foreach (var w in g.walls)
            if (w.Distance(p) <= settings.standSearchMetres + settings.cellMetres) return true;
        return false;
    }

    bool AcrossTheWall(Vector2 a, Vector2 b)
    {
        var g = town.ground;
        if (g == null) return false;
        foreach (var w in g.walls)
            foreach (var (p, q) in w.Segments())
                if (Crossing(a, b, p, q, out var x) && !g.gates.Exists(gate => (gate.at - x).magnitude <= gate.width)) return true;
        return false;
    }

    static bool Crossing(Vector2 a, Vector2 b, Vector2 p, Vector2 q, out Vector2 at)
    {
        at = default;
        var r = b - a;
        var s = q - p;
        float d = r.x * s.y - r.y * s.x;
        if (Mathf.Abs(d) < 1e-9f) return false;
        var ap = p - a;
        float t = (ap.x * s.y - ap.y * s.x) / d, u = (ap.x * r.y - ap.y * r.x) / d;
        if (t < 0f || t > 1f || u < 0f || u > 1f) return false;
        at = a + r * t;
        return true;
    }

    Vector2 Claim(Vector2 want, float from, float to)
    {
        int c0 = Cell(want);
        if (c0 < 0) return want;
        int i0 = c0 % across, j0 = c0 / across;
        bool byTheWall = ByTheWall(want);
        var graph = folk.routes.graph;
        float ledge = graph.Ledges ? graph.HeightOf(want) : 0f;
        foreach (var (di, dj) in spiral)
        {
            int i = i0 + di, j = j0 + dj;
            if (i < 0 || j < 0 || i >= across || j >= up) continue;
            int c = j * across + i;
            if (!free[c] || kept[c] || byTheWall && AcrossTheWall(want, Centre(c))) continue;
            if (claims.TryGetValue(c, out var l) && Overlaps(l, from, to) || !Stands(Centre(c)) || !graph.OnOneLedge(ledge, Centre(c)) || Thronged(i, j, from, to)) continue;
            if (l == null) claims[c] = l = new List<(float, float)>();
            l.Add((from, to));
            return Centre(c);
        }
        if (graph.Ledges && OnTheStreet(graph.AlongTheLedge(want, StreetWithin), from, to) is { } street) return street;
        int f = NearestFree(want);
        return f >= 0 ? Centre(f) : want;
    }

    bool Stands(Vector2 p) => town.ground?.stands == null || town.ground.stands(p);

    const float StreetWithin = 40f, ThrongMetres = 3f;
    const int Throng = 4;

    int Taken(int i, int j, int round, float from, float to)
    {
        int many = 0;
        for (int y = Mathf.Max(0, j - round); y <= Mathf.Min(up - 1, j + round); y++)
            for (int x = Mathf.Max(0, i - round); x <= Mathf.Min(across - 1, i + round); x++)
                if (claims.TryGetValue(y * across + x, out var l) && Overlaps(l, from, to)) many++;
        return many;
    }

    bool Thronged(int i, int j, float from, float to) => Taken(i, j, 1, from, to) > 0 && Taken(i, j, Mathf.RoundToInt(ThrongMetres / settings.cellMetres), from, to) >= Throng;

    Vector2? OnTheStreet(List<Vector2> places, float from, float to)
    {
        foreach (var p in places)
        {
            int c = Cell(p);
            if (c < 0 || !free[c] || kept[c] || claims.TryGetValue(c, out var l) && Overlaps(l, from, to) || !Stands(p) || Thronged(c % across, c / across, from, to)) continue;
            AddClaim(p, from, to);
            return Centre(c);
        }
        return places.Count > 0 ? places[0] : null;
    }

    bool Seat(Vector2 near, float from, float to, out Vector2 at, out Vector2 facing)
    {
        at = near;
        facing = Vector2.up;
        var g = town.ground;
        if (g == null || g.benches.Count == 0) return false;
        var order = new List<int>();
        for (int k = 0; k < g.benches.Count; k++)
            if ((g.benches[k].at - near).magnitude <= settings.benchMetres && folk.routes.graph.OnOneLedge(near, g.benches[k].at)) order.Add(k);
        order.Sort((a, b) =>
        {
            int c = (g.benches[a].at - near).sqrMagnitude.CompareTo((g.benches[b].at - near).sqrMagnitude);
            return c != 0 ? c : a.CompareTo(b);
        });
        foreach (int k in order)
        {
            var bench = g.benches[k];
            var along = new Vector2(bench.facing.y, -bench.facing.x);
            for (int s = 0; s < 2; s++)
            {
                var p = bench.at + along * (s == 0 ? -settings.benchSeatMetres : settings.benchSeatMetres) + bench.facing * 0.2f;
                if (!Free(p) || g.stands != null && !g.stands(p)) continue;
                int key = k * 2 + s;
                if (seats.TryGetValue(key, out var l) && Overlaps(l, from, to)) continue;
                var round = Around(p);
                if (round.Exists(c => claims.TryGetValue(c, out var taken) && Overlaps(taken, from, to))) continue;
                foreach (int c in round) AddClaim(Centre(c), from, to);
                if (l == null) seats[key] = l = new List<(float, float)>();
                l.Add((from, to));
                at = p;
                facing = bench.facing;
                return true;
            }
        }
        return false;
    }

    bool MatSeat(Person p, TalkSpot fire, float from, float to, out Vector2 at, out Vector2 facing)
    {
        at = fire.at;
        facing = Vector2.up;
        var g = town.ground;
        if (g == null || g.mats.Count == 0) return false;
        var near = p.home != null ? p.home.at : fire.at;
        int best = -1;
        float d = float.PositiveInfinity;
        for (int k = 0; k < g.mats.Count; k++)
        {
            var m = g.mats[k].at;
            int c = Cell(m);
            float e = (m - near).magnitude + settings.fireLean * (m - fire.at).magnitude;
            if (e >= d || !Free(m) || claims.TryGetValue(c, out var taken) && Overlaps(taken, from, to)) continue;
            d = e;
            best = k;
        }
        if (best < 0) return false;
        at = g.mats[best].at;
        facing = g.mats[best].facing;
        foreach (int c in Around(at)) AddClaim(Centre(c), from, to);
        return true;
    }

    sealed class Heap
    {
        readonly List<(float k, int c)> h = new();

        public int Count => h.Count;

        public void Push(float k, int c)
        {
            h.Add((k, c));
            int i = h.Count - 1;
            while (i > 0)
            {
                int p = (i - 1) / 2;
                if (Less(h[p], h[i])) break;
                (h[p], h[i]) = (h[i], h[p]);
                i = p;
            }
        }

        static bool Less((float k, int c) a, (float k, int c) b) => a.k < b.k || a.k == b.k && a.c <= b.c;

        public int Pop()
        {
            var top = h[0];
            var last = h[h.Count - 1];
            h.RemoveAt(h.Count - 1);
            if (h.Count > 0)
            {
                h[0] = last;
                int i = 0;
                while (true)
                {
                    int l = i * 2 + 1, r = l + 1, m = i;
                    if (l < h.Count && !Less(h[m], h[l])) m = l;
                    if (r < h.Count && !Less(h[m], h[r])) m = r;
                    if (m == i) break;
                    (h[m], h[i]) = (h[i], h[m]);
                    i = m;
                }
            }
            return top.c;
        }
    }

    List<Vector2> Around(Vector2 a, Vector2 b)
    {
        int s0 = Free(a) ? Cell(a) : NearestFree(a), s1 = Free(b) ? Cell(b) : NearestFree(b);
        if (s0 < 0 || s1 < 0) return null;
        var best = new Dictionary<int, (float cost, int came)>();
        var open = new Heap();
        var goal = Centre(s1);
        best[s0] = (0f, -1);
        open.Push((Centre(s0) - goal).magnitude, s0);
        int popped = 0;
        bool found = false;
        while (open.Count > 0 && popped < settings.mostSearch)
        {
            int c = open.Pop();
            popped++;
            if (c == s1)
            {
                found = true;
                break;
            }
            float here = best[c].cost;
            int i = c % across, j = c / across;
            for (int dj = -1; dj <= 1; dj++)
                for (int di = -1; di <= 1; di++)
                {
                    if (di == 0 && dj == 0) continue;
                    int ni = i + di, nj = j + dj;
                    if (ni < 0 || nj < 0 || ni >= across || nj >= up) continue;
                    int n = nj * across + ni;
                    if (!free[n]) continue;
                    if (di != 0 && dj != 0 && (!free[j * across + ni] || !free[nj * across + i])) continue;
                    float e = here + (di != 0 && dj != 0 ? 1.41421356f : 1f) * settings.cellMetres;
                    if (best.TryGetValue(n, out var had) && e >= had.cost) continue;
                    best[n] = (e, c);
                    open.Push(e + (Centre(n) - goal).magnitude, n);
                }
        }
        if (!found) return null;
        var cells = new List<Vector2>();
        for (int c = s1; c >= 0; c = best[c].came) cells.Add(Centre(c));
        cells.Reverse();
        cells[0] = Free(a) ? a : cells[0];
        cells[cells.Count - 1] = Free(b) ? b : cells[cells.Count - 1];
        var pulled = new List<Vector2> { cells[0] };
        int at = 0;
        while (at < cells.Count - 1)
        {
            int far = at + 1;
            for (int k = cells.Count - 1; k > at + 1; k--)
                if (Clear(cells[at], cells[k]))
                {
                    far = k;
                    break;
                }
            pulled.Add(cells[far]);
            at = far;
        }
        if (!Free(a)) pulled.Insert(0, a);
        if (!Free(b)) pulled.Add(b);
        return pulled;
    }

    public bool ComesTo(Vector2 to) => NearestFree(to) is var c && c >= 0 && (Centre(c) - to).magnitude <= NearlyThere;

    public List<Vector2> WayTo(Vector2 from, Vector2 to)
    {
        if (!ComesTo(to)) return null;
        int c = NearestFree(to);
        var last = Centre(c);
        var way = Clear(from, last) ? new List<Vector2> { from, last } : Around(from, last);
        if (way == null) return null;
        if ((last - to).sqrMagnitude > 1e-4f) way.Add(to);
        return way;
    }

    const float NearlyThere = 1.4f;

    Vector2 DoorStep(Person p, TalkHome home, Vector2 fallback, int salt)
    {
        if (home == null) return Snap(fallback);
        var f = home.front.sqrMagnitude > 1e-6f ? home.front.normalized : Vector2.zero;
        if (f == Vector2.zero) return Snap(home.at);
        var side = new Vector2(f.y, -f.x);
        return Snap(home.door + f * settings.doorStepMetres + side * ((U(p, salt) - 0.5f) * settings.doorSpreadMetres));
    }

    Vector2 SpotStep(Person p, TalkSpot spot, int salt)
    {
        var f = spot.front.sqrMagnitude > 1e-6f ? spot.front.normalized : Vector2.zero;
        if (f == Vector2.zero) return Snap(spot.at);
        var side = new Vector2(f.y, -f.x);
        return Snap(spot.door + f * settings.doorStepMetres + side * ((U(p, salt) - 0.5f) * settings.doorSpreadMetres));
    }

    const int WorksTries = 10;

    Vector2 AboutTheWorks(Person p, Vector2 from)
    {
        for (int k = 0; k < WorksTries; k++)
        {
            float a = U(p, 60 + k) * Mathf.PI * 2f, r = settings.worksWideMetres * Mathf.Sqrt(0.04f + 0.96f * U(p, 80 + k));
            var at = from + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r;
            if (Free(at) && (town.ground?.Dry(at) ?? true) && Stands(at) && folk.routes.graph.OnOneLedge(from, at)) return at;
        }
        return Snap(from);
    }

    Vector2 Snap(Vector2 p)
    {
        if (Free(p)) return p;
        int c = NearestFree(p);
        return c >= 0 ? Centre(c) : p;
    }

    bool AtHome(Person p, DayPart part) => part.spot == null && (p.home == null || (part.at - p.home.at).magnitude <= folk.settings.homeSpreadMetres + 0.01f);

    CrowdPose PoseOf(Person p, DayPart part)
    {
        bool old = p.age == AgeBand.Old;
        switch (part.doing)
        {
            case Doing.Asleep:
                return CrowdPose.Asleep;
            case Doing.Home:
            case Doing.Shelter:
                return CrowdPose.Indoors;
            case Doing.Rest:
                return part.spot == null ? CrowdPose.Indoors : CrowdPose.Sitting;
            case Doing.Gather:
                if (part.spot != null && part.spot.kind == TalkSpotKind.Inn) return part.outside ? InnPose(p) : CrowdPose.Indoors;
                return CrowdPose.Sitting;
            case Doing.Linger:
                if (part.spot != null) return CrowdPose.Standing;
                return AtHome(p, part) ? old ? CrowdPose.Sitting : CrowdPose.Standing : CrowdPose.Sitting;
            case Doing.Great:
                return CrowdPose.Sitting;
            case Doing.Hold:
                return AtHome(p, part) || part.spot != null && part.spot.kind == TalkSpotKind.Inn ? CrowdPose.Indoors : CrowdPose.Standing;
            case Doing.Work:
                if (old && (part.spot != null || !settings.oldAtTheirCraft)) return CrowdPose.Sitting;
                if (part.spot == null) return folk.settings.CraftOf(p.job)?.pose ?? CrowdPose.AtWork;
                return part.spot != null && part.spot.kind == TalkSpotKind.Market && town.ground != null && town.ground.stalls.Count > 0 ? CrowdPose.Keeping : CrowdPose.AtWork;
            case Doing.Market:
                return old ? CrowdPose.Sitting : town.ground != null && town.ground.stalls.Count > 0 ? CrowdPose.Buying : CrowdPose.Standing;
            case Doing.Play:
                return p.age == AgeBand.Child ? CrowdPose.Playing : CrowdPose.Standing;
            default:
                return CrowdPose.Standing;
        }
    }

    CrowdPose InnPose(Person p) => U(p, 12) < folk.settings.innSitShare ? CrowdPose.Sitting : CrowdPose.Standing;

    public const string Cup = "cup";

    bool TableSeat(TalkSpot inn, float from, float to, out Vector2 at, out Vector2 facing)
    {
        at = inn.door;
        facing = Vector2.up;
        var g = town.ground;
        if (g == null) return false;
        var order = new List<int>();
        for (int k = 0; k < g.tableBenches.Count; k++)
            if ((g.tableBenches[k].at - inn.door).magnitude <= settings.innMetres) order.Add(k);
        order.Sort((a, b) =>
        {
            int c = (g.tableBenches[a].at - inn.door).sqrMagnitude.CompareTo((g.tableBenches[b].at - inn.door).sqrMagnitude);
            return c != 0 ? c : a.CompareTo(b);
        });
        foreach (int k in order)
        {
            var bench = g.tableBenches[k];
            var along = new Vector2(bench.facing.y, -bench.facing.x);
            for (int s = 0; s < settings.tableSeats; s++)
            {
                var p = bench.at + along * ((s - (settings.tableSeats - 1) * 0.5f) * settings.benchSeatMetres);
                int key = -1 - (k * settings.tableSeats + s);
                if (seats.TryGetValue(key, out var l) && Overlaps(l, from, to)) continue;
                AddClaim(p, from, to);
                if (l == null) seats[key] = l = new List<(float, float)>();
                l.Add((from, to));
                at = p;
                facing = bench.facing;
                return true;
            }
        }
        return false;
    }

    Vector2 ByTheLight(Person p, TalkSpot inn, int day)
    {
        var g = town.ground;
        TalkThing light = null;
        if (g != null)
            foreach (var l in g.innLights)
                if ((l.at - inn.door).magnitude <= settings.innMetres && (light == null || (l.at - inn.door).sqrMagnitude < (light.at - inn.door).sqrMagnitude)) light = l;
        var middle = light != null ? light.at : inn.door + (inn.front.sqrMagnitude > 1e-6f ? inn.front.normalized : Vector2.up) * settings.workOutMetres;
        float a = U(p, day, 13) * Mathf.PI * 2f, r = settings.cupFromMetres + U(p, day, 14) * settings.cupSpreadMetres;
        return middle + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r;
    }

    Vector2 HiddenAt(Person p, DayPart part, int k)
    {
        if (part.spot != null) return SpotStep(p, part.spot, 40 + k % 3);
        if (part.doing == Doing.Hold && !AtHome(p, part)) return Snap(part.at);
        return DoorStep(p, p.home, part.at, 41);
    }

    void GoesInRatherThanWorkOff(Piece piece, DayPart part)
    {
        var spot = part.spot;
        if (settings.worksOff == null || spot == null || part.doing != Doing.Work || !Townsfolk.BigWorks(spot) || !settings.worksOff(piece.stand)) return;
        int c = Free(spot.door) ? -1 : NearestFree(spot.door);
        piece.pose = CrowdPose.Indoors;
        piece.stand = c < 0 ? spot.door : Centre(c);
    }

    Piece Stay(Person p, PersonDay d, int day, int k, Piece before)
    {
        var s = settings;
        var g = town.ground;
        var part = d.parts[k];
        float begins = WalkedTime.Clock(part.from), until = WalkedTime.Clock(part.to);
        for (int n = k + 1; n < d.parts.Count && !d.parts[n].Walking && (d.parts[n].at - part.at).sqrMagnitude < 1e-6f; n++) until = WalkedTime.Clock(d.parts[n].to);
        var piece = new Piece { from = WalkedTime.Clock(part.from), to = WalkedTime.Clock(part.to), pose = PoseOf(p, part), part = part };
        if (piece.pose == CrowdPose.Crafting) piece.thing = folk.settings.CraftOf(p.job)?.thing;
        bool atTheInn = part.doing == Doing.Gather && part.outside && part.spot != null && part.spot.kind == TalkSpotKind.Inn;
        if ((s.posted?.Invoke(p, part) ?? s.worksAt?.Invoke(p, part)) is { } post)
        {
            piece.pose = post.pose;
            piece.thing = null;
            piece.stand = post.stand;
            piece.heading = post.heading;
            piece.toward = post.stand + post.heading;
            AddClaim(post.stand, begins, until);
            return piece;
        }
        if (CallAt(p, part) is { } call)
        {
            piece.pose = call.pose;
            piece.thing = null;
            piece.stand = call.stand;
            piece.heading = call.heading;
            piece.toward = call.stand + call.heading;
            AddClaim(call.stand, begins, until);
            return piece;
        }
        if (!CrowdFigure.Out(piece.pose))
        {
            piece.stand = HiddenAt(p, part, k);
            return piece;
        }
        if (before != null && CrowdFigure.Out(before.pose) && before.path == null && (before.part.at - part.at).sqrMagnitude < 1e-6f)
        {
            piece.stand = before.stand;
            piece.heading = before.heading;
            piece.toward = before.toward;
            if (piece.pose == CrowdPose.Sitting && before.pose != CrowdPose.Sitting)
            {
                piece.pose = before.pose;
                piece.thing = before.thing;
            }
            GoesInRatherThanWorkOff(piece, part);
            return piece;
        }
        Vector2 want = part.at, toward = part.spot != null ? part.spot.at : part.at;
        var spot = part.spot;
        TalkThing stall = null;
        if (atTheInn)
        {
            if (piece.pose == CrowdPose.Sitting && TableSeat(spot, begins, until, out var place, out var looks))
            {
                piece.stand = place;
                piece.heading = looks;
                piece.toward = place + looks;
                return piece;
            }
            piece.pose = CrowdPose.Standing;
            piece.thing = Cup;
            want = ByTheLight(p, spot, day);
            toward = g != null && g.innLights.Count > 0 ? g.innLights[0].at : spot.door;
        }
        else if (part.doing == Doing.Linger && spot == null && AtHome(p, part) && p.home != null)
        {
            want = DoorStep(p, p.home, part.at, 41);
            toward = want + (p.home.front.sqrMagnitude > 1e-6f ? p.home.front.normalized : Vector2.up);
        }
        else if ((piece.pose == CrowdPose.Keeping || piece.pose == CrowdPose.Buying) && g != null && g.stalls.Count > 0)
        {
            int pick = piece.pose == CrowdPose.Keeping ? (int)(U(p, 3) * g.stalls.Count) : (int)(U(p, day, 4) * g.stalls.Count);
            stall = g.stalls[Mathf.Clamp(pick, 0, g.stalls.Count - 1)];
            want = piece.pose == CrowdPose.Keeping ? stall.at - stall.facing * s.keeperMetres : stall.at + stall.facing * s.stallMetres + new Vector2(stall.facing.y, -stall.facing.x) * ((U(p, day, 5) - 0.5f) * 2f);
            toward = stall.at;
        }
        else if (part.doing == Doing.Work && spot == null && p.home?.craft != null)
        {
            want = p.home.craft.at + p.home.craft.facing * s.keeperMetres;
            toward = p.home.craft.at;
        }
        else if (part.doing == Doing.Work && spot == null && p.home != null)
        {
            want = DoorStep(p, p.home, part.at, 42) + (p.home.front.sqrMagnitude > 1e-6f ? p.home.front.normalized : Vector2.zero) * 0.6f;
            toward = want + (p.home.front.sqrMagnitude > 1e-6f ? p.home.front.normalized : Vector2.up);
        }
        else if (part.doing == Doing.Visit && p.owedBy?.home != null)
        {
            want = DoorStep(p, p.owedBy.home, part.at, 43);
            toward = p.owedBy.home.door;
        }
        else if (spot != null && town.kind == SettlementKind.City && part.doing == Doing.Work && Townsfolk.BigWorks(spot))
        {
            var from = spot.front.sqrMagnitude > 1e-6f ? spot.door + spot.front.normalized * s.workOutMetres : spot.at;
            want = AboutTheWorks(p, from);
            toward = from;
        }
        else if (spot != null && spot.front.sqrMagnitude > 1e-6f && (part.doing == Doing.Work || part.doing == Doing.Rest || part.doing == Doing.Linger || part.doing == Doing.Great || part.doing == Doing.Gather || part.doing == Doing.Hold || part.doing == Doing.Watch || part.doing == Doing.Market))
        {
            var f = spot.front.normalized;
            var side = new Vector2(f.y, -f.x);
            want = spot.door + f * (s.workOutMetres + U(p, 6) * 2f) + side * ((U(p, 7) - 0.5f) * s.workSpreadMetres);
            toward = want + f;
        }
        else if (part.doing == Doing.Gather && spot == null && p.home != null && folk.routes.graph.nodes.Count > 0)
            toward = folk.routes.graph.nodes[folk.routes.NodeOf(p.home.at)];
        else if (part.doing == Doing.Play)
        {
            var green = folk.PlayPlace(p);
            if (green != null && green.Holds(part.at)) toward = green.at;
            piece.sways = true;
        }
        if (part.doing == Doing.Great && spot != null && MatSeat(p, spot, begins, until, out var mat, out var fireward))
        {
            piece.stand = mat;
            piece.heading = fireward;
            piece.toward = mat + fireward;
            return piece;
        }
        if (piece.pose == CrowdPose.Sitting && Seat(want, begins, until, out var seat, out var facing))
        {
            piece.stand = seat;
            piece.heading = facing;
            piece.toward = seat + facing;
            return piece;
        }
        if (part.spot != null && AcrossTheWall(part.spot.at, want)) want = part.spot.at;
        piece.stand = Claim(want, begins, until);
        GoesInRatherThanWorkOff(piece, part);
        piece.toward = toward;
        var look = toward - piece.stand;
        float a = U(p, 8) * Mathf.PI * 2f;
        piece.heading = look.sqrMagnitude > 0.04f ? look.normalized : new Vector2(Mathf.Cos(a), Mathf.Sin(a));
        if (stall != null) piece.heading = piece.pose == CrowdPose.Keeping ? stall.facing : -stall.facing;
        return piece;
    }

    List<int> Around(Vector2 p)
    {
        var round = new List<int>();
        int c0 = Cell(p);
        if (c0 < 0) return round;
        round.Add(c0);
        int i0 = c0 % across, j0 = c0 / across;
        for (int dj = -1; dj <= 1; dj++)
            for (int di = -1; di <= 1; di++)
            {
                int i = i0 + di, j = j0 + dj;
                if ((di == 0 && dj == 0) || i < 0 || j < 0 || i >= across || j >= up) continue;
                int c = j * across + i;
                if ((Centre(c) - p).magnitude < settings.cellMetres) round.Add(c);
            }
        return round;
    }

    void AddClaim(Vector2 at, float from, float to)
    {
        int c = Cell(at);
        if (c < 0) return;
        if (!claims.TryGetValue(c, out var l)) claims[c] = l = new List<(float, float)>();
        l.Add((from, to));
    }

    Piece Walk(Person p, DayPart part, Vector2 start, Vector2 end, Piece before, CrowdDay cd)
    {
        var s = settings;
        var raw = s.posted != null ? folk.routes.Walk(start, end, true) : part.path ?? new List<Vector2> { part.at, part.end };
        var pts = new List<Vector2> { start };
        float side = s.sideShare + s.sideGive * (U(p, 9) * 2f - 1f);
        var nodes = folk.routes.graph.nodes;
        for (int j = 1; j < raw.Count - 1; j++)
        {
            var q = raw[j];
            if (nodeAt.TryGetValue((q.x, q.y), out int n))
            {
                var dir = raw[j + 1] - raw[j - 1];
                if (dir.sqrMagnitude > 1e-6f)
                {
                    dir.Normalize();
                    var right = new Vector2(dir.y, -dir.x);
                    var o = q + right * (folk.routes.graph.streetOf[n].half * side);
                    if (Free(o)) q = o;
                }
            }
            pts.Add(q);
        }
        pts.Add(end);
        var way = new List<Vector2> { pts[0] };
        for (int k = 1; k < pts.Count; k++)
        {
            var a = way[way.Count - 1];
            var b = pts[k];
            if ((b - a).sqrMagnitude < 1e-6f) continue;
            if (!Free(b) && k < pts.Count - 1) continue;
            if (Clear(a, b))
            {
                way.Add(b);
                continue;
            }
            var round = Around(a, b);
            if (round == null)
            {
                cd.stuck++;
                way.Add(b);
                continue;
            }
            cd.detours++;
            for (int m = 1; m < round.Count; m++)
                if ((round[m] - way[way.Count - 1]).sqrMagnitude > 1e-6f) way.Add(round[m]);
        }
        if (way.Count == 1) way.Add(end);
        var piece = new Piece { from = WalkedTime.Clock(part.from), to = WalkedTime.Clock(part.to), pose = CrowdPose.Walking, path = way, along = TownRoutes.Along(way), part = part };
        piece.shift = Mathf.Min(s.shiftMetres, piece.Metres * s.shiftShare) * (U(p, 11) * 2f - 1f);
        Pace(piece);
        bool fromMarket = before != null && before.part.doing == Doing.Market;
        bool work = p.age != AgeBand.Child && (part.toward == Doing.Work || before != null && before.part.doing == Doing.Work);
        if (fromMarket)
        {
            piece.pose = CrowdPose.Carrying;
            piece.thing = before.part.good ?? "market";
        }
        else if (work && p.trade != null)
        {
            piece.pose = CrowdPose.Carrying;
            piece.thing = p.trade;
        }
        if (HomeWithALamp(p, piece.from))
        {
            piece.pose = CrowdPose.Carrying;
            piece.thing = TownCalls.CarriedLamp;
        }
        return piece;
    }

    TownCall CallAt(Person p, DayPart part)
    {
        foreach (var call in folk.CallsOf(p))
            if (part.doing == call.doing && (part.at - call.stand).sqrMagnitude < 1e-6f) return call;
        return null;
    }

    bool HomeWithALamp(Person p, float hour)
    {
        foreach (var call in folk.CallsOf(p))
            if (TownCalls.HomeWithALamp(call, hour)) return true;
        return false;
    }

    void Pace(Piece piece)
    {
        float seconds = (piece.to - piece.from) * secondsAnHour;
        piece.pace = seconds > 1e-4f ? (piece.Metres + Mathf.Abs(piece.shift) * Mathf.PI) / seconds : 0f;
    }

    void Borrow(Piece[] pieces, CrowdDay cd)
    {
        var s = settings;
        float stroll = folk.settings.WalkMetresASecond * s.strollGive;
        for (int k = 0; k < pieces.Length; k++)
        {
            var w = pieces[k];
            if (w.path == null || w.pace <= stroll) continue;
            float want = (w.Metres + Mathf.Abs(w.shift) * Mathf.PI) / stroll / secondsAnHour - (w.to - w.from);
            var before = k > 0 && pieces[k - 1].path == null ? pieces[k - 1] : null;
            var after = k + 1 < pieces.Length && pieces[k + 1].path == null ? pieces[k + 1] : null;
            for (int round = 0; round < 2 && want > 1e-5f; round++)
            {
                bool hiddenOnly = round == 0;
                if (before != null && (!hiddenOnly || !CrowdFigure.Out(before.pose)))
                {
                    float spare = (before.to - before.from) * (CrowdFigure.Out(before.pose) ? s.borrowShare : 1f) - s.leastStayHours;
                    float take = Mathf.Clamp(want, 0f, Mathf.Max(0f, spare));
                    before.to -= take;
                    w.from -= take;
                    want -= take;
                }
                if (after != null && want > 1e-5f && (!hiddenOnly || !CrowdFigure.Out(after.pose)))
                {
                    float spare = (after.to - after.from) * (CrowdFigure.Out(after.pose) ? s.borrowShare : 1f) - s.leastStayHours;
                    float take = Mathf.Clamp(want, 0f, Mathf.Max(0f, spare));
                    after.from += take;
                    w.to += take;
                    want -= take;
                }
            }
            if (want > 1e-5f) cd.hurried++;
            else cd.borrowed++;
            Pace(w);
        }
    }

    static string Key(int day, DaySky sky, Settlement stock) => day + ":" + sky.Key + (stock != null ? "s" + stock.place : "");

    public CrowdDay Day(int day, DaySky sky = null, Settlement stock = null)
    {
        bool fair = sky == null && stock == null;
        if (sunOfDays != WalkedTime.Sun)
            lock (guard)
            {
                days.Clear();
                lastFair = null;
                lastSky = null;
                sunOfDays = WalkedTime.Sun;
            }
        if (fair && lastFair is { } was && was.day == day) return was.cd;
        if (!fair && stock == null && lastSky is { } seen && seen.day == day && ReferenceEquals(seen.sky, sky)) return seen.cd;
        var given = sky;
        sky ??= DaySky.Fair();
        string key = Key(day, sky, stock);
        lock (guard)
        {
            if (!days.TryGetValue(key, out var cd))
            {
                cd = Prepare(day, sky, stock);
                days[key] = cd;
            }
            if (fair) lastFair = new HeldDay(day, null, cd);
            else if (stock == null) lastSky = new HeldDay(day, given, cd);
            return cd;
        }
    }

    sealed class HeldDay
    {
        public readonly int day;
        public readonly DaySky sky;
        public readonly CrowdDay cd;

        public HeldDay(int day, DaySky sky, CrowdDay cd)
        {
            this.sky = sky;
            this.day = day;
            this.cd = cd;
        }
    }

    volatile HeldDay lastFair, lastSky;
    float sunOfDays = float.NaN;

    void HeldWhileAway(Piece[] pieces, PersonDay d)
    {
        for (int k = 1; k + 1 < pieces.Length; k++)
        {
            if (!d.parts[k].Walking || pieces[k - 1] is not { } before || pieces[k + 1] is not { } after) continue;
            if (!CrowdFigure.Out(before.pose) || !CrowdFigure.Out(after.pose) || (before.stand - after.stand).sqrMagnitude > SamePlace * SamePlace) continue;
            float from = WalkedTime.Clock(d.parts[k].from), to = WalkedTime.Clock(d.parts[k].to);
            if (Around(before.stand).Exists(c => claims.TryGetValue(c, out var taken) && Overlaps(taken, from, to)))
            {
                after.stand = Claim(after.stand, after.from, after.to);
                if (after.pose == CrowdPose.Sitting) after.pose = CrowdPose.Standing;
                continue;
            }
            foreach (int c in Around(before.stand)) AddClaim(Centre(c), from, to);
        }
    }

    const float SamePlace = 0.5f;

    CrowdDay Prepare(int day, DaySky sky, Settlement stock)
    {
        claims = new Dictionary<int, List<(float, float)>>();
        seats = new Dictionary<int, List<(float, float)>>();
        var cd = new CrowdDay { day = day, tracks = new Piece[folk.people.Count][] };
        foreach (var p in folk.people)
        {
            var d = folk.Day(p, day, sky, stock);
            var pieces = new Piece[d.parts.Count];
            Piece last = null;
            for (int k = 0; k < d.parts.Count; k++)
            {
                if (d.parts[k].Walking) continue;
                Piece before = k > 0 && !d.parts[k - 1].Walking ? last : null;
                pieces[k] = Stay(p, d, day, k, before);
                last = pieces[k];
            }
            HeldWhileAway(pieces, d);
            for (int k = 0; k < d.parts.Count; k++)
            {
                if (!d.parts[k].Walking) continue;
                var before = k > 0 ? pieces[k - 1] : null;
                var after = k + 1 < pieces.Length ? pieces[k + 1] : null;
                var start = before == null ? DoorStep(p, p.home, d.parts[k].at, 41) : before.path != null ? before.path[before.path.Count - 1] : before.stand;
                var end = after != null ? after.stand : DoorStep(p, p.home, d.parts[k].end, 41);
                pieces[k] = Walk(p, d.parts[k], start, end, before, cd);
            }
            Borrow(pieces, cd);
            Hurries(pieces, sky);
            cd.tracks[p.index] = pieces;
        }
        foreach (var l in seats.Values) cd.benchSeats += l.Count;
        claims = null;
        seats = null;
        Index(cd);
        return cd;
    }

    public const float HurriesBy = 1.4f;

    static float WetShare(DaySky sky, float from, float to)
    {
        float wet = 0f;
        for (int h = Mathf.FloorToInt(from); h <= Mathf.FloorToInt(Mathf.Min(to, 23.99f)); h++)
            if (sky.At(h) is TalkSign.Rain or TalkSign.Storm) wet += Mathf.Min(to, h + 1f) - Mathf.Max(from, h);
        return to > from ? Mathf.Clamp01(wet / (to - from)) : 0f;
    }

    static void Hurries(Piece[] pieces, DaySky sky)
    {
        for (int k = 0; k + 1 < pieces.Length; k++)
        {
            if (pieces[k] is not { path: not null } walk || pieces[k + 1] == null) continue;
            float by = Mathf.Lerp(1f, HurriesBy, WetShare(sky, walk.from, walk.to)), lasts = walk.to - walk.from;
            if (by == 1f) continue;
            walk.to = walk.from + lasts / by;
            walk.pace *= by;
            if (pieces[k + 1].path != null) pieces[k + 1].to -= pieces[k + 1].from - walk.to;
            pieces[k + 1].from = walk.to;
            if (pieces[k + 1].path != null && k + 2 < pieces.Length && pieces[k + 2] != null) pieces[k + 2].from = pieces[k + 1].to;
        }
    }

    void Index(CrowdDay cd)
    {
        var s = settings;
        int buckets = Mathf.CeilToInt(24f / s.bucketHours);
        cd.index = new Dictionary<long, List<int>>[buckets];
        for (int b = 0; b < buckets; b++) cd.index[b] = new Dictionary<long, List<int>>();
        for (int who = 0; who < cd.tracks.Length; who++)
        {
            var track = cd.tracks[who];
            if (track == null) continue;
            foreach (var piece in track)
            {
                if (piece == null || !CrowdFigure.Out(piece.pose)) continue;
                int b0 = Mathf.Clamp(Mathf.FloorToInt(piece.from / s.bucketHours), 0, buckets - 1), b1 = Mathf.Clamp(Mathf.CeilToInt(piece.to / s.bucketHours) - 1, 0, buckets - 1);
                for (int b = b0; b <= b1; b++)
                {
                    float t0 = Mathf.Max(piece.from, b * s.bucketHours), t1 = Mathf.Min(piece.to, (b + 1) * s.bucketHours);
                    var lo = new Vector2(float.MaxValue, float.MaxValue);
                    var hi = new Vector2(float.MinValue, float.MinValue);
                    for (int k = 0; k <= s.indexSamples; k++)
                    {
                        var at = Place(piece, Mathf.Lerp(t0, t1, k / (float)s.indexSamples));
                        lo = Vector2.Min(lo, at);
                        hi = Vector2.Max(hi, at);
                    }
                    lo -= Vector2.one * s.indexPadMetres;
                    hi += Vector2.one * s.indexPadMetres;
                    int i0 = Mathf.FloorToInt(lo.x / s.indexMetres), i1 = Mathf.FloorToInt(hi.x / s.indexMetres);
                    int j0 = Mathf.FloorToInt(lo.y / s.indexMetres), j1 = Mathf.FloorToInt(hi.y / s.indexMetres);
                    for (int j = j0; j <= j1; j++)
                        for (int i = i0; i <= i1; i++)
                        {
                            long key = ((long)i << 32) ^ (uint)j;
                            if (!cd.index[b].TryGetValue(key, out var l)) cd.index[b][key] = l = new List<int>();
                            if (l.Count == 0 || l[l.Count - 1] != who) l.Add(who);
                        }
                }
            }
        }
    }

    static Vector2 Place(Piece piece, float hour)
    {
        if (piece.path == null) return piece.stand;
        return Along(piece, Metre(piece, hour), out _);
    }

    static float Metre(Piece piece, float hour)
    {
        float t = piece.to > piece.from ? Mathf.Clamp01((hour - piece.from) / (piece.to - piece.from)) : 1f;
        return Mathf.Clamp(t * piece.Metres + piece.shift * Mathf.Sin(t * Mathf.PI), 0f, piece.Metres);
    }

    static Vector2 Along(Piece piece, float m, out Vector2 dir)
    {
        var path = piece.path;
        var along = piece.along;
        int lo = 0, hi = along.Length - 1;
        while (hi - lo > 1)
        {
            int mid = (lo + hi) / 2;
            if (along[mid] <= m) lo = mid;
            else hi = mid;
        }
        var seg = path[hi] - path[lo];
        dir = seg.sqrMagnitude > 1e-8f ? seg.normalized : Vector2.up;
        float len = along[hi] - along[lo];
        return len <= 1e-6f ? path[lo] : Vector2.Lerp(path[lo], path[hi], (m - along[lo]) / len);
    }

    static Piece PieceAt(Piece[] track, float hour)
    {
        int lo = 0, hi = track.Length - 1;
        while (lo < hi)
        {
            int mid = (lo + hi + 1) / 2;
            if (track[mid].from <= hour) lo = mid;
            else hi = mid - 1;
        }
        return track[lo];
    }

    CrowdFigure Figure(Person p, Piece[] track, float hour)
    {
        hour = Mathf.Clamp(hour, 0f, 24f);
        var piece = PieceAt(track, hour);
        var f = new CrowdFigure { who = p, pose = piece.pose, thing = piece.thing };
        if (piece.path != null)
        {
            f.at = Along(piece, Metre(piece, hour), out var dir);
            f.heading = dir;
            f.pace = piece.pace;
            return f;
        }
        f.at = piece.stand;
        f.heading = piece.heading;
        if (piece.sways)
        {
            float phase = U(p, 10) * Mathf.PI * 2f;
            float a = settings.swayDegrees * Mathf.Deg2Rad * Mathf.Sin(hour * secondsAnHour / settings.swaySeconds * Mathf.PI * 2f + phase);
            float c = Mathf.Cos(a), s = Mathf.Sin(a);
            f.heading = new Vector2(piece.heading.x * c - piece.heading.y * s, piece.heading.x * s + piece.heading.y * c);
        }
        return f;
    }

    public CrowdFigure Of(Person p, int day, float hour, DaySky sky = null, Settlement stock = null) => Figure(p, Day(day, sky, stock).tracks[p.index], WalkedTime.Clock(hour));

    public List<CrowdStay> Stays(Person p, int day, DaySky sky = null, Settlement stock = null)
    {
        var stays = new List<CrowdStay>();
        foreach (var t in Day(day, sky, stock).tracks[p.index]) stays.Add(new CrowdStay(t.from, t.to, t.pose, t.stand, t.heading, t.thing, t.path, t.part));
        return stays;
    }

    public List<CrowdFigure> Everyone(int day, float hour, DaySky sky = null, Settlement stock = null)
    {
        var cd = Day(day, sky, stock);
        var all = new List<CrowdFigure>(folk.people.Count);
        hour = WalkedTime.Clock(hour);
        foreach (var p in folk.people) all.Add(Figure(p, cd.tracks[p.index], hour));
        return all;
    }

    public int Seen(double world, Vector2 eye, float reach, List<CrowdFigure> into, DaySky sky = null, Settlement stock = null, int most = -1) =>
        Seen((int)folk.talk.Day(world, eye), folk.talk.HourAt(world, eye), eye, reach, into, sky, stock, most);

    public int Seen(int day, float hour, Vector2 eye, float reach, List<CrowdFigure> into, DaySky sky = null, Settlement stock = null, int most = -1)
    {
        var s = settings;
        if (most < 0) most = s.nearest;
        var cd = Day(day, sky, stock);
        hour = WalkedTime.Clock(hour);
        into.Clear();
        int buckets = cd.index.Length;
        int b = Mathf.Clamp(Mathf.FloorToInt(Mathf.Clamp(hour, 0f, 24f) / s.bucketHours), 0, buckets - 1);
        int i0 = Mathf.FloorToInt((eye.x - reach) / s.indexMetres), i1 = Mathf.FloorToInt((eye.x + reach) / s.indexMetres);
        int j0 = Mathf.FloorToInt((eye.y - reach) / s.indexMetres), j1 = Mathf.FloorToInt((eye.y + reach) / s.indexMetres);
        var taken = seenTaken ??= new HashSet<int>();
        var near = seenNear ??= new List<(float d, int who, CrowdFigure f)>();
        taken.Clear();
        near.Clear();
        float r2 = reach * reach;
        for (int j = j0; j <= j1; j++)
            for (int i = i0; i <= i1; i++)
            {
                if (!cd.index[b].TryGetValue(((long)i << 32) ^ (uint)j, out var l)) continue;
                foreach (int who in l)
                {
                    if (!taken.Add(who)) continue;
                    var f = Figure(folk.people[who], cd.tracks[who], hour);
                    if (!f.Shown) continue;
                    float d = (f.at - eye).sqrMagnitude;
                    if (d <= r2) near.Add((d, who, f));
                }
            }
        near.Sort(Nearer);
        for (int k = 0; k < near.Count && k < most; k++) into.Add(near[k].f);
        return into.Count;
    }

    [System.ThreadStatic] static HashSet<int> seenTaken;
    [System.ThreadStatic] static List<(float d, int who, CrowdFigure f)> seenNear;

    static readonly System.Comparison<(float d, int who, CrowdFigure f)> Nearer = (x, y) => x.d != y.d ? x.d.CompareTo(y.d) : x.who.CompareTo(y.who);
}
