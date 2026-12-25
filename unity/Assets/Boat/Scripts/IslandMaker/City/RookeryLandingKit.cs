using System;
using System.Collections.Generic;
using UnityEngine;
using static RookeryParts;

// The rookery landing's own kinds of building (docs/design/studies/city-from-ground/quarters/rookery/, the guide docs/design/cities/rookery/architecture.md), each a building kit recipe made from the settlement plan's building and entered by a real door: the gallery house (a bowed white front closing a room cut in the rock, one floor or two), the nest-ledge hut (a dry-stone basalt hut under a shaggy turf dome, nests in its wall), the ledge shop (a wide mouth between white piers, its trade hung over it), the inn, the rope lift house (the keeper's room, and over the walk before it the tall frame its rope hangs from) and the gannet hall. A building on the rock stands RookeryParts.Rock before the rock's face; the rest of its depth is cut into it. The hut is in RookeryHutKit, the shops and the inn in RookeryShopKit, the lift in RookeryLiftKit, the hall in RookeryHallKit.
public static class RookeryLandingKit
{
    public const string Id = "rookery-landing", GalleryHouse = "cliff gallery house", NestHut = "nest hut", LedgeShop = "ledge shop", Inn = "cliff inn", LiftHouse = "rope lift", GannetHall = "the gannet hall";
    public static readonly string[] Kinds = { GalleryHouse, NestHut, LedgeShop, Inn, LiftHouse, GannetHall };
    public const float FloorTop = RookeryParts.FloorTop, DoorHigh = 2.12f, LeafHigh = 2.04f, Storey = 2.75f, LiftHigh = 6.6f;

    public static bool Has(string kit) => Array.IndexOf(Kinds, kit) >= 0;

    public static bool Tall(SettlementBuilding h) => h.eaves > 4f;

    public static bool Nested(SettlementBuilding h) => h.kit == GalleryHouse && U(h.seed, 2, 8901) < 0.6f;

    public static string LeafOf(SettlementBuilding h) => h.kit is GalleryHouse && U(h.seed, 3, 8901) < 0.24f || h.kit == Inn ? Yolk : U(h.seed, 4, 8901) < 0.5f ? CityLooks.OldPlank : CityLooks.WornPlank;

    public static KitRecipe Make(SettlementBuilding h, Func<Vector2, float> below = null)
    {
        var role = h.kit switch { GannetHall => BuildingRole.Great, GalleryHouse => BuildingRole.House, NestHut => BuildingRole.PoorHouse, LiftHouse => BuildingRole.Works, _ => BuildingRole.Shop };
        var r = new KitRecipe(Id, h.kit, role, false, h.wide, h.deep, h.seed) { floor = FloorTop };
        var g = new Grown(r);
        Func<Vector2, float> ground = below ?? (_ => 0f);
        switch (h.kit)
        {
            case GalleryHouse: House(r, g, h, ground); break;
            case NestHut: RookeryHutKit.Hut(r, g, h, ground); break;
            case LedgeShop: RookeryShopKit.Shop(r, g, h, ground); break;
            case Inn: RookeryShopKit.InnOf(r, g, h, ground); break;
            case LiftHouse: RookeryLiftKit.Lift(r, g, h, ground); break;
            case GannetHall: RookeryHallKit.Hall(r, g, h, ground); break;
            default: throw new ArgumentException($"the rookery landing has no kind {h.kit}: one of {string.Join(", ", Kinds)}");
        }
        return r;
    }

    public static string[] Features(SettlementBuilding h)
    {
        string With(bool has, string what) => (has ? "+" : "-") + what;
        return new[] { With(Tall(h), "tall"), With(h.lean, "porch or balcony"), With(Nested(h), "nests"), With(h.chimney, "flue"), With(LeafOf(h) == Yolk, "yolk door"), With(h.mirrored, "mirrored"), h.household.use, With(h.wide > 6.2f, "wide") };
    }

    public static string Said(SettlementBuilding h)
    {
        var more = new List<string>();
        if (h.kit == GalleryHouse)
        {
            more.Add(Tall(h) ? "two floors" : "one floor");
            if (h.lean) more.Add(Tall(h) ? "a scrub balcony" : "a tussock porch");
            if (Nested(h)) more.Add("nest ledges");
            if (h.chimney) more.Add("a flue");
        }
        return more.Count == 0 ? h.household.name : $"{h.household.name}: {string.Join(", ", more)}";
    }

    internal static float Lowest(SettlementBuilding h, Func<Vector2, float> ground)
    {
        float low = 0f;
        for (int i = 0; i <= 5; i++)
            foreach (float z in new[] { 0.2f, 0.9f, 1.6f }) low = Mathf.Min(low, ground(new Vector2(h.wide * i / 5f, z)));
        return Mathf.Max(low, -1.6f) - 0.25f;
    }

    internal static FrontForm Front(SettlementBuilding h, float bow, float inset = 0.2f) => new() { from = inset, to = h.wide - inset, high = h.eaves, bow = bow, seed = h.seed };

    internal static void Rooms(KitRecipe r, Grown g, SettlementBuilding h, FrontForm f, float x0, float x1, float back, bool tall, float high)
    {
        float middle = h.wide * 0.5f, z0 = f.Z(middle, 0f) + f.thick + 0.05f;
        bool lived = RookeryRooms.Households.TryGetValue(h.household.name, out var own) || RookeryRooms.Households.TryGetValue(h.household.use, out own);
        if (!lived) own = ("bed hearth", "", "birds");
        var low = new RoomForm { front = f, x0 = x0, x1 = x1, z0 = z0, z1 = back, y = 0f, high = tall ? (Storey - 0.05f) / 0.62f : high, stair = tall, stairLeft = U(h.seed, 12, 8901) < 0.5f, open = tall };
        RookeryRooms.Cut(r, g, low, h.seed);
        RookeryRooms.Floored(r, low, RookeryParts.Burrow, 0.1f);
        RookeryRooms.Mat(r, low, h.household.standing, h.seed);
        RookeryRooms.Furnish(r, g, low, own.down, own.hooks, h.seed);
        r.Glow(SolidShape.Dome, RookeryParts.Flame, new Vector3(middle, 1.9f, (z0 + back) * 0.5f), Vector3.one * 0.35f, Quaternion.identity);
        if (!tall) return;
        var up = new RoomForm { front = f, x0 = x0, x1 = x1, z0 = z0 + 0.12f, z1 = back, y = Storey, high = f.high - Storey - 0.05f };
        RookeryRooms.Cut(r, g, up, h.seed + 5);
        float a = low.stairLeft ? x0 - 0.2f : x1 - RookeryRooms.StairWide - 0.02f, b = low.stairLeft ? x0 + RookeryRooms.StairWide + 0.02f : x1 + 0.2f;
        RookeryRooms.Floored(r, up, CityLooks.WornPlank, 0.13f, a, b, RookeryRooms.StairFoot(low) + RookeryRooms.OverFoot, RookeryRooms.StairHead(low));
        RookeryRooms.Stair(r, g, low, Storey, h.seed);
        RookeryRooms.Joists(g, low, Storey - 0.13f, h.seed);
        up.stair = true;
        up.stairLeft = low.stairLeft;
        RookeryRooms.Furnish(r, g, up, own.up, "lamp", h.seed + 9);
        r.Glow(SolidShape.Dome, RookeryParts.Flame, new Vector3(middle, Storey + 1.7f, (z0 + back) * 0.5f), Vector3.one * 0.35f, Quaternion.identity);
    }

    internal static void Entered(KitRecipe r, FrontForm f, FrontHole door, float inner0, float inner1, float back, string leaf, bool pair = false)
    {
        float face = f.Z(door.at, 1f), plane = face + f.thick + 0.16f + TimberParts.LeafThick, front = plane + (leaf == null ? 0.1f : KitRecipe.Body + (pair ? 0.5f : 1f) * door.wide * 0.62f), half = door.wide * 0.5f;
        r.Door(door.at, door.wide, Mathf.Min(door.high, 3.4f), face, FloorTop);
        r.Threshold(new Vector3(door.at - half + 0.08f, FloorTop, face), new Vector3(door.at + half - 0.08f, FloorTop + 1.98f, front), face);
        r.Room(new Vector3(inner0, FloorTop, front), new Vector3(inner1, FloorTop + 1.98f, back));
        r.Begin(KitPart.Footing, Black);
        r.Box(Black, new Vector3(door.at - half - 0.12f, -0.2f, face - 0.3f), new Vector3(door.at + half + 0.12f, FloorTop - 0.005f, face + f.thick + 0.1f));
        if (leaf != null) TimberParts.Hang(r, leaf, door.at, plane, door.wide - 0.03f, Mathf.Min(LeafHigh, door.high - 0.05f), FloorTop, face, 1, pair);
    }

    internal static void DoorSteps(KitRecipe r, FrontForm f, FrontHole door, Func<Vector2, float> ground)
    {
        float face = f.Z(door.at, 0f) - 0.3f, low = ground(new Vector2(door.at, face - 0.4f));
        if (low < -1.8f) return;
        int n = Mathf.Clamp(Mathf.CeilToInt((-low - 0.05f) / 0.19f), 0, 9);
        r.Begin(KitPart.Stair, Black);
        for (int k = 0; k < n; k++) r.Box(k % 2 == 0 ? Black : RookeryParts.Deep, new Vector3(door.at - door.wide * 0.5f - 0.2f - 0.05f * k, low - 0.3f, face - 0.32f * (k + 1)), new Vector3(door.at + door.wide * 0.5f + 0.2f + 0.05f * k, -0.17f * (k + 1), face - 0.32f * k + 0.05f));
        r.Begin(KitPart.Footing, Black);
    }

    static void NestPanel(KitRecipe r, Grown g, FrontForm f, float at, float low, float wide, int rows, int seed)
    {
        for (int k = 0; k < rows; k++)
        {
            float y = low + 0.72f * k;
            RookeryParts.Slabs(r, f, at - wide * 0.5f, at + wide * 0.5f, y, 0.09f, 0.34f, seed + k, Black, 1.3f);
            int n = Mathf.RoundToInt(wide / 0.55f);
            for (int i = 0; i < n; i++)
            {
                if (U(seed + k, i, 8911) < 0.28f) continue;
                float x = at + wide * ((i + 0.5f) / n - 0.5f);
                var side = f.Side(x, y);
                RookeryBirds.Standing(g, f.At(x, y + 0.09f, 0.18f), Mathf.Atan2(side.z, -side.x) * Mathf.Rad2Deg + 130f * (U(seed + k, i, 8912) - 0.5f), 0.74f, seed + i + 9 * k, U(seed + k, i, 8913) < 0.6f);
            }
        }
    }

    internal static void Perch(Grown g, FrontForm f, float y, float proud, int seed, float share)
    {
        for (float x = f.from + 0.4f; x < f.to - 0.3f; x += 0.6f)
        {
            int n = Mathf.RoundToInt(x * 10f);
            if (U(seed, n, 8914) > share) continue;
            RookeryBirds.Standing(g, f.At(x, y, proud), 180f + 150f * (U(seed, n, 8915) - 0.5f), 0.8f, seed + n);
        }
    }

    static void House(KitRecipe r, Grown g, SettlementBuilding h, Func<Vector2, float> ground)
    {
        bool tall = Tall(h);
        var f = Front(h, 1.15f + 0.25f * U(h.seed, 5, 8901));
        float side = U(h.seed, 6, 8901) < 0.5f ? 0f : 0.09f * h.wide, middle = h.wide * 0.5f;
        var door = new FrontHole(middle, 0f, 1.05f, DoorHigh, true);
        f.holes.Add(door);
        var panes = new List<FrontHole> { new(middle - 0.27f * h.wide - 0.1f, 1.05f, 0.52f, 0.58f) };
        if (!Nested(h) || tall) panes.Add(new(middle + 0.27f * h.wide + 0.1f, 1.2f, 0.42f, 0.46f));
        if (tall)
        {
            if (h.lean) f.holes.Add(new FrontHole(middle + side, Storey + 0.05f, 0.85f, 1.85f, true));
            else panes.Add(new(middle + side, Storey + 0.95f, 0.6f, 0.66f));
            panes.Add(new(middle - 0.28f * h.wide, Storey + 1.05f, 0.42f, 0.5f));
            if (h.wide > 6.2f) panes.Add(new(middle + 0.3f * h.wide, Storey + 0.95f, 0.4f, 0.5f));
        }
        f.holes.AddRange(panes);
        RookeryParts.Wall(r, g, f, Lowest(h, ground));
        foreach (var p in panes) RookeryParts.Window(r, g, f, p, U(h.seed, (int)(p.at * 7f + p.low * 3f), 8902) < 0.75f);
        RookeryParts.Jambs(r, f, door);
        RookeryParts.Shag(g, f, door.at - 0.85f, door.at + 0.85f, door.high + 0.22f, 0.36f, 0.24f, h.seed + 5, 0.26f, f.Z(door.at, 2.3f) + 0.05f);
        if (tall)
        {
            RookeryParts.Slabs(r, f, f.from + 0.3f, f.to - 0.3f, Storey - 0.02f, 0.12f, h.lean ? 0.08f : 0.24f, h.seed + 31);
            if (!h.lean) Perch(g, f, Storey + 0.1f, 0.12f, h.seed, 0.4f);
        }
        RookeryParts.Brow(r, g, f, 0.5f + 0.15f * U(h.seed, 7, 8901), 0.62f + 0.4f * U(h.seed, 8, 8901), h.seed + 11);
        Perch(g, f, f.high + 0.7f, 0f, h.seed + 3, 0.22f);
        if (Nested(h)) NestPanel(r, g, f, tall ? middle - 0.27f * h.wide : middle + 0.27f * h.wide, tall ? 1.95f : 0.95f, Mathf.Min(1.7f, h.wide * 0.3f), tall ? 1 : 2, h.seed + 21);
        if (h.lean && tall) Balcony(r, g, f, middle + side - 1.15f, middle + side + 1.15f, Storey, 1.05f, h.seed);
        if (h.lean && !tall) Porch(g, f, middle, h.wide * 0.34f, 2.62f, 1.05f, ground, h.seed);
        if (h.chimney) Flue(g, new Vector3(f.from + 0.16f * h.wide, f.high + 0.3f, f.rock + 0.15f), 1.25f, h.seed);
        if (Mathf.Abs(U(h.seed, 9, 8901)) < 0.6f) RookeryParts.OilBowl(r, g, f.At(middle + 0.95f, 1.75f, 0.2f), 0.12f, 0.8f);
        DoorSteps(r, f, door, ground);
        float back = h.deep - 0.25f, x0 = 0.55f, x1 = h.wide - 0.55f;
        Rooms(r, g, h, f, x0, x1, back, tall, 2.75f);
        Entered(r, f, door, x0 + 1.3f, x1 - 1.3f, back - 1.35f, LeafOf(h));
    }

    public static void Balcony(KitRecipe r, Grown g, FrontForm f, float x0, float x1, float y, float out_, int seed)
    {
        r.Begin(KitPart.Decking, Scrub);
        float z1 = Mathf.Min(f.Z(x0, y), f.Z(x1, y)), mid = f.Z((x0 + x1) * 0.5f, y), z0 = mid - out_;
        int n = Mathf.RoundToInt((x1 - x0) / 0.2f);
        for (int k = 0; k < n; k++) r.Box(k % 3 == 1 ? CityLooks.OldPlank : Scrub, new Vector3(Mathf.Lerp(x0, x1, k / (float)n) + 0.012f, y - 0.06f, z0 - 0.06f * U(seed, k, 8921)), new Vector3(Mathf.Lerp(x0, x1, (k + 1f) / n) - 0.012f, y, Mathf.Max(z1, mid) + 0.1f));
        for (int k = 0; k < 4; k++)
        {
            float x = Mathf.Lerp(x0 + 0.1f, x1 - 0.1f, k / 3f);
            RookeryParts.Pole(g, f.At(x, y - 1f, -0.05f), new Vector3(x, y - 0.08f, z0 + 0.12f), 0.05f, seed + k);
        }
        RookeryParts.Pole(g, new Vector3(x0 - 0.1f, y - 0.1f, z0 + 0.12f), new Vector3(x1 + 0.1f, y - 0.1f, z0 + 0.12f), 0.05f, seed + 5);
        RookeryParts.Rail(g, new[] { new Vector3(x0 + 0.05f, y, mid - 0.15f), new Vector3(x0 + 0.05f, y, z0 + 0.05f), new Vector3((x0 + x1) * 0.5f, y, z0 + 0.02f), new Vector3(x1 - 0.05f, y, z0 + 0.05f), new Vector3(x1 - 0.05f, y, mid - 0.15f) }, seed);
        if (U(seed, 3, 8922) < 0.75f) RookeryParts.Quilt(g, new Vector3(x0 + 0.25f, y + 1.06f, z0 - 0.06f), new Vector3((x0 + x1) * 0.5f - 0.1f, y + 1.04f, z0 - 0.08f), 0.95f, seed);
    }

    static void Porch(Grown g, FrontForm f, float middle, float half, float y, float out_, Func<Vector2, float> ground, int seed)
    {
        float z = f.Z(middle, y) - out_ - 0.05f;
        foreach (float s in new[] { -1f, 1f })
        {
            float x = middle + s * half;
            RookeryParts.Pole(g, new Vector3(x, ground(new Vector2(x, z)) - 0.2f, z), new Vector3(x, y - 0.12f, z), 0.07f, seed + (int)s);
            RookeryParts.Pole(g, new Vector3(x, y - 0.1f, z - 0.2f), f.At(x, y + 0.4f, -0.05f), 0.05f, seed + 3 + (int)s);
        }
        RookeryParts.Pole(g, new Vector3(middle - half - 0.3f, y - 0.1f, z), new Vector3(middle + half + 0.3f, y - 0.08f, z), 0.065f, seed + 9);
        Thatch(g, middle - half - 0.35f, middle + half + 0.35f, z - 0.4f, f.Z(middle, y) + 0.5f, y - 0.05f, y + 0.6f, seed);
    }

    public static void Thatch(Grown g, float x0, float x1, float z0, float z1, float low, float high, int seed)
    {
        int n = Mathf.Max(5, Mathf.RoundToInt((x1 - x0) / 0.33f));
        const int m = 4;
        Vector3 P(int i, int j, float down) => new(Mathf.Lerp(x0, x1, i / (float)n) + 0.05f * (U(seed + i, j, 8931) - 0.5f), Mathf.Lerp(low, high, j / (float)m) + 0.12f * Mathf.Sin(Mathf.PI * j / m) + 0.09f * U(seed + i, j, 8932) - down, Mathf.Lerp(z0, z1, j / (float)m) - 0.07f * U(seed + i, 9, 8933));
        for (int i = 0; i < n; i++)
            for (int j = 0; j < m; j++)
            {
                string look = U(seed + i, j, 8934) < 0.7f ? Straw : CityLooks.Thatch;
                g.Facet(P(i, j, 0f), P(i + 1, j + 1, 0f), P(i + 1, j, 0f), look);
                g.Facet(P(i, j, 0f), P(i, j + 1, 0f), P(i + 1, j + 1, 0f), look);
                g.Facet(P(i, j, 0.18f), P(i + 1, j, 0.18f), P(i + 1, j + 1, 0.18f), CityLooks.OldThatch);
                g.Facet(P(i, j, 0.18f), P(i + 1, j + 1, 0.18f), P(i, j + 1, 0.18f), CityLooks.OldThatch);
            }
        for (int j = 0; j < m; j++)
        {
            g.Facet(P(0, j, 0.18f), P(0, j + 1, 0.18f), P(0, j + 1, 0f), Straw);
            g.Facet(P(0, j, 0.18f), P(0, j + 1, 0f), P(0, j, 0f), Straw);
            g.Facet(P(n, j, 0.18f), P(n, j + 1, 0f), P(n, j + 1, 0.18f), Straw);
            g.Facet(P(n, j, 0.18f), P(n, j, 0f), P(n, j + 1, 0f), Straw);
        }
        for (int i = 0; i < n; i++)
        {
            g.Facet(P(i, 0, 0.18f), P(i, 0, 0f), P(i + 1, 0, 0f), Straw);
            g.Facet(P(i, 0, 0.18f), P(i + 1, 0, 0f), P(i + 1, 0, 0.18f), Straw);
        }
        var was = g.shown;
        g.shown = GrownShown.Whole;
        for (int i = 0; i < n * 7; i++)
        {
            var p = Vector3.Lerp(P(i / 7, 0, 0f), P(i / 7 + 1, 0, 0f), (i % 7) / 7f);
            RookeryParts.Tuft(g, p, new Vector3(0.1f * (U(seed, i, 8935) - 0.5f), -0.16f - 0.24f * U(seed, i, 8936), -0.05f), 0.04f, i % 3 == 0 ? CityLooks.Thatch : Straw);
        }
        g.shown = was;
    }

    internal static void Flue(Grown g, Vector3 at, float high, int seed)
    {
        g.Tube(new[] { at - Vector3.up * 0.5f, at + new Vector3(0.04f, high * 0.6f, 0f), at + Vector3.up * high }, t => 0.3f - 0.09f * t, 8, (i, j) => (i + j) % 3 == 0 ? RookeryParts.Deep : Black, (a, t) => 1f + 0.09f * Mathf.Sin(3f * a + 11f * t + seed));
    }

    public static void Fish(Grown g, Vector3 at, float size, float turn, int seed, bool hung = false)
    {
        g.Handled(HandWords.Caught, () =>
        {
            var q = hung ? Quaternion.Euler(90f, 0f, 0f) : Quaternion.Euler(0f, turn, 0f);
            Vector3 P(float x, float y, float z) => at + q * new Vector3(x, y, z) * size;
            g.Tube(new[] { P(0f, 0f, 0.5f), P(0f, 0f, 0.3f), P(0f, 0f, 0f), P(0f, 0f, -0.38f) }, t => size * (t < 0.5f ? 0.12f : 0.05f + 0.1f * (1f - t)), 6, (i, _) => i < 3 ? CityLooks.Slate : RookeryParts.Feather);
            Vector3 a = P(0f, 0f, -0.34f), b = P(0f, 0.12f, -0.54f), c = P(0f, -0.12f, -0.54f);
            g.Facet(a, b, c, CityLooks.Slate);
            g.Facet(a, c, b, CityLooks.Slate);
        });
    }
}
