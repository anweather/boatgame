using System.Collections.Generic;
using UnityEngine;

// A city in a face of rock tied to it (707, -city-on-its-hill; HillLooks): its great stair climbs between white cheeks, the one on the hill's side holding the bank, the other standing down to the slope; its galleries' outer edges are walled where the lip falls away, deep here and shallow there, so the living rock shows between. Every wall leaves open what is walked: other ways, squares, doors and their paths, and houses. Laid last of the fronts, in runs, each bay with a box of its own to stand on or stop at.
public sealed class HillTies
{
    public const float StairBay = 0.95f, LedgeBay = 1.7f, RunMost = 12f, Thick = 0.46f, KerbLow = 0.16f, KerbHigh = 0.46f, Under = 0.35f, DeepestStair = 6f, HoldsFrom = 0.3f, HoldsMost = 2.4f, LipTo = 1.5f, LipFrom = 0.15f, LipDrop = 0.45f, WayClear = 0.4f, DoorClear = 0.95f, DoorReach = 2.4f, HouseClear = 0.12f, SquareClear = 0.6f, WayOver = 2.4f, RailClear = 1.9f, RailedTop = 0.06f, CheekHigh = 0.7f;
    public const int Seed = 7070;

    public int bays, runs;
    public float metres, highest;

    static readonly string[] Kinds = { "stair cheek", "terrace wall", HillYards.Wall, HillYards.WallEnd, HillShore.Boat, RookeryLandingWorks.YardThing };

    public static bool Is(KitRecipe r) => r.role == BuildingRole.Street && System.Array.IndexOf(Kinds, r.type) >= 0;

    readonly CityPlan plan;
    readonly CityBlocks blocks;
    readonly System.Func<Vector2, float> ground;
    readonly HillLooks looks;
    readonly string kit;
    readonly List<(Vector2 mid, Vector2 front, float wide, float deep)> doors = new();

    HillTies(CityPlan plan, CityBlocks blocks, System.Func<Vector2, float> ground, HillLooks looks, List<(Vector2 from, Vector2 to)> paths)
    {
        (this.plan, this.blocks, this.ground, this.looks) = (plan, blocks, ground, looks);
        kit = CityThemes.KitOf(plan.theme).id;
        foreach (var k in blocks.kits)
        {
            if (k.recipe.role == BuildingRole.Street) continue;
            if (k.plot != null) anchors.Add(k);
            var fwd = k.turn * Vector3.forward;
            var front = new Vector2(-fwd.x, -fwd.z);
            foreach (var d in k.recipe.doors)
                doors.Add((KitOnGround.Placed(k.recipe, k.corner, front, k.mirrored, d.at.x, d.at.z) + front * (DoorReach * 0.5f), front, CityPieces.DoorHalf(k.recipe, d) * 2f, DoorReach));
        }
        if (paths == null) return;
        foreach (var (from, to) in paths)
            if ((to - from).sqrMagnitude > 1e-4f) doors.Add(((from + to) * 0.5f, (to - from).normalized, CityPaving.PathWide, (to - from).magnitude));
    }

    public static HillTies Lay(CityPlan plan, CityBlocks blocks, System.Func<Vector2, float> ground, List<(Vector2 from, Vector2 to)> paths)
    {
        var looks = HillLooks.Of(plan);
        if (looks == null) return null;
        var made = new HillTies(plan, blocks, ground, looks, paths);
        foreach (var s in plan.streets)
        {
            if (!s.level || s.way.points.Count < 2 || s.kind == CityStreetKind.Bridge) continue;
            bool great = s.rank == RoadRank.Major, gallery = s.rank == RoadRank.Minor;
            if (!great && !gallery) continue;
            foreach (float side in new[] { -1f, 1f }) made.Along(s, side, great);
        }
        HillYards.Lay(plan, blocks, ground, looks, made);
        HillShore.Lay(plan, blocks, ground, looks, made);
        return made;
    }

    public static float U(Vector2 at, int k) => Seeded.Unit(Seed + k, Mathf.RoundToInt(at.x * 8f), Mathf.RoundToInt(at.y * 8f));

    static float Sway(float along, int seed) => 0.5f + 0.5f * Mathf.Sin(along * 0.31f + seed % 13) * Mathf.Sin(along * 0.17f + seed % 7);

    public bool Free(Vector2 at, float y, float foot, CityStreet own, float past = 0f)
    {
        foreach (var a in plan.areas)
            if (a.radius > 0f && a.Off(at) < SquareClear + past) return false;
        foreach (var o in plan.streets)
        {
            if (o == own || o.way.points.Count < 2) continue;
            if (o.way.Nearest(at, out float on) < o.way.halfWidth + WayClear + past && on > foot - 0.4f && on < y + WayOver) return false;
        }
        foreach (var d in doors)
            if (CityBlocks.Distance(d, at) < DoorClear * 0.5f + past) return false;
        foreach (var k in blocks.made)
            if (CityBlocks.Distance(k, at) < HouseClear + past) return false;
        foreach (var f in plan.furniture)
            if (!f.kind.Contains("rail") && (f.at - at).magnitude < 0.9f + past) return false;
        return true;
    }

    public bool OffWays(Vector2 at, CityStreet own, float y)
    {
        foreach (var o in plan.streets)
            if (o != own && o.way.points.Count > 1 && o.way.Nearest(at, out float on) < o.way.halfWidth + WayClear && Mathf.Abs(on - y) < WayOver) return false;
        foreach (var d in doors)
            if (CityBlocks.Distance(d, at) < DoorClear * 0.4f) return false;
        return true;
    }

    bool Railed(Vector2 at) => plan.furniture.Exists(f => f.kind.Contains("rail") && (f.at - at).magnitude < RailClear);

    readonly struct Spot
    {
        public readonly Vector2 at, way;
        public readonly float y;

        public Spot(Vector2 at, Vector2 way, float y) => (this.at, this.way, this.y) = (at, way, y);
    }

    static List<Spot> Spots(CityStreet s, float every)
    {
        var pts = s.way.points;
        var all = new List<Spot>();
        float gone = 0f, next = every * 0.5f;
        for (int k = 1; k < pts.Count; k++)
        {
            Vector2 a = new(pts[k - 1].x, pts[k - 1].z), ab = new Vector2(pts[k].x, pts[k].z) - a;
            float run = ab.magnitude;
            if (run < 1e-3f) continue;
            for (; next < gone + run; next += every) all.Add(new Spot(a + ab * ((next - gone) / run), ab / run, Mathf.Lerp(pts[k - 1].y, pts[k].y, (next - gone) / run)));
            gone += run;
        }
        for (int k = 0; k < all.Count; k++)
        {
            var way = all[Mathf.Min(all.Count - 1, k + 1)].at - all[Mathf.Max(0, k - 1)].at;
            if (way.sqrMagnitude > 1e-6f) all[k] = new Spot(all[k].at, way.normalized, all[k].y);
        }
        return all;
    }

    KitRecipe run;
    string stone;
    Vector3 from;
    readonly List<(Vector3, Vector3, Quaternion)> solid = new();

    void Along(CityStreet s, float side, bool great)
    {
        float every = great ? StairBay : LedgeBay, along = 0f;
        int seed = Mathf.FloorToInt(U(new Vector2(s.way.points[0].x, s.way.points[0].z), side > 0f ? 1 : 2) * 1e5f);
        foreach (var p in Spots(s, every))
        {
            along += every;
            var out_ = new Vector2(p.way.y, -p.way.x) * side;
            if (run != null && along % RunMost < every) Done();
            if (!Bay(s, p.at, out_, p.way, p.y, along, every, seed, great)) Done();
        }
        Done();
    }

    bool Bay(CityStreet s, Vector2 mid, Vector2 out_, Vector2 way, float level, float along, float every, int seed, bool great)
    {
        float half = s.way.halfWidth, off = half + Thick * 0.5f + 0.02f, rises = Mathf.Max(ground(mid + out_ * (half + 0.7f)), ground(mid + out_ * (half + 1.2f))) - level, climb = Climb(s, mid, way), top, foot;
        if (rises > HoldsFrom)
        {
            if (!great) return false;
            top = level + Mathf.Clamp(rises + 0.2f, CheekHigh, HoldsMost);
            foot = level - Under;
        }
        else if (great)
        {
            float low = Mathf.Min(ground(mid + out_ * (off + Thick * 0.5f)), ground(mid + out_ * off));
            top = level + (level - low > 0.5f ? CheekHigh : KerbLow * 2f);
            foot = Mathf.Max(low, level - DeepestStair) - Under;
        }
        else if (!Ledge(mid, out_, half, level, along, seed, ref off, out top, out foot)) return false;
        var at = mid + out_ * off;
        if (!Free(at, level, foot, s) || Anchor(new Vector3(at.x, level, at.y)) == null) return false;
        if (run == null)
        {
            stone = WallLook(at, level);
            run = new KitRecipe(kit, great ? "stair cheek" : "terrace wall", BuildingRole.Street, false, 1f, 1f, seed) { Bones = BoneForm.Plain, dressed = true };
            run.Begin(KitPart.Wall, stone);
            from = new Vector3(at.x, level, at.y);
            solid.Clear();
        }
        string look = stone;
        float long_ = Mathf.Sqrt(1f + climb * climb), high = (top - foot) / long_;
        var turn = Quaternion.LookRotation(new Vector3(way.x, great ? climb : 0f, way.y));
        if (!great) (long_, high) = (1f, top - foot);
        Vector3 outward = new(out_.x, 0f, out_.y), middle = new(at.x - from.x, (top + foot) * 0.5f - from.y, at.y - from.z), size = new(Thick, high, every * long_ + 0.1f);
        float proud = great ? 0f : 0.05f * (U(mid, 7) - 0.5f);
        Put(run, SolidShape.Box, look, middle + outward * proud, size, turn);
        if (high > 1.8f && rises <= HoldsFrom) Put(run, SolidShape.Box, look, middle + turn * Vector3.down * (high * 0.26f) + outward * 0.16f, new Vector3(Thick, high * 0.48f, size.z), turn);
        Put(run, SolidShape.Box, great ? look : looks.cap, middle + turn * Vector3.up * (high * 0.5f + 0.03f) + outward * proud, new Vector3(Thick + 0.1f, 0.12f, size.z - (great ? 0.06f : 0.04f)), turn * Quaternion.Euler(0f, great ? 0f : 5f * (U(mid, 8) - 0.5f), 0f));
        if (great && Mathf.RoundToInt(along / every) % PierEvery == 0) Pier(middle, top - from.y, foot - from.y, way);
        run.block.Add(new KitSolid(SolidShape.Box, look, -1, middle, size, turn, 0, 0f, BoneForm.Plain));
        solid.Add((middle + Vector3.up * 0.04f, new Vector3(Thick, high + 0.1f, size.z), turn));
        bays++;
        metres += every;
        highest = Mathf.Max(highest, top - foot);
        return true;
    }

    public const int PierEvery = 7;
    public const float PierOver = 0.34f, SitsIn = 0.3f, RestsUnder = 0.3f;

    void Pier(Vector3 middle, float top, float foot, Vector2 way)
    {
        var turn = Quaternion.LookRotation(new Vector3(way.x, 0f, way.y));
        float high = top + PierOver - foot;
        Put(run, SolidShape.Box, stone, new Vector3(middle.x, foot + high * 0.5f, middle.z), new Vector3(Thick + 0.18f, high, 0.62f), turn);
        Put(run, SolidShape.Box, looks.cap, new Vector3(middle.x, foot + high + 0.07f, middle.z), new Vector3(Thick + 0.3f, 0.14f, 0.76f), turn);
        run.block.Add(new KitSolid(SolidShape.Box, stone, -1, new Vector3(middle.x, foot + high * 0.5f, middle.z), new Vector3(Thick + 0.18f, high, 0.62f), turn, 0, 0f, BoneForm.Plain));
    }

    bool Ledge(Vector2 mid, Vector2 out_, float half, float level, float along, int seed, ref float off, out float top, out float foot)
    {
        float lip = LipFrom;
        while (lip < LipTo && ground(mid + out_ * (half + lip)) > level - LipDrop) lip += 0.15f;
        (top, foot) = (level, level);
        if (lip >= LipTo) return false;
        off = half + Mathf.Max(lip, Thick * 0.5f + 0.04f);
        float low = Mathf.Min(ground(mid + out_ * (off + Thick * 0.5f)), ground(mid + out_ * (off + Thick * 0.2f))), drop = level - low, deep = Mathf.Lerp(1.6f, DeepestStair, Sway(along, seed));
        top = level + (drop > 1f ? KerbHigh : KerbLow) + 0.07f * U(mid, 5);
        bool railed = Railed(mid + out_ * half) || Railed(mid + out_ * off);
        if (railed) top = level + RailedTop;
        if (drop <= deep) foot = low - Under;
        else
        {
            off = Mathf.Max(half + Thick * 0.5f + 0.02f, off - SitsIn - Thick * 0.5f);
            foot = Mathf.Min(level, ground(mid + out_ * off)) - RestsUnder;
            if (railed || U(new Vector2(Mathf.Floor(along / 6f), seed), 6) < 0.3f) return false;
        }
        return true;
    }

    public static void Put(KitRecipe r, SolidShape shape, string look, Vector3 at, Vector3 size, Quaternion turn) => r.near.Add(new KitSolid(shape, look, r.parts.Count - 1, at, size, turn, 0, 0f, BoneForm.Plain));

    static float Climb(CityStreet s, Vector2 mid, Vector2 way)
    {
        s.way.Nearest(mid + way * 0.4f, out float on);
        s.way.Nearest(mid - way * 0.4f, out float back);
        return (on - back) / 0.8f;
    }

    void Done()
    {
        if (run == null) return;
        Stand(run, from, solid);
        run = null;
        runs++;
    }

    public const float AnchorWithin = 60f;
    readonly List<CityBlocks.Laid> anchors = new();

    const float OtherSquare = 5f, SquareWide = 64f;

    static (int, int) Square(Vector3 at) => (Mathf.FloorToInt(at.x / SquareWide), Mathf.FloorToInt(at.z / SquareWide));

    CityBlocks.Laid? Anchor(Vector3 at)
    {
        CityBlocks.Laid? best = null;
        float least = AnchorWithin * AnchorWithin;
        foreach (var k in anchors)
            if ((k.corner - at).sqrMagnitude * (Square(k.corner) == Square(at) ? 1f : OtherSquare) is var far && far < least) (best, least) = (k, far);
        return best;
    }

    public string WallLook(Vector2 at, float y)
    {
        if (Anchor(new Vector3(at.x, y, at.y)) is not { } by) return looks.cheek;
        foreach (string l in by.recipe.partLooks)
            if (System.Array.IndexOf(looks.walls, l) >= 0) return l;
        foreach (var s in by.recipe.near)
            if (System.Array.IndexOf(looks.walls, s.look) >= 0) return s.look;
        return looks.cheek;
    }

    public void Stand(KitRecipe r, Vector3 at, List<(Vector3 centre, Vector3 size, Quaternion turn)> boxes = null, Quaternion? turn = null)
    {
        if (Anchor(at) is not { } near) return;
        var by = turn ?? Quaternion.identity;
        var corner = near.corner;
        var shift = Quaternion.Inverse(by) * (at - corner);
        r = r.Shifted(shift, r.type, r.frontage, r.depth);
        r.dressed = true;
        r.Shut("a wall or a thing in a yard: walked by, not entered");
        blocks.kits.Add(new CityBlocks.Laid(r, corner, by, false));
        if (boxes is { Count: > 0 }) blocks.held[blocks.kits.Count - 1] = boxes.ConvertAll(b => (b.centre + shift, b.size, b.turn));
    }

    public string Said() => string.Format(System.Globalization.CultureInfo.InvariantCulture, "tied to its hill: {0:0} m of wall in {1} bays and {2} runs, the highest {3:0.0} m", metres, bays, runs, highest);
}
