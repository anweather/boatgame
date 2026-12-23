using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The kinds of building of the chalk quarter (docs/design/cities/chalk/architecture.md; the study's kinds.md), each a building kit recipe made from the plan's building and the ground under it: the flint house (gable or long side to the street, two or three floors, its shop front if it has a trade, its upper floors out over the street), the row cottage (one low room and a loft under a deep thatch), the wool store (oak boards on sarsen staddles, its hoist over the street), the cloth works (a stone floor below and an open drying gallery above: the loom house and the dye house) and the wool hall; and the yard's and the edge's own: the mould loft, the open shed (tar house, smithy), the windmill and the watch tower. The front, z = 0, is on the street; y = 0 is the building's own floor. What stands in the rooms is ChalkRooms'.
public static class ChalkQuarterKit
{
    public const string Id = "chalk", House = "flint house", Cottage = "row cottage", Store = "wool store", Works = "cloth works", Hall = "great wool hall", Loft = "mould loft", Shed = "yard shed", Mill = "post mill", Tower = "watch tower";
    public static readonly string[] Kinds = { House, Cottage, Store, Works, Hall, Loft, Shed, Mill, Tower };
    public const float Storey = 2.62f, FloorThick = 0.14f, DoorHigh = 2.06f, StairWide = 0.86f, StairRun = 2.75f, Jetty = 0.38f;

    const string White = ChalkParts.White, Flint = ChalkParts.Flint, Sarsen = ChalkParts.Sarsen, Oak = ChalkParts.Oak, Dark = ChalkParts.DarkOak, Grey = ChalkParts.GreyOak, Lime = ChalkParts.Lime, OldLime = ChalkParts.OldLime, Ash = ChalkParts.Ash, Iron = ChalkParts.Iron;
    const float T = ChalkParts.Thick;

    public static bool Has(string kind) => Array.IndexOf(Kinds, kind) >= 0;

    static float U(int seed, int k, int salt) => ChalkParts.U(seed, k, salt);

    static readonly System.Collections.Concurrent.ConcurrentDictionary<string, KitRecipe> made = new();

    public static KitRecipe Make(SettlementBuilding h, Func<Vector2, float> below = null)
    {
        below ??= _ => -0.3f;
        float foot = 0f;
        for (int k = 0; k < 9; k++) foot = Mathf.Min(foot, below(new Vector2(h.wide * (k % 3) * 0.5f, h.deep * (k / 3) * 0.5f)));
        foot = Mathf.Floor((foot - 0.6f) * 4f) * 0.25f;
        string key = $"{h.household.name}|{h.at.x}|{h.at.y}|{h.floor}|{foot}|{h.kit == Mill && below(Vector2.zero) == -0.3f}";
        if (made.TryGetValue(key, out var kept)) return kept;
        var role = h.kit switch { Hall => BuildingRole.Great, House => BuildingRole.House, Cottage => BuildingRole.PoorHouse, _ => BuildingRole.Works };
        var r = new KitRecipe(Id, h.kit, role, h.kit is Hall or Loft or Shed, h.wide, h.deep, h.seed) { floor = 0f };
        switch (h.kit)
        {
            case House: HouseOf(r, h, foot); break;
            case Cottage: CottageOf(r, h, foot); break;
            case Store: StoreOf(r, h, foot); break;
            case Works: WorksOf(r, h, foot); break;
            case Hall: ChalkHall.Of(r, h, foot); break;
            case Loft: ChalkYardKit.LoftOf(r, h, foot); break;
            case Shed: ChalkYardKit.ShedOf(r, h, foot); break;
            case Mill: ChalkYardKit.MillOf(r, h, below); break;
            case Tower: ChalkYardKit.TowerOf(r, h, foot); break;
            default: throw new ArgumentException($"the chalk quarter has no kind {h.kit}: one of {string.Join(", ", Kinds)}");
        }
        foreach (var l in r.storeys) l.Windowed(w => w * 1.35f);
        _ = r.Leaves;
        made[key] = r;
        return r;
    }

    public static string[] Features(SettlementBuilding h)
    {
        string With(bool has, string what) => (has ? "+" : "-") + what;
        return new[] { h.household.use, With(h.eaves > 7f, "three floors"), With(h.sideOn, "side on"), With(Shops(h), "shop"), h.wall, h.household.standing.ToString(), With(h.mirrored, "mirrored") };
    }

    public static string Said(SettlementBuilding h) => h.kit is House or Cottage ? $"{h.household.name}: {(h.eaves > 7f ? "three floors" : h.kit == House ? "two floors" : "a room and a loft")}, {(h.sideOn ? "long side" : "gable")} to the street, {h.wall}" : h.household.name;

    static readonly string[] ShopUses = { "chandler", "cider maker", "cooper", "candle maker", "tailor", "baker", "glover", "smith", "cheesemonger", "herb woman" };

    public static bool Shops(SettlementBuilding h) => h.kit == House && Array.IndexOf(ShopUses, h.household.use) >= 0;

    public static int Floors(SettlementBuilding h) => h.eaves > 7f ? 3 : 2;

    public static (ChalkDress lower, ChalkDress upper, string look) Dress(string wall) => wall switch
    {
        "chequer" => (ChalkDress.Flint, ChalkDress.Chequer, White),
        "flint" => (ChalkDress.Flint, ChalkDress.Flint, Flint),
        "bands" => (ChalkDress.Bands, ChalkDress.Bands, White),
        "diaper" => (ChalkDress.Flint, ChalkDress.Diaper, White),
        _ => (ChalkDress.Flint, ChalkDress.Plain, Lime),
    };

    public static void Entered(KitRecipe r, float x0, float z0, float x1, float z1, float top, ChalkHole door, float face, float leaf = T, float deep = 0.9f)
    {
        float b = KitRecipe.Body;
        r.Door(door.middle, door.wide, door.high, face, door.y);
        r.Threshold(new Vector3(door.Lo + 0.05f, door.y, face), new Vector3(door.Hi - 0.05f, door.y + door.high - 0.05f, face + leaf + deep), face);
        r.Room(new Vector3(x0 + b, door.y, z0 + b + 0.45f), new Vector3(x1 - b, door.y + top, z1 - b), false);
    }

    public static void Floored(KitRecipe r, string look, float x0, float z0, float x1, float z1, float y, float thick, (float x0, float z0, float x1, float z1)? gap = null, bool beams = true, bool alongX = true, bool within = true)
    {
        if (y == 0f) thick = 0.2f;
        bool was = r.Within;
        r.Within = within;
        r.Begin(KitPart.Floor, look);
        void Lay(float a, float b, float c, float d)
        {
            if (c - a < 0.02f || d - b < 0.02f) return;
            r.Box(look, new Vector3(a, y - thick, b), new Vector3(c, y, d));
        }
        if (gap is { } g)
        {
            Lay(x0, z0, x1, g.z0);
            Lay(x0, g.z1, x1, z1);
            Lay(x0, g.z0, g.x0, g.z1);
            Lay(g.x1, g.z0, x1, g.z1);
        }
        else Lay(x0, z0, x1, z1);
        if (look == Sarsen && within)
        {
            int across = Mathf.Max(2, Mathf.RoundToInt((x1 - x0) / 0.95f)), rows = Mathf.Max(2, Mathf.RoundToInt((z1 - z0) / 0.7f));
            float w = (x1 - x0) / across, d = (z1 - z0) / rows;
            for (int j = 0; j < rows; j++)
                for (int i = 0; i < across; i++)
                {
                    int k = i * 17 + j * 31;
                    float o = j % 2 == 0 ? 0f : w * 0.5f, a = x0 + i * w + o, b = Mathf.Min(x1, a + w), q = z0 + j * d;
                    string flag = U(k, r.seed, 8541) < 0.45f ? ChalkParts.OldLime : U(k, r.seed, 8542) < 0.6f ? CityLooks.Cob : Sarsen;
                    if (flag != Sarsen) ChalkParts.Quad(r, flag, new Vector3(a + 0.02f, y + 0.003f, q + 0.02f), new Vector3(b - 0.02f, y + 0.003f, q + 0.02f), new Vector3(b - 0.02f, y + 0.003f, q + d - 0.02f), new Vector3(a + 0.02f, y + 0.003f, q + d - 0.02f), Vector3.up, GrownShown.Whole, true);
                }
        }
        if (beams)
        {
            r.Begin(KitPart.Beam, Dark);
            float run = alongX ? z1 - z0 : x1 - x0;
            int n = Mathf.Max(2, Mathf.RoundToInt(run / 1.3f));
            for (int i = 1; i < n; i++)
            {
                float a = (alongX ? z0 : x0) + run * i / n;
                foreach (var (from, to) in Spans(alongX ? x0 : z0, alongX ? x1 : z1, a, gap, alongX)) 
                    if (alongX) r.Box(Dark, new Vector3(from, y - thick - 0.2f, a - 0.09f), new Vector3(to, y - thick, a + 0.09f));
                    else r.Box(Dark, new Vector3(a - 0.09f, y - thick - 0.2f, from), new Vector3(a + 0.09f, y - thick, to));
            }
            for (int k = 1; k < 6; k++)
                if (alongX)
                {
                    float z = Mathf.Lerp(z0, z1, k / 6f);
                    if (gap is not { } q || z < q.z0 || z > q.z1) ChalkParts.Quad(r, Dark, new Vector3(x0, y + 0.004f, z - 0.012f), new Vector3(x1, y + 0.004f, z - 0.012f), new Vector3(x1, y + 0.004f, z + 0.012f), new Vector3(x0, y + 0.004f, z + 0.012f), Vector3.up, GrownShown.Whole, true);
                }
        }
        r.Within = was;
    }

    static IEnumerable<(float, float)> Spans(float from, float to, float at, (float x0, float z0, float x1, float z1)? gap, bool alongX)
    {
        if (gap is { } g && (alongX ? at > g.z0 - 0.45f && at < g.z1 + 0.2f : at > g.x0 - 0.45f && at < g.x1 + 0.45f))
        {
            float a = alongX ? g.x0 : g.z0, b = alongX ? g.x1 : g.z1;
            if (a - from > 0.1f) yield return (from, a);
            if (to - b > 0.1f) yield return (b, to);
            yield break;
        }
        yield return (from, to);
    }

    static string Shutter(SettlementBuilding h) => h.household.standing switch { Standing.High => ChalkParts.PaleBlue, Standing.Low => null, _ => U(h.seed, 7, 8501) < 0.5f ? ChalkParts.PaleBlue : Oak };

    static void HouseOf(KitRecipe r, SettlementBuilding h, float foot)
    {
        int seed = h.seed, floors = Floors(h);
        float w = h.wide, d = h.deep, top = h.eaves, x0 = 0f, x1 = w, zb = d;
        bool side = h.sideOn, shop = Shops(h), inn = h.household.use == "inn", jetty = !side && (floors == 3 || h.household.standing == Standing.High);
        float upper = jetty ? -Jetty : 0f;
        var (lower, high, look) = Dress(h.wall);
        string shutter = Shutter(h);
        float doorX = inn ? w * 0.5f : w - 1.15f, doorWide = inn ? 1.3f : 1.02f;
        var door = new ChalkHole(doorX, 0f, doorWide, DoorHigh, true);
        var f0 = new ChalkFace(true, 0f, -1);
        var fu = new ChalkFace(true, upper, -1);
        var fb = new ChalkFace(true, zb, 1);
        var holes = new List<ChalkHole> { door };
        var lit = new KitStorey { lo = new Vector3(T, 0f, T), hi = new Vector3(w - T, Storey - FloorThick, d - T), faces = true, doors = { new Vector3(doorX, 1f, -0.5f) } };
        ChalkHole? front = null;
        if (shop) front = new ChalkHole((T + door.Lo - 0.35f) * 0.5f + 0.1f, 0.86f, door.Lo - 0.35f - T - 0.5f, 1.22f);
        else if (!inn) front = new ChalkHole((T + door.Lo) * 0.5f, 0.9f, Mathf.Min(1.5f, door.Lo - 1.4f), 1.1f);
        if (front is { } fr) holes.Add(fr);
        if (inn) foreach (float x in new[] { 2f, 4.5f, w - 4.5f, w - 2f }) holes.Add(new ChalkHole(x, 0.85f, 1.3f, 1.15f));
        foreach (var p in holes.Where(p => !p.door).Take(4)) lit.Open((new Vector3(p.middle, p.y + p.high * 0.5f, -0.35f), shop ? 1.25f : 1f));
        ChalkParts.Plinth(r, x0, 0f, x1, zb, foot, 0.42f, seed, door);
        ChalkParts.Wall(r, f0, x0, x1, 0f, Storey, holes, lower, seed, OldLime);
        ChalkParts.Doorway(r, f0, door);
        foreach (var p in holes.Where(p => !p.door)) ChalkParts.Window(r, f0, p, seed + 3, shop ? null : shutter);

        var rooms = new List<ChalkFloor>();
        bool stairLeft = doorX > w * 0.5f;
        float sx0 = stairLeft ? T + 0.02f : w - T - StairWide - 0.02f, sx1 = sx0 + StairWide;
        float sz0 = side ? d - T - 0.95f : Mathf.Max(T + 1.5f, d * 0.5f - StairRun * 0.62f), sz1 = sz0 + StairRun;
        bool across = side;
        float ax0 = 0f, ax1 = 0f;
        if (across)
        {
            sz0 = d - T - StairWide - 0.02f;
            sz1 = sz0 + StairWide;
            ax0 = inn ? w - T - 1.1f - StairRun : T + 0.95f;
            ax1 = ax0 + StairRun;
        }
        (float x0, float z0, float x1, float z1) gap = across ? (inn ? (ax0 + 0.02f, sz0 - 0.02f, ax1 - 0.3f, d - T) : (ax0 + 0.3f, sz0 - 0.02f, ax1 - 0.02f, d - T)) : stairLeft ? (T, sz0 + 0.3f, sx1 + 0.02f, sz1 - 0.02f) : (sx0 - 0.02f, sz0 + 0.3f, w - T, sz1 - 0.02f);
        for (int k = 1; k < floors; k++)
        {
            float y = k * Storey, next = k == floors - 1 ? top : y + Storey;
            var wins = new List<ChalkHole>();
            int n = side ? Mathf.Max(2, Mathf.RoundToInt(w / 3f)) : w > 7.1f ? 2 : k == 1 && U(seed, 2, 8503) < 0.5f ? 2 : 1;
            for (int i = 0; i < n; i++) wins.Add(new ChalkHole(w * (i + 0.5f) / n, y + 0.82f, n == 1 ? 1.7f : 1.1f, side ? Mathf.Min(1.2f, next - y - 0.75f) : 1.15f));
            ChalkParts.Wall(r, fu, x0, x1, y, next, wins, high, seed + k, OldLime, look);
            foreach (var p in wins) ChalkParts.Window(r, fu, p, seed + k * 5, shutter);
            var back = new List<ChalkHole> { new(across ? (inn ? w * 0.3f : w * 0.75f) : w * 0.25f, y + 0.85f, 0.95f, 1f) };
            ChalkParts.Wall(r, fb, x0, x1, y, next, back, ChalkDress.Flint, seed + 20 + k, OldLime);
            ChalkParts.Window(r, fb, back[0], seed, null);
            for (int s = 0; s < 2; s++)
            {
                var f = new ChalkFace(false, s == 0 ? x0 : x1, s == 0 ? -1 : 1);
                var eyes = new List<ChalkHole>();
                if (U(seed, k * 3 + s, 8505) < 0.7f && !(across && !inn && s == 0)) eyes.Add(new ChalkHole(d * 0.22f, y + 0.95f, 0.8f, 0.9f));
                ChalkParts.Wall(r, f, upper, zb, y, next, eyes, high == ChalkDress.Chequer ? ChalkDress.Flint : high, seed + 30 + k + s, OldLime, high == ChalkDress.Plain ? look : null);
                foreach (var p in eyes) ChalkParts.Window(r, f, p, seed, null);
            }
            r.Begin(KitPart.Beam, Dark);
            if (jetty)
            {
                float by = Jetty * k;
                if (k == 1)
                {
                    r.Box(Dark, new Vector3(-0.06f, y - 0.26f, upper - 0.05f), new Vector3(w + 0.06f, y + 0.02f, 0.05f));
                    for (float x = 0.12f; x < w; x += (w - 0.24f) / 4f)
                    {
                        if (x > door.Lo - 0.25f && x < door.Hi + 0.25f) continue;
                        ChalkParts.Bar(r, Dark, new Vector3(x, y - 0.75f, -0.02f), new Vector3(x, y - 0.22f, upper + 0.02f), 0.13f, SolidShape.Box);
                    }
                }
                else r.Box(Dark, new Vector3(-0.04f, y - 0.08f, upper - 0.05f), new Vector3(w + 0.04f, y + 0.1f, upper));
            }
            else r.Box(k == 1 ? Sarsen : Dark, new Vector3(-0.05f, y - 0.06f, -0.06f), new Vector3(w + 0.05f, y + 0.1f, 0f));
            if (high == ChalkDress.Plain)
            {
                int posts = Mathf.RoundToInt(w / 1.15f);
                for (int i = 0; i <= posts; i++)
                {
                    float x = Mathf.Lerp(0.08f, w - 0.08f, (float)i / posts);
                    if (wins.Any(p => x > p.Lo - 0.12f && x < p.Hi + 0.12f)) continue;
                    r.Box(Dark, new Vector3(x - 0.08f, y, upper - 0.03f), new Vector3(x + 0.08f, next, upper + 0.02f));
                }
                r.Box(Dark, new Vector3(0f, next - 0.16f, upper - 0.035f), new Vector3(w, next, upper + 0.02f));
                foreach (int s in new[] { 0, 1 })
                {
                    float a = s == 0 ? 0.15f : w - 0.15f, b = s == 0 ? 0.95f : w - 0.95f;
                    if (!wins.Any(p => Mathf.Max(a, b) > p.Lo && Mathf.Min(a, b) < p.Hi)) ChalkParts.Slat(r, Dark, new Vector3(a, y + 0.1f, upper - 0.012f), new Vector3(b, next - 0.2f, upper - 0.012f), 0.14f, 0.05f, Vector3.forward);
                }
            }
            Floored(r, Ash, T, jetty ? upper + T : T, w - T, d - T, y, FloorThick, gap, true, true);
            r.Within = true;
            if (across) ChalkParts.Flight(r, inn ? new Vector3(ax1, y - Storey, (sz0 + sz1) * 0.5f) : new Vector3(ax0, y - Storey, (sz0 + sz1) * 0.5f), inn ? new Vector3(ax0, y, (sz0 + sz1) * 0.5f) : new Vector3(ax1, y, (sz0 + sz1) * 0.5f), StairWide - 0.08f);
            else ChalkParts.Flight(r, new Vector3((sx0 + sx1) * 0.5f, y - Storey, sz0), new Vector3((sx0 + sx1) * 0.5f, y, sz1), StairWide - 0.08f);
            if (across) ChalkParts.Rail(r, new Vector3(gap.x0, y, gap.z0 - 0.04f), new Vector3(gap.x1, y, gap.z0 - 0.04f), 0.9f, Oak);
            else ChalkParts.Rail(r, new Vector3(stairLeft ? gap.x1 + 0.04f : gap.x0 - 0.04f, y, gap.z0), new Vector3(stairLeft ? gap.x1 + 0.04f : gap.x0 - 0.04f, y, gap.z1), 0.9f, Oak);
            r.Within = false;
            var room = new ChalkFloor { y = y, x0 = T, x1 = w - T, z0 = (jetty ? upper : 0f) + T, z1 = d - T, high = k == floors - 1 ? 9f : Storey - FloorThick - 0.2f, gap = gap, under = k == floors - 1 };
            room.lit = new KitStorey { lo = new Vector3(T, y, room.z0), hi = new Vector3(w - T, k == floors - 1 ? top + h.rise : y + Storey - FloorThick, d - T), faces = true };
            foreach (var p in wins.Take(2)) room.lit.Open((new Vector3(p.middle, p.y + p.high * 0.5f, upper - 0.35f), 1.2f));
            room.lit.Open((new Vector3(back[0].middle, back[0].y + 0.5f, d + 0.35f), 1.05f));
            room.walls.AddRange(wins.Select(p => (0, p.Lo, p.Hi)));
            room.walls.Add((2, back[0].Lo, back[0].Hi));
            rooms.Add(room);
        }
        var rear = new List<ChalkHole> { new(across ? (inn ? w * 0.22f : w - 1.4f) : stairLeft ? w - 1.5f : 1.5f, 0.95f, 0.95f, 1f) };
        ChalkParts.Wall(r, fb, x0, x1, 0f, Storey, rear, ChalkDress.Flint, seed + 20, OldLime);
        ChalkParts.Window(r, fb, rear[0], seed, null);
        lit.Open((new Vector3(rear[0].middle, 1.45f, d + 0.35f), 1f));
        for (int s = 0; s < 2; s++) ChalkParts.Wall(r, new ChalkFace(false, s == 0 ? x0 : x1, s == 0 ? -1 : 1), 0f, zb, 0f, Storey, Array.Empty<ChalkHole>(), ChalkDress.Flint, seed + 40 + s, OldLime);
        Floored(r, Sarsen, T, T, w - T, d - T, 0f, 0.12f, null, false);

        float stackX, stackZ, breast = inn ? 2.2f : 1.5f, deep = 0.62f;
        if (side) (stackX, stackZ) = (inn ? T : w - T - deep, inn ? d * 0.42f - breast * 0.5f : d * 0.5f - breast * 0.5f);
        else (stackX, stackZ) = (stairLeft ? w - T - deep : T, d * 0.60f - breast * 0.5f);
        float roofTop = top + h.rise;
        Hearth(r, stackX, stackZ, deep, breast, !(side ? !inn : stairLeft), roofTop + 0.75f, lit, seed, top + h.rise * (side ? 0.72f : 0.3f));
        var ground = new ChalkFloor { y = 0f, x0 = T, x1 = w - T, z0 = T, z1 = d - T, high = Storey - FloorThick - 0.2f, door = door, lit = lit, stair = across ? (ax0 - 0.1f, sz0, ax1 + 0.1f, d - T) : (sx0 - 0.02f, sz0 - 0.1f, sx1 + 0.02f, sz1) };
        ground.hearth = (stackX, stackZ, stackX + deep, stackZ + breast);
        foreach (var p in holes.Where(p => !p.door)) ground.walls.Add((0, p.Lo, p.Hi));
        ground.walls.Add((2, rear[0].Lo, rear[0].Hi));
        ground.stairFoot = across ? new Vector2(inn ? ax1 + 0.45f : ax0 - 0.45f, (sz0 + sz1) * 0.5f) : new Vector2((sx0 + sx1) * 0.5f, sz0 - 0.45f);
        foreach (var q in rooms)
        {
            q.hearth = ground.hearth;
            q.stairFoot = across ? new Vector2(inn ? ax0 - 0.4f : ax1 + 0.4f, (sz0 + sz1) * 0.5f) : new Vector2((sx0 + sx1) * 0.5f, sz1 + 0.4f);
            q.nextFoot = ground.stairFoot;
            q.stair = q.under ? null : ground.stair;
        }
        rooms.Insert(0, ground);

        var t = new ChalkParts.Thatch { alongZ = !side, a0 = side ? 0f : 0f, a1 = side ? d : w, l0 = side ? 0f : upper, l1 = side ? w : d, y = top, rise = h.rise, age = 0.2f + 0.45f * U(seed, 3, 8507), hipBefore = side ? 0.42f : 0.3f, hipAfter = 0.42f, over = 0.58f };
        if (side)
        {
            int n = Mathf.Max(2, Mathf.RoundToInt(w / 3f));
            for (int i = 0; i < n; i++) t.brows.Add(new ChalkParts.Eyebrow(w * (i + 0.5f) / n, -1, 1.5f, 0.62f));
        }
        t.Lay(r, seed);
        t.Rafters(r, t.l0 + 0.5f, t.l1 - 0.5f, 1.25f, (floors - 1) * Storey + 0.2f);
        var eye = side ? Array.Empty<ChalkHole>() : new[] { new ChalkHole(w * 0.5f, top + 0.75f, 0.85f, 0.95f) };
        ChalkParts.Gable(r, t, side ? new ChalkFace(false, 0f, -1) : fu, high == ChalkDress.Flint ? Flint : look, eye, ChalkParts.Leaf, OldLime);
        if (!side) ChalkParts.Window(r, fu, eye[0], seed, null, true, ChalkParts.Leaf);
        ChalkParts.Gable(r, t, side ? new ChalkFace(false, w, 1) : fb, high == ChalkDress.Flint ? Flint : look, null, ChalkParts.Leaf, OldLime);

        if (shop) ShopFront(r, h, front.Value, door);
        if (inn) InnFront(r, h, door);
        Hung(r, h.household.standing == Standing.High ? ChalkParts.PaleBlue : Oak, door);
        Entered(r, T, T, w - T, d - T, 2.2f, door, 0f);
        ChalkRooms.Furnish(r, h, rooms, t);
        r.Block(SolidShape.Box, look, new Vector3(0f, foot, 0f), new Vector3(w, top, d));
        r.Block(SolidShape.Prism, ChalkParts.Straw, new Vector3(-0.5f, top - 0.2f, -0.5f), new Vector3(w + 0.5f, top + h.rise + 0.3f, d + 0.4f), side ? 90f : 0f);
        if (!shop && !inn)
        {
            var hook = new Vector3(door.Lo - 0.45f, Mathf.Min(2.42f, Storey - 0.32f), -0.35f);
            ChalkParts.Bar(r, Iron, hook + new Vector3(0f, 0f, 0.36f), hook, 0.04f);
            ChalkParts.Lamp(r, hook, 0.28f, 0.8f);
        }
    }

    static void Hung(KitRecipe r, string look, ChalkHole door) => ChalkParts.Hung(r, look, door, 0f);

    public static void Hearth(KitRecipe r, float x, float z, float deep, float wide, bool facesRight, float top, KitStorey lit, int seed, float roof)
    {
        bool was = r.Within;
        r.Within = true;
        r.Begin(KitPart.Wall, Flint);
        const float cheek = 0.24f, high = 1.35f;
        r.Box(Flint, new Vector3(x, 0f, z), new Vector3(x + deep, high, z + cheek));
        r.Box(Flint, new Vector3(x, 0f, z + wide - cheek), new Vector3(x + deep, high, z + wide));
        r.Box(Flint, new Vector3(facesRight ? x : x + deep - 0.1f, 0f, z + cheek), new Vector3(facesRight ? x + 0.1f : x + deep, high, z + wide - cheek));
        r.Box(Sarsen, new Vector3(facesRight ? x : x - 0.42f, 0f, z), new Vector3(facesRight ? x + deep + 0.42f : x + deep, 0.1f, z + wide));
        r.Box(Dark, new Vector3(facesRight ? x + deep - 0.24f : x - 0.06f, high, z - 0.08f), new Vector3(facesRight ? x + deep + 0.06f : x + 0.24f, high + 0.24f, z + wide + 0.08f));
        r.Box(OldLimeLook, new Vector3(x + 0.02f, high + 0.24f, z + 0.06f), new Vector3(x + deep - 0.02f, 2.44f, z + wide - 0.06f));
        float fx = x + deep * 0.5f + (facesRight ? 0.05f : -0.05f), fz = z + wide * 0.5f;
        ChalkThings.Fire(r, new Vector3(fx, 0.1f, fz), seed);
        r.Within = was;
        float sw = Mathf.Min(1.1f, wide - 0.3f);
        ChalkParts.Stack(r, new Vector3(x + 0.02f, 2.44f, z + (wide - sw) * 0.5f), deep - 0.04f, sw, top, seed, White, roof);
        lit.fire = new Vector3(fx + (facesRight ? 0.25f : -0.25f), 0.45f, fz);
        lit.fireMost = 1f;
    }

    const string OldLimeLook = ChalkParts.OldLime;

    static void ShopFront(KitRecipe r, SettlementBuilding h, ChalkHole front, ChalkHole door)
    {
        int seed = h.seed;
        string cloth = h.household.use switch { "baker" => ChalkParts.Gold, "chandler" => ChalkParts.Linen, "tailor" => ChalkParts.Blue, "glover" => ChalkParts.Gold, "smith" => null, "cooper" => null, _ => U(seed, 11, 8511) < 0.5f ? ChalkParts.PaleBlue : ChalkParts.Blue };
        r.Begin(KitPart.Plank, Oak);
        r.Box(Oak, new Vector3(front.Lo - 0.05f, front.y - 0.09f, -0.62f), new Vector3(front.Hi + 0.05f, front.y - 0.02f, 0.05f));
        foreach (float x in new[] { front.Lo + 0.12f, front.Hi - 0.12f }) ChalkParts.Bar(r, Dark, new Vector3(x, front.y - 0.6f, -0.02f), new Vector3(x, front.y - 0.08f, -0.52f), 0.08f, SolidShape.Box);
        float up = 2.36f, low = 2.02f, out_ = 1.05f;
        if (cloth != null)
        {
            var g = new Grown(r);
            int n = 8;
            ChalkParts.TwoSided(g, n, 3, (i, j) =>
            {
                float x = Mathf.Lerp(front.Lo - 0.15f, front.Hi + 0.15f, (float)i / n), t = Mathf.Min(1f, j / 2f);
                return j == 3 ? new Vector3(x, low - (i % 2 == 0 ? 0.24f : 0.14f), -out_ - 0.01f) : new Vector3(x, Mathf.Lerp(up, low, t) - 0.06f * Mathf.Sin(Mathf.PI * t) - 0.03f * Mathf.Sin(i * 1.57f) * t, -out_ * t - 0.02f);
            }, cloth);
            foreach (float x in new[] { front.Lo - 0.12f, front.Hi + 0.12f }) ChalkParts.Bar(r, Ash, new Vector3(x, 1.75f, -0.02f), new Vector3(x, low + 0.02f, -out_), 0.05f);
        }
        else
            for (int k = 0; k < 5; k++)
            {
                float a = Mathf.Lerp(front.Lo - 0.2f, front.Hi + 0.2f, k / 5f), b = Mathf.Lerp(front.Lo - 0.2f, front.Hi + 0.2f, (k + 1f) / 5f);
                ChalkParts.Slat(r, k % 2 == 0 ? Grey : Oak, new Vector3((a + b) * 0.5f, up, 0f), new Vector3((a + b) * 0.5f, low, -out_), b - a - 0.02f, 0.05f, Vector3.up);
            }
        ChalkThings.Wares(r, h.household.use, front.Lo, front.Hi, front.y - 0.02f, -0.34f, seed);
        ChalkThings.Sign(r, new Vector3(door.middle, 2.5f + (h.eaves > 5.4f ? 0.45f : 0.3f), h.eaves > 7f ? -Jetty : 0f), h.household.use, seed);
        r.sign = h.household.use;
        ChalkParts.Lamp(r, new Vector3(door.Lo - 0.12f, 2.42f, -0.5f), 0.2f, 0.8f);
        ChalkParts.Bar(r, Iron, new Vector3(door.Lo - 0.12f, 2.42f, 0f), new Vector3(door.Lo - 0.12f, 2.42f, -0.5f), 0.04f);
    }

    static void InnFront(KitRecipe r, SettlementBuilding h, ChalkHole door)
    {
        ChalkThings.Sign(r, new Vector3(door.Hi + 1f, 3.2f, 0f), "inn", h.seed, 1.35f);
        r.sign = "inn";
        foreach (float x in new[] { door.Lo - 0.5f, door.Hi + 0.5f })
        {
            ChalkParts.Bar(r, Iron, new Vector3(x, 2.35f, 0f), new Vector3(x, 2.35f, -0.4f), 0.04f);
            ChalkParts.Lamp(r, new Vector3(x, 2.35f, -0.4f), 0.22f);
        }
    }

    static void CottageOf(KitRecipe r, SettlementBuilding h, float foot)
    {
        int seed = h.seed;
        float w = h.wide, d = h.deep, top = h.eaves, upY = 2.38f;
        var (lower, _, look) = Dress(h.wall);
        if (h.wall == "limed") lower = ChalkDress.Plain;
        float doorX = w * 0.40f;
        var door = new ChalkHole(doorX, 0f, 0.96f, 1.98f, true);
        var f0 = new ChalkFace(true, 0f, -1);
        var fb = new ChalkFace(true, d, 1);
        var holes = new List<ChalkHole> { door, new(w * 0.74f, 0.85f, 1.15f, 0.95f) };
        if (doorX > 2.3f) holes.Add(new ChalkHole(w * 0.13f, 0.95f, 0.7f, 0.8f));
        var lit = new KitStorey { lo = new Vector3(T, 0f, T), hi = new Vector3(w - T, upY - 0.1f, d - T), faces = true, doors = { new Vector3(doorX, 1f, -0.5f) } };
        foreach (var p in holes.Skip(1)) lit.Open((new Vector3(p.middle, p.y + p.high * 0.5f, -0.35f), 1.15f));
        ChalkParts.Plinth(r, 0f, 0f, w, d, foot, 0.36f, seed, door);
        ChalkParts.Wall(r, f0, 0f, w, 0f, top, holes, lower, seed, OldLime, lower == ChalkDress.Flint ? Flint : look);
        ChalkParts.Doorway(r, f0, door, Dark);
        foreach (var p in holes.Skip(1)) ChalkParts.Window(r, f0, p, seed + 3, h.household.standing == Standing.Low ? null : Shutter(h));
        var rear = new List<ChalkHole> { new(w * 0.36f, 0.95f, 0.85f, 0.85f) };
        ChalkParts.Wall(r, fb, 0f, w, 0f, top, rear, ChalkDress.Flint, seed + 9, OldLime);
        ChalkParts.Window(r, fb, rear[0], seed, null);
        lit.Open((new Vector3(rear[0].middle, 1.4f, d + 0.35f), 1f));
        for (int s = 0; s < 2; s++) ChalkParts.Wall(r, new ChalkFace(false, s == 0 ? 0f : w, s == 0 ? -1 : 1), 0f, d, 0f, top, Array.Empty<ChalkHole>(), ChalkDress.Flint, seed + 40 + s, OldLime);
        Floored(r, Sarsen, T, T, w - T, d - T, 0f, 0.12f, null, false);
        var t = new ChalkParts.Thatch { alongZ = false, a0 = 0f, a1 = d, l0 = 0f, l1 = w, y = top, rise = h.rise, age = 0.3f + 0.6f * U(seed, 3, 8507), hipBefore = 0.36f, hipAfter = 0.36f, over = 0.62f, thick = 0.4f };
        t.brows.Add(new ChalkParts.Eyebrow(w * 0.74f, -1, 1.5f, 0.3f));
        t.brows.Add(new ChalkParts.Eyebrow(doorX, -1, 1.2f, 0.34f));
        t.Lay(r, seed);
        float ladX = T + 0.52f, ladZ0 = T + 0.75f, ladZ1 = ladZ0 + 1.75f;
        (float, float, float, float) gap = (T, ladZ0, T + 1f, ladZ1 - 0.02f);
        Floored(r, Ash, T, T + 0.05f, w - T, d - T - 0.05f, upY, 0.1f, gap, true, true);
        r.Within = true;
        ChalkParts.Flight(r, new Vector3(ladX, 0f, ladZ0), new Vector3(ladX, upY, ladZ1), 0.74f);
        r.Within = false;
        t.Rafters(r, 0.6f, w - 0.6f, 1.2f, upY + 0.1f);
        var fl = new ChalkFace(false, 0f, -1);
        var fr = new ChalkFace(false, w, 1);
        var eyes = new[] { new ChalkHole(d * 0.5f, top + 0.45f, 0.8f, 0.8f) };
        ChalkParts.Gable(r, t, fl, h.wall == "flint" ? Flint : look, eyes, ChalkParts.Leaf, OldLime);
        ChalkParts.Window(r, fl, eyes[0], seed, null, true, ChalkParts.Leaf);
        ChalkParts.Gable(r, t, fr, h.wall == "flint" ? Flint : look, null, ChalkParts.Leaf, OldLime);
        Hearth(r, w - T - 0.6f, d * 0.5f - 0.7f, 0.6f, 1.4f, false, top + h.rise + 0.7f, lit, seed, top + h.rise * 0.72f);
        var ground = new ChalkFloor { y = 0f, x0 = T, x1 = w - T, z0 = T, z1 = d - T, high = upY - 0.3f, door = door, lit = lit, stair = (T, ladZ0 - 0.1f, T + 0.95f, ladZ1 + 0.1f), hearth = (w - T - 0.6f, d * 0.5f - 0.7f, w - T, d * 0.5f + 0.7f), stairFoot = new Vector2(ladX, ladZ0 - 0.4f) };
        foreach (var p in holes.Skip(1)) ground.walls.Add((0, p.Lo, p.Hi));
        ground.walls.Add((2, rear[0].Lo, rear[0].Hi));
        var loft = new ChalkFloor { y = upY, x0 = T, x1 = w - T, z0 = T + 0.35f, z1 = d - T - 0.35f, high = 9f, gap = gap, under = true, loft = true, hearth = ground.hearth, stairFoot = new Vector2(ladX, ladZ1 + 0.3f) };
        loft.lit = new KitStorey { lo = new Vector3(T, upY, T), hi = new Vector3(w - T, top + h.rise, d - T), faces = true };
        loft.lit.Open((new Vector3(-0.35f, top + 0.85f, d * 0.5f), 1.5f));
        Hung(r, h.household.standing == Standing.Low ? Grey : ChalkParts.PaleBlue, door);
        Entered(r, T, T, w - T, d - T, 2.05f, door, 0f);
        ChalkRooms.Furnish(r, h, new List<ChalkFloor> { ground, loft }, t);
        r.Block(SolidShape.Box, look, new Vector3(0f, foot, 0f), new Vector3(w, top, d));
        r.Block(SolidShape.Prism, ChalkParts.Straw, new Vector3(-0.5f, top - 0.2f, -0.5f), new Vector3(w + 0.5f, top + h.rise + 0.3f, d + 0.5f), 90f);
        ChalkParts.Bar(r, Iron, new Vector3(door.Hi + 0.3f, 1.98f, 0f), new Vector3(door.Hi + 0.3f, 1.98f, -0.34f), 0.035f);
        ChalkParts.Lamp(r, new Vector3(door.Hi + 0.3f, 1.98f, -0.34f), 0.2f, 0.7f);
        ChalkThings.Doorstep(r, h, door, seed);
    }

    static void Boards(KitRecipe r, ChalkFace f, float a0, float a1, float y0, float y1, List<ChalkHole> holes, int seed, string look = null, float leaf = 0.14f)
    {
        look ??= Grey;
        ChalkParts.Wall(r, f, a0, a1, y0, y1, holes, ChalkDress.Plain, seed, null, look, leaf);
        int n = Mathf.RoundToInt((a1 - a0) / 0.44f);
        for (int k = 0; k < n; k++)
        {
            float a = Mathf.Lerp(a0, a1, (k + 0.5f) / n);
            if (holes.Any(p => a > p.Lo - 0.12f && a < p.Hi + 0.12f && p.y < y1 && p.y + p.high > y0)) continue;
            ChalkParts.Patch(r, f, U(seed, k, 8521) < 0.35f ? Oak : U(seed, k, 8522) < 0.4f ? Dark : ChalkParts.Worn, a - 0.13f, a + 0.13f, y0 + 0.05f, y1 - 0.05f, 0.015f);
        }
    }

    static void StoreOf(KitRecipe r, SettlementBuilding h, float foot)
    {
        int seed = h.seed;
        float w = h.wide, d = h.deep, y0 = 0.72f, up = y0 + 2.95f, top = h.eaves + y0, z0 = 1.5f, x0 = 0.3f, x1 = w - 0.3f, zb = d - 0.3f, mid = w * 0.5f;
        r.Begin(KitPart.Footing, Sarsen);
        int nz = 5;
        foreach (float x in new[] { x0 + 0.4f, mid - 1.5f, mid + 1.5f, x1 - 0.4f })
            for (int k = 0; k < nz; k++)
            {
                float z = Mathf.Lerp(z0 + 0.35f, zb - 0.35f, k / (nz - 1f));
                r.Add(SolidShape.Cone, Sarsen, new Vector3(x, (foot + y0 - 0.3f) * 0.5f, z), new Vector3(0.8f, y0 - 0.3f - foot, 0.8f), Quaternion.identity);
                r.Add(SolidShape.Round, Sarsen, new Vector3(x, y0 - 0.28f, z), new Vector3(0.9f, 0.16f, 0.9f), Quaternion.identity);
            }
        ChalkParts.Flight(r, new Vector3(mid, -0.16f, 0.1f), new Vector3(mid, y0, z0 - 0.05f), 3f, Sarsen, null, true);
        r.Begin(KitPart.Floor, Oak);
        r.Box(Oak, new Vector3(x0, y0 - 0.18f, z0 - 0.02f), new Vector3(x1, y0, zb));
        var door = new ChalkHole(mid, y0, 2.4f, 2.4f, true);
        var f0 = new ChalkFace(true, z0, -1);
        var fb = new ChalkFace(true, zb, 1);
        var none = new List<ChalkHole>();
        Boards(r, f0, x0, x1, y0, up, new List<ChalkHole> { door }, seed);
        var loftDoor = new ChalkHole(mid, up + 0.1f, 1.7f, 1.95f);
        var ups = new List<ChalkHole> { loftDoor, new(x0 + 1.6f, up + 0.9f, 1f, 1f), new(x1 - 1.6f, up + 0.9f, 1f, 1f) };
        Boards(r, f0, x0, x1, up, top, ups, seed + 1);
        foreach (var p in ups.Skip(1)) ChalkParts.Window(r, f0, p, seed, Oak, true, 0.14f);
        for (int s = 0; s < 2; s++)
        {
            var f = new ChalkFace(false, s == 0 ? x0 : x1, s == 0 ? -1 : 1);
            var wins = Enumerable.Range(0, 3).Select(i => new ChalkHole(Mathf.Lerp(z0, zb, (i + 0.5f) / 3f), up + 0.95f, 0.9f, 0.9f)).ToList();
            var low = Enumerable.Range(0, 2).Select(i => new ChalkHole(Mathf.Lerp(z0, zb, (i + 0.5f) / 2f), y0 + 1.5f, 0.9f, 0.7f)).ToList();
            Boards(r, f, z0, zb, y0, up, low, seed + 3 + s);
            Boards(r, f, z0, zb, up, top, wins, seed + 5 + s);
            foreach (var p in wins.Concat(low)) ChalkParts.Window(r, f, p, seed, null, true, 0.14f);
        }
        Boards(r, fb, x0, x1, y0, up, none, seed + 7);
        Boards(r, fb, x0, x1, up, top, none, seed + 8);
        r.Begin(KitPart.Post, Dark);
        foreach (float x in new[] { x0, x1 })
            for (int k = 0; k <= 5; k++)
            {
                float z = Mathf.Lerp(z0, zb, k / 5f);
                r.Box(Dark, new Vector3(x - 0.13f, y0, z - 0.13f), new Vector3(x + 0.13f, top, z + 0.13f));
            }
        foreach (float y in new[] { up, top })
            foreach (float z in new[] { z0, zb }) r.Box(Dark, new Vector3(x0 - 0.16f, y - 0.22f, z - 0.16f), new Vector3(x1 + 0.16f, y, z + 0.16f));
        foreach (float x in new[] { door.Lo - 0.2f, door.Hi }) r.Box(Dark, new Vector3(x, y0, z0 - 0.08f), new Vector3(x + 0.2f, up, z0 + 0.1f));
        float sz0 = zb - 4.6f, sz1 = sz0 + 3.05f;
        (float, float, float, float) gap = (x1 - 1.35f, sz0 + 0.6f, x1 - 0.16f, sz1 - 0.02f);
        Floored(r, Oak, x0 + 0.14f, z0 + 0.14f, x1 - 0.14f, zb - 0.14f, up, 0.14f, gap, true, true);
        r.Within = true;
        ChalkParts.Flight(r, new Vector3(x1 - 0.76f, y0, sz0), new Vector3(x1 - 0.76f, up, sz1), 1f);
        ChalkParts.Rail(r, new Vector3(x1 - 1.4f, up, sz0 + 0.6f), new Vector3(x1 - 1.4f, up, sz1), 0.95f, Oak);
        foreach (float z in new[] { z0 + 4f, z0 + 8f, z0 + 12f }) foreach (float x in new[] { mid - 1.9f, mid + 1.9f }) if (z < zb - 0.5f) r.Box(Dark, new Vector3(x - 0.14f, y0, z - 0.14f), new Vector3(x + 0.14f, up - 0.3f, z + 0.14f));
        r.Within = false;
        var t = new ChalkParts.Thatch { alongZ = true, a0 = x0, a1 = x1, l0 = z0, l1 = zb, y = top, rise = h.rise, age = 0.42f, over = 0.75f, before = 1.7f, hipBefore = 0.24f, hipAfter = 0.45f, thick = 0.42f, hipRun = 1.2f };
        t.Lay(r, seed);
        t.Rafters(r, z0 + 0.5f, zb - 0.5f, 1.6f, up);
        var eye = new[] { new ChalkHole(mid, top + 0.7f, 1.1f, 1.5f) };
        ChalkParts.Gable(r, t, f0, Grey, eye, 0.14f);
        ChalkParts.Window(r, f0, eye[0], seed, null, true, 0.14f, false);
        ChalkParts.Gable(r, t, fb, Grey, null, 0.14f);
        float beam = top + h.rise * 0.52f;
        r.Begin(KitPart.Beam, Dark);
        r.Box(Dark, new Vector3(mid - 0.14f, beam, -0.55f), new Vector3(mid + 0.14f, beam + 0.3f, z0 + 0.6f));
        foreach (int s in new[] { -1, 1 }) ChalkParts.Bar(r, Dark, new Vector3(mid + s * 0.9f, beam - 1.2f, z0 - 0.05f), new Vector3(mid, beam + 0.05f, 0.1f), 0.14f, SolidShape.Box);
        r.Add(SolidShape.Round, Oak, new Vector3(mid, beam - 0.2f, -0.35f), new Vector3(0.44f, 0.12f, 0.44f), Quaternion.Euler(0f, 0f, 90f));
        ChalkParts.Bar(r, ChalkParts.Rope, new Vector3(mid + 0.2f, beam - 0.2f, -0.35f), new Vector3(mid + 0.2f, up + 1.5f, -0.35f), 0.05f);
        ChalkParts.Sack(r, new Vector3(mid + 0.2f, up + 0.45f, -0.35f), 0.95f, 1.1f, 0.8f, ChalkParts.Wool, 12f, seed);
        ChalkParts.Bar(r, ChalkParts.Rope, new Vector3(mid - 0.2f, beam - 0.2f, -0.35f), new Vector3(mid - 0.45f, 1.1f, -0.1f), 0.04f);
        TimberParts.Hang(r, Oak, mid, z0 + 0.14f + 0.012f + TimberParts.LeafThick, door.wide, door.high, y0, z0, 1, true);
        r.Door(mid, door.wide, door.high, z0, y0);
        r.Threshold(new Vector3(door.Lo + 0.05f, y0, z0), new Vector3(door.Hi - 0.05f, y0 + 2.3f, z0 + 1.1f), z0);
        r.Room(new Vector3(mid - 1.2f, y0, z0 + 1.7f), new Vector3(mid + 1.2f, y0 + 2.4f, zb - 1f), false);
        var ground = new KitStorey { lo = new Vector3(x0 + 0.1f, y0, z0 + 0.1f), hi = new Vector3(x1 - 0.1f, up - 0.1f, zb - 0.1f), faces = true, doors = { new Vector3(mid, y0 + 1.2f, z0 - 0.7f) } };
        var above = new KitStorey { lo = new Vector3(x0 + 0.1f, up, z0 + 0.1f), hi = new Vector3(x1 - 0.1f, top + h.rise, zb - 0.1f), faces = true, doors = { new Vector3(mid, up + 1f, z0 - 0.6f) } };
        for (int s = 0; s < 2; s++)
        {
            ground.Open((new Vector3(s == 0 ? x0 - 0.3f : x1 + 0.3f, y0 + 1.8f, Mathf.Lerp(z0, zb, 0.5f)), 1.2f));
            above.Open((new Vector3(s == 0 ? x0 - 0.3f : x1 + 0.3f, up + 1.4f, Mathf.Lerp(z0, zb, 0.6f)), 1.4f));
        }
        r.storeys.Add(ground);
        r.storeys.Add(above);
        ChalkRooms.Store(r, x0 + 0.2f, x1 - 0.2f, z0 + 0.2f, zb - 0.2f, y0, up, (x1 - 1.45f, sz0 - 0.9f, x1, zb), seed);
        ChalkThings.Sign(r, new Vector3(x0 + 1f, y0 + 2.6f, z0), "fleece", seed, 1.2f);
        ChalkParts.Lamp(r, new Vector3(door.Hi + 0.6f, y0 + 2.3f, z0 - 0.4f), 0.2f);
        ChalkParts.Bar(r, Iron, new Vector3(door.Hi + 0.6f, y0 + 2.3f, z0), new Vector3(door.Hi + 0.6f, y0 + 2.3f, z0 - 0.4f), 0.04f);
        r.Block(SolidShape.Box, Grey, new Vector3(x0, 0f, z0), new Vector3(x1, top, zb));
        r.Block(SolidShape.Prism, ChalkParts.Straw, new Vector3(-0.3f, top - 0.2f, 0f), new Vector3(w + 0.3f, top + h.rise + 0.4f, d + 0.3f));
    }

    static void WorksOf(KitRecipe r, SettlementBuilding h, float foot)
    {
        int seed = h.seed;
        bool dyes = h.household.use == "dye house";
        float w = h.wide, d = h.deep, up = 3.1f, top = h.eaves, doorX = dyes ? w * 0.5f : w * 0.36f;
        var door = new ChalkHole(doorX, 0f, 1.9f, 2.35f, true);
        var f0 = new ChalkFace(true, 0f, -1);
        var fb = new ChalkFace(true, d, 1);
        var holes = new List<ChalkHole> { door };
        int bays = Mathf.RoundToInt(w / 2.6f);
        for (int k = 0; k < bays; k++)
        {
            float x = w * (k + 0.5f) / bays;
            if (Mathf.Abs(x - doorX) > 1.95f) holes.Add(new ChalkHole(x, 0.75f, 1.55f, 1.65f));
        }
        var lit = new KitStorey { lo = new Vector3(T, 0f, T), hi = new Vector3(w - T, up - 0.1f, d - T), faces = true, doors = { new Vector3(doorX, 1.2f, -0.6f) } };
        foreach (var p in holes.Skip(1).Take(3)) lit.Open((new Vector3(p.middle, 1.5f, -0.35f), 1.5f));
        ChalkParts.Plinth(r, 0f, 0f, w, d, foot, 0.4f, seed, door);
        ChalkParts.Wall(r, f0, 0f, w, 0f, up, holes, dyes ? ChalkDress.Bands : ChalkDress.Flint, seed, OldLime);
        ChalkParts.Doorway(r, f0, door);
        foreach (var p in holes.Skip(1)) ChalkParts.Window(r, f0, p, seed);
        var rear = Enumerable.Range(0, bays - 1).Select(k => new ChalkHole(w * (k + 1f) / bays, 0.8f, 1.5f, 1.6f)).ToList();
        ChalkParts.Wall(r, fb, 0f, w, 0f, up, rear, ChalkDress.Flint, seed + 1, OldLime);
        foreach (var p in rear) ChalkParts.Window(r, fb, p, seed);
        lit.Open((new Vector3(rear[rear.Count / 2].middle, 1.5f, d + 0.35f), 1.6f));
        for (int s = 0; s < 2; s++) ChalkParts.Wall(r, new ChalkFace(false, s == 0 ? 0f : w, s == 0 ? -1 : 1), 0f, d, 0f, up, Array.Empty<ChalkHole>(), ChalkDress.Flint, seed + 3 + s, OldLime);
        Floored(r, Sarsen, T, T, w - T, d - T, 0f, 0.12f, null, false);
        float sx0 = w - T - 3.35f, sx1 = w - T - 0.95f, sz = d - T - 0.5f;
        (float, float, float, float) gap = (sx0 + 0.02f, d - T - 1.02f, sx1 + 0.05f, d - T);
        Floored(r, Oak, 0.02f, 0.02f, w - 0.02f, d - 0.02f, up, 0.14f, gap, true, true, false);
        r.Within = true;
        ChalkParts.Flight(r, new Vector3(sx1 + 0.35f, 0f, sz), new Vector3(sx0, up, sz), 0.9f);
        ChalkParts.Rail(r, new Vector3(sx0, up, d - T - 1.08f), new Vector3(sx1 + 0.05f, up, d - T - 1.08f), 0.95f, Oak);
        r.Within = false;
        r.Begin(KitPart.Post, Dark);
        int posts = bays + 1;
        for (int k = 0; k < posts; k++)
        {
            float x = Mathf.Lerp(0.14f, w - 0.14f, k / (posts - 1f));
            foreach (float z in new[] { 0.14f, d - 0.14f })
            {
                r.Box(Dark, new Vector3(x - 0.12f, up, z - 0.12f), new Vector3(x + 0.12f, top, z + 0.12f));
                foreach (int s in new[] { -1, 1 })
                    if (x + s * 0.6f > 0f && x + s * 0.6f < w) ChalkParts.Bar(r, Dark, new Vector3(x, top - 0.75f, z), new Vector3(x + s * 0.6f, top - 0.1f, z), 0.1f, SolidShape.Box);
            }
        }
        foreach (float z in new[] { 0.14f, d - 0.14f })
        {
            r.Box(Dark, new Vector3(0f, top - 0.2f, z - 0.14f), new Vector3(w, top, z + 0.14f));
            ChalkParts.Rail(r, new Vector3(0.14f, up, z), new Vector3(w - 0.14f, up, z), 0.95f, Oak, 0.75f);
        }
        foreach (float x in new[] { 0.14f, w - 0.14f })
        {
            r.Box(Dark, new Vector3(x - 0.14f, top - 0.2f, 0f), new Vector3(x + 0.14f, top, d));
            ChalkParts.Rail(r, new Vector3(x, up, 0.14f), new Vector3(x, up, d - 0.14f), 0.95f, Oak, 0.75f);
        }
        var t = new ChalkParts.Thatch { alongZ = false, a0 = 0f, a1 = d, l0 = 0f, l1 = w, y = top, rise = h.rise, age = 0.35f, over = 0.8f, before = 0.8f, after = 0.8f, hipBefore = 0.62f, hipAfter = 0.62f, hipRun = 1.9f, thick = 0.42f };
        t.Lay(r, seed, true);
        t.Rafters(r, 1.2f, w - 1.2f, 1.5f, up);
        string[] cloths = dyes ? new[] { ChalkParts.Blue, ChalkParts.PaleBlue, ChalkParts.Gold, ChalkParts.Blue, ChalkParts.Wool, ChalkParts.PaleBlue } : new[] { ChalkParts.Wool, ChalkParts.Linen, ChalkParts.PaleBlue, ChalkParts.Wool, ChalkParts.Blue, ChalkParts.Gold };
        for (int k = 0; k < bays; k++)
        {
            if (k == bays / 2 && !dyes) continue;
            float a = w * (k + 0.16f) / bays, b = w * (k + 0.84f) / bays;
            float drop = dyes ? 2.5f + 1.1f * U(seed, k, 8531) : 1.9f + 1.3f * U(seed, k, 8531);
            bool overDoor = b > door.Lo - 0.2f && a < door.Hi + 0.2f;
            ChalkParts.Cloth(r, cloths[k % cloths.Length], new Vector3(a, top - 0.25f, -0.12f), new Vector3(b, top - 0.25f, -0.12f), overDoor ? Mathf.Min(drop, top - 0.25f - 2.75f) : drop, seed + k, 0.12f);
        }
        TimberParts.Hang(r, Oak, doorX, T + 0.012f + TimberParts.LeafThick, door.wide, door.high, 0f, 0f, 1, true);
        Entered(r, T, T, w - T, d - T, 2.5f, door, 0f, T, 1.2f);
        r.storeys.Add(lit);
        ChalkRooms.Works(r, dyes, w, d, up, top, (sx0 - 0.9f, d - T - 1.15f, w, d), seed, lit, door);
        ChalkThings.Sign(r, new Vector3(door.Hi + 0.75f, 2.9f, 0f), dyes ? "dye house" : "loom house", seed, 1.2f);
        ChalkParts.Bar(r, Iron, new Vector3(door.Lo - 0.4f, 2.6f, 0f), new Vector3(door.Lo - 0.4f, 2.6f, -0.45f), 0.04f);
        ChalkParts.Lamp(r, new Vector3(door.Lo - 0.4f, 2.6f, -0.45f), 0.25f);
        if (dyes) ChalkParts.Stack(r, new Vector3(0.5f, 0f, d - T - 0.9f), 0.9f, 0.8f, top + h.rise + 0.4f, seed);
        r.Block(SolidShape.Box, White, new Vector3(0f, foot, 0f), new Vector3(w, up, d));
        r.Block(SolidShape.Prism, ChalkParts.Straw, new Vector3(-0.5f, top - 0.2f, -0.6f), new Vector3(w + 0.5f, top + h.rise, d + 0.6f), 90f);
    }
}

public sealed class ChalkFloor
{
    public float y, x0, x1, z0, z1, high;
    public bool under, loft;
    public ChalkHole? door;
    public (float x0, float z0, float x1, float z1)? gap, stair;
    public (float x0, float z0, float x1, float z1) hearth;
    public Vector2 stairFoot;
    public Vector2? nextFoot;
    public KitStorey lit;
    public readonly List<(int wall, float lo, float hi)> walls = new();
}
