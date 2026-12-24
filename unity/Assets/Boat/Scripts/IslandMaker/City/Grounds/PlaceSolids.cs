using System;
using System.Collections.Generic;
using UnityEngine;

// What a body cannot walk through in a small place, and what it stands on over the ground, as boxes in the place's frame, read from its own recipes (QuarterPieces.Village as it is gathered), whatever people made it: a building's walls and floor by the kit's own shell (KitShell) where its rooms are walled, else by its storeys, open at each door; a ramp up to every floor that stands over its ground and up every stair and ladder (KitRecipe.ladders), for a body climbs a slope and no step; an upper floor with the hole its stair comes up by, told apart (overhead), for a body under it must not be lifted onto it; decks and jetties along their lines; and of what stands between, each post, log, wall and stone thick enough to stop someone. No wall is higher than the feet look down from (WallHigh). Cloth, nets, leaves, cord and what hangs overhead stop nobody.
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

    public const float RoomsShare = 0.3f, StairWide = 0.8f, Knee = 0.35f, Head = 1.8f, Thin = 0.09f, Least = 0.012f, RampSlope = 0.5f, RampLeast = 0.7f, RampThick = 0.12f, RampSunk = 0.06f, DeckThick = 0.3f, StepOver = 0.05f, SeenOver = 2.7f, WallHigh = 1.75f, WallThick = 0.3f, Straight = 0.94f, StairSlope = 1.15f, HoleRoom = 0.12f, UpperThick = 0.16f;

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
        foreach (var s in shell) all.Add(f.Box(r.type + (s.floor ? ", floor" : ", wall"), s.lo, s.floor ? s.hi : new Vector3(s.hi.x, Mathf.Min(s.hi.y, FloorOf(r) + WallHigh), s.hi.z)));
        if (shell.Count == 0) ByStoreys(all, r, f, OnlyAtTheDoor(r));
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

    static void ByStoreys(List<Box> all, KitRecipe r, Frame f, bool walled)
    {
        var s = FirstOf(r);
        all.Add(f.Box(r.type + ", floor", new Vector3(s.lo.x - WallThick, s.lo.y - DeckThick, s.lo.z - WallThick), new Vector3(s.hi.x + WallThick, s.lo.y, s.hi.z + WallThick)));
        if (!s.faces && !walled) return;
        float top = s.lo.y + WallHigh;
        void Side(bool across, float at, float from, float to)
        {
            var gaps = new List<(float from, float to)>();
            foreach (var t in r.thresholds)
                if (across && Mathf.Abs(t.Face - at) < 1f) gaps.Add((t.lo.x, t.hi.x));
                else if (!across && (Mathf.Abs(t.lo.x - at) < 0.8f || Mathf.Abs(t.hi.x - at) < 0.8f) && t.hi.x - t.lo.x < t.hi.z - t.lo.z) gaps.Add((t.lo.z, t.hi.z));
            gaps.Sort();
            float open = from;
            void Wall(float a, float b)
            {
                if (b - a < 0.05f) return;
                all.Add(across ? f.Box(r.type + ", wall", new Vector3(a, s.lo.y - DeckThick, at - WallThick * 0.5f), new Vector3(b, top, at + WallThick * 0.5f)) : f.Box(r.type + ", wall", new Vector3(at - WallThick * 0.5f, s.lo.y - DeckThick, a), new Vector3(at + WallThick * 0.5f, top, b)));
            }
            foreach (var (a, b) in gaps)
            {
                Wall(open, a);
                open = Mathf.Max(open, b);
            }
            Wall(open, to);
        }
        const float half = WallThick * 0.5f;
        Side(true, s.lo.z - half, s.lo.x - WallThick, s.hi.x + WallThick);
        Side(true, s.hi.z + half, s.lo.x - WallThick, s.hi.x + WallThick);
        Side(false, s.lo.x - half, s.lo.z - WallThick, s.hi.z + WallThick);
        Side(false, s.hi.x + half, s.lo.z - WallThick, s.hi.z + WallThick);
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
