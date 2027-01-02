using System;
using System.Collections.Generic;
using UnityEngine;

// What a body cannot walk through in a small place, and what it stands on over the ground, as boxes in the place's frame, read from its own recipes (QuarterPieces.Village as it is gathered), whatever people made it: a building's floor by the kit's own shell (KitShell) where its rooms are walled, else by its storeys, and its walls as they are drawn (Walls: each face beside a floor or the ground, from the knees to as high as one jumps; what leans or hangs is left out in a doorway's way, and the steps under a door are the ramp's); a ramp up to every floor that stands over its ground and up every stair and ladder (KitRecipe.ladders), for a body climbs a slope and no step; an upper floor with the hole its stair comes up by, told apart (overhead), for a body under it must not be lifted onto it; decks and jetties along their lines; and of what stands between, each post, log, wall and stone thick enough to stop someone. Cloth, nets, leaves, cord and what hangs overhead stop nobody.
public static class PlaceSolids
{
    public readonly struct Box
    {
        public readonly Vector3 middle, size;
        public readonly Quaternion turn;
        public readonly string what;
        public readonly bool overhead;

        public Box(string what, Vector3 middle, Vector3 size, Quaternion turn, bool overhead = false)
        {
            this.what = what;
            this.middle = middle;
            this.size = size;
            this.turn = turn;
            this.overhead = overhead;
        }

        Vector3 Half
        {
            get
            {
                Vector3 x = turn * new Vector3(size.x * 0.5f, 0f, 0f), y = turn * new Vector3(0f, size.y * 0.5f, 0f), z = turn * new Vector3(0f, 0f, size.z * 0.5f);
                return new Vector3(Mathf.Abs(x.x) + Mathf.Abs(y.x) + Mathf.Abs(z.x), Mathf.Abs(x.y) + Mathf.Abs(y.y) + Mathf.Abs(z.y), Mathf.Abs(x.z) + Mathf.Abs(y.z) + Mathf.Abs(z.z));
            }
        }

        public float Low => middle.y - Half.y;

        public float High => middle.y + Half.y;

        public bool Holds(Vector3 p, float round = 0f)
        {
            var l = Quaternion.Inverse(turn) * (p - middle);
            return Mathf.Abs(l.x) <= size.x * 0.5f + round && Mathf.Abs(l.y) <= size.y * 0.5f && Mathf.Abs(l.z) <= size.z * 0.5f + round;
        }

        public float? TopAt(Vector2 p)
        {
            var up = Quaternion.Inverse(turn) * Vector3.up;
            var from = Quaternion.Inverse(turn) * (new Vector3(p.x, 0f, p.y) - middle);
            float near = float.MinValue, far = float.MaxValue;
            for (int k = 0; k < 3; k++)
            {
                float o = k == 0 ? from.x : k == 1 ? from.y : from.z, d = k == 0 ? up.x : k == 1 ? up.y : up.z, half = (k == 0 ? size.x : k == 1 ? size.y : size.z) * 0.5f;
                if (Mathf.Abs(d) < 1e-5f)
                {
                    if (Mathf.Abs(o) > half) return null;
                    continue;
                }
                float a = (-half - o) / d, b = (half - o) / d;
                near = Mathf.Max(near, Mathf.Min(a, b));
                far = Mathf.Min(far, Mathf.Max(a, b));
            }
            return near <= far ? far : null;
        }
    }

    public const float RoomsShare = 0.3f, StairWide = 0.8f, Knee = 0.35f, Head = 1.8f, Thin = 0.09f, Least = 0.012f, RampSlope = 0.5f, RampLeast = 0.7f, RampThick = 0.12f, RampSunk = 0.06f, DeckThick = 0.3f, StepOver = 0.05f, SeenOver = 2.7f, WallThick = 0.3f, Straight = 0.94f, StairSlope = 1.15f, HoleRoom = 0.12f, UpperThick = 0.16f;

    static readonly HashSet<string> soft = new()
    {
        CityLooks.Rope, CityLooks.Linen, CityLooks.Cloth, CityLooks.SailLook, CityLooks.Net, CityLooks.Mat, CityLooks.HomeStraw, CityLooks.HomeThatch, CityLooks.HomeGrey, CityLooks.HomeDark, CityLooks.Glow, CityLooks.SmokeHole, CityLooks.HomeFlameLow, CityLooks.HomeFlameHigh, CityLooks.HomeFire, CityLooks.Leaf, CityLooks.LeafLight, CityLooks.LeafDeep, CityLooks.CrownTop, CityLooks.CrownUnder,
        CityLooks.WhiteFeather, CityLooks.BoneHide, CityLooks.DarkHide, CityLooks.PaleHide, CityLooks.Fur, CityLooks.KelpThatch, CityLooks.DarkKelp, CityLooks.OilFlame, CityLooks.Ember, CityLooks.ShipCanvas, CityLooks.ShipCanvasOld, CityLooks.Herb, CityLooks.Moss,
    };

    public static List<Box> Of(SettlementPlan plan, Func<float, float, float> height)
    {
        float Ground(Vector2 p) => height(p.x, p.y);
        var all = new List<Box>();
        foreach (var (recipe, corner, turn, mirrored, _) in KitMesh.Gathered(() => QuarterPieces.Village(plan, height)).gathered)
            if (recipe.rooms.Count > 0 || recipe.storeys.Count > 0) Building(all, recipe, corner, turn, mirrored, Ground);
            else Stops(all, recipe, corner, turn, mirrored, Ground);
        foreach (var (line, half, level) in plan.decks) Deck(all, line, half, level, Ground);
        return all;
    }

    public const float Upright = 0.1f, Leans = 0.45f, LeansFrom = 1.75f, OverADoor = 1.6f, JumpedTo = 2.8f, WallFrom = 0.5f, DoorClear = 0.2f, BeforeADoor = 2f;

    public static (List<Vector3> at, List<int> triangles) Walls(SettlementPlan plan, Func<float, float, float> height)
    {
        var at = new List<Vector3>();
        var triangles = new List<int>();
        foreach (var (recipe, corner, turn, mirrored, _) in KitMesh.Gathered(() => QuarterPieces.Village(plan, height)).gathered)
        {
            if (recipe.rooms.Count == 0 && recipe.storeys.Count == 0) continue;
            var drawn = new KitMesh { plainBones = true, leavesApart = true };
            drawn.Add(recipe, corner, turn, mirrored);
            var back = Quaternion.Inverse(turn);
            bool Behind(KitRoom t) => t.Face > (FirstOf(recipe).lo.z + FirstOf(recipe).hi.z) * 0.5f;
            bool AtADoor(Vector3 p, float low, float high, bool stops)
            {
                var l = back * (p - corner);
                if (mirrored) l.x = recipe.frontage - l.x;
                return recipe.thresholds.Exists(t => (!stops || high < corner.y + t.lo.y + Knee || low > corner.y + t.lo.y + OverADoor) && l.x > t.lo.x && l.x < t.hi.x && l.z > t.lo.z - (Behind(t) ? DoorClear : BeforeADoor) && l.z < t.hi.z + (Behind(t) ? BeforeADoor : DoorClear));
            }
            var floors = new List<float>();
            foreach (var q in recipe.rooms) floors.Add(corner.y + q.lo.y);
            foreach (var q in recipe.storeys) floors.Add(corner.y + q.lo.y);
            bool BesideOne(Vector3 middle, float low, float high, bool leans)
            {
                bool Beside(float floor) => low < floor + (leans ? LeansFrom : JumpedTo) && high > floor + WallFrom;
                return Beside(height(middle.x, middle.z)) || floors.Exists(Beside);
            }
            foreach (var k in drawn.skins) Standing(k, at, triangles, BesideOne, AtADoor, soft.Contains(KitMesh.Outdoors(k.look)));
        }
        return (at, triangles);
    }

    static void Standing(KitMesh.Skin k, List<Vector3> at, List<int> triangles, Func<Vector3, float, float, bool, bool> besideOne, Func<Vector3, float, float, bool, bool> atADoor, bool hangs)
    {
        for (int i = 0; i + 2 < k.triangles.Count; i += 3)
        {
            Vector3 a = k.vertices[k.triangles[i]], b = k.vertices[k.triangles[i + 1]], c = k.vertices[k.triangles[i + 2]], n = Vector3.Cross(b - a, c - a), middle = (a + b + c) / 3f;
            float low = Mathf.Min(a.y, Mathf.Min(b.y, c.y)), high = Mathf.Max(a.y, Mathf.Max(b.y, c.y)), slope = Mathf.Abs(n.y) / Mathf.Max(n.magnitude, 1e-9f);
            if (!besideOne(middle, low, high, slope > Leans) || atADoor(middle, low, high, !hangs && slope <= Upright)) continue;
            for (int v = 0; v < 3; v++) triangles.Add(at.Count + v);
            at.Add(a);
            at.Add(b);
            at.Add(c);
        }
    }

    readonly struct Frame
    {
        public readonly Vector3 corner;
        public readonly Quaternion turn;
        readonly bool mirrored;
        readonly float frontage;

        public Frame(KitRecipe r, Vector3 corner, Quaternion turn, bool mirrored)
        {
            this.corner = corner;
            this.turn = turn;
            this.mirrored = mirrored;
            frontage = r.frontage;
        }

        public Vector3 At(Vector3 p) => corner + turn * (mirrored ? new Vector3(frontage - p.x, p.y, p.z) : p);

        public Box Box(string what, Vector3 lo, Vector3 hi, bool overhead = false) => new(what, At((lo + hi) * 0.5f), hi - lo, turn, overhead);
    }

    static Vector2 Flat(Vector3 v) => new(v.x, v.z);

    static void Building(List<Box> all, KitRecipe r, Vector3 corner, Quaternion turn, bool mirrored, Func<Vector2, float> ground)
    {
        var f = new Frame(r, corner, turn, mirrored);
        var shell = OnlyAtTheDoor(r) ? new List<KitShell.Box>() : KitShell.Of(r);
        foreach (var s in shell)
            if (s.floor) all.Add(f.Box(r.type + ", floor", s.lo, s.hi));
        if (shell.Count == 0) Floor(all, r, f);
        foreach (var t in r.thresholds)
        {
            float middle = (t.lo.x + t.hi.x) * 0.5f;
            bool behind = t.Face > (FirstOf(r).lo.z + FirstOf(r).hi.z) * 0.5f;
            var way = Flat(f.At(new Vector3(middle, 0f, t.Face + (behind ? 1f : -1f)))) - Flat(f.At(new Vector3(middle, 0f, t.Face)));
            Threshold(all, r.type + ", doorstep", Flat(f.At(new Vector3(middle, 0f, t.Face))), way.normalized, corner.y + t.lo.y, ground, Mathf.Max(0.9f, t.hi.x - t.lo.x));
        }
        foreach (var (foot, head, wide) in r.ladders)
        {
            Vector3 a = f.At(foot), b = f.At(head);
            float rise = b.y - a.y, run = Vector2.Distance(Flat(a), Flat(b)), least = rise / StairSlope;
            if (run < least)
            {
                var back = Flat(a) - Flat(b);
                if (back.sqrMagnitude < 1e-4f) continue;
                back = back.normalized * least;
                a = new Vector3(b.x + back.x, a.y, b.z + back.y);
            }
            Slope(all, r.type + ", stair", a, b, wide);
        }
        foreach (var c in r.climbs)
        {
            for (int k = 1; k < c.treads.Count; k++)
            {
                Vector3 a = f.At(c.treads[k - 1]), b = f.At(c.treads[k]);
                if (Vector2.Distance(Flat(a), Flat(b)) > 0.02f) Slope(all, r.type + ", stair", a, b, StairWide);
            }
            int last = c.treads.Count - 1;
            if (last < 1 || !r.storeys.Exists(s => s != r.storeys[0] && Mathf.Abs(c.treads[last].y - s.lo.y) < 0.6f)) continue;
            var on = c.treads[last] - c.treads[last - 1];
            on.y = 0f;
            if (on.sqrMagnitude < 1e-4f) continue;
            float up = r.storeys.Find(s => s != r.storeys[0] && Mathf.Abs(c.treads[last].y - s.lo.y) < 0.6f).lo.y;
            var landing = c.treads[last] + on.normalized * 0.8f;
            Slope(all, r.type + ", stair", f.At(c.treads[last]), f.At(new Vector3(landing.x, up, landing.z)), StairWide);
        }
        for (int k = 1; k < r.storeys.Count; k++) Upper(all, r, r.storeys[k], f);
    }

    static bool OnlyAtTheDoor(KitRecipe r)
    {
        if (r.storeys.Count == 0 || r.thresholds.Count == 0) return false;
        float rooms = 0f, whole = (r.storeys[0].hi.x - r.storeys[0].lo.x) * (r.storeys[0].hi.z - r.storeys[0].lo.z);
        foreach (var q in r.rooms)
            if (Mathf.Abs(q.lo.y - r.storeys[0].lo.y) < 1f) rooms = Mathf.Max(rooms, (q.hi.x - q.lo.x) * (q.hi.z - q.lo.z));
        return rooms < RoomsShare * whole;
    }

    static KitStorey FirstOf(KitRecipe r) => r.storeys.Count > 0 ? r.storeys[0] : new KitStorey { lo = r.rooms[0].lo, hi = r.rooms[0].hi };

    static float FloorOf(KitRecipe r) => FirstOf(r).lo.y;

    static void Floor(List<Box> all, KitRecipe r, Frame f)
    {
        var s = FirstOf(r);
        all.Add(f.Box(r.type + ", floor", new Vector3(s.lo.x - WallThick, s.lo.y - DeckThick, s.lo.z - WallThick), new Vector3(s.hi.x + WallThick, s.lo.y, s.hi.z + WallThick)));
    }

    static void Upper(List<Box> all, KitRecipe r, KitStorey s, Frame f)
    {
        float x0 = s.lo.x, x1 = s.hi.x, z0 = s.lo.z, z1 = s.hi.z, y = s.lo.y;
        float hx0 = float.MaxValue, hx1 = float.MinValue, hz0 = float.MaxValue, hz1 = float.MinValue;
        foreach (var (foot, head, wide) in r.ladders)
        {
            if (Mathf.Abs(head.y - y) > 0.35f) continue;
            var way = new Vector2(head.x - foot.x, head.z - foot.z);
            var side = way.sqrMagnitude < 1e-4f ? Vector2.one : new Vector2(Mathf.Abs(way.normalized.y), Mathf.Abs(way.normalized.x));
            foreach (var p in new[] { foot, head })
            {
                hx0 = Mathf.Min(hx0, p.x - side.x * (wide * 0.5f + HoleRoom));
                hx1 = Mathf.Max(hx1, p.x + side.x * (wide * 0.5f + HoleRoom));
                hz0 = Mathf.Min(hz0, p.z - side.y * (wide * 0.5f + HoleRoom));
                hz1 = Mathf.Max(hz1, p.z + side.y * (wide * 0.5f + HoleRoom));
            }
        }
        foreach (var c in r.climbs)
        {
            if (c.treads.Count < 2 || Mathf.Abs(c.treads[c.treads.Count - 1].y - y) > 0.6f) continue;
            foreach (var p in c.treads)
            {
                if (p.y < y - Head) continue;
                hx0 = Mathf.Min(hx0, p.x - StairWide * 0.5f);
                hx1 = Mathf.Max(hx1, p.x + StairWide * 0.5f);
                hz0 = Mathf.Min(hz0, p.z - StairWide * 0.5f);
                hz1 = Mathf.Max(hz1, p.z + StairWide * 0.5f);
            }
        }
        void Floor(float ax, float az, float bx, float bz)
        {
            if (bx - ax > 0.05f && bz - az > 0.05f) all.Add(f.Box(r.type + ", upper floor", new Vector3(ax, y - UpperThick, az), new Vector3(bx, y, bz), true));
        }
        if (hx0 > hx1)
        {
            Floor(x0, z0, x1, z1);
            return;
        }
        hx0 = Mathf.Clamp(hx0, x0, x1);
        hx1 = Mathf.Clamp(hx1, x0, x1);
        hz0 = Mathf.Clamp(hz0, z0, z1);
        hz1 = Mathf.Clamp(hz1, z0, z1);
        Floor(x0, z0, x1, hz0);
        Floor(x0, hz1, x1, z1);
        Floor(x0, hz0, hx0, hz1);
        Floor(hx1, hz0, x1, hz1);
    }

    static void Threshold(List<Box> all, string what, Vector2 from, Vector2 way, float floor, Func<Vector2, float> ground, float wide)
    {
        float run = RampLeast;
        for (int k = 0; k < 6; k++) run = Mathf.Max(RampLeast, (floor - ground(from + way * run)) / RampSlope);
        if (floor - ground(from + way * run) < StepOver && floor - ground(from + way * 0.3f) < StepOver) return;
        Vector2 a = from - way * 0.3f, b = from + way * run;
        all.Add(new Box(what, new Vector3((from.x + a.x) * 0.5f, floor - DeckThick * 0.5f, (from.y + a.y) * 0.5f), new Vector3(wide, DeckThick, 0.4f), Quaternion.LookRotation(new Vector3(way.x, 0f, way.y), Vector3.up)));
        Slope(all, what, new Vector3(b.x, ground(b) - RampSunk, b.y), new Vector3(from.x, floor, from.y), wide);
    }

    static void Slope(List<Box> all, string what, Vector3 low, Vector3 high, float wide)
    {
        var way = low - high;
        var turn = Quaternion.LookRotation(way.normalized, Vector3.up);
        all.Add(new Box(what, (low + high) * 0.5f - turn * Vector3.up * (RampThick * 0.5f), new Vector3(wide, RampThick, way.magnitude), turn));
    }

    static void Deck(List<Box> all, Vector2[] line, float half, float[] level, Func<Vector2, float> ground)
    {
        for (int i = 1; i < line.Length; i++)
        {
            Vector3 a = new(line[i - 1].x, level[i - 1], line[i - 1].y), b = new(line[i].x, level[i], line[i].y);
            Slope(all, "a deck", a, b, half * 2f);
        }
        foreach (var (end, next, at) in new[] { (line[0], line[1], level[0]), (line[^1], line[^2], level[^1]) })
            if (ground(end) > 0f) Threshold(all, "a deck's end", end, (end - next).normalized, at, ground, half * 2f);
    }

    static void Stops(List<Box> all, KitRecipe r, Vector3 corner, Quaternion turn, bool mirrored, Func<Vector2, float> ground)
    {
        var f = new Frame(r, corner, turn, mirrored);
        foreach (var s in r.near)
        {
            if (soft.Contains(s.look) || s.shape is SolidShape.Cone or SolidShape.Pyramid or SolidShape.Thatch or SolidShape.RoundThatch) continue;
            float a = Mathf.Abs(s.size.x), b = Mathf.Abs(s.size.y), c = Mathf.Abs(s.size.z);
            if (a * b * c < Least || (a < Thin ? 1 : 0) + (b < Thin ? 1 : 0) + (c < Thin ? 1 : 0) > 1) continue;
            var box = new Box(r.type, f.At(s.at), new Vector3(a, b, c), turn * s.turn);
            float low = ground(Flat(box.middle));
            if (box.High < low + Knee || box.Low > low + Head) continue;
            bool straight = Mathf.Abs((box.turn * Vector3.up).y) >= Straight;
            if (straight && box.High > low + SeenOver) box = Cut(box, low + SeenOver);
            if (box.High - box.Low > Head * 1.5f && !straight) Leaning(all, box, ground);
            else all.Add(box);
        }
    }

    static Box Cut(Box box, float top)
    {
        float low = box.Low, high = top - low;
        var up = box.turn * Vector3.up;
        var middle = box.middle + up * ((low + high * 0.5f - box.middle.y) / up.y);
        return new Box(box.what, middle, new Vector3(box.size.x, high, box.size.z), box.turn);
    }

    static void Leaning(List<Box> all, Box box, Func<Vector2, float> ground)
    {
        float most = Mathf.Max(box.size.x, Mathf.Max(box.size.y, box.size.z));
        var axis = most == box.size.x ? Vector3.right : most == box.size.y ? Vector3.up : Vector3.forward;
        int n = Mathf.CeilToInt(most / Head);
        for (int k = 0; k < n; k++)
        {
            var piece = new Box(box.what, box.middle + box.turn * (axis * (most * ((k + 0.5f) / n - 0.5f))), box.size - axis * (most - most / n), box.turn);
            float low = ground(Flat(piece.middle));
            if (piece.High >= low + Knee && piece.Low <= low + Head) all.Add(piece);
        }
    }
}
