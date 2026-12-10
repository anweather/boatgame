using System.Collections.Generic;
using UnityEngine;

// The interior plan (C147, furniture-brief.md part 2): a village cottage's one or two rooms laid out as its household uses them. Given the cottage's footprint, walls, door, windows and chimney end (InteriorCottage), it parts a long cottage into the hearth room and a chamber beyond a board partition, then places the hearth on the chimney's gable, the box bed in the warm corner beside it, the table under a window with stools pulled out from it and a bench, the chair by the fire, a shelf of crocks, a chest at the bed's foot, the trade's things and the water bucket by the door, the pot and kettle on the hearth, the cradle, the spinning wheel by the light, more beds in the chamber and toys where children live. Each thing is given its place, its facing, and its use-offset (pushed back, turned off square, tipped against a wall, its lid left open, sunk a little into the earth floor), all from a fixed hash of the house; a thing is kept only where it stands inside its room, clear of every other, of the door's keep and of the windows, and where a person can still walk from the door to the hearth, every bed, the table, the chest and the chamber. Worked in the hearth's frame (u from the hearth's gable inward, v from the front wall back) and handed out in the cottage's own frame (x along the front from its left corner, z back) and the world's.
public sealed class InteriorCottage
{
    public string name, place;
    public Vector2 corner;
    public float turn, floor, wide, deep, thick, doorAt;
    public bool hearthLeft, chimney;
    public CottageTrade trade;
    public Standing standing;
    public int seed;
    public readonly List<(int side, KitOpening o)> openings = new();

    public Vector2 World(Vector2 local)
    {
        float r = turn * Mathf.Deg2Rad, c = Mathf.Cos(r), s = Mathf.Sin(r);
        return corner + new Vector2(local.x * c + local.y * s, -local.x * s + local.y * c);
    }

    public float InsideWide => wide - 2f * thick;

    public float InsideDeep => deep - 2f * thick;
}

public sealed class InteriorThing
{
    public ThingKind kind;
    public int room;
    public Vector2 at, size, use, world;
    public float facing, worldFacing, lift, high, pushed, tipped, open, sunk;
    public bool wall, on, blocks = true;
    public string why = "";

    public Vector2 Along => new(Mathf.Cos(facing * Mathf.Deg2Rad), -Mathf.Sin(facing * Mathf.Deg2Rad));

    public Vector2 Front => new(Mathf.Sin(facing * Mathf.Deg2Rad), Mathf.Cos(facing * Mathf.Deg2Rad));

    public Vector2[] Corners(float grow = 0f)
    {
        var a = Along * (size.x * 0.5f + grow);
        var f = Front * (size.y * 0.5f + grow);
        return new[] { at - a - f, at + a - f, at + a + f, at - a + f };
    }

    public float Past(Vector2 p)
    {
        var d = p - at;
        float x = Mathf.Max(Mathf.Abs(Vector2.Dot(d, Along)) - size.x * 0.5f, 0f);
        float y = Mathf.Max(Mathf.Abs(Vector2.Dot(d, Front)) - size.y * 0.5f, 0f);
        return Mathf.Sqrt(x * x + y * y);
    }

    public bool Overlaps(InteriorThing o, float grow = 0f)
    {
        var a = Corners(grow);
        var b = o.Corners();
        foreach (var axis in new[] { Along, Front, o.Along, o.Front })
        {
            float a0 = float.MaxValue, a1 = float.MinValue, b0 = float.MaxValue, b1 = float.MinValue;
            foreach (var p in a) { float d = Vector2.Dot(p, axis); a0 = Mathf.Min(a0, d); a1 = Mathf.Max(a1, d); }
            foreach (var p in b) { float d = Vector2.Dot(p, axis); b0 = Mathf.Min(b0, d); b1 = Mathf.Max(b1, d); }
            if (a1 <= b0 + 1e-4f || b1 <= a0 + 1e-4f) return false;
        }
        return true;
    }

    public override string ToString() => $"{kind} at {at.x:0.00},{at.y:0.00} facing {facing:0}{(pushed > 0f ? $", pushed {pushed:0.00}" : "")}{(tipped > 0f ? $", tipped {tipped:0}" : "")}{(open > 0f ? $", open {open:0.0}" : "")}{(why.Length > 0 ? $" ({why})" : "")}";
}

public sealed class InteriorLayout
{
    public InteriorCottage cottage;
    public CottageHousehold household;
    public bool twoRooms;
    public int doorRoom;
    public float partitionFrom, partitionTo;
    public Vector2 gap;
    public readonly List<(Vector2 lo, Vector2 hi)> rooms = new();
    public readonly List<InteriorThing> things = new();
    public readonly List<Vector2[]> trodden = new();
    public readonly List<(Vector2 at, float reach)> worn = new();
    public readonly List<string> missing = new();
    public readonly List<(int wall, float from, float to, float sill, float top)> windows = new();
    public (float from, float to) door;

    public int Count(ThingKind k) => things.FindAll(t => t.kind == k).Count;

    public int Seats => Count(ThingKind.Stool) + Count(ThingKind.Chair) + 2 * Count(ThingKind.Bench);
}

public static class InteriorPlan
{
    public const float OuterRoomFrom = 7.5f, HearthRoomLeast = 3.4f, WalkCell = 0.1f, Body = 0.2f, UseReach = 0.4f, KeepIn = 1.1f, PartitionThick = 0.08f, GapWide = 0.8f, ChamberLeast = 2.1f, TwoRoomsFrom = 5f;
    public const float DoorReach = 2.6f, Seat = 0.45f, TableHigh = 0.75f, DoorHigh = 1.8f, ShelfHigh = 1.3f;

    sealed class Work
    {
        public InteriorCottage c;
        public InteriorLayout lay;
        public float L, D, P;
        public bool two;
        public int doorRoom;
        public float d0, d1;
        public readonly List<(int wall, float from, float to, float sill, float top)> windows = new();
        public readonly List<InteriorThing> things = new();
        public readonly List<(Vector2 at, string what)> reach = new();
        public int salt;
        public InteriorThing warmBed, table, hearth;

        public float U(int k) => 0.5f + 0.5f * TestGround.Hash(c.seed, k, 1201 + salt++);

        public float H(int k) => TestGround.Hash(c.seed, k, 1201 + salt++);

        public (float u0, float u1, float v0, float v1) Room(int r) => r == 0 ? (0f, two ? P : L, 0f, D) : (P + PartitionThick, L, 0f, D);
    }

    public static InteriorLayout Lay(InteriorCottage c)
    {
        Work best = null;
        foreach (bool split in new[] { true, false })
            for (int beds = MostBeds(c); beds >= 1; beds--)
            {
                var w = new Work { c = c, lay = new InteriorLayout { cottage = c } };
                w.L = c.InsideWide;
                w.D = c.InsideDeep;
                Frame(w);
                if (split) Parted(w);
                else { w.two = false; w.P = w.L; }
                w.lay.household = CottageHousehold.Of(c.trade, c.standing, w.L * w.D, beds, c.seed);
                Furnish(w);
                if (best == null || w.lay.missing.Count < best.lay.missing.Count) best = w;
                if (best.lay.missing.Count == 0) goto laid;
            }
        laid:
        Handed(best);
        return best.lay;
    }

    const string OthersBed = "a bed for the others";

    static int MostBeds(InteriorCottage c)
    {
        float floor = c.InsideWide * c.InsideDeep;
        return floor > 34f ? 3 : floor > 15f ? 2 : 1;
    }

    static float ToU(Work w, float x) => w.c.hearthLeft ? x - w.c.thick : w.c.wide - w.c.thick - x;

    static void Frame(Work w)
    {
        var c = w.c;
        foreach (var (side, o) in c.openings)
        {
            if (o.IsDoor)
            {
                float a = ToU(w, o.at), b = ToU(w, o.at + o.wide);
                w.d0 = Mathf.Min(a, b);
                w.d1 = Mathf.Max(a, b);
                continue;
            }
            float top = o.sill + o.high;
            if (side < 2)
            {
                float a = ToU(w, o.at), b = ToU(w, o.at + o.wide);
                w.windows.Add((side, Mathf.Min(a, b), Mathf.Max(a, b), o.sill, top));
            }
            else
            {
                bool hearthGable = (side == 2) == c.hearthLeft;
                w.windows.Add((hearthGable ? 2 : 3, o.at, o.at + o.wide, o.sill, top));
            }
        }
    }

    static void Parted(Work w)
    {
        w.two = false;
        w.P = w.L;
        if (w.L < TwoRoomsFrom) return;
        float p = Mathf.Max(w.d1 + 0.35f, w.L * 0.56f, 2.9f);
        if (w.L - p - PartitionThick >= ChamberLeast)
        {
            foreach (var win in w.windows)
                if (win.wall < 2 && win.from < p + PartitionThick + 0.05f && win.to > p - 0.05f) p = win.to + 0.06f;
            if (w.L - p - PartitionThick >= ChamberLeast)
            {
                w.two = true;
                w.P = p;
                return;
            }
        }
        if (w.L < OuterRoomFrom) return;
        p = Mathf.Min(w.d0 - 0.35f - PartitionThick, Mathf.Max(HearthRoomLeast, w.L * 0.5f));
        foreach (var win in w.windows)
            if (win.wall < 2 && win.from < p + PartitionThick + 0.05f && win.to > p - 0.05f) p = win.from - PartitionThick - 0.06f;
        if (p < HearthRoomLeast || p + PartitionThick > w.d0 - 0.3f) return;
        w.two = true;
        w.P = p;
        w.doorRoom = 1;
    }

    static InteriorThing Against(Work w, int room, int wall, float s, float a, float b, ThingKind k, float high, string why)
    {
        var (u0, u1, v0, v1) = w.Room(room);
        var t = new InteriorThing { kind = k, room = room, size = new Vector2(a, b), high = high, wall = true, why = why };
        switch (wall)
        {
            case 0: t.at = new Vector2(s, v0 + b * 0.5f); t.facing = 0f; break;
            case 1: t.at = new Vector2(s, v1 - b * 0.5f); t.facing = 180f; break;
            case 2: t.at = new Vector2(u0 + b * 0.5f, s); t.facing = 90f; break;
            default: t.at = new Vector2(u1 - b * 0.5f, s); t.facing = 270f; break;
        }
        return t;
    }

    static InteriorThing Free(Work w, int room, Vector2 at, float facing, float a, float b, ThingKind k, float high, string why) => new() { kind = k, room = room, at = at, facing = facing, size = new Vector2(a, b), high = high, why = why };

    static void Used(InteriorThing t, float push, float twist)
    {
        t.at += t.Front * push;
        t.pushed = Mathf.Abs(push);
        t.facing += twist;
    }

    static void Settle(Work w, InteriorThing t)
    {
        var (u0, u1, v0, v1) = w.Room(t.room);
        var lo = new Vector2(float.MaxValue, float.MaxValue);
        var hi = new Vector2(float.MinValue, float.MinValue);
        foreach (var p in t.Corners()) { lo = Vector2.Min(lo, p); hi = Vector2.Max(hi, p); }
        var shift = Vector2.zero;
        if (lo.x < u0) shift.x = u0 - lo.x + 0.005f;
        if (hi.x > u1) shift.x = u1 - hi.x - 0.005f;
        if (lo.y < v0) shift.y = v0 - lo.y + 0.005f;
        if (hi.y > v1) shift.y = v1 - hi.y - 0.005f;
        if (shift.magnitude < 0.35f) t.at += shift;
    }

    public static bool Inside((float u0, float u1, float v0, float v1) r, InteriorThing t)
    {
        foreach (var p in t.Corners())
            if (p.x < r.u0 - 0.01f || p.x > r.u1 + 0.01f || p.y < r.v0 - 0.01f || p.y > r.v1 + 0.01f) return false;
        return true;
    }

    static InteriorThing Keep(Work w) => new() { at = new Vector2((w.d0 + w.d1) * 0.5f, KeepIn * 0.5f), size = new Vector2(w.d1 - w.d0 + 0.2f, KeepIn) };

    static bool Blinds(Work w, InteriorThing t)
    {
        float bottom = t.lift, top = t.lift + t.high * Mathf.Cos(t.tipped * Mathf.Deg2Rad);
        foreach (var win in w.windows)
        {
            if (top <= win.sill + 0.02f || bottom >= win.top) continue;
            foreach (var p in t.Corners())
            {
                float off, along;
                if (win.wall == 0) { off = p.y; along = p.x; }
                else if (win.wall == 1) { off = w.D - p.y; along = p.x; }
                else if (win.wall == 2) { off = p.x; along = p.y; }
                else { off = w.L - p.x; along = p.y; }
                if (off > 0.25f) continue;
                var lo = new Vector2(float.MaxValue, float.MaxValue);
                var hi = new Vector2(float.MinValue, float.MinValue);
                foreach (var q in t.Corners()) { lo = Vector2.Min(lo, q); hi = Vector2.Max(hi, q); }
                float a0 = win.wall < 2 ? lo.x : lo.y, a1 = win.wall < 2 ? hi.x : hi.y;
                if (a1 > win.from + 0.02f && a0 < win.to - 0.02f) return true;
                break;
            }
        }
        return false;
    }

    static bool Fit(Work w, InteriorThing t, string reachAs = null)
    {
        Settle(w, t);
        if (!Inside(w.Room(t.room), t)) return false;
        if (Blinds(w, t)) return false;
        if (t.lift <= 0f && t.room == w.doorRoom && t.Overlaps(Keep(w))) return false;
        foreach (var o in w.things)
        {
            if (o.on || t.on) continue;
            if (t.kind == ThingKind.Stool && o.kind == ThingKind.Table && t.why == Tucked) continue;
            bool clash = t.lift > 0f || o.lift > 0f ? Stacked(t, o) : true;
            if (clash && t.Overlaps(o)) return false;
        }
        w.things.Add(t);
        if (reachAs != null) w.reach.Add((t.use, reachAs));
        if (t.blocks && t.lift <= 0f && !Walkable(w))
        {
            w.things.Remove(t);
            if (reachAs != null) w.reach.RemoveAt(w.reach.Count - 1);
            return false;
        }
        return true;
    }

    static bool Stacked(InteriorThing a, InteriorThing b)
    {
        float a0 = a.lift, a1 = a.lift + a.high, b0 = b.lift, b1 = b.lift + b.high;
        return a1 > b0 && b1 > a0;
    }

    static InteriorThing UseAt(InteriorThing t, float out_ = 0.35f)
    {
        t.use = t.at + t.Front * (t.size.y * 0.5f + out_);
        return t;
    }

    public static bool[,] Walked(InteriorLayout lay, IList<InteriorThing> things, out int nu, out int nv, out float L, out float D)
    {
        var c = lay.cottage;
        L = c.InsideWide;
        D = c.InsideDeep;
        nu = Mathf.CeilToInt(L / WalkCell);
        nv = Mathf.CeilToInt(D / WalkCell);
        var open = new bool[nu, nv];
        float P = lay.twoRooms ? lay.partitionFrom : L;
        for (int i = 0; i < nu; i++)
            for (int j = 0; j < nv; j++)
            {
                var p = new Vector2((i + 0.5f) * WalkCell, (j + 0.5f) * WalkCell);
                bool inRoom = p.y > Body - 0.02f && p.y < D - Body + 0.02f && p.x > Body - 0.02f && p.x < L - Body + 0.02f;
                if (inRoom && lay.twoRooms && p.x > P - Body && p.x < P + PartitionThick + Body)
                    inRoom = p.y > lay.gap.x + Body - 0.05f && p.y < lay.gap.y - Body + 0.05f;
                if (!inRoom) continue;
                bool free = true;
                foreach (var t in things)
                    if (t.blocks && t.lift <= 0f && !t.on && t.high > 0.15f && t.Past(p) < Body) { free = false; break; }
                open[i, j] = free;
            }
        var seen = new bool[nu, nv];
        int si = Mathf.Clamp(Mathf.FloorToInt((lay.door.from + lay.door.to) * 0.5f / WalkCell), 0, nu - 1);
        int sj = Mathf.Clamp(Mathf.FloorToInt((Body + 0.05f) / WalkCell), 0, nv - 1);
        if (!open[si, sj]) return seen;
        int wu = nu, wv = nv;
        var q = new Queue<(int, int)>();
        q.Enqueue((si, sj));
        seen[si, sj] = true;
        while (q.Count > 0)
        {
            var (i, j) = q.Dequeue();
            void Go(int a, int b)
            {
                if (a < 0 || b < 0 || a >= wu || b >= wv || seen[a, b] || !open[a, b]) return;
                seen[a, b] = true;
                q.Enqueue((a, b));
            }
            Go(i + 1, j);
            Go(i - 1, j);
            Go(i, j + 1);
            Go(i, j - 1);
        }
        return seen;
    }

    public static bool Reached(bool[,] seen, int nu, int nv, Vector2 p)
    {
        int r = Mathf.CeilToInt(UseReach / WalkCell);
        int ci = Mathf.FloorToInt(p.x / WalkCell), cj = Mathf.FloorToInt(p.y / WalkCell);
        for (int i = Mathf.Max(0, ci - r); i <= Mathf.Min(nu - 1, ci + r); i++)
            for (int j = Mathf.Max(0, cj - r); j <= Mathf.Min(nv - 1, cj + r); j++)
                if (seen[i, j] && Vector2.Distance(new Vector2((i + 0.5f) * WalkCell, (j + 0.5f) * WalkCell), p) <= UseReach) return true;
        return false;
    }

    static bool Walkable(Work w)
    {
        Sync(w);
        var seen = Walked(w.lay, w.things, out int nu, out int nv, out _, out _);
        foreach (var (at, _) in w.reach)
            if (!Reached(seen, nu, nv, at)) return false;
        return true;
    }

    static void Sync(Work w)
    {
        w.lay.twoRooms = w.two;
        w.lay.doorRoom = w.doorRoom;
        w.lay.partitionFrom = w.P;
        w.lay.partitionTo = w.P + PartitionThick;
        w.lay.gap = new Vector2(0.2f, 0.2f + GapWide);
        w.lay.door = (w.d0, w.d1);
    }

    static void Furnish(Work w)
    {
        Sync(w);
        var hh = w.lay.household;
        if (w.two) w.reach.Add((new Vector2(w.P + PartitionThick + 0.5f, w.lay.gap.x + GapWide * 0.5f), "the chamber"));
        Hearth(w);
        WarmBed(w);
        Chest(w, w.warmBed, 0);
        Table(w);
        Beds(w, hh);
        Cradle(w, hh);
        Trade(w, hh);
        Seats(w, hh);
        Shelf(w, hh);
        Daily(w, hh);
        Toys(w, hh);
        Spinning(w, hh);
        Stores(w, hh);
        Chamber(w, hh);
    }

    static void Must(Work w, bool placed, string what)
    {
        if (!placed) w.lay.missing.Add(what);
    }

    static void Hearth(Work w)
    {
        float a = Mathf.Min(1.3f, w.D - 0.8f);
        var t = UseAt(Against(w, 0, 2, w.D * 0.5f, a, 0.75f, ThingKind.Hearth, 0.5f, "on the gable wall"));
        bool ok = Fit(w, t, "the hearth");
        Must(w, ok, "hearth");
        if (!ok) return;
        w.hearth = t;
        w.lay.worn.Add((t.use, 0.6f));
        var pot = Free(w, 0, t.at + t.Along * (0.25f * w.H(1)) + t.Front * 0.08f, 360f * w.U(2), 0.36f, 0.36f, ThingKind.Pot, 0.32f, "on the fire");
        pot.lift = t.high;
        pot.on = true;
        w.things.Add(pot);
        if (w.c.standing != Standing.Low || w.U(3) < 0.5f)
        {
            var kettle = Free(w, 0, t.at + t.Along * (a * 0.38f * Mathf.Sign(w.H(4) + 0.01f)) + t.Front * 0.22f, 360f * w.U(5), 0.26f, 0.26f, ThingKind.Kettle, 0.24f, "at the hearth's edge");
            kettle.lift = t.high;
            kettle.on = true;
            w.things.Add(kettle);
        }
    }

    static float HearthEnd(Work w) => w.hearth != null ? w.hearth.size.y + 0.05f : 0f;

    static bool WarmBed(Work w)
    {
        const float a = 1.95f, b = 1.25f;
        var tries = new List<(int wall, float s)> { (1, a * 0.5f), (1, HearthEnd(w) + a * 0.5f), (2, w.D - a * 0.5f), (0, a * 0.5f), (0, HearthEnd(w) + a * 0.5f) };
        for (float s = HearthEnd(w) + a * 0.5f + 0.2f; s < w.L; s += 0.2f) tries.Add((1, s));
        for (float s = HearthEnd(w) + a * 0.5f + 0.2f; s < w.L; s += 0.2f) tries.Add((0, s));
        for (float s = a * 0.5f; s < w.D - a * 0.5f; s += 0.2f) tries.Add((3, s));
        foreach (var (wall, s) in tries)
        {
            var t = UseAt(Against(w, 0, wall, s, a, b, ThingKind.BoxBed, 1.6f, "the warm corner"));
            if (Fit(w, t, "the warm bed"))
            {
                w.warmBed = t;
                w.lay.worn.Add((t.use, 0.45f));
                return true;
            }
        }
        Must(w, false, "warm bed");
        return false;
    }

    static void Chest(Work w, InteriorThing bed, int k)
    {
        if (bed == null) return;
        const float a = 0.9f, b = 0.5f;
        var tries = new List<InteriorThing>();
        for (int side = 0; side < 2; side++)
        {
            float sign = side == 0 ? 1f : -1f;
            var at = bed.at + bed.Along * sign * (bed.size.x * 0.5f + a * 0.5f + 0.06f) - bed.Front * (bed.size.y - b) * 0.5f;
            tries.Add(Free(w, bed.room, at, bed.facing, a, b, ThingKind.Chest, 0.5f, "at the bed's foot"));
        }
        tries.Sort((p, q) => q.at.x.CompareTo(p.at.x));
        foreach (var t in tries)
        {
            t.wall = true;
            Used(t, 0.02f + 0.06f * w.U(k + 11), 3f * w.H(k + 12));
            if (w.U(k + 13) < 0.3f) t.open = 0.6f + 0.4f * w.U(k + 14);
            UseAt(t);
            if (Fit(w, t, "the chest")) return;
        }
        foreach (var (wall, s) in Walls(w, bed.room, a, 0.15f))
        {
            var t = Against(w, bed.room, wall, s, a, b, ThingKind.Chest, 0.5f, "near the bed");
            if (Vector2.Distance(t.at, bed.at) > 2.6f) continue;
            Used(t, 0.02f + 0.06f * w.U(k + 15), 3f * w.H(k + 16));
            UseAt(t);
            if (Fit(w, t, "the chest")) return;
        }
        if (k == 0) Must(w, false, "chest");
    }

    static void Table(Work w)
    {
        var hh = w.lay.household;
        float wanted = hh.Sitters > 4 || w.c.standing == Standing.High ? 1.5f : hh.Alone ? 0.9f : 1.2f;
        foreach (var (a, b) in new[] { (wanted, 0.7f), (Mathf.Min(wanted, 0.95f), 0.6f) })
            if (Table(w, a, b)) return;
        Must(w, false, "table");
    }

    static bool Table(Work w, float a, float b)
    {
        var wins = w.windows.FindAll(x => x.wall != 2 && (x.wall == 3 ? !w.two : x.from < w.Room(0).u1 - 0.3f));
        wins.Sort((x, y) => Rank(x.wall).CompareTo(Rank(y.wall)));
        foreach (var win in wins)
        {
            float mid = (win.from + win.to) * 0.5f;
            for (int k = 0; k < 17; k++)
            {
                float s = mid + (k % 2 == 0 ? 1f : -1f) * 0.1f * ((k + 1) / 2);
                if (s + a * 0.5f < win.from + 0.3f || s - a * 0.5f > win.to - 0.3f) continue;
                var t = Against(w, 0, win.wall, s, a, b, ThingKind.Table, TableHigh, "under the window");
                Used(t, 0.03f + 0.12f * w.U(21), 4f * w.H(22));
                UseAt(t, 0.45f);
                if (Fit(w, t, "the table"))
                {
                    w.table = t;
                    w.lay.worn.Add((t.use, 0.7f));
                    return true;
                }
            }
        }
        for (int wall = 1; wall < 4; wall += 2)
            for (float s = a * 0.5f + 0.1f; s < (wall == 1 ? w.Room(0).u1 : w.D) - a * 0.5f; s += 0.2f)
            {
                var t = Against(w, 0, wall, s, a, b, ThingKind.Table, TableHigh, "against the wall, no window");
                Used(t, 0.05f + 0.1f * w.U(23), 4f * w.H(24));
                UseAt(t, 0.45f);
                if (Fit(w, t, "the table")) { w.table = t; return true; }
            }
        return false;
    }

    static int Rank(int wall) => wall == 0 ? 0 : wall == 1 ? 1 : 2;

    static IEnumerable<(int wall, float s)> Walls(Work w, int room, float a, float step = 0.2f)
    {
        var (u0, u1, v0, v1) = w.Room(room);
        int phase = Mathf.FloorToInt(w.U(31) * 4f);
        for (int n = 0; n < 4; n++)
        {
            int wall = (n + phase) % 4;
            float lo = wall < 2 ? u0 : v0, hi = wall < 2 ? u1 : v1;
            for (float s = lo + a * 0.5f + 0.05f; s <= hi - a * 0.5f - 0.05f; s += step) yield return (wall, s);
        }
    }

    static void Seats(Work w, CottageHousehold hh)
    {
        if (hh.Alone)
        {
            Must(w, Stools(w, 1) == 1, "the one stool");
            return;
        }
        int seats = 0;
        bool chair = w.c.standing == Standing.High || hh.old > 0 || (w.c.standing == Standing.Middle && w.U(41) < 0.5f);
        if (chair && w.hearth != null)
            for (int k = 0; k < 6; k++)
            {
                float side = (k % 2 == 0 ? 1f : -1f) * (w.H(42) > 0f ? 1f : -1f);
                var at = new Vector2(w.hearth.size.y + 0.55f + 0.1f * (k / 2), w.D * 0.5f + side * (0.45f + 0.15f * (k / 2)));
                var t = Free(w, 0, at, 270f + side * (25f + 20f * w.U(43)), 0.48f, 0.48f, ThingKind.Chair, 0.9f, "by the fire");
                t.sunk = 0.02f;
                if (Fit(w, t)) { seats++; break; }
            }
        if (hh.Sitters + hh.babies >= 3)
            foreach (var (wall, s) in Walls(w, 0, 1.4f, 0.25f))
            {
                var t = Against(w, 0, wall, s, 1.4f, 0.36f, ThingKind.Bench, Seat, "against the wall");
                Used(t, 0.03f + 0.1f * w.U(44), 5f * w.H(45));
                t.sunk = 0.02f;
                if (Fit(w, t))
                {
                    w.lay.worn.Add((t.at + t.Front * 0.5f, 0.55f));
                    seats += 2;
                    break;
                }
            }
        int want = Mathf.Max(1, hh.Sitters - seats);
        int got = Stools(w, want);
        Must(w, got >= want, $"{want - got} stool(s)");
    }

    public const string Tucked = "tucked under the table";

    static int Stools(Work w, int want)
    {
        int got = 0;
        var spots = new List<(Vector2 at, float facing, string why)>();
        if (w.table != null)
        {
            var tf = w.table;
            for (int k = 0; k < 5; k++)
            {
                float along = (k % 2 == 0 ? 1f : -1f) * 0.42f * ((k + 1) / 2);
                if (Mathf.Abs(along) > tf.size.x * 0.5f) continue;
                spots.Add((tf.at + tf.Front * (tf.size.y * 0.5f + 0.25f) + tf.Along * along, tf.facing + 180f, "pulled out from the table"));
            }
            spots.Add((tf.at + tf.Along * (tf.size.x * 0.5f + 0.3f), tf.facing - 90f, "at the table's end"));
            spots.Add((tf.at - tf.Along * (tf.size.x * 0.5f + 0.3f), tf.facing + 90f, "at the table's end"));
        }
        if (w.hearth != null)
            for (int k = 0; k < 4; k++)
                spots.Add((new Vector2(w.hearth.size.y + 0.4f + 0.3f * (k / 2), w.D * 0.5f + (k % 2 == 0 ? 0.9f : -0.9f)), 270f, "by the fire"));
        for (int room = 0; room < (w.two ? 2 : 1); room++)
            foreach (var (wall, s) in Walls(w, room, 0.4f, 0.35f))
            {
                var g = Against(w, room, wall, s, 0.36f, 0.36f, ThingKind.Stool, Seat, room == 0 ? "against the wall" : "in the chamber");
                spots.Add((g.at, g.facing, g.why));
            }
        if (w.table != null)
            for (int k = -1; k <= 1; k += 2)
                spots.Add((w.table.at + w.table.Front * (w.table.size.y * 0.5f - 0.05f) + w.table.Along * (0.25f * k), w.table.facing + 180f, Tucked));
        int n = 0;
        foreach (var (at, facing, why) in spots)
        {
            if (got >= want) break;
            n++;
            var t = Free(w, why == "in the chamber" ? 1 : 0, at, facing, 0.36f, 0.36f, ThingKind.Stool, Seat, why);
            bool tipped = w.lay.household.children > 0 && got == 1 && w.U(50 + n) < 0.35f;
            if (why == Tucked) Used(t, 0f, 8f * w.H(70 + n));
            else Used(t, -(0.05f + 0.35f * w.U(60 + n)), 35f * w.H(70 + n));
            t.sunk = 0.015f;
            if (tipped)
            {
                t.tipped = 90f;
                t.size = new Vector2(0.36f, Seat);
                t.high = 0.36f;
                t.why = "knocked over";
            }
            if (Fit(w, t)) got++;
        }
        return got;
    }

    static void Shelf(Work w, CottageHousehold hh)
    {
        int crocks = 2 + Mathf.FloorToInt(w.U(81) * (w.c.standing == Standing.Low ? 2f : 3f));
        bool placed = false;
        var spots = new List<(int room, int wall, float s)>();
        for (int room = 0; room < (w.two ? 2 : 1); room++)
            foreach (var (wall, s) in Walls(w, room, 1.0f, 0.2f)) spots.Add((room, wall, s));
        foreach (var (room, wall, s) in spots)
        {
            if (room == 0 && wall == 2 && w.hearth != null && Mathf.Abs(s - w.hearth.at.y) < w.hearth.size.x * 0.5f + 0.6f) continue;
            if (room == 0 && wall == 0 && s + 0.5f > w.d0 - 0.1f && s - 0.5f < w.d1 + 0.1f) continue;
            var t = Against(w, room, wall, s, 1.0f, 0.28f, ThingKind.Shelf, 0.04f, "on the wall");
            t.lift = ShelfHigh;
            t.blocks = false;
            if (!Fit(w, t)) continue;
            placed = true;
            for (int k = 0; k < crocks; k++)
            {
                var cr = Free(w, room, t.at + t.Along * (-0.36f + 0.72f * (k + 0.5f) / crocks + 0.04f * w.H(82 + k)) + t.Front * (0.01f + 0.02f * w.U(90 + k)), t.facing + 40f * w.H(95 + k), 0.18f, 0.18f, ThingKind.Crock, 0.24f, "on the shelf");
                cr.lift = ShelfHigh + 0.04f;
                cr.on = true;
                w.things.Add(cr);
            }
            break;
        }
        Must(w, placed, "shelf");
        if (w.c.standing == Standing.High)
            foreach (var (wall, s) in Walls(w, 0, 1.2f, 0.25f))
            {
                var t = Against(w, 0, wall, s, 1.2f, 0.45f, ThingKind.Dresser, 1.8f, "against the wall");
                Used(t, 0.02f, 1.5f * w.H(99));
                UseAt(t);
                if (Fit(w, t)) break;
            }
    }

    static readonly Dictionary<ThingKind, (float a, float b, float high, bool lean)> Sizes = new()
    {
        { ThingKind.Spade, (0.22f, 0.12f, 1.15f, true) },
        { ThingKind.Shovel, (0.28f, 0.12f, 1.25f, true) },
        { ThingKind.Hoe, (0.2f, 0.1f, 1.5f, true) },
        { ThingKind.Rake, (0.4f, 0.1f, 1.6f, true) },
        { ThingKind.Pitchfork, (0.25f, 0.1f, 1.6f, true) },
        { ThingKind.Scythe, (0.6f, 0.12f, 1.5f, true) },
        { ThingKind.Axe, (0.2f, 0.1f, 0.8f, true) },
        { ThingKind.Broom, (0.3f, 0.12f, 1.3f, true) },
        { ThingKind.Oar, (0.18f, 0.1f, 2.3f, true) },
        { ThingKind.Ladder, (0.45f, 0.1f, 2.2f, true) },
        { ThingKind.NetHeap, (0.9f, 0.7f, 0.3f, false) },
        { ThingKind.NetFloat, (0.6f, 0.3f, 0.15f, false) },
        { ThingKind.CrabPot, (0.6f, 0.45f, 0.4f, false) },
        { ThingKind.FishBasket, (0.5f, 0.4f, 0.4f, false) },
        { ThingKind.Basket, (0.48f, 0.48f, 0.4f, false) },
        { ThingKind.Sack, (0.45f, 0.35f, 0.7f, false) },
        { ThingKind.Barrel, (0.55f, 0.55f, 0.8f, false) },
        { ThingKind.Bucket, (0.32f, 0.32f, 0.3f, false) },
        { ThingKind.Anvil, (0.45f, 0.4f, 0.75f, false) },
        { ThingKind.Crock, (0.26f, 0.26f, 0.32f, false) },
        { ThingKind.PeatStack, (0.6f, 0.4f, 0.5f, false) },
        { ThingKind.WashTub, (0.7f, 0.7f, 0.35f, false) },
    };

    public static List<ThingKind> TradeThings(CottageTrade trade, System.Func<int, float> u)
    {
        var list = new List<ThingKind>();
        void Maybe(ThingKind k, float share, int n) { if (u(n) < share) list.Add(k); }
        switch (trade)
        {
            case CottageTrade.Fisher:
                list.Add(ThingKind.NetHeap);
                list.Add(ThingKind.Oar);
                Maybe(ThingKind.FishBasket, 0.6f, 1);
                Maybe(ThingKind.CrabPot, 0.5f, 2);
                Maybe(ThingKind.NetFloat, 0.4f, 3);
                break;
            case CottageTrade.Farmer:
                list.Add(ThingKind.Spade);
                list.Add(ThingKind.Pitchfork);
                list.Add(ThingKind.Sack);
                Maybe(ThingKind.Sack, 0.5f, 1);
                Maybe(ThingKind.Scythe, 0.4f, 2);
                Maybe(ThingKind.Basket, 0.5f, 3);
                break;
            case CottageTrade.Labourer:
                list.Add(ThingKind.Spade);
                list.Add(ThingKind.Hoe);
                Maybe(ThingKind.Basket, 0.5f, 1);
                break;
            case CottageTrade.Smith:
                list.Add(ThingKind.Anvil);
                list.Add(ThingKind.Bucket);
                list.Add(ThingKind.Basket);
                break;
            case CottageTrade.Miller:
                list.Add(ThingKind.Sack);
                list.Add(ThingKind.Sack);
                list.Add(ThingKind.Sack);
                Maybe(ThingKind.Basket, 0.5f, 1);
                break;
            case CottageTrade.Woodman:
                list.Add(ThingKind.Axe);
                list.Add(ThingKind.Basket);
                Maybe(ThingKind.Sack, 0.4f, 1);
                break;
            case CottageTrade.Collier:
                list.Add(ThingKind.Sack);
                list.Add(ThingKind.Sack);
                list.Add(ThingKind.Rake);
                list.Add(ThingKind.Shovel);
                break;
            case CottageTrade.Forester:
                list.Add(ThingKind.Axe);
                list.Add(ThingKind.Barrel);
                list.Add(ThingKind.Basket);
                break;
            case CottageTrade.Quarrier:
                list.Add(ThingKind.Shovel);
                list.Add(ThingKind.Bucket);
                list.Add(ThingKind.Basket);
                break;
            case CottageTrade.Alewife:
                list.Add(ThingKind.Barrel);
                list.Add(ThingKind.Barrel);
                list.Add(ThingKind.Barrel);
                list.Add(ThingKind.Crock);
                break;
        }
        return list;
    }

    static InteriorThing Loose(Work w, ThingKind k, int room, int wall, float s, string why, int n)
    {
        var (a, b, high, lean) = Sizes[k];
        if (lean)
        {
            float tip = 9f + 13f * w.U(100 + n);
            float out_ = 0.08f + high * Mathf.Sin(tip * Mathf.Deg2Rad);
            var t = Against(w, room, wall, s, a, out_, k, high, why);
            t.tipped = tip;
            t.facing += 6f * w.H(110 + n);
            t.blocks = true;
            return t;
        }
        var g = Against(w, room, wall, s, a, b, k, high, why);
        Used(g, 0.03f + 0.18f * w.U(120 + n), 30f * w.H(130 + n));
        if (k == ThingKind.Barrel || k == ThingKind.Sack) g.sunk = 0.03f;
        return g;
    }

    static int TradeNear(Work w, CottageTrade trade)
    {
        var kinds = TradeThings(trade, n => 0.5f + 0.5f * TestGround.Hash(w.c.seed, n, 1301));
        int placed = 0, n = 0;
        foreach (var k in kinds)
        {
            n++;
            if (Near(w, k, n, "by the door")) placed++;
        }
        return placed;
    }

    static bool Near(Work w, ThingKind k, int n, string why)
    {
        var (a, _, _, _) = Sizes[k];
        int room = w.doorRoom;
        var (u0, u1, _, _) = w.Room(room);
        var tries = new List<(int wall, float s)>();
        for (int step = 0; step < 14; step++)
        {
            tries.Add((0, w.d1 + 0.12f + a * 0.5f + 0.12f * step));
            tries.Add((0, w.d0 - 0.12f - a * 0.5f - 0.12f * step));
        }
        if (w.U(140 + n) < 0.5f) tries.Reverse();
        float door = (w.d0 + w.d1) * 0.5f;
        if (u1 - door < 1.8f)
            for (float s = 0.35f; s < 1.6f; s += 0.15f) tries.Add((3, s));
        if (door - u0 < 1.8f)
            for (float s = 0.3f; s < 1.4f; s += 0.15f) tries.Add((2, s));
        foreach (var (wall, s) in Walls(w, room, a, 0.15f)) tries.Add((wall, s));
        foreach (var (wall, s) in tries)
        {
            var t = Loose(w, k, room, wall, s, why, n);
            if (Vector2.Distance(t.at, new Vector2(door, 0.3f)) > DoorReach) continue;
            if (Fit(w, t)) return true;
        }
        return false;
    }

    static void Trade(Work w, CottageHousehold hh)
    {
        int placed = TradeNear(w, hh.trade);
        Must(w, placed > 0, "the trade's things by the door");
        if (hh.trade == CottageTrade.Alewife)
        {
            foreach (var (wall, s) in Walls(w, 0, 1.4f, 0.3f))
            {
                var t = Against(w, 0, wall, s, 1.4f, 0.36f, ThingKind.Bench, Seat, "for the drinkers");
                Used(t, 0.05f + 0.1f * w.U(150), 6f * w.H(151));
                t.sunk = 0.02f;
                if (Fit(w, t)) break;
            }
        }
    }

    static void Daily(Work w, CottageHousehold hh)
    {
        if (Count(w, ThingKind.Bucket) == 0) Near(w, ThingKind.Bucket, 201, "water by the door");
        bool broom = false;
        if (w.hearth != null)
        {
            var tries = new List<(int wall, float s)> { (2, 0.25f), (2, w.D - 0.25f), (0, 0.2f), (1, 0.2f) };
            foreach (var (wall, s) in tries)
                if (!broom && Fit(w, Loose(w, ThingKind.Broom, 0, wall, s, "in the corner by the hearth", 202))) broom = true;
        }
        if (!broom) Near(w, ThingKind.Broom, 203, "in the corner by the door");
        var fuel = w.c.place == FjordVillageDrawn.Key || w.c.place == MountainVillageDrawn.Key || w.c.place == TundraVillageDrawn.Key ? ThingKind.PeatStack : ThingKind.Basket;
        if (w.hearth != null)
            for (int k = 0; k < 8; k++)
            {
                float side = (k % 2 == 0 ? 1f : -1f);
                float s = w.D * 0.5f + side * (w.hearth.size.x * 0.5f + 0.35f + 0.12f * (k / 2));
                var t = Loose(w, fuel, 0, 2, s, "fuel by the hearth", 204 + k);
                if (Fit(w, t)) break;
            }
    }

    static int Count(Work w, ThingKind k) => w.things.FindAll(t => t.kind == k).Count;

    static void Beds(Work w, CottageHousehold hh)
    {
        int more = hh.BedsWanted - 1;
        const float a = 1.9f, b = 1.2f;
        for (int n = 0; n < more; n++)
        {
            bool done = false;
            for (int room = w.two ? 1 : 0; room >= 0 && !done; room--)
                foreach (var (wall, s) in Walls(w, room, a, 0.15f))
                {
                    var t = UseAt(Against(w, room, wall, s, a, b, ThingKind.BoxBed, 1.6f, room == 1 ? "in the chamber" : "at the room's far end"));
                    if (Fit(w, t, "a bed"))
                    {
                        done = true;
                        if (n == 0 && room == 1) Chest(w, t, 1);
                        break;
                    }
                }
            Must(w, done, OthersBed);
        }
    }

    static void Cradle(Work w, CottageHousehold hh)
    {
        if (hh.babies > 0)
        {
            bool ok = false;
            var near = new List<Vector2>();
            if (w.warmBed != null) near.Add(w.warmBed.use + w.warmBed.Along * 0.6f);
            if (w.warmBed != null) near.Add(w.warmBed.use - w.warmBed.Along * 0.6f);
            if (w.hearth != null) near.Add(w.hearth.use + new Vector2(0.4f, 0.8f));
            if (w.hearth != null) near.Add(w.hearth.use + new Vector2(0.4f, -0.8f));
            int n = 0;
            foreach (var at in near)
            {
                if (ok) break;
                for (int k = 0; k < 6 && !ok; k++)
                {
                    var t = Free(w, 0, at + new Vector2(0.15f * w.H(220 + n), 0.15f * w.H(221 + n)), 90f + 50f * w.H(222 + n), 0.9f, 0.5f, ThingKind.Cradle, Seat, "by the bed, rocked");
                    n++;
                    ok = Fit(w, t);
                }
            }
            for (int room = 0; room < (w.two ? 2 : 1) && !ok; room++)
                foreach (var (wall, s) in Walls(w, room, 0.9f, 0.15f))
                {
                    var t = Against(w, room, wall, s, 0.9f, 0.5f, ThingKind.Cradle, Seat, "against the wall, rocked");
                    Used(t, 0.1f + 0.15f * w.U(225), 20f * w.H(226));
                    if (ok = Fit(w, t)) break;
                }
            Must(w, ok, "cradle");
        }
    }

    static void Toys(Work w, CottageHousehold hh)
    {
        if (hh.children == 0) return;
        var toys = new List<ThingKind> { ThingKind.Doll, ThingKind.SpinningTop, ThingKind.Ball };
        if (hh.trade == CottageTrade.Fisher) toys.Add(ThingKind.ToyBoat);
        int count = Mathf.Min(2, hh.children);
        int start = Mathf.FloorToInt(w.U(230) * toys.Count);
        for (int i = 0; i < count; i++)
        {
            var k = toys[(start + i) % toys.Count];
            var size = k switch { ThingKind.Doll => new Vector2(0.28f, 0.12f), ThingKind.ToyBoat => new Vector2(0.36f, 0.13f), ThingKind.Ball => new Vector2(0.18f, 0.18f), _ => new Vector2(0.09f, 0.09f) };
            for (int tries = 0; tries < 30; tries++)
            {
                int room = w.two && w.U(240 + tries) < 0.4f ? 1 : 0;
                var (u0, u1, v0, v1) = w.Room(room);
                var at = new Vector2(Mathf.Lerp(u0 + 0.2f, u1 - 0.2f, w.U(250 + tries)), Mathf.Lerp(v0 + 0.2f, v1 - 0.2f, w.U(260 + tries)));
                float wallNear = Mathf.Min(Mathf.Min(at.x - u0, u1 - at.x), Mathf.Min(at.y - v0, v1 - at.y));
                if (wallNear > 0.6f && (w.table == null || Vector2.Distance(at, w.table.at) > 0.8f)) continue;
                var t = Free(w, room, at, 360f * w.U(270 + tries), size.x, size.y, k, Mathf.Min(size.x, size.y), "dropped where it was played with");
                t.blocks = false;
                if (Fit(w, t)) break;
            }
        }
    }

    static void Spinning(Work w, CottageHousehold hh)
    {
        if (!hh.spins) return;
        var spots = new List<(int room, int wall, float s)>();
        foreach (var win in w.windows)
        {
            if (win.wall == 2) continue;
            float mid = (win.from + win.to) * 0.5f;
            int room = w.two && mid > w.P ? 1 : 0;
            if (win.wall == 3 && w.two) room = 1;
            spots.Add((room, win.wall, mid));
            spots.Add((room, win.wall, mid + 0.6f));
            spots.Add((room, win.wall, mid - 0.6f));
        }
        foreach (var (room, wall, s) in spots)
        {
            var t = Against(w, room, wall, s, 0.9f, 0.5f, ThingKind.SpinningWheel, 0.95f, "by the light");
            Used(t, 0.25f + 0.2f * w.U(280), 180f + 25f * w.H(281));
            if (Fit(w, t))
            {
                if (hh.Alone) break;
                var stool = Free(w, room, t.at - t.Front * 0.55f + t.Along * 0.1f, t.facing + 10f * w.H(282), 0.36f, 0.36f, ThingKind.Stool, Seat, "at the wheel");
                Fit(w, stool);
                break;
            }
        }
        if (w.two && w.U(283) < 0.45f)
            foreach (var (wall, s) in Walls(w, 1, 1.5f, 0.2f))
            {
                var t = Against(w, 1, wall, s, 1.5f, 1.3f, ThingKind.Loom, 1.6f, "in the chamber");
                Used(t, 0.05f, 2f * w.H(284));
                if (Fit(w, t)) break;
            }
    }

    static void Stores(Work w, CottageHousehold hh)
    {
        var want = new List<ThingKind>();
        if (hh.trade == CottageTrade.Fisher || w.c.standing != Standing.Low) want.Add(ThingKind.Barrel);
        int crocks = hh.Alone ? 0 : 1 + Mathf.FloorToInt(w.U(290) * 2f);
        for (int i = 0; i < crocks; i++) want.Add(ThingKind.Crock);
        if (hh.trade is CottageTrade.Farmer or CottageTrade.Labourer or CottageTrade.Miller) want.Add(ThingKind.Sack);
        int n = 0;
        foreach (var k in want)
        {
            n++;
            int room = w.two && w.U(300 + n) < 0.6f ? 1 : 0;
            bool done = false;
            foreach (var (wall, s) in Walls(w, room, Sizes[k].a, 0.3f))
            {
                var t = Loose(w, k, room, wall, s, room == 1 ? "kept in the chamber" : "kept by the wall", 310 + n);
                if (Fit(w, t))
                {
                    done = true;
                    if (k == ThingKind.Barrel) w.lay.worn.Add((t.at, 0.4f));
                    break;
                }
            }
            if (!done && room == 1)
                foreach (var (wall, s) in Walls(w, 0, Sizes[k].a, 0.3f))
                    if (Fit(w, Loose(w, k, 0, wall, s, "kept by the wall", 330 + n))) break;
        }
    }

    static void Chamber(Work w, CottageHousehold hh)
    {
        if (!w.two) return;
        bool inChamber(ThingKind k) => w.things.Exists(t => t.room == 1 && t.kind == k);
        if (w.doorRoom == 0)
        {
            if (!inChamber(ThingKind.BoxBed) && (w.c.standing != Standing.Low || hh.old > 0 || w.U(401) < 0.5f))
                foreach (var (wall, s) in Walls(w, 1, 1.9f, 0.15f))
                {
                    var t = UseAt(Against(w, 1, wall, s, 1.9f, 1.2f, ThingKind.BoxBed, 1.6f, "the best bed, kept for the old or a guest"));
                    if (Fit(w, t, "a bed")) break;
                }
            var bed = w.things.Find(t => t.room == 1 && t.kind == ThingKind.BoxBed);
            if (bed != null && !inChamber(ThingKind.Chest)) Chest(w, bed, 1);
            if (!inChamber(ThingKind.Stool) && !hh.Alone)
                foreach (var (wall, s) in Walls(w, 1, 0.4f, 0.3f))
                {
                    var t = Against(w, 1, wall, s, 0.36f, 0.36f, ThingKind.Stool, Seat, "left in the chamber");
                    Used(t, 0.1f + 0.3f * w.U(402), 30f * w.H(403));
                    if (Fit(w, t)) break;
                }
            return;
        }
        var work = new List<ThingKind> { ThingKind.WashTub, ThingKind.Barrel, ThingKind.Sack, ThingKind.Ladder };
        int n = 0;
        foreach (var k in work)
        {
            n++;
            foreach (var (wall, s) in Walls(w, 1, Sizes[k].a, 0.25f))
                if (Fit(w, Loose(w, k, 1, wall, s, "in the outer room", 410 + n))) break;
        }
        foreach (var (wall, s) in Walls(w, 1, 1.4f, 0.3f))
        {
            var t = Against(w, 1, wall, s, 1.4f, 0.36f, ThingKind.Bench, Seat, "a work bench in the outer room");
            Used(t, 0.05f + 0.1f * w.U(420), 5f * w.H(421));
            if (Fit(w, t)) break;
        }
    }

    static Vector2 ToLocal(InteriorCottage c, Vector2 uv) => new(c.hearthLeft ? c.thick + uv.x : c.wide - c.thick - uv.x, c.thick + uv.y);

    static void Handed(Work w)
    {
        var c = w.c;
        var lay = w.lay;
        Sync(w);
        foreach (var win in w.windows) lay.windows.Add(win);
        var door = new Vector2((w.d0 + w.d1) * 0.5f, 0.25f);
        foreach (var (at, _) in w.reach) lay.trodden.Add(new[] { ToLocal(c, door), ToLocal(c, at) });
        for (int i = 0; i < lay.worn.Count; i++) lay.worn[i] = (ToLocal(c, lay.worn[i].at), lay.worn[i].reach);
        for (int r = 0; r < (w.two ? 2 : 1); r++)
        {
            var (u0, u1, v0, v1) = w.Room(r);
            var a = ToLocal(c, new Vector2(u0, v0));
            var b = ToLocal(c, new Vector2(u1, v1));
            lay.rooms.Add((Vector2.Min(a, b), Vector2.Max(a, b)));
        }
        foreach (var t in w.things)
        {
            var uv = t.at;
            t.at = ToLocal(c, uv);
            t.use = ToLocal(c, t.use);
            t.facing = Wrap(c.hearthLeft ? t.facing : -t.facing);
            t.world = c.World(t.at);
            t.worldFacing = Wrap(t.facing + c.turn);
            if (t.lift <= 0f && t.sunk == 0f && t.high > 0.2f) t.sunk = 0.01f;
            lay.things.Add(t);
        }
    }

    public static float Wrap(float a) => Mathf.Repeat(a, 360f);

    public static (Vector2 lo, Vector2 hi) Partition(InteriorLayout lay)
    {
        var c = lay.cottage;
        var a = ToLocal(c, new Vector2(lay.partitionFrom, 0f));
        var b = ToLocal(c, new Vector2(lay.partitionTo, c.InsideDeep));
        return (Vector2.Min(a, b), Vector2.Max(a, b));
    }

    public static (Vector2 lo, Vector2 hi) Gap(InteriorLayout lay)
    {
        var c = lay.cottage;
        var a = ToLocal(c, new Vector2(lay.partitionFrom, lay.gap.x));
        var b = ToLocal(c, new Vector2(lay.partitionTo, lay.gap.y));
        return (Vector2.Min(a, b), Vector2.Max(a, b));
    }

    public static InteriorThing InFrame(InteriorLayout lay, InteriorThing t)
    {
        var c = lay.cottage;
        var at = new Vector2(c.hearthLeft ? t.at.x - c.thick : c.wide - c.thick - t.at.x, t.at.y - c.thick);
        return new InteriorThing { kind = t.kind, room = t.room, at = at, size = t.size, facing = c.hearthLeft ? t.facing : -t.facing, lift = t.lift, high = t.high, on = t.on, blocks = t.blocks, tipped = t.tipped, use = new Vector2(c.hearthLeft ? t.use.x - c.thick : c.wide - c.thick - t.use.x, t.use.y - c.thick) };
    }
}
