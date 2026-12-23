using System;
using System.Collections.Generic;
using UnityEngine;

// The rookery landing's own kinds of building (docs/design/studies/city-from-ground/quarters/rookery/, the guide docs/design/cities/rookery/architecture.md), each a building kit recipe made from the settlement plan's building and entered by a real door: the gallery house (a bowed white front closing a room cut in the rock, one floor or two), the nest-ledge hut (a dry-stone basalt hut under a shaggy turf dome, nests in its wall), the ledge shop (a wide mouth between white piers, its trade hung over it), the inn, the rope lift house (the keeper's room, and over the walk before it the tall frame its rope hangs from) and the gannet hall. A building on the rock stands RookeryParts.Rock before the rock's face; the rest of its depth is cut into it.
public static class RookeryLandingKit
{
    public const string Id = "rookery-landing", GalleryHouse = "cliff gallery house", NestHut = "nest hut", LedgeShop = "ledge shop", Inn = "cliff inn", LiftHouse = "rope lift", GannetHall = "the gannet hall";
    public static readonly string[] Kinds = { GalleryHouse, NestHut, LedgeShop, Inn, LiftHouse, GannetHall };
    public const float FloorTop = RookeryParts.FloorTop, DoorHigh = 2.12f, LeafHigh = 2.04f, Storey = 2.75f, LiftHigh = 6.6f;
    const string White = RookeryParts.White, Black = RookeryParts.Black, Scrub = RookeryParts.Scrub, Straw = RookeryParts.Straw, Turf = RookeryParts.Turf, Yolk = RookeryParts.Yolk;

    static float U(int seed, int k, int salt) => RookeryParts.U(seed, k, salt);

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
            case NestHut: Hut(r, g, h, ground); break;
            case LedgeShop: Shop(r, g, h, ground); break;
            case Inn: InnOf(r, g, h, ground); break;
            case LiftHouse: Lift(r, g, h, ground); break;
            case GannetHall: Hall(r, g, h, ground); break;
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

    static float Lowest(SettlementBuilding h, Func<Vector2, float> ground)
    {
        float low = 0f;
        for (int i = 0; i <= 5; i++)
            foreach (float z in new[] { 0.2f, 0.9f, 1.6f }) low = Mathf.Min(low, ground(new Vector2(h.wide * i / 5f, z)));
        return Mathf.Max(low, -1.6f) - 0.25f;
    }

    static FrontForm Front(SettlementBuilding h, float bow, float inset = 0.2f) => new() { from = inset, to = h.wide - inset, high = h.eaves, bow = bow, seed = h.seed };

    static void Cave(KitRecipe r, float x0, float x1, float z0, float z1, float high, bool walled = true)
    {
        r.Within = true;
        r.Begin(KitPart.Floor, RookeryParts.Burrow);
        r.Box(RookeryParts.Burrow, new Vector3(x0 - 0.3f, -0.08f, z0), new Vector3(x1 + 0.3f, FloorTop, z1 + 0.1f));
        r.Begin(KitPart.Wall, RookeryParts.Bare);
        r.Box(RookeryParts.Bare, new Vector3(x0 - 0.35f, high, z0), new Vector3(x1 + 0.35f, high + 0.1f, z1 + 0.2f));
        r.Box(RookeryParts.Bare, new Vector3(x0 - 0.35f, 0f, z1), new Vector3(x1 + 0.35f, high, z1 + 0.12f));
        r.Box(RookeryParts.Bare, new Vector3(x0 - 0.35f, 0f, z0), new Vector3(x0 - 0.2f, high, z1));
        r.Box(RookeryParts.Bare, new Vector3(x1 + 0.2f, 0f, z0), new Vector3(x1 + 0.35f, high, z1));
        r.Within = false;
    }

    static void Entered(KitRecipe r, FrontForm f, FrontHole door, float inner0, float inner1, float back, string leaf, bool pair = false)
    {
        float face = f.Z(door.at, 1f), plane = face + f.thick + 0.09f + TimberParts.LeafThick, front = plane + (leaf == null ? 0.1f : KitRecipe.Body + (pair ? 0.5f : 1f) * door.wide * 0.62f), half = door.wide * 0.5f;
        r.Door(door.at, door.wide, Mathf.Min(door.high, 3.4f), face, FloorTop);
        r.Threshold(new Vector3(door.at - half + 0.08f, FloorTop, face), new Vector3(door.at + half - 0.08f, FloorTop + 1.98f, front), face);
        r.Room(new Vector3(inner0, FloorTop, front), new Vector3(inner1, FloorTop + 1.98f, back));
        r.Begin(KitPart.Footing, Black);
        r.Box(Black, new Vector3(door.at - half - 0.12f, -0.1f, face - 0.3f), new Vector3(door.at + half + 0.12f, FloorTop - 0.005f, face + f.thick + 0.1f));
        if (leaf != null) TimberParts.Hang(r, leaf, door.at, plane, door.wide - 0.03f, Mathf.Min(LeafHigh, door.high - 0.05f), FloorTop, face, 1, pair);
    }

    static void DoorSteps(KitRecipe r, FrontForm f, FrontHole door, Func<Vector2, float> ground)
    {
        float face = f.Z(door.at, 0f) - 0.3f, low = ground(new Vector2(door.at, face - 0.4f));
        int n = Mathf.Clamp(Mathf.CeilToInt((-low - 0.05f) / 0.19f), 0, 9);
        r.Begin(KitPart.Stair, Black);
        for (int k = 0; k < n; k++) r.Box(k % 2 == 0 ? Black : RookeryParts.Deep, new Vector3(door.at - door.wide * 0.5f - 0.2f - 0.05f * k, low - 0.3f, face - 0.32f * (k + 1)), new Vector3(door.at + door.wide * 0.5f + 0.2f + 0.05f * k, -0.17f * (k + 1), face - 0.32f * k + 0.05f));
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

    static void Perch(Grown g, FrontForm f, float y, float proud, int seed, float share)
    {
        for (float x = f.from + 0.4f; x < f.to - 0.3f; x += 0.6f)
        {
            int n = Mathf.RoundToInt(x * 10f);
            if (U(seed, n, 8914) > share) continue;
            RookeryBirds.Standing(g, f.At(x, y, proud), 180f + 150f * (U(seed, n, 8915) - 0.5f), 0.8f, seed + n);
        }
    }

    static void Furnished(KitRecipe r, Grown g, float x0, float x1, float back, int seed, bool wide)
    {
        r.Within = true;
        g.within = true;
        float bed = Mathf.Min(1.9f, (x1 - x0) * 0.5f);
        r.Begin(KitPart.Plank, Black);
        r.Box(Black, new Vector3(x0 - 0.2f, 0.4f, back + 0.08f), new Vector3(x0 + bed, 0.54f, back + 1f));
        r.Box(RookeryParts.Feather, new Vector3(x0 - 0.1f, 0.54f, back + 0.12f), new Vector3(x0 + bed - 0.15f, 0.72f, back + 0.98f));
        r.Box(seed % 3 == 0 ? Yolk : RookeryParts.Streak, new Vector3(x0 + 0.35f, 0.55f, back + 0.1f), new Vector3(x0 + 0.75f, 0.74f, back + 1f));
        r.Box(Black, new Vector3(x1 - 0.9f, 0.68f, back + 0.12f), new Vector3(x1 + 0.2f, 0.78f, back + 0.9f));
        r.Box(Black, new Vector3(x1 - 0.55f, 0f, back + 0.3f), new Vector3(x1 - 0.25f, 0.68f, back + 0.65f));
        RookeryParts.Basket(g, new Vector3(x1 - 0.35f, 0.78f, back + 0.5f), 0.32f, seed);
        RookeryParts.OilBowl(r, g, new Vector3((x0 + x1) * 0.5f + 0.35f, 0f, back + 0.5f), 1.05f);
        if (wide) RookeryParts.Sack(g, new Vector3(x1 - 1.3f, 0f, back + 0.45f), 0.6f, seed);
        r.Within = false;
        g.within = false;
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
        float back = h.deep - 0.25f, z0 = f.Z(f.from + 0.7f, 0f) + 0.2f, x0 = 0.95f, x1 = h.wide - 0.95f;
        Cave(r, x0, x1, f.Z(middle, 0f) + f.thick, back, tall ? Storey - 0.12f : 2.6f);
        Entered(r, f, door, x0 + 0.35f, x1 - 0.35f, back - 1.45f, LeafOf(h));
        Furnished(r, g, x0, x1, back - 1.1f, h.seed, h.wide > 6.2f);
        if (z0 < 0f) r.Shut("never");
    }

    static void Balcony(KitRecipe r, Grown g, FrontForm f, float x0, float x1, float y, float out_, int seed)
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
        for (int i = 0; i < n * 4; i++)
        {
            var p = Vector3.Lerp(P(i / 4, 0, 0f), P(i / 4 + 1, 0, 0f), (i % 4) / 4f);
            RookeryParts.Tuft(g, p, new Vector3(0.08f * (U(seed, i, 8935) - 0.5f), -0.25f - 0.25f * U(seed, i, 8936), -0.05f), 0.06f, i % 3 == 0 ? CityLooks.Thatch : Straw);
        }
        g.shown = was;
    }

    static void Flue(Grown g, Vector3 at, float high, int seed)
    {
        g.Tube(new[] { at - Vector3.up * 0.5f, at + new Vector3(0.04f, high * 0.6f, 0f), at + Vector3.up * high }, t => 0.3f - 0.09f * t, 8, (i, j) => (i + j) % 3 == 0 ? RookeryParts.Deep : Black, (a, t) => 1f + 0.09f * Mathf.Sin(3f * a + 11f * t + seed));
    }

    static Vector3 Ringed(SettlementBuilding h, float a, float y, float proud)
    {
        float wide = h.wide * 0.5f - 0.25f - 0.09f * y + proud, deep = h.deep * 0.5f - 0.25f - 0.09f * y + proud;
        float c = Mathf.Cos(a), s = Mathf.Sin(a), reach = Mathf.Pow(Mathf.Pow(Mathf.Abs(c) / wide, 2.7f) + Mathf.Pow(Mathf.Abs(s) / deep, 2.7f), -1f / 2.7f);
        return new Vector3(h.wide * 0.5f + c * reach, y, h.deep * 0.5f + s * reach);
    }

    static void Hut(KitRecipe r, Grown g, SettlementBuilding h, Func<Vector2, float> ground)
    {
        const float thick = 0.45f, round = Mathf.PI * 2f, front = -Mathf.PI * 0.5f;
        float eaves = h.eaves, low = -0.3f, half = 0.52f, face = Ringed(h, front, 1f, 0f).z;
        for (int k = 0; k < 16; k++) low = Mathf.Min(low, ground(new Vector2(Ringed(h, round * k / 16f, 0f, 0f).x, Ringed(h, round * k / 16f, 0f, 0f).z)) - 0.2f);
        float window = front + 0.95f;
        bool Holed(float a, float y)
        {
            var p = Ringed(h, a, y, 0f);
            return p.z < h.deep * 0.5f && Mathf.Abs(p.x - h.wide * 0.5f) < half && y < DoorHigh - 0.05f;
        }
        r.Begin(KitPart.Wall, Black);
        int row = 0;
        for (float y = low; y < eaves - 0.05f; row++)
        {
            float next = Mathf.Min(eaves, y + 0.24f + 0.14f * U(h.seed, row, 8941)), mid = (y + next) * 0.5f;
            if (next > DoorHigh - 0.2f && y < DoorHigh - 0.15f) next = DoorHigh;
            int n = 0;
            for (float a = 0f; a < round - 0.02f; n++)
            {
                float step = (0.32f + 0.42f * U(h.seed * 3 + row, n, 8942)) / (h.wide * 0.5f), to = Mathf.Min(round, a + step);
                if (round - to < 0.12f) to = round;
                Vector3 p = Ringed(h, a, mid, 0f), q = Ringed(h, to, mid, 0f);
                if (!Holed(a, mid) && !Holed(to, mid) && !Holed((a + to) * 0.5f, mid))
                {
                    var way = q - p;
                    var turn = Quaternion.LookRotation(new Vector3(-way.z, 0f, way.x).normalized, Vector3.up);
                    float roll = U(h.seed * 5 + row, n, 8943), outBy = 0.09f * (U(h.seed * 7 + row, n, 8944) - 0.45f);
                    r.Add(SolidShape.Box, roll < 0.16f ? RookeryParts.Streak : roll < 0.5f ? RookeryParts.Deep : Black, (p + q) * 0.5f + turn * new Vector3(0f, 0f, thick * 0.5f - outBy), new Vector3(way.magnitude + 0.02f, next - y - 0.02f, thick), turn * Quaternion.Euler(0f, 0f, 5f * (U(h.seed * 9 + row, n, 8945) - 0.5f)));
                }
                a = to;
            }
            y = next;
        }
        void Sheet(float proud, GrownShown shown, string look, bool turned)
        {
            var was = g.shown;
            g.shown = shown;
            const int sides = 40;
            for (int k = 0; k < sides; k++)
                foreach (var (y0, y1) in new[] { (low, DoorHigh), (DoorHigh, eaves) })
                {
                    float a = round * k / sides, b = round * (k + 1) / sides;
                    if (Holed((a + b) * 0.5f, y0 + 0.1f) || Holed(a, y0 + 0.1f) || Holed(b, y0 + 0.1f)) continue;
                    Vector3 p = Ringed(h, a, y0, proud), q = Ringed(h, b, y0, proud), c = Ringed(h, b, y1, proud), d = Ringed(h, a, y1, proud);
                    if (turned) (q, d) = (d, q);
                    g.Facet(p, c, q, look);
                    g.Facet(p, d, c, look);
                }
            g.shown = was;
        }
        Sheet(-0.1f, GrownShown.Whole, RookeryParts.Deep, false);
        Sheet(0f, GrownShown.Plain, Black, false);
        g.within = true;
        Sheet(-thick, GrownShown.Always, RookeryParts.Deep, true);
        g.within = false;
        Dome(g, h, eaves, h.seed);
        r.Begin(KitPart.Post, Black);
        foreach (float s in new[] { -1f, 1f }) r.Box(Black, new Vector3(h.wide * 0.5f + s * 0.66f - 0.15f, -0.2f, face - 0.12f), new Vector3(h.wide * 0.5f + s * 0.66f + 0.15f, DoorHigh, face + thick));
        r.Box(Black, new Vector3(h.wide * 0.5f - 1f, DoorHigh, face - 0.3f), new Vector3(h.wide * 0.5f + 1f, DoorHigh + 0.24f, face + thick));
        r.Box(Black, new Vector3(h.wide * 0.5f - 0.65f, -0.35f, face - 0.4f), new Vector3(h.wide * 0.5f + 0.65f, FloorTop - 0.005f, face + thick));
        foreach (float a in new[] { window, front - 1.15f, 2.2f })
        {
            var p = Ringed(h, a, 1.25f, 0.02f);
            var q = Quaternion.LookRotation(new Vector3(h.wide * 0.5f - p.x, 0f, h.deep * 0.5f - p.z).normalized, Vector3.up);
            r.Add(SolidShape.Box, RookeryParts.Pane, p, new Vector3(0.4f, 0.36f, 0.06f), q);
            r.Add(SolidShape.Box, Black, p + Vector3.up * 0.27f, new Vector3(0.74f, 0.16f, 0.26f), q);
            r.Glow(SolidShape.Dome, RookeryParts.Pane, p - q * Vector3.forward * 0.35f, Vector3.one * 0.3f, Quaternion.identity);
        }
        for (int k = 0; k < 3; k++)
        {
            float a = front + (k == 0 ? 0.72f : k == 1 ? -0.66f : -1.9f), y = 1.62f + 0.12f * k;
            var p = Ringed(h, a, y, 0.1f);
            var out_ = new Vector3(p.x - h.wide * 0.5f, 0f, p.z - h.deep * 0.5f).normalized;
            r.Add(SolidShape.Box, Black, p, new Vector3(0.75f, 0.1f, 0.42f), Quaternion.LookRotation(out_, Vector3.up));
            RookeryBirds.Standing(g, p + Vector3.up * 0.05f + out_ * 0.04f, Mathf.Atan2(out_.x, out_.z) * Mathf.Rad2Deg + 40f, 0.72f, h.seed + k, true);
        }
        r.Within = true;
        r.Begin(KitPart.Floor, RookeryParts.Burrow);
        r.Box(RookeryParts.Burrow, new Vector3(0.8f, -0.1f, face + thick), new Vector3(h.wide - 0.8f, FloorTop, h.deep - 0.75f));
        r.Within = false;
        float plane = face + thick + 0.05f + TimberParts.LeafThick, start = plane + KitRecipe.Body + 0.62f, back = h.deep - 1.85f;
        r.Door(h.wide * 0.5f, 1f, DoorHigh, face, FloorTop);
        r.Threshold(new Vector3(h.wide * 0.5f - 0.44f, FloorTop, face), new Vector3(h.wide * 0.5f + 0.44f, FloorTop + 1.96f, start), face);
        r.Room(new Vector3(1.25f, FloorTop, start), new Vector3(h.wide - 1.25f, FloorTop + 1.96f, back));
        TimberParts.Hang(r, LeafOf(h), h.wide * 0.5f, plane, 0.98f, LeafHigh, FloorTop, face, 1, false);
        r.Within = true;
        g.within = true;
        r.Box(Black, new Vector3(1.05f, 0.36f, h.deep - 1.5f), new Vector3(2.5f, 0.48f, h.deep - 0.75f));
        r.Box(RookeryParts.Feather, new Vector3(1.1f, 0.48f, h.deep - 1.46f), new Vector3(2.4f, 0.62f, h.deep - 0.78f));
        RookeryParts.OilBowl(r, g, new Vector3(h.wide - 1.5f, 0f, h.deep - 1.3f), 0.9f);
        r.Within = false;
        g.within = false;
        var steps = new FrontForm { from = 0f, to = h.wide, rock = face, bow = 0f, seed = h.seed, high = 3f };
        DoorSteps(r, steps, new FrontHole(h.wide * 0.5f, 0f, 1f, 2f, true), ground);
    }

    static void Dome(Grown g, SettlementBuilding h, float eaves, int seed)
    {
        const int sides = 26, rows = 6;
        float rise = h.rise;
        Vector3 P(int i, int j)
        {
            float a = 2f * Mathf.PI * (i % sides) / sides, v = j / (float)rows, bump = 1f + 0.1f * (U(seed + i % sides, j, 8951) - 0.5f);
            var rim = Ringed(h, a, eaves, 0.42f);
            var c = new Vector3(h.wide * 0.5f, eaves, h.deep * 0.5f);
            return Vector3.Lerp(rim, c, Mathf.Pow(v, 1.5f)) * 1f + Vector3.up * ((rise * Mathf.Sin(Mathf.PI * 0.5f * Mathf.Pow(v, 0.75f)) + 0.06f) * bump);
        }
        for (int i = 0; i < sides; i++)
        {
            for (int j = 0; j < rows; j++)
            {
                string look = U(seed + i / 2, j, 8952) < 0.45f ? Straw : Turf;
                g.Facet(P(i, j), P(i, j + 1), P(i + 1, j + 1), look);
                g.Facet(P(i, j), P(i + 1, j + 1), P(i + 1, j), look);
            }
            var c = new Vector3(h.wide * 0.5f, eaves + 0.35f, h.deep * 0.5f);
            g.Facet(P(i, 0), P(i + 1, 0), c, CityLooks.OldThatch);
        }
        var was = g.shown;
        g.shown = GrownShown.Whole;
        for (int i = 0; i < sides * 4; i++)
        {
            var p = Vector3.Lerp(P(i / 4, 0), P(i / 4 + 1, 0), (i % 4) / 4f);
            RookeryParts.Tuft(g, p, new Vector3(0.1f * (U(seed, i, 8953) - 0.5f), -0.22f - 0.3f * U(seed, i, 8954), 0f), 0.08f, i % 3 == 0 ? Turf : Straw);
        }
        for (int i = 0; i < 46; i++) RookeryParts.Tuft(g, P((int)(sides * U(seed, i, 8955)), 1 + i % 4), new Vector3(0.12f * (U(seed, i, 8956) - 0.5f), 0.26f, 0.05f), 0.08f, i % 2 == 0 ? Turf : Straw);
        for (int k = 0; k < 5; k++)
        {
            Vector3 a = P(k * 5 + 1, 0), b = P(k * 5 + 14, 0), top = new(h.wide * 0.5f, eaves + rise + 0.14f, h.deep * 0.5f);
            g.Tube(new[] { a, P(k * 5 + 1, 2) + Vector3.up * 0.05f, P(k * 5 + 1, 4) + Vector3.up * 0.05f, top, P(k * 5 + 14, 4) + Vector3.up * 0.05f, P(k * 5 + 14, 2) + Vector3.up * 0.05f, b }, _ => 0.025f, 4, (_, _) => CityLooks.Rope, null, false);
            foreach (var p in new[] { a, b })
            {
                RookeryParts.Line(g, p, p - Vector3.up * 0.55f, 0f, 0.022f, 1);
                RookeryParts.Boulder(g, p - Vector3.up * 0.68f, new Vector3(0.3f, 0.26f, 0.3f), seed + k, RookeryParts.Deep);
            }
        }
        g.shown = was;
    }

    static void Shop(KitRecipe r, Grown g, SettlementBuilding h, Func<Vector2, float> ground)
    {
        var f = Front(h, 0.95f);
        f.square = 5f;
        float middle = h.wide * 0.5f;
        string trade = h.household.use;
        var door = new FrontHole(middle, 0f, 1.7f, 2.35f, true);
        f.holes.Add(door);
        var counter = new FrontHole(middle + 0.31f * h.wide, 0.95f, 1.2f, 1.15f);
        f.holes.Add(counter);
        RookeryParts.Wall(r, g, f, Lowest(h, ground), trade == "guano trader" ? (x, y) => y > f.high - 0.45f ? null : U((int)(x * 9f), (int)(y * 9f), 8961) < 0.6f ? Black : RookeryParts.Deep : null);
        RookeryParts.Jambs(r, f, door, 0.55f);
        RookeryParts.Slabs(r, f, counter.at - 0.8f, counter.at + 0.8f, counter.low - 0.14f, 0.14f, 0.55f, h.seed + 4, Black, 3f);
        RookeryParts.Slabs(r, f, counter.at - 0.75f, counter.at + 0.75f, counter.low + counter.high, 0.18f, 0.2f, h.seed + 5, Black, 3f);
        RookeryParts.Brow(r, g, f, 0.55f, 0.75f, h.seed + 11);
        Perch(g, f, f.high + 0.78f, 0f, h.seed + 3, 0.3f);
        Goods(r, g, f, trade, counter, h.seed);
        float z = f.Z(middle, 2.6f) - 1.5f, x0 = middle - 0.44f * h.wide, x1 = middle + 0.47f * h.wide;
        foreach (float x in new[] { x0 + 0.2f, x1 - 0.2f })
        {
            RookeryParts.Pole(g, new Vector3(x, ground(new Vector2(x, z)) - 0.2f, z), new Vector3(x, 2.5f, z), 0.075f, h.seed + (int)x);
            RookeryParts.Pole(g, new Vector3(x, 2.5f, z - 0.15f), f.At(x, 3.05f, -0.1f), 0.05f, h.seed + 7);
        }
        RookeryParts.Pole(g, new Vector3(x0, 2.5f, z), new Vector3(x1, 2.52f, z), 0.065f, h.seed + 9);
        Thatch(g, x0 - 0.1f, x1 + 0.1f, z - 0.4f, f.Z(middle, 3f) + 0.35f, 2.52f, 3.12f, h.seed);
        Sign(r, g, new Vector3(x0 + 0.95f, 2.42f, z - 0.12f), trade, h.seed);
        RookeryParts.OilBowl(r, g, f.At(middle - 1.15f, 1.7f, 0.2f), 0.12f, 0.9f);
        DoorSteps(r, f, door, ground);
        float back = h.deep - 0.25f, i0 = 0.85f, i1 = h.wide - 0.85f;
        Cave(r, i0, i1, f.Z(middle, 0f) + f.thick, back, 2.7f);
        Entered(r, f, door, i0 + 0.35f, i1 - 0.35f, back - 1.3f, LeafOf(h), true);
        r.Within = true;
        g.within = true;
        r.Begin(KitPart.Plank, Black);
        foreach (float y in new[] { 0.7f, 1.35f, 1.95f }) r.Box(Black, new Vector3(i0, y, back - 0.55f), new Vector3(i1, y + 0.09f, back));
        for (int k = 0; k < 7; k++) RookeryParts.Basket(g, new Vector3(Mathf.Lerp(i0 + 0.4f, i1 - 0.4f, k / 6f), k % 2 == 0 ? 0.79f : 1.44f, back - 0.3f), 0.36f, h.seed + k, trade == "egg seller" ? RookeryParts.Egg : trade == "feather seller" ? RookeryParts.Feather : null);
        RookeryParts.OilBowl(r, g, new Vector3(middle, 0f, back - 0.75f), 1.1f);
        g.within = false;
        r.Within = false;
    }

    static void Goods(KitRecipe r, Grown g, FrontForm f, string trade, FrontHole counter, int seed)
    {
        for (int k = 0; k < 3; k++)
        {
            var at = f.At(counter.at - 0.45f + 0.45f * k, counter.low + 0.02f, 0.26f);
            if (trade == "fishmonger") Fish(g, at + new Vector3(-0.1f, 0.05f, 0f), 0.55f, 40f * k, seed + k);
            else if (trade == "guano trader") RookeryParts.Sack(g, at, 0.3f, seed + k);
            else RookeryParts.Basket(g, at, 0.34f, seed + k, trade == "feather seller" ? RookeryParts.Feather : RookeryParts.Egg);
        }
        if (trade == "feather seller") RookeryParts.Quilt(g, f.At(f.from + 0.7f, 2.05f, 0.12f), f.At(f.from + 1.75f, 2.05f, 0.12f), 1.5f, 3);
        if (trade == "fishmonger") for (int k = 0; k < 4; k++) Fish(g, f.At(f.from + 0.6f + 0.32f * k, 1.6f, 0.14f), 0.62f, 90f, seed + 10 + k, true);
        if (trade == "guano trader") for (int k = 0; k < 5; k++) RookeryParts.Sack(g, f.At(f.from + 0.7f + 0.5f * (k % 3), k > 2 ? 0.55f : 0f, 0.35f), 0.52f, seed + k);
        if (trade == "egg seller") for (int k = 0; k < 3; k++) RookeryParts.Basket(g, f.At(f.from + 0.65f + 0.55f * k, 0f, 0.36f), 0.5f + 0.08f * (k % 2), seed + k);
    }

    public static void Fish(Grown g, Vector3 at, float size, float turn, int seed, bool hung = false)
    {
        var q = hung ? Quaternion.Euler(90f, 0f, 0f) : Quaternion.Euler(0f, turn, 0f);
        Vector3 P(float x, float y, float z) => at + q * new Vector3(x, y, z) * size;
        g.Tube(new[] { P(0f, 0f, 0.5f), P(0f, 0f, 0.3f), P(0f, 0f, 0f), P(0f, 0f, -0.38f) }, t => size * (t < 0.5f ? 0.12f : 0.05f + 0.1f * (1f - t)), 6, (i, _) => i < 3 ? CityLooks.Slate : RookeryParts.Feather);
        Vector3 a = P(0f, 0f, -0.34f), b = P(0f, 0.12f, -0.54f), c = P(0f, -0.12f, -0.54f);
        g.Facet(a, b, c, CityLooks.Slate);
        g.Facet(a, c, b, CityLooks.Slate);
    }

    static void Sign(KitRecipe r, Grown g, Vector3 at, string trade, int seed)
    {
        RookeryParts.Line(g, at, at - Vector3.up * 0.18f, 0f, 0.015f, 1);
        var c = at - Vector3.up * 0.5f;
        if (trade == "fishmonger") Fish(g, c + new Vector3(0f, 0.05f, 0f), 1f, 90f, seed);
        else if (trade == "guano trader") RookeryParts.Sack(g, c - Vector3.up * 0.3f, 0.45f, seed);
        else if (trade == "feather seller")
            for (int k = 0; k < 9; k++)
                foreach (float s in new[] { -1f, 1f })
                {
                    Vector3 p = c + new Vector3(0f, 0.3f - 0.09f * k, 0f), tip = p + new Vector3(s * 0.2f * Mathf.Sin(Mathf.PI * (k + 1.5f) / 11f), 0.12f, 0f), low = p - Vector3.up * 0.1f;
                    g.Facet(p, tip, low, RookeryParts.Feather);
                    g.Facet(p, low, tip, RookeryParts.Feather);
                }
        else if (trade == "inn")
        {
            g.Tube(new[] { c - Vector3.up * 0.28f, c - Vector3.up * 0.05f, c + Vector3.up * 0.2f }, t => 0.17f + 0.09f * t, 9, (_, j) => j == 1 ? Black : Yolk);
            g.Tube(new[] { c + new Vector3(0.22f, 0.12f, 0f), c + new Vector3(0.42f, 0.02f, 0f), c + new Vector3(0.19f, -0.16f, 0f) }, _ => 0.03f, 5, (_, _) => Yolk);
        }
        else RookeryParts.EggAt(g, c, 0.36f, trade == "egg seller" ? Yolk : RookeryParts.Egg);
        r.Begin(KitPart.Plank, Scrub);
    }

    static void InnOf(KitRecipe r, Grown g, SettlementBuilding h, Func<Vector2, float> ground)
    {
        var f = Front(h, 1.35f);
        f.square = 3.4f;
        float middle = h.wide * 0.5f;
        var door = new FrontHole(middle, 0f, 1.4f, 2.3f, true);
        f.holes.Add(door);
        f.holes.Add(new FrontHole(middle + 0.8f, Storey + 0.05f, 0.95f, 1.95f, true));
        var panes = new List<FrontHole>();
        foreach (float x in new[] { -0.33f, -0.2f, 0.21f, 0.34f }) panes.Add(new FrontHole(middle + x * h.wide, 1.05f, 0.6f, 0.72f));
        foreach (float x in new[] { -0.32f, -0.12f, 0.31f }) panes.Add(new FrontHole(middle + x * h.wide, Storey + 0.85f, 0.55f, 0.7f));
        f.holes.AddRange(panes);
        RookeryParts.Wall(r, g, f, Lowest(h, ground));
        foreach (var p in panes) RookeryParts.Window(r, g, f, p);
        RookeryParts.Jambs(r, f, door, 0.5f);
        RookeryParts.Slabs(r, f, f.from + 0.2f, f.to - 0.2f, Storey - 0.04f, 0.14f, 0.1f, h.seed + 31);
        RookeryParts.Brow(r, g, f, 0.7f, 1.05f, h.seed + 11, 0.5f);
        Perch(g, f, f.high + 0.95f, 0f, h.seed + 3, 0.35f);
        Balcony(r, g, f, middle - 0.36f * h.wide, middle + 0.36f * h.wide, Storey, 1.35f, h.seed);
        Flue(g, new Vector3(f.to - 1.5f, f.high + 0.3f, f.rock + 0.2f), 1.9f, h.seed);
        Flue(g, new Vector3(f.to - 2.3f, f.high + 0.3f, f.rock + 0.25f), 1.4f, h.seed + 1);
        Sign(r, g, new Vector3(middle - 1.7f, Storey - 0.25f, f.Z(middle, 2f) - 1.25f), "inn", h.seed);
        foreach (float s in new[] { -1f, 1f }) RookeryParts.OilBowl(r, g, f.At(middle + s * 1.15f, 1.85f, 0.22f), 0.12f, 1f);
        DoorSteps(r, f, door, ground);
        float back = h.deep - 0.25f, x0 = 0.95f, x1 = h.wide - 0.95f;
        Cave(r, x0, x1, f.Z(middle, 0f) + f.thick, back, Storey - 0.14f);
        Entered(r, f, door, x0 + 0.35f, x1 - 0.35f, back - 1.5f, LeafOf(h), true);
        Furnished(r, g, x0, x1, back - 1.1f, h.seed, true);
    }

    static void Lift(KitRecipe r, Grown g, SettlementBuilding h, Func<Vector2, float> ground)
    {
        var f = Front(h, 0.75f);
        f.square = 5f;
        float middle = h.wide * 0.5f, drop = h.rise, out_ = RookeryParts.Rock - LiftOut(h);
        var door = new FrontHole(middle, 0f, 1.5f, 2.2f, true);
        f.holes.Add(door);
        RookeryParts.Wall(r, g, f, Lowest(h, ground));
        RookeryParts.Jambs(r, f, door, 0.4f);
        RookeryParts.Brow(r, g, f, 0.5f, 0.6f, h.seed + 11);
        DoorSteps(r, f, door, ground);
        float back = h.deep - 0.25f, x0 = 0.8f, x1 = h.wide - 0.8f;
        Cave(r, x0, x1, f.Z(middle, 0f) + f.thick, back, 2.6f);
        Entered(r, f, door, x0 + 0.35f, x1 - 0.35f, back - 1.35f, LeafOf(h), true);
        r.Within = true;
        g.within = true;
        RookeryParts.OilBowl(r, g, new Vector3(x1 - 0.2f, 0f, back - 0.4f), 1.1f);
        g.Tube(new[] { new Vector3(x0 + 0.1f, 0.85f, back - 0.6f), new Vector3(x1 - 0.7f, 0.85f, back - 0.6f) }, _ => 0.24f, 9, (_, j) => j % 2 == 0 ? CityLooks.Rope : Scrub);
        r.Within = false;
        g.within = false;
        float top = LiftHigh, edge = out_ + 2.1f, tip = out_;
        var head = new Vector3(middle, top, tip);
        foreach (float s in new[] { -1f, 1f })
        {
            Vector3 footOut = new(middle + s * 1.75f, ground(new Vector2(middle + s * 1.75f, edge)) - 0.3f, edge), kneeIn = new(middle + s * 1.35f, f.high + 0.3f, RookeryParts.Rock - 0.2f), peak = new(middle + s * 0.42f, top + 0.25f, tip - 0.35f);
            RookeryParts.Pole(g, footOut, peak, 0.13f, h.seed + (int)s);
            RookeryParts.Pole(g, footOut + new Vector3(s * 0.12f, 0f, 0.5f), new Vector3(middle + s * 0.8f, top - 0.5f, edge - 0.2f), 0.1f, h.seed + 3 + (int)s);
            RookeryParts.Pole(g, kneeIn, peak + new Vector3(0f, -0.15f, 0.5f), 0.1f, h.seed + 5 + (int)s);
            RookeryParts.Pole(g, Vector3.Lerp(footOut, peak, 0.45f), Vector3.Lerp(kneeIn, peak, 0.45f), 0.06f, h.seed + 7);
            RookeryParts.Lashed(g, Vector3.Lerp(footOut, peak, 0.97f), 0.17f);
        }
        foreach (float t in new[] { 0.42f, 0.7f }) RookeryParts.Pole(g, Vector3.Lerp(new Vector3(middle - 1.75f, 0f, edge), new Vector3(middle - 0.42f, top, tip), t) - Vector3.right * 0.3f, Vector3.Lerp(new Vector3(middle + 1.75f, 0f, edge), new Vector3(middle + 0.42f, top, tip), t) + Vector3.right * 0.3f, 0.07f, h.seed + 9);
        RookeryParts.Pole(g, new Vector3(middle - 0.85f, top, tip), new Vector3(middle + 0.85f, top, tip), 0.11f, h.seed + 12);
        g.Tube(new[] { head + new Vector3(-0.12f, -0.12f, 0f), head + new Vector3(0.12f, -0.12f, 0f) }, _ => 0.34f, 12, (_, _) => CityLooks.OldPlank);
        g.Tube(new[] { head + new Vector3(-0.05f, -0.12f, 0f), head + new Vector3(0.05f, -0.12f, 0f) }, _ => 0.37f, 12, (_, _) => Yolk);
        var drum = new Vector3(middle, 0.95f, f.Z(middle, 1f) - 1.15f);
        RookeryParts.Line(g, head + new Vector3(0f, 0.2f, 0.3f), new Vector3(middle + 1.45f, 2.9f, f.Z(middle, 2f) - 0.2f), 0.1f, 0.035f, 4);
        float hang = h.lean ? drop * 0.42f : 1.2f;
        if (drum.y > 9f) hang = drop;
        RookeryParts.Line(g, head - new Vector3(0.18f, 0.12f, 0.34f), head - new Vector3(0.18f, hang + top - 1.9f, 0.34f), 0f, 0.035f, 1);
        RookeryParts.Line(g, head + new Vector3(0.18f, -0.12f, -0.34f), head + new Vector3(0.18f, -drop - top + 0.6f, -0.34f), 0f, 0.03f, 1);
        Car(g, new Vector3(middle, 0f - hang, tip - 0.34f), h.seed);
        for (int k = 0; k < 3; k++)
        {
            float t = 0.35f + 0.25f * k;
            RookeryParts.Hung(g, head + new Vector3(0.75f - 0.5f * k, 0.05f, 0f), head + new Vector3(0.35f - 0.5f * k, 0.05f, 0f), 0.55f + 0.2f * t, k == 1 ? Yolk : RookeryParts.Feather, h.seed + k);
        }
        RookeryParts.OilBowl(r, g, f.At(middle - 1.2f, 1.75f, 0.2f), 0.12f, 0.9f);
        RookeryBirds.Standing(g, new Vector3(middle + 0.75f, top + 0.1f, tip), 150f, 0.85f, h.seed);
    }

    public static float LiftOut(SettlementBuilding h) => h.lean ? 5.9f : 7.1f;

    static void Car(Grown g, Vector3 at, int seed)
    {
        const int sides = 14;
        g.Tube(new[] { at, at + Vector3.up * 0.06f, at + Vector3.up * 0.5f, at + Vector3.up * 1.02f }, t => 0.62f + 0.2f * t, sides, (i, j) => (i + j) % 2 == 0 ? Scrub : CityLooks.Plait, null, false);
        g.Sheet(sides, 1, (i, j) => at + new Vector3(j * 0.66f * Mathf.Cos(2f * Mathf.PI * i / sides), 0.12f, j * 0.66f * Mathf.Sin(2f * Mathf.PI * i / sides)), (_, _) => CityLooks.OldPlait, true);
        g.Tube(Ring(at + Vector3.up * 1.03f, 0.84f), _ => 0.05f, 6, (_, _) => Scrub, null, false);
        g.Tube(Ring(at + Vector3.up * 0.55f, 0.76f), _ => 0.035f, 5, (_, _) => Yolk, null, false);
        for (int k = 0; k < 4; k++)
        {
            float a = Mathf.PI * (0.25f + 0.5f * k);
            RookeryParts.Line(g, at + new Vector3(0.82f * Mathf.Cos(a), 1.03f, 0.82f * Mathf.Sin(a)), at + new Vector3(0f, 2.55f, 0f), 0f, 0.025f, 1);
        }
        RookeryParts.Basket(g, at + new Vector3(0.25f, 0.13f, 0.1f), 0.42f, seed);
    }

    static Vector3[] Ring(Vector3 at, float round)
    {
        var path = new Vector3[17];
        for (int k = 0; k <= 16; k++) path[k] = at + new Vector3(round * Mathf.Cos(Mathf.PI * k / 8f), 0f, round * Mathf.Sin(Mathf.PI * k / 8f));
        return path;
    }

    static void Hall(KitRecipe r, Grown g, SettlementBuilding h, Func<Vector2, float> ground)
    {
        var f = Front(h, 1.5f);
        f.square = 6f;
        f.lean = 0.045f;
        f.thick = 0.7f;
        f.returns = 7f;
        float middle = h.wide * 0.5f, each = 4.5f;
        const float tall = 5.4f, wide = 2.3f;
        for (int k = -1; k <= 1; k++) f.holes.Add(new FrontHole(middle + each * k, 0f, wide, tall, true));
        var panes = new List<FrontHole>();
        for (int k = 0; k < 2; k++)
            foreach (float s in new[] { -1f, 1f }) panes.Add(new FrontHole(middle + s * (8.2f + 0.02f * k), 1.4f + 3.2f * k, 0.6f, 1.3f));
        f.holes.AddRange(panes);
        RookeryParts.Wall(r, g, f, Lowest(h, ground), (x, y) => y > 6.5f && y < 11.4f && Mathf.Abs(x - middle) < 8.4f - 0.24f * Mathf.Abs(y - 9f) ? U((int)(x * 7f), (int)(y * 7f), 8971) < 0.7f ? Black : RookeryParts.Deep : null);
        foreach (var p in panes) RookeryParts.Window(r, g, f, p);
        for (int k = -1; k <= 1; k++) RookeryParts.Jambs(r, f, new FrontHole(middle + each * k, 0f, wide, tall, true), 0.6f);
        foreach (float x in new[] { -10.3f, -6.75f, -2.25f, 2.25f, 6.75f, 10.3f })
        {
            float high = Mathf.Abs(x) > 6f ? h.eaves : 6.2f, w = Mathf.Abs(x) > 9f ? 1.5f : 0.95f;
            r.Begin(KitPart.Post, White);
            for (float y = Lowest(h, ground); y < high; y += 0.55f)
            {
                float step = 0.62f * (1f - y / (high * 1.7f)) + 0.1f, jog = 0.05f * (U(h.seed + (int)(x * 4f), (int)(y * 5f), 8972) - 0.5f);
                r.Box(U(h.seed + (int)(x * 4f), (int)(y * 5f), 8973) < 0.2f ? RookeryParts.Streak : White, new Vector3(middle + x - w * 0.5f + jog, y, f.Z(Mathf.Clamp(middle + x, f.from, f.to), y) - step), new Vector3(middle + x + w * 0.5f + jog, Mathf.Min(high, y + 0.535f), f.Z(Mathf.Clamp(middle + x, f.from, f.to), y) + 0.2f));
            }
        }
        RookeryParts.Slabs(r, f, f.from, f.to, 6.1f, 0.3f, 0.75f, h.seed + 41, Black, 1.6f);
        Perch(g, f, 6.4f, 0.45f, h.seed + 2, 0.4f);
        Gannet(g, f, middle, 9f, h.seed);
        RookeryParts.Slabs(r, f, f.from - 0.2f, f.to + 0.2f, 11.6f, 0.3f, 0.55f, h.seed + 43, Black, 1.6f);
        RookeryParts.Brow(r, g, f, 1.25f, 1.7f, h.seed + 11, 0.8f, 6f);
        Perch(g, f, f.high + 1.4f, 0.2f, h.seed + 3, 0.55f);
        foreach (float x in new[] { -6.75f, -2.25f, 2.25f, 6.75f }) RookeryParts.OilBowl(r, g, new Vector3(middle + x, 0f, f.Z(middle + x, 0f) - 1.15f), 1.35f, 1.9f);
        float back = h.deep - 0.4f, x0 = 2f, x1 = h.wide - 2f, face = f.Z(middle, 1f), start = face + f.thick + 0.45f;
        Cave(r, x0, x1, face + f.thick, back, 6f);
        r.Door(middle, wide, 3.4f, face, FloorTop);
        for (int k = -1; k <= 1; k++) r.Threshold(new Vector3(middle + each * k - wide * 0.5f + 0.1f, FloorTop, f.Z(middle + each * k, 1f)), new Vector3(middle + each * k + wide * 0.5f - 0.1f, FloorTop + 3.3f, start), f.Z(middle + each * k, 1f));
        r.Room(new Vector3(x0 + 1.9f, FloorTop, start), new Vector3(x1 - 1.9f, FloorTop + 3.3f, back - 2.6f));
        r.Within = true;
        g.within = true;
        r.Begin(KitPart.Plank, Black);
        foreach (float s in new[] { -1f, 1f })
        {
            float x = s < 0f ? x0 : x1;
            r.Box(Black, new Vector3(Mathf.Min(x, x - s * 1.1f), 0.38f, start + 0.2f), new Vector3(Mathf.Max(x, x - s * 1.1f), 0.52f, back - 1f));
            for (int k = 0; k < 4; k++) RookeryParts.OilBowl(r, g, new Vector3(x - s * 0.35f, 0.5f, Mathf.Lerp(start + 1f, back - 1.6f, k / 3f)), 1.15f, 1.3f);
        }
        r.Box(Black, new Vector3(middle - 2.4f, 0f, back - 1.9f), new Vector3(middle + 2.4f, 0.5f, back - 0.4f));
        g.Tube(new[] { new Vector3(middle, 0.5f, back - 1.1f), new Vector3(middle + 0.1f, 1.2f, back - 1.1f), new Vector3(middle, 1.9f, back - 1.1f) }, t => 0.75f * (1f - 0.85f * t), 8, (_, _) => RookeryParts.Flame);
        r.Glow(SolidShape.Dome, RookeryParts.Flame, new Vector3(middle, 1.6f, back - 1.4f), Vector3.one * 2f, Quaternion.identity);
        g.within = false;
        r.Within = false;
        DoorSteps(r, f, f.holes[1], ground);
    }

    static void Gannet(Grown g, FrontForm f, float middle, float y, int seed)
    {
        Vector3 P(float x, float up, float proud) => f.At(middle + x, y + up, 0.08f + proud);
        void Raised(Vector2[] line, float proud, string look)
        {
            var c = Vector2.zero;
            foreach (var p in line) c += p / line.Length;
            for (int k = 0; k < line.Length; k++)
            {
                Vector2 a = line[k], b = line[(k + 1) % line.Length];
                bool turns = (a.x - c.x) * (b.y - c.y) - (a.y - c.y) * (b.x - c.x) > 0f;
                if (turns) (a, b) = (b, a);
                g.Facet(P(a.x, a.y, 0f), P(b.x, b.y, 0f), P(c.x, c.y, proud), look);
            }
        }
        foreach (float s in new[] { -1f, 1f })
        {
            Vector2 V(float a, float b) => new(a * s, b);
            Raised(new[] { V(0.2f, 0.75f), V(2.4f, 1.55f), V(2.5f, 0.45f), V(0.3f, -0.55f) }, 0.4f, White);
            Raised(new[] { V(2.4f, 1.55f), V(4.4f, 1.2f), V(4.1f, 0.2f), V(2.5f, 0.45f) }, 0.32f, White);
            Raised(new[] { V(4.4f, 1.2f), V(5.6f, 0.55f), V(5.1f, -0.35f), V(4.1f, 0.2f) }, 0.26f, White);
            for (int k = 0; k < 4; k++) Raised(new[] { V(4.5f + 0.3f * k, 1.05f - 0.22f * k), V(4.85f + 0.3f * k, 0.9f - 0.24f * k), V(6.5f - 0.35f * k, -0.75f - 0.35f * k), V(6.2f - 0.4f * k, -0.7f - 0.3f * k) }, 0.3f, CityLooks.Soot);
            for (int k = 0; k < 5; k++) Raised(new[] { V(0.5f + 0.75f * k, 0.1f + 0.1f * k), V(1.15f + 0.75f * k, 0.16f + 0.1f * k), V(1.05f + 0.78f * k, -0.75f + 0.06f * k), V(0.6f + 0.78f * k, -0.7f + 0.06f * k) }, 0.2f, RookeryParts.Streak);
        }
        Raised(new[] { new Vector2(-0.55f, 0.75f), new Vector2(0f, 1.05f), new Vector2(0.55f, 0.75f), new Vector2(0.42f, -1f), new Vector2(0f, -2.1f), new Vector2(-0.42f, -1f) }, 0.75f, White);
        Raised(new[] { new Vector2(-0.38f, 0.85f), new Vector2(-0.3f, 1.55f), new Vector2(0f, 1.8f), new Vector2(0.3f, 1.55f), new Vector2(0.38f, 0.85f) }, 0.85f, Yolk);
        Raised(new[] { new Vector2(-0.17f, 1.6f), new Vector2(0f, 2.45f), new Vector2(0.17f, 1.6f) }, 0.6f, RookeryParts.Streak);
        Raised(new[] { new Vector2(-0.22f, -1.7f), new Vector2(0.22f, -1.7f), new Vector2(0f, -2.5f) }, 0.4f, CityLooks.Soot);
    }
}
