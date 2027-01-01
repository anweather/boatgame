using System.Collections.Generic;
using UnityEngine;

// Step 5 of a fresh city (#1792): people level the ground, only where it is worth their work. First the few courts (the landing, the market, the great house's), each at the height that cuts as much as it fills; then the main ways, their climb evened to what a cart can take; then terraces for rows of houses along the slope (Terraces), level across and nearly level along; and beside each way a strip out to a house's depth as far as the hill stays within a wall's height of the street. What lies past that is too dear and stays green. Where a strip ends over or under the hill by more than Drop a wall or a cut stands, else a bank of turf. The land as it is now lies in ground, half a metre a cell, from when it is dug (Again): the side streets dig it once they lie, and who wants it before them asks for it.
public sealed class FreshCourt
{
    public string kind, name;
    public Vector2 at;
    public float radius, y, ring;
    public bool sunk;
    public SquareForm form;

    public float Off(Vector2 p) => form != null ? form.Off(p) : (p - at).magnitude - radius;

    public bool Holds(Vector2 p, float inset) => form != null ? form.Holds(p, inset) : Off(p) < -inset;

    public bool Reaches(Vector2 p, float past) => ((p - at).magnitude <= radius + past + LineBox.Slack) && Off(p) <= past;

    public float YAt(Vector2 p) => form != null ? form.YAt(p) : y;
}

public sealed class FreshStrip
{
    public FreshWay way;
    public readonly float[][] deep = new float[2][];
}

public sealed class Levelled
{
    public const float Drop = 1f, WallsApart = 1.6f, BehindBy = 0.55f, InFront = 0.2f, AtTheRim = 1.4f, OnDryGround = 0.3f, InTheShallows = -2f, BesideTheHard = 2.2f, HeldFrom = 0.45f, Shows = 1f, BankRound = 1.5f, FootAt = 0.9f, Shoulder = 0.7f, Turf = 0.67f, Edge = 420f, OverSea = 2f, OverDeck = 1.55f, Look = 1f, Fine = 0.5f;
    public const float ForTheHouse = 0.6f, QuayRadius = 14f, GateRadius = 6f, TownReach = 300f, WallThick = 0.3f, FelledBy = 1.2f;

    public CityRecipe Recipe => read.Recipe;
    public IEnumerable<FreshWay> CityWays => read.town == null ? System.Array.Empty<FreshWay>() : read.town.WaysBefore;
    public bool Inland => Recipe.town != null;
    public float Reach => Inland ? TownReach : Edge;
    public bool OnBoards => Recipe.ground.by == LevelledBy.Boards;
    public float WallHigh => Recipe.ground.wallHigh;
    public float CoreWallHigh => Recipe.ground.coreWallHigh;
    public float HallWide => Recipe.great.wide;
    public float WorthShare => Recipe.ground.worth;
    public float HouseDeep => Recipe.ground.houseDeep;
    public float LeastDeep => Recipe.ground.leastDeep;
    public float CartGrade => Recipe.ground.cartGrade;
    public float SideGrade => Recipe.ground.sideGrade;
    public float TerraceGrade => Recipe.ground.terraceGrade;
    public float MarketRadius => Recipe.market.radius;
    public float GreatRadius => Recipe.great.radius;

    public const string UnderATree = "old tree";
    public const int ShownRound = 4, ShortestWall = 7, BankPasses = 6;

    public readonly MainWays main;
    public readonly LandRead read;
    public readonly LandField before;
    public LandField ground;
    public readonly List<FreshCourt> courts = new(), corners = new();
    public readonly List<FreshWay> ways = new();
    public readonly List<(GreatCap cap, FreshWay ring)> stems = new();
    public readonly List<FreshStrip> strips = new();
    public readonly List<EarthRun> runs = new();
    public int[] owner;
    public float cut, filled;
    readonly FreshWay hard;

    public Levelled(MainWays main)
    {
        this.main = main;
        var d = main.districts;
        read = d.read;
        var mid = Vector2.Lerp(d.quay, d.market, 0.75f);
        if (Inland) mid = Vector2.Lerp(d.market, d.joins, 0.35f);
        before = read.land.worn.ReadAt((int)(Reach * 2f / Fine) + 1, Fine, new Vector2(Mathf.Round(mid.x), Mathf.Round(mid.y)) - new Vector2(Reach, Reach));
        read.town?.AsLeft(before);
        Court("landing", Inland ? "where the road comes in" : "the landing", d.quay - d.seaward * 6f, Inland ? GateRadius : QuayRadius, 3f, Recipe.landing);
        Court("market", "the market", d.market, MarketRadius, 9f, Recipe.market.square);
        Court("great", Recipe.great.court, d.great, GreatRadius, 5f, Recipe.great.square);
        if (main.under is { } old) courts.Add(new FreshCourt { kind = UnderATree, name = read.living.living.life.OldName, at = old.at, radius = read.living.living.life.SquareRound, ring = 1.5f, y = Mathf.Max(OverSea, Hill(old.at)) });
        if (read.caps.Count > 0) read.caps.RemoveAll(c => courts.Exists(o => o.Off(c.At) < c.Round + FelledBy) || BeforeTheShips(c.At) || main.all.Exists(w => w.Nearest(c.At, out _) < w.half + c.Round + FelledBy));
        hard = new FreshWay { name = Inland ? "Town's End" : "The Hard", why = Inland ? "where the road comes in" : "from the ships to the landing", main = true, rank = RoadRank.Major, half = Inland ? Recipe.streets.mainHalf : 4f };
        float low = Inland ? Mathf.Max(OverSea, before[d.read.harbour.shore]) : OverDeck;
        var to = courts[0].at - d.read.harbour.shore;
        for (int k = 0; k <= 4; k++) hard.line.Add(new Vector3(d.read.harbour.shore.x + to.x * k / 4f, Mathf.Lerp(low, courts[0].y, k / 3f), d.read.harbour.shore.y + to.y * k / 4f));
        foreach (var w in main.all)
        {
            if (Recipe.ground.rock) Rimmed(w);
            Graded(w, w.climbs > 0f ? w.climbs : w.stair ? Recipe.ground.stairGrade : w.main ? CartGrade : SideGrade);
            ways.Add(w);
        }
        ways.Add(hard);
        MeetingHeights.All(this, main.all);
        HallGround();
        ways.AddRange(FreshTerraces.Traced(this));
    }

    public void Again()
    {
        strips.Clear();
        foreach (var w in ways) strips.Add(Deepened(w));
        Shaped();
        Walls();
        walls = Recipe.ground.rock ? null : new SteppedWalls(this, ForHouses);
    }

    bool ForHouses(Vector2 p)
    {
        int s = owner[ground.CellOf(p)];
        if (s < 0 || s >= strips.Count) return false;
        var w = strips[s].way;
        return Worth(w) && w.Within(p, w.half + Shallowest);
    }

    float Shallowest
    {
        get
        {
            float least = HouseDeep;
            foreach (var k in Recipe.houses.kinds)
                if (!k.poor) least = Mathf.Min(least, k.deep + ForTheHouse);
            return least;
        }
    }

    void Court(string kind, string name, Vector2 at, float radius, float ring, SquareRecipe asked)
    {
        if (asked.shape != SquareForm.Round && CourtForms.Laid(this, kind, at, asked) is { } form)
        {
            courts.Add(new FreshCourt { kind = kind, name = name, at = form.at, radius = form.Widest, ring = ring, y = form.y, form = form });
            return;
        }
        float sum = 0f;
        int n = 0;
        for (float y = -radius; y <= radius; y += 2f)
            for (float x = -radius; x <= radius; x += 2f)
                if (x * x + y * y <= radius * radius)
                {
                    sum += Mathf.Max(0.5f, before[at + new Vector2(x, y)]);
                    n++;
                }
        courts.Add(new FreshCourt { kind = kind, name = name, at = at, radius = radius, ring = ring, y = Mathf.Max(OverSea, sum / n) });
    }

    public Vector2 hallAt, hallFront;
    public float hallDeep;

    void HallGround()
    {
        var c = courts[2];
        if (main.districts.queen is { } queen)
        {
            (hallAt, hallFront, hallDeep) = (queen.At, (c.at - queen.At).normalized, Recipe.great.deeps[0]);
            if (StemRows.HerRing(this) is { } ring) ways.Add(ring);
            return;
        }
        float best = float.MaxValue;
        foreach (float deep in Recipe.great.deeps)
            for (int k = 0; k < 48; k++)
            {
                float a = k * Mathf.PI / 24f, low = c.y, high = c.y, wet = 0f;
                if (DikeGrid.Of(Recipe) && !DikeGrid.Along(main.districts, new Vector2(Mathf.Cos(a), Mathf.Sin(a)))) continue;
                Vector2 way = new(Mathf.Cos(a), Mathf.Sin(a)), side = new(way.y, -way.x), at = c.at + way * ((c.form != null ? c.form.Reach(way) : c.radius) + 1.5f + deep * 0.5f);
                bool clear = true;
                for (float y = -deep * 0.5f - 2f; y <= deep * 0.5f + 2f; y += 2f)
                    for (float x = -HallWide * 0.5f - 2f; x <= HallWide * 0.5f + 2f; x += 2f)
                    {
                        var p = at + way * y + side * x;
                        (low, high) = (Mathf.Min(low, before[p]), Mathf.Max(high, before[p]));
                        if (!Kept(p, false) || read.living.OnRoots(p)) wet += 1f;
                        clear = clear && !ways.Exists(w => w.Within(p, w.half + 1f));
                    }
                float cost = Mathf.Max(high - c.y, c.y - low) * 2f + (Recipe.great.deeps[0] - deep) * 0.12f + wet * 3f - Vector2.Dot(-way, (main.districts.market - c.at).normalized) * Recipe.great.faces + (clear ? 0f : 60f);
                if (cost >= best) continue;
                (best, hallAt, hallFront, hallDeep) = (cost, at, -way, deep);
            }
    }

    public bool BeforeTheShips(Vector2 p)
    {
        if (Inland) return false;
        var d = main.districts;
        var off = p - courts[0].at;
        return Vector2.Dot(off, d.seaward) > -2f && off.magnitude < 60f && Mathf.Abs(off.x * d.seaward.y - off.y * d.seaward.x) < courts[0].radius;
    }

    public bool ByTheHall(Vector2 p, float past)
    {
        var d = p - hallAt;
        return Mathf.Abs(Vector2.Dot(d, hallFront)) < hallDeep * 0.5f + past && Mathf.Abs(d.x * hallFront.y - d.y * hallFront.x) < HallWide * 0.5f + past;
    }

    public FreshCourt CourtAt(Vector2 p, float past = 0f) => courts.Find(c => c.Reaches(p, past));

    void Rimmed(FreshWay w)
    {
        for (int k = w.line.Count - 1; k > 0; k--)
            foreach (var c in courts)
            {
                float from = c.Off(w.Flat(k - 1)) - AtTheRim, to = c.Off(w.Flat(k)) - AtTheRim;
                if (from * to >= 0f || Mathf.Min(Mathf.Abs(from), Mathf.Abs(to)) < 0.3f) continue;
                w.line.Insert(k, Vector3.Lerp(w.line[k - 1], w.line[k], from / (from - to)));
                break;
            }
    }

    public bool FarOff(FreshCourt c) => c.kind == UnderATree && !before.Holds(c.at);

    float Hill(Vector2 p) => !read.living.Any || before.Holds(p) ? before[p] : read.land.worn[p];

    public void Graded(FreshWay w, float grade)
    {
        int n = w.line.Count;
        var along = new float[n];
        var hill = new float[n];
        var pins = new List<(int k, float y)>();
        for (int k = 0; k < n; k++)
        {
            if (k > 0) along[k] = along[k - 1] + (w.Flat(k) - w.Flat(k - 1)).magnitude;
            hill[k] = Mathf.Max(OverSea, Hill(w.Flat(k)));
            var c = CourtAt(w.Flat(k), 1.5f);
            if (c != null) pins.Add((k, c.YAt(w.Flat(k))));
            else if (k == 0 || k == n - 1)
                foreach (var o in ways)
                    if (o.Nearest(w.Flat(k), out float y) < o.half + 1.5f)
                    {
                        pins.Add((k, y));
                        break;
                    }
        }
        foreach (var b in main.bridges)
            for (int k = 0; k < n; k++)
                if (FreshLines.Off(w.Flat(k), b.from, b.to) < w.half + 1f && w.Within((b.from + b.to) * 0.5f, 4f)) pins.Add((k, b.y));
        for (int i = 1; i < pins.Count; i++)
            for (int j = 0; j < i; j++) grade = Mathf.Max(grade, Mathf.Abs(pins[i].y - pins[j].y) / Mathf.Max(2f, Mathf.Abs(along[pins[i].k] - along[pins[j].k])) * 1.02f);
        for (int k = 0; k < n; k++)
        {
            float over = float.MaxValue, under = float.MinValue;
            for (int j = 0; j < n; j++)
            {
                float run = grade * Mathf.Abs(along[j] - along[k]);
                (over, under) = (Mathf.Min(over, hill[j] + run), Mathf.Max(under, hill[j] - run));
            }
            float y = (over + under) * 0.5f, least = float.MinValue, most = float.MaxValue;
            foreach (var (j, at) in pins)
            {
                float run = grade * Mathf.Abs(along[j] - along[k]);
                (least, most) = (Mathf.Max(least, at - run), Mathf.Min(most, at + run));
            }
            w.line[k] = new Vector3(w.line[k].x, least <= most ? Mathf.Clamp(y, least, most) : (least + most) * 0.5f, w.line[k].z);
        }
    }

    public static Vector2 Side(FreshWay w, int k, int side)
    {
        var way = (w.Flat(Mathf.Min(k + 1, w.line.Count - 1)) - w.Flat(Mathf.Max(0, k - 1))).normalized;
        return new Vector2(way.y, -way.x) * (side == 1 ? 1f : -1f);
    }

    FreshStrip Deepened(FreshWay w)
    {
        var s = new FreshStrip { way = w };
        int n = w.line.Count;
        for (int side = 0; side < 2; side++)
        {
            var deep = new float[n];
            for (int k = 0; k < n; k++)
            {
                var way = Side(w, k, side);
                float y = w.line[k].y, t = Shoulder, high = HighestWall(w.Flat(k) + way * (w.half + LeastDeep * 0.5f));
                if (Worth(w) && !Stairways.OnlyUphill(this, w, k, way) && !DikeGrid.HasAPan(this, w, k, way))
                    for (float r = 1f; r <= HouseDeep; r += 0.5f)
                    {
                        var p = w.Flat(k) + way * (w.half + r);
                        if (Mathf.Abs(before[p] - y) > high + 0.2f || !Kept(p, w.main) || BeforeTheShips(p) || Inland && main.districts.At(p) == null) break;
                        t = r;
                    }
                deep[k] = t;
            }
            s.deep[side] = new float[n];
            for (int k = 0; k < n; k++)
            {
                float least = deep[k];
                for (int o = Mathf.Max(0, k - 1); o <= Mathf.Min(n - 1, k + 1); o++) least = Mathf.Min(least, deep[o]);
                s.deep[side][k] = least >= LeastDeep ? least : Shoulder;
            }
        }
        return s;
    }

    public bool WorthLevelling(FreshWay w, out float share) => (share = Share(Deepened(w))) > WorthShare;

    float Share(FreshStrip s)
    {
        int holds = 0;
        foreach (var side in s.deep)
            foreach (float deep in side)
                if (deep >= LeastDeep) holds++;
        return holds / ((Recipe.ground.rows == RowsOn.Uphill ? 1f : 2f) * s.deep[0].Length);
    }

    public static bool Dense(District d) => d?.kind is Districts.Core or Districts.MarketPlace or Districts.Quay or Districts.Great;

    public float HighestWall(Vector2 p) => Dense(main.districts.At(p)) ? CoreWallHigh : WallHigh;

    static bool Worth(FreshWay w) => w.kind != CityStreetKind.Lane;

    bool Kept(Vector2 p, bool raised) => read.toStream[p] > 5f && !read.living.OnRoots(p) && (raised ? before[p] > 0.35f : read.Dry(p) && before[p] > read.WavesReach);

    void Shaped()
    {
        ground = before.Like();
        System.Array.Copy(before.v, ground.v, before.v.Length);
        owner = new int[before.v.Length];
        System.Array.Fill(owner, -1);
        var nearest = new float[before.v.Length];
        System.Array.Fill(nearest, float.MaxValue);
        var bank = new float[before.v.Length];
        System.Array.Fill(bank, float.NaN);
        var seen = new int[before.v.Length];
        for (int i = 0; i < strips.Count; i++) Laid(i, nearest, bank, seen);
        foreach (var c in courts)
            foreach (int o in Round(c.at, c.radius + c.ring + 6f))
            {
                float off = c.Off(before.At(o)), h = before.v[o], level = c.form != null ? c.form.RoundIt(before.At(o), off) : c.y;
                bool within = off <= 1.2f || off <= c.ring && Mathf.Abs(h - level) < WallHigh && Kept(before.At(o), true);
                if (within && (off < nearest[o] - 3f || off <= 1.2f))
                {
                    ground.v[o] = level;
                    owner[o] = 1000 + courts.IndexOf(c);
                }
                else if (owner[o] < 0 && h > 0.2f) ground.v[o] = Mathf.Clamp(ground.v[o], level - Mathf.Max(0f, off - 1.2f) * Turf - (Mathf.Abs(h - level) > Drop ? WallHigh : 0f), level + Mathf.Max(0f, off - 1.2f) * Turf + (Mathf.Abs(h - level) > Drop ? WallHigh : 0f));
            }
        for (int o = 0; o < bank.Length; o++)
            if (owner[o] < 0 && !float.IsNaN(bank[o])) ground.v[o] = bank[o];
        foreach (var c in corners)
            foreach (int o in Round(c.at, c.radius + 0.8f))
            {
                ground.v[o] = c.y;
                owner[o] = 1000 + courts.Count + corners.IndexOf(c);
            }
        cut = filled = 0f;
        for (int o = 0; o < ground.v.Length; o++)
        {
            float by = ground.v[o] - before.v[o];
            if (by > 0f) filled += by * Fine * Fine;
            else cut -= by * Fine * Fine;
        }
    }

    public IEnumerable<int> Round(Vector2 at, float r)
    {
        int c = before.CellOf(at), n = Mathf.CeilToInt(r / before.cell), wide = before.wide, x = c % wide, y = c / wide;
        for (int j = Mathf.Max(0, y - n); j <= Mathf.Min(wide - 1, y + n); j++)
        {
            Across(at, r, x, n, j, out int from, out int to);
            for (int i = from; i <= to; i++) yield return j * wide + i;
        }
    }

    void Across(Vector2 at, float r, int x, int n, int j, out int from, out int to)
    {
        float up = before.from.y + j * before.cell - at.y;
        bool Past(int i) => before.from.x + i * before.cell - at.x is var on && on * on + up * up > r * r;
        (from, to) = (Mathf.Max(0, x - n), Mathf.Min(before.wide - 1, x + n));
        while (from <= to && Past(from)) from++;
        while (from <= to && Past(to)) to--;
    }

    void Laid(int which, float[] nearest, float[] bank, int[] seen)
    {
        var w = strips[which].way;
        float r = w.half + HouseDeep + 7f;
        int n = Mathf.CeilToInt(r / before.cell), wide = before.wide;
        for (int k = 0; k < w.line.Count; k++)
        {
            var at = w.Flat(k);
            int c = before.CellOf(at), x = c % wide, y = c / wide;
            for (int j = Mathf.Max(0, y - n); j <= Mathf.Min(wide - 1, y + n); j++)
            {
                Across(at, r, x, n, j, out int from, out int to);
                for (int i = from, o = j * wide + from; i <= to; i++, o++)
                {
                    if (seen[o] > which) continue;
                    seen[o] = which + 1;
                    if (before.v[o] >= 0.2f) Laid(which, o, nearest, bank);
                }
            }
        }
    }

    void Laid(int which, int o, float[] nearest, float[] bank)
    {
        var s = strips[which];
        var w = s.way;
        var p = before.At(o);
        float d = w.Nearest(p, out float y, out int at, out float share), h = before.v[o];
        if (CrossesABridge(p)) return;
        Vector2 a = w.Flat(at - 1), ab = w.Flat(at) - a, ap = p - a;
        int side = ap.x * ab.y - ap.y * ab.x > 0f ? 1 : 0;
        float deep = w.half + Mathf.Lerp(s.deep[side][at - 1], s.deep[side][at], share), off = d - deep, by = d - w.half;
        if (off <= 0f)
        {
            if (by >= nearest[o]) return;
            nearest[o] = by;
            ground.v[o] = y;
            owner[o] = which;
        }
        else if (off < 6f && owner[o] < 0)
        {
            float free = Mathf.Abs(h - y) > Drop && off < 3f && w != hard ? HighestWall(p) + 0.4f : 0f, to = Mathf.Clamp(h, y - off * Turf - free, y + off * Turf + free);
            if (float.IsNaN(bank[o]) || Mathf.Abs(to - h) > Mathf.Abs(bank[o] - h)) bank[o] = to;
        }
    }

    bool CrossesABridge(Vector2 p) => main.bridges.Count > 0 && read.toStream[p] < 1.5f && main.bridges.Exists(b => FreshLines.Off(p, b.from, b.to) < 9f);

    public void Pad(Vector2 at, Vector2 front, float wide, float deep, float y, string name, System.Func<Vector2, bool> taken)
    {
        var side = new Vector2(front.y, -front.x);
        int own = 2000 + pads++;
        foreach (int o in Round(at, (wide + deep) * 0.5f + 1f))
        {
            var d = ground.At(o) - at;
            if (Mathf.Abs(Vector2.Dot(d, front)) > deep * 0.5f || Mathf.Abs(Vector2.Dot(d, side)) > wide * 0.5f || owner[o] >= 0 && owner[o] < 2000 && Mathf.Abs(ground.v[o] - y) < 0.3f || OnAWay(ground.At(o)) || OnALedge(ground.At(o)) || taken(ground.At(o))) continue;
            ground.v[o] = y;
            owner[o] = own;
        }
        var line = new List<Vector3>();
        var outward = new List<Vector2>();
        foreach (var (a, b, way) in new[] { (new Vector2(1f, 1f), new Vector2(1f, -1f), side), (new Vector2(1f, -1f), new Vector2(-1f, -1f), -front), (new Vector2(-1f, -1f), new Vector2(-1f, 1f), -side) })
        {
            float far = a.x == b.x ? deep : wide;
            for (float t = 0f; t < far; t += 1f)
            {
                var c = Vector2.Lerp(a, b, t / far);
                var q = at + side * (c.x * wide * 0.5f) + front * (c.y * deep * 0.5f);
                line.Add(new Vector3(q.x, y, q.y));
                outward.Add(way);
            }
        }
        foreach (bool face in new[] { false, true }) Stood(name, line, outward, true, face, true, o => o == own);
    }

    int pads;
    public SteppedWalls walls;

    public bool OnALedge(Vector2 p) => walls != null && walls.OnALedge(p);

    public int NextPad() => 2000 + pads++;

    void Walls()
    {
        runs.Clear();
        held.Clear();
        foreach (bool face in new[] { false, true })
        {
            for (int i = 0; i < courts.Count + corners.Count; i++) RoundTheCourt(i, face);
            for (int i = 0; i < strips.Count; i++)
                for (int side = 0; side < 2; side++) Along(i, side, face);
        }
    }

    void Along(int which, int side, bool face)
    {
        var s = strips[which];
        var w = s.way;
        var at = new List<Vector3>();
        var outward = new List<Vector2>();
        var reach = new List<float>();
        for (int k = 1; k < w.line.Count; k++)
        {
            int n = Mathf.Max(1, Mathf.RoundToInt((w.Flat(k) - w.Flat(k - 1)).magnitude));
            for (int j = k == 1 ? 0 : 1; j <= n; j++)
            {
                float t = j / (float)n;
                var way = Vector2.Lerp(Side(w, k - 1, side), Side(w, k, side), t).normalized;
                var on = Vector2.Lerp(w.Flat(k - 1), w.Flat(k), t);
                float r = w.half + Mathf.Lerp(s.deep[side][k - 1], s.deep[side][k], t);
                while (r > w.half + LeastDeep && owner[ground.CellOf(on + way * (r - 0.5f))] != which) r -= 0.5f;
                reach.Add(r);
                at.Add(new Vector3(on.x, Mathf.Lerp(w.line[k - 1].y, w.line[k].y, t), on.y));
                outward.Add(way);
            }
        }
        for (int k = 0; k < at.Count; k++)
        {
            float even = (reach[Mathf.Max(0, k - 1)] + reach[k] * 2f + reach[Mathf.Min(at.Count - 1, k + 1)]) * 0.25f;
            at[k] += new Vector3(outward[k].x, 0f, outward[k].y) * even;
        }
        Stood(w.name, at, outward, side == 0, face, false, o => o == which);
    }

    void RoundTheCourt(int which, bool face)
    {
        var c = which < courts.Count ? courts[which] : corners[which - courts.Count];
        var at = new List<Vector3>();
        var outward = new List<Vector2>();
        int n = Mathf.RoundToInt((c.radius + 1f) * Mathf.PI * 2f);
        if (c.form != null)
        {
            foreach (var (on, way, _, _) in c.form.AlongTheRim(1f, -1f))
            {
                float r = 0f;
                while (r < c.ring && owner[ground.CellOf(on + way * (r + 1f))] == 1000 + which) r += 0.5f;
                at.Add(new Vector3(on.x + way.x * r, c.YAt(on), on.y + way.y * r));
                outward.Add(way);
            }
            n = -1;
        }
        for (int k = 0; k <= n; k++)
        {
            float a = k * Mathf.PI * 2f / n;
            var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            float r = c.radius + 1f;
            while (r < c.radius + c.ring && owner[ground.CellOf(c.at + way * (r + 1f))] == 1000 + which) r += 0.5f;
            at.Add(new Vector3(c.at.x + way.x * r, c.y, c.at.y + way.y * r));
            outward.Add(way);
        }
        Stood(c.name, at, outward, false, face, true, o => o == 1000 + which, c.Off);
    }

    void Stood(string name, List<Vector3> at, List<Vector2> outward, bool turned, bool face, bool round, System.Func<int, bool> own, System.Func<Vector2, float> outer = null)
    {
        float lowest = OnBoards || DikeGrid.Of(Recipe) ? OnDryGround : InTheShallows;
        {
            var stands = new bool[at.Count];
            var gaps = new float[at.Count];
            for (int k = 0; k < at.Count; k++)
            {
                var p = new Vector2(at[k].x, at[k].z);
                if (k + 1 < at.Count) gaps[k] = new Vector2(at[k + 1].x - at[k].x, at[k + 1].z - at[k].z).magnitude;
                float past = ground[p + outward[k] * Look] - at[k].y;
                int beyond = owner[ground.CellOf(p + outward[k] * Look)];
                stands[k] = own(owner[ground.CellOf(p - outward[k] * Look)]) && !own(beyond) && past > -12f && before[p + outward[k] * Look] > lowest && (face ? past > (beyond < 0 ? Drop : HeldFrom) : past < -(beyond < 0 ? Drop : HeldFrom)) && !OnAWay(p) && ClearOfWalls(p);
            }
            EarthRuns.Whole(stands, gaps, false, k => !OnAWay(new Vector2(at[k].x, at[k].z)));
            for (int k = 0; k < at.Count; k++)
            {
                if (!stands[k]) continue;
                var run = new EarthRun { name = name, street = !round };
                for (; k < at.Count && stands[k]; k++)
                {
                    run.line.Add(at[k]);
                    run.outward.Add(outward[k]);
                }
                if (run.line.Count <= 4) continue;
                if (face) HeldBack(run);
                else FootFree(run, own, outer);
                if (turned != face)
                {
                    run.line.Reverse();
                    run.outward.Reverse();
                }
                runs.Add(run);
            }
        }
    }

    public void Bared(System.Func<Vector2, bool> built)
    {
        var banked = new List<Vector2>();
        var before = runs.ToArray();
        runs.Clear();
        foreach (var run in before) Showing(run, banked);
        Eased(banked, built);
        walls = Recipe.ground.rock ? null : new SteppedWalls(this, built, walls);
        before = runs.ToArray();
        runs.Clear();
        foreach (var run in before) Showing(run, banked);
    }

    public void KeepWalls(System.Func<Vector3, Vector2, bool> stands)
    {
        var all = runs.ToArray();
        runs.Clear();
        foreach (var run in all)
        {
            EarthRun part = null;
            for (int k = 0; k < run.line.Count; k++)
            {
                if (!stands(run.line[k], run.outward[k]))
                {
                    Kept(part, run);
                    part = null;
                    continue;
                }
                part ??= new EarthRun { name = run.name, street = run.street, face = run.face };
                part.line.Add(run.line[k]);
                part.outward.Add(run.outward[k]);
            }
            Kept(part, run);
        }
    }

    void Showing(EarthRun run, List<Vector2> banked)
    {
        EarthRun part = null;
        for (int k = 0; k < run.line.Count; k++)
        {
            if (Shown(run, k) <= Shows)
            {
                banked.Add(new Vector2(run.line[k].x, run.line[k].z));
                Kept(part, run);
                part = null;
                continue;
            }
            part ??= new EarthRun { name = run.name, street = run.street, face = run.face };
            part.line.Add(run.line[k]);
            part.outward.Add(run.outward[k]);
        }
        Kept(part, run);
    }

    void Eased(List<Vector2> banked, System.Func<Vector2, bool> built)
    {
        var cells = new HashSet<int>();
        foreach (var p in banked)
            foreach (int o in Round(p, BankRound))
                if (Inside(o) && (owner[o] is < 1000 or >= 2000 && !OnAWay(ground.At(o)) && !built(ground.At(o)))) cells.Add(o);
        var order = new List<int>(cells);
        order.Sort();
        for (int pass = 0; pass < BankPasses; pass++)
            foreach (int o in order) ground.v[o] = (ground.v[o] * 2f + ground.v[o - 1] + ground.v[o + 1] + ground.v[o - before.wide] + ground.v[o + before.wide]) / 6f;
    }

    bool Inside(int o) => o % before.wide is var x && o / before.wide is var y && x > 0 && y > 0 && x < before.wide - 1 && y < before.wide - 1;

    float Shown(EarthRun run, int at)
    {
        float sum = 0f;
        int from = Mathf.Max(0, at - ShownRound), to = Mathf.Min(run.line.Count - 1, at + ShownRound);
        for (int k = from; k <= to; k++) sum += run.line[k].y - ground[new Vector2(run.line[k].x, run.line[k].z) + run.outward[k] * FootAt];
        return sum / (to - from + 1);
    }

    void Kept(EarthRun part, EarthRun of)
    {
        if (part == null || part.line.Count < ShortestWall) return;
        runs.Add(part);
        if (held.Contains(of)) held.Add(part);
    }

    void FootFree(EarthRun run, System.Func<int, bool> own, System.Func<Vector2, float> outer)
    {
        for (int k = 0; k < run.line.Count; k++)
        {
            Vector2 p = new(run.line[k].x, run.line[k].z), way = run.outward[k], side = new(way.y, -way.x);
            float foot = ground[p + way * 1.9f], rim = outer == null ? 0f : outer(p);
            if (foot > run.line[k].y - HeldFrom) continue;
            foreach (int c in InFrontOf(p, way, side))
                if (owner[c] < 0 && hard.Nearest(ground.At(c), out _) > hard.half + BesideTheHard || outer != null && own(owner[c]) && outer(ground.At(c)) > rim + InFront) ground.v[c] = Mathf.Min(ground.v[c], foot);
        }
    }

    IEnumerable<int> InFrontOf(Vector2 p, Vector2 way, Vector2 side)
    {
        for (float off = 0.25f; off <= 1.7f; off += 0.25f)
            for (float along = -0.5f; along <= 0.5f; along += 0.25f) yield return ground.CellOf(p + way * off + side * along);
    }

    void HeldBack(EarthRun run)
    {
        int n = run.line.Count;
        var tops = new float[n];
        for (int k = 0; k < n; k++)
        {
            var p = new Vector2(run.line[k].x, run.line[k].z) + run.outward[k] * (BehindBy + 0.8f);
            tops[k] = Mathf.Min(ground[p], run.line[k].y + WallHigh * 1.6f);
        }
        for (int pass = 0; pass < 12; pass++)
            for (int k = 0; k < n; k++) tops[k] = (tops[Mathf.Max(0, k - 1)] + tops[k] * 2f + tops[Mathf.Min(n - 1, k + 1)]) * 0.25f;
        for (int k = 0; k < n; k++)
        {
            var p = new Vector2(run.line[k].x, run.line[k].z) + run.outward[k] * BehindBy;
            for (float back = -0.2f; back <= 4f; back += 0.4f)
                for (float along = -0.6f; along <= 0.6f; along += 0.4f)
                {
                    var q = p + run.outward[k] * back + new Vector2(run.outward[k].y, -run.outward[k].x) * along;
                    int c = ground.CellOf(q);
                    if (owner[c] >= 0) continue;
                    float most = tops[k] + Mathf.Max(0f, back) * Turf;
                    ground.v[c] = back < 1.2f ? tops[k] : Mathf.Min(ground.v[c], most);
                }
            run.line[k] = new Vector3(p.x, tops[k], p.y);
            run.outward[k] = -run.outward[k];
        }
        run.face = false;
        held.Add(run);
    }

    public readonly HashSet<EarthRun> held = new();

    public bool InAWall(Vector2 p, float past)
    {
        float reach = past + LineBox.Slack;
        foreach (var r in runs)
            for (int k = 1; k < r.line.Count; k++)
                if (Between(r.line[k - 1].x, r.line[k].x, p.x, reach) && Between(r.line[k - 1].z, r.line[k].z, p.y, reach) && FreshLines.Off(p, new Vector2(r.line[k - 1].x, r.line[k - 1].z), new Vector2(r.line[k].x, r.line[k].z)) < past) return true;
        return false;
    }

    static bool Between(float a, float b, float at, float reach) => (at > a - reach || at > b - reach) && (at < a + reach || at < b + reach);

    bool ClearOfWalls(Vector2 p) => runs.TrueForAll(r => r.line.TrueForAll(q => new Vector2(q.x - p.x, q.z - p.y).sqrMagnitude > WallsApart * WallsApart));

    public bool OnAWay(Vector2 p) => ways.Exists(w => w.Within(p, w.half + 0.3f));

    public float WallMetres(bool face)
    {
        float sum = 0f;
        foreach (var r in runs)
            if (held.Contains(r) == face) sum += r.Length;
        return sum;
    }
}
