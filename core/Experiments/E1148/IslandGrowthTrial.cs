using System.Collections.Generic;
using UnityEngine;

// Experiment 1148 (wood-edges): the made island's growth as the game lays it, copied, with one change behind a flag: each canopy tree's height graded by its distance to the nearest open ground inland (grass, a field, a way, a clearing, and in one variant a cliff, high ground or rock too), shortest at the wood's edge and tallest at its heart, and the undergrowth thicker near the edge.
public enum EdgeOf
{
    AnyOpen,
    FlatOpen,
    WideOpen,
}

public sealed class IslandGrowthTrial
{
    public const float TileSize = 64f, GrassCell = 4f, UnderCell = 4f, LoneCell = 16f, HedgeEvery = 1.5f, Sink = ForestTrees.Sink, Eye = Views.Eye;
    public const float WayClear = 2f, TrailClear = 2.5f, LandingClear = 18f, ViewClearing = Views.Clearing, SiteClear = 0.9f, MostRock = 0.3f, SteepestTree = Views.SteepestWood, SteepestUnder = 1f, SteepestGrass = 0.7f;
    public const float CanopyFill = 0.85f, LoneFill = 0.1f, ForestUnder = 0.18f, ForestGround = 0.18f, OpenUnder = 0.06f, ScrubUnder = 0.2f, OpenGround = 0.08f, ShoreFill = 0.25f, HedgeFill = 0.5f, UnderClear = ForestTrees.UnderClear;
    public const int GrassCells = (int)(TileSize / GrassCell), SeaBearings = 72, LeastSeaBearings = 6, ViewLooks = 60;
    public const float PalmCoastFrom = 4f, PalmCoastTo = 34f, PalmSink = 0.15f;
    public const float ViewApart = 40f, SeaLooksPast = 400f, LandingsApart = 60f, TrailClimbCost = 6f, TrailOnWays = 0.6f, StraightMost = 40f, WalkEvery = 0.5f, LaneLeast = 12f, LaneMost = 30f, LaneUnder = 0.5f;

    public readonly IslandShape shape;
    public readonly IslandSites sites;
    public readonly MadeGround ground;
    public readonly Biome biome;
    public readonly List<Growth> growths;
    public readonly Vector2 weatherFrom;
    public readonly int worldSeed, tiles;
    public readonly float reach, canopyCell, canopyTall;
    public readonly bool grassy;
    public GrowthTrail trail;
    readonly int seed;
    bool lane;
    Vector2 laneFrom;
    float laneBearing, laneHalf, laneLength, laneEye;
    readonly Dictionary<long, GrowthTile> made = new();
    public const float EdgeCell = GrassCell, EdgeShortest = 0.45f, EdgeUnderMore = 0.25f;
    public readonly bool graded;
    public readonly float edgeReach;
    public readonly EdgeOf edgeOf;
    public int reads;
    sbyte[] openCells;
    int openSide, openFrom;

    IslandGrowthTrial(IslandShape shape, IslandSites sites, int worldSeed, Vector2 weatherFrom, MadeGround ground, bool graded, float edgeReach, EdgeOf edgeOf)
    {
        this.edgeOf = edgeOf;
        this.graded = graded;
        this.edgeReach = edgeReach;
        this.shape = shape;
        this.sites = sites;
        this.worldSeed = worldSeed;
        this.ground = ground ?? GroundOf(shape);
        biome = shape.recipe.biome;
        growths = Growths.For(biome);
        if (shape.fields.Count > 0 && !growths.Exists(x => x.role == GrowthRole.Hedge)) growths.Add(new Growth { name = "hedge", role = GrowthRole.Hedge, kind = ForestTrees.Kind.Bush, height = new Vector2(1.2f, 2.2f), placeholder = true });
        this.weatherFrom = weatherFrom.sqrMagnitude > 1e-6f ? weatherFrom.normalized : Vector2.up;
        reach = this.ground.reach;
        tiles = Mathf.CeilToInt(reach * 2f / TileSize);
        seed = unchecked(shape.recipe.seed * 31 + worldSeed * 7919);
        int loneKind = growths.FindIndex(x => x.role == GrowthRole.Lone);
        canopyTall = biome.canopy > 0f ? biome.canopy : shape.hinterland != null && shape.hinterland.AreaOf(HinterlandUse.Woods) > 0f && loneKind >= 0 ? growths[loneKind].height.y : 0f;
        canopyCell = Mathf.Clamp(canopyTall * 0.3f, 3.5f, 8f);
        if (graded)
        {
            openFrom = Mathf.CeilToInt((UnderClear * 3f + canopyCell + edgeReach + EdgeCell * 3f) / EdgeCell) + 4;
            openSide = Mathf.CeilToInt(tiles * TileSize / EdgeCell) + openFrom * 2;
            openCells = new sbyte[openSide * openSide];
        }
        var low = biome.low.colour;
        grassy = growths.Exists(x => x.role == GrowthRole.Grass) || (low.g > low.r && low.g > low.b * 1.15f && low.g > 0.25f);
    }

    public static MadeGround GroundOf(IslandShape shape)
    {
        var plan = new IslandPlan { half = Mathf.Ceil(shape.recipe.Reach / 8f) * 8f };
        plan.GridPoints(out float step);
        return new MadeGround(shape, plan.half, step);
    }

    public static IslandGrowthTrial For(IslandShape shape, IslandSites sites, int worldSeed, Vector2 weatherFrom, MadeGround ground = null, bool graded = false, float edgeReach = 32f, EdgeOf edgeOf = EdgeOf.AnyOpen)
    {
        var g = new IslandGrowthTrial(shape, sites, worldSeed, weatherFrom, ground, graded, edgeReach, edgeOf);
        g.trail = g.Trail();
        return g;
    }

    public float Height(Vector2 p) => ground.Shape(p, out _, out _, out _);

    public IslandGround GroundAt(Vector2 p) => MadeGround.GroundOf(ground.GroundAt(p));

    float R(int salt, int i, int j) => Seeded.Grain(unchecked(seed + salt * 104729), i, j);

    public GrowthTile Tile(int i, int j)
    {
        long key = ((long)i << 32) | (uint)j;
        lock (made)
            if (made.TryGetValue(key, out var known)) return known;
        var t = Lay(i, j);
        lock (made)
        {
            if (made.TryGetValue(key, out var raced)) return raced;
            made[key] = t;
            return t;
        }
    }

    public List<GrowthTile> Every()
    {
        var all = new List<GrowthTile>();
        for (int j = 0; j < tiles; j++)
            for (int i = 0; i < tiles; i++) all.Add(Tile(i, j));
        return all;
    }

    public List<GrowthTile> Near(Vector2 local, float within)
    {
        var near = new List<GrowthTile>();
        int i0 = Mathf.Max(0, Mathf.FloorToInt((local.x - within + reach) / TileSize)), i1 = Mathf.Min(tiles - 1, Mathf.FloorToInt((local.x + within + reach) / TileSize));
        int j0 = Mathf.Max(0, Mathf.FloorToInt((local.y - within + reach) / TileSize)), j1 = Mathf.Min(tiles - 1, Mathf.FloorToInt((local.y + within + reach) / TileSize));
        for (int j = j0; j <= j1; j++)
            for (int i = i0; i <= i1; i++) near.Add(Tile(i, j));
        return near;
    }

    struct Clear
    {
        public Vector2 a, b;
        public float r;
    }

    sealed class Here
    {
        public float h, slope, rock, ashore;
        public IslandGround g;
    }

    Here Read(Vector2 p)
    {
        System.Threading.Interlocked.Increment(ref reads);
        var at = new Here { h = ground.Shape(p, out _, out float rock, out float ashore) };
        at.rock = rock;
        at.ashore = ashore;
        float dx = Height(p + new Vector2(2f, 0f)) - Height(p - new Vector2(2f, 0f)), dz = Height(p + new Vector2(0f, 2f)) - Height(p - new Vector2(0f, 2f));
        at.slope = Mathf.Sqrt(dx * dx + dz * dz) / 4f;
        at.g = GroundAt(p);
        return at;
    }

    static bool Land(IslandGround g) => g == IslandGround.Low || g == IslandGround.Mid || g == IslandGround.High;

    public bool Wooded(IslandGround g, float slope, float rock) => biome.canopy > 0f && (g == IslandGround.Low || g == IslandGround.Mid) && slope < SteepestTree && rock < MostRock;

    bool WoodedAt(Vector2 p, IslandGround g, float slope, float rock)
    {
        var h = shape.hinterland;
        if (h == null) return Wooded(g, slope, rock);
        var use = h.UseNear(p);
        if (use == HinterlandUse.Woods) return canopyTall > 0f && Land(g) && slope < SteepestTree && rock < MostRock;
        return use == HinterlandUse.Wild && Wooded(g, slope, rock);
    }

    bool Open(Vector2 p) => shape.hinterland != null && shape.hinterland.Open(p);

    bool Tilled(Vector2 p) => shape.hinterland != null && shape.hinterland.UseNear(p) is HinterlandUse.Gardens or HinterlandUse.Farmland;

    float Exposure(Vector2 p, float h, float ashore)
    {
        float windward = p.sqrMagnitude > 1f ? Mathf.Clamp01(Vector2.Dot(p.normalized, weatherFrom)) : 0f;
        return Mathf.Clamp01(windward * (1f - IslandShape.Edge(0f, 160f, ashore)) + 0.6f * IslandShape.Edge(0.6f, 1f, h / Mathf.Max(shape.recipe.peak, 1f)));
    }

    List<Clear> ClearsNear(Vector2 min, Vector2 max)
    {
        var clears = new List<Clear>();
        const float margin = 12f;
        bool Touches(Vector2 a, Vector2 b, float r) => Mathf.Max(a.x, b.x) + r >= min.x - margin && Mathf.Min(a.x, b.x) - r <= max.x + margin && Mathf.Max(a.y, b.y) + r >= min.y - margin && Mathf.Min(a.y, b.y) - r <= max.y + margin;
        foreach (var w in shape.ways)
            for (int k = 1; k < w.points.Count; k++)
            {
                var a = new Vector2(w.points[k - 1].x, w.points[k - 1].z);
                var b = new Vector2(w.points[k].x, w.points[k].z);
                float r = w.halfWidth + WayClear;
                if (Touches(a, b, r)) clears.Add(new Clear { a = a, b = b, r = r });
            }
        if (trail != null)
        {
            for (int k = 1; k < trail.points.Count; k++)
            {
                var a = new Vector2(trail.points[k - 1].x, trail.points[k - 1].z);
                var b = new Vector2(trail.points[k].x, trail.points[k].z);
                if (Touches(a, b, TrailClear)) clears.Add(new Clear { a = a, b = b, r = TrailClear });
            }
            if (Touches(trail.landing, trail.landing, LandingClear)) clears.Add(new Clear { a = trail.landing, b = trail.landing, r = LandingClear });
            if (Touches(trail.view, trail.view, ViewClearing)) clears.Add(new Clear { a = trail.view, b = trail.view, r = ViewClearing });
        }
        if (sites != null)
            foreach (var s in sites.sites)
            {
                float r = s.type.radius * SiteClear;
                if (Touches(s.at, s.at, r)) clears.Add(new Clear { a = s.at, b = s.at, r = r });
            }
        return clears;
    }

    static bool Cleared(List<Clear> clears, Vector2 p, float extra = 0f)
    {
        foreach (var c in clears)
        {
            float r = c.r + extra;
            if (p.x < Mathf.Min(c.a.x, c.b.x) - r || p.x > Mathf.Max(c.a.x, c.b.x) + r || p.y < Mathf.Min(c.a.y, c.b.y) - r || p.y > Mathf.Max(c.a.y, c.b.y) + r) continue;
            if (ForestTrees.FromLine(p, c.a, c.b) < r) return true;
        }
        return false;
    }

    bool InAField(Vector2 p)
    {
        foreach (var f in shape.fields)
            if (f.Holds(p)) return true;
        return false;
    }

    int CanopyGrowth(Vector2 p, float h, float exposure)
    {
        int first = -1, second = -1;
        for (int k = 0; k < growths.Count; k++)
            if (growths[k].role == GrowthRole.Canopy)
            {
                if (first < 0) first = k;
                else if (second < 0) second = k;
            }
        if (first < 0) return growths.FindIndex(x => x.role == GrowthRole.Lone);
        if (second < 0) return first;
        bool hard = exposure > 0.35f || h / Mathf.Max(shape.recipe.peak, 1f) > ForestTrees.RidgeFrom;
        return hard || shape.Noise(p / 70f + new Vector2(311f, 77f)) < 0f ? first : second;
    }

    bool CanopyAt(GrowthTile t, int ci, int cj, List<Clear> clears, ref EdgeField wide, out Vector2 p, out int growth, out float height, out Here at)
    {
        growth = -1;
        height = 0f;
        at = null;
        p = new Vector2((ci + 0.15f + 0.7f * R(1, ci, cj)) * canopyCell, (cj + 0.15f + 0.7f * R(2, ci, cj)) * canopyCell);
        if (Mathf.Abs(p.x) >= reach || Mathf.Abs(p.y) >= reach) return false;
        float h = Height(p);
        if (h < 1f) return false;
        at = Read(p);
        if (!WoodedAt(p, at.g, at.slope, at.rock) || at.ashore < 3f) return false;
        float exposure = Exposure(p, at.h, at.ashore);
        growth = CanopyGrowth(p, at.h, exposure);
        if (growth < 0) return false;
        var kind = growths[growth];
        float fill = CanopyFill * (1f - 0.45f * exposure);
        if (kind.palm) fill *= Mathf.Lerp(1f, 0.5f, IslandShape.Edge(20f, 120f, at.ashore)) * (shape.Noise(p / 45f) > -0.25f ? 1f : 0.3f);
        if (R(3, ci, cj) >= fill) return false;
        if (Cleared(clears, p) || InAField(p)) return false;
        float grow = Mathf.Lerp(0.8f, 1.15f, R(4, ci, cj));
        float shore = kind.palm ? 1f : Mathf.Lerp(0.55f, 1f, IslandShape.Edge(0f, 40f, at.ashore));
        height = canopyTall * grow * (1f - 0.4f * exposure) * (1f - 0.25f * IslandShape.Edge(0.4f, 1f, at.slope)) * shore;
        if (kind.palm) height = Mathf.Clamp(height, kind.height.x, kind.height.y);
        else if (graded)
        {
            wide ??= FieldFor(t);
            height *= Mathf.Lerp(EdgeShortest, 1f, IslandShape.Edge(0f, edgeReach, FromTheEdge(p, wide)));
        }
        return !BlocksTheLane(p, at.h + height);
    }

    GrowthTile Lay(int ti, int tj)
    {
        var t = new GrowthTile { i = ti, j = tj, min = new Vector2(-reach + ti * TileSize, -reach + tj * TileSize) };
        t.max = t.min + new Vector2(TileSize, TileSize);
        t.grass = new byte[GrassCells * GrassCells];
        Ways(t);
        float most = float.MinValue;
        for (int y = 0; y <= 8; y++)
            for (int x = 0; x <= 8; x++) most = Mathf.Max(most, Height(t.min + new Vector2(x, y) * (TileSize / 8f)));
        if (most < 0f)
            return t;
        var clears = ClearsNear(t.min, t.max);
        EdgeField wide = null;
        var trunks = new List<Vector3>();
        if (canopyTall > 0f)
        {
            int ci0 = Mathf.FloorToInt((t.min.x - UnderClear * 3f) / canopyCell), ci1 = Mathf.FloorToInt((t.max.x + UnderClear * 3f) / canopyCell);
            int cj0 = Mathf.FloorToInt((t.min.y - UnderClear * 3f) / canopyCell), cj1 = Mathf.FloorToInt((t.max.y + UnderClear * 3f) / canopyCell);
            for (int cj = cj0; cj <= cj1; cj++)
                for (int ci = ci0; ci <= ci1; ci++)
                {
                    if (!CanopyAt(t, ci, cj, clears, ref wide, out var p, out int growth, out float height, out var at)) continue;
                    var kind = growths[growth];
                    float girth = kind.palm ? 0.9f : height * Mathf.Lerp(0.085f, 0.12f, R(5, ci, cj)) * (kind.kind == ForestTrees.Kind.Aspen ? 0.6f : kind.kind == ForestTrees.Kind.Spruce ? 0.8f : kind.kind == ForestTrees.Kind.Resin ? 3f : 1f);
                    trunks.Add(new Vector3(p.x, p.y, girth / Mathf.PI * 0.5f));
                    if (p.x < t.min.x || p.y < t.min.y || p.x >= t.max.x || p.y >= t.max.y) continue;
                    if (kind.palm) AddPalm(t, growth, p, at, height, ci, cj);
                    else AddTree(t, growth, kind.kind, p, at, height, girth, Mathf.Lerp(0f, 1.5f, R(6, ci, cj)) + at.slope * 1.5f, R(7, ci, cj), R(8, ci, cj));
                }
        }
        int lone = growths.FindIndex(x => x.role == GrowthRole.Lone);
        if (lone >= 0)
            Cells(t, LoneCell, 20, (p, ci, cj) =>
            {
                if (R(21, ci, cj) >= LoneFill) return;
                var at = Read(p);
                if (!(at.g == IslandGround.Low || at.g == IslandGround.Mid) || at.slope > 0.6f || at.rock > MostRock || Cleared(clears, p) || InAField(p) || Open(p)) return;
                var kind = growths[lone];
                float height = Mathf.Lerp(kind.height.x, kind.height.y, R(22, ci, cj)) * (1f - 0.35f * Exposure(p, at.h, at.ashore));
                float girth = height * Mathf.Lerp(0.09f, 0.13f, R(23, ci, cj));
                trunks.Add(new Vector3(p.x, p.y, girth / Mathf.PI * 0.5f));
                AddTree(t, lone, kind.kind, p, at, height, girth, Mathf.Lerp(1f, 6f, R(24, ci, cj)), R(25, ci, cj), R(26, ci, cj));
            });
        int under = growths.FindIndex(x => x.role == GrowthRole.Under), low = growths.FindIndex(x => x.role == GrowthRole.Ground), shoreKind = growths.FindIndex(x => x.role == GrowthRole.Shore);
        bool scrub = biome.canopy <= 0f && !grassy;
        Cells(t, UnderCell, 40, (p, ci, cj) =>
        {
            float roll = R(41, ci, cj);
            bool edgeUnder = false;
            if (roll >= 0.45f)
            {
                if (!graded || under < 0 || R(44, ci, cj) >= EdgeUnderMore) return;
                edgeUnder = true;
            }
            var at = Read(p);
            if (edgeUnder && (at.g == IslandGround.Beach || !WoodedAt(p, at.g, at.slope, at.rock) || R(45, ci, cj) >= 1f - IslandShape.Edge(0f, edgeReach * 0.5f, FromTheEdge(p, wide ??= FieldFor(t))))) return;
            if (at.g == IslandGround.Beach)
            {
                if (shoreKind < 0 || at.h < 1f || at.ashore < 3f || roll >= ShoreFill || Cleared(clears, p)) return;
                AddLow(t, shoreKind, p, at, ci, cj);
                return;
            }
            if (!Land(at.g) || at.slope > SteepestUnder || at.rock > MostRock || at.h < 0.9f) return;
            bool wooded = WoodedAt(p, at.g, at.slope, at.rock);
            float underChance = under < 0 ? 0f : wooded ? ForestUnder : scrub ? ScrubUnder : OpenUnder;
            float groundChance = low < 0 ? 0f : wooded ? ForestGround : OpenGround;
            int pick = edgeUnder || roll < underChance ? under : roll < underChance + groundChance ? low : -1;
            if (pick < 0) return;
            foreach (var trunk in trunks)
                if ((new Vector2(trunk.x, trunk.y) - p).sqrMagnitude < (UnderClear + trunk.z) * (UnderClear + trunk.z)) return;
            if (Cleared(clears, p) || InAField(p) || Tilled(p) || (pick == under && Open(p))) return;
            AddLow(t, pick, p, at, ci, cj);
        });
        Hedges(t, clears);
        Grass(t, clears);
        return t;
    }

    sealed class EdgeField
    {
        public int x0, y0, nx, ny;
        public float[] d;
    }

    float FieldMargin => UnderClear * 3f + canopyCell + edgeReach + EdgeCell * 2f;

    EdgeField FieldFor(GrowthTile t) => FieldOver(t.min, t.max, FieldMargin);

    EdgeField FieldOver(Vector2 min, Vector2 max, float margin)
    {
        var far = new Vector2(margin, margin);
        var clears = ClearsNear(min - far, max + far);
        var f = new EdgeField { x0 = Mathf.FloorToInt((min.x - margin + reach) / EdgeCell), y0 = Mathf.FloorToInt((min.y - margin + reach) / EdgeCell) };
        f.nx = Mathf.CeilToInt((max.x + margin + reach) / EdgeCell) - f.x0 + 1;
        f.ny = Mathf.CeilToInt((max.y + margin + reach) / EdgeCell) - f.y0 + 1;
        f.d = new float[f.nx * f.ny];
        const float far2 = 1e6f, diag = 1.41421356f;
        var open = OpenOver(f, clears);
        for (int k = 0; k < f.d.Length; k++) f.d[k] = open[k] ? 0f : far2;
        for (int y = 0; y < f.ny; y++)
            for (int x = 0; x < f.nx; x++)
            {
                int k = y * f.nx + x;
                float v = f.d[k];
                if (x > 0) v = Mathf.Min(v, f.d[k - 1] + 1f);
                if (y > 0)
                {
                    v = Mathf.Min(v, f.d[k - f.nx] + 1f);
                    if (x > 0) v = Mathf.Min(v, f.d[k - f.nx - 1] + diag);
                    if (x < f.nx - 1) v = Mathf.Min(v, f.d[k - f.nx + 1] + diag);
                }
                f.d[k] = v;
            }
        for (int y = f.ny - 1; y >= 0; y--)
            for (int x = f.nx - 1; x >= 0; x--)
            {
                int k = y * f.nx + x;
                float v = f.d[k];
                if (x < f.nx - 1) v = Mathf.Min(v, f.d[k + 1] + 1f);
                if (y < f.ny - 1)
                {
                    v = Mathf.Min(v, f.d[k + f.nx] + 1f);
                    if (x < f.nx - 1) v = Mathf.Min(v, f.d[k + f.nx + 1] + diag);
                    if (x > 0) v = Mathf.Min(v, f.d[k + f.nx - 1] + diag);
                }
                f.d[k] = v;
            }
        return f;
    }

    bool[] OpenOver(EdgeField f, List<Clear> clears)
    {
        var open = new bool[f.nx * f.ny];
        if (edgeOf != EdgeOf.WideOpen)
        {
            for (int y = 0; y < f.ny; y++)
                for (int x = 0; x < f.nx; x++) open[y * f.nx + x] = OpenCell(f.x0 + x, f.y0 + y, clears);
            return open;
        }
        int wx = f.nx + 4, wy = f.ny + 4;
        var raw = new bool[wx * wy];
        for (int y = 0; y < wy; y++)
            for (int x = 0; x < wx; x++) raw[y * wx + x] = OpenCell(f.x0 + x - 2, f.y0 + y - 2, clears);
        var core = new bool[wx * wy];
        for (int y = 1; y < wy - 1; y++)
            for (int x = 1; x < wx - 1; x++)
            {
                bool all = true;
                for (int dy = -1; dy <= 1 && all; dy++)
                    for (int dx = -1; dx <= 1 && all; dx++) all = raw[(y + dy) * wx + x + dx];
                core[y * wx + x] = all;
            }
        for (int y = 0; y < f.ny; y++)
            for (int x = 0; x < f.nx; x++)
            {
                bool any = false;
                for (int dy = -1; dy <= 1 && !any; dy++)
                    for (int dx = -1; dx <= 1 && !any; dx++) any = core[(y + 2 + dy) * wx + x + 2 + dx];
                open[y * f.nx + x] = any;
            }
        return open;
    }

    Vector2 EdgeCellAt(int x, int y) => new Vector2(-reach + (x + 0.5f) * EdgeCell, -reach + (y + 0.5f) * EdgeCell);

    bool OpenInland(Vector2 p, List<Clear> clears)
    {
        if (Mathf.Abs(p.x) >= reach || Mathf.Abs(p.y) >= reach || Height(p) < 0.9f) return false;
        var at = Read(p);
        if (at.g == IslandGround.Beach || at.ashore < 3f) return false;
        if (WoodedAt(p, at.g, at.slope, at.rock) && !Cleared(clears, p) && !InAField(p)) return false;
        if (edgeOf == EdgeOf.AnyOpen) return true;
        return (at.g == IslandGround.Low || at.g == IslandGround.Mid || at.g == IslandGround.Field || at.g == IslandGround.Road) && at.slope < SteepestTree && at.rock < MostRock;
    }

    bool OpenCell(int x, int y, List<Clear> clears)
    {
        int k = (y + openFrom) * openSide + x + openFrom;
        sbyte known = openCells[k];
        if (known != 0) return known > 0;
        bool open = OpenInland(EdgeCellAt(x, y), clears);
        openCells[k] = open ? (sbyte)1 : (sbyte)-1;
        return open;
    }

    float FromTheEdge(Vector2 p, EdgeField f)
    {
        int x = Mathf.FloorToInt((p.x + reach) / EdgeCell) - f.x0, y = Mathf.FloorToInt((p.y + reach) / EdgeCell) - f.y0;
        if (x < 0 || y < 0 || x >= f.nx || y >= f.ny) return edgeReach;
        return Mathf.Clamp(f.d[y * f.nx + x] * EdgeCell - EdgeCell * 0.5f, 0f, edgeReach);
    }

    public float EdgeDistanceAt(Vector2 p) => FromTheEdge(p, FieldOver(p, p, edgeReach + EdgeCell * 2f));

    public bool OpenInlandAt(Vector2 p)
    {
        var far = new Vector2(EdgeCell, EdgeCell);
        return OpenInland(p, ClearsNear(p - far, p + far));
    }


    void Cells(GrowthTile t, float cell, int salt, System.Action<Vector2, int, int> each)
    {
        int ci0 = Mathf.FloorToInt(t.min.x / cell), ci1 = Mathf.CeilToInt(t.max.x / cell), cj0 = Mathf.FloorToInt(t.min.y / cell), cj1 = Mathf.CeilToInt(t.max.y / cell);
        for (int cj = cj0; cj <= cj1; cj++)
            for (int ci = ci0; ci <= ci1; ci++)
            {
                var p = new Vector2((ci + 0.1f + 0.8f * R(salt, ci, cj)) * cell, (cj + 0.1f + 0.8f * R(salt + 1, ci, cj)) * cell);
                if (p.x < t.min.x || p.y < t.min.y || p.x >= t.max.x || p.y >= t.max.y || Mathf.Abs(p.x) >= reach || Mathf.Abs(p.y) >= reach) continue;
                each(p, ci, cj);
            }
    }

    void AddTree(GrowthTile t, int growth, ForestTrees.Kind kind, Vector2 p, Here at, float height, float girth, float lean, float turnRoll, float leanRoll)
    {
        var downhill = new Vector2(Height(p - new Vector2(2f, 0f)) - Height(p + new Vector2(2f, 0f)), Height(p - new Vector2(0f, 2f)) - Height(p + new Vector2(0f, 2f)));
        float turn = turnRoll * 360f;
        float leanTurn = downhill.sqrMagnitude > 1e-4f ? Mathf.Repeat(Mathf.Atan2(downhill.x, downhill.y) * Mathf.Rad2Deg + (leanRoll - 0.5f) * 80f, 360f) : turn;
        float y = at.h - Sink;
        float r = lean * Mathf.Deg2Rad, a = leanTurn * Mathf.Deg2Rad;
        var tip = new Vector3(p.x + Mathf.Sin(a) * Mathf.Sin(r) * height, y + Mathf.Cos(r) * height, p.y + Mathf.Cos(a) * Mathf.Sin(r) * height);
        t.trees.Add(new ForestTrees.Tree { kind = kind, foot = new Vector3(p.x, y, p.y), tip = tip, turn = turn, height = height, girth = girth, lean = lean, leanTurn = leanTurn });
        t.treeGrowth.Add((byte)growth);
    }

    void AddLow(GrowthTile t, int growth, Vector2 p, Here at, int ci, int cj)
    {
        var kind = growths[growth];
        float height = Mathf.Lerp(kind.height.x, kind.height.y, R(50, ci, cj));
        AddTree(t, growth, kind.kind, p, at, height, height * 0.1f, Mathf.Lerp(0f, 4f, R(51, ci, cj)), R(52, ci, cj), R(53, ci, cj));
    }

    void AddPalm(GrowthTile t, int growth, Vector2 p, Here at, float height, int ci, int cj)
    {
        float coastal = 1f - Mathf.Clamp01((at.ashore - PalmCoastFrom) / (PalmCoastTo - PalmCoastFrom));
        var seaward = p.sqrMagnitude > 1f ? p.normalized : Vector2.up;
        float swing = (R(60, ci, cj) - 0.5f) * 70f * Mathf.Deg2Rad;
        var toSea = new Vector2(seaward.x * Mathf.Cos(swing) - seaward.y * Mathf.Sin(swing), seaward.x * Mathf.Sin(swing) + seaward.y * Mathf.Cos(swing));
        float any = R(61, ci, cj) * Mathf.PI * 2f;
        var way = toSea * (coastal * 1.6f) + new Vector2(Mathf.Sin(any), Mathf.Cos(any)) * (1f - coastal);
        float leanTurn = Mathf.Repeat(Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg, 360f);
        float share = Mathf.Lerp(0.04f, 0.14f, R(62, ci, cj)) + coastal * Mathf.Lerp(0.08f, 0.22f, R(63, ci, cj));
        var palm = new GrownPalm { foot = new Vector3(p.x, at.h - PalmSink, p.y), height = height, lean = height * share, leanTurn = leanTurn, coastal = coastal };
        t.palms.Add(palm);
        t.palmGrowth.Add((byte)growth);
    }

    void Hedges(GrowthTile t, List<Clear> clears)
    {
        if (shape.fields.Count == 0) return;
        int hedge = growths.FindIndex(x => x.role == GrowthRole.Hedge);
        var patches = shape.fields.FindAll(f => f.at.x + f.radius * 1.4f >= t.min.x && f.at.x - f.radius * 1.4f <= t.max.x && f.at.y + f.radius * 1.4f >= t.min.y && f.at.y - f.radius * 1.4f <= t.max.y);
        if (patches.Count == 0) return;
        int n = Mathf.RoundToInt(TileSize / HedgeEvery);
        int bi = Mathf.RoundToInt(t.min.x / HedgeEvery), bj = Mathf.RoundToInt(t.min.y / HedgeEvery);
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                int ci = bi + x, cj = bj + y;
                var p = new Vector2((ci + 0.5f) * HedgeEvery, (cj + 0.5f) * HedgeEvery);
                if (R(70, ci, cj) >= HedgeFill) continue;
                bool on = false;
                foreach (var f in patches)
                    if (f.Plot(p, out _, out bool h) && h)
                    {
                        on = true;
                        break;
                    }
                if (!on) continue;
                var at = Read(p);
                if (at.g != IslandGround.Field || Cleared(clears, p)) continue;
                AddLow(t, hedge, p, at, ci, cj);
            }
    }

    void Grass(GrowthTile t, List<Clear> clears)
    {
        if (!grassy) return;
        for (int y = 0; y < GrassCells; y++)
            for (int x = 0; x < GrassCells; x++)
            {
                var p = t.min + new Vector2((x + 0.5f) * GrassCell, (y + 0.5f) * GrassCell);
                if (Mathf.Abs(p.x) >= reach || Mathf.Abs(p.y) >= reach || Height(p) < 0.9f) continue;
                var at = Read(p);
                if (!Land(at.g) || at.slope > SteepestGrass || at.rock > MostRock || Cleared(clears, p, -1f)) continue;
                float thick = Mathf.Lerp(0.6f, 1f, shape.Noise(p / 25f) * 0.5f + 0.5f);
                if (Tilled(p)) continue;
                if (WoodedAt(p, at.g, at.slope, at.rock)) thick *= 0.25f;
                t.grass[y * GrassCells + x] = (byte)Mathf.RoundToInt(255f * thick);
            }
    }

    void Ways(GrowthTile t)
    {
        foreach (var w in shape.ways)
        {
            int from = -1;
            for (int k = 0; k < w.points.Count; k++)
            {
                var p = w.points[k];
                bool inside = p.x >= t.min.x - w.halfWidth && p.z >= t.min.y - w.halfWidth && p.x < t.max.x + w.halfWidth && p.z < t.max.y + w.halfWidth;
                if (inside && from < 0) from = Mathf.Max(0, k - 1);
                if (!inside && from >= 0)
                {
                    t.ways.Add(new WayPiece { way = w, from = from, to = k });
                    from = -1;
                }
            }
            if (from >= 0) t.ways.Add(new WayPiece { way = w, from = from, to = w.points.Count - 1 });
        }
    }

    public List<Vector2> Landings()
    {
        var shores = new List<Vector2>();
        var anchorage = ShipAccess.Best(shape);
        if (anchorage != null) shores.Add(anchorage.landing);
        foreach (var l in IslandCheck.Landings(shape)) shores.Add(l.shore);
        var landings = new List<Vector2>();
        foreach (var shore in shores)
        {
            var inward = shore.sqrMagnitude > 1f ? -shore.normalized : Vector2.up;
            var landing = shore + inward * 12f;
            for (float d = 4f; d < 60f; d += 2f)
                if (Height(shore + inward * d) > 1.2f)
                {
                    landing = shore + inward * d;
                    break;
                }
            if (!landings.Exists(x => (x - landing).sqrMagnitude < LandingsApart * LandingsApart)) landings.Add(landing);
        }
        return landings;
    }

    sealed class Walks
    {
        public int n;
        public float step;
        public float[] h, cost;
        public int[] came;

        public float reach;

        public Vector2 At(int c) => new Vector2(-reach + c % n * step, -reach + c / n * step);
    }

    static readonly int[] Dx = { 1, -1, 0, 0, 1, 1, -1, -1 };
    static readonly int[] Dy = { 0, 0, 1, -1, 1, -1, 1, -1 };

    Walks Walked(List<Vector2> landings)
    {
        var w = new Walks { step = ground.cell, reach = reach };
        w.n = Mathf.RoundToInt(reach * 2f / w.step);
        int all = w.n * w.n;
        w.h = new float[all];
        w.cost = new float[all];
        w.came = new int[all];
        var onWay = new bool[all];
        for (int c = 0; c < all; c++)
        {
            var p = w.At(c);
            float h = Height(p);
            var g = h >= WayFinder.Lowest ? GroundAt(p) : IslandGround.Deep;
            w.h[c] = g == IslandGround.River || g == IslandGround.Lake ? -1f : h;
            onWay[c] = g == IslandGround.Road;
            w.cost[c] = float.MaxValue;
            w.came[c] = -1;
        }
        var open = new WayFinder.Heap();
        foreach (var l in landings)
        {
            int i = Mathf.Clamp(Mathf.RoundToInt((l.x + reach) / w.step), 0, w.n - 1), j = Mathf.Clamp(Mathf.RoundToInt((l.y + reach) / w.step), 0, w.n - 1);
            int c = j * w.n + i;
            if (w.h[c] < WayFinder.Lowest) continue;
            w.cost[c] = 0f;
            open.Push(c, 0f);
        }
        while (open.Count > 0)
        {
            int c = open.Pop(out float f);
            if (f > w.cost[c]) continue;
            int cx = c % w.n, cy = c / w.n;
            for (int k = 0; k < Dx.Length; k++)
            {
                int x = cx + Dx[k], y = cy + Dy[k];
                if (x < 0 || y < 0 || x >= w.n || y >= w.n) continue;
                int o = y * w.n + x;
                if (w.h[o] < WayFinder.Lowest || !Steps(w, cx, cy, Dx[k], Dy[k])) continue;
                float len = Mathf.Sqrt(Dx[k] * Dx[k] + Dy[k] * Dy[k]) * w.step;
                float g = Mathf.Abs(w.h[o] - w.h[c]) / len;
                float next = f + len * (1f + TrailClimbCost * g) * (onWay[o] ? TrailOnWays : 1f);
                if (next >= w.cost[o]) continue;
                w.cost[o] = next;
                w.came[o] = c;
                open.Push(o, next);
            }
        }
        return w;
    }

    bool Steps(Walks w, int cx, int cy, int dx, int dy)
    {
        int parts = dx != 0 && dy != 0 ? 2 : 1;
        var a = w.At(cy * w.n + cx);
        var d = new Vector2(dx, dy) * (w.step / parts);
        float run = d.magnitude, was = w.h[cy * w.n + cx];
        for (int s = 1; s <= parts; s++)
        {
            float h = s == parts ? w.h[(cy + dy) * w.n + cx + dx] : Height(a + d * s);
            if (h < WayFinder.Lowest || Mathf.Abs(h - was) / run > HillPath.Walkable) return false;
            was = h;
        }
        return true;
    }

    GrowthTrail Trail()
    {
        var landings = Landings();
        if (landings.Count == 0) return new GrowthTrail();
        var w = Walked(landings);
        var reached = new List<int>();
        for (int c = 0; c < w.h.Length; c++)
            if (w.came[c] >= 0) reached.Add(c);
        reached.Sort((a, b) => w.h[b].CompareTo(w.h[a]));
        var tried = new List<Vector2>();
        int view = -1;
        bool[] seen = null;
        foreach (int c in reached)
        {
            if (tried.Count >= ViewLooks) break;
            var p = w.At(c);
            if (tried.Exists(x => (x - p).sqrMagnitude < ViewApart * ViewApart)) continue;
            tried.Add(p);
            var looks = new bool[SeaBearings];
            if (SeaInSight(new Vector3(p.x, w.h[c] + Eye, p.y), false, looks) < LeastSeaBearings) continue;
            view = c;
            seen = looks;
            break;
        }
        var tr = new GrowthTrail { tried = tried.Count };
        if (view < 0)
        {
            tr.landing = tr.view = landings[0];
            tr.eye = new Vector3(tr.view.x, Height(tr.view) + Eye, tr.view.y);
            return tr;
        }
        var path = new List<Vector2>();
        for (int c = view; c >= 0; c = w.came[c]) path.Add(w.At(c));
        path.Reverse();
        tr.landing = path[0];
        tr.view = path[path.Count - 1];
        tr.eye = new Vector3(tr.view.x, w.h[view] + Eye, tr.view.y);
        foreach (var p in Straightened(path)) tr.points.Add(new Vector3(p.x, Height(p), p.y));
        for (int k = 1; k < tr.points.Count; k++) tr.length += new Vector2(tr.points[k].x - tr.points[k - 1].x, tr.points[k].z - tr.points[k - 1].z).magnitude;
        Walk(tr);
        trail = tr;
        tr.seaBearings = SeaInSight(tr.eye, true, null);
        if (tr.seaBearings < LeastSeaBearings && canopyTall > 0f)
        {
            Lane(tr, seen);
            tr.seaBearings = SeaInSight(tr.eye, true, null);
        }
        return tr;
    }

    List<Vector2> Straightened(List<Vector2> path)
    {
        var kept = new List<Vector2> { path[0] };
        int at = 0;
        while (at < path.Count - 1)
        {
            int next = at + 1;
            for (int k = at + 2; k < path.Count && (path[k] - path[at]).magnitude <= StraightMost; k++)
                if (Straight(path[at], path[k])) next = k;
            kept.Add(path[next]);
            at = next;
        }
        return kept;
    }

    bool Straight(Vector2 a, Vector2 b)
    {
        int n = Mathf.Max(1, Mathf.CeilToInt((b - a).magnitude / WalkEvery));
        float run = (b - a).magnitude / n, was = Height(a);
        for (int s = 1; s <= n; s++)
        {
            var q = Vector2.Lerp(a, b, s / (float)n);
            float h = Height(q);
            if (h < WayFinder.Lowest || Mathf.Abs(h - was) / run > HillPath.Walkable) return false;
            var g = GroundAt(q);
            if (g == IslandGround.River || g == IslandGround.Lake) return false;
            was = h;
        }
        return true;
    }

    public static bool Walkable(GrowthTrail t) => t.points.Count > 1 && t.steepest <= HillPath.Walkable + 0.01f && t.lowest >= WayFinder.Lowest - 0.01f;

    void Walk(GrowthTrail trail)
    {
        for (int k = 1; k < trail.points.Count; k++)
        {
            var a = new Vector2(trail.points[k - 1].x, trail.points[k - 1].z);
            var b = new Vector2(trail.points[k].x, trail.points[k].z);
            int n = Mathf.Max(1, Mathf.CeilToInt((b - a).magnitude / WalkEvery));
            var was = a;
            float h0 = Height(a), e0 = shape.Height(a);
            for (int s = 1; s <= n; s++)
            {
                var q = Vector2.Lerp(a, b, s / (float)n);
                float run = (q - was).magnitude;
                float h = Height(q), e = shape.Height(q);
                trail.lowest = Mathf.Min(trail.lowest, h);
                if (run > 1e-3f)
                {
                    float steep = Mathf.Abs(h - h0) / run;
                    if (steep > trail.steepest)
                    {
                        trail.steepest = steep;
                        trail.steepestAt = q;
                    }
                    trail.steepestExact = Mathf.Max(trail.steepestExact, Mathf.Abs(e - e0) / run);
                }
                was = q;
                h0 = h;
                e0 = e;
            }
        }
    }

    void Lane(GrowthTrail t, bool[] seen)
    {
        int bestRun = 0, bestStart = 0;
        for (int s = 0; s < SeaBearings; s++)
        {
            if (!seen[s] || seen[(s + SeaBearings - 1) % SeaBearings]) continue;
            int run = 0;
            while (run < SeaBearings && seen[(s + run) % SeaBearings]) run++;
            if (run > bestRun)
            {
                bestRun = run;
                bestStart = s;
            }
        }
        if (bestRun == 0 && seen[0]) bestRun = SeaBearings;
        float per = Mathf.PI * 2f / SeaBearings;
        laneBearing = (bestStart + (bestRun - 1) * 0.5f) * per;
        laneHalf = Mathf.Clamp(bestRun * per * 0.5f + per * 0.5f, LaneLeast * Mathf.Deg2Rad, LaneMost * Mathf.Deg2Rad);
        var way = new Vector2(Mathf.Sin(laneBearing), Mathf.Cos(laneBearing));
        laneLength = reach;
        for (float d = 4f; d < reach * 2.9f; d += 4f)
        {
            var q = t.view + way * d;
            if (Mathf.Abs(q.x) >= reach || Mathf.Abs(q.y) >= reach || Height(q) < 0f)
            {
                laneLength = d;
                break;
            }
        }
        laneEye = t.eye.y;
        laneFrom = t.view;
        lane = true;
    }

    bool InLane(Vector2 p, out float d)
    {
        d = 0f;
        if (!lane) return false;
        var off = p - laneFrom;
        d = off.magnitude;
        if (d < 1e-3f || d > laneLength) return false;
        float a = Mathf.Atan2(off.x, off.y);
        float diff = Mathf.Abs(Mathf.Repeat(a - laneBearing + Mathf.PI, Mathf.PI * 2f) - Mathf.PI);
        return diff <= laneHalf;
    }

    bool BlocksTheLane(Vector2 p, float top)
    {
        if (!InLane(p, out float d)) return false;
        return top > laneEye - laneEye * d / laneLength - LaneUnder;
    }

    float Cover(Vector2 p)
    {
        if (canopyTall <= 0f || InLane(p, out _)) return 0f;
        var at = Read(p);
        return WoodedAt(p, at.g, at.slope, at.rock) ? canopyTall : 0f;
    }

    public int SeaInSight(Vector3 eye, bool trees, bool[] seenOn)
    {
        int seen = 0;
        var from = new Vector2(eye.x, eye.z);
        float step = Mathf.Max(4f, reach / 200f);
        for (int b = 0; b < SeaBearings; b++)
        {
            float a = b * Mathf.PI * 2f / SeaBearings;
            var way = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
            float most = float.MinValue, seaFrom = -1f;
            for (float d = step; d < reach * 2.9f; d += step)
            {
                var q = from + way * d;
                float h = Mathf.Abs(q.x) < reach && Mathf.Abs(q.y) < reach ? Height(q) : -10f;
                if (h < 0f)
                {
                    if (seaFrom < 0f) seaFrom = d;
                    if ((0f - eye.y) / d > most)
                    {
                        seen++;
                        if (seenOn != null) seenOn[b] = true;
                        break;
                    }
                    if (d - seaFrom > SeaLooksPast) break;
                    continue;
                }
                float top = h + (trees && d > ViewClearing ? Cover(q) : 0f);
                most = Mathf.Max(most, (top - eye.y) / d);
            }
        }
        return seen;
    }
}
