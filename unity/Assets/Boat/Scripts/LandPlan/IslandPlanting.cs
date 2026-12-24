using System.Collections.Generic;
using UnityEngine;

// An ordinary island planted (#202), from its raised grid, its made ground and its kind's rules (PlantRules), as plain sums of its seed for the island's worker: first what each place is like on an 8 m grid (how sheltered from the weather, how far in a hollow, how near water), then rule by rule, the trees first: each try kept in its own slot across the cores and then taken in order where it has room, so the same island on every machine; the trees' shade is worked out before what grows under them. A bank too steep to call land but drawn green (GreenBank) takes only the kinds whose rule climbs that far, and a steeper one only what holds on banks (PlantBanks). Where a crew may sit and sleep is laid before the plants (IslandRests). Many a beach is a wide flat a hand's breadth over the sea (LowBeach), and it is planted from FlatShore in. Nothing stands on a way, a landing, a site, a bare cliff, a rock or in water. The home island's (HomePlanted) reads its place's shares, has its hand-laid things put first, and refuses what must stay clear there.
public sealed class IslandPlanting
{
    public const float Coarse = 8f, ShadeCell = 4f, Lowest = 0.7f, Deepest = -1.2f, RoomCell = 6f, BeforeWay = 0.15f, PlainTree = 6f, CarpetWithin = 0.6f, GreenBank = 1.3f, HeartWithin = 0.75f, LowBeach = 0.22f, FlatShore = 4f;

    public readonly List<PlantedPiece> pieces = new();
    public readonly List<PalmPlan.Standing> shade = new();

    readonly PlantedIsland planted;
    readonly IMadeGround made;
    readonly float[] heights;
    readonly int n, m, sm;
    readonly float step, half;
    readonly float[] sheltered, hollow, wet, shades, weather;
    readonly List<Vector3> kept = new();
    readonly WindGrown blown;
    WindRoof roof;
    readonly Dictionary<long, List<Vector3>> taken = new();
    public PlantSquares squares { get; private set; }
    internal float Roomiest { get; private set; }

    IslandPlanting(PlantedIsland planted, IMadeGround made, float[] heights, int n, float step, float half)
    {
        this.planted = planted;
        this.made = made;
        this.heights = heights;
        this.n = n;
        this.step = step;
        this.half = half;
        blown = WindGrown.Over(Height, planted.wind);
        m = Mathf.CeilToInt(half * 2f / Coarse) + 1;
        sm = Mathf.CeilToInt(half * 2f / ShadeCell) + 1;
        sheltered = new float[m * m];
        hollow = new float[m * m];
        wet = new float[m * m];
        weather = new float[m * m];
        shades = new float[sm * sm];
    }

    public static IslandPlanting Kept(IslandPlan plan, float[] heights, int n, float step, List<Vector3> solid)
    {
        var planted = plan.planted;
        if (!WorkKept.On || planted.bySquares) return Lay(planted, plan.made, heights, n, step, plan.half, solid);
        planted.home?.Ready();
        string print = PrintOf(plan, n, solid);
        IslandPlanting kept = null;
        if (WorkKept.Read(print, r =>
            {
                var g = new IslandPlanting(planted, plan.made, heights, n, step, plan.half);
                g.pieces.AddRange(r.Take<PlantedPiece>());
                g.shade.AddRange(r.Take<PalmPlan.Standing>());
                kept = g;
            }))
        {
            planted.home?.Crowned(kept.pieces);
            return kept;
        }
        var made = Lay(planted, plan.made, heights, n, step, plan.half, solid);
        if (made == null) return null;
        var (pieces, shade) = (made.pieces.ToArray(), made.shade.ToArray());
        WorkKept.Write(print, w =>
        {
            w.Put(pieces);
            w.Put(shade);
        });
        return made;
    }

    static string PrintOf(IslandPlan plan, int n, List<Vector3> solid)
    {
        var planted = plan.planted;
        var print = WorkKept.Print("planted " + planted.biome, plan);
        print.Add(planted.seed);
        print.Near(planted.peak);
        foreach (int many in new[] { n, solid.Count, planted.lines.Count, planted.rounds.Count, planted.built.Count, planted.trodden.Count, planted.streets.Count }) print.Add(many);
        print.Near(planted.view ?? Vector2.zero);
        print.Near(planted.landing ?? Vector2.zero);
        foreach (var round in planted.rounds) print.Near(round.at);
        return print.Said();
    }

    public static IslandPlanting Lay(PlantedIsland planted, IMadeGround made, float[] heights, int n, float step, float half, List<Vector3> solid, bool treesOnly = false)
    {
        var rules = PlantRules.Of(planted.biome);
        if (rules == null) return null;
        var g = new IslandPlanting(planted, made, heights, n, step, half);
        planted.home?.Ready();
        g.Look();
        foreach (var s in solid) g.Take(new Vector2(s.x, s.y), s.z);
        g.HandLaid();
        if (planted.bySquares)
        {
            foreach (var rule in rules) g.Roomiest = Mathf.Max(g.Roomiest, rule.room * rule.size.y);
            g.squares = new PlantSquares(g, rules, half);
            g.squares.Standing(g.pieces, g.shade);
            return g;
        }
        if (g.blown != null) g.roof = new WindRoof(half);
        var filler = WindCushion.Filler(planted.biome);
        bool shaded = false, closed = false;
        for (int r = 0; r < rules.Length; r++)
        {
            if (!closed && rules[r].crown < WindCushion.LowCrown)
            {
                if (g.roof != null && filler != null) g.Filled(filler);
                closed = true;
            }
            if (!shaded && rules[r].crown <= 0f)
            {
                if (treesOnly) break;
                g.Shaded();
                shaded = true;
            }
            g.Rule(rules[r], r);
        }
        planted.home?.Crowned(g.pieces);
        g.taken.Clear();
        g.taken.TrimExcess();
        return g;
    }

    void HandLaid()
    {
        if (planted.home != null)
            foreach (var p in planted.home.ByHand(Height))
            {
                pieces.Add(p);
                if (p.stem <= 0f) continue;
                Take(p.Local, p.stem + 1f);
                shade.Add(new PalmPlan.Standing { foot = p.Local, crown = p.Local, footReach = p.stem * 1.6f, crownReach = p.kind == IslandPlant.UncutTree ? 13f : 6f });
            }
        foreach (var mark in PathMarks.Lay(planted, At))
        {
            pieces.Add(mark);
            if (mark.stem > 0f) Take(mark.Local, mark.stem + 0.3f);
        }
        foreach (var rest in planted.home != null ? new() : IslandRests.Lay(planted, At, Room, half))
        {
            pieces.Add(rest.piece);
            Take(rest.piece.Local, rest.room);
            kept.Add(new Vector3(rest.piece.at.x, rest.piece.at.z, rest.room));
        }
    }

    public float Height(Vector2 p) => BeachPlants.GroundAt(heights, n, step, half, p);

    internal float R(int rule, int salt, int i, int j) => Seeded.Grain(unchecked(planted.seed * 7 + rule * 104729 + salt * 1299709), i, j);

    Vector2 Combing => blown?.wind ?? planted.weatherFrom;

    static float TallOf(PlantRule rule, PlantedPiece piece) => PlantedCrowns.Tall(piece.kind, piece.shape) is > 0f and var tall ? tall : rule.tall > 1f ? rule.tall : PlainTree;

    void Look()
    {
        var from = planted.weatherFrom;
        var inland = new float[m * m];
        GridRows.Each(m, j =>
        {
            for (int i = 0; i < m; i++)
            {
                var p = new Vector2(-half + i * Coarse, -half + j * Coarse);
                if (planted.home != null) inland[j * m + i] = planted.home.Ashore(p);
                else made.Shape(p, out _, out _, out inland[j * m + i]);
                float h = Height(p);
                if (h < Deepest - 1f) continue;
                sheltered[j * m + i] = WindPruned.Shelter(Height, p, h, from);
                float round = 0f;
                for (int k = 0; k < 8; k++) round += Mathf.Max(Height(p + new Vector2(Mathf.Cos(k * 0.7854f), Mathf.Sin(k * 0.7854f)) * 18f), 0f);
                hollow[j * m + i] = Mathf.Clamp((round / 8f - h) / 3f, -1f, 1f);
                if (WaterAt(p)) wet[j * m + i] = 1f;
            }
        });
        for (int j = 2; j < m - 2; j++)
            for (int i = 2; i < m - 2; i++)
            {
                int k = j * m + i;
                var seaward = new Vector2(inland[k - 2] - inland[k + 2], inland[k - 2 * m] - inland[k + 2 * m]);
                if (seaward.sqrMagnitude > 1e-4f) weather[k] = PlantFields.Step(-0.35f, 0.75f, Vector2.Dot(seaward.normalized, from)) * (1f - 0.6f * PlantFields.Step(0.02f, 0.2f, sheltered[k]));
            }
        for (int turn = 0; turn < 2; turn++)
        {
            var was = (float[])wet.Clone();
            for (int j = 1; j < m - 1; j++)
                for (int i = 1; i < m - 1; i++)
                {
                    int k = j * m + i;
                    float most = Mathf.Max(Mathf.Max(was[k - 1], was[k + 1]), Mathf.Max(was[k - m], was[k + m]));
                    wet[k] = Mathf.Max(was[k], most * 0.6f);
                }
        }
    }

    bool WaterAt(Vector2 p) => planted.home != null ? planted.home.FromAStream(p) < Coarse * 0.6f : MadeLooks.Water(made.GroundAt(p)) || MadeLooks.Water(made.UnderAt(p, out _));

    static float Read(float[] grid, int wide, float cell, float half, Vector2 p)
    {
        float x = Mathf.Clamp((p.x + half) / cell, 0f, wide - 1.001f), y = Mathf.Clamp((p.y + half) / cell, 0f, wide - 1.001f);
        int i = (int)x, j = (int)y, k = j * wide + i;
        float u = x - i, v = y - j;
        return Mathf.Lerp(Mathf.Lerp(grid[k], grid[k + 1], u), Mathf.Lerp(grid[k + wide], grid[k + wide + 1], u), v);
    }

    public PlantPlace At(Vector2 p)
    {
        var at = new PlantPlace { seed = planted.seed, p = p, height = Height(p), way = planted.FromAWay(p), round = planted.FromARound(p), within = planted.InARound(p) };
        if (at.height < Deepest) return at;
        float dx = Height(p + new Vector2(1.5f, 0f)) - Height(p - new Vector2(1.5f, 0f)), dz = Height(p + new Vector2(0f, 1.5f)) - Height(p - new Vector2(0f, 1.5f));
        at.slope = Mathf.Sqrt(dx * dx + dz * dz) / 3f;
        at.high = Mathf.Clamp01(at.height / planted.peak);
        if (planted.home != null)
        {
            at.ashore = planted.home.Ashore(p);
            at.look = planted.home.GroundAt(p, at.height, BeachPlants.NormalAt(heights, n, step, half, p).y);
            at.home = planted.home.At(p);
        }
        else
        {
            made.Shape(p, out _, out _, out at.ashore);
            at.look = made.GroundAt(p);
            if (at.look == MadeLook.Cliff && at.slope < GreenBank) at.look = made.UnderAt(p, out _);
        }
        float shelter = Read(sheltered, m, Coarse, half, p);
        at.sheltered = WindPruned.Sheltered(shelter);
        at.exposed = Mathf.Clamp01(PlantFields.Step(0.02f, -0.12f, shelter) * 0.7f + 0.5f * PlantFields.Step(0.55f, 1f, at.high));
        at.hollow = Read(hollow, m, Coarse, half, p);
        at.wet = Read(wet, m, Coarse, half, p);
        at.shade = Read(shades, sm, ShadeCell, half, p);
        at.weather = Read(weather, m, Coarse, half, p);
        at.heart = 1f - Mathf.Clamp01(p.magnitude / (half * HeartWithin));
        at.fromTop = planted.view.HasValue ? (planted.view.Value - p).magnitude : p.magnitude;
        at.wide = PlantFields.At(planted.seed, 1, p, PlantFields.Wide);
        at.glade = PlantFields.At(planted.seed, 2, p, PlantFields.Glade);
        at.bed = PlantFields.At(planted.seed, 3, p, PlantFields.Bed);
        return at;
    }

    void Take(Vector2 p, float room)
    {
        if (room <= 0f) return;
        int reach = Mathf.CeilToInt(room / RoomCell);
        int i = Mathf.FloorToInt(p.x / RoomCell), j = Mathf.FloorToInt(p.y / RoomCell);
        for (int y = j - reach; y <= j + reach; y++)
            for (int x = i - reach; x <= i + reach; x++)
            {
                long key = ((long)x << 32) ^ (uint)y;
                if (!taken.TryGetValue(key, out var list)) taken[key] = list = new List<Vector3>();
                list.Add(new Vector3(p.x, p.y, room));
            }
    }

    internal bool Room(Vector2 p, float room)
    {
        long key = ((long)Mathf.FloorToInt(p.x / RoomCell) << 32) ^ (uint)Mathf.FloorToInt(p.y / RoomCell);
        if (!taken.TryGetValue(key, out var list)) return true;
        foreach (var t in list)
        {
            float apart = room + t.z, x = t.x - p.x, y = t.y - p.y;
            if (x * x + y * y < apart * apart) return false;
        }
        return true;
    }

    internal struct Tried
    {
        public PlantedPiece piece;
        public float room, crown;
        public bool stands;
    }

    internal static int CellsOf(PlantRule rule, float half) => Mathf.CeilToInt(half * 2f / rule.every);

    internal static PalmPlan.Standing ShadeOf(PlantedPiece piece, float crown) => new() { foot = piece.Local, crown = piece.Local, footReach = Mathf.Max(piece.stem * 3f, 0.6f), crownReach = crown };

    void Rule(PlantRule rule, int index)
    {
        int cells = CellsOf(rule, half);
        var rows = new List<Tried>[cells];
        GridRows.Each(cells, j =>
        {
            var row = new List<Tried>();
            for (int i = 0; i < cells; i++) Try(rule, index, i, j, row);
            if (row.Count > 0) rows[j] = row;
        });
        for (int j = 0; j < cells; j++)
        {
            if (rows[j] == null) continue;
            foreach (var t in rows[j])
            {
                if (roof != null && rule.crown < WindCushion.LowCrown && roof.Over(t.piece.Local)) continue;
                if (!Room(t.piece.Local, t.room) || roof != null && t.piece.sunk > 0f && roof.Hides(t.piece.Local, t.crown * WindCushion.Broader)) continue;
                if (t.crown > 0f && t.piece.sunk > 0f) roof?.Lay(t.piece.Local, t.crown * WindCushion.Broader);
                Take(t.piece.Local, t.room);
                pieces.Add(t.piece);
                if (t.crown > 0f) shade.Add(ShadeOf(t.piece, t.crown));
            }
            rows[j] = null;
        }
    }

    internal void Try(PlantRule rule, int index, int i, int j, List<Tried> into)
    {
        float roll = R(index, 3, i, j);
        if (roll >= rule.share) return;
        var p = new Vector2(-half + (i + R(index, 1, i, j)) * rule.every, -half + (j + R(index, 2, i, j)) * rule.every);
        if (Height(p) < Mathf.Min(rule.lowest, LowBeach)) return;
        if (rule.nearPeople && planted.home.WalkedNear(p) < HomePlanted.WalkedMost) return;
        var at = At(p);
        if (!Suits(rule, at)) return;
        if (roll >= Mathf.Clamp01(rule.where(at)) * rule.share) return;
        Keep(Laid(rule, index, at, i, j, 0, 1f), into);
        for (int k = 1; k <= rule.group; k++)
        {
            float a = (R(index, 4 + k * 5, i, j) + k) * 2.39996f, r = rule.groupReach * Mathf.Sqrt((k - 0.5f + R(index, 5 + k * 5, i, j)) / rule.group);
            var q = At(p + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r);
            if (!Suits(rule, q) || rule.where(q) <= 0.02f) continue;
            Keep(Laid(rule, index, q, i, j, k, Mathf.Lerp(1f, 0.6f, r / rule.groupReach)), into);
        }
    }

    static void Keep(Tried t, List<Tried> into)
    {
        if (t.stands) into.Add(t);
    }

    bool Refused(PlantRule rule, PlantedPiece piece) => planted.home != null && planted.home.Refuses(piece.Local, rule.stem, Mathf.Max(rule.crown, rule.room) * piece.size, piece.at.y + rule.tall * piece.high, piece.at.y);

    bool Suits(PlantRule rule, PlantPlace at) => at.height >= (planted.home == null && at.Beach && at.ashore > FlatShore ? Mathf.Min(rule.lowest, LowBeach) : rule.lowest) && at.slope <= rule.steepest && at.way > rule.fromAWay + BeforeWay && (rule.room > 0f ? at.round > rule.fromAWay : at.within < CarpetWithin) && (at.Dry || rule.inWater || rule.onBanks && at.Steep) && !Kept(at.p);

    bool Kept(Vector2 p)
    {
        foreach (var k in kept)
            if ((p.x - k.x) * (p.x - k.x) + (p.y - k.y) * (p.y - k.y) < k.z * k.z) return true;
        return false;
    }

    Tried Laid(PlantRule rule, int index, PlantPlace at, int i, int j, int k, float smaller)
    {
        float size = Mathf.Lerp(rule.size.x, rule.size.y, R(index, 6 + k * 5, i, j)) * smaller, turn = R(index, 7 + k * 5, i, j) * 360f;
        if (rule.combed) turn = Mathf.Atan2(-Combing.x, -Combing.y) * Mathf.Rad2Deg + (R(index, 7 + k * 5, i, j) - 0.5f) * 24f;
        if (rule.grained) turn = planted.Grain + (R(index, 7 + k * 5, i, j) - 0.5f) * 20f;
        if (rule.topward && planted.view.HasValue)
        {
            var to = planted.view.Value - at.p;
            turn = Mathf.Atan2(to.x, to.y) * Mathf.Rad2Deg + (R(index, 7 + k * 5, i, j) - 0.5f) * 16f;
        }
        if (rule.downhill || rule.across)
        {
            float dx = Height(at.p - new Vector2(1.5f, 0f)) - Height(at.p + new Vector2(1.5f, 0f)), dz = Height(at.p - new Vector2(0f, 1.5f)) - Height(at.p + new Vector2(0f, 1.5f));
            if (dx * dx + dz * dz > 1e-4f) turn = Mathf.Atan2(dx, dz) * Mathf.Rad2Deg + (R(index, 7 + k * 5, i, j) - 0.5f) * (rule.across ? 10f : 40f);
        }
        var up = Vector3.up;
        if (rule.withSlope > 0f)
        {
            float dx = (Height(at.p + new Vector2(1f, 0f)) - Height(at.p - new Vector2(1f, 0f))) * 0.5f, dz = (Height(at.p + new Vector2(0f, 1f)) - Height(at.p - new Vector2(0f, 1f))) * 0.5f;
            up = new Vector3(-dx * rule.withSlope, 1f, -dz * rule.withSlope).normalized;
        }
        var piece = new PlantedPiece
        {
            kind = rule.kind,
            shape = (byte)(rule.firstShape + Mathf.Min(rule.shapes - 1, (int)(R(index, 8 + k * 5, i, j) * rule.shapes))),
            at = new Vector3(at.p.x, at.height - rule.sunk * size, at.p.y),
            size = size,
            high = rule.topAt > 0f ? Mathf.Max(rule.topAt - at.height, 0.2f) : size * Mathf.Lerp(0.92f, 1.08f, R(index, 9 + k * 5, i, j)),
            turn = turn,
            stem = rule.stem * size,
            up = up,
        };
        bool stands = !Refused(rule, piece);
        if (blown != null && stands) piece = Closed(rule, at, blown.Of(piece, TallOf(rule, piece)), piece.high);
        return new Tried { piece = piece, room = rule.room * size, crown = rule.crown * size, stands = stands };
    }

    void Filled(PlantRule rule)
    {
        const int index = 1745;
        int cells = CellsOf(rule, half);
        for (int j = 0; j < cells; j++)
            for (int i = 0; i < cells; i++)
            {
                var p = new Vector2(-half + (i + R(index, 1, i, j)) * rule.every, -half + (j + R(index, 2, i, j)) * rule.every);
                if (!roof.Gap(p) || blown.Round(p) < WindCushion.FillFrom) continue;
                var at = At(p);
                if (!at.Green || !Suits(rule, at) || !Room(p, rule.room)) continue;
                var laid = Laid(rule, index, at, i, j, 0, 1f);
                if (!laid.stands || laid.piece.blown <= 0f) continue;
                var piece = laid.piece.sunk > 0f ? laid.piece : Lies(rule, at, laid.piece, WindCushion.Under(rule.kind), 1f);
                if (piece.sunk <= 0f || roof.Covered(p, rule.crown * piece.size) > 1f - WindCushion.FillsAtLeast) continue;
                piece.stem = 0f;
                pieces.Add(piece);
                Take(p, rule.room);
                shade.Add(ShadeOf(piece, laid.crown));
                roof.Lay(p, rule.crown * piece.size);
            }
    }

    PlantedPiece Closed(PlantRule rule, PlantPlace at, PlantedPiece piece, float high)
    {
        float under = WindCushion.Under(piece.kind);
        if (under <= 0f || piece.blown <= 0f || WindCushion.Alone(WindGrown.Own(piece.Local), piece.blown, at.ashore, WindCushion.OnACrest(Height, at.p, at.height), at.slope)) return piece;
        float closed = WindCushion.Closed(piece.high / high, piece.blown);
        if (closed <= 0f) return piece;
        return Lies(rule, at, piece, under, closed);
    }

    PlantedPiece Lies(PlantRule rule, PlantPlace at, PlantedPiece piece, float under, float closed)
    {
        const float broad = 4f;
        var rise = new Vector2(Height(at.p + new Vector2(broad, 0f)) - Height(at.p - new Vector2(broad, 0f)), Height(at.p + new Vector2(0f, broad)) - Height(at.p - new Vector2(0f, broad))) / (2f * broad);
        var made = WindCushion.Of(piece, TallOf(rule, piece), rule.crown, under, rise, blown.wind, closed);
        float reach = rule.crown * made.size;
        if (Mathf.Min(at.way, at.round) < reach + WindCushion.FromAWay || planted.home != null && planted.home.Beside(piece.Local, reach, piece.at.y + TallOf(rule, piece) * piece.high)) return piece;
        return made;
    }

    internal void Shaded()
    {
        foreach (var s in shade)
        {
            float reach = s.crownReach * 1.15f;
            int i0 = Mathf.Max(0, Mathf.FloorToInt((s.foot.x - reach + half) / ShadeCell)), i1 = Mathf.Min(sm - 1, Mathf.CeilToInt((s.foot.x + reach + half) / ShadeCell));
            int j0 = Mathf.Max(0, Mathf.FloorToInt((s.foot.y - reach + half) / ShadeCell)), j1 = Mathf.Min(sm - 1, Mathf.CeilToInt((s.foot.y + reach + half) / ShadeCell));
            for (int j = j0; j <= j1; j++)
                for (int i = i0; i <= i1; i++)
                {
                    float d = (new Vector2(-half + i * ShadeCell, -half + j * ShadeCell) - s.foot).magnitude;
                    shades[j * sm + i] = Mathf.Max(shades[j * sm + i], 1f - PlantFields.Step(0.45f, 1f, d / reach));
                }
        }
    }
}
