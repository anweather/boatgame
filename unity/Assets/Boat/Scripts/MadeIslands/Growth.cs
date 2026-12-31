using System.Collections.Generic;
using UnityEngine;

// What grows on a made island and what is laid on it (I09), as plain arithmetic for the island's worker thread: each of its biome's growth names drawn as one of the kinds the forest and the palms are already drawn with (a placeholder when none is its own), the forest as tall as the biome's canopy, shorter on the weather side, high up, on steep ground and by the sea, palms by the shore, scattered lone trees where the biome has no forest, undergrowth, ground plants, shore plants and hedges along the fields, open grass where the biome's ground is green; nothing on cliffs, beaches, ways, rivers, lakes, fields or sites; the ways cut into it listed by tile; and one trail from a landing to the island's best view, the highest place with open sea in sight, kept clear. Laid in square tiles as they are first asked for, each from the world's seed and its place alone, so the same seed makes the same plan in any order.
public enum GrowthRole
{
    Canopy,
    Lone,
    Under,
    Ground,
    Shore,
    Hedge,
    Grass,
}

public sealed class Growth
{
    public string name;
    public GrowthRole role;
    public ForestTrees.Kind kind;
    public bool palm, placeholder;
    public Vector2 height;
}

public static class Growths
{
    const GrowthRole Ca = GrowthRole.Canopy, Lo = GrowthRole.Lone, Un = GrowthRole.Under, Gr = GrowthRole.Ground, Sh = GrowthRole.Shore, He = GrowthRole.Hedge, Gs = GrowthRole.Grass;
    const ForestTrees.Kind Timber = ForestTrees.Kind.Timber, Pine = ForestTrees.Kind.Pine, Spruce = ForestTrees.Kind.Spruce, Aspen = ForestTrees.Kind.Aspen, Resin = ForestTrees.Kind.Resin, Bush = ForestTrees.Kind.Bush, Fern = ForestTrees.Kind.Fern, Sapling = ForestTrees.Kind.Sapling;

    static readonly Dictionary<string, Growth> byName = new();

    static void G(string name, GrowthRole role, ForestTrees.Kind kind, float low, float high, bool placeholder = true, bool palm = false) =>
        byName[name] = new Growth { name = name, role = role, kind = kind, height = new Vector2(low, high), placeholder = placeholder, palm = palm };

    static Growths()
    {
        G("coconut palm", Ca, Timber, 8f, 13f, false, true);
        G("nipa palm", Ca, Timber, 4f, 8f, true, true);
        G("flax", Gr, Fern, 0.8f, 1.6f);
        G("beach vine", Sh, Fern, 0.2f, 0.4f);
        G("oak", Lo, Timber, 12f, 20f, false);
        G("hawthorn hedge", He, Bush, 1.6f, 2.6f, false);
        G("wildflowers", Gs, Fern, 0.2f, 0.5f);
        G("tree fern", Un, Sapling, 3f, 7f);
        G("strangler fig", Ca, Timber, 20f, 30f);
        G("orchid", Gr, Fern, 0.3f, 0.7f);
        G("giant liana", Un, Sapling, 3f, 6f);
        G("thorn tree", Lo, Timber, 4f, 8f);
        G("aloe", Gr, Fern, 0.4f, 1f);
        G("saltbush", Un, Bush, 0.6f, 1.4f, false);
        G("red mangrove", Ca, Timber, 5f, 9f);
        G("pine", Ca, Pine, 14f, 22f, false);
        G("birch", Ca, Aspen, 10f, 16f);
        G("bilberry", Gr, Bush, 0.3f, 0.6f);
        G("heather", Un, Bush, 0.3f, 0.7f);
        G("bog cotton", Gs, Fern, 0.2f, 0.5f);
        G("lichen", Gr, Fern, 0.05f, 0.15f);
        G("fire lily", Gr, Fern, 0.5f, 1f);
        G("sea pink", Gr, Fern, 0.1f, 0.3f);
        G("samphire", Sh, Fern, 0.2f, 0.4f);
        G("giant bamboo", Ca, Aspen, 10f, 16f);
        G("ginger", Gr, Fern, 0.8f, 1.6f);
        G("giant cap", Ca, Resin, 8f, 16f);
        G("lantern gill", Un, Bush, 0.8f, 1.8f);
        G("puffball", Gr, Fern, 0.3f, 0.8f);
        G("glasswort", Sh, Fern, 0.1f, 0.3f);
        G("bull kelp", Sh, Fern, 0.3f, 0.8f);
        G("sea kale", Un, Bush, 0.4f, 0.8f);
        G("glass grass", Gs, Fern, 0.3f, 0.6f);
        G("iron grass", Gs, Fern, 0.3f, 0.6f);
        G("pandanus", Un, Sapling, 3f, 7f);
        G("succulent", Gr, Fern, 0.2f, 0.5f);
        G("crystal lichen", Gr, Fern, 0.05f, 0.2f);
        G("back weed", Gs, Fern, 0.2f, 0.6f);
        G("barnacle forest", Un, Bush, 0.5f, 1.2f);
        G("fire flower", Gr, Fern, 0.4f, 0.9f);
        G("ash pine", Lo, Pine, 8f, 16f);
        G("glow moss", Gs, Fern, 0.05f, 0.2f);
        G("old yew", Ca, Spruce, 8f, 14f);
    }

    public static bool Known(string name) => byName.ContainsKey(name);

    public static Growth Of(string name) => byName.TryGetValue(name, out var g) ? g : new Growth { name = name, role = Gr, kind = Fern, height = new Vector2(0.3f, 0.8f), placeholder = true };

    public static List<Growth> For(Biome b)
    {
        var list = new List<Growth>();
        foreach (var name in b.growth) list.Add(Of(name));
        if (b.canopy > 0f && !list.Exists(x => x.role == Ca)) list.Add(new Growth { name = "forest tree", role = Ca, kind = Timber, height = new Vector2(b.canopy * 0.8f, b.canopy * 1.15f), placeholder = true });
        return list;
    }
}

public struct WayPiece
{
    public Way way;
    public int from, to;
}

public struct GrownPalm
{
    public Vector3 foot;
    public float height, lean, leanTurn, coastal;

    public Vector2 Foot => new Vector2(foot.x, foot.z);
}

public sealed class GrowthTile
{
    public int i, j;
    public Vector2 min, max;
    public readonly List<ForestTrees.Tree> trees = new();
    public readonly List<byte> treeGrowth = new();
    public readonly List<GrownPalm> palms = new();
    public readonly List<byte> palmGrowth = new();
    public readonly List<WayPiece> ways = new();
    public byte[] grass;

    public float GrassAt(Vector2 local)
    {
        int n = IslandGrowth.GrassCells;
        int x = Mathf.FloorToInt((local.x - min.x) / IslandGrowth.GrassCell), y = Mathf.FloorToInt((local.y - min.y) / IslandGrowth.GrassCell);
        if (x < 0 || y < 0 || x >= n || y >= n) return 0f;
        return grass[y * n + x] / 255f;
    }
}

public sealed class GrowthTrail
{
    public readonly List<Vector3> points = new();
    public Vector2 landing, view, steepestAt;
    public Vector2 over { get; set; }
    public Vector3 eye;
    public float length, steepest, steepestExact, lowest = float.MaxValue;
    public int seaBearings, tried;

    public float From(Vector2 p)
    {
        float best = float.MaxValue;
        for (int k = 1; k < points.Count; k++) best = Mathf.Min(best, ForestTrees.FromLine(p, new Vector2(points[k - 1].x, points[k - 1].z), new Vector2(points[k].x, points[k].z)));
        return best;
    }
}

public sealed class IslandGrowth
{
    public const float TileSize = 64f, GrassCell = 4f, UnderCell = 4f, LoneCell = 16f, HedgeEvery = 1.5f, Sink = ForestTrees.Sink, Eye = Views.Eye;
    public const float WayClear = 2f, TrailClear = 2.5f, LandingClear = 18f, ViewClearing = Views.Clearing, SiteClear = 0.9f, MostRock = 0.3f, SteepestTree = Views.SteepestWood, SteepestUnder = 1f, SteepestGrass = 0.7f;
    public const float CanopyFill = 0.85f, LoneFill = 0.1f, ForestUnder = 0.18f, ForestGround = 0.18f, OpenUnder = 0.06f, ScrubUnder = 0.2f, OpenGround = 0.08f, ShoreFill = 0.25f, HedgeFill = 0.5f, UnderClear = ForestTrees.UnderClear;
    public const int GrassCells = (int)(TileSize / GrassCell), SeaBearings = 72, LeastSeaBearings = 6, ViewLooks = 60;
    public const float PalmCoastFrom = 4f, PalmCoastTo = 34f, PalmSink = 0.15f, PalmKeeps = 0.55f;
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
    readonly WindGrown blown;
    readonly int seed;
    bool lane;
    Vector2 laneFrom;
    float laneBearing, laneHalf, laneLength, laneEye;
    readonly Dictionary<long, GrowthTile> made = new();

    IslandGrowth(IslandShape shape, IslandSites sites, int worldSeed, Vector2 weatherFrom, MadeGround ground, Vector2 wind)
    {
        this.shape = shape;
        this.sites = sites;
        this.worldSeed = worldSeed;
        this.ground = ground ?? GroundOf(shape);
        biome = shape.recipe.biome;
        growths = Growths.For(biome);
        if (shape.fields.Count > 0 && !growths.Exists(x => x.role == GrowthRole.Hedge)) growths.Add(new Growth { name = "hedge", role = GrowthRole.Hedge, kind = ForestTrees.Kind.Bush, height = new Vector2(1.2f, 2.2f), placeholder = true });
        this.weatherFrom = weatherFrom.sqrMagnitude > 1e-6f ? weatherFrom.normalized : Vector2.up;
        blown = WindGrown.Over(Height, wind);
        reach = this.ground.reach;
        tiles = Mathf.CeilToInt(reach * 2f / TileSize);
        seed = unchecked(shape.recipe.seed * 31 + worldSeed * 7919);
        int loneKind = growths.FindIndex(x => x.role == GrowthRole.Lone);
        canopyTall = biome.canopy > 0f ? biome.canopy : shape.hinterland != null && shape.hinterland.AreaOf(HinterlandUse.Woods) > 0f && loneKind >= 0 ? growths[loneKind].height.y : 0f;
        canopyCell = Mathf.Clamp(canopyTall * 0.3f, 3.5f, 8f);
        var low = biome.low.colour;
        grassy = growths.Exists(x => x.role == GrowthRole.Grass) || (low.g > low.r && low.g > low.b * 1.15f && low.g > 0.25f);
    }

    public static MadeGround GroundOf(IslandShape shape)
    {
        var plan = new IslandPlan { half = Mathf.Ceil(shape.recipe.Reach / 8f) * 8f };
        plan.GridPoints(out float step);
        return new MadeGround(shape, plan.half, step);
    }

    public static IslandGrowth For(IslandShape shape, IslandSites sites, int worldSeed, Vector2 weatherFrom, MadeGround ground = null, Vector2 wind = default, LandKept land = null)
    {
        var g = new IslandGrowth(shape, sites, worldSeed, weatherFrom, ground, wind);
        land ??= LandKept.None;
        if (land.Read("trail", g.TakeTrail)) return g;
        g.trail = g.Trail();
        land.Keep("trail", g.PutTrail);
        return g;
    }

    void PutTrail(System.IO.BinaryWriter w)
    {
        w.Put(landings.ToArray());
        w.Put(trail.points.ToArray());
        w.Put(new[] { trail.landing, trail.view, trail.steepestAt, laneFrom, trail.over });
        w.Put(new[] { trail.eye });
        w.Put(new[] { trail.length, trail.steepest, trail.steepestExact, trail.lowest, laneBearing, laneHalf, laneLength, laneEye });
        w.Put(new[] { trail.seaBearings, trail.tried, lane ? 1 : 0 });
    }

    void TakeTrail(System.IO.BinaryReader r)
    {
        landings = new List<Vector2>(r.Take<Vector2>());
        var read = new GrowthTrail();
        read.points.AddRange(r.Take<Vector3>());
        var at = r.Take<Vector2>();
        (read.landing, read.view, read.steepestAt, laneFrom, read.over) = (at[0], at[1], at[2], at[3], at[4]);
        read.eye = r.Take<Vector3>()[0];
        var far = r.Take<float>();
        (read.length, read.steepest, read.steepestExact, read.lowest, laneBearing, laneHalf, laneLength, laneEye) = (far[0], far[1], far[2], far[3], far[4], far[5], far[6], far[7]);
        var many = r.Take<int>();
        (read.seaBearings, read.tried, lane) = (many[0], many[1], many[2] == 1);
        trail = read;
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
        var at = new Here { h = ground.Shape(p, out _, out float rock, out float ashore) };
        at.rock = rock;
        at.ashore = ashore;
        float dx = Height(p + new Vector2(2f, 0f)) - Height(p - new Vector2(2f, 0f)), dz = Height(p + new Vector2(0f, 2f)) - Height(p - new Vector2(0f, 2f));
        at.slope = Mathf.Sqrt(dx * dx + dz * dz) / 4f;
        at.g = GroundAt(p);
        if (at.h <= 0f && Land(at.g)) at.g = IslandGround.Shallows;
        return at;
    }

    static bool Land(IslandGround g) => g == IslandGround.Low || g == IslandGround.Mid || g == IslandGround.High;

    public bool Wooded(IslandGround g, float slope, float rock) => biome.canopy > 0f && (g == IslandGround.Low || g == IslandGround.Mid) && slope < Mathf.Max(SteepestTree, shape.CliffFrom) && rock < MostRock;

    bool WoodedAt(Vector2 p, IslandGround g, float slope, float rock)
    {
        var h = shape.hinterland;
        if (h == null) return Wooded(g, slope, rock);
        var use = h.UseNear(p);
        if (use == HinterlandUse.Woods) return canopyTall > 0f && Land(g) && slope < Mathf.Max(SteepestTree, shape.CliffFrom) && rock < MostRock;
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

    bool Barred(List<Clear> clears, Vector2 p, float extra = 0f) => Cleared(clears, p, extra) || shape.kept?.clear != null && shape.kept.clear(p);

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
        if (biome.palmsBelow > 0f && growths[first].palm != growths[second].palm) return growths[first].palm == h < biome.palmsBelow ? first : second;
        bool hard = exposure > 0.35f || h / Mathf.Max(shape.recipe.peak, 1f) > ForestTrees.RidgeFrom;
        return hard || shape.Noise(p / 70f + new Vector2(311f, 77f)) < 0f ? first : second;
    }

    bool CanopyAt(int ci, int cj, List<Clear> clears, out Vector2 p, out int growth, out float height, out Here at)
    {
        growth = -1;
        height = 0f;
        at = null;
        p = new Vector2((ci + 0.15f + 0.7f * R(1, ci, cj)) * canopyCell, (cj + 0.15f + 0.7f * R(2, ci, cj)) * canopyCell);
        if (Mathf.Abs(p.x) >= reach || Mathf.Abs(p.y) >= reach) return false;
        float h = Height(p);
        if (h < 1f || shape.site != null && shape.site.Wet(p) || shape.kept != null && shape.kept.Bare(p)) return false;
        at = Read(p);
        if (!WoodedAt(p, at.g, at.slope, at.rock) || at.ashore < 3f) return false;
        float exposure = Exposure(p, at.h, at.ashore);
        growth = CanopyGrowth(p, at.h, exposure);
        if (growth < 0) return false;
        var kind = growths[growth];
        float fill = CanopyFill * (1f - 0.45f * exposure);
        if (kind.palm) fill *= Mathf.Lerp(1f, 0.5f, IslandShape.Edge(20f, 120f, at.ashore)) * (shape.Noise(p / 45f) > -0.25f ? 1f : 0.3f);
        if (shape.kept != null && shape.kept.treesLeft < 1f && shape.kept.Holds(p)) fill *= shape.kept.treesLeft;
        if (R(3, ci, cj) >= fill) return false;
        if (Barred(clears, p) || InAField(p)) return false;
        float grow = Mathf.Lerp(0.8f, 1.15f, R(4, ci, cj));
        float shore = kind.palm ? 1f : Mathf.Lerp(0.55f, 1f, IslandShape.Edge(0f, 40f, at.ashore));
        height = canopyTall * grow * (1f - 0.4f * exposure) * (1f - 0.25f * IslandShape.Edge(0.4f, 1f, at.slope)) * shore * (shape.clipped?.At(at.h) ?? 1f);
        if (kind.palm) height = Mathf.Clamp(height, kind.height.x, kind.height.y);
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
        var trunks = new List<Vector3>();
        if (canopyTall > 0f)
        {
            int ci0 = Mathf.FloorToInt((t.min.x - UnderClear * 3f) / canopyCell), ci1 = Mathf.FloorToInt((t.max.x + UnderClear * 3f) / canopyCell);
            int cj0 = Mathf.FloorToInt((t.min.y - UnderClear * 3f) / canopyCell), cj1 = Mathf.FloorToInt((t.max.y + UnderClear * 3f) / canopyCell);
            for (int cj = cj0; cj <= cj1; cj++)
                for (int ci = ci0; ci <= ci1; ci++)
                {
                    if (!CanopyAt(ci, cj, clears, out var p, out int growth, out float height, out var at)) continue;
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
                if (!(at.g == IslandGround.Low || at.g == IslandGround.Mid) || at.slope > 0.6f || at.rock > MostRock || Barred(clears, p) || InAField(p) || Open(p)) return;
                var kind = growths[lone];
                float height = Mathf.Lerp(kind.height.x, kind.height.y, R(22, ci, cj)) * (1f - 0.35f * Exposure(p, at.h, at.ashore)) * (shape.clipped?.At(at.h) ?? 1f);
                float girth = height * Mathf.Lerp(0.09f, 0.13f, R(23, ci, cj));
                trunks.Add(new Vector3(p.x, p.y, girth / Mathf.PI * 0.5f));
                AddTree(t, lone, kind.kind, p, at, height, girth, Mathf.Lerp(1f, 6f, R(24, ci, cj)), R(25, ci, cj), R(26, ci, cj));
            });
        int under = growths.FindIndex(x => x.role == GrowthRole.Under), low = growths.FindIndex(x => x.role == GrowthRole.Ground), shoreKind = growths.FindIndex(x => x.role == GrowthRole.Shore);
        bool scrub = biome.canopy <= 0f && !grassy;
        Cells(t, UnderCell, 40, (p, ci, cj) =>
        {
            float roll = R(41, ci, cj);
            if (roll >= 0.45f) return;
            if (shape.kept != null && shape.kept.Bare(p)) return;
            if (shape.kept != null && shape.kept.treesLeft < 1f && shape.kept.Holds(p) && R(49, ci, cj) >= shape.kept.treesLeft) return;
            var at = Read(p);
            if (at.g == IslandGround.Beach)
            {
                if (shoreKind < 0 || at.h < 1f || at.ashore < 3f || roll >= ShoreFill || Barred(clears, p)) return;
                AddLow(t, shoreKind, p, at, ci, cj);
                return;
            }
            if (!Land(at.g) || at.slope > Mathf.Max(SteepestUnder, shape.CliffFrom) || at.rock > MostRock || at.h < 0.9f) return;
            bool wooded = WoodedAt(p, at.g, at.slope, at.rock);
            float underChance = under < 0 ? 0f : wooded ? ForestUnder : scrub ? ScrubUnder : OpenUnder;
            float groundChance = low < 0 ? 0f : wooded ? ForestGround : OpenGround;
            int pick = roll < underChance ? under : roll < underChance + groundChance ? low : -1;
            if (pick < 0) return;
            foreach (var trunk in trunks)
                if ((new Vector2(trunk.x, trunk.y) - p).sqrMagnitude < (UnderClear + trunk.z) * (UnderClear + trunk.z)) return;
            if (Barred(clears, p) || InAField(p) || Tilled(p) || (pick == under && Open(p))) return;
            AddLow(t, pick, p, at, ci, cj);
        });
        Hedges(t, clears);
        Grass(t, clears);
        Blown(t);
        return t;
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

    void Blown(GrowthTile t)
    {
        if (blown == null) return;
        if (shape.clipped != null)
            for (int k = 0; k < t.trees.Count; k++) t.trees[k] = BeforeItWasClipped(t.trees[k]);
        blown.Shape(t.trees);
        for (int k = 0; k < t.palms.Count; k++) t.palms[k] = Blown(t.palms[k]);
    }

    ForestTrees.Tree BeforeItWasClipped(ForestTrees.Tree t)
    {
        if (ForestTrees.Low(t.kind)) return t;
        float share = 1f / shape.clipped.At(Height(t.Local));
        t.height *= share;
        t.girth *= share;
        t.tip = t.foot + (t.tip - t.foot) * share;
        return t;
    }

    GrownPalm Blown(GrownPalm p)
    {
        float number = blown.At(p.Foot);
        if (number <= WindPruned.Unfelt) return p;
        float turn = p.leanTurn * Mathf.Deg2Rad, share = p.lean / Mathf.Max(p.height, 1f), left = Mathf.Lerp(1f, WindPruned.OwnLeanLeft, number);
        p.height *= Mathf.Max(WindPruned.Kept(p.height, number, WindGrown.Own(p.Foot)), PalmKeeps);
        var lean = new Vector2(Mathf.Sin(turn), Mathf.Cos(turn)) * (share * left) - blown.wind.normalized * (Mathf.Tan(WindPruned.MostLean * Mathf.Deg2Rad) * number);
        p.lean = lean.magnitude * p.height;
        p.leanTurn = Mathf.Repeat(Mathf.Atan2(lean.x, lean.y) * Mathf.Rad2Deg, 360f);
        return p;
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
                if (at.g != IslandGround.Field || Barred(clears, p)) continue;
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
                if (!Land(at.g) || at.slope > SteepestGrass || at.rock > MostRock || Barred(clears, p, -1f)) continue;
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

    List<Vector2> landings;

    public List<Vector2> Landings() => landings ??= LandingsFound();

    List<Vector2> LandingsFound()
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
        if (shape.recipe.Years > 0) view = AtTheEdge(w, reached, tried, out seen);
        foreach (int c in reached)
        {
            if (view >= 0) break;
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
        if (shape.recipe.Years > 0) tr.over = OverTheValleys(tr.view, tr.eye.y);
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

    public const float EdgeHigh = 0.84f, EdgeApart = 9f, EdgeStep = 12f, EdgeSees = 420f, EdgeOff = 14f, EdgeDrop = 3.5f, EdgeWorth = 3.5f, SeaWorth = 1f, HeightWorth = 26f;
    public const int EdgeBearings = 24, EdgeLooks = 90, SeaEnough = 24;

    int AtTheEdge(Walks w, List<int> reached, List<Vector2> tried, out bool[] seen)
    {
        seen = null;
        int best = -1;
        float most = 0f, highest = reached.Count > 0 ? w.h[reached[0]] : 0f;
        foreach (int c in reached)
        {
            if (tried.Count >= EdgeLooks || w.h[c] < highest * EdgeHigh) break;
            var p = w.At(c);
            if (tried.Exists(x => (x - p).sqrMagnitude < EdgeApart * EdgeApart)) continue;
            tried.Add(p);
            float good = ValleysSeen(p, w.h[c] + Eye) + HeightWorth * (w.h[c] / highest - EdgeHigh) / (1f - EdgeHigh);
            if (good + SeaWorth * SeaEnough <= most) continue;
            var looks = new bool[SeaBearings];
            int sea = SeaInSight(new Vector3(p.x, w.h[c] + Eye, p.y), false, looks);
            good += SeaWorth * Mathf.Min(sea, SeaEnough);
            if (sea < LeastSeaBearings || good <= most) continue;
            (most, best, seen) = (good, c, looks);
        }
        return best;
    }

    float ValleysSeen(Vector2 from, float eye)
    {
        float worth = 0f;
        for (int k = 0; k < EdgeBearings; k++)
        {
            var way = EdgeWay(k);
            if (eye - Eye - Height(from + way * EdgeOff) > EdgeDrop) worth += EdgeWorth;
            worth += ValleySeen(from, eye, way);
        }
        return worth;
    }

    static Vector2 EdgeWay(int k) => IslandShape.Compass(k * 360f / EdgeBearings);

    float ValleySeen(Vector2 from, float eye, Vector2 way)
    {
        float steepest = float.MinValue, worth = 0f;
        for (float d = EdgeStep; d < EdgeSees; d += EdgeStep)
        {
            float h = Height(from + way * d), up = (h - eye) / d;
            if (up <= steepest) continue;
            steepest = up;
            if (h > 1.5f && h < eye * 0.6f) worth += 0.25f;
        }
        return worth;
    }

    Vector2 OverTheValleys(Vector2 from, float eye)
    {
        var worth = new float[EdgeBearings];
        for (int k = 0; k < EdgeBearings; k++) worth[k] = ValleySeen(from, eye, EdgeWay(k));
        int best = 0;
        float most = -1f;
        for (int k = 0; k < EdgeBearings; k++)
        {
            float round = 0f;
            for (int o = -2; o <= 2; o++) round += worth[(k + o + EdgeBearings) % EdgeBearings];
            if (round > most) (most, best) = (round, k);
        }
        return EdgeWay(best);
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
