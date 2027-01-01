using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// The island maker's islands handed to the islands' plan (K02): installed as IslandPlan.Source, it lays a world's islands out once a seed (the seascapes, D33; the great sites and the five cities, D29), makes each island the first time it is asked for (from as far as it can be seen its own shape on FarPoints points a side, for the far view alone, #1672: IslandPlan.own; then shaped, its sites planned and its ground worked, D28 to D30, D34; a great city's island shaped and its city planned with its coarse shape, within MakeWithin, and the two kept until it is let go, so its skyline is drawn from far off, F46) and gives it as an IslandPlan whose ground is the made island's own (MadeGround: worked out once, on the ground mesh's own grid, in tiles as they are first asked for, and read between its points as the mesh is drawn), wrapped east to west with the world. Home, the wreck cay and the forest island stay the plan's own. Safe to ask from any thread.
public sealed partial class MadeGround : IMadeGround, IStoneWears, IDarkFromAfar, IBareRock, ILeftByWater, IStreamsSeen, IValleyLines, IStonyBeach
{
    public bool StonyBeach => shape.recipe.biome.stonyBeach && !SkinShows;

    public IReadOnlyList<List<Vector3>> ValleyLines => shape.Old?.streams ?? (IReadOnlyList<List<Vector3>>)System.Array.Empty<List<Vector3>>();

    public StreamsFromAfar Streams { get; set; }

    static readonly IReadOnlyList<Vector3> NoStones = new List<Vector3>();

    public bool Left => shape.Left != null;

    public IReadOnlyList<Vector3> StonesLeft => shape.Left?.stones ?? NoStones;

    public DirtAt Lies(Vector2 local) => shape.Left.At(local);

    public float OpenMud(Vector2 local) => shape.Left.Mud(local);

    public float KeptBare(Vector2 local) => Mathf.Max(shape.Left.Bare(local), Mathf.Clamp01(shape.Left.Wet(local) * 3f));

    public bool InWater(Vector2 local) => shape.Left.Wet(local) > WaterLeft.InIt;

    public IReadOnlyList<Vector3> Channels => shape.Left?.channels ?? NoStones;

    public Vector2 Open(Vector2 local) => shape.Left.Open(local, UnderAt(local, out _));

    public void OpenLooks(out Color gravel, out Color mud, out Color water) => (gravel, mud, water) = (WaterLeft.ShingleOf(Look(MadeLook.Cliff), false), WaterLeft.SiltOf(Look(MadeLook.Road)), Look(MadeLook.River).linear);

    public Color LeftOver(Vector2 local, MadeLook look, Color drawn, ref float sand, out Vector2 lies) => shape.Left.Painted(local, look, drawn, Look(MadeLook.Cliff), Look(MadeLook.Road), ref sand, out lies);

    public const int Tile = 32, TileBytes = Tile * Tile * (5 * 4 + 2);

    public readonly IslandShape shape;
    public readonly float reach, cell;
    readonly TileMade[] tiles;
    readonly int wide;
    int tilesMade;

    internal sealed class TileMade
    {
        public float[] heights, corals, rocks, inlands, sands;
        public byte[] grounds;
    }

    static readonly float[] none = new float[Tile * Tile];

    internal static float[] Kept(float[] all) => System.Array.TrueForAll(all, f => f == 0f) ? none : all;

    float[] seaHeights = none, seaSands = none;
    byte[] seaGrounds;

    static float[] OneIfAlike(float[] all, ref float[] one)
    {
        if (all[0] == 0f || !System.Array.TrueForAll(all, f => f == all[0])) return all;
        var known = one;
        return known[0] == all[0] ? known : one = all;
    }

    static byte[] OneIfAlike(byte[] all, ref byte[] one)
    {
        const int Half = Tile * Tile;
        for (int k = 0; k < Half; k++)
            if (all[k] != all[0] || all[Half + k] != all[Half]) return all;
        var known = one;
        return known != null && known[0] == all[0] && known[Half] == all[Half] ? known : one = all;
    }

    public MadeGround(IslandShape shape, float half, float cell)
    {
        this.shape = shape;
        reach = half;
        this.cell = cell;
        wide = (Mathf.CeilToInt(2f * half / cell) + 2) / Tile + 2;
        tiles = new TileMade[wide * wide];
    }

    int PointsAcross => Mathf.CeilToInt(2f * reach / cell) + 2;

    static int TilesFor(int points) => (points + Tile - 1) / Tile;

    internal int TilesWarmed => TilesFor(PointsAcross);

    public void Warm() => Warm(PointsAcross);

    public void Warm(int points)
    {
        int tiles = TilesFor(points);
        GridRows.Each(tiles * tiles, k => TileAt(k % tiles, k / tiles));
    }

    public int TilesMade => System.Threading.Volatile.Read(ref tilesMade);

    public bool Bare(MadeLook look) => look == MadeLook.Cliff && (SeaFace.Is(shape.recipe) || SleepingBody.Is(shape.recipe));

    public float Peak => Mathf.Max(shape.recipe.peak, 1f);

    public const float DarkFrom = 0.6f, DarkRagged = 0.35f, DarkPatch = 70f, DarkSoft = 0.12f;

    public Color Darkened(Vector2 local, Color look)
    {
        var biome = shape.recipe.biome;
        if (biome.dark == null) return look;
        float h = Shape(local, out _, out _, out _);
        if (h < DarkFrom) return look;
        float ragged = shape.Noise(local / DarkPatch) * 0.5f + 0.5f;
        float foot = 1f - IslandShape.Edge(1f - DarkRagged, 1f + DarkRagged, h / biome.darkTo + (ragged - 0.5f) * 2f * DarkRagged);
        float patch = IslandShape.Edge(1f - biome.darkShare - DarkSoft, 1f - biome.darkShare + DarkSoft, ragged);
        return Color.Lerp(look, MadeLooks.Toned(biome.dark.colour), Mathf.Max(foot, patch));
    }

    public const float HillsideReach = 6f, HillsideFrom = 0.28f, HillsideWhole = 0.62f, HillsideNarrows = 0.5f, HillsideWear = 0.2f, BendMoves = 0.4f;

    public float Hillside(Vector2 p)
    {
        float most = 0f;
        for (int k = 0; k < 4; k++)
        {
            float turn = k * Mathf.PI * 0.25f;
            var side = new Vector2(Mathf.Cos(turn), Mathf.Sin(turn)) * HillsideReach;
            most = Mathf.Max(most, Mathf.Abs(shape.Height(p + side) - shape.Height(p - side)) / (2f * HillsideReach));
        }
        return most;
    }

    IReadOnlyList<WornPath> worn;
    int wornOf;

    public IReadOnlyList<WornPath> WornPaths(int seed)
    {
        lock (stones)
        {
            if (worn != null && wornOf == seed) return worn;
            wornOf = seed;
            return worn = PathsWorn(seed);
        }
    }

    void Hillsides(WornPath path)
    {
        for (int k = 0; k < path.line.Count; k++)
        {
            float on = PlantFields.Step(HillsideFrom, HillsideWhole, Hillside(path.line[k]));
            path.halfWide[k] *= Mathf.Lerp(1f, HillsideNarrows, on);
            path.wearAt.Add(Mathf.Lerp(path.wear, HillsideWear, on));
        }
    }

    List<WornPath> PathsWorn(int seed)
    {
        var paths = new List<WornPath>();
        int n = 0;
        foreach (var w in shape.ways)
        {
            n++;
            if ((w.kind != WayKind.Path && w.kind != WayKind.Track) || w.points.Count < 2) continue;
            var line = new List<Vector2>();
            foreach (var p in w.points) line.Add(new Vector2(p.x, p.z));
            var middle = line[line.Count / 2];
            var under = UnderAt(middle, out float sand);
            var ground = sand > 0.5f ? PathGround.Sand : under == MadeLook.High || under == MadeLook.Cliff ? PathGround.Rock : PathGround.Lawn;
            var path = WornPath.Along(IslandPlantsHanded.Rounded(line, BendMoves), Mathf.Min(w.halfWidth, PathNear.MostHalfWide), w.kind == WayKind.Path ? 0.85f : 0.55f, ground, seed * 131 + n);
            path.steps = !IslandWorld.Current.PathSteps;
            Hillsides(path);
            paths.Add(path);
        }
        return paths;
    }

    public Color? trodden;

    public Color Look(MadeLook look) => look == MadeLook.Beach && SkinShows ? SleepingBody.Waterline : look == MadeLook.Road && trodden.HasValue ? trodden.Value : look == MadeLook.River && Streams != null ? StreamsFromAfar.Brook : shape.recipe.biome.Look(GroundOf(look)).colour;

    public System.Func<MadeLook, Vector2, Color, Color> covers;

    public Color Look(MadeLook look, Vector2 local) => covers == null || Bare(look) ? Worked(look, local) : covers(look, local, Worked(look, local));

    bool SkinShows => shape.lived != null && SleepingBody.Is(shape.recipe);

    Color Worked(MadeLook look, Vector2 local) => SkinShows && (look is MadeLook.Beach or MadeLook.Cliff or MadeLook.Low or MadeLook.Mid or MadeLook.High) ? SleepingBody.Skin(shape.recipe, local, look == MadeLook.Beach) : look == MadeLook.Field && LivedCrops.At(shape, local, out var crop) ? crop : look == MadeLook.Cliff && SleepingBody.Is(shape.recipe) ? SleepingBody.Painted(shape.recipe, local) : look == MadeLook.Cliff && SeaFace.Is(shape.recipe) ? SeaFace.Painted(shape.recipe, local, shape.Height(local)) : shape.hinterland != null && shape.hinterland.Looks(shape, GroundOf(look), local, out var c) ? c : Look(look);

    public Color LookAt(Vector2 local) => shape.GroundAt(local) is var g && g == IslandGround.Field && LivedCrops.At(shape, local, out var crop) ? crop : SkinShows && (g is IslandGround.Beach or IslandGround.Cliff or IslandGround.Low or IslandGround.Mid or IslandGround.High) ? SleepingBody.Skin(shape.recipe, local, g == IslandGround.Beach) : g == IslandGround.Cliff && SleepingBody.Is(shape.recipe) ? SleepingBody.Painted(shape.recipe, local) : g == IslandGround.Cliff && SeaFace.Is(shape.recipe) ? SeaFace.Painted(shape.recipe, local, shape.Height(local)) : shape.recipe.biome.Look(g).colour;

    public Color Stone(IslandRocks.Kind kind)
    {
        lock (stones)
        {
            if (stones.TryGetValue(kind, out var known)) return known;
            var rock = RockOf(Natures.Of(shape.recipe.biome.id), kind);
            var c = rock == null ? Look(MadeLook.Cliff) : rock.kind is Boulders or Slabs or Scree ? Weathered(rock.colour) : rock.colour;
            stones[kind] = c;
            return c;
        }
    }

    public StoneWear Wears(IslandRocks.Kind kind) => RockOf(Natures.Of(shape.recipe.biome.id), kind)?.shape switch
    {
        StoneShape.Flat or StoneShape.Flaky => StoneWear.Flat,
        StoneShape.Angular or StoneShape.Jagged or StoneShape.Columnar or StoneShape.Crystalline => StoneWear.Angular,
        StoneShape.Porous => StoneWear.Crumbly,
        _ => StoneWear.Round,
    };

    readonly Dictionary<IslandRocks.Kind, Color> stones = new();

    const StonePlace Beach = StonePlace.Beach, River = StonePlace.River, CliffPlace = StonePlace.Cliff, High = StonePlace.High, Low = StonePlace.Low, Anywhere = StonePlace.Everywhere;
    const StoneKind Shingle = StoneKind.Shingle, Pebbles = StoneKind.Pebbles, Boulders = StoneKind.Boulders, Slabs = StoneKind.Slabs, Columns = StoneKind.Columns, Scree = StoneKind.Scree, Crust = StoneKind.Crust, Crystals = StoneKind.Crystals, Glass = StoneKind.Glass, Bone = StoneKind.Bone, Ice = StoneKind.Ice;

    public const float WeatheredShare = 0.8f, WeatheredLight = 0.17f;
    static readonly Color OldCrust = new(0.5f, 0.465f, 0.41f);

    public static Color Weathered(Color stone)
    {
        var l = stone.linear;
        float light = 0.2126f * l.r + 0.7152f * l.g + 0.0722f * l.b;
        var c = Color.Lerp(l, OldCrust.linear, WeatheredShare * Mathf.Clamp01(1f - light / WeatheredLight)).gamma;
        c.a = stone.a;
        return c;
    }

    public static Stone RockOf(Nature nature, IslandRocks.Kind kind) => kind switch
    {
        IslandRocks.Kind.Outcrop => nature.StoneLike(true, new[] { High, Anywhere, Low, CliffPlace }, new[] { Slabs, Boulders, Columns, Crystals, Ice, Glass, Bone }),
        IslandRocks.Kind.Boulder => nature.StoneLike(false, new[] { Anywhere, High, Low, CliffPlace }, new[] { Boulders, Bone, Slabs, Columns, Glass, Crystals, Ice }),
        IslandRocks.Kind.Scree => nature.StoneLike(false, new[] { Low, High, CliffPlace, Anywhere, River, Beach }, new[] { Scree, Shingle, Pebbles, Glass, Crust, Boulders, Slabs, Bone }),
        IslandRocks.Kind.Stone => nature.StoneLike(false, new[] { Beach, River, Anywhere, Low, High, CliffPlace }, new[] { Shingle, Pebbles, Crust, Boulders, Bone, Scree, Slabs, Glass }),
        IslandRocks.Kind.Column => nature.StoneLike(false, new[] { CliffPlace, High, Anywhere, Low }, new[] { Columns, Slabs, Crystals, Ice, Boulders, Glass, Bone }),
        _ => nature.StoneLike(false, new[] { CliffPlace, High, Anywhere, Low }, new[] { Slabs, Columns, Boulders, Crystals, Ice, Glass, Bone }),
    };

    public MadeLook GroundAt(Vector2 local)
    {
        if (!PointAt(local, out var tile, out int at)) return LookOf(shape.GroundAt(local));
        return LookOf((IslandGround)tile.grounds[at]);
    }

    public MadeLook UnderAt(Vector2 local, out float sand)
    {
        if (!PointAt(local, out var tile, out int at))
        {
            var g = shape.GroundAt(local, cell);
            float h = shape.Height(local);
            var under = shape.Under(local, h, 0f, shape.BeachAt(local), g, out sand);
            return LookOf(under);
        }
        sand = tile.sands[at];
        return LookOf((IslandGround)tile.grounds[Tile * Tile + at]);
    }

    public Vector3 WayAt(Vector2 local)
    {
        var best = Vector3.zero;
        float edge = float.MaxValue;
        foreach (var w in shape.ways)
        {
            if (w.kind == WayKind.Bridge || !w.Near(local)) continue;
            if (!w.NearestWithin(local, w.halfWidth + Way.WidestBank, out float d, out _, out var at)) continue;
            if (d > w.halfWidth + WayDrawnWithin * cell || d - w.halfWidth >= edge) continue;
            edge = d - w.halfWidth;
            best = new Vector3(at.x - local.x, at.y - local.y, w.halfWidth);
        }
        return best;
    }

    public const float WayDrawnWithin = 2f, BankToe = 3f, SteepToe = 4f, OutOfTheSea = 0.2f, CliffDrawnFrom = 1.4f;

    public static float FaceSlope(float[] heights, int c, int wide, float cell)
    {
        float gx = Lesser(heights[c + 1] - heights[c], heights[c] - heights[c - 1]);
        float gz = Lesser(heights[c + wide] - heights[c], heights[c] - heights[c - wide]);
        return Mathf.Sqrt(gx * gx + gz * gz) / cell;
    }

    static float Lesser(float a, float b) => a * b <= 0f ? 0f : Mathf.Abs(a) < Mathf.Abs(b) ? a : b;

    public static bool BesideLand(float[] heights, int c, int wide)
    {
        for (int dy = -1; dy <= 1; dy++)
            for (int dx = -1; dx <= 1; dx++)
            {
                int n = c + dy * wide + dx;
                if ((dx != 0 || dy != 0) && heights[n] >= 0f) return true;
            }
        return false;
    }

    bool RisesBeside(Vector2 p)
    {
        for (int y = -1; y <= 1; y++)
            for (int x = -1; x <= 1; x++)
                if (Finely(p + new Vector2(x, y) * (cell * 0.5f)) > OutOfTheSea) return true;
        return false;
    }

    bool PointAt(Vector2 local, out TileMade tile, out int at)
    {
        float fx = (local.x + reach) / cell, fy = (local.y + reach) / cell;
        int i = Mathf.RoundToInt(fx), j = Mathf.RoundToInt(fy);
        tile = null;
        at = 0;
        if (i < 0 || j < 0 || Mathf.Abs(local.x) >= reach || Mathf.Abs(local.y) >= reach) return false;
        int ti = i / Tile, tj = j / Tile;
        tile = TileAt(ti, tj);
        at = (j - tj * Tile) * Tile + (i - ti * Tile);
        return true;
    }

    public static MadeLook LookOf(IslandGround g)
    {
        switch (g)
        {
            case IslandGround.Beach: return MadeLook.Beach;
            case IslandGround.Low: return MadeLook.Low;
            case IslandGround.Mid: return MadeLook.Mid;
            case IslandGround.High: return MadeLook.High;
            case IslandGround.Cliff: return MadeLook.Cliff;
            case IslandGround.Road: return MadeLook.Road;
            case IslandGround.Lake: return MadeLook.Lake;
            case IslandGround.River: return MadeLook.River;
            case IslandGround.Field: return MadeLook.Field;
            default: return MadeLook.Sea;
        }
    }

    public static IslandGround GroundOf(MadeLook look)
    {
        switch (look)
        {
            case MadeLook.Beach: return IslandGround.Beach;
            case MadeLook.Low: return IslandGround.Low;
            case MadeLook.Mid: return IslandGround.Mid;
            case MadeLook.High: return IslandGround.High;
            case MadeLook.Cliff: return IslandGround.Cliff;
            case MadeLook.Road: return IslandGround.Road;
            case MadeLook.Lake: return IslandGround.Lake;
            case MadeLook.River: return IslandGround.River;
            case MadeLook.Field: return IslandGround.Field;
            default: return IslandGround.Deep;
        }
    }

    public float Exactly(Vector2 local, out float coral, out float rock, out float ashore)
    {
        float h = shape.Height(local, out float inland, out _);
        ashore = inland;
        coral = inland < 0f ? shape.ReefAt(local, inland) : 0f;
        float beach = shape.BeachAt(local);
        rock = inland > -10f ? shape.CliffAt(local, beach) * (1f - IslandShape.Edge(20f, 60f, inland)) : 0f;
        return h;
    }

    public float Shape(Vector2 local, out float coral, out float rock, out float ashore)
    {
        if (Mathf.Abs(local.x) >= reach || Mathf.Abs(local.y) >= reach) return Exactly(local, out coral, out rock, out ashore);
        float fx = (local.x + reach) / cell, fy = (local.y + reach) / cell;
        int i = (int)fx, j = (int)fy;
        float u = fx - i, v = fy - j;
        int how = How(i, j);
        var ta = TileAt(i, j, out int ka);
        var tb = TileAt(i + 1, j, out int kb);
        var tc = TileAt(i, j + 1, out int kc);
        var td = TileAt(i + 1, j + 1, out int kd);
        coral = IslandPlan.Between(ta.corals[ka], tb.corals[kb], tc.corals[kc], td.corals[kd], u, v);
        rock = IslandPlan.Between(ta.rocks[ka], tb.rocks[kb], tc.rocks[kc], td.rocks[kd], u, v);
        ashore = IslandPlan.Between(ta.inlands[ka], tb.inlands[kb], tc.inlands[kc], td.inlands[kd], u, v);
        float wide = IslandPlan.Between(ta.heights[ka], tb.heights[kb], tc.heights[kc], td.heights[kd], u, v);
        if (how == Metres) return ByTheMetre(i, j, u, v, ta.heights[ka], tb.heights[kb], tc.heights[kc], td.heights[kd]);
        float into = how == Halves ? FineShare(i, j, u, v) : 0f;
        return into > 0f ? Mathf.Lerp(wide, Finely(local), into) : wide;
    }

    TileMade TileAt(int i, int j, out int at)
    {
        int ti = i / Tile, tj = j / Tile;
        at = (j - tj * Tile) * Tile + (i - ti * Tile);
        return TileAt(ti, tj);
    }

    internal TileMade Put(int ti, int tj, TileMade made)
    {
        (made.heights, made.sands, made.grounds) = (OneIfAlike(made.heights, ref seaHeights), OneIfAlike(made.sands, ref seaSands), OneIfAlike(made.grounds, ref seaGrounds));
        if (System.Threading.Interlocked.CompareExchange(ref tiles[tj * wide + ti], made, null) is { } raced) return raced;
        System.Threading.Interlocked.Increment(ref tilesMade);
        return made;
    }

    internal TileMade TileAt(int ti, int tj)
    {
        if (System.Threading.Volatile.Read(ref tiles[tj * wide + ti]) is { } known) return known;
        const int Wide = Tile + 2;
        var heights = new float[Wide * Wide];
        var made = new TileMade { heights = new float[Tile * Tile], corals = new float[Tile * Tile], rocks = new float[Tile * Tile], inlands = new float[Tile * Tile] };
        var lakes = new bool[Tile * Tile];
        var beaches = new float[Tile * Tile];
        for (int y = -1; y <= Tile; y++)
            for (int x = -1; x <= Tile; x++)
            {
                var p = new Vector2((ti * Tile + x) * cell - reach, (tj * Tile + y) * cell - reach);
                bool inside = x >= 0 && y >= 0 && x < Tile && y < Tile;
                if (!inside)
                {
                    heights[(y + 1) * Wide + x + 1] = Node(p, shape.Height(p));
                    continue;
                }
                int k = y * Tile + x;
                float h = shape.Height(p, out float inland, out lakes[y * Tile + x]);
                h = Node(p, h);
                heights[(y + 1) * Wide + x + 1] = h;
                made.heights[k] = h;
                made.inlands[k] = inland;
                made.corals[k] = inland < 0f ? shape.ReefAt(p, inland) : 0f;
                bool rocky = inland > -10f && inland < 60f;
                if (!rocky && !IslandShape.BeachIsRead(h, inland)) continue;
                bool grownWins = shape.GrownWins(p);
                float beach = beaches[y * Tile + x] = shape.BeachAt(p, grownWins);
                if (rocky) made.rocks[k] = shape.CliffAt(p, beach, grownWins) * (1f - IslandShape.Edge(20f, 60f, inland));
            }
        var kinds = new byte[Tile * Tile * 2];
        var sand = new float[Tile * Tile];
        for (int y = 0; y < Tile; y++)
            for (int x = 0; x < Tile; x++)
            {
                var p = new Vector2((ti * Tile + x) * cell - reach, (tj * Tile + y) * cell - reach);
                int c = (y + 1) * Wide + x + 1;
                float h = heights[c], inland = made.inlands[y * Tile + x];
                IslandGround g;
                if (h < 0f && inland <= 0f && h > -SteepToe && shape.banks.Count > 0 && BesideLand(heights, c, Wide) && (h > -BankToe || RisesBeside(p))) g = IslandGround.Beach;
                else if (h < 0f && inland <= 0f) g = shape.ReefAt(p, inland) > 0.5f ? IslandGround.Reef : h > -4f ? IslandGround.Shallows : IslandGround.Deep;
                else if (lakes[y * Tile + x]) g = IslandGround.Lake;
                else
                {
                    float gx = heights[c + 1] - heights[c - 1], gz = heights[c + Wide] - heights[c - Wide];
                    g = shape.LandAt(p, h, Mathf.Sqrt(gx * gx + gz * gz) / (2f * cell), beaches[y * Tile + x]);
                    bool faced = SeaFace.Is(shape.recipe) && SeaFace.Bare(shape.recipe, p, inland, h);
                    if (faced && g != IslandGround.Road) g = IslandGround.Cliff;
                    else if (g == IslandGround.Cliff && shape.Worked)
                    {
                        float bare = shape.UnworkedSlope(p, cell);
                        if (bare <= shape.CliffFrom) g = shape.LandAt(p, h, bare, beaches[y * Tile + x]);
                    }
                }
                kinds[y * Tile + x] = (byte)g;
                float gu = heights[c + 1] - heights[c - 1], gv = heights[c + Wide] - heights[c - Wide];
                var drawn = g;
                if (g == IslandGround.Cliff && !(SeaFace.Is(shape.recipe) && SeaFace.Bare(shape.recipe, p, inland, h)))
                {
                    float face = FaceSlope(heights, c, Wide, cell);
                    if (face <= CliffDrawnFrom) drawn = shape.LandAt(p, h, Mathf.Min(face, shape.CliffFrom), beaches[y * Tile + x]);
                }
                kinds[Tile * Tile + y * Tile + x] = (byte)shape.Under(p, h, Mathf.Sqrt(gu * gu + gv * gv) / (2f * cell), beaches[y * Tile + x], drawn, out sand[y * Tile + x]);
            }
        (made.corals, made.rocks, made.sands, made.grounds) = (Kept(made.corals), Kept(made.rocks), Kept(sand), kinds);
        return Put(ti, tj, made);
    }
}

public sealed class MadeIslands : IIslandSource, IRunOffSource
{
    public bool rivered = RiverSwitch.OnIn(CommandLine.Given), brooked = GravelStreams.On;

    public RunOffGround RunOff(IslandPlan plan) => RunOffAnswered.For(plan);

    sealed class Laid
    {
        public readonly Dictionary<Vector2Int, List<PlacedIsland>> bySquare = new();
        public WorldSites sites;
        public int seed;
        public readonly Dictionary<int, IslandPlan> made = new();
        public readonly Dictionary<int, IslandSites> plans = new();
        public readonly Dictionary<int, (IslandShape shape, IslandSites sites)> settled = new();
        public readonly Dictionary<int, (IslandShape shape, IslandSites sites)> justSettled = new();
        public readonly Dictionary<int, IslandPlan> outlines = new();
        public readonly System.Collections.Concurrent.ConcurrentDictionary<int, IslandPlan> outlinesAhead = new();
        public readonly Dictionary<int, IslandPlan> coarse = new();
        public readonly Dictionary<int, PlacedIsland> placed = new();
        public readonly Dictionary<int, LitHomes> lit = new();
    }

    public const int Workers = 1, Helpers = 1;
    public const float StandsWithin = 3200f, MakeWithin = 12000f, WholeWithin = 5000f, WholeLetGoPast = 6500f, LetGoPast = 15000f, SeenWithin = 25000f, SeenLetGoTimes = 1.2f, LookAgainEvery = 0.5f, HeldFor = 0.05f;
    public const int CoarsePoints = 160, FarPoints = 96;

    readonly Dictionary<int, Laid> worlds = new();
    enum Step
    {
        FromAfar,
        Coarse,
        Whole,
    }

    readonly List<(Laid w, PlacedIsland p, Step step)> waiting = new();
    int working, helping, madeCount, coarseCount, farCount, letGo;
    bool background;

    public bool Warms { get; set; }

    public static System.Action<int> Making;

    public static System.Action<MadeIslands, int, PlacedIsland, IslandPlan, IslandShape> Planted;

    public static System.Func<IslandPlan, CityPlan, IslandShape, System.Func<Vector2, float, bool>, List<WalkedColumns.Solid>> TownStands;

    static void Stands(IslandPlan plan, CityPlan city, IslandShape shape) => plan.town = wanted => TownStands?.Invoke(plan, city, shape, wanted);

    public static System.Func<double> Clock = () => 0.0;

    readonly Dictionary<(int, int), (double asked, double coarseFrom, double coarseTo, double wholeFrom, double wholeTo)> took = new();

    void Took(int seed, int key, int part)
    {
        double now = Clock();
        lock (took)
        {
            took.TryGetValue((seed, key), out var t);
            if (part == 0) t = (now, 0.0, 0.0, 0.0, 0.0);
            else if (part == 1) t.coarseFrom = now;
            else if (part == 2) t.coarseTo = now;
            else if (part == 3) t.wholeFrom = now;
            else t.wholeTo = now;
            took[(seed, key)] = t;
        }
    }

    public const int JobsKept = 400;
    readonly List<(int seed, int key, bool whole, double from, double to, float off)> jobs = new();

    public string JobsSaid(double since, double until)
    {
        var said = new System.Text.StringBuilder();
        int n = 0;
        double busy = 0.0;
        lock (jobs)
            foreach (var j in jobs)
            {
                if (j.to < since || j.from > until) continue;
                n++;
                busy += j.to - j.from;
                if (j.to - j.from >= 0.2) said.AppendFormat(System.Globalization.CultureInfo.InvariantCulture, " seed {5} {0} {1} {2:0.0} to {3:0.0} s, {4:0} m off;", j.key, j.whole ? "whole" : "coarse", j.from - since, j.to - since, j.off, j.seed);
            }
        return string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0} jobs on the island maker's worker, {1:0.0} s of work (those of 0.2 s or more:{2})", n, busy, said);
    }

    readonly Dictionary<(int, int), List<(string stage, double seconds)>> stages = new();

    public List<(string stage, double seconds)> StagesOf(int seed, int key)
    {
        lock (took) return stages.TryGetValue((seed, key), out var of) ? new List<(string, double)>(of) : new List<(string, double)>();
    }

    sealed class Staged
    {
        public readonly List<(string stage, double seconds)> all = new();
        double from = Clock();

        public void Done(string stage)
        {
            double now = Clock();
            all.Add((stage, now - from));
            from = now;
        }
    }

    readonly HashSet<(int, int)> kept = new();

    public string TookSaid(int seed, int key, double since)
    {
        lock (took)
        {
            if (!took.TryGetValue((seed, key), out var t)) return "no making of it seen";
            string made = stages.TryGetValue((seed, key), out var of) ? $" ({(kept.Contains((seed, key)) ? "read from the island cache" : "made")}: {string.Join(", ", of.FindAll(s => s.seconds >= 0.05).ConvertAll(s => string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0} {1:0.0} s", s.stage, s.seconds)))})" : "";
            string At(double s) => s > 0.0 ? (s - since).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) : "-";
            return made + string.Format(System.Globalization.CultureInfo.InvariantCulture, "asked at {0} s, its coarse shape {1} to {2} s ({3:0.0} s), whole {4} to {5} s ({6:0.0} s)", At(t.asked), At(t.coarseFrom), At(t.coarseTo), t.coarseTo - t.coarseFrom, At(t.wholeFrom), At(t.wholeTo), t.wholeTo - t.wholeFrom);
        }
    }

    public int Made => System.Threading.Volatile.Read(ref madeCount);

    public int LetGo => System.Threading.Volatile.Read(ref letGo);

    public int Coarsened => System.Threading.Volatile.Read(ref coarseCount);

    public int Held
    {
        get
        {
            int n = 0;
            lock (worlds)
                foreach (var w in worlds.Values)
                    lock (w) n += w.made.Count + w.coarse.Count;
            return n;
        }
    }

    public void LetGoFarFrom(Vector2 focus)
    {
        List<Laid> all;
        lock (worlds) all = new List<Laid>(worlds.Values);
        bool any = false;
        foreach (var w in all)
            lock (w)
            {
                List<int> far = null, whole = null;
                foreach (var pair in w.placed)
                {
                    bool kept;
                    lock (held) kept = held.Contains((w.seed, pair.Key));
                    if (kept) continue;
                    float off = World.Distance(pair.Value.centre, focus) - pair.Value.recipe.Reach;
                    if (off > LetGoPast && (off > SeenFrom(pair.Value) * SeenLetGoTimes || w.made.ContainsKey(pair.Key) || w.coarse.ContainsKey(pair.Key))) (far ??= new List<int>()).Add(pair.Key);
                    else if (off > WholeLetGoPast && w.made.ContainsKey(pair.Key) && w.coarse.ContainsKey(pair.Key)) (whole ??= new List<int>()).Add(pair.Key);
                }
                if (whole != null)
                    foreach (int key in whole)
                    {
                        w.made.Remove(key);
                        w.plans.Remove(key);
                        lock (waiting) waiting.Add((w, w.placed[key], Step.Whole));
                        any = true;
                    }
                if (far == null) continue;
                foreach (int key in far)
                {
                    var p = w.placed[key];
                    w.made.Remove(key);
                    w.plans.Remove(key);
                    w.coarse.Remove(key);
                    w.settled.Remove(key);
                    w.justSettled.Remove(key);
                    lock (waiting) waiting.RemoveAll(x => x.w == w && x.p.key == key);
                    bool seen = World.Distance(p.centre, focus) - p.recipe.Reach <= SeenFrom(p) * SeenLetGoTimes && w.outlines.TryGetValue(key, out _);
                    bool own = seen && w.outlines[key].own != null;
                    if (!own) w.placed.Remove(key);
                    if (!seen && w.outlines.Remove(key, out var gone)) w.outlinesAhead[key] = gone.own == null ? gone : gone.WithOwnShape(null);
                    else lock (waiting) waiting.Add((w, p, own ? Step.Coarse : Step.FromAfar));
                    System.Threading.Interlocked.Increment(ref letGo);
                    any = true;
                }
            }
        if (any) world.Changed();
    }

    public static float SeenFrom(PlacedIsland p) => IslandPlan.SeenFromAfar?.Invoke(IslandPlan.FocusHeight, p.recipe.peak) ?? SeenWithin;

    static float Within(PlacedIsland p, Step step) => step == Step.Whole ? WholeWithin : step == Step.Coarse ? MakeWithin : Mathf.Max(MakeWithin, SeenFrom(p));

    public int Waiting
    {
        get
        {
            lock (waiting) return waiting.Count + working + helping;
        }
    }

    public int Busy(Vector2 focus)
    {
        lock (waiting)
        {
            int n = working > 0 && world.Making > 0 ? 1 : 0;
            foreach (var x in waiting)
                if (World.Distance(x.p.centre, focus) - x.p.recipe.Reach < Within(x.p, x.step)) n++;
            return n;
        }
    }

    public string Holding()
    {
        int whole = 0, coarse = 0, own = 0, outlines = 0, placed = 0, sites = 0, tiles = 0, waits;
        lock (worlds)
            foreach (var w in worlds.Values)
                lock (w)
                {
                    whole += w.made.Count;
                    coarse += w.coarse.Count;
                    outlines += w.outlines.Count;
                    placed += w.placed.Count;
                    sites += w.plans.Count;
                    foreach (var p in w.made.Values) tiles += HomesLand.Under(p.made) is { } g ? g.TilesMade : 0;
                    foreach (var p in w.coarse.Values) tiles += p.made is MadeGround g ? g.TilesMade : 0;
                    foreach (var p in w.outlines.Values)
                    {
                        if (p.own == null) continue;
                        own++;
                        tiles += p.own.made is MadeGround g ? g.TilesMade : 0;
                    }
                }
        lock (waiting) waits = waiting.Count;
        return $"whole {whole}, coarse {coarse}, outlines {outlines} ({own} with their own shape from afar), placed {placed}, sites {sites}, ground tiles {tiles} ({tiles * MadeGround.TileBytes / 1048576.0:0.0} MB), waiting {waits}";
    }

    public static System.Action<System.Exception> SaysFailed;

    System.Exception failed;

    public System.Exception Failed
    {
        get => failed;
        private set
        {
            failed = value;
            SaysFailed?.Invoke(value);
        }
    }

    readonly IslandWorld world;

    MadeIslands(IslandWorld world) => this.world = world;

    public IslandWorld InWorld => world;

    public static MadeIslands Use(bool background = false) => Use(IslandWorld.Current, background);

    public static MadeIslands Use(IslandWorld into, bool background = false)
    {
        var source = new MadeIslands(into) { background = background, Warms = background };
        into.Source = source;
        return source;
    }

    public static void Stop() => Stop(IslandWorld.Current);

    public static void Stop(IslandWorld from)
    {
        if (from.Source is MadeIslands made)
            lock (made.waiting) made.waiting.Clear();
        from.Source = null;
    }

    Laid Of(int worldSeed)
    {
        lock (worlds)
        {
            if (worlds.TryGetValue(worldSeed, out var w)) return w;
            w = new Laid { seed = worldSeed };
            var handMade = world.HandMade(worldSeed);
            var placed = IslandLayout.All(worldSeed, handMade);
            foreach (var p in placed)
            {
                var at = new Vector2Int(p.i, p.j);
                if (!w.bySquare.TryGetValue(at, out var list)) w.bySquare[at] = list = new List<PlacedIsland>();
                list.Add(p);
            }
            w.sites = WorldSites.Make(worldSeed, placed);
            w.sites.LayWays(world.KeptAtSea(worldSeed));
            if (HomesLand.On) IslandHomes.Handed(worldSeed, placed, w.sites);
            worlds[worldSeed] = w;
            if (background) OutlinesAhead(w, placed);
            return w;
        }
    }

    const int OutlinesAtATime = 8;

    void OutlinesAhead(Laid w, IReadOnlyList<PlacedIsland> placed)
    {
        var from = IslandPlan.Focus;
        var nearest = new List<PlacedIsland>(placed);
        nearest.Sort((a, b) => World.Distance(a.centre, from).CompareTo(World.Distance(b.centre, from)));
        int next = 0;
        void Some()
        {
            for (int k = 0; k < OutlinesAtATime && next < nearest.Count; k++, next++)
            {
                var p = nearest[next];
                bool known;
                lock (w) known = w.outlines.ContainsKey(p.key) || w.made.ContainsKey(p.key);
                if (!known) w.outlinesAhead[p.key] = Outline(p);
            }
            if (next >= nearest.Count) OutlinesMade = true;
            else if (ReferenceEquals(world.Source, this)) LowWork.OutOfSight(Some);
        }
        LowWork.OutOfSight(Some);
    }

    public bool OutlinesMade { get; private set; }

    static IslandPlan OutlineOf(Laid w, PlacedIsland p) => w.outlinesAhead.TryRemove(p.key, out var made) ? made : Outline(p);

    [System.ThreadStatic] static int outlinesHere;

    public static int OutlinesOnThisThread => outlinesHere;

    public int Only { get; set; } = -1;

    public PlacedIsland CityOf(int worldSeed, string theme)
    {
        var w = Of(worldSeed);
        foreach (int key in w.sites.cityKeys)
        {
            if (w.sites.ThemeOf(key).id != theme) continue;
            foreach (var list in w.bySquare.Values)
                foreach (var p in list)
                    if (p.key == key) return p;
        }
        return null;
    }

    readonly HashSet<(int, int)> held = new(), preparing = new();

    public void Prepare(int worldSeed, Vector2 at, float within)
    {
        LowWork.Run(() =>
        {
            try
            {
                CityNameNear(worldSeed, at, within, out int key);
                var w = Of(worldSeed);
                PlacedIsland p = null;
                foreach (var list in w.bySquare.Values)
                    foreach (var q in list)
                        if (q.key == key) p = q;
                if (p == null) return;
                lock (w)
                {
                    if (w.made.ContainsKey(key)) return;
                    lock (held)
                    {
                        held.Add((worldSeed, key));
                        preparing.Add((worldSeed, key));
                    }
                }
                double from = Clock();
                Took(worldSeed, key, 3);
                world.MakingBegins();
                try { Make(w, p); }
                finally
                {
                    world.MakingEnds();
                    lock (held) preparing.Remove((worldSeed, key));
                }
                Took(worldSeed, key, 4);
                Prepared = (worldSeed, key);
                lock (jobs) jobs.Add((worldSeed, key, true, from, Clock(), float.NaN));
                world.Changed();
            }
            catch (System.Exception e) { Failed = e; }
        });
    }

    public (int seed, int key) Prepared { get; private set; } = (0, -1);

    public string CityNameNear(int worldSeed, Vector2 at, float within, out int key)
    {
        var w = Of(worldSeed);
        string best = null;
        float nearest = within * within;
        key = -1;
        foreach (int k in w.sites.cityKeys)
        {
            var c = w.sites.CentreOf(k);
            float d = (new Vector2(World.Near(c.x, at.x), c.y) - at).sqrMagnitude;
            if (d >= nearest) continue;
            nearest = d;
            best = w.sites.NameOf(k);
            key = k;
        }
        return best;
    }

    public PlacedIsland CityAt(int worldSeed, Vector2 centre, out string theme)
    {
        var w = Of(worldSeed);
        theme = null;
        foreach (int key in w.sites.cityKeys)
        {
            var at = w.sites.CentreOf(key);
            if ((new Vector2(World.Near(at.x, centre.x), at.y) - centre).sqrMagnitude > 1f) continue;
            foreach (var list in w.bySquare.Values)
                foreach (var p in list)
                    if (p.key == key)
                    {
                        theme = w.sites.ThemeOf(key).id;
                        return p;
                    }
        }
        return null;
    }

    public IslandPlan WholeOf(int worldSeed, int key)
    {
        var w = Of(worldSeed);
        lock (w) return w.made.TryGetValue(key, out var plan) ? plan : null;
    }

    public IslandSites SitesOf(int worldSeed, int key)
    {
        var w = Of(worldSeed);
        lock (w) return w.plans.TryGetValue(key, out var s) ? s : null;
    }

    public IslandSites SitesOn(int worldSeed, IMadeGround ground)
    {
        var w = Of(worldSeed);
        lock (w)
            foreach (var (key, plan) in w.made)
                if (plan.made == ground) return w.plans.TryGetValue(key, out var s) ? s : null;
        return null;
    }

    public CityPlan CityPlanOf(int worldSeed, int key, out IslandShape shape)
    {
        var w = Of(worldSeed);
        shape = null;
        lock (w)
        {
            if (!w.settled.TryGetValue(key, out var s)) return null;
            shape = s.shape;
            return s.sites?.city;
        }
    }

    public void TradersNear(int worldSeed, Vector2 at, float within, double time, List<TraderPlace> into) => Of(worldSeed).sites.TradersNear(at, within, time, into);

    public List<PlacedIsland> PlacedIn(int worldSeed)
    {
        var all = new List<PlacedIsland>();
        foreach (var square in Of(worldSeed).bySquare.Values) all.AddRange(square);
        return all;
    }

    public SiteGrant GrantOf(int worldSeed, PlacedIsland p) => Of(worldSeed).sites.GrantOf(p);

    public (IslandShape shape, IslandSites sites) SettledOf(int worldSeed, PlacedIsland p) => Settle(Of(worldSeed), p, out _);

    public Vector2 CentreOf(int worldSeed, int key) => Of(worldSeed).sites.CentreOf(key);

    public void In(int worldSeed, int i, int j, List<IslandPlan> into)
    {
        long round = World.Rounds(i, 0.0, IslandRecipe.Square, World.SquaresAround);
        int baseI = (int)(i - round * World.SquaresAround);
        var w = Of(worldSeed);
        if (!w.bySquare.TryGetValue(new Vector2Int(baseI, j), out var list)) return;
        foreach (var p in list)
            if (Only < 0 || p.key == Only) into.Add(Plan(w, p).Moved(round * World.Around));
        HelpTheNear();
    }

    IslandPlan Plan(Laid w, PlacedIsland p)
    {
        lock (w)
        {
            if (w.made.TryGetValue(p.key, out var known)) return known;
            if (background)
            {
                bool waits;
                lock (held) waits = preparing.Contains((w.seed, p.key));
                if (waits) return w.outlines.TryGetValue(p.key, out var shown) ? shown : w.outlines[p.key] = OutlineOf(w, p);
                if (w.coarse.TryGetValue(p.key, out var rough)) return rough;
                if (!w.outlines.TryGetValue(p.key, out var outline))
                {
                    w.outlines[p.key] = outline = OutlineOf(w, p);
                    Took(w.seed, p.key, 0);
                    Ask(w, p);
                }
                return outline;
            }
        }
        return Make(w, p);
    }

    public static IslandPlan Outline(PlacedIsland p)
    {
        outlinesHere++;
        var r = p.recipe;
        float peak = OutlinePeak(r);
        return new IslandPlan
        {
            kind = r.form == Landform.Shelf ? IslandKind.Cay : IslandKind.High,
            seed = r.seed,
            centre = p.centre,
            half = Mathf.Ceil(r.Reach / 8f) * 8f,
            radius = r.radius,
            stretch = r.stretch,
            turn = r.turn,
            rough = r.rough,
            peak = peak,
            hills = OutlineHills(r, peak),
            ridge = r.turn,
            deep = r.deep,
            reefAt = r.reef == ReefKind.None ? 0f : r.radius + r.reefOut,
            reefWidth = r.reefWidth,
            lagoon = r.lagoon,
            palms = 0f,
            rocks = 0,
            smoke = SmokeOf(p, LandPeople.None),
            birdsWheel = r.biome.birdsWheel,
            outline = true,
        };
    }

    public static float OutlinePeak(IslandRecipe r)
    {
        var shape = new IslandShape(r.Young());
        float highest = 0f, reach = r.Reach;
        for (int j = 0; j < OutlineSamples; j++)
            for (int i = 0; i < OutlineSamples; i++)
            {
                var at = new Vector2((i + 0.5f) / OutlineSamples * 2f - 1f, (j + 0.5f) / OutlineSamples * 2f - 1f) * reach;
                highest = Mathf.Max(highest, shape.Height(at));
            }
        return Mathf.Min(highest, r.peak);
    }

    public const float Midday = 12f;

    public static IslandSmoke SmokeOf(PlacedIsland p, LandPeople people, Vector3[] lamps = null, IslandSite village = null)
    {
        var signs = new List<LandSign>();
        LandSigns.Of(p, people, p.recipe.biome.smokes, Midday, 0f, 0f, signs);
        foreach (var s in signs)
            if (s.kind == LandSignKind.Smoke)
                return people == LandPeople.Village && village != null && !p.recipe.biome.smokes
                    ? new IslandSmoke(village.at, village.height + SmokeOrder.FireTips, s.top, s.wide, LandSigns.StormHides, false, lamps, true)
                    : new IslandSmoke(s.at - p.centre, s.foot, s.top, s.wide, LandSigns.StormHides, p.recipe.biome.smokes, lamps);
        return default;
    }

    static LandPeople PeopleOf(Laid w, PlacedIsland p, IslandSites sites)
    {
        if (w.sites.GrantOf(p) == SiteGrant.City) return LandPeople.City;
        return VillageOf(sites) != null ? LandPeople.Village : LandPeople.None;
    }

    static IslandSite VillageOf(IslandSites sites) => sites?.sites.Find(s => s.type.kind == SiteKind.Settlement);

    IslandSmoke SmokeAsked(Laid w, PlacedIsland p, (IslandShape shape, IslandSites sites) ends)
    {
        if (!SmokesAsked) return SmokeOf(p, LandPeople.None);
        bool city = w.sites.GrantOf(p) == SiteGrant.City;
        if (city) return SmokeOf(p, LandPeople.City);
        var (shape, sites) = ends;
        return SmokeOf(p, PeopleOf(w, p, sites), Lit(w, p, shape, sites)?.lamps, VillageOf(sites));
    }

    static LitHomes Lit(Laid w, PlacedIsland p, IslandShape shape, IslandSites sites)
    {
        lock (w.lit)
            if (w.lit.TryGetValue(p.key, out var known)) return known;
        var made = HomesLand.On ? LitHomes.Of(w.seed, p, w.sites, shape, sites) : null;
        lock (w.lit) return w.lit[p.key] = made;
    }

    LitHomes HomesOf(Laid w, PlacedIsland o)
    {
        if (!HomesLand.On || w.sites.GrantOf(o) == SiteGrant.City) return null;
        lock (w.lit)
            if (w.lit.TryGetValue(o.key, out var known)) return known;
        var (shape, sites) = Settle(w, o, out _);
        return Lit(w, o, shape, sites);
    }

    static float PalmsOf(IslandRecipe r) => r.biome.id == "palms" ? 1f : 0f;

    public static int OutlineHills(IslandRecipe r, float peak) => peak < OutlineLowest ? 0 : Mathf.Clamp(1 + Mathf.FloorToInt(r.radius / OutlineHillApart), 1, OutlineMostHills);

    public const float OutlineLowest = 5f, OutlineHillApart = 250f;
    public const int OutlineMostHills = 4, OutlineSamples = 32;

    void Ask(Laid w, PlacedIsland p)
    {
        lock (waiting)
        {
            waiting.Add((w, p, Step.FromAfar));
        }
        Sets();
    }

    void Sets()
    {
        lock (waiting)
        {
            if (waiting.Count == 0 || working >= Workers) return;
            working++;
        }
        LowWork.OutOfSight(Work);
    }

    void HelpTheNear()
    {
        if (!background || LowWork.InTheDark) return;
        lock (waiting)
        {
            if (!busy || helping >= Helpers || NextBy(StandsWithin) < 0) return;
            helping++;
        }
        LowWork.First(() =>
        {
            while (Taken(StandsWithin, out var next)) Do(next);
        });
    }

    readonly HashSet<(int, int)> ahead = new();

    public int CitiesAhead { get; private set; }

    public bool SettledAhead()
    {
        if (IslandsKept.Folder == null || LowWork.InTheDark || world.Unmade < float.MaxValue) return false;
        List<Laid> laid;
        lock (worlds) laid = new List<Laid>(worlds.Values);
        foreach (var w in laid)
        {
            if (!world.InFocus(w.seed) || NearestCityAhead(w) is not { } city) continue;
            ahead.Add((w.seed, city.key));
            var (grant, order, land) = (w.sites.GrantOf(city), w.sites.OrderOf(city), KeptLandOf(w.seed, city));
            if (IslandsKept.Has(w.seed, city.key, city.recipe, grant, order, land)) return true;
            lock (waiting) busy = true;
            try { Settle(w, city, out _); }
            catch (System.Exception e) { Failed = e; }
            finally { lock (waiting) busy = false; }
            CitiesAhead++;
            return true;
        }
        return false;
    }

    PlacedIsland NearestCityAhead(Laid w)
    {
        PlacedIsland best = null;
        foreach (var list in w.bySquare.Values)
            foreach (var p in list)
                if (w.sites.cityKeys.Contains(p.key) && !ahead.Contains((w.seed, p.key)) && (best == null || OffOf(p) < OffOf(best))) best = p;
        return best;
    }

    bool Taken(float within, out (Laid w, PlacedIsland p, Step step) next)
    {
        lock (waiting)
        {
            int at = LowWork.Threads.Ended ? -1 : NextBy(within);
            if (at < 0)
            {
                helping--;
                next = default;
                return false;
            }
            next = Take(at);
            return true;
        }
    }

    readonly List<PlacedIsland> doing = new();

    float RankOf(PlacedIsland p) => WhoComesFirst.Rank(World.Offset(world.Focus, p.centre), p.recipe.Reach, world.Going);

    float OffOf(PlacedIsland p) => World.Distance(p.centre, world.Focus) - p.recipe.Reach;

    int NextBy(float within)
    {
        int best = -1;
        float first = float.MaxValue;
        if (!IslandWorld.ForTwo)
        {
            first = world.Unmade;
            foreach (var p in doing) first = Mathf.Min(first, RankOf(p));
        }
        for (int k = 0; k < waiting.Count; k++)
        {
            var (w, p, step) = waiting[k];
            if (!world.InFocus(w.seed) || OffOf(p) >= Mathf.Min(within, Within(p, step))) continue;
            float rank = RankOf(p);
            if (rank < first) (first, best) = (rank, k);
        }
        return best;
    }

    (Laid w, PlacedIsland p, Step step) Take(int at)
    {
        var next = waiting[at];
        if (next.step == Step.FromAfar && OffOf(next.p) < MakeWithin) next.step = Step.Coarse;
        waiting.RemoveAt(at);
        doing.Add(next.p);
        return next;
    }

    bool busy;

    void Work()
    {
        while (true)
        {
            LetGoFarFrom(world.Focus);
            (Laid w, PlacedIsland p, Step step) next;
            lock (waiting)
            {
                if (waiting.Count == 0 || LowWork.Threads.Ended)
                {
                    working--;
                    return;
                }
                int at = NextBy(float.MaxValue);
                next = at < 0 ? default : Take(at);
                busy = at >= 0;
            }
            if (next.w == null)
            {
                if (IslandWorld.ForTwo && SettledAhead()) continue;
                Task.Delay((int)((world.Unmade < float.MaxValue ? HeldFor : LookAgainEvery) * 1000f)).ContinueWith(_ => LowWork.OutOfSight(Work), TaskScheduler.Default);
                return;
            }
            Do(next);
        }
    }

    void Do((Laid w, PlacedIsland p, Step step) next)
    {
        if (OffOf(next.p) < StandsWithin) LowWork.First(() => TakenOn(next)).Wait();
        else TakenOn(next);
    }

    void TakenOn((Laid w, PlacedIsland p, Step step) next)
    {
        world.MakingBegins();
        try
        {
            double from = Clock();
            bool whole = next.step == Step.Whole;
            if (next.step == Step.FromAfar) FromAfar(next.w, next.p);
            else
            {
                Took(next.w.seed, next.p.key, whole ? 3 : 1);
                if (whole) Make(next.w, next.p);
                else Coarse(next.w, next.p);
                Took(next.w.seed, next.p.key, whole ? 4 : 2);
            }
            lock (jobs)
            {
                if (jobs.Count >= JobsKept) jobs.RemoveAt(0);
                jobs.Add((next.w.seed, next.p.key, whole, from, Clock(), OffOf(next.p)));
            }
        }
        catch (System.Exception e) { Failed = e; }
        finally
        {
            world.MakingEnds();
            lock (waiting) doing.Remove(next.p);
        }
    }

    public static IslandPlan CoarseOf(PlacedIsland p, IslandShape shape)
    {
        var plan = Outline(p);
        plan.outline = false;
        plan.coarse = true;
        plan.peak = p.recipe.peak;
        plan.palms = PalmsOf(p.recipe);
        var ground = new MadeGround(shape, plan.half, plan.half * 2f / (CoarsePoints - 1));
        ground.Warm();
        plan.made = ground;
        return plan;
    }

    public static IslandPlan OwnFarOf(PlacedIsland p, IslandShape shape, int points = FarPoints)
    {
        var plan = Outline(p);
        plan.outline = false;
        plan.coarse = true;
        plan.farPoints = points;
        plan.peak = p.recipe.peak;
        plan.palms = PalmsOf(p.recipe);
        var ground = new MadeGround(shape, plan.half, plan.half * 2f / (points - 1));
        ground.Warm(points);
        plan.made = ground;
        return plan;
    }

    static void Wooded(Laid w, PlacedIsland p, IslandPlan plan, IslandSites sites, PlantedIsland before = null)
    {
        if (plan.made is MadeGround ground && w.sites.GrantOf(p) != SiteGrant.City) IslandPlantsHanded.FillFromAfar(plan, ground.shape, w.seed, ground, sites, before);
    }

    (IslandShape shape, IslandSites sites) AsItEnds(Laid w, PlacedIsland p) => SmokesAsked && w.sites.GrantOf(p) != SiteGrant.City ? Settle(w, p, out _) : default;

    static bool SmokesAsked => IslandPlan.AsksWhoSmokes;

    void FromAfar(Laid w, PlacedIsland p)
    {
        Making?.Invoke(p.key);
        var ends = AsItEnds(w, p);
        var own = OwnFarOf(p, ends.shape ?? IslandMaker.Fitted(p.recipe, out _));
        Wooded(w, p, own, ends.sites);
        if ((rivered || brooked) && !w.sites.cityKeys.Contains(p.key)) IslandRivers.Seen(own);
        own.smoke = SmokeAsked(w, p, ends);
        lock (w)
        {
            if (w.coarse.ContainsKey(p.key) || w.made.ContainsKey(p.key) || !w.outlines.TryGetValue(p.key, out var outline)) return;
            w.outlines[p.key] = outline.WithOwnShape(own);
            w.placed[p.key] = p;
        }
        lock (waiting) waiting.Add((w, p, Step.Coarse));
        System.Threading.Interlocked.Increment(ref farCount);
        world.Changed();
    }

    public IslandPlan StandsAhead(int worldSeed, int key)
    {
        var w = Of(worldSeed);
        if (w.sites.cityKeys.Contains(key) || PlacedIn(worldSeed).Find(q => q.key == key) is not { } p) return null;
        lock (held) held.Add((worldSeed, key));
        lock (w)
        {
            if (w.made.TryGetValue(key, out var whole)) return whole;
            if (!w.outlines.ContainsKey(key)) w.outlines[key] = OutlineOf(w, p);
        }
        world.MakingBegins();
        try { Coarse(w, p, true); }
        finally { world.MakingEnds(); }
        Sets();
        lock (w) return w.made.TryGetValue(key, out var made) ? made : w.coarse.TryGetValue(key, out var coarse) ? coarse : null;
    }

    public void ArrivedAt(int worldSeed, int key)
    {
        lock (held) held.Remove((worldSeed, key));
    }

    void Coarse(Laid w, PlacedIsland p, bool ahead = false)
    {
        bool near = ahead || OffOf(p) < WholeWithin;
        Making?.Invoke(p.key);
        var city = w.sites.cityKeys.Contains(p.key) ? Settle(w, p, out _) : default;
        IslandPlan seen;
        lock (w) w.outlines.TryGetValue(p.key, out seen);
        var ends = seen?.own == null || near ? AsItEnds(w, p) : default;
        var plan = CoarseOf(p, city.shape ?? ends.shape ?? (seen?.own?.made as MadeGround)?.shape ?? IslandMaker.Fitted(p.recipe, out _));
        plan.taken = ShipsTaken.Of(city.sites?.city);
        Wooded(w, p, plan, ends.sites, seen?.own?.woodsAfar);
        if (city.shape == null && near) plan.rockAfar = new RockAsked();
        if ((rivered || brooked) && city.sites?.city == null) IslandRivers.Seen(plan);
        plan.smoke = seen?.own != null ? seen.own.smoke : SmokeAsked(w, p, ends);
        if (ends.shape != null && near)
            lock (w) w.justSettled[p.key] = ends;
        lock (w)
        {
            if (w.coarse.ContainsKey(p.key) || w.made.ContainsKey(p.key)) return;
            w.coarse[p.key] = plan;
            if (seen?.own != null) w.outlines[p.key] = seen.WithOwnShape(null);
            w.placed[p.key] = p;
            if (city.shape != null) w.settled[p.key] = city;
        }
        lock (waiting) waiting.Add((w, p, Step.Whole));
        System.Threading.Interlocked.Increment(ref coarseCount);
        world.Changed();
    }

    readonly Dictionary<(int, int), KeptLand> keptLand = new();

    public bool KeepFree(int worldSeed, int key, KeptLand land)
    {
        var w = Of(worldSeed);
        lock (w)
            if (w.made.ContainsKey(key) || w.settled.ContainsKey(key)) return false;
        lock (keptLand) keptLand[(worldSeed, key)] = land;
        return true;
    }

    KeptLand KeptLandOf(int worldSeed, PlacedIsland p)
    {
        lock (keptLand) return keptLand.TryGetValue((worldSeed, p.key), out var land) ? land : WorldSites.NobodyLivesOn(p);
    }

    (IslandShape shape, IslandSites sites) Settle(Laid w, PlacedIsland p, out bool wasKept)
    {
        lock (w)
            if (w.settled.TryGetValue(p.key, out var had) || w.justSettled.TryGetValue(p.key, out had))
            {
                wasKept = false;
                return had;
            }
        return IslandsKept.SettledIn(IslandsKept.Folder, IslandsKept.Fingerprint, w.seed, p.key, p.recipe, w.sites.GrantOf(p), w.sites.OrderOf(p), out wasKept, KeptLandOf(w.seed, p));
    }

    public IslandPlan WholeOf(int worldSeed, PlacedIsland p) => Make(Of(worldSeed), p);

    IslandPlan Make(Laid w, PlacedIsland p)
    {
        Making?.Invoke(p.key);
        var staged = new Staged();
        var (shape, sites) = Settle(w, p, out bool wasKept);
        staged.Done("shape and sites");
        if (wasKept) lock (took) kept.Add((w.seed, p.key));
        lock (w) w.justSettled.Remove(p.key);
        var r = shape.recipe;
        var plan = new IslandPlan
        {
            kind = r.form == Landform.Shelf ? IslandKind.Cay : IslandKind.High,
            seed = r.seed,
            centre = p.centre,
            half = Mathf.Ceil(r.Reach / 8f) * 8f,
            radius = r.radius,
            stretch = r.stretch,
            turn = r.turn,
            rough = r.rough,
            peak = r.peak,
            reefAt = r.reef == ReefKind.None ? 0f : r.radius + r.reefOut,
            reefWidth = r.reefWidth,
            lagoon = r.lagoon,
            palms = PalmsOf(r),
            rocks = 0,
            living = SleepingBody.Is(r),
            smoke = SmokeOf(p, PeopleOf(w, p, sites), SmokesAsked ? Lit(w, p, shape, sites)?.lamps : null, VillageOf(sites)),
            birdsWheel = r.biome.birdsWheel,
        };
        plan.GridPoints(out float step);
        if (sites.city != null)
        {
            var bare = new CityBare(sites.city, plan.half);
            plan.bare = bare.Bare;
            plan.built = bare.built;
            plan.taken = ShipsTaken.Of(sites.city);
        }
        staged.Done("who lives there");
        var ground = new MadeGround(shape, plan.half, step);
        var ledges = sites.city == null ? LedgesSites.SpotOf(this, w.seed, p) : null;
        var land = LandKept.Of(IslandsKept.KeyOf(w.seed, p.key, p.recipe, w.sites.GrantOf(p), w.sites.OrderOf(p), KeptLandOf(w.seed, p)) + (rivered ? " rivered" : "") + (rivered && GreatFallSite.Is(this, w.seed, p) ? " great fall" : "") + (brooked ? " brooked" : "") + (ledges != null ? " ledges" : ""));
        plan.kept = land;
        if (Warms) GroundTilesKept.Warm(ground, land);
        staged.Done("ground");
        plan.made = ground;
        if ((rivered || brooked) && sites.city == null) IslandRivers.Seen(plan);
        plan.streetsByTheMetre = sites.city != null && CityFloors.On;
        if (plan.streetsByTheMetre) Stands(plan, sites.city, shape);
        if (CityFloors.Earthen(sites.city)) plan.cityGround = TroddenGiven.City(sites.city, ground);
        var flowing = brooked && IslandBrooks.Runs(shape) ? LowWork.Run(() => IslandBrooks.FlowOf(ground, plan.GridPoints(out float apart), apart, plan.half)) : null;
        var growth = IslandPlantsHanded.Fill(plan, shape, sites, w.seed, ground, land);
        staged.Done("growth");
        if (HomesLand.On) HomesLand.Of(w.seed, p, w.sites, shape, sites, ground, plan)?.GiveTo(plan);
        staged.Done("homes");
        LedgesSites.Give(plan, ledges);
        if (rivered) IslandRivers.Give(plan, shape, sites, GreatFallSite.Is(this, w.seed, p));
        staged.Done("rivers");
        if (brooked) IslandBrooks.Give(plan, shape, flowing?.Result);
        staged.Done("brooks");
        if (TrailsToViews.On && growth != null)
        {
            ViewTrails.Give(w.seed, p, w.sites, PlacedIn(w.seed), shape, growth, plan, o => HomesOf(w, o), all => LowWork.For(0, all.Count, k => HomesOf(w, all[k])));
            TrailFinds.Give(w.seed, p, w.sites, PlacedIn(w.seed), growth, plan);
        }
        if (plan.planted != null) Planted?.Invoke(this, w.seed, p, plan, shape);
        if (sites.city == null)
            lock (w) plan.rockAfar = w.coarse.TryGetValue(p.key, out var before) && before.rockAfar != null ? before.rockAfar : new RockAsked();
        p.recipe.LetOldGo();
        land.LetGo();
        staged.Done("trails");
        lock (took) stages[(w.seed, p.key)] = staged.all;
        return Kept(w, p, plan, shape, sites);
    }

    IslandPlan Kept(Laid w, PlacedIsland p, IslandPlan plan, IslandShape shape, IslandSites sites)
    {
        lock (w)
        {
            if (w.made.TryGetValue(p.key, out var raced)) return raced;
            w.made[p.key] = plan;
            w.plans[p.key] = sites;
            w.placed[p.key] = p;
            if (w.sites.cityKeys.Contains(p.key)) w.settled[p.key] = (shape, sites);
        }
        System.Threading.Interlocked.Increment(ref madeCount);
        world.Changed();
        return plan;
    }
}
