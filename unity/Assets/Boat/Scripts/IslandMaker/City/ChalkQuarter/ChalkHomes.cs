using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static ChalkFloors;

// The chalk quarter's homes: the tall flint house with its floors, its shop's or its inn's front and its shutters, and the low cottage.
public static class ChalkHomes
{
    public const float Storey = 2.62f, FloorThick = 0.14f, DoorHigh = 2.06f, StairWide = 0.86f, StairRun = 2.75f, Jetty = 0.38f;
    const string Ash = ChalkParts.Ash;

    public static int Floors(SettlementBuilding h) => h.eaves > 7f ? 3 : 2;

    static string Shutter(SettlementBuilding h) => h.household.standing switch { Standing.High => ChalkParts.PaleBlue, Standing.Low => null, _ => U(h.seed, 7, 8501) < 0.5f ? ChalkParts.PaleBlue : Oak };

    public static void HouseOf(KitRecipe r, SettlementBuilding h, float foot)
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
            FloorBeams(r, w, jetty, upper, door, k, y);
            if (high == ChalkDress.Plain)
            {
                TimberFrame(r, w, upper, y, next, wins);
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

    static void TimberFrame(KitRecipe r, float w, float upper, float y, float next, List<ChalkHole> wins)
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

    static void FloorBeams(KitRecipe r, float w, bool jetty, float upper, ChalkHole door, int k, float y)
    {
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
    }

    static void Hung(KitRecipe r, string look, ChalkHole door) => ChalkParts.Hung(r, look, door, 0f);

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

    public static void CottageOf(KitRecipe r, SettlementBuilding h, float foot)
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
}
