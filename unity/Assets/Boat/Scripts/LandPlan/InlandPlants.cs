using System.Collections.Generic;
using UnityEngine;

// The plants inland (B96), as numbers: low bushes (some flowering) and screwpines on stilt roots on the grass just behind the beach, ferns in the lush hollows and under the palms' crowns, denser growth (thickets) in the deepest hollows, and the dry ridges, worn spots and hilltop left open grass. Each piece's kind, place, turn, size and how dense it stands (for the walking pace, Footing) come from the island's ground as drawn, its ground's layers (GroundLayers) and its seed (D2); none in the water, in the village or its way to the dock (but the small ferns and bushes the village tucks at its homes' backs and sides, C149, IslandPlan.VillageGround), on the hill path or round the shrine, by a palm's foot, a rock or a flax stand, on a beach plant, across the line where a swimmer washes up nor where one comes to. Plain arithmetic for the island's worker thread; Islands draws them and keeps each island's stand for Footing.
public static class InlandPlants
{
    public enum Kind { Bush, FloweringBush, Screwpine, Fern, Thicket }

    public const float Cell = 2.5f, UprightFrom = 0.7f, BehindGreen = 0.45f, InlandGreen = 0.85f, BehindRise = 3f, ScrewpineRise = 2.2f, CrestRise = 0.7f;
    public const float FernLush = 0.3f, ThicketLush = 0.6f, ThicketDryAtMost = 0.3f, OpenDry = 0.55f, OpenWorn = 0.25f, TopOpen = 0.78f, UnderCrown = 0.9f;
    public const float Lowest = 0.6f, ClearOfStem = 0.6f, ClearOfBeach = 0.4f, ClearOfRound = 0.4f, PathClear = 0.8f, TopClear = 1.6f, Ground = 0.3f;
    public const int Most = 5000;

    public struct Piece
    {
        public Kind kind;
        public Vector3 at, size;
        public float turn, dense;
        public int shape;

        public Vector2 Local => new Vector2(at.x, at.z);
        public float Reach => 0.5f * Mathf.Max(size.x, size.z);
    }

    public struct Round
    {
        public Vector2 at;
        public float reach;
    }

    public static bool BehindTheBeach(Kind kind) => kind == Kind.Bush || kind == Kind.FloweringBush || kind == Kind.Screwpine;

    public static float DenseOf(Kind kind)
    {
        switch (kind)
        {
            case Kind.Bush: return 0.45f;
            case Kind.FloweringBush: return 0.45f;
            case Kind.Screwpine: return 0.2f;
            case Kind.Fern: return 0.3f;
            default: return 0.85f;
        }
    }

    public static List<Vector2> Footprint(Piece p)
    {
        var at = p.Local;
        var way = new Vector2(Mathf.Sin(p.turn * Mathf.Deg2Rad), Mathf.Cos(p.turn * Mathf.Deg2Rad));
        var across = new Vector2(way.y, -way.x);
        float along = p.size.z * 0.5f, side = p.size.x * 0.5f;
        return new List<Vector2> { at, at + way * along, at - way * along, at + across * side, at - across * side };
    }

    public static float Peak(float[] heights)
    {
        float peak = 0f;
        foreach (float h in heights) peak = Mathf.Max(peak, h);
        return peak;
    }

    public static bool LowIsland(IslandKind kind) => kind == IslandKind.Atoll || kind == IslandKind.Cay;

    public static bool OnTheCrest(IslandPlan plan, float h, float water) => LowIsland(plan.kind) && h >= water + CrestRise;

    public static bool OnTheHilltop(IslandPlan plan, float h, float peak) => plan.kind == IslandKind.High && peak > 0f && h > TopOpen * peak;

    public static bool OnTheHilltop(IslandPlan plan, Vector2 world, float h, float peak) => OnTheHilltop(plan, h, peak) || plan.Grown != null && plan.Grown.OnTodaysHilltop(world, TopOpen);

    public static List<Piece> Build(IslandPlan plan, float[] heights, int n, float step, GroundLayers.Map layers, List<PalmPlan.Standing> palms, List<BeachPlants.Piece> beach, List<Round> clearOf) => Build(IslandWorld.Current.Options, plan, heights, n, step, layers, palms, beach, clearOf);

    public static List<Piece> Build(IslandOptions options, IslandPlan plan, float[] heights, int n, float step, GroundLayers.Map layers, List<PalmPlan.Standing> palms, List<BeachPlants.Piece> beach, List<Round> clearOf)
    {
        var pieces = new List<Piece>();
        if (options.inlandPlantsHidden || (plan.radius <= 0f && plan.kind != IslandKind.Atoll)) return pieces;
        var laid = new Laying(plan, heights, n, step);
        float half = laid.half, peak = Peak(heights);
        float GroundAt(Vector2 l) => laid.Ground(l);
        palms = laid.FromPlan(palms);
        var crowns = new WithinReach<PalmPlan.Standing>();
        if (palms != null)
            foreach (var p in palms) crowns.Add(p.crown, p.crownReach, p);
        var beachNear = BeachBuckets(laid.FromPlan(beach));
        var roundNear = RoundBuckets(Shifted(laid, clearOf), palms);
        var near = new Dictionary<long, List<int>>();
        List<Vector2> spots = null;
        int cells = Mathf.FloorToInt(half * 2f / Cell), most = Laying.Most(plan, Most);
        var all = laid.CellsBetween(cells, Cell, Lowest, float.MaxValue);
        var found = new Piece[all.Count];
        var stands = new bool[all.Count];
        spots = BeachPlants.WashUpSpots(plan, GroundAt);
        GridRows.Each(all.Count, k =>
        {
            int cx = all[k].x, cz = all[k].z, index = all[k].index;
            var local = new Vector2(-half + (cx + 0.5f + (U(plan, index, 1) - 0.5f) * 0.9f) * Cell, -half + (cz + 0.5f + (U(plan, index, 2) - 0.5f) * 0.9f) * Cell);
            float h = GroundAt(local);
            if (h < Lowest) return;
            var normal = laid.Normal(local);
            if (normal.y < UprightFrom) return;
            if (!Choose(laid, local, h, normal.y, peak, layers, crowns, U(plan, index, 3), out var kind)) return;
            var piece = Make(plan, index, kind, local, h);
            if (!Fits(plan, laid.anchor, piece, GroundAt, peak)) return;
            if (!Clear(plan, laid.anchor, piece)) return;
            if (!ClearOf(piece, beachNear, roundNear)) return;
            if (!ClearOfSpots(piece, spots)) return;
            found[k] = piece;
            stands[k] = true;
        });
        for (int k = 0; k < all.Count; k++)
        {
            if (pieces.Count >= most) break;
            if (!stands[k]) continue;
            if (!Apart(pieces, near, found[k])) continue;
            Keep(pieces, near, found[k]);
        }
        if (laid.moved)
            for (int k = 0; k < pieces.Count; k++)
            {
                var p = pieces[k];
                p.at = laid.ToPlan(p.at);
                pieces[k] = p;
            }
        Tucked(plan, pieces, GroundAt);
        return pieces;
    }

    static void Tucked(IslandPlan plan, List<Piece> pieces, System.Func<Vector2, float> ground)
    {
        var village = plan.VillageGround;
        if (village == null) return;
        int k = 0;
        foreach (var (local, size, turn, tuck) in village.plants)
        {
            var kind = tuck switch { 0 => Kind.Fern, 2 => Kind.FloweringBush, 3 => Kind.Screwpine, _ => Kind.Bush };
            float high = kind switch { Kind.Fern => Mathf.Lerp(0.45f, 0.85f, size), Kind.Screwpine => Mathf.Lerp(1.2f, 1.9f, size), _ => Mathf.Lerp(0.5f, 0.9f, size) };
            pieces.Add(new Piece { kind = kind, at = new Vector3(local.x, ground(local), local.y), size = new Vector3(size, high, size * 0.9f), turn = turn, dense = DenseOf(kind), shape = k++ % 4 });
        }
    }

    static List<Round> Shifted(Laying laid, List<Round> rounds)
    {
        if (!laid.moved || rounds == null) return rounds;
        var into = new List<Round>(rounds.Count);
        foreach (var r in rounds) into.Add(new Round { at = r.at - laid.shift, reach = r.reach });
        return into;
    }

    static float U(IslandPlan plan, int index, int salt) => Seeded.Unit(plan.seed * 41 + salt * 1559, 1900000 + index);

    static float Share(IslandKind island, Kind kind)
    {
        bool behind = BehindTheBeach(kind);
        switch (island)
        {
            case IslandKind.High: return kind == Kind.Screwpine ? 0.25f : behind ? 0.5f : kind == Kind.Fern ? 0.55f : 0.6f;
            case IslandKind.Atoll: return kind == Kind.Screwpine ? 0.4f : behind ? 0.45f : kind == Kind.Fern ? 0.3f : 0.3f;
            case IslandKind.Cay: return kind == Kind.Screwpine ? 0.35f : behind ? 0.5f : kind == Kind.Fern ? 0.25f : 0.25f;
            default: return kind == Kind.Screwpine ? 0.05f : behind ? 0.2f : kind == Kind.Fern ? 0.3f : 0.15f;
        }
    }

    public static float UnderACrown(List<PalmPlan.Standing> palms, Vector2 local)
    {
        float most = 0f;
        if (palms == null) return most;
        foreach (var p in palms)
        {
            float d = (local - p.crown).magnitude;
            if (d < p.crownReach) most = Mathf.Max(most, 1f - d / p.crownReach);
        }
        return most;
    }

    public static bool IsOpen(IslandPlan plan, float h, float peak, GroundLayers.Layers l) => OnTheHilltop(plan, h, peak) || l.dry > OpenDry || l.worn > OpenWorn;

    public static bool IsOpen(IslandPlan plan, Vector2 world, float h, float peak, GroundLayers.Layers l) => IsOpen(plan, h, peak, l) || OnTheHilltop(plan, world, h, peak);

    static bool Choose(Laying laid, Vector2 local, float h, float upright, float peak, GroundLayers.Map layers, WithinReach<PalmPlan.Standing> crowns, float roll, out Kind kind)
    {
        kind = Kind.Bush;
        var plan = laid.plan;
        var world = laid.World(local);
        var l = laid.Layers(layers, local);
        if (IsOpen(plan, world, h, peak, l)) return false;
        float green = LandLook.GreenAt(local, h, upright);
        float water = LandLook.HighWaterAt(local);
        float clump = Mathf.Clamp01(IslandPlan.Noise(world * 0.04f + new Vector2(733f, 151f)) * 1.8f + 0.5f);
        float chance;
        if (h < water + BehindRise)
        {
            if (green < BehindGreen && !OnTheCrest(plan, h, water)) return false;
            float pick = IslandPlan.Noise(world * 0.09f + new Vector2(41f, 977f)) + 0.5f;
            if (h < water + ScrewpineRise && pick < 0.45f) kind = Kind.Screwpine;
            else kind = IslandPlan.Noise(world * 0.12f + new Vector2(503f, 29f)) + 0.5f > 0.62f ? Kind.FloweringBush : Kind.Bush;
            chance = Share(plan.kind, kind) * clump;
        }
        else
        {
            if (green < InlandGreen) return false;
            float under = UnderACrown(crowns.At(local), local);
            if (l.lush >= ThicketLush && l.dry <= ThicketDryAtMost) kind = Kind.Thicket;
            else if (l.lush >= FernLush || under > 0f) kind = Kind.Fern;
            else return false;
            float wet = Mathf.Max(Mathf.Clamp01((l.lush - FernLush) / (1f - FernLush) + 0.4f), under * UnderCrown);
            chance = Share(plan.kind, kind) * wet * (0.4f + 0.6f * clump) * (1f - l.dry);
        }
        return roll < chance;
    }

    static Piece Make(IslandPlan plan, int index, Kind kind, Vector2 local, float h)
    {
        float a = U(plan, index, 4), b = U(plan, index, 5), c = U(plan, index, 6), d = U(plan, index, 7);
        Vector3 size;
        switch (kind)
        {
            case Kind.Bush:
            case Kind.FloweringBush:
            {
                float wide = Mathf.Lerp(1f, 2.2f, a);
                size = new Vector3(wide, Mathf.Lerp(0.6f, 1.4f, b), wide * Mathf.Lerp(0.8f, 1.2f, c));
                break;
            }
            case Kind.Screwpine:
            {
                float wide = Mathf.Lerp(2.5f, 4.5f, a);
                size = new Vector3(wide, Mathf.Lerp(3f, 6f, b), wide * Mathf.Lerp(0.85f, 1.15f, c));
                break;
            }
            case Kind.Fern:
            {
                float wide = Mathf.Lerp(0.8f, 1.6f, a);
                size = new Vector3(wide, Mathf.Lerp(0.5f, 1.1f, b), wide * Mathf.Lerp(0.85f, 1.15f, c));
                break;
            }
            default:
                size = new Vector3(Mathf.Lerp(2.5f, 4f, a), Mathf.Lerp(1.2f, 2.5f, b), Mathf.Lerp(3f, 5f, c));
                break;
        }
        return new Piece { kind = kind, at = new Vector3(local.x, h, local.y), size = size, turn = Mathf.Repeat(d * 360f, 360f), dense = DenseOf(kind), shape = Mathf.Min((int)(U(plan, index, 8) * 4f), 3) };
    }

    static bool Fits(IslandPlan plan, Vector2 anchor, Piece p, System.Func<Vector2, float> ground, float peak)
    {
        float low = float.MaxValue, high = float.MinValue;
        foreach (var q in Footprint(p))
        {
            float g = ground(q);
            low = Mathf.Min(low, g);
            high = Mathf.Max(high, g);
        }
        if (low <= Ground) return false;
        if (high > BeachPlants.WashUpAt - BeachPlants.WashedUpBelow && low < BeachPlants.WashUpAt + BeachPlants.WashedUpClear) return false;
        if (OnTheHilltop(plan, high, peak)) return false;
        if (high - low > Mathf.Max(p.size.x, p.size.z) * 0.6f) return false;
        if (plan.Grown != null)
            foreach (var q in Footprint(p))
                if (plan.Grown.OnTodaysHilltop(anchor + q, TopOpen)) return false;
        return true;
    }

    public static bool Clear(IslandPlan plan, Piece p) => Clear(plan, plan.centre, p);

    static bool Clear(IslandPlan plan, Vector2 origin, Piece p)
    {
        foreach (var q in Footprint(p))
        {
            var world = origin + q;
            if (plan.bare != null && plan.bare(q) || plan.built != null && plan.built.Kept(q)) return false;
            if (plan.villageRound > 0f)
            {
                var v = world - plan.village;
                if (v.magnitude < plan.villageRound * 1.6f) return false;
                float along = Vector2.Dot(v, plan.villageWay);
                float toDock = Vector2.Dot(plan.dockFrom - plan.village, plan.villageWay) + 12f;
                if (along > 0f && along < toDock && (v - plan.villageWay * along).magnitude < 10f) return false;
                if (IslandPlan.VillageStandsOn != null && IslandPlan.VillageStandsOn(plan, world)) return false;
            }
            if (plan.path != null && (plan.path.From(world) < HillPath.Worn + PathClear || (world - plan.path.Top).magnitude < HillPath.Pad * TopClear)) return false;
        }
        return true;
    }

    const float BucketSize = 4f;

    static long Bucket(int x, int z) => ((long)x << 32) ^ (uint)z;

    static long BucketOf(Vector2 at) => Bucket(Mathf.FloorToInt(at.x / BucketSize), Mathf.FloorToInt(at.y / BucketSize));

    static void Add<T>(Dictionary<long, List<T>> into, Vector2 at, T item)
    {
        long key = BucketOf(at);
        if (!into.TryGetValue(key, out var list)) into[key] = list = new List<T>();
        list.Add(item);
    }

    static Dictionary<long, List<Vector2>> BeachBuckets(List<BeachPlants.Piece> beach)
    {
        var into = new Dictionary<long, List<Vector2>>();
        if (beach == null) return into;
        foreach (var p in beach)
        {
            var points = BeachPlants.Footprint(p);
            if (p.kind == BeachPlants.Kind.Vine)
                for (float t = 0.25f; t < 1f; t += 0.25f) points.Add(Vector2.Lerp(p.Local, p.Tip, t));
            foreach (var q in points) Add(into, q, q);
        }
        return into;
    }

    static Dictionary<long, List<Round>> RoundBuckets(List<Round> clearOf, List<PalmPlan.Standing> palms)
    {
        var into = new Dictionary<long, List<Round>>();
        if (clearOf != null)
            foreach (var r in clearOf) Add(into, r.at, r);
        if (palms != null)
            foreach (var p in palms) Add(into, p.foot, new Round { at = p.foot, reach = ClearOfStem });
        return into;
    }

    const int Look = 2;

    static bool ClearOf(Piece p, Dictionary<long, List<Vector2>> beach, Dictionary<long, List<Round>> rounds)
    {
        int bx = Mathf.FloorToInt(p.at.x / BucketSize), bz = Mathf.FloorToInt(p.at.z / BucketSize);
        float reach = p.Reach;
        for (int z = bz - Look; z <= bz + Look; z++)
            for (int x = bx - Look; x <= bx + Look; x++)
            {
                long key = Bucket(x, z);
                if (beach.TryGetValue(key, out var points))
                    foreach (var q in points)
                        if ((q - p.Local).magnitude < reach + ClearOfBeach) return false;
                if (rounds.TryGetValue(key, out var list))
                    foreach (var r in list)
                        if ((r.at - p.Local).magnitude < reach + r.reach + ClearOfRound) return false;
            }
        return true;
    }

    static bool ClearOfSpots(Piece p, List<Vector2> spots)
    {
        float clear = p.Reach + BeachPlants.WashUpSpotClear;
        foreach (var s in spots)
            if ((s - p.Local).sqrMagnitude < clear * clear) return false;
        return true;
    }

    static float Spacing(Kind kind) => kind == Kind.Fern ? 0.75f : kind == Kind.Thicket ? 0.9f : 1f;

    static bool Apart(List<Piece> pieces, Dictionary<long, List<int>> near, Piece p)
    {
        int bx = Mathf.FloorToInt(p.at.x / BucketSize), bz = Mathf.FloorToInt(p.at.z / BucketSize);
        for (int z = bz - Look; z <= bz + Look; z++)
            for (int x = bx - Look; x <= bx + Look; x++)
            {
                if (!near.TryGetValue(Bucket(x, z), out var list)) continue;
                foreach (int k in list)
                {
                    var o = pieces[k];
                    float apart = (o.Reach + p.Reach) * Mathf.Min(Spacing(o.kind), Spacing(p.kind));
                    if ((o.Local - p.Local).magnitude < apart) return false;
                }
            }
        return true;
    }

    static void Keep(List<Piece> pieces, Dictionary<long, List<int>> near, Piece p)
    {
        Add(near, p.Local, pieces.Count);
        pieces.Add(p);
    }

    public sealed class Stand
    {
        public readonly IslandPlan plan;
        readonly List<Piece> pieces;
        readonly Dictionary<long, List<int>> near = new Dictionary<long, List<int>>();

        public Stand(IslandPlan plan, List<Piece> pieces)
        {
            this.plan = plan;
            this.pieces = pieces;
            for (int k = 0; k < pieces.Count; k++) Add(near, pieces[k].Local, k);
        }

        public int Count => pieces.Count;

        public float DenseAt(Vector2 local)
        {
            float most = 0f;
            int bx = Mathf.FloorToInt(local.x / BucketSize), bz = Mathf.FloorToInt(local.y / BucketSize);
            for (int z = bz - 1; z <= bz + 1; z++)
                for (int x = bx - 1; x <= bx + 1; x++)
                {
                    if (!near.TryGetValue(Bucket(x, z), out var list)) continue;
                    foreach (int k in list)
                    {
                        var p = pieces[k];
                        float d = (p.Local - local).magnitude / p.Reach;
                        if (d < 1f) most = Mathf.Max(most, p.dense * (1f - d * d));
                    }
                }
            return most;
        }
    }

    public static void Keep(Stand stand) => IslandWorld.Current.Keep(stand);

    public static void Drop(IslandPlan plan) => IslandWorld.Current.Drop(plan);

    public static float DenseAt(Vector2 world) => IslandWorld.Current.DenseAt(world);
}
