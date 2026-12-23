using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The cap quarter's own kinds of building (docs/design/studies/city-from-ground/quarters/cap/, the guide docs/design/cities/cap/architecture.md), each a building kit recipe made from the settlement plan's building and entered by a real door: the cap house (carved flesh walls on tuff under a gilled cap, one storey or two), the root hut (tuff rubble under one shelf-fungus slab and an arching root), the queen cap hall (the room in the queen cap's own swollen foot, her stem, her gallery and her cap over it), the inn (a room round a tuff stem, the sleeping room up in the cap) and the lantern works (lantern caps grown on its flat roof).
public static partial class CapLandingKit
{
    public const string Id = "cap-landing", CapHouse = "stem cap house", RootHut = "low root hut", QueenHall = "queen cap", Inn = "cap inn", LanternWorks = "lantern house", DyeHouse = "cap dye house", SmokeHouse = "eel smokehouse", SporeMill = "cap spore mill";
    public static readonly string[] Kinds = { CapHouse, RootHut, QueenHall, Inn, LanternWorks, DyeHouse, SmokeHouse, SporeMill };
    public const float FloorTop = 0.02f, DoorHigh = 2.2f, LeafHigh = 1.99f, WallThick = 0.26f, Upper = 2.55f;
    public const float QueenHigh = 45f, QueenReach = 37f, QueenLanding = 8f, QueenGallery = 32f, QueenRound = 5.6f;
    const float Front = -Mathf.PI * 0.5f, Round = 2f * Mathf.PI;
    const string Flesh = CapGrowth.Flesh, Shelf = CapGrowth.Shelf, Puff = CapGrowth.Puff, Moss = CapGrowth.Moss, Tuff = CapGrowth.Tuff, Lilac = CapGrowth.Lilac, Dye = CapGrowth.Dye, Lantern = CapGrowth.Lantern;

    public static readonly (string skin, string crown)[] Skins = { (CityLooks.CapSkin, CityLooks.CapCrown), (CityLooks.CapCrown, CityLooks.CapSkin), (CityLooks.CapBrown, CityLooks.CapSkin) };

    static float U(int seed, int k, int salt) => CapGrowth.U(seed, k, salt);

    public static bool Has(string kit) => Array.IndexOf(Kinds, kit) >= 0;

    public static bool Annexed(SettlementBuilding h) => h.kit == CapHouse && h.wide >= 7.3f;

    public static bool Tall(SettlementBuilding h) => h.eaves > 3.4f;

    public static KitRecipe Make(SettlementBuilding h, Func<Vector2, float> below = null)
    {
        var role = h.kit switch { QueenHall => BuildingRole.Great, CapHouse => BuildingRole.House, RootHut => BuildingRole.PoorHouse, Inn => BuildingRole.Shop, _ => BuildingRole.Works };
        var r = new KitRecipe(Id, h.kit, role, false, h.wide, h.deep, h.seed) { floor = FloorTop };
        Func<Vector2, float> ground = below ?? (_ => 0f);
        float down = 0f;
        for (int i = 0; i <= 6; i++)
            for (int j = 0; j <= 6; j++) down = Mathf.Max(down, -ground(new Vector2(h.wide * i / 6f, h.deep * j / 6f)));
        down += 0.25f;
        switch (h.kit)
        {
            case CapHouse: House(r, h, down, ground); break;
            case RootHut: Hut(r, h, down, ground); break;
            case QueenHall: Queen(r, h, down, ground); break;
            case Inn: InnOf(r, h, down, ground); break;
            case LanternWorks: Works(r, h, down, ground); break;
            case DyeHouse: Dyers(r, h, down, ground); break;
            case SmokeHouse: Smoke(r, h, down, ground); break;
            case SporeMill: Mill(r, h, down, ground); break;
            default: throw new ArgumentException($"the cap landing has no kind {h.kit}: one of {string.Join(", ", Kinds)}");
        }
        return r;
    }

    public static string[] Features(SettlementBuilding h)
    {
        string With(bool has, string what) => (has ? "+" : "-") + what;
        return new[] { With(Tall(h), "tall"), With(Annexed(h), "annex"), With(h.lean, "balcony"), With(h.chimney, "flue"), h.roof, With(h.mirrored, "mirrored"), With(h.household.standing == Standing.High, "rich") };
    }

    public static string Said(SettlementBuilding h)
    {
        if (h.kit != CapHouse) return h.household.name;
        var more = new List<string> { Tall(h) ? "a room up in the cap" : "one floor" };
        if (Annexed(h)) more.Add("a store grown on");
        if (h.lean) more.Add("a balcony");
        if (h.chimney) more.Add("a tuff flue");
        return $"{h.household.name}: {string.Join(", ", more)}";
    }

    static void Floored(Grown g, WallForm w, float y, string look, float inset = 0f)
    {
        g.within = true;
        g.Sheet(28, 1, (i, j) =>
        {
            var p = j == 0 ? CapGrowth.OnWall(w, Round * i / 28f, y, -w.thick * 0.5f - inset) : w.at;
            return new Vector3(p.x, w.at.y + y, p.z);
        }, (_, _) => look, true);
        g.within = false;
    }

    static void Boarded(Grown g, WallForm w, float y)
    {
        Floored(g, w, y, Shelf);
        g.within = true;
        g.Sheet(28, 1, (i, j) =>
        {
            var p = j == 1 ? CapGrowth.OnWall(w, Round * i / 28f, y, -w.thick * 0.5f) : w.at;
            return new Vector3(p.x, w.at.y + y - 0.08f, p.z);
        }, (_, _) => CapGrowth.WornShelf, true);
        g.within = false;
    }

    static void Entered(KitRecipe r, WallForm w, float wide, float back, float side = 0f, string leaf = null, float high = LeafHigh)
    {
        float x = w.at.x, face = CapGrowth.OnWall(w, Front, 0.3f).z, plane = face + w.thick + 0.02f + TimberParts.LeafThick;
        float half = wide * 0.5f, inner = 0.72f * (w.across - w.thick) - KitRecipe.Body - 0.05f - side, front = plane + (wide < 2f ? KitRecipe.Body + 0.62f * wide : KitRecipe.Body + 0.06f);
        r.Door(x, wide, high, face, FloorTop);
        r.Threshold(new Vector3(x - half + 0.08f, FloorTop, face), new Vector3(x + half - 0.08f, FloorTop + high - 0.06f, front), face);
        r.Room(new Vector3(x - inner, FloorTop, front), new Vector3(x + inner, FloorTop + high, back));
        if (wide > 2f) return;
        r.Within = true;
        r.Begin(KitPart.Post, Tuff);
        foreach (float s in new[] { -1f, 1f }) r.Add(SolidShape.Round, Tuff, new Vector3(x + s * (half + 0.74f * wide), FloorTop + 0.14f, plane + 0.43f * wide), new Vector3(0.1f, 0.28f, 0.1f), Quaternion.identity);
        r.Within = false;
        TimberParts.Hang(r, leaf ?? Shelf, x, plane, wide - 0.03f, high, FloorTop, face, 1, wide > 1.4f);
    }

    static void Steps(KitRecipe r, float x, float face, float wide, Func<Vector2, float> ground)
    {
        float low = ground(new Vector2(x, -0.4f));
        int n = Mathf.Clamp(Mathf.CeilToInt((-low - 0.02f) / 0.19f), 1, 8);
        r.Begin(KitPart.Stair, Tuff);
        for (int k = 0; k < n; k++)
        {
            float y = FloorTop - 0.03f - k * 0.18f, z = face - 0.08f - k * 0.33f, past = wide * 0.5f + 0.25f + 0.08f * k + 0.06f * U(r.seed, k, 7101);
            r.Box(k % 2 == 0 ? Tuff : CapGrowth.WornTuff, new Vector3(x - past, Mathf.Min(low, y) - 0.25f, z - 0.36f), new Vector3(x + past, y, z + 0.05f));
        }
    }

    public static void Lamp(KitRecipe r, Grown g, Vector3 hook, float drop, float size = 0.2f)
    {
        var at = hook - Vector3.up * drop;
        CapGrowth.Rope(g, hook, at + Vector3.up * size * 0.7f, 0f, 0.02f, 1);
        CapGrowth.Cap(g, new CapForm { at = at, reach = size, high = size * 0.85f, inner = size * 0.2f, droop = size * 0.1f, number = r.seed + (int)(hook.x * 7f), sides = 10, rings = 4, skin = Lantern, crown = CityLooks.CapRim, rim = Lantern });
        CapGrowth.Puffball(g, at + Vector3.up * size * 0.05f, size * 0.42f, 3, Lantern);
        r.Glow(SolidShape.Dome, Lantern, at, Vector3.one * size * 2f, Quaternion.identity);
    }

    static void HouseCap(Grown g, SettlementBuilding h, Vector3 centre, float wallTop, float across, float over, float high, int number, Vector2 lean)
    {
        float reach = across + over, share = across / reach;
        var c = new CapForm { reach = reach, high = high, droop = 0.16f * reach * (0.5f + U(number, 1, 7111)), inner = 0.12f, tilt = lean, number = number, sides = 34, rings = 12, gills = 44, skin = Skins[Mathf.Abs(h.seed) % 3].skin, crown = Skins[Mathf.Abs(h.seed) % 3].crown };
        c.at = centre + Vector3.up * (wallTop - CapGrowth.UnderAt(c, share) + 0.06f + 0.4f * c.droop * share * share);
        g.shown = GrownShown.Whole;
        CapGrowth.Cap(g, c);
        CapGrowth.Flakes(g, c, 14, CityLooks.CapRim, 0.24f);
        if (U(number, 2, 7112) < 0.6f) CapGrowth.Flakes(g, new CapForm { at = c.at, reach = c.reach, high = c.high, droop = c.droop, tilt = c.tilt, number = c.number + 0, sides = 7 }, 3, Moss, 0.5f);
        g.shown = GrownShown.Plain;
        c.sides = 12;
        c.rings = 5;
        c.gills = 0;
        CapGrowth.Cap(g, c);
        g.shown = GrownShown.Always;
    }

    static void Flue(Grown g, KitRecipe r, Vector3 foot, float top)
    {
        g.Tube(new[] { foot, foot + new Vector3(0.05f, top * 0.4f, -0.04f), new Vector3(foot.x - 0.03f, top, foot.z) }, t => Mathf.Lerp(0.36f, 0.2f, t), 9, (_, j) => j % 2 == 0 ? Tuff : CapGrowth.WornTuff, (a, t) => 1f + 0.05f * CapGrowth.Wave(a + 9f * t, r.seed, 2, 5));
        CapGrowth.Cap(g, new CapForm { at = new Vector3(foot.x - 0.03f, top + 0.16f, foot.z), reach = 0.36f, high = 0.16f, inner = 0.05f, number = r.seed, sides = 9, rings = 3, skin = Tuff, crown = CapGrowth.WornTuff, rim = Tuff });
        foreach (float a in new[] { 0.6f, 2.7f, 4.8f }) g.Tube(new[] { new Vector3(foot.x - 0.03f + 0.15f * Mathf.Cos(a), top - 0.03f, foot.z + 0.15f * Mathf.Sin(a)), new Vector3(foot.x - 0.03f + 0.17f * Mathf.Cos(a), top + 0.18f, foot.z + 0.17f * Mathf.Sin(a)) }, _ => 0.04f, 4, (_, _) => Tuff);
    }

    static void FootCrowd(Grown g, SettlementBuilding h, WallForm w, Func<Vector2, float> ground, int clumps, float tallest)
    {
        g.shown = GrownShown.Whole;
        for (int k = 0; k < clumps; k++)
        {
            float a = Front + 0.75f + (Round - 1.5f) * (k + U(h.seed, k, 7121)) / clumps;
            var p = CapGrowth.OnWall(w, a, w.low, 0.42f);
            CapGrowth.Crowd(g, p, 0.42f, tallest * (0.5f + 0.6f * U(h.seed, k, 7122)), 5 + (int)(4f * U(h.seed, k, 7123)), h.seed * 13 + k, (x, z) => ground(new Vector2(x, z)) - 0.02f, 0.08f);
        }
        g.shown = GrownShown.Always;
    }

    static void House(KitRecipe r, SettlementBuilding h, float down, Func<Vector2, float> ground)
    {
        var g = new Grown(r);
        bool annex = Annexed(h), tall = Tall(h);
        float body = annex ? h.wide - 1.5f : h.wide, across = (body - 1.5f) * 0.5f, deep = (h.deep - 1.7f) * 0.5f;
        var w = new WallForm
        {
            at = new Vector3(h.wide * 0.5f, 0f, h.deep * 0.5f + 0.1f),
            across = across,
            deep = deep,
            square = 2.5f,
            low = 0f,
            high = h.eaves,
            thick = WallThick,
            belly = 0.05f,
            flare = 0.09f,
            lean = new Vector2(0.4f * (U(h.seed, 1, 7131) - 0.5f), 0.3f * (U(h.seed, 2, 7131) - 0.3f)),
            number = h.seed,
            sides = 38,
            rows = tall ? 12 : 8,
            look = Flesh,
            inside = Flesh,
        };
        string Pane(int k) => U(h.seed, k, 7132) < 0.62f ? Lantern : Puff;
        var holes = new List<WallHole> { new() { angle = Front, half = 0.5f, low = 0f, high = DoorHigh, frame = Shelf } };
        void Eye(float a, float y, float round, int k)
        {
            string pane = Pane(k);
            holes.Add(new WallHole { angle = a, half = round, low = y - round, high = y + round, round = true, frame = Shelf, pane = pane });
            if (pane == Lantern) r.Glow(SolidShape.Dome, Lantern, CapGrowth.OnWall(w, a, y, 0.12f), Vector3.one * round, Quaternion.identity);
        }
        Eye(Front + 0.98f, 1.35f, 0.3f, 1);
        Eye(Front - 1.0f, 1.4f, 0.27f, 2);
        if (!annex) Eye(0.35f, 1.4f, 0.28f, 3);
        Eye(Mathf.PI - 0.3f, 1.45f, 0.26f, 4);
        if (tall)
        {
            if (h.lean) holes.Add(new WallHole { angle = Front, half = 0.38f, low = Upper + 0.05f, high = Upper + 1.75f, frame = Shelf });
            else Eye(Front, Upper + 1f, 0.32f, 5);
            Eye(Front + 1.15f, Upper + 1f, 0.25f, 6);
            Eye(Front - 1.2f, Upper + 1f, 0.25f, 7);
            Eye(Mathf.PI * 0.5f, Upper + 1f, 0.25f, 8);
        }
        CapGrowth.Wall(g, w, holes);
        CapGrowth.Stones(r, w, -down, 0f, 0.12f, h.seed);
        CapGrowth.Stones(r, w, 0f, 0.3f, 0.1f, h.seed + 5, a => Mathf.Abs(Mathf.DeltaAngle(a * Mathf.Rad2Deg, Front * Mathf.Rad2Deg)) < 19f || (annex && Mathf.Abs(Mathf.DeltaAngle(a * Mathf.Rad2Deg, 0f)) < 20f));
        Floored(g, w, FloorTop, Lilac);
        if (tall) Boarded(g, w, Upper);
        float side = Mathf.Max(across, deep);
        HouseCap(g, h, w.at + new Vector3(w.lean.x, 0f, w.lean.y), h.eaves, side, 0.95f + 0.25f * U(h.seed, 3, 7131), h.rise, h.seed + 11, new Vector2(0.22f * (U(h.seed, 4, 7131) - 0.5f), 0.12f * (U(h.seed, 5, 7131) - 0.7f)));
        CapGrowth.MossUp(g, w, Front + (0.5f + 0.32f) / deep * 0.8f, 0.05f, 0.35f, 1.95f, h.seed);
        r.Glow(SolidShape.Box, Moss, CapGrowth.OnWall(w, Front + 0.33f, 1.2f, 0.2f), new Vector3(0.2f, 1.5f, 0.1f), Quaternion.identity);
        if (h.lean && tall)
        {
            var at = CapGrowth.OnWall(w, Front, Upper, -0.1f);
            CapGrowth.Bracket(g, new Vector3(at.x, Upper + 0.03f, at.z), 180f, 2.3f, 0.95f, 0.3f, h.seed);
            var posts = Enumerable.Range(0, 6).Select(k => Mathf.PI * (0.06f + 0.88f * k / 5f)).Select(a => new Vector3(at.x - 1.05f * Mathf.Cos(a), Upper, at.z - 0.85f * Mathf.Sin(a))).ToList();
            foreach (var p in posts) g.Tube(new[] { p, p + Vector3.up * 0.85f }, _ => 0.03f, 5, (_, _) => Shelf);
            for (int k = 1; k < posts.Count; k++)
                foreach (float y in new[] { 0.45f, 0.82f }) CapGrowth.Rope(g, posts[k - 1] + Vector3.up * y, posts[k] + Vector3.up * y, 0.03f, 0.025f, 3);
            if (U(h.seed, 6, 7131) < 0.7f) Cloth(g, posts[1] + Vector3.up * 0.84f, posts[2] + Vector3.up * 0.84f, 0.6f, U(h.seed, 7, 7131) < 0.3f ? Dye : Puff, h.seed);
        }
        if (annex)
        {
            var a = new WallForm { at = w.at + new Vector3(across + 0.62f, 0f, 0.35f), across = 1f, deep = 1.05f, square = 2.1f, low = 0f, high = 1.65f, thick = 0f, belly = 0.09f, flare = 0.12f, number = h.seed + 40, sides = 22, rows = 5, look = Flesh };
            CapGrowth.Wall(g, a, Array.Empty<WallHole>());
            CapGrowth.Stones(r, a, -down, 0.2f, 0.08f, h.seed + 41, b => Mathf.Cos(b) < -0.7f);
            HouseCap(g, h, a.at, 1.65f, 1.05f, 0.5f, 0.85f, h.seed + 42, new Vector2(0.12f, -0.05f));
        }
        if (h.chimney) Flue(g, r, CapGrowth.OnWall(w, 2.35f, 0f, 0.28f) - Vector3.up * down, h.eaves + down + h.rise * 0.75f);
        float hook = Front - 0.62f;
        Lamp(r, g, CapGrowth.OnWall(w, hook, Mathf.Min(h.eaves, 2.75f), 0.42f) - Vector3.up * 0.1f, tall ? 0.55f : 0.35f);
        Steps(r, w.at.x, CapGrowth.OnWall(w, Front, 0.1f).z, 1f, ground);
        float back = w.at.z + 0.35f * deep;
        Entered(r, w, 1f, back);
        Furnished(g, r, w, back + 0.35f, h.seed);
        FootCrowd(g, h, w, ground, 4 + (int)(3f * U(h.seed, 9, 7131)), 0.75f);
    }

    static void Furnished(Grown g, KitRecipe r, WallForm w, float from, int seed)
    {
        g.within = true;
        float x = w.at.x, reach = w.across - w.thick;
        CapGrowth.Little(g, new Vector3(x - 0.45f * reach, 0f, from + 0.35f), 0.72f, 0.42f, seed);
        CapGrowth.Puffball(g, new Vector3(x + 0.1f * reach, 0.2f, from + 0.25f), 0.27f, seed);
        CapGrowth.Puffball(g, new Vector3(x + 0.55f * reach, 0.22f, from + 0.2f), 0.3f, seed + 1);
        CapGrowth.Little(g, new Vector3(x + 0.3f * reach, 0f, from + 0.55f), 1.35f, 0.24f, seed + 2, Lantern);
        r.Glow(SolidShape.Dome, Lantern, new Vector3(x, 1.4f, from), Vector3.one * 0.5f, Quaternion.identity);
        g.within = false;
    }

    public static void Cloth(Grown g, Vector3 a, Vector3 b, float drop, string look, int number)
    {
        var along = b - a;
        var across = Vector3.Cross(along, Vector3.up).normalized;
        g.Leaf(8, 5, (i, j) =>
        {
            float u = i / 8f, v = j / 5f;
            return a + along * u - Vector3.up * (drop * v * (1f + 0.04f * CapGrowth.Wave(6f * u, number, 1, 4)) + 0.05f * Mathf.Sin(Mathf.PI * u)) + across * (0.09f * v * CapGrowth.Wave(7f * u, number + 1, 1, 3));
        }, look);
    }

    static void Hut(KitRecipe r, SettlementBuilding h, float down, Func<Vector2, float> ground)
    {
        var g = new Grown(r);
        float high = h.eaves;
        var w = new WallForm { at = new Vector3(h.wide * 0.5f, 0f, h.deep * 0.5f + 0.1f), across = (h.wide - 0.6f) * 0.5f, deep = (h.deep - 0.9f) * 0.5f, square = 4.2f, low = 0f, high = high, thick = 0.3f, number = h.seed, sides = 34, rows = 5, look = CapGrowth.WornTuff, footLook = Tuff, inside = CapGrowth.WornTuff };
        var holes = new List<WallHole> { new() { angle = Front, half = 0.45f, low = 0f, high = 2.12f, frame = Shelf } };
        void Eye(float a, float y, float round, string pane)
        {
            holes.Add(new WallHole { angle = a, half = round, low = y - round, high = y + round, round = true, frame = Shelf, pane = pane });
            if (pane == Lantern) r.Glow(SolidShape.Dome, Lantern, CapGrowth.OnWall(w, a, y, 0.1f), Vector3.one * round, Quaternion.identity);
        }
        Eye(Front + 0.72f, 1.35f, 0.21f, U(h.seed, 1, 7141) < 0.7f ? Lantern : Puff);
        Eye(0.1f, 1.4f, 0.2f, U(h.seed, 2, 7141) < 0.5f ? Lantern : Puff);
        CapGrowth.Wall(g, w, holes);
        bool InHole(float a, float y, float past)
        {
            foreach (var o in holes)
            {
                float off = Mathf.Abs(Mathf.DeltaAngle(a * Mathf.Rad2Deg, o.angle * Mathf.Rad2Deg)) * Mathf.Deg2Rad * w.deep;
                if (off < o.half + past && y > o.low - 0.1f && y < o.high + 0.1f) return true;
            }
            return false;
        }
        CapGrowth.Stones(r, w, -down, 0f, 0.1f, h.seed);
        for (int row = 0; row < 7; row++)
        {
            float y = high * row / 7f, up = high * (row + 1) / 7f;
            CapGrowth.Stones(r, w, y, up, 0.07f, h.seed + 3 + row, a => InHole(a, (y + up) * 0.5f, 0.42f));
        }
        Floored(g, w, FloorTop, Lilac);
        CapGrowth.Plate(g, new Vector3(w.at.x, high + 0.34f, w.at.z - 0.15f), h.wide * 0.5f + 0.35f, h.deep * 0.5f + 0.4f, 0.26f, 2.8f, Quaternion.Euler(7f + 3f * U(h.seed, 3, 7141), 0f, 5f * (U(h.seed, 4, 7141) - 0.5f)), h.seed);
        float z = w.at.z + 0.3f, side = h.wide * 0.5f + 0.22f, round = 0.36f + 0.1f * U(h.seed, 5, 7141);
        var path = new List<Vector3>();
        for (int k = 0; k <= 14; k++)
        {
            float t = k / 14f, a = Mathf.PI * t;
            float x = w.at.x + side * -Mathf.Cos(a) * (1f + 0.12f * Mathf.Abs(Mathf.Cos(a))), y = (high + 0.85f) * Mathf.Pow(Mathf.Sin(a), 0.62f);
            var p = new Vector3(x, y, z + 0.9f * (t - 0.5f) + 0.12f * Mathf.Sin(9f * t));
            if (k == 0 || k == 14) p.y = ground(new Vector2(p.x, p.z)) - 0.3f;
            path.Add(p);
        }
        g.Tube(path, t => round * (1.5f - 0.75f * t + 0.35f * Mathf.Pow(Mathf.Abs(2f * t - 1f), 4f)), 11, (i, j) => j < 3 || i % 5 == 0 ? CityLooks.CapFoot : Flesh, (a, t) => 1f + 0.08f * CapGrowth.Wave(a + 5f * t, h.seed, 3, 6));
        for (int k = 0; k < 5; k++)
        {
            var at = path[3 + k * 2];
            CapGrowth.Puffball(g, at + new Vector3(0.05f, round * 0.75f, 0.03f), 0.2f + 0.12f * U(h.seed, k, 7142), k + h.seed, Moss);
        }
        r.Glow(SolidShape.Dome, Moss, path[5] + Vector3.up * 0.3f, Vector3.one * 0.5f, Quaternion.identity);
        CapGrowth.MossUp(g, w, Front - 0.42f, 0.06f, 0.5f, 1.3f, h.seed);
        r.Glow(SolidShape.Box, Moss, CapGrowth.OnWall(w, Front - 0.42f, 1f, 0.2f), new Vector3(0.2f, 0.8f, 0.1f), Quaternion.identity);
        Steps(r, w.at.x, CapGrowth.OnWall(w, Front, 0.1f).z, 0.9f, ground);
        float back = w.at.z + 0.3f * w.deep;
        Entered(r, w, 0.9f, back, 0f, CapGrowth.WornShelf, 1.93f);
        Furnished(g, r, w, back + 0.3f, h.seed);
        FootCrowd(g, h, w, ground, 3, 0.5f);
    }

    public static (Vector3 at, float round) QueenStem(SettlementBuilding h, float y)
    {
        var w = QueenWall(h);
        float t = Mathf.Clamp01(y / w.high);
        return (w.at + new Vector3(w.lean.x * t * t, y, w.lean.y * t * t), QueenRound * (1f + 0.05f + w.flare * Mathf.Pow(1f - t, w.bend)));
    }

    static WallForm QueenWall(SettlementBuilding h) => new()
    {
        at = new Vector3(h.wide * 0.5f, 0f, h.deep * 0.5f),
        across = QueenRound,
        deep = QueenRound,
        square = 2f,
        low = 0f,
        high = QueenHigh,
        thick = 0.7f,
        belly = 0.02f,
        flare = 0.8f,
        bend = 7f,
        lean = new Vector2(2.2f, 1.4f),
        number = h.seed,
        sides = 60,
        rows = 42,
        look = Flesh,
        inside = Flesh,
    };

    static void Queen(KitRecipe r, SettlementBuilding h, float down, Func<Vector2, float> ground)
    {
        var g = new Grown(r);
        var w = QueenWall(h);
        var holes = new List<WallHole> { new() { angle = Front, half = 1.5f, low = 0f, high = 3.7f, frame = Tuff } };
        for (int k = 0; k < 9; k++)
        {
            float a = Front + 0.55f + (Round - 1.1f) * k / 8f, y = 2.3f + 0.9f * U(h.seed, k, 7151);
            holes.Add(new WallHole { angle = a, half = 0.42f, low = y - 0.42f, high = y + 0.42f, round = true, frame = Shelf, pane = Lantern });
            r.Glow(SolidShape.Dome, Lantern, CapGrowth.OnWall(w, a, y, 0.4f), Vector3.one, Quaternion.identity);
        }
        CapGrowth.Wall(g, w, holes);
        CapGrowth.Stones(r, w, -down, 0f, 0.35f, h.seed);
        CapGrowth.Stones(r, w, 0f, 1.05f, 0.22f, h.seed + 3, a => Mathf.Abs(Mathf.DeltaAngle(a * Mathf.Rad2Deg, Front * Mathf.Rad2Deg)) < 12.5f);
        Floored(g, w, FloorTop, Lilac);
        for (int k = 0; k < 22; k++)
        {
            float a = Front + 0.32f + (Round - 0.64f) * (k + 0.5f * U(h.seed, k, 7152)) / 22f, tall = 3.5f + 6.5f * U(h.seed, k, 7153);
            CapGrowth.MossUp(g, w, a, 0.035f + 0.03f * U(h.seed, k, 7154), 1.1f, tall, h.seed + k);
            if (k % 2 == 0) r.Glow(SolidShape.Box, Moss, CapGrowth.OnWall(w, a, tall * 0.5f, 0.5f), new Vector3(0.6f, tall, 0.2f), Quaternion.identity);
        }
        var top = w.at + new Vector3(w.lean.x, QueenHigh, w.lean.y);
        var c = new CapForm { at = top - Vector3.up * 5.6f, reach = QueenReach, high = 17f, droop = 4f, inner = QueenRound * 0.8f, tilt = new Vector2(0.07f, 0.03f), number = h.seed + 1, sides = 112, rings = 26, gills = 190 };
        g.shown = GrownShown.Whole;
        CapGrowth.Cap(g, c);
        CapGrowth.Flakes(g, c, 70, CityLooks.CapRim, 1.1f);
        g.shown = GrownShown.Plain;
        var far = c;
        far.sides = 36;
        far.rings = 9;
        far.gills = 0;
        CapGrowth.Cap(g, far);
        g.shown = GrownShown.Always;
        r.canopies.Add(new KitCanopy(c.at, QueenReach));
        var stem = new StemForm { foot = w.at, top = top, round = QueenRound, waist = QueenRound, number = h.seed + 2 };
        CapGrowth.Skirt(g, stem, 0.875f, 4f, 2.1f, 60);
        Ring(g, r, h, QueenLanding, 2.7f, h.seed + 4, false);
        Ring(g, r, h, QueenGallery, 2.9f, h.seed + 6, true);
        Spiral(g, r, y => QueenStem(h, y), QueenLanding, QueenGallery, 0.4f, 1f);
        Spiral(g, r, y => QueenStem(h, y), 0f, QueenLanding, 0.9f, 1f, y0 => Mathf.Min(0f, ground(new Vector2(w.at.x + 11f, w.at.z + 4f))));
        for (int k = 0; k < 9; k++)
        {
            float a = Front + 0.7f + (Round - 1.4f) * k / 8f;
            CapGrowth.Bracket(g, CapGrowth.OnWall(w, a, 13f + 14f * U(h.seed, k, 7155), -0.3f), 90f - a * Mathf.Rad2Deg, 2.2f + 1.6f * U(h.seed, k, 7156), 1.2f + 0.8f * U(h.seed, k, 7157), 0.5f, h.seed + k, 4f);
        }
        g.within = true;
        g.Tube(new[] { w.at + new Vector3(0f, 0f, 2.6f), w.at + new Vector3(0.1f, 4f, 2.7f), w.at + new Vector3(0.3f, 13f, 1.6f) }, t => 1.3f - 0.4f * t, 14, (_, j) => j % 2 == 0 ? Tuff : CapGrowth.WornTuff, (a, t) => 1f + 0.05f * CapGrowth.Wave(a + 6f * t, h.seed, 2, 6));
        for (int k = 0; k < 8; k++)
        {
            float a = Round * k / 8f + 0.2f;
            var p = w.at + new Vector3(2.4f * Mathf.Cos(a), 0.24f, 2.6f + 2.4f * Mathf.Sin(a));
            if (p.z > w.at.z + 1.2f) CapGrowth.Puffball(g, p, 0.33f, k);
        }
        foreach (float s in new[] { -1f, 1f })
            for (int k = 0; k < 4; k++) CapGrowth.Little(g, w.at + new Vector3(s * (5.3f - 0.5f * k), 0f, 2.6f + 0.9f * k), 2.4f - 0.35f * k, 0.55f, k + (s > 0f ? 9 : 0), Lantern);
        g.within = false;
        r.Glow(SolidShape.Dome, Lantern, w.at + new Vector3(0f, 2.4f, 1f), Vector3.one * 2f, Quaternion.identity);
        foreach (float s in new[] { -1f, 1f }) Lamp(r, g, CapGrowth.OnWall(w, Front + s * 0.3f, 3.9f, 0.3f), 0.9f, 0.34f);
        float face = CapGrowth.OnWall(w, Front, 0.3f).z;
        Steps(r, w.at.x, face, 3f, ground);
        Entered(r, w, 3f, w.at.z - 5.9f, 1.98f, null, 3.2f);
        r.Room(new Vector3(w.at.x - 4.6f, FloorTop, w.at.z - 5.9f - KitRecipe.Body), new Vector3(w.at.x + 4.6f, FloorTop + 3.2f, w.at.z + 0.9f));
    }

    static void Ring(Grown g, KitRecipe r, SettlementBuilding h, float y, float wide, int number, bool gallery)
    {
        var (c, round) = QueenStem(h, y);
        Landing(g, r, c, round, wide, number, gallery ? null : Array.Empty<float>(), gallery ? 0.62f : 1.05f);
    }

    public static void Landing(Grown g, KitRecipe r, Vector3 c, float round, float wide, int number, float[] ways, float gap = 0.5f, float stair = 0.4f)
    {
        const int sides = 44;
        Vector3 On(int i, float v, float y)
        {
            float a = Round * i / sides;
            return c + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * (round - 0.3f + (wide + 0.3f) * v * (1f + 0.03f * CapGrowth.Wave(a, number, 5, 11))) + Vector3.up * y;
        }
        g.Sheet(sides, 5, (i, j) => On(i, 1f - j / 5f, j == 0 ? -0.08f : 0f), (i, j) => j == 0 ? Puff : (j + i / 11) % 2 == 0 ? Shelf : CapGrowth.WornShelf, true);
        g.Sheet(sides, 4, (i, j) => On(i, j / 4f, -0.1f - 0.75f * Mathf.Pow(1f - j / 4f, 1.6f)), (_, _) => CityLooks.CapGill, true);
        int n = Mathf.RoundToInt(Round * (round + wide) / 1.5f);
        var posts = new List<(Vector3 at, bool open)>();
        for (int k = 0; k < n; k++)
        {
            float a = Round * k / n;
            bool open = ways != null && ways.Any(b => Mathf.Abs(Mathf.DeltaAngle(a * Mathf.Rad2Deg, b * Mathf.Rad2Deg)) * Mathf.Deg2Rad * (round + wide) < 1.15f);
            open |= Mathf.Abs(Mathf.DeltaAngle(a * Mathf.Rad2Deg, stair * Mathf.Rad2Deg)) * Mathf.Deg2Rad * (round + wide) < gap;
            posts.Add((c + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * (round + wide - 0.16f), open));
        }
        for (int k = 0; k < n; k++)
        {
            var (p, open) = posts[k];
            if (open) continue;
            g.Tube(new[] { p - Vector3.up * 0.1f, p + Vector3.up * 1.02f }, _ => 0.05f, 6, (_, _) => Shelf);
            var (q, shut) = posts[(k + 1) % n];
            if (shut) continue;
            foreach (float y in new[] { 0.5f, 0.95f }) CapGrowth.Rope(g, p + Vector3.up * y, q + Vector3.up * y, 0.05f, 0.035f, 4);
            if (k % 6 == 0) Lamp(r, g, p + Vector3.up * 1.35f, 0.3f, 0.17f);
            if (k % 6 == 0) g.Tube(new[] { p + Vector3.up, p + Vector3.up * 1.42f }, _ => 0.035f, 5, (_, _) => Shelf);
        }
    }

    public const float StepRise = 0.2f, StepRun = 0.3f, StepOut = 1.15f;

    public static float Turns(Func<float, (Vector3 at, float round)> stem, float from, float to)
    {
        float a = 0f;
        for (float y = from; y < to; y += StepRise) a += StepRun / (stem(y).round + 0.6f);
        return a;
    }

    public static void Spiral(Grown g, KitRecipe r, Func<float, (Vector3 at, float round)> stem, float from, float to, float ends, float way, Func<float, float> under = null)
    {
        int n = Mathf.RoundToInt((to - from) / StepRise);
        float a = ends - way * Turns(stem, from, to);
        var last = Vector3.zero;
        for (int k = 0; k < n; k++)
        {
            float y = from + (k + 1) * StepRise;
            var (c, round) = stem(y);
            var out_ = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            if (k < n - 1) CapGrowth.Bracket(g, new Vector3(c.x, y, c.z) + out_ * (round - 0.25f), 90f - a * Mathf.Rad2Deg, 0.86f, StepOut + 0.25f, 0.26f, k, 0f, true, k % 3 == 0 ? CapGrowth.WornShelf : Shelf, 6, 1);
            var hand = new Vector3(c.x, y + 0.92f, c.z) + out_ * (round + StepOut - 0.1f);
            if (k % 5 == 0 || k == n - 1)
            {
                g.Tube(new[] { hand - Vector3.up * 1.02f, hand }, _ => 0.03f, 5, (_, _) => Shelf);
                if (k > 0) CapGrowth.Rope(g, last, hand, 0.06f, 0.035f, 4);
                last = hand;
            }
            if (k % 18 == 9) CapGrowth.Puffball(g, new Vector3(c.x, y + 1.4f, c.z) + out_ * (round + 0.05f), 0.2f, k, Moss);
            if (k % 18 == 9) r.Glow(SolidShape.Dome, Moss, new Vector3(c.x, y + 1.4f, c.z) + out_ * (round + 0.3f), Vector3.one * 0.5f, Quaternion.identity);
            a += way * StepRun / (round + 0.6f);
        }
    }

    static void InnOf(KitRecipe r, SettlementBuilding h, float down, Func<Vector2, float> ground)
    {
        var g = new Grown(r);
        var w = new WallForm { at = new Vector3(h.wide * 0.5f, 0f, h.deep * 0.5f + 0.1f), across = 3.05f, deep = 3f, square = 2.3f, low = 0f, high = 3f, thick = 0.3f, belly = 0.05f, flare = 0.1f, number = h.seed, sides = 44, rows = 8, look = Flesh, inside = Flesh };
        var holes = new List<WallHole> { new() { angle = Front, half = 0.6f, low = 0f, high = 2.3f, frame = Shelf } };
        void Eye(List<WallHole> into, WallForm of, float a, float y, float round, string pane = Lantern)
        {
            into.Add(new WallHole { angle = a, half = round, low = y - round, high = y + round, round = true, frame = Shelf, pane = pane });
            r.Glow(SolidShape.Dome, Lantern, CapGrowth.OnWall(of, a, y, 0.15f), Vector3.one * round * 1.4f, Quaternion.identity);
        }
        foreach (float a in new[] { -0.75f, 0.75f, 1.5f, 2.6f, 3.8f }) Eye(holes, w, Front + a, 1.45f, 0.34f);
        CapGrowth.Wall(g, w, holes);
        CapGrowth.Stones(r, w, -down, 0f, 0.14f, h.seed);
        CapGrowth.Stones(r, w, 0f, 0.55f, 0.1f, h.seed + 3, a => Mathf.Abs(Mathf.DeltaAngle(a * Mathf.Rad2Deg, Front * Mathf.Rad2Deg)) < 17f);
        Floored(g, w, FloorTop, Lilac);
        HouseCap(g, h, w.at, 3f, 3.05f, 0.75f, 1.2f, h.seed + 7, Vector2.zero);
        const float up = 3.55f, upTop = 5.75f;
        var over = new WallForm { at = w.at + new Vector3(0.1f, 0f, 0.1f), across = 2.35f, deep = 2.35f, square = 2.1f, low = up - 0.5f, high = upTop, thick = 0.25f, belly = 0.07f, flare = 0.02f, number = h.seed + 20, sides = 40, rows = 7, look = Flesh, inside = Flesh };
        var high = new List<WallHole> { new() { angle = 0.1f, half = 0.45f, low = up, high = up + 1.95f, frame = Shelf, pane = CapGrowth.WornShelf } };
        foreach (float a in new[] { -2.3f, -1.57f, -0.85f, 1.3f, 2.3f }) Eye(high, over, a, up + 1.05f, 0.32f);
        CapGrowth.Wall(g, over, high);
        Boarded(g, over, up);
        HouseCap(g, h, over.at, upTop, 2.35f, 1.65f, 2.3f, h.seed + 31, new Vector2(0.07f, -0.06f));
        var crown = over.at + new Vector3(0.2f, upTop + 1.9f, 0f);
        g.Tube(new[] { crown, crown + new Vector3(0.05f, 0.9f, 0f), crown + new Vector3(0.2f, 1.7f, -0.05f) }, t => 0.42f - 0.12f * t, 12, (_, j) => j % 2 == 0 ? Tuff : CapGrowth.WornTuff);
        CapGrowth.Cap(g, new CapForm { at = crown + new Vector3(0.2f, 1.6f, -0.05f), reach = 1.15f, high = 0.8f, droop = 0.2f, inner = 0.25f, tilt = new Vector2(0.15f, -0.05f), number = h.seed + 33, sides = 22, rings = 8, gills = 24 });
        (Vector3, float) Round_(float y) => (w.at, y > 2.2f ? 3.75f : 3.35f + 0.18f * y);
        Spiral(g, r, y => Round_(y), 0f, up - 0.02f, 0.1f, 1f);
        var land = over.at + new Vector3(2.3f, up, 0.25f);
        CapGrowth.Bracket(g, land, 90f, 2.6f, 2.35f, 0.4f, h.seed);
        g.within = true;
        g.Tube(new[] { w.at + new Vector3(0f, 0f, 0.9f), w.at + new Vector3(0f, 3.2f, 0.9f) }, _ => 0.5f, 12, (_, _) => Tuff);
        g.within = false;
        float back = w.at.z - 0.05f;
        Entered(r, w, 1.2f, back, 0.1f);
        Furnished(g, r, w, back + 1f, h.seed);
        Sign(r, g, CapGrowth.OnWall(w, Front + 0.42f, 2.55f, 0f), Front + 0.42f, "cup");
        CapGrowth.MossUp(g, w, Front + 0.36f, 0.05f, 0.6f, 2.1f, h.seed);
        r.Glow(SolidShape.Box, Moss, CapGrowth.OnWall(w, Front + 0.36f, 1.4f, 0.2f), new Vector3(0.2f, 1.5f, 0.1f), Quaternion.identity);
        Lamp(r, g, CapGrowth.OnWall(w, Front - 0.42f, 2.85f, 0.5f), 0.5f, 0.26f);
        Flue(g, r, CapGrowth.OnWall(w, 2.6f, 0f, 0.3f) - Vector3.up * down, 7.6f + down);
        Steps(r, w.at.x, CapGrowth.OnWall(w, Front, 0.1f).z, 1.2f, ground);
        FootCrowd(g, h, w, ground, 5, 0.9f);
    }

    public static void Sign(KitRecipe r, Grown g, Vector3 wall, float angle, string what)
    {
        var out_ = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
        var end = wall + out_ * 1.15f + Vector3.up * 0.12f;
        g.Tube(new[] { wall - out_ * 0.1f, wall + out_ * 0.6f + Vector3.up * 0.14f, end }, t => 0.055f - 0.02f * t, 6, (_, _) => Shelf);
        var at = wall + out_ * 0.95f - Vector3.up * 0.42f;
        CapGrowth.Rope(g, end - out_ * 0.2f, at + Vector3.up * 0.2f, 0f, 0.02f, 1);
        var side = Vector3.Cross(out_, Vector3.up);
        g.Leaf(20, 1, (i, j) => at + (out_ * Mathf.Cos(Round * i / 20f) + Vector3.up * Mathf.Sin(Round * i / 20f)) * (j == 0 ? 0.36f : 0.27f), Moss);
        g.Leaf(20, 1, (i, j) => at + (out_ * Mathf.Cos(Round * i / 20f) + Vector3.up * Mathf.Sin(Round * i / 20f)) * (j == 0 ? 0.28f : 0f), CapGrowth.WornShelf);
        foreach (float s in new[] { -0.05f, 0.05f })
        {
            var p = at + side * s;
            if (what == "cup")
            {
                g.Tube(new[] { p - Vector3.up * 0.14f, p - Vector3.up * 0.05f, p + Vector3.up * 0.13f }, t => 0.07f + 0.05f * t, 10, (_, _) => Puff);
                g.Tube(new[] { p + out_ * 0.1f + Vector3.up * 0.08f, p + out_ * 0.2f, p + out_ * 0.08f - Vector3.up * 0.07f }, _ => 0.018f, 5, (_, _) => Puff);
            }
            else CapGrowth.Cap(g, new CapForm { at = p - Vector3.up * 0.05f, reach = 0.17f, high = 0.15f, inner = 0.03f, number = 5, sides = 12, rings = 4, skin = Lantern, crown = Lantern, rim = Puff });
        }
        r.Glow(SolidShape.Box, Moss, at + side * 0.2f, Vector3.one * 0.4f, Quaternion.identity);
    }

    static void Works(KitRecipe r, SettlementBuilding h, float down, Func<Vector2, float> ground)
    {
        var g = new Grown(r);
        const float high = 2.6f;
        var w = new WallForm { at = new Vector3(h.wide * 0.5f, 0f, h.deep * 0.5f + 0.4f), across = (h.wide - 1.3f) * 0.5f, deep = (h.deep - 2.2f) * 0.5f, square = 3.2f, low = 0f, high = high, thick = 0.28f, belly = 0.03f, flare = 0.06f, number = h.seed, sides = 40, rows = 8, look = CapGrowth.WornFlesh, inside = Flesh };
        var holes = new List<WallHole> { new() { angle = Front, half = 0.6f, low = 0f, high = 2.25f, frame = Shelf } };
        foreach (float a in new[] { -0.35f, 0f, 0.35f, Mathf.PI - 0.35f, Mathf.PI, Mathf.PI + 0.35f })
        {
            holes.Add(new WallHole { angle = a, half = 0.36f, low = 0.95f, high = 2f, round = true, frame = Shelf, pane = Moss });
            r.Glow(SolidShape.Dome, Moss, CapGrowth.OnWall(w, a, 1.45f, 0.25f), Vector3.one * 0.8f, Quaternion.identity);
        }
        CapGrowth.Wall(g, w, holes);
        CapGrowth.Stones(r, w, -down, 0f, 0.12f, h.seed);
        CapGrowth.Stones(r, w, 0f, 0.5f, 0.1f, h.seed + 3, a => Mathf.Abs(Mathf.DeltaAngle(a * Mathf.Rad2Deg, Front * Mathf.Rad2Deg)) < 19f);
        Floored(g, w, FloorTop, Lilac);
        CapGrowth.Plate(g, new Vector3(w.at.x, high + 0.22f, w.at.z), w.across + 0.55f, w.deep + 0.6f, 0.34f, 3f, Quaternion.Euler(2f, 0f, 0f), h.seed);
        var grown = new[] { (-0.42f, -0.35f, 2.5f, 0.95f), (0.45f, -0.05f, 3.3f, 1.25f), (-0.35f, 0.42f, 1.9f, 0.8f), (0.35f, 0.62f, 1.4f, 0.6f), (0.05f, -0.62f, 1.1f, 0.42f), (-0.62f, 0.08f, 0.8f, 0.3f) };
        int n = 0;
        foreach (var (x, z, tall, reach) in grown)
        {
            var at = new Vector3(w.at.x + x * w.across, high + 0.1f, w.at.z + z * w.deep);
            CapGrowth.Little(g, at, tall, reach, h.seed + n++, Lantern);
            r.Glow(SolidShape.Dome, Lantern, at + Vector3.up * tall * 0.75f, Vector3.one * reach * 1.6f, Quaternion.identity);
        }
        float x0 = 0.35f, x1 = w.at.x - 1f, rail = 2.15f, zr = 0.55f;
        foreach (float x in new[] { x0, x1 }) g.Tube(new[] { new Vector3(x, -0.4f, zr), new Vector3(x, rail + 0.1f, zr) }, _ => 0.05f, 6, (_, _) => Shelf);
        g.Tube(new[] { new Vector3(x0 - 0.15f, rail, zr), new Vector3(x1 + 0.15f, rail, zr) }, _ => 0.045f, 6, (_, _) => Shelf);
        for (int k = 0; k < 4; k++) Lamp(r, g, new Vector3(Mathf.Lerp(x0, x1, (k + 0.5f) / 4f), rail, zr), 0.35f + 0.12f * (k % 2), 0.15f);
        Steps(r, w.at.x, CapGrowth.OnWall(w, Front, 0.1f).z, 1.2f, ground);
        float back = w.at.z + 0.4f * w.deep;
        Entered(r, w, 1.2f, back);
        Furnished(g, r, w, back + 0.4f, h.seed);
        Sign(r, g, CapGrowth.OnWall(w, Front + 0.42f, 2.35f, 0f), Front + 0.25f, "cap");
        FootCrowd(g, h, w, ground, 4, 0.6f);
    }
}
