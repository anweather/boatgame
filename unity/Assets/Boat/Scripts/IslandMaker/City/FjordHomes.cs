using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The rooms of the fjord town's homes, laid for who lives there (FjordHousehold) with what they own (FjordThings) by the rule the hulk landing's rooms are laid by (HulkRoom: each thing against a wall where it is wanted, or as near as leaves everything still reached). A long house has a hall behind its door with the ladder and the oars in it and a room to each side; a house with its gable to the street a room in front and one behind; a small one a single room. Over them is a storey of beds, or a loft under the roof come to by a ladder through its hatch, or in the lowest cottages the roof itself, open. The walls are lined with painted boards to the sill and plain ones over it, the windows are true holes with a sill, and in one of them stands the lamp that is seen from the street. Drawn only within but for that lamp.
public sealed class FjordHomes
{
    public const string ShelfLadder = "the ladder to the sleeping shelf", MillHouse = "MillHouse";
    public const float Lined = 0.035f, Wall = 0.07f, Way = 1.26f, WayHigh = 1.98f, HallWide = 2.6f, EntryIn = 0.5f, Slab = 0.16f, LoftLeast = 2.45f, ShelfDeep = 1.92f, ShelfUp = 2.1f, ShelfLadderAside = 0.2f, ShelfClimberOut = 0.35f, ShelfClimberClear = 0.4f;
    const float In = TimberParts.Thick + Lined + 0.015f;

    sealed class Part
    {
        public string name;
        public float x0, z0, x1, z1;
        public Vector2 from;
        public HulkRoom room;
        public KitStorey lit;

        public Vector2 Middle => new((x0 + x1) * 0.5f, (z0 + z1) * 0.5f);
        public float Area => (x1 - x0) * (z1 - z0);
    }

    readonly struct Between
    {
        public readonly bool alongX;
        public readonly float at, from, to, gap;

        public Between(bool alongX, float at, float from, float to, float gap)
        {
            this.alongX = alongX;
            this.at = at;
            this.from = from;
            this.to = to;
            this.gap = gap;
        }

        public Vector2 Gap => alongX ? new Vector2(gap, at) : new Vector2(at, gap);
        public Vector2 Across => alongX ? Vector2.up : Vector2.right;
    }

    readonly KitRecipe r;
    readonly SettlementBuilding h;
    readonly FjordHousehold who;
    readonly Grown g;
    readonly float x0, z0, x1, z1, top, eaves, rise, door, wide;
    readonly bool gable;
    readonly List<TimberHole>[] holes;
    readonly TimberFace[] faces;
    readonly List<Part> low = new(), up = new();
    readonly List<Between> between = new(), over = new();
    float ceiling, floor;
    HulkLadder? ladder;
    Vector2? pipe;
    readonly HashSet<(int face, int hole)> shuttered = new();
    int beds, number;
    bool shelved;
    readonly List<float> climbedAt = new();

    static readonly Vector3 Plumb = Vector3.down;

    FjordHomes(KitRecipe r, SettlementBuilding h, FjordHousehold who, float x0, float z0, float x1, float z1, float top, float eaves, float rise, bool gable, float door, float wide, List<TimberHole>[] holes)
    {
        (this.r, this.h, this.who, this.x0, this.z0, this.x1, this.z1, this.top, this.eaves, this.rise, this.gable, this.door, this.wide, this.holes) = (r, h, who, x0, z0, x1, z1, top, eaves, rise, gable, door, wide, holes);
        g = new Grown(r) { within = true, shown = GrownShown.Whole };
        faces = TimberFace.Round(x0, z0, x1, z1);
    }

    public static bool Furnishes(SettlementBuilding h) => FjordHousehold.Of(h.household.name) != null;

    public static void Lay(KitRecipe r, SettlementBuilding h, float x0, float z0, float x1, float z1, float top, float eaves, float rise, bool gable, float door, float wide, bool two, List<TimberHole>[] holes)
    {
        var home = new FjordHomes(r, h, FjordHousehold.Of(h.household.name), x0, z0, x1, z1, top, eaves, rise, gable, door, wide, holes);
        home.Rooms(two);
    }

    public static float DoorHigh(SettlementBuilding h, float high, float rise) => Furnishes(h) && h.eaves < 4f && rise < LoftLeast && h.household.use != MillHouse ? Mathf.Min(high, 1.94f) : high;

    float Swing => -TimberParts.FirstHinge(r.seed);

    bool Lofted => floor > 0f;

    float U(int k, int salt) => RigShapes.U(who.seed, k, salt);

    float Under(Vector2 p)
    {
        float half = (gable ? x1 - x0 : z1 - z0) * 0.5f, off = gable ? Mathf.Abs(p.x - (x0 + x1) * 0.5f) : Mathf.Abs(p.y - (z0 + z1) * 0.5f);
        return eaves + rise * (1f - off / half) - 0.14f;
    }

    void Rooms(bool two)
    {
        r.Begin(KitPart.Floor, CityLooks.WornPlank);
        bool loft = !two && rise >= LoftLeast;
        ceiling = two ? top + FjordTownKit.Storey - 0.1f : loft ? eaves - 0.12f : float.NaN;
        floor = two || loft ? ceiling + Slab : 0f;
        Split();
        if (Lofted) Climb();
        if (Lofted && ladder == null)
        {
            loft = false;
            floor = 0f;
            ceiling = float.NaN;
            up.Clear();
            over.Clear();
        }
        foreach (var p in low) p.room = Roomed(p, top, Lofted ? ceiling - top : eaves + rise - 0.2f - top, Lofted ? null : q => Under(q) - top);
        float high = two ? eaves - 0.12f - floor : eaves + rise - 0.2f - floor;
        foreach (var p in up) p.room = Roomed(p, floor, high, two ? null : q => Under(q) - floor);
        Ways();
        Furnish(two, loft);
        Shutter();
        Floors(two);
        Walls(low, between, top, Lofted ? ceiling : eaves - 0.02f, false);
        if (Lofted) Walls(up, over, floor, two ? eaves - 0.1f : eaves - 0.02f, true);
        if (!Lofted || loft) Rafters(loft ? floor : top);
        foreach (var p in low.Concat(up)) Lit(p, two || !up.Contains(p));
        Lamps();
        var seen = low.Select(p => (p, p == low[0])).Concat(up.Select(p => (p, false))).ToList();
        foreach (var (p, _) in seen) HulkInside.Fill(r, g, p.room, p.lit, Plumb, who.seed + number++ * 101, true);
        foreach (var p in low.Concat(up))
            foreach (var q in p.room.placed) r.placedAt.Add((q.thing.name, new Vector3(q.On(0f, q.thing.deep + 0.3f).x, p.room.floor, q.On(0f, q.thing.deep + 0.3f).y), new Vector3(-q.In.x, 0f, -q.In.y)));
        foreach (var b in between) Passage(b, top);
        foreach (var b in over) Passage(b, floor);
        r.rooms.RemoveAll(q => !KitShell.Reached(r, q));
        if (beds < who.people) low[0].lit.wanting.Add($"{beds} places to sleep for {who.people}");
        if (ladder is { } l) HulkInside.Ladder(r, g, l, Slab, true);
    }

    void Split()
    {
        float w = x1 - x0, d = z1 - z0, a = x0 + In, b = x1 - In, c = z0 + In, e = z1 - In;
        void Add(List<Part> to, string name, float px0, float pz0, float px1, float pz1) => to.Add(new Part { name = name, x0 = px0, z0 = pz0, x1 = px1, z1 = pz1 });
        if (w >= d && w > 8.4f)
        {
            float open = wide * 1.5f + 0.14f, l = Swing < 0f ? door - open : door + open - HallWide, m = l + HallWide;
            if (l - a < 2.5f) (l, m) = (a, Mathf.Max(m, a + HallWide));
            else if (b - m < 2.5f) (l, m) = (Mathf.Min(l, b - HallWide), b);
            if (l > a) l = Past(l, -1f, 0, 2, a + 2f);
            if (m < b) m = Past(m, 1f, 0, 2, b - 2f);
            float gap = Mathf.Lerp(c, e, 0.34f);
            Add(low, "the hall", l == a ? a : l + Wall * 0.5f, c, m == b ? b : m - Wall * 0.5f, e);
            var sides = new List<(float from, float to, float at)>();
            if (l > a) sides.Add((a, l - Wall * 0.5f, l));
            if (m < b) sides.Add((m + Wall * 0.5f, b, m));
            if (sides.Count == 2 && (sides[1].to - sides[1].from > sides[0].to - sides[0].from + 0.3f || who.left)) sides.Reverse();
            foreach (var (from, to, at) in sides)
            {
                Add(low, low.Count == 1 ? "the warm room" : "the work room", from, c, to, e);
                between.Add(new Between(false, at, c, e, gap));
            }
        }
        else if (d > w && d > 8.6f)
        {
            float at = Past(c + (e - c) * 0.58f, 1f, 1, 3, e - 2f), gap = who.left ? b - 0.95f : a + 0.95f;
            Add(low, "the warm room", a, c, b, at - Wall * 0.5f);
            Add(low, "the work room", a, at + Wall * 0.5f, b, e);
            between.Add(new Between(true, at, a, b, gap));
        }
        else Add(low, "the room", a, c, b, e);
        if (!Lofted) return;
        if (d >= w && low.Count == 2 || low.Count == 1 || rise >= LoftLeast && h.eaves < 4f)
        {
            Add(up, "the loft", a, c, b, e);
            return;
        }
        var cut = between[^1];
        bool right = cut.at > door;
        Add(up, "the upper hall", right ? a : cut.at + Wall * 0.5f, c, right ? cut.at - Wall * 0.5f : b, e);
        Add(up, "the upper chamber", right ? cut.at + Wall * 0.5f : a, c, right ? b : cut.at - Wall * 0.5f, e);
        over.Add(new Between(false, cut.at, c, e, Mathf.Lerp(c, e, 0.36f)));
    }

    float Past(float at, float way, int near, int far, float last)
    {
        for (float off = 0f; off < 1.5f; off += 0.05f)
        {
            float x = at + way * off;
            if ((x - last) * way > 0f) break;
            bool free = true;
            foreach (int k in new[] { near, far })
                foreach (var o in holes[k])
                {
                    var p = faces[k].At(o.Middle, 0f, 0f);
                    if (Mathf.Abs((near == 0 ? p.x : p.z) - x) < o.wide * 0.5f + 0.17f) free = false;
                }
            if (free) return x;
        }
        return at;
    }

    void Climb()
    {
        var p = low[0];
        float rises = floor - top;
        int steps = Mathf.RoundToInt(rises / HulkLadder.Rise);
        float run = steps * HulkLadder.Run, half = HulkLadder.Wide * 0.5f + 0.06f;
        float mid = gable ? (x0 + x1) * 0.5f : (z0 + z1) * 0.5f;
        bool upright = Mathf.Abs(Under(new Vector2(x0 + 0.1f, z0 + 0.1f)) - floor) < 1.5f;
        var tries = new List<(Vector2 foot, Vector2 way, float cost)>();
        float across = p.x1 - p.x0, deep = p.z1 - p.z0;
        for (float x = p.x0 + half; x <= p.x1 - half + 0.001f; x += 0.1f)
            foreach (float s in new[] { 1f, -1f })
                for (float z = p.z0 + 0.62f; z <= p.z1 - 0.62f; z += 0.1f)
                {
                    float head = z + s * (run + 0.82f);
                    if (head < p.z0 + 0.3f || head > p.z1 - 0.2f) continue;
                    tries.Add((new Vector2(x, z), new Vector2(0f, s), Mathf.Min(x - p.x0, p.x1 - x) * 1.2f + (s > 0f ? 0f : 0.8f) + (s > 0f ? p.z1 - head : 0f) * 0.4f));
                }
        for (float z = p.z0 + half; z <= p.z1 - half + 0.001f; z += 0.1f)
            foreach (float s in new[] { 1f, -1f })
                for (float x = p.x0 + 0.62f; x <= p.x1 - 0.62f; x += 0.1f)
                {
                    float head = x + s * (run + 0.82f);
                    if (head < p.x0 + 0.3f || head > p.x1 - 0.2f) continue;
                    tries.Add((new Vector2(x, z), new Vector2(s, 0f), Mathf.Min(z - p.z0, p.z1 - z) * 1.2f + 0.3f + (s > 0f == who.left ? 0f : 0.4f)));
                }
        bool Fits(Vector2 foot, Vector2 way)
        {
            float barred = z0 + TimberParts.Thick + 1.04f * wide + 0.45f;
            var side = new Vector2(-way.y, way.x);
            for (float t = -0.55f; t <= run + 0.05f; t += 0.15f)
                foreach (float o in new[] { -half, half })
                {
                    var q = foot + way * t + side * o;
                    if (q.y < barred && Mathf.Abs(q.x - door) < wide * 0.5f + 0.5f) return false;
                    foreach (var b in between)
                        if (b.alongX ? Mathf.Abs(q.y - b.at) < 0.95f && Mathf.Abs(q.x - b.gap) < Way * 0.5f + 0.15f : Mathf.Abs(q.x - b.at) < 0.8f && Mathf.Abs(q.y - b.gap) < Way * 0.5f + 0.15f) return false;
                }
            for (float t = run * 0.45f; t <= run + 0.8f; t += 0.1f)
            {
                float climbed = Mathf.Min(1f, t / run) * rises, need = top + climbed + 1.74f;
                foreach (float o in new[] { -0.24f, 0.24f }) if (upright && Under(foot + way * t + side * o) < need) return false;
            }
            return true;
        }
        foreach (var (foot, way, _) in tries.OrderBy(t => t.cost + (upright ? Mathf.Abs((gable ? t.foot.x + t.way.x * run : t.foot.y + t.way.y * run) - mid) * 0.5f : 0f)))
            if (Fits(foot, way))
            {
                ladder = new HulkLadder(new Vector3(foot.x, top, foot.y), way, rises);
                return;
            }
    }

    HulkRoom Roomed(Part p, float y, float high, Func<Vector2, float> roof)
    {
        bool first = p == low[0];
        float lx = p.x0, hx = p.x1, lz = p.z0, hz = p.z1;
        if (roof != null)
        {
            const float knee = 0.55f;
            if (gable) { while (roof(new Vector2(lx, lz)) < knee) lx += 0.05f; while (roof(new Vector2(hx, lz)) < knee) hx -= 0.05f; }
            else { while (roof(new Vector2(lx, lz)) < knee) lz += 0.05f; while (roof(new Vector2(lx, hz)) < knee) hz -= 0.05f; }
        }
        p.from = first ? new Vector2(door, z0 + TimberParts.Thick + 1.1f) : p.Middle;
        if (up.Contains(p) && ladder is { } l) p.from = l.On(l.Long + 0.4f);
        foreach (var b in low.Contains(p) ? between : over)
        {
            if (first || p.name == "the upper hall" || p.name == "the loft") continue;
            float side = b.alongX ? Mathf.Sign(p.Middle.y - b.at) : Mathf.Sign(p.Middle.x - b.at);
            float edge = b.alongX ? side > 0f ? p.z0 : p.z1 : side > 0f ? p.x0 : p.x1;
            if (Mathf.Abs(edge - b.at) < 0.1f) p.from = b.Gap + b.Across * (side * 0.6f);
        }
        return new HulkRoom(p.name, HulkInside.Box(lx, lz, hx, hz), y, high, p.from) { roof = roof, sill = Sills(y, high), walled = true };
    }

    Func<Vector2, float> Sills(float y, float high)
    {
        var panes = new List<(Vector2 a, Vector2 b, float up)>();
        for (int k = 0; k < 4; k++)
            foreach (var o in holes[k])
            {
                if (o.y < y || o.y > y + high) continue;
                Vector3 a = faces[k].At(o.x, 0f, In), b = faces[k].At(o.Right, 0f, In);
                panes.Add((new Vector2(a.x, a.z), new Vector2(b.x, b.z), o.y - y + 0.12f));
            }
        return p =>
        {
            float least = float.MaxValue;
            foreach (var (a, b, up1) in panes)
            {
                var d = b - a;
                float t = Mathf.Clamp01(Vector2.Dot(p - a, d) / d.sqrMagnitude);
                if (Vector2.Distance(p, a + d * t) < 0.26f) least = Mathf.Min(least, up1);
            }
            return least;
        };
    }

    static bool Tried(HulkRoom room, Func<bool> put)
    {
        if (put()) return true;
        var was = room.sill;
        room.sill = null;
        bool done = put();
        room.sill = was;
        return done;
    }

    void Ways()
    {
        float leaf = z0 + TimberParts.Thick + 0.1f;
        foreach (var p in low.Concat(up)) p.room.Bar(new Vector2(door, leaf + 0.26f), Vector2.right, wide * 1.5f + 0.42f, 0.36f);
        if ((Swing < 0f ? door - low[0].x0 : low[0].x1 - door) < wide * 1.5f + 0.12f)
            foreach (var p in low.Concat(up)) p.room.Bar(new Vector2(door + Swing * wide, leaf + wide * 0.6f), Vector2.right, wide * 0.55f + 0.32f, wide * 0.6f + 0.1f);
        float from = Swing < 0f ? door - wide * 0.5f + 0.37f : door + wide * 0.5f - 0.37f - 0.66f;
        from = Mathf.Clamp(from, low[0].x0 + Wall + KitRecipe.Body + 0.03f, low[0].x1 - Wall - KitRecipe.Body - 0.03f - 0.66f);
        low[0].room.entry = new KitRoom(new Vector3(from, top, leaf + EntryIn), new Vector3(from + 0.66f, top + KitRecipe.HeadRoom + 0.02f, leaf + EntryIn + 0.7f), true);
        low[0].room.Leave(new Vector2(from + 0.33f, leaf + EntryIn + 0.35f), Vector2.right, 0.33f + KitRecipe.Body + 0.03f, 0.35f + KitRecipe.Body + 0.03f);
        low[0].room.Leave(new Vector2(door, z0 + 1f), Vector2.up, 0.85f, wide * 0.5f + 0.12f);
        low[0].room.Leave(new Vector2(door + Swing * wide, leaf + wide * 0.5f), Vector2.right, wide * 0.55f, wide * 0.5f + 0.1f);
        void Open(List<Part> parts, List<Between> walls)
        {
            foreach (var b in walls)
                foreach (var p in parts)
                    foreach (float s in new[] { -1f, 1f })
                    {
                        var at = b.Gap + b.Across * (s * 0.5f);
                        if (at.x < p.x0 || at.x > p.x1 || at.y < p.z0 || at.y > p.z1) continue;
                        p.room.Leave(at, b.Across, 0.45f, Way * 0.5f + 0.05f);
                        p.room.Use("the way through", at + b.Across * (s * 0.1f));
                    }
        }
        Open(low, between);
        Open(up, over);
        if (ladder is not { } l || up.Count == 0) return;
        HulkInside.Climb(low[0].room, up[0].room, l);
        low[0].room.Leave(l.On(l.Long + 0.4f), l.Way, 0.4f, 0.36f);
    }

    const float StowsFrom = 30f;

    bool Stowed(Part p) => low.Count > 1 && p.Area > StowsFrom && (who.living is FjordLiving.Shopkeeper or FjordLiving.Fisher or FjordLiving.Lodgers);

    void Furnish(bool two, bool loft)
    {
        if (!Lofted) Shelves();
        Part hall = low.Count > 1 && low[0].name == "the hall" ? low[0] : null, warm = hall == null ? low[0] : low[1], work = low.Count > 1 ? low[^1] : warm;
        bool small = low.Count == 1, tight = small && warm.Area < 28f, poor = h.household.standing == Standing.Low || who.living == FjordLiving.Alone;
        float s = who.left ? -1f : 1f, wx = warm.Middle.x, wz = warm.Middle.y, half = (warm.x1 - warm.x0) * 0.5f, deep = (warm.z1 - warm.z0) * 0.5f;
        Vector2 At(Part p, float x, float z) => p.Middle + new Vector2(x * s * (p.x1 - p.x0) * 0.5f, z * (p.z1 - p.z0) * 0.5f);
        var first = who.living switch { FjordLiving.Alone or FjordLiving.SheepFarmer when poor && warm.x1 - warm.x0 > 3.4f => FjordThings.Hearth(who), _ => FjordThings.Stove(who) };
        if (Tried(warm.room, () => warm.room.Put(first, small && gable ? At(warm, 0.95f, 0.1f) : At(warm, small && who.people < 9 ? (who.hand & 1) * 0.8f - 0.35f : 0f, 1f), true, false)))
        {
            var spot = warm.room.placed[^1];
            pipe = spot.On(first.name == "the stove" ? -0.02f : 0f, first.name == "the stove" ? 0.3f : 0.26f);
            if (up.Count > 0)
            {
                foreach (var p in up) if (pipe.Value.x > p.x0 && pipe.Value.x < p.x1 && pipe.Value.y > p.z0 && pipe.Value.y < p.z1) p.room.Keep(pipe.Value, Vector2.right, 0.27f, 0.27f);
            }
        }
        void Beds(Part p, int most)
        {
            var sill = p.room.sill;
            for (int pass = 0; pass < 2; pass++)
            {
                Bedded(p, most);
                p.room.sill = null;
            }
            p.room.sill = sill;
        }
        void Bedded(Part p, int most)
        {
            for (int k = 0; k < most && beds < who.people; k++)
            {
                float ceil = shelved ? 1.94f : p.room.high;
                bool close = !Lofted && who.people - beds > 2;
                if (close) ceil = 1.94f;
                int tiers = close || p.room.roof == null && ceil > 2.3f && who.people - beds > 2 && (up.Contains(p) || who.people > 8) ? 2 : 1;
                var wanted = At(p, k % 2 == 0 ? -1f : 1f, k / 2 % 2 == 0 ? 1f : -1f);
                bool low1 = up.Contains(p) && (p.room.roof != null || k % 3 == 2 && who.people - beds <= 2);
                if (low1)
                {
                    if (!p.room.Put(FjordThings.LowBed(who, number++), wanted, true, false) && !p.room.Put(FjordThings.Pallet(who), wanted, true, false)) return;
                    beds += 2;
                    continue;
                }
                if (tiers == 2 && p.room.Put(FjordThings.BoxBed(who, 2, ceil), wanted, true, false)) { beds += 4; continue; }
                if (p.room.Put(FjordThings.BoxBed(who, 1, ceil), wanted, true, false)) { beds += 2; continue; }
                if (!p.room.Put(FjordThings.LowBed(who, number++), wanted, true, false)) return;
                beds += 2;
            }
        }
        var own = FjordThings.Own(who);
        float other = tight && who.people < 9 && who.hand > 1 ? 1f : -1f;
        bool boatBed = who.own == "a bed that is a boat", byFire = who.own is "a lamb asleep by the stove" or "a second place laid for years";
        if (boatBed) beds += 2;
        if (warm.Area < 16f)
        {
            var sill = warm.room.sill;
            warm.room.sill = null;
            Bedded(warm, 1);
            warm.room.sill = sill;
        }
        if (small && Lofted && who.people > 12 || !small && !Lofted && who.people > 6) {
            Bedded(work, small ? 1 : 2);
            if (!small) Bedded(warm, 1);
        }
        if (byFire) Place(warm, own, At(warm, small ? 0.3f : 0.6f, 0.9f));
        if (!byFire || tight) Place(work, own, At(work, small ? other * 0.4f : 0f, small ? 1f : -0.2f));
        if (tight && !Lofted) Beds(warm, shelved ? 1 : 9);
        if (who.living != FjordLiving.Alone || !byFire) Place(warm, tight ? FjordThings.SmallTable(who, who.people) : FjordThings.Table(who, who.people, warm.Area > 20f ? 1.9f : 1.6f), At(warm, small ? who.hand % 2 == 0 ? -0.2f : 0.2f : -0.25f, small ? who.hand > 1 ? -0.1f : -0.45f : -0.2f), !tight, true);
        bool one = work != warm;
        foreach (var t in Works(tight)) (_, one) = (Place(work, t, At(work, small ? other * 0.95f : 0.95f, small ? 0.2f : -0.1f + 0.9f * (number++ % 3 - 1)), one), false);
        if (small && !Lofted && !tight) Beds(warm, 9);
        if (!small && beds < who.people && !boatBed) Bedded(warm, 1);
        float about = who.hand is 1 or 2 ? 1f : -1f;
        Place(warm, FjordThings.StoveBench(who), At(warm, (small ? 0.5f : -0.6f) * about, 1f), false);
        Place(warm, FjordThings.Cupboard(who), At(warm, about, small ? 0.5f * U(6, 9695) : -0.2f), false);
        Place(warm, FjordThings.Water(who), At(warm, U(7, 9695) < 0.5f ? 1f : -1f, -0.7f), false);
        var entry = hall ?? warm;
        Place(entry, FjordThings.Coats(who), new Vector2(door + 1.3f * s, z0 + 1.2f), hall != null);
        if (who.living is FjordLiving.Fisher or FjordLiving.BoatBuilder or FjordLiving.Lodgers || hall != null) Place(entry, FjordThings.Oars(who), new Vector2(door - 1.3f * s, z0 + 1.6f), false);
        if (hall != null) Place(hall, FjordThings.Stores(number++), hall.Middle + new Vector2(1f * s, 3f), false);
        foreach (var p in up) Bedded(p, 2);
        foreach (var p in up) Bedded(p, 2);
        for (int k = 0; k < 6 && beds < who.people; k++) foreach (var p in up) Beds(p, 1);
        if (work != warm) Beds(work, 6);
        Beds(warm, 4);
        if (who.people > 5 && !tight) Place(warm, FjordThings.Cradle(who), At(warm, 0.4f, -0.9f), false);
        if (work != warm && work.Area > StowsFrom)
        {
            Tried(work.room, () => work.room.Stand(Stowed(work) ? FjordThings.Goods(who, number++) : FjordThings.Table(who, 2, 1.9f), At(work, 0.1f, 0.1f), 0f, false));
            Tried(work.room, () => work.room.Put(FjordThings.StoveBench(who), At(work, 0.3f, 1f), true, false));
            if (work.Area > 45f && who.living == FjordLiving.Shopkeeper) Tried(work.room, () => work.room.Stand(FjordThings.Goods(who, number++), At(work, -0.45f, 0.5f), 90f, false));
        }
        foreach (var p in low.Concat(up))
        {
            int more = Mathf.Clamp((int)(p.Area / 9f) - (up.Contains(p) ? 1 : 0), 0, 5);
            for (int k = 0; k < more; k++)
            {
                var wanted = At(p, k % 2 == 0 ? 1f : -1f, 0.8f - 0.5f * k);
                Place(p, (((number++ + who.seed) % 4 + 4) % 4) switch { 0 => FjordThings.WallShelf(who, k), 1 => FjordThings.Hanging(who, k), 2 => FjordThings.Stool(who), _ => low.Contains(p) ? FjordThings.Firewood(k) : FjordThings.Stool(who) }, wanted, false);
            }
        }
        foreach (var p in up)
        {
            Place(p, FjordThings.Chest(who, number++), At(p, 0f, -1f), false);
            Place(p, up.Count > 1 && p == up[1] ? FjordThings.SpinningWheel(who) : FjordThings.Chest(who, number++), At(p, 0.4f, 0.8f), false);
            if (p.room.roof == null) Place(p, FjordThings.Fleeces(who), At(p, -0.2f, -1f), false);
        }
        if (work != warm) Place(work, FjordThings.Chest(who, number++), At(work, -0.6f, 1f), false);
        if (work != warm) Place(work, FjordThings.Stores(number++), At(work, -1f, -1f), false);
    }

    void Shelves()
    {
        float along0 = gable ? z0 : x0, along1 = gable ? z1 : x1, mid = gable ? (x0 + x1) * 0.5f : (z0 + z1) * 0.5f;
        float deck = Mathf.Min(top + ShelfUp, eaves + 0.1f);
        if (Under(new Vector2((x0 + x1) * 0.5f, (z0 + z1) * 0.5f)) - deck < 1.05f) return;
        float reach = 0f;
        while (Under(gable ? new Vector2(mid + reach, z0) : new Vector2(x0, mid + reach)) - deck > 0.5f) reach += 0.05f;
        int side = Mathf.Clamp((int)(2f * reach / 0.54f), 1, 6);
        foreach (float s in gable ? new[] { 1f } : who.left ? new[] { -1f, 1f } : new[] { 1f, -1f })
        {
            if (beds >= who.people - (low.Count > 1 ? 3 : 1) || beds > 0 && who.people - beds < 3) return;
            float wall = s < 0f ? along0 + In : along1 - In, edge = wall - s * ShelfDeep;
            if (!gable && Mathf.Abs(edge - door) < wide * 0.5f + 0.2f) continue;
            var p = low.OrderBy(q => Mathf.Abs((gable ? q.Middle.y : q.Middle.x) - wall)).First();
            if (p.name == "the hall" || low.Count > 1 && p.x1 - p.x0 < 4.6f) continue;
            float hand = gable && U(7, 9693) < 0.5f ? 1f : -1f, foot = mid + hand * ShelfLadderAside;
            Vector2 P(float u, float v) => gable ? new Vector2(v, u) : new Vector2(u, v);
            var before = p.room.roof;
            float under = deck - top - 0.13f;
            p.room.roof = q => s * ((gable ? q.y : q.x) - edge) > -0.05f ? Mathf.Min(under, before(q)) : before(q);
            p.room.Keep(P(edge - s * 0.2f, foot), P(s, 0f), 0.24f, 0.27f);
            p.room.Leave(P(edge - s * 0.75f, foot), P(s, 0f), 0.3f, 0.3f);
            p.room.Use(ShelfLadder, P(edge - s * 0.74f, foot));
            climbedAt.Add(edge - s * ShelfClimberOut - along0);
            Shelve(p, s, edge, wall, deck, mid, foot, reach, side);
            beds += side;
            shelved = true;
        }
    }

    void Shelve(Part p, float s, float edge, float wall, float deck, float mid, float foot, float reach, int sleepers)
    {
        float a = Mathf.Min(edge, wall + s * 0.02f), b = Mathf.Max(edge, wall + s * 0.02f), v0 = (gable ? x0 : z0) + TimberParts.Thick + 0.02f, v1 = (gable ? x1 : z1) - TimberParts.Thick - 0.02f;
        void Slab(string look, float u0, float u1, float y0, float y1, float w0, float w1)
        {
            if (gable) Board(look, w0, y0, u0, w1, y1, u1);
            else Board(look, u0, y0, w0, u1, y1, w1);
        }
        int n = Mathf.RoundToInt((v1 - v0) / 0.32f);
        for (int k = 0; k < n; k++) Slab(k % 3 == 1 ? CityLooks.FreshPlank : CityLooks.WornPlank, a, b, deck - 0.045f, deck, Mathf.Lerp(v0, v1, k / (float)n) + 0.003f, Mathf.Lerp(v0, v1, (k + 1f) / n) - 0.003f);
        foreach (float u in new[] { edge + s * 0.06f, wall - s * 0.5f }) Slab(CityLooks.DarkWood, u - 0.05f, u + 0.05f, deck - 0.125f, deck - 0.045f, v0, v1);
        Slab(who.wood, Mathf.Min(edge, edge - s * 0.03f), Mathf.Max(edge, edge - s * 0.03f), deck - 0.13f, deck + 0.1f, v0, v1);
        var way = gable ? new Vector3(0f, 0f, -s) : new Vector3(-s, 0f, 0f);
        var across = new Vector3(-way.z, 0f, way.x);
        g.at = (gable ? new Vector3(mid, deck, wall) : new Vector3(wall, deck, mid)) + way * (ShelfDeep * 0.5f);
        g.turn = Quaternion.LookRotation(across, Vector3.up);
        if (Vector3.Dot(g.turn * Vector3.right, way) < 0f) g.turn = Quaternion.LookRotation(-across, Vector3.up);
        var c = new HulkCraft(g, r, new KitStorey(), p.room, Plumb, who.seed);
        FjordThings.Row(c, who, ShelfDeep - 0.14f, reach, sleepers);
        g.turn = Quaternion.identity;
        g.at = Vector3.zero;
        Vector3 At(float u, float y, float v) => gable ? new Vector3(v, y, u) : new Vector3(u, y, v);
        Vector3 low0 = At(edge - s * 0.4f, top, foot), high0 = At(edge - s * 0.045f, deck + 0.42f, foot), side = At(0f, 0f, 1f);
        foreach (float d in new[] { -0.2f, 0.2f }) c.Spar(CityLooks.WornPlank, low0 + side * d, high0 + side * d, 0.05f, 6);
        var treads = new List<Vector3> { new(low0.x, top, low0.z) };
        int rungs = Mathf.RoundToInt((deck - top) / 0.27f);
        for (int k = 1; k < rungs; k++)
        {
            var at = Vector3.Lerp(low0, high0, (k * (deck - top) / rungs) / (high0.y - low0.y));
            c.Spar(CityLooks.FreshPlank, at - side * 0.22f, at + side * 0.22f, 0.034f, 6);
            treads.Add(at);
        }
        treads.Add(At(edge + s * 0.3f, deck, foot));
        r.climbs.Add(new KitClimb(ShelfLadder, treads, true));
    }

    IEnumerable<HulkThing> Works(bool tight) => (who.living switch
    {
        FjordLiving.Fisher => new[] { FjordThings.Nets(who), FjordThings.Stores(3) },
        FjordLiving.Lodgers => new[] { FjordThings.SeaBags(who), FjordThings.Washtub(who) },
        FjordLiving.Smith => new[] { FjordThings.Smithing(who), FjordThings.Stores(1) },
        FjordLiving.BoatBuilder => new[] { FjordThings.Carpentry(who) },
        FjordLiving.Shopkeeper => new[] { FjordThings.Counter(who) },
        FjordLiving.Priest => new[] { FjordThings.Desk(who) },
        FjordLiving.SheepFarmer => new[] { FjordThings.Loom(who), FjordThings.Cheeses(who), FjordThings.Fleeces(who), FjordThings.SpinningWheel(who) },
        _ => new[] { FjordThings.Carving(who) },
    }).Take(tight ? 1 : 9);

    bool Place(Part p, HulkThing t, Vector2 wanted, bool must = true, bool stands = false)
    {
        float turn = p.x1 - p.x0 > p.z1 - p.z0 ? 0f : 90f;
        if (stands ? p.room.Stand(t, wanted, turn, false) : p.room.Put(t, wanted, true, false)) return true;
        if (stands) t = FjordThings.SmallTable(who, who.people);
        if (!stands && !must) return false;
        if (Tried(p.room, () => p.room.Put(t, wanted, true, false))) return true;
        if (must) p.room.left.Add($"{p.name}: {t.name}");
        return false;
    }

    void Board(string look, float ax, float ay, float az, float bx, float by, float bz)
    {
        if (bx - ax < 0.01f || by - ay < 0.004f || bz - az < 0.01f) return;
        bool was = r.Within;
        r.Within = true;
        r.Box(look, new Vector3(ax, ay, az), new Vector3(bx, by, bz));
        r.Within = was;
    }

    (float ax, float az, float bx, float bz)? Hatch()
    {
        if (ladder is not { } l || up.Count == 0) return null;
        Vector2 a = l.On(l.HoleFrom, -HulkLadder.Wide * 0.5f - 0.03f), b = l.On(l.Long + 0.03f, HulkLadder.Wide * 0.5f + 0.03f);
        return (Mathf.Min(a.x, b.x), Mathf.Min(a.y, b.y), Mathf.Max(a.x, b.x), Mathf.Max(a.y, b.y));
    }

    void Floors(bool two)
    {
        float t = TimberParts.Thick, ax = x0 + t, bx = x1 - t, az = z0 + t, bz = z1 - t;
        Board(CityLooks.WornPlank, ax, top - 0.03f, az, bx, top, bz);
        if (Lofted)
        {
            void Sheet(string look, float y0, float y1)
            {
                if (Hatch() is not { } o)
                {
                    Board(look, ax, y0, az, bx, y1, bz);
                    return;
                }
                Board(look, ax, y0, az, bx, y1, o.az);
                Board(look, ax, y0, o.bz, bx, y1, bz);
                Board(look, ax, y0, o.az, o.ax, y1, o.bz);
                Board(look, o.bx, y0, o.az, bx, y1, o.bz);
            }
            Sheet(CityLooks.FreshPlank, ceiling + 0.02f, ceiling + 0.05f);
            Sheet(CityLooks.WornPlank, floor - 0.03f, floor);
            Beams(ceiling + 0.02f, ceiling - 0.15f, Hatch());
        }
        if (two)
        {
            Board(CityLooks.FreshPlank, ax, eaves - 0.1f, az, bx, eaves - 0.07f, bz);
            Beams(eaves - 0.1f, eaves - 0.24f, null);
        }
        foreach (var p in low.Where(p => p.name != "the hall"))
        {
            if (p.Area < 11f || p == low[^1] && Stowed(p)) continue;
            var c = new HulkCraft(g, r, new KitStorey(), p.room, Plumb, who.seed);
            float wide1 = Mathf.Min(2.4f, (p.x1 - p.x0) * 0.5f), deep1 = Mathf.Min(1.9f, (p.z1 - p.z0) * 0.42f);
            g.at = new Vector3(p.Middle.x, top, p.Middle.y);
            FjordThings.Rug(c, who, wide1, deep1);
            g.at = Vector3.zero;
        }
    }

    void Beams(float y1, float y0, (float ax, float az, float bx, float bz)? hole)
    {
        float t = TimberParts.Thick, ax = x0 + t, bx = x1 - t, az = z0 + t, bz = z1 - t;
        bool acrossX = bx - ax < bz - az;
        float from = acrossX ? az : ax, to = acrossX ? bz : bx;
        int n = Mathf.Max(2, Mathf.RoundToInt((to - from) / 1.3f));
        for (int k = 1; k < n; k++)
        {
            float m = Mathf.Lerp(from, to, k / (float)n);
            void Beam(float a, float b)
            {
                if (b - a < 0.1f) return;
                if (acrossX) Board(CityLooks.DarkWood, a, y0, m - 0.08f, b, y1, m + 0.08f);
                else Board(CityLooks.DarkWood, m - 0.08f, y0, a, m + 0.08f, y1, b);
            }
            float a0 = acrossX ? ax : az, b0 = acrossX ? bx : bz;
            if (hole is { } o && (acrossX ? m > o.az - 0.12f && m < o.bz + 0.12f : m > o.ax - 0.12f && m < o.bx + 0.12f))
            {
                Beam(a0, (acrossX ? o.ax : o.az) - 0.02f);
                Beam((acrossX ? o.bx : o.bz) + 0.02f, b0);
            }
            else Beam(a0, b0);
        }
    }

    static List<(float a, float b)> Clear(float a, float b, IEnumerable<(float a, float b)> cuts)
    {
        var all = new List<(float a, float b)> { (a, b) };
        foreach (var (p, q) in cuts)
            all = all.SelectMany(s => q <= s.a || p >= s.b ? new[] { s } : new[] { (s.a, Mathf.Max(s.a, p)), (Mathf.Min(s.b, q), s.b) }).Where(s => s.Item2 - s.Item1 > 0.004f).ToList();
        return all;
    }

    IEnumerable<TimberHole> Seen(int k, float y0, float y1) => holes[k].Where(o => o.y > y0 - 0.05f && o.Top < y1 + 0.05f);

    void Walls(List<Part> parts, List<Between> walls, float y0, float y1, bool upper)
    {
        for (int k = 0; k < 4; k++)
        {
            var f = faces[k];
            var cut = Seen(k, y0, y1 + (upper && rise > 0f && !(y1 > eaves - 0.05f && Under(new Vector2(x0, z0)) > y1 + 0.5f) ? 0f : 0f)).ToList();
            foreach (var p in parts)
            {
                (float a, float b, bool on) = k switch
                {
                    0 => (p.x0 - x0, p.x1 - x0, p.z0 < z0 + 0.3f), 1 => (p.z0 - z0, p.z1 - z0, p.x1 > x1 - 0.3f),
                    2 => (x1 - p.x1, x1 - p.x0, p.z1 > z1 - 0.3f), _ => (z1 - p.z1, z1 - p.z0, p.x0 < x0 + 0.3f),
                };
                if (!on) continue;
                float sill = cut.Count > 0 ? cut.Min(o => o.y) : y0 + 0.95f, dado = Mathf.Clamp(sill - 0.06f, y0 + 0.6f, y0 + 1.05f);
                if (dado > y1 - 0.2f) dado = y1;
                var door0 = k == 0 && !upper ? new TimberHole(door - x0, top, wide + 0.02f, FjordTownKit.DoorHigh) : (TimberHole?)null;
                float doorTop = holes[4][0].Top;
                a -= 0.02f;
                b += 0.02f;
                void Row(string look, float from, float to)
                {
                    if (to - from < 0.01f) return;
                    var blocks = cut.Where(o => o.y < to - 0.005f && o.Top > from + 0.005f).Select(o => (o.x, o.Right)).ToList();
                    if (door0 is { } d && from < doorTop) blocks.Add((d.x, d.Right));
                    foreach (var (p0, q0) in Clear(a, b, blocks)) f.Box(r, look, p0, q0, from, to, TimberParts.Thick, TimberParts.Thick + Lined);
                }
                r.Within = true;
                string low1 = upper ? CityLooks.StoodWorn : p.name == "the hall" ? CityLooks.StoodOld : who.dado, high = upper ? CityLooks.StoodWorn : p.name == "the hall" ? CityLooks.StoodWorn : who.wall;
                var levels = new List<float> { y0, dado, y1 };
                foreach (var o in cut) levels.AddRange(new[] { o.y, o.Top });
                if (door0 != null) levels.Add(doorTop);
                levels = levels.Where(y => y >= y0 && y <= y1).Distinct().OrderBy(y => y).ToList();
                for (int i = 1; i < levels.Count; i++) Row(levels[i] <= dado + 0.001f ? low1 : high, levels[i - 1], levels[i]);
                foreach (var (p0, q0) in Clear(a, b, cut.Where(o => o.y < dado + 0.05f).Select(o => (o.x, o.Right)).Concat(door0 is { } dd ? new[] { (dd.x, dd.Right) } : Array.Empty<(float, float)>()))) if (!upper) f.Box(r, who.wood, p0, q0, dado - 0.02f, dado + 0.05f, TimberParts.Thick + Lined, TimberParts.Thick + Lined + 0.025f);
                foreach (var (p0, q0) in Clear(a, b, door0 is { } de ? new[] { (de.x, de.Right) } : Array.Empty<(float, float)>())) f.Box(r, upper ? CityLooks.OldPlank : who.wood, p0, q0, y0, y0 + 0.11f, TimberParts.Thick + Lined, TimberParts.Thick + Lined + 0.014f);
                r.Within = false;
            }
            r.Within = true;
            foreach (var o in cut) Reveal(f, o);
            r.Within = false;
        }
        foreach (var b in walls) Partition(b, y0, y1, upper);
    }

    static bool Climbed(HulkLadder l, Vector2 p, float up)
    {
        var d = p - l.On(0f);
        float along = Vector2.Dot(d, l.Way);
        return Mathf.Abs(Vector2.Dot(d, l.Side)) < HulkLadder.Wide * 0.5f + 0.1f && along > -0.1f && along < l.Long + 0.1f && l.foot.y + along * (l.head.y - l.foot.y) / l.Long > up - 0.5f;
    }

    void Shutter()
    {
        for (int k = 0; k < 4; k++)
            for (int i = 0; i < holes[k].Count; i++)
            {
                var o = holes[k][i];
                Vector3 a = faces[k].At(o.x, 0f, In), b = faces[k].At(o.Right, 0f, In), into = faces[k].At(0f, 0f, 1f) - faces[k].At(0f, 0f, 0f);
                int hid = 0;
                for (int n = -1; n <= 1; n++)
                {
                    var at = Vector3.Lerp(a, b, 0.5f) + (b - a).normalized * (0.17f * n);
                    bool Behind(Vector3 p) => low.Concat(up).Any(q => o.y > q.room.floor - 0.1f && o.y < q.room.floor + q.room.high && q.room.placed.Any(t =>
                    {
                        var d = new Vector2(p.x, p.z) - t.On(0f, t.thing.deep * 0.5f);
                        return q.room.floor + t.thing.high > o.y + o.high * 0.5f - 0.1f && Mathf.Abs(Vector2.Dot(d, t.Along)) < t.thing.wide * 0.5f + 0.12f && Mathf.Abs(Vector2.Dot(d, t.In)) < t.thing.deep * 0.5f + 0.05f;
                    })) || pipe is { } s && Mathf.Abs(p.x - s.x) < 0.27f && Mathf.Abs(p.z - s.y) < 0.27f && o.y > top + 1.8f || ladder is { } l && o.y < floor && Climbed(l, new Vector2(p.x, p.z), o.y);
                    if (new[] { 0.05f, 0.2f, 0.35f, 0.5f }.Any(z => Behind(at + into * z))) hid++;
                }
                if (hid < 1) continue;
                shuttered.Add((k, i));
                r.Begin(KitPart.Screen, CityLooks.OldPlank);
                faces[k].Box(r, CityLooks.OldPlank, o.x, o.Right, o.y, o.Top, TimberParts.GlassIn + 0.012f, TimberParts.GlassIn + 0.04f);
            }
        r.Begin(KitPart.Floor, CityLooks.WornPlank);
    }

    void Reveal(TimberFace f, TimberHole o)
    {
        const float from = TimberParts.GlassIn + 0.005f, back = TimberParts.Thick + Lined;
        string look = CityLooks.WhiteBoard;
        foreach (float s in new[] { -1f, 1f })
        {
            float e = s < 0f ? o.x : o.Right;
            f.Box(r, look, s < 0f ? e - 0.012f : e - 0.008f, s < 0f ? e + 0.008f : e + 0.012f, o.y, o.Top, from, back);
            f.Box(r, look, s < 0f ? e - 0.075f : e, s < 0f ? e : e + 0.075f, o.y - 0.02f, o.Top + 0.075f, back, back + 0.02f);
        }
        f.Box(r, look, o.x, o.Right, o.Top - 0.008f, o.Top + 0.012f, from, back);
        f.Box(r, look, o.x, o.Right, o.Top, o.Top + 0.075f, back, back + 0.02f);
        f.Box(r, look, o.x - 0.1f, o.Right + 0.1f, o.y - 0.035f, o.y + 0.006f, from, back + 0.1f);
    }

    void Partition(Between b, float y0, float y1, bool upper)
    {
        float lo = b.gap - Way * 0.5f, hi = b.gap + Way * 0.5f, head = y0 + WayHigh, half = Wall * 0.5f, dado = y0 + 0.95f;
        void Slab(string look, float from, float to, float a, float c, float n0, float n1)
        {
            if (b.alongX) Board(look, from, a, b.at + n0, to, c, b.at + n1);
            else Board(look, b.at + n0, a, from, b.at + n1, c, to);
        }
        foreach (float s in new[] { -1f, 1f })
        {
            var side = b.Gap + b.Across * (s * 0.4f);
            var p = (upper ? up : low).First(q => side.x > q.x0 - 0.05f && side.x < q.x1 + 0.05f && side.y > q.z0 - 0.05f && side.y < q.z1 + 0.05f);
            bool plain = upper || p.name == "the hall";
            string low1 = upper ? CityLooks.StoodWorn : plain ? CityLooks.StoodOld : who.dado, high = plain ? CityLooks.StoodWorn : who.wall;
            float n0 = s < 0f ? -half : 0f, n1 = s < 0f ? 0f : half;
            foreach (var (from, to) in new[] { (b.from - 0.03f, lo), (hi, b.to + 0.03f) })
            {
                Slab(low1, from, to, y0, dado, n0, n1);
                Slab(high, from, to, dado, y1, n0, n1);
                if (!plain) Slab(who.wood, from, to, dado - 0.02f, dado + 0.05f, s < 0f ? -half - 0.02f : half, s < 0f ? -half : half + 0.02f);
            }
            Slab(high, lo, hi, head, y1, n0, n1);
        }
        foreach (var (from, to) in new[] { (lo - 0.07f, lo + 0.02f), (hi - 0.02f, hi + 0.07f) }) Slab(who.wood, from, to, y0, head + 0.07f, -half - 0.03f, half + 0.03f);
        Slab(who.wood, lo, hi, head - 0.02f, head + 0.07f, -half - 0.03f, half + 0.03f);
    }

    void Rafters(float from)
    {
        float along = gable ? z1 - z0 : x1 - x0, across = gable ? x1 - x0 : z1 - z0, half = across * 0.5f, a = Mathf.Atan2(rise, half) * Mathf.Rad2Deg, slope = Mathf.Sqrt(half * half + rise * rise);
        int n = Mathf.Max(2, Mathf.RoundToInt(along / 1.25f));
        bool was = r.Within;
        r.Within = true;
        Vector3 P(float u, float y, float v) => gable ? new Vector3(x0 + v, y, z0 + u) : new Vector3(x0 + u, y, z0 + v);
        for (int k = 0; k <= n; k++)
        {
            float u = Mathf.Clamp(along * k / n, 0.24f, along - 0.24f);
            foreach (float s in new[] { -1f, 1f })
            {
                var mid = P(u, eaves + rise * 0.5f - 0.1f, half + s * half * 0.5f);
                r.Add(SolidShape.Box, CityLooks.DarkWood, mid, gable ? new Vector3(slope - 0.2f, 0.13f, 0.1f) : new Vector3(0.1f, 0.13f, slope - 0.2f), gable ? Quaternion.Euler(0f, 0f, -s * a) : Quaternion.Euler(s * a, 0f, 0f));
            }
            if (!Lofted && k > 0 && k < n && !climbedAt.Exists(c => Mathf.Abs(c - u) < ShelfClimberClear)) r.Add(SolidShape.Box, CityLooks.DarkWood, P(u, eaves - 0.02f, half), gable ? new Vector3(across - 0.3f, 0.15f, 0.13f) : new Vector3(0.13f, 0.15f, across - 0.3f), Quaternion.identity);
        }
        foreach (float s in new[] { -1f, 1f })
        {
            var mid = P(along * 0.5f, eaves + rise * 0.5f - 0.035f, half + s * half * 0.5f);
            r.Add(SolidShape.Box, CityLooks.FreshPlank, mid, gable ? new Vector3(slope - 0.06f, 0.02f, along - 0.3f) : new Vector3(along - 0.3f, 0.02f, slope - 0.06f), gable ? Quaternion.Euler(0f, 0f, -s * a) : Quaternion.Euler(s * a, 0f, 0f));
        }
        r.Within = was;
        foreach (int k in gable ? new[] { 0, 2 } : new[] { 1, 3 }) Gable(faces[k], k, Mathf.Max(from, eaves - 0.03f));
    }

    void Gable(TimberFace f, int k, float y0)
    {
        float half = f.length * 0.5f, z = TimberParts.Thick + 0.012f, y1 = eaves + rise;
        float Roof(float x) => eaves + rise * (1f - Mathf.Abs(x - half) / half) - 0.05f;
        var cut = holes[k].Where(o => o.y > eaves - 0.05f).ToList();
        var at = new List<float> { 0.12f, half, f.length - 0.12f };
        foreach (var o in cut) at.AddRange(new[] { o.x, o.Right });
        for (float x = 0.5f; x < f.length - 0.2f; x += 0.5f) at.Add(x);
        at = at.Where(x => x >= 0.12f && x <= f.length - 0.12f).Distinct().OrderBy(x => x).ToList();
        void Piece(float a, float b, float lowest, float ya, float yb)
        {
            if (Mathf.Max(ya, yb) - lowest < 0.01f) return;
            ya = Mathf.Max(ya, lowest);
            yb = Mathf.Max(yb, lowest);
            g.Facet(f.At(a, lowest, z), f.At(b, lowest, z), f.At(b, yb, z), CityLooks.FreshPlank);
            g.Facet(f.At(a, lowest, z), f.At(b, yb, z), f.At(a, ya, z), CityLooks.FreshPlank);
        }
        for (int i = 1; i < at.Count; i++)
        {
            float a = at[i - 1], b = at[i], m = (a + b) * 0.5f, y = y0;
            if (b - a < 0.005f) continue;
            foreach (var o in cut.Where(o => m > o.x && m < o.Right))
            {
                Piece(a, b, y, Mathf.Min(o.y, Roof(a)), Mathf.Min(o.y, Roof(b)));
                y = o.Top;
            }
            if (y < y1) Piece(a, b, y, Roof(a), Roof(b));
        }
        r.Within = true;
        foreach (var o in cut) Reveal(f, o);
        r.Within = false;
    }

    void Lit(Part p, bool lined)
    {
        var room = p.room;
        float roofed = room.roof == null ? room.high : eaves + rise - room.floor;
        float Out(float at, float outer, float way) => Mathf.Abs(at - outer) < In + 0.05f ? outer - way * 0.02f : at + way * Wall * 0.5f;
        var l = new KitStorey { lo = new Vector3(Out(p.x0, x0, -1f), room.floor - 0.02f, Out(p.z0, z0, -1f)), hi = new Vector3(Out(p.x1, x1, 1f), room.floor + roofed + (room.roof == null ? 0.05f : 0f), Out(p.z1, z1, 1f)) };
        if (room.roof != null && up.Contains(p))
        {
            l.lo = new Vector3(room.edge.Min(q => q.x) - 0.02f, l.lo.y, room.edge.Min(q => q.y) - 0.02f);
            l.hi = new Vector3(room.edge.Max(q => q.x) + 0.02f, l.hi.y, room.edge.Max(q => q.y) + 0.02f);
        }
        if (p == low[0]) l.doors.Add(new Vector3(door, top + 1.1f, z0 + 0.1f));
        foreach (var b in low.Contains(p) ? between : over)
        {
            var at = b.Gap;
            if (at.x > p.x0 - 0.2f && at.x < p.x1 + 0.2f && at.y > p.z0 - 0.2f && at.y < p.z1 + 0.2f && l.doors.Count < 2) l.doors.Add(new Vector3(at.x, room.floor + 1.1f, at.y));
        }
        if (l.doors.Count == 0 && ladder is { } climb) l.doors.Add(new Vector3(climb.head.x, room.floor + 0.2f, climb.head.z));
        for (int k = 0; k < 4; k++)
            foreach (var o in holes[k].Where((_, i) => !shuttered.Contains((k, i))))
            {
                if (o.y < room.floor || o.Top > room.floor + roofed + 0.1f) continue;
                if (k == 0 && o.y < top + 1.9f && Mathf.Abs(o.Middle - (door - x0) - Swing * wide) < wide * 0.5f + 0.17f) continue;
                var at = faces[k].At(o.Middle, (o.y + o.Top) * 0.5f, TimberParts.Thick + Lined);
                if (at.x < p.x0 - 0.1f || at.x > p.x1 + 0.1f || at.z < p.z0 - 0.1f || at.z > p.z1 + 0.1f) continue;
                l.Open((at, Mathf.Clamp(0.95f * Mathf.Sqrt(o.wide * o.high), 0.4f, 1.1f)));
            }
        p.lit = l;
        r.storeys.Add(l);
    }

    void Lamps()
    {
        foreach (var p in low.Concat(up))
        {
            bool roofed = p.room.roof != null;
            var at = p.Middle;
            var table = p.room.placed.FirstOrDefault(q => q.thing != null && (q.thing.name.Contains("table") || q.thing.name.Contains("place laid")));
            if (table.thing != null) at = table.On(0f, table.thing.deep * 0.5f);
            else if (ladder is { } l && p == low[0] && low.Count > 1) at = new Vector2(door, Mathf.Lerp(p.z0, p.z1, 0.42f));
            var c = new HulkCraft(g, r, p.lit, p.room, Plumb, 1);
            float hook = roofed ? Mathf.Min(Under(at) - 0.05f, p.room.floor + 2.75f) : p.room.floor + p.room.high - 0.16f;
            float drop = Mathf.Max(0.03f, hook - p.room.floor - 2.22f);
            if (roofed && Under(at) > hook + 0.12f) c.Rope(new Vector3(at.x, Under(at), at.y), new Vector3(at.x, hook, at.y), 0f, 0.012f);
            c.Lamp(new Vector3(at.x, hook, at.y), drop, 0.1f, true, 2.4f);
        }
        var warm = low.Count > 1 && low[0].name == "the hall" ? low[1] : low[0];
        int hung = 0;
        foreach (var (u, v) in new[] { (0.24f, 0.3f), (0.76f, 0.74f), (0.74f, 0.26f), (0.28f, 0.72f) })
        {
            var at = new Vector2(Mathf.Lerp(warm.x0, warm.x1, u), Mathf.Lerp(warm.z0, warm.z1, v));
            if (hung == 2 || ladder is { } l && Vector2.Distance(l.On(l.Long * 0.7f), at) < 1.5f || warm.room.placed.Any(q => q.thing.high > 1.75f && Vector2.Distance(q.On(0f, q.thing.deep * 0.5f), at) < 1.1f)) continue;
            float y = Lofted ? ceiling - 0.13f : Mathf.Min(Under(at) - 0.05f, eaves - 0.08f);
            if (y - top < 2.2f && !Lofted) y = Mathf.Min(Under(at) - 0.06f, top + 2.5f);
            FjordThings.Hangs(new HulkCraft(g, r, warm.lit, warm.room, Plumb, who.seed), who, new Vector3(at.x, y, at.y), hung++);
        }
        if (pipe is { } stack)
        {
            float from = Lofted ? floor : float.NaN, to = eaves + rise * 0.98f;
            if (Lofted && up.Count > 0) Board(CityLooks.OldLimewash, stack.x - 0.25f, from, stack.y - 0.25f, stack.x + 0.25f, Mathf.Min(up[0].room.roof == null ? eaves - 0.1f : Under(stack) + 0.05f, to), stack.y + 0.25f);
        }
        Beacon();
    }

    void Beacon()
    {
        TimberHole? o = null;
        int face = 0;
        foreach (int k in new[] { 0, 3, 1, 2 })
        {
            if (o != null) break;
            face = k;
            o = holes[k].Where((_, i) => !shuttered.Contains((k, i))).Where(q => q.y < top + 1.6f && q.y > top + 0.3f).OrderByDescending(q => (k == 0 ? Mathf.Abs(q.Middle - (door - x0)) : 0f) + U((int)(q.x * 10f), 9691)).Cast<TimberHole?>().FirstOrDefault();
        }
        var at = new Vector3(door - Swing * 0.78f, top + 1.45f, z0 - 0.24f);
        if (o is { } w) at = faces[face].At(w.Middle + w.wide * 0.2f, w.y + 0.006f, TimberParts.Thick + 0.05f);
        else
        {
            r.Begin(KitPart.Screen, who.wood);
            r.Box(who.wood, at - new Vector3(0.1f, 0.03f, 0.09f), at + new Vector3(0.1f, 0f, 0.26f));
        }
        FjordThings.SillLamp(r, new Grown(r) { shown = GrownShown.Whole }, at);
        r.Glow(SolidShape.Round, CityLooks.OiledLamp, at + Vector3.up * 0.2f, new Vector3(0.24f, 0.3f, 0.24f), Quaternion.identity);
        (low.Count > 1 && at.x > low[1].x0 && at.x < low[1].x1 ? low[1] : low.OrderBy(p => (p.Middle - new Vector2(at.x, at.z)).magnitude).First()).lit.small.Add((at + new Vector3(0f, 0.25f, 0.25f), 0.8f, CityLooks.OiledLamp));
    }

    void Passage(Between b, float y)
    {
        float half = Way * 0.5f - KitRecipe.Body - 0.025f;
        var lo = b.alongX ? new Vector3(b.gap - half, y, b.at - 0.6f) : new Vector3(b.at - 0.6f, y, b.gap - half);
        var hi = b.alongX ? new Vector3(b.gap + half, y + KitRecipe.HeadRoom + 0.02f, b.at + 0.6f) : new Vector3(b.at + 0.6f, y + KitRecipe.HeadRoom + 0.02f, b.gap + half);
        r.Room(lo, hi);
    }
}
