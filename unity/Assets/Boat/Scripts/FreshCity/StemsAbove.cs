using System.Collections.Generic;
using UnityEngine;

// The second level of a city among great stems laid (#1794), after every house has its place: a deck round each stem of the city, all as near one height as the ground lets them be; a bridge between two that are near enough where nothing stands in its way, first those that join them all, then those that make rounds; a stair down wherever the walk to one would be too far, two at the least; and rooms hung on the decks' outer edges between the bridges. A deck nobody could leave but by the way they came has a stair of its own, or is not made.
public sealed class StemsAbove
{
    public const float RoofOver = 7.4f, BridgeOverRoof = 0.7f, BridgeOverGround = 3.4f, OffAStem = 3.2f, UnderACap = 2.3f, LeastSpan = 7f, SteepestSpan = 0.2f, Evens = 60, Rounds = 2.4f, WoodWithin = 330f, RoomOff = 0.5f, RoomApart = 0.5f, FewestDecks = 3, QueensLeast = 8f, QueensMost = 12.6f, HerRoom = 9.2f, BetweenRings = 44f, DoorClear = 4.2f, DoorBeside = 0.24f, FootBefore = 0.05f, StepSpare = 0.12f, HeadClear = 0.22f;
    public const int MostWays = 4, MostSteps = 18;

    public readonly CityAbove above = new();
    readonly Levelled level;
    readonly List<FreshPlot> plots;
    readonly List<GreatCap> stems = new();
    readonly List<Vector3> at = new();
    readonly List<float> reach = new(), foot = new(), up = new();
    readonly List<(int a, int b, float far)> edges = new();

    readonly int ringed;

    CityRecipe Recipe => level.Recipe;
    int Queen => stems.Count;

    public static CityAbove Laid(Levelled level, List<FreshPlot> plots) => level.Recipe.above.least > 0f && level.stems.Count > 0 ? new StemsAbove(level, plots).above : null;

    StemsAbove(Levelled level, List<FreshPlot> plots)
    {
        this.level = level;
        this.plots = plots;
        above.wide = Recipe.above.wide;
        above.queenAt = level.hallAt;
        above.queenFront = level.hallFront;
        HerFloor();
        foreach (var (cap, _) in level.stems) stems.Add(cap);
        ringed = stems.Count;
        foreach (var c in level.read.caps)
            if (level.stems.TrueForAll(o => o.cap != c) && level.stems.Exists(o => (o.cap.At - c.At).magnitude < BetweenRings)) stems.Add(c);
        Heights();
        Spanned();
        var stairs = Stairs();
        Told(stairs);
        HerStair();
        Rooms();
    }

    void HerFloor()
    {
        float high = float.MinValue;
        for (float y = -HerRoom; y <= HerRoom; y += 1f)
            for (float x = -HerRoom; x <= HerRoom; x += 1f)
                if (x * x + y * y <= HerRoom * HerRoom) high = Mathf.Max(high, level.before[level.hallAt + new Vector2(x, y)]);
        float sill = CityAbove.Hers(1f).round * CityAboveSolids.QueensSill;
        var side = new Vector2(level.hallFront.y, -level.hallFront.x);
        for (float on = HerRoom; on <= sill + 1f; on += 0.4f)
            for (float x = -1f; x <= 1f; x += 1f) high = Mathf.Max(high, level.before[level.hallAt + level.hallFront * on + side * x]);
        above.queenFloor = high + 0.04f;
        while (above.queenSteps < MostSteps && level.before[level.hallAt + level.hallFront * (sill + above.queenSteps * CityAboveSolids.StepDeep)] < above.queenFloor - (above.queenSteps + 1) * CityAboveSolids.StepDown) above.queenSteps++;
    }

    Vector2 On(int k) => k == Queen ? above.queenAt : stems[k].At;

    float Least(int k) => foot[k] + (k == Queen ? QueensLeast : Recipe.above.least);

    float Most(int k) => foot[k] + (k == Queen ? QueensMost : Recipe.above.most);

    void Heights()
    {
        foreach (var c in stems) foot.Add(level.before[c.At]);
        foot.Add(above.queenFloor);
        for (int k = 0; k <= Queen; k++) up.Add((Least(k) + Most(k)) * 0.5f);
        for (int turn = 0; turn < Evens * (Queen + 1); turn++) Evened(turn % (Queen + 1));
        for (int k = 0; k <= Queen; k++)
        {
            up[k] = foot[k] + Mathf.Round((up[k] - foot[k]) / CityAbove.StepRise) * CityAbove.StepRise;
            var (mid, round) = k == Queen ? CityAbove.Hers(up[k] - foot[k]) : stems[k].tree.At(up[k] - foot[k]);
            at.Add(k == Queen ? new Vector3(On(k).x, up[k], On(k).y) : new Vector3(mid.x, up[k], mid.z));
            reach.Add(round + above.wide);
        }
    }

    void Evened(int k)
    {
        float sum = up[k] * 0.02f, all = 0.02f;
        for (int o = 0; o <= Queen; o++)
        {
            float far = (On(o) - On(k)).magnitude;
            if (o == k || far > Recipe.above.longest * 1.6f) continue;
            sum += up[o] / far;
            all += 1f / far;
        }
        up[k] = Mathf.Clamp(sum / all, Least(k), Most(k));
    }

    AboveSpan Span(int a, int b)
    {
        var way = new Vector3(at[b].x - at[a].x, 0f, at[b].z - at[a].z).normalized;
        return new AboveSpan { from = a == Queen ? CityAbove.Queen : a, to = b == Queen ? CityAbove.Queen : b, a = at[a] + way * (reach[a] - 0.25f), b = at[b] - way * (reach[b] - 0.25f) };
    }

    static float TopOf(FreshPlot p) => p.y + (p.role == BuildingRole.Great ? 0f : p.Home ? RoofOver : RoofOver + 1.6f);

    bool Clear(AboveSpan s, int a, int b)
    {
        int parts = Mathf.CeilToInt(s.Flat / 1.5f);
        for (int k = 0; k <= parts; k++)
        {
            var q = s.At(k / (float)parts);
            var p = new Vector2(q.x, q.z);
            if (q.y - level.before[p] < BridgeOverGround) return false;
            foreach (var c in level.read.caps)
            {
                if ((c.At - p).magnitude > c.tree.reach + 4f) continue;
                bool own = a < Queen && stems[a] == c || b < Queen && stems[b] == c;
                float off = (c.At + c.tree.lean * 0.4f - p).magnitude;
                if (!own && off < c.Round + OffAStem) return false;
                float rim = level.before[c.At] + c.tree.high - 0.13f * c.tree.reach;
                if ((c.At + c.tree.lean - p).magnitude < c.tree.reach && rim < q.y + UnderACap) return false;
            }
            foreach (var h in plots)
                if (h.role != BuildingRole.Great && (h.at - p).sqrMagnitude < 400f && TopOf(h) + BridgeOverRoof > q.y && new SquareOblong(h.at, h.front, h.wide, h.deep).Off(p) < 1.4f) return false;
        }
        return true;
    }

    static bool Cross(AboveSpan s, AboveSpan o) => s.from != o.from && s.from != o.to && s.to != o.from && s.to != o.to && FreshLines.Cross(new Vector2(s.a.x, s.a.z), new Vector2(s.b.x, s.b.z), new Vector2(o.a.x, o.a.z), new Vector2(o.b.x, o.b.z), out _);

    void Spanned()
    {
        var may = new List<(float far, int a, int b, AboveSpan span)>();
        for (int a = 0; a <= Queen; a++)
            for (int b = a + 1; b <= Queen; b++)
            {
                var s = Span(a, b);
                float centres = new Vector2(at[b].x - at[a].x, at[b].z - at[a].z).magnitude;
                if (centres - reach[a] - reach[b] < LeastSpan || s.Flat > Recipe.above.longest || Mathf.Abs(s.a.y - s.b.y) > SteepestSpan * s.Flat || !Clear(s, a, b)) continue;
                may.Add((s.Flat, a, b, s));
            }
        may.Sort((p, q) => p.far != q.far ? p.far.CompareTo(q.far) : p.a != q.a ? p.a.CompareTo(q.a) : p.b.CompareTo(q.b));
        var ways = new int[Queen + 1];
        bool Parted(int k, AboveSpan s)
        {
            int own = k == Queen ? CityAbove.Queen : k;
            var way = (k == s.from || own == s.from ? s.b - s.a : s.a - s.b).normalized;
            foreach (var o in above.spans)
                if ((o.from == own || o.to == own) && Vector3.Dot((o.from == own ? o.b - o.a : o.a - o.b).normalized, way) > 0.62f) return false;
            return true;
        }
        void Laid((float far, int a, int b, AboveSpan span) q)
        {
            above.spans.Add(q.span);
            edges.Add((q.a, q.b, q.far));
            ways[q.a]++;
            ways[q.b]++;
        }
        bool May((float far, int a, int b, AboveSpan span) q) => ways[q.a] < MostWays && ways[q.b] < MostWays && !above.spans.Exists(o => Cross(q.span, o)) && Parted(q.a, q.span) && Parted(q.b, q.span);
        foreach (var q in may)
            if (float.IsPositiveInfinity(Far(q.a)[q.b]) && May(q)) Laid(q);
        foreach (var q in may)
            if (Far(q.a)[q.b] > q.far * Rounds && May(q)) Laid(q);
        for (bool more = true; more;)
        {
            more = false;
            for (int k = ringed; k < Queen; k++)
            {
                if (WaysOf(k) != 1) continue;
                int e = edges.FindIndex(o => o.a == k || o.b == k);
                edges.RemoveAt(e);
                above.spans.RemoveAt(e);
                more = true;
            }
        }
    }

    float[] Far(params int[] from)
    {
        var far = new float[Queen + 1];
        System.Array.Fill(far, float.PositiveInfinity);
        var open = new SortedSet<(float, int)>();
        foreach (int k in from)
        {
            far[k] = 0f;
            open.Add((0f, k));
        }
        while (open.Count > 0)
        {
            var (d, i) = open.Min;
            open.Remove((d, i));
            foreach (var (a, b, metres) in edges)
            {
                if (a != i && b != i) continue;
                int to = a == i ? b : a;
                float e = d + metres + reach[to];
                if (e >= far[to]) continue;
                open.Remove((far[to], to));
                far[to] = e;
                open.Add((e, to));
            }
        }
        return far;
    }

    int WaysOf(int k)
    {
        int n = 0;
        foreach (var (a, b, _) in edges)
            if (a == k || b == k) n++;
        return n;
    }

    HashSet<int> Stairs()
    {
        var stairs = new HashSet<int>();
        var done = new HashSet<int>();
        for (int k = Queen; k >= 0; k--)
        {
            if (done.Contains(k)) continue;
            var far = Far(k);
            var piece = new List<int>();
            for (int o = 0; o <= Queen; o++)
                if (!float.IsPositiveInfinity(far[o])) piece.Add(o);
            foreach (int o in piece) done.Add(o);
            if (piece.Count < FewestDecks) Unmade(piece);
            else
                foreach (int o in StairsOf(piece)) stairs.Add(o);
        }
        return stairs;
    }

    void Unmade(List<int> piece)
    {
        for (int e = edges.Count - 1; e >= 0; e--)
        {
            if (!piece.Contains(edges[e].a)) continue;
            edges.RemoveAt(e);
            above.spans.RemoveAt(e);
        }
        foreach (int o in piece)
            if (o != Queen) up[o] = float.NaN;
    }

    List<int> StairsOf(List<int> piece)
    {
        var own = new List<int>();
        if (piece.Contains(Queen)) own.Add(Queen);
        var market = level.main.districts.market;
        float ToMarket(int k) => (new Vector2(at[k].x, at[k].z) - market).sqrMagnitude;
        piece.Sort((p, q) => ToMarket(p).CompareTo(ToMarket(q)));
        if (piece[0] != Queen) own.Add(piece[0]);
        foreach (int o in piece)
            if (o != Queen && WaysOf(o) < 2 && !own.Contains(o)) own.Add(o);
        while (own.Count < piece.Count)
        {
            var far = Far(own.ToArray());
            int worst = piece[0];
            foreach (int o in piece)
                if (o < ringed && (worst >= ringed || far[o] > far[worst])) worst = o;
            if (far[worst] <= Recipe.above.stairWithin && own.Count >= 2 || own.Contains(worst)) break;
            own.Add(worst);
        }
        return own;
    }

    void Told(HashSet<int> stairs)
    {
        for (int k = 0; k < Queen; k++)
        {
            var t = stems[k].tree;
            bool decked = !float.IsNaN(up[k]);
            above.caps.Add(t.With(k < ringed ? $"{level.stems[k].ring.name.Replace($" {Recipe.terraces.word}", "")} cap" : t.name, decked ? up[k] - foot[k] : 0f, decked && stairs.Contains(k)));
            above.feet.Add(foot[k]);
        }
        above.queenDeck = float.IsNaN(up[Queen]) ? QueensLeast : up[Queen] - foot[Queen];
        foreach (var c in level.read.caps)
        {
            if (stems.Contains(c) || (c.At - level.main.districts.market).magnitude > WoodWithin) continue;
            above.caps.Add(c.tree);
            above.feet.Add(level.before[c.At]);
        }
    }

    void HerStair()
    {
        const int tries = 72;
        float turns = CapLandingKit.Turns(CityAbove.Hers, 0f, above.queenDeck), overTheDoor = CapLandingKit.Turns(CityAbove.Hers, 0f, DoorClear) + DoorBeside, foot = CityAbove.Hers(CityAbove.StepRise).round + CapLandingKit.StepOut * 0.5f, best = float.MaxValue;
        var ways = above.Ways(CityAbove.Queen);
        for (int k = 0; k < tries; k++)
        {
            float head = k * 2f * Mathf.PI / tries, from = head - turns, past = Mathf.Repeat(above.QueensDoor - from + DoorBeside, 2f * Mathf.PI);
            float rise = level.before[above.queenAt + new Vector2(Mathf.Cos(from - FootBefore), Mathf.Sin(from - FootBefore)) * foot] - above.queenFloor, cost = Mathf.Max(0f, Mathf.Abs(rise) - StepSpare) * 30f + (past < overTheDoor + DoorBeside ? 100f : 0f);
            var (low, high) = CapLandingKit.QueensWell(head, 0f, above.queenDeck);
            foreach (float w in ways) cost += Mathf.Max(0f, HeadClear - Mathf.Max(0f, CityAboveSolids.Apart(w, (low + high) * 0.5f) - (high - low) * 0.5f)) * 20f;
            if (cost >= best) continue;
            (best, above.queenHead) = (cost, head);
        }
    }

    void Rooms()
    {
        var order = new List<int>();
        for (int k = 0; k < Queen; k++)
            if (above.Decked(k)) order.Add(k);
        order.RemoveAll(k => k >= ringed);
        order.Sort((a, b) => above.caps[a].reach != above.caps[b].reach ? above.caps[b].reach.CompareTo(above.caps[a].reach) : a.CompareTo(b));
        foreach (int k in order)
        {
            if (above.rooms.Count >= Recipe.above.rooms) return;
            Hung(k);
        }
    }

    void Hung(int cap)
    {
        var (mid, round) = above.Deck(cap);
        var ways = above.Ways(cap);
        float edge = round + above.wide, off = edge + CityAbove.RoomRound + 0.05f, half = (CityAbove.RoomRound + RoomOff) / edge;
        var well = CityAboveSolids.Well(above, cap);
        var mine = new List<float>();
        const int tries = 40;
        int most = Recipe.above.roomsAStem;
        for (int t = 0; t < tries && mine.Count < most && above.rooms.Count < Recipe.above.rooms; t++)
        {
            float a = Mathf.PI * 2f * t / tries;
            bool free = true;
            foreach (float w in ways) free &= Apart(a, w) > half + CityAbove.BridgeHalf / edge;
            foreach (float o in mine) free &= Apart(a, o) * off > CityAbove.RoomRound * 2f + RoomApart;
            if (well is { } w2) free &= Mathf.Repeat(a - w2.from + 0.35f, Mathf.PI * 2f) > w2.to - w2.from + 0.9f;
            var at = mid + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * off;
            if (!free || !RoomClear(at, cap)) continue;
            mine.Add(a);
            above.rooms.Add(new AboveRoom { cap = cap, angle = a, at = at, seed = Mathf.RoundToInt(at.x * 7f) * 31 + Mathf.RoundToInt(at.z * 7f) });
        }
    }

    static float Apart(float a, float b) => Mathf.Abs(Mathf.DeltaAngle(a * Mathf.Rad2Deg, b * Mathf.Rad2Deg)) * Mathf.Deg2Rad;

    bool RoomClear(Vector3 at, int cap)
    {
        var p = new Vector2(at.x, at.z);
        if (at.y - level.before[p] < BridgeOverGround) return false;
        for (int k = 0; k < above.caps.Count; k++)
        {
            var c = above.caps[k];
            if (k != cap && (c.at - p).magnitude < c.round + CityAbove.RoomRound + 1.5f) return false;
            if ((c.at + c.lean - p).magnitude < c.reach && above.feet[k] + c.high - 0.13f * c.reach < at.y + CityAbove.RoomHigh + 1.4f) return false;
        }
        foreach (var s in above.spans)
            if (s.from != cap && s.to != cap && FreshLines.Off(p, new Vector2(s.a.x, s.a.z), new Vector2(s.b.x, s.b.z)) < CityAbove.RoomRound + 1.2f) return false;
        foreach (var h in plots)
            if (h.role != BuildingRole.Great && TopOf(h) + BridgeOverRoof > at.y && new SquareOblong(h.at, h.front, h.wide, h.deep).Off(p) < CityAbove.RoomRound + 1f) return false;
        return true;
    }
}
