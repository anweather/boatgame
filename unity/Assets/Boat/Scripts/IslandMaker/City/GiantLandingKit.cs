using System;
using System.Collections.Generic;
using UnityEngine;

// The giant landing's own kinds of building (docs/design/studies/city-from-ground/quarters/giant/, the guide docs/design/cities/giant/architecture.md), each a building kit recipe made from the settlement plan's building and the slope under it, entered by a real door and standing on padded posts, never on the hide: the girth house (woven weed walls on a raft of poles under a shell of shed scales; four forms), the flank hut (four forms: a lean-to under a weed mat, and GiantHuts' turned scale, hung basket and shaggy tent), the inn (a banded shell behind a porch), the pontoon store (a ridge tent of weed mat on crossed poles), the blowhole well-house (a ring of lashed frames holding a spout-guard of scales) and the brow house (the long hall in seven bands across the brow, its floor the hide, its eye of scales over the giant's own).
public static class GiantLandingKit
{
    public const string Id = "giant-landing", GirthHouse = "lashed girth house", FlankHut = "lashed flank hut", BrowHouse = "eye-watch hall", WellHouse = "ringed blowhole", Inn = "lashed inn", Store = "weed tent store";
    public static readonly string[] Kinds = { GirthHouse, FlankHut, BrowHouse, WellHouse, Inn, Store };
    public const float FloorTop = 0.02f, LeafHigh = 1.99f, DoorHigh = 2.08f, WallThick = 0.08f, WallAt = 1.45f, Gangboard = 1.25f;
    const float Round = 2f * Mathf.PI;
    const string Weed = GiantGrowth.Weed, WornWeed = GiantGrowth.WornWeed, Scale = GiantGrowth.Scale, Thicket = GiantGrowth.Thicket, WornThicket = GiantGrowth.WornThicket;

    static float U(int seed, int k, int salt) => CapGrowth.U(seed, k, salt);

    public static bool Has(string kit) => Array.IndexOf(Kinds, kit) >= 0;

    public static int Form(SettlementBuilding h) => (h.lean ? 1 : 0) + (h.chimney ? 2 : 0);

    public static KitRecipe Make(SettlementBuilding h, Func<Vector2, float> below = null)
    {
        var role = h.kit switch { BrowHouse => BuildingRole.Great, GirthHouse => BuildingRole.House, FlankHut => BuildingRole.PoorHouse, Inn => BuildingRole.Shop, _ => BuildingRole.Works };
        var r = new KitRecipe(Id, h.kit, role, h.kit == WellHouse, h.wide, h.deep, h.seed) { floor = FloorTop };
        Func<Vector2, float> ground = below ?? (_ => h.kit is BrowHouse or WellHouse ? -0.06f : -0.6f);
        switch (h.kit)
        {
            case GirthHouse: House(r, h, ground); break;
            case FlankHut: Hut(r, h, ground); break;
            case Inn: InnOf(r, h, ground); break;
            case Store: Tent(r, h, ground); break;
            case WellHouse: Well(r, h, ground); break;
            case BrowHouse: Brow(r, h, ground); break;
            default: throw new ArgumentException($"the giant landing has no kind {h.kit}: one of {string.Join(", ", Kinds)}");
        }
        return r;
    }

    public static string[] Features(SettlementBuilding h) => new[] { "form" + Form(h), (h.lean ? "+" : "-") + "banded", (h.chimney ? "+" : "-") + "crested", h.household.standing.ToString(), h.wide > 5.1f ? "wide" : "narrow" };

    public static string Said(SettlementBuilding h) => h.kit != GirthHouse ? h.household.name : $"{h.household.name}: {Form(h) switch { 0 => "a plain hood", 1 => "a shell in two bands", 2 => "a hood with a crest of scales", _ => "two bands and a crest, a weed awning beside" }}";

    static void Raft(KitRecipe r, Grown g, SettlementBuilding h, Func<Vector2, float> ground, float x0, float x1, float z0, float z1, float every = 0.24f)
    {
        r.Begin(KitPart.Post, Thicket);
        int n = 0;
        foreach (float x in new[] { x0 + 0.3f, (x0 + x1) * 0.5f, x1 - 0.3f })
        {
            g.Tube(new[] { new Vector3(x, -0.24f, z0 - 0.3f), new Vector3(x, -0.25f, z1 + 0.3f) }, _ => 0.1f, 7, (_, _) => WornThicket);
            int posts = Mathf.Max(3, Mathf.RoundToInt((z1 - z0) / 2.4f) + 1);
            for (int k = 0; k < posts; k++, n++)
            {
                float z = Mathf.Lerp(z0 + 0.15f, z1 - 0.15f, k / (posts - 1f)), low = ground(new Vector2(x, z));
                if (low > -0.3f) low = -0.3f;
                GiantGrowth.Pole(g, new Vector3(x, low - 0.02f, z), new Vector3(x, -0.12f, z), 0.085f, r.seed + n);
                GiantGrowth.Pad(g, new Vector3(x, ground(new Vector2(x, z)), z), 0.27f, Mathf.Abs(r.seed) % 97 + n);
                g.shown = GrownShown.Whole;
                GiantGrowth.Turns(g, new Vector3(x, -0.2f, z), Vector3.up, 0.09f, 3, 0.018f);
                if (low < -1.3f && k > 0) GiantGrowth.Pole(g, new Vector3(x, low + 0.25f, z), new Vector3(x, -0.35f, Mathf.Lerp(z0 + 0.15f, z1 - 0.15f, (k - 1f) / (posts - 1f))), 0.045f, r.seed + n * 3);
                g.shown = GrownShown.Always;
            }
        }
        g.shown = GrownShown.Whole;
        int logs = Mathf.RoundToInt((z1 - z0) / every);
        for (int k = 0; k < logs; k++)
        {
            float z = z0 + every * (k + 0.5f), past = 0.14f + 0.16f * U(r.seed, k, 8801);
            g.Tube(new[] { new Vector3(x0 - past, -0.09f, z), new Vector3(x1 + 0.3f - past, -0.09f, z) }, _ => every * 0.46f, 6, (_, _) => U(r.seed, k, 8802) < 0.35f ? WornThicket : Thicket);
        }
        g.shown = GrownShown.Plain;
        g.Sheet(1, 1, (i, j) => new Vector3(i == 0 ? x0 : x1, 0f, j == 0 ? z0 : z1), (_, _) => Thicket);
        g.shown = GrownShown.Always;
    }

    public static void Poled(Grown g, float cx, Func<float, float> half, float z0, float z1)
    {
        g.within = true;
        int poles = Mathf.RoundToInt((z1 - z0) / 0.17f);
        g.Sheet(4, poles * 2, (i, j) =>
        {
            float z = Mathf.Lerp(z0, z1, j / (poles * 2f)), wide = half(z);
            return new Vector3(cx + Mathf.Lerp(-wide, wide, i / 4f), FloorTop - (j % 2 == 0 ? 0.03f : 0f) - 0.012f * Mathf.Sin(Mathf.PI * i / 4f), z);
        }, (i, j) => U(j / 2, 3, 8803) < 0.14f ? CityLooks.OldLog : Thicket);
        g.within = false;
    }

    static float Stairs(KitRecipe r, Grown g, float x, float wide, float out_, Func<Vector2, float> ground)
    {
        for (int k = 0; k < 5; k++)
        {
            float at = x - wide * 0.5f + wide * (k + 0.5f) / 5f;
            if (out_ > 0.3f) r.Box(k % 2 == 0 ? Thicket : WornThicket, new Vector3(at - wide * 0.09f, -0.1f, -out_ - 0.04f * (k % 3)), new Vector3(at + wide * 0.09f, -0.02f, 0.1f));
        }
        float z = -out_, y = 0f;
        bool ladder = -ground(new Vector2(x, z - 0.4f)) > 1.75f;
        float rise = ladder ? 0.27f : 0.2f, run = ladder ? 0.1f : 0.29f;
        var treads = new List<Vector3> { new(x, -0.02f, z + 0.15f) };
        for (int k = 0; k < 26; k++)
        {
            float land = ground(new Vector2(x, z - 0.2f));
            if (y - land < 0.24f) break;
            y -= Mathf.Min(rise, y - land - 0.04f);
            z -= run;
            treads.Add(new Vector3(x, y + 0.016f, z + 0.13f));
            foreach (float off in ladder ? new[] { 0f } : new[] { -0.07f, 0.07f }) g.Tube(new[] { new Vector3(x - wide * 0.55f, y - 0.05f, z + 0.13f + off), new Vector3(x + wide * 0.55f, y - 0.05f, z + 0.13f + off) }, _ => 0.066f, 6, (_, _) => k % 2 == 0 ? Thicket : WornThicket);
        }
        if (ladder && y < -0.6f) r.Ladder(new Vector3(x, y, z + 0.13f), new Vector3(x, 0f, -out_), wide);
        foreach (float side in new[] { -1f, 1f })
        {
            float low = ground(new Vector2(x + side * wide * 0.42f, z + 0.05f));
            g.Tube(new[] { new Vector3(x + side * wide * 0.42f, -0.14f, 0f), new Vector3(x + side * wide * 0.42f, -0.14f, -out_), new Vector3(x + side * wide * 0.42f, Mathf.Min(low, y) - 0.02f, z + 0.05f) }, _ => 0.055f, 6, (_, _) => WornThicket);
            GiantGrowth.Pad(g, new Vector3(x + side * wide * 0.42f, low, z + 0.05f), 0.2f, 7 + (int)side);
            if (ladder || treads.Count > RopedFrom) CapGrowth.Rope(g, new Vector3(x + side * wide * 0.56f, 0.85f, 0f), new Vector3(x + side * wide * 0.56f, Mathf.Min(low, y) + 0.95f, z - 0.1f), 0.05f, 0.03f, 8, CityLooks.GreatRope);
        }
        treads.Reverse();
        if (treads.Count > 2) r.climbs.Add(new KitClimb(ladder ? "its ladder of poles" : "its steps", treads));
        return z;
    }

    static void Walls(KitRecipe r, Grown g, ShellForm f, float z0, float z1, float inset, float doorWide, float doorHigh, bool lit, KitStorey room = null)
    {
        float cx = f.at.x;
        float Half(float z) => GiantGrowth.Narrowed(f, (z - f.front) / f.Length) - inset;
        Vector3 Up(float x, float z, float v, float from) => new(cx + x, Mathf.Lerp(from, GiantGrowth.RoofAt(f, x, z) - 0.05f, v), z);
        int run = Mathf.Max(8, Mathf.RoundToInt((z1 - z0) / 0.2f));
        g.shown = GrownShown.Whole;
        foreach (float side in new[] { -1f, 1f }) GiantGrowth.Woven(g, (u, v) => Up(side * Half(Mathf.Lerp(z0, z1, u)), Mathf.Lerp(z0, z1, u), v, 0f), run, 14, within: new Vector3(cx, 1f, (z0 + z1) * 0.5f));
        GiantGrowth.Woven(g, (u, v) => Up(Mathf.Lerp(-Half(z1), Half(z1), u), z1, v, 0f), 14, 8, within: new Vector3(cx, 1f, (z0 + z1) * 0.5f));
        float wide = Half(z0), door = doorWide * 0.5f + 0.03f;
        foreach (float side in new[] { -1f, 1f }) GiantGrowth.Woven(g, (u, v) => Up(side * Mathf.Lerp(door, wide, u), z0, v, 0f), Mathf.Max(6, Mathf.RoundToInt((wide - door) / 0.11f)), 20, within: new Vector3(cx, 1f, (z0 + z1) * 0.5f));
        GiantGrowth.Woven(g, (u, v) => Up(Mathf.Lerp(-door, door, u), z0, v, doorHigh), 10, 9, within: new Vector3(cx, 1f, (z0 + z1) * 0.5f));
        g.shown = GrownShown.Plain;
        foreach (float side in new[] { -1f, 1f })
        {
            g.Leaf(3, 1, (i, j) => Up(side * Half(Mathf.Lerp(z0, z1, i / 3f)), Mathf.Lerp(z0, z1, i / 3f), j, 0f), Weed);
            g.Leaf(2, 1, (i, j) => Up(side * Mathf.Lerp(door, wide, i / 2f), z0, j, 0f), Weed);
        }
        g.shown = GrownShown.Always;
        foreach (float side in new[] { -1f, 1f })
        {
            GiantGrowth.Pole(g, new Vector3(cx + side * (door + 0.05f), -0.05f, z0 - 0.03f), new Vector3(cx + side * (door + 0.05f), GiantGrowth.RoofAt(f, door, z0), z0 - 0.03f), 0.06f, r.seed + (int)side);
            GiantGrowth.Pole(g, new Vector3(cx + side * wide, -0.05f, z0), new Vector3(cx + side * wide, GiantGrowth.RoofAt(f, wide, z0), z0), 0.07f, r.seed + 5 + (int)side);
            if (!lit) continue;
            float x = side * Mathf.Lerp(door, wide, 0.52f), y = 1.45f, eye = Mathf.Min(0.24f, (wide - door) * 0.26f);
            GiantGrowth.Pane(g, new Vector3(cx + x, y, z0 - 0.04f), eye, CityLooks.PearlLit);
            GiantGrowth.Turns(g, new Vector3(cx + x, y, z0 - 0.03f), Vector3.forward, eye, 1, 0.035f, Thicket);
            r.Glow(SolidShape.Dome, CityLooks.PearlLit, new Vector3(cx + x, y, z0 - 0.25f), Vector3.one * 0.34f, Quaternion.identity);
            room?.windows.Add((new Vector3(cx + x, y, z0 + 0.4f), 0.2f, CityLooks.PearlLit));
        }
        g.Tube(new[] { new Vector3(cx - door - 0.15f, doorHigh + 0.03f, z0 - 0.05f), new Vector3(cx + door + 0.15f, doorHigh + 0.03f, z0 - 0.05f) }, _ => 0.06f, 6, (_, _) => WornThicket);
    }

    static void Entered(KitRecipe r, float x, float z0, float doorWide, float high, bool pair = false)
    {
        float half = doorWide * 0.5f, face = z0 - 0.04f, plane = z0 + WallThick + 0.02f + TimberParts.LeafThick, front = plane + KitRecipe.Body + (pair ? 0.55f : 0.62f) * doorWide;
        r.Door(x, doorWide, high, face, FloorTop);
        r.Threshold(new Vector3(x - half + 0.08f, FloorTop, face), new Vector3(x + half - 0.08f, FloorTop + high - 0.06f, front), face);
        TimberParts.Hang(r, WornWeed, x, plane, doorWide - 0.03f, high, FloorTop, face, 1, pair);
    }

    static void Hoop(Grown g, ShellForm f, float v, float round, float horns, int number)
    {
        foreach (float off in new[] { 0f, round * 2f })
        {
            var path = new Vector3[15];
            for (int k = 0; k < 15; k++) path[k] = GiantGrowth.OnShell(f, -1f + 2f * k / 14f, v) + new Vector3(0f, -round * 1.2f, off - 0.02f);
            g.Tube(path, _ => round, 6, (_, _) => off > 0f ? WornThicket : Thicket);
        }
        g.shown = GrownShown.Whole;
        for (int k = 1; k < 8; k++)
        {
            float u = -1f + 2f * k / 8f;
            GiantGrowth.Turns(g, GiantGrowth.OnShell(f, u, v) + new Vector3(0f, -round * 1.2f, round), GiantGrowth.OnShell(f, u + 0.04f, v) - GiantGrowth.OnShell(f, u - 0.04f, v), round * 1.9f, 3, 0.017f);
        }
        g.shown = GrownShown.Always;
        if (horns <= 0f) return;
        var top = GiantGrowth.OnShell(f, 0f, v) + new Vector3(0f, -0.02f, -0.06f);
        foreach (float side in new[] { -1f, 1f }) GiantGrowth.Pole(g, top + new Vector3(-side * 0.42f * horns, -0.52f * horns, 0.05f), top + new Vector3(side * 0.62f * horns, 0.78f * horns, -0.12f), 0.05f + 0.02f * horns, number + (int)side);
        GiantGrowth.Turns(g, top + new Vector3(0f, 0.04f, 0f), Vector3.right, 0.13f * horns, 4, 0.03f, CityLooks.Dulse);
    }

    static GiantShape Shape(ShellForm f, float z0, float z1, float inset) => new() { cx = f.at.x, z0 = z0, z1 = z1, half = z => GiantGrowth.Narrowed(f, (z - f.front) / f.Length) - inset, roof = (x, z) => GiantGrowth.RoofAt(f, x, z) - 0.16f };

    static void House(KitRecipe r, SettlementBuilding h, Func<Vector2, float> ground)
    {
        var g = new Grown(r) { thrifty = true };
        int form = Form(h);
        float inset = form == 3 ? 0.55f : 0f, half = h.wide * 0.5f - 0.12f - inset * 0.5f, cx = h.wide * 0.5f + (form == 3 ? -inset * 0.5f : 0f);
        var f = new ShellForm { at = new Vector3(cx, 0f, 0f), half = half, eaves = h.eaves + 0.15f * U(h.seed, 1, 8811), rise = h.rise + 0.35f * U(h.seed, 2, 8811), front = 0.75f, wall = WallAt, ends = h.deep - 0.75f, back = h.deep - 0.05f, lip = 0.75f + 0.45f * U(h.seed, 3, 8811), droop = 0.42f + 0.16f * U(h.seed, 4, 8811), close = 0.88f, number = Mathf.Abs(h.seed) % 1000, bands = (form & 1) == 1 ? 2 : 1, rows = 11, across = 11, crest = (form & 2) == 2, patched = h.household.standing == Standing.Middle };
        Raft(r, g, h, ground, cx - half + 0.22f, cx + half - 0.22f, 0f, h.deep - 0.9f);
        GiantGrowth.Shell(g, f);
        var shape = Shape(f, WallAt, h.deep - 0.75f, 0.36f);
        var room = GiantRooms.Lit(r, shape, 1f, 4.2f);
        Walls(r, g, f, WallAt, h.deep - 0.75f, 0.32f, 1f, DoorHigh, true, room);
        Hoop(g, f, 0.015f, 0.055f, 1f, h.seed);
        foreach (float side in new[] { -1f, 1f })
        {
            float x = side * (half - 0.16f);
            GiantGrowth.Pole(g, new Vector3(cx + x, -0.3f, 0.85f), new Vector3(cx + x, f.eaves + 0.1f, 0.85f), 0.075f, h.seed + 9);
            g.shown = GrownShown.Whole;
            GiantGrowth.Turns(g, new Vector3(cx + x, f.eaves - 0.05f, 0.85f), Vector3.up, 0.09f, 5, 0.022f);
            GiantGrowth.Turns(g, new Vector3(cx + x, 0.02f, 0.85f), Vector3.up, 0.09f, 4, 0.022f);
            g.shown = GrownShown.Always;
        }
        Poled(g, cx, z => GiantGrowth.Narrowed(f, (z - f.front) / f.Length) - 0.33f, 0.95f, h.deep - 0.76f);
        float step = StepAt(h, ground);
        Stairs(r, g, step, 1.05f, Gangboard, ground);
        Entered(r, cx, WallAt, 1f, LeafHigh);
        GiantRooms.Furnish(r, g, room, shape, GiantHousehold.Of(h.household.name), -TimberParts.FirstHinge(h.seed), Mathf.Abs(h.seed) % 9973, false);
        float hook = step < h.wide * 0.5f ? 0.62f : -0.62f;
        var eave = GiantGrowth.OnShell(f, hook, 0.01f);
        GiantGrowth.Lamp(r, g, eave - Vector3.up * 0.1f, 0.34f, 0.16f);
        for (int k = 0; k < 4; k++)
        {
            var at = GiantGrowth.OnShell(f, -hook * (0.35f + 0.2f * k), 0.005f) - Vector3.up * 0.12f;
            GiantGrowth.KnottedCord(g, at, 0.45f + 0.4f * U(h.seed, k, 8812), 2 + k % 3, h.seed + k, k == 2 ? CityLooks.GreatRope : null);
        }
        if (form == 3)
        {
            float x0 = cx + half - 0.1f, x1 = h.wide + 0.1f, z0 = 2f, z1 = h.deep - 2f;
            GiantGrowth.Woven(g, (u, v) => new Vector3(Mathf.Lerp(x0 - 0.25f, x1, v), 1.75f - 0.55f * v - 0.1f * Mathf.Sin(Mathf.PI * u), Mathf.Lerp(z0, z1, u)), 12, 5, 0.03f);
            foreach (float z in new[] { z0, z1 })
            {
                float low = ground(new Vector2(x1 - 0.05f, z));
                GiantGrowth.Pole(g, new Vector3(x1 - 0.05f, low, z), new Vector3(x1 - 0.05f, 1.3f, z), 0.05f, h.seed + (int)z);
                GiantGrowth.Pad(g, new Vector3(x1 - 0.05f, low, z), 0.2f, 3);
            }
        }
    }

    public static float OffSteps(SettlementBuilding b, Vector2 p, Func<Vector2, float> height)
    {
        if (b.kit is WellHouse or BrowHouse) return float.MaxValue;
        float x = b.kit is Inn or Store ? b.wide * 0.5f : StepAt(b, CottageDress.Below(b, (u, v) => height(new Vector2(u, v))));
        var along = Quaternion.Euler(0f, b.Turn, 0f) * Vector3.right;
        var head = CottageDress.Corner(b) + new Vector2(along.x, along.z) * x;
        return SettlementSums.Nearest(new[] { head, head + b.front * StepsReach }, p, out _);
    }

    const float StepsReach = 3.4f;
    const int RopedFrom = 8;

    static float StepAt(SettlementBuilding h, Func<Vector2, float> ground) => h.sideOn || ground(new Vector2(h.wide - 0.75f, -0.5f)) >= ground(new Vector2(0.75f, -0.5f)) ? h.wide - 0.75f : 0.75f;

    static void Hut(KitRecipe r, SettlementBuilding h, Func<Vector2, float> ground)
    {
        var g = new Grown(r) { thrifty = true };
        int form = Form(h);
        if (form > 0)
        {
            var made = form == 1 ? GiantHuts.TurnedScale(r, g, h, ground) : form == 2 ? GiantHuts.HungBasket(r, g, h, ground) : GiantHuts.Shaggy(r, g, h, ground);
            Raft(r, g, h, ground, 0.2f, h.wide - 0.2f, 0f, form == 2 ? made.z0 + 0.1f : h.deep - 0.2f);
            Hutted(r, g, h, made, ground);
            return;
        }
        float x0 = 0.2f, x1 = h.wide - 0.2f, high = 2.75f, low = 1.55f, z0 = 1f, z1 = h.deep - 0.35f;
        float cx = h.wide * 0.5f;
        float Roof(float z) => Mathf.Lerp(high, low, Mathf.InverseLerp(0.25f, h.deep, z));
        Raft(r, g, h, ground, x0, x1, 0f, h.deep - 0.2f);
        Vector3 Mat(float u, float v)
        {
            float x = Mathf.Lerp(-0.12f, h.wide + 0.12f, u), z = Mathf.Lerp(-0.15f, h.deep + 0.15f, v), rag = v > 0.99f ? 0.12f * CapGrowth.Wave(9f * u, h.seed, 2, 6) : 0f;
            return new Vector3(x, Roof(z) + 0.12f + 0.16f * Mathf.Sin(Mathf.PI * u) - 0.1f * Mathf.Sin(Mathf.PI * v) + 0.03f * CapGrowth.Wave(5f * u + 7f * v, h.seed, 1, 4), z + rag);
        }
        g.shown = GrownShown.Whole;
        GiantGrowth.Woven(g, Mat, 30, 26, 0.045f, WornWeed, CityLooks.OldWeed, within: new Vector3(cx, 0.5f, 3f), indoors: p => p.x > x0 && p.x < x1 && p.z > z0 && p.z < z1);
        for (int k = 0; k < 9; k++)
        {
            float u = 0.12f + 0.76f * U(h.seed, k, 8821), v = 0.06f + 0.5f * U(h.seed, k, 8822);
            GiantGrowth.ScaleOn(g, Mat, u, v, 0.2f, 0.24f, 0.05f, k % 2 == 0 ? CityLooks.OldScale : GiantGrowth.WornScale, CityLooks.HideDark);
        }
        g.shown = GrownShown.Plain;
        g.Leaf(1, 1, (i, j) => Mat(i, j), WornWeed);
        g.shown = GrownShown.Always;
        for (int k = 0; k < 5; k++)
        {
            float u = 0.08f + 0.21f * k;
            CapGrowth.Rope(g, Mat(u, 1f), Mat(u, 1f) - Vector3.up * 0.45f, 0f, 0.02f, 1);
            CapGrowth.Boulder(g, Mat(u, 1f) - Vector3.up * 0.55f, new Vector3(0.11f, 0.14f, 0.1f), 30f * k, k, GiantGrowth.Barnacle);
        }
        foreach (float x in new[] { x0 + 0.05f, x1 - 0.05f })
        {
            GiantGrowth.Pole(g, new Vector3(x, -0.25f, 0.3f), new Vector3(x + (x < cx ? -0.12f : 0.12f), high + 0.75f, 0.2f), 0.075f, h.seed);
            GiantGrowth.Pole(g, new Vector3(x, -0.2f, z1), new Vector3(x, Roof(z1) + 0.1f, z1), 0.07f, h.seed + 2);
            GiantGrowth.Turns(g, new Vector3(x, high + 0.02f, 0.27f), Vector3.up, 0.085f, 4, 0.024f);
            GiantGrowth.Pole(g, new Vector3(x, high, 0.25f), new Vector3(x, low + 0.12f, h.deep), 0.055f, h.seed + 3);
        }
        GiantGrowth.Pole(g, new Vector3(-0.15f, high, 0.27f), new Vector3(h.wide + 0.15f, high, 0.27f), 0.06f, h.seed + 4);
        float door = 0.48f;
        float Above(float x, float z) => Mat(Mathf.InverseLerp(-0.12f, h.wide + 0.12f, x), Mathf.InverseLerp(-0.15f, h.deep + 0.15f, z)).y - 0.02f;
        g.shown = GrownShown.Whole;
        foreach (float side in new[] { -1f, 1f })
        {
            GiantGrowth.Woven(g, (u, v) => new Vector3(side < 0f ? x0 : x1, v * Above(side < 0f ? x0 : x1, Mathf.Lerp(z0, z1, u)), Mathf.Lerp(z0, z1, u)), 20, 15, within: new Vector3(cx, 1f, 3f));
            GiantGrowth.Woven(g, (u, v) => new Vector3(Mathf.Lerp(cx + side * door, side < 0f ? x0 : x1, u), v * Above(Mathf.Lerp(cx + side * door, side < 0f ? x0 : x1, u), z0), z0), 14, 18, within: new Vector3(cx, 1f, 3f));
        }
        GiantGrowth.Woven(g, (u, v) => new Vector3(Mathf.Lerp(cx - door, cx + door, u), Mathf.Lerp(DoorHigh, Above(Mathf.Lerp(cx - door, cx + door, u), z0), v), z0), 6, 3, within: new Vector3(cx, 1f, 3f));
        GiantGrowth.Woven(g, (u, v) => new Vector3(Mathf.Lerp(x0, x1, u), v * Above(Mathf.Lerp(x0, x1, u), z1), z1), 14, 7, within: new Vector3(cx, 1f, 3f));
        g.shown = GrownShown.Plain;
        foreach (float x in new[] { x0, x1 }) g.Leaf(1, 1, (i, j) => new Vector3(x, j * Roof(i == 0 ? z0 : z1), i == 0 ? z0 : z1), Weed);
        g.shown = GrownShown.Always;
        foreach (float side in new[] { -1f, 1f }) GiantGrowth.Pole(g, new Vector3(cx + side * (door + 0.04f), 0f, z0 - 0.03f), new Vector3(cx + side * (door + 0.04f), Roof(z0) + 0.08f, z0 - 0.03f), 0.05f, h.seed + (int)side);
        Hutted(r, g, h, new GiantShape { cx = cx, z0 = z0, z1 = z1, half = _ => cx - x0, roof = (_, z) => Roof(z) - 0.05f }, ground);
        GiantGrowth.Lamp(r, g, new Vector3(U(h.seed, 5, 8821) < 0.5f ? 0.55f : h.wide - 0.55f, high, 0.27f), 0.45f, 0.14f);
        for (int k = 0; k < 3; k++) GiantGrowth.KnottedCord(g, new Vector3(cx - 0.35f + 0.35f * k, high, 0.27f), 0.3f + 0.1f * (k % 2), 2, h.seed + k, k == 1 ? null : CityLooks.GreatRope);
        g.shown = GrownShown.Whole;
        for (int k = 0; k < 6; k++) CapGrowth.Boulder(g, new Vector3(Mathf.Lerp(x0, x1, U(h.seed, k, 8823)), ground(new Vector2(cx, 0.6f + 0.7f * k)) + 0.1f, 0.6f + 0.7f * k), Vector3.one * (0.16f + 0.14f * U(h.seed, k, 8824)), 40f * k, k, k % 2 == 0 ? WornWeed : GiantGrowth.Barnacle);
        g.shown = GrownShown.Always;
    }

    static void Hutted(KitRecipe r, Grown g, SettlementBuilding h, GiantShape s, Func<Vector2, float> ground)
    {
        Poled(g, s.cx, s.half, s.z0, s.z1);
        Stairs(r, g, StepAt(h, ground), 0.9f, 0.2f, ground);
        Entered(r, s.cx, s.z0, 0.94f, 1.95f);
        int leaf = -TimberParts.FirstHinge(h.seed);
        var room = GiantRooms.Lit(r, s, 0.94f, 3.4f);
        float x = -leaf * Mathf.Min(h.sideOn ? 0.92f : 1.15f, 0.5f * (0.56f + s.half(s.z0)));
        GiantGrowth.Pane(g, new Vector3(s.cx + x, 1.4f, s.z0 - 0.04f), 0.17f, CityLooks.PearlLit);
        GiantGrowth.Turns(g, new Vector3(s.cx + x, 1.4f, s.z0 - 0.03f), Vector3.forward, 0.17f, 1, 0.03f, Thicket);
        room.windows.Add((new Vector3(s.cx + x, 1.4f, s.z0 + 0.4f), 0.2f, CityLooks.PearlLit));
        GiantRooms.Furnish(r, g, room, s, GiantHousehold.Of(h.household.name), leaf, Mathf.Abs(h.seed) % 9973, true);
        if (Form(h) == 0) return;
        GiantGrowth.Lamp(r, g, new Vector3(s.cx + leaf * 0.85f, s.roof(0.85f, s.z0), s.z0 - 0.3f), 0.35f, 0.14f);
    }

    static void Sign(Grown g, Vector3 foot, float high, string thing, int number)
    {
        GiantGrowth.Pole(g, foot, foot + Vector3.up * high, 0.055f, number);
        GiantGrowth.Pole(g, foot + new Vector3(-0.55f, high - 0.18f, 0f), foot + new Vector3(0.55f, high - 0.12f, 0f), 0.035f, number + 1);
        GiantGrowth.Turns(g, foot + Vector3.up * (high - 0.15f), Vector3.right, 0.06f, 3, 0.018f);
        for (int k = 0; k < 6; k++) GiantGrowth.KnottedCord(g, foot + new Vector3(-0.45f + 0.18f * k, high - 0.15f, -0.02f), 0.5f + 0.35f * Mathf.Sin(1f + k), 2 + k % 3, number + k);
        CapGrowth.Puffball(g, foot + Vector3.up * (high + 0.1f), 0.12f, number, GiantGrowth.Pearl);
        if (thing != "cup") return;
        var at = foot + new Vector3(0f, high - 1.15f, -0.08f);
        g.Tube(new[] { at, at + Vector3.up * 0.06f, at + Vector3.up * 0.22f, at + Vector3.up * 0.4f }, t => 0.1f + 0.14f * t, 12, (_, _) => GiantGrowth.Pearl);
        CapGrowth.Rope(g, foot + new Vector3(0f, high - 0.15f, -0.08f), at + Vector3.up * 0.4f, 0f, 0.02f, 1);
    }

    static void InnOf(KitRecipe r, SettlementBuilding h, Func<Vector2, float> ground)
    {
        var g = new Grown(r) { thrifty = true };
        float cx = h.wide * 0.5f, half = cx - 0.15f, porch = 2.6f;
        var f = new ShellForm { at = new Vector3(cx, 0f, 0f), half = half, eaves = h.eaves, rise = h.rise, front = porch - 0.6f, wall = porch, ends = h.deep - 0.8f, back = h.deep - 0.05f, lip = 1.2f, droop = 0.4f, close = 0.86f, number = 77, bands = 3, rows = 15, across = 13, crest = true };
        Raft(r, g, h, ground, 0.3f, h.wide - 0.3f, 0f, h.deep - 0.9f);
        GiantGrowth.Shell(g, f);
        var shape = Shape(f, porch, h.deep - 0.8f, 0.38f);
        var room = GiantRooms.Lit(r, shape, 1.2f, 4.8f);
        Walls(r, g, f, porch, h.deep - 0.8f, 0.34f, 1.2f, DoorHigh, true, room);
        Hoop(g, f, 0.012f, 0.07f, 1.4f, h.seed);
        Vector3 Awning(float u, float v) => new(Mathf.Lerp(0.05f, h.wide - 0.05f, u), Mathf.Lerp(2.75f, 2.35f, v) - 0.12f * Mathf.Sin(Mathf.PI * u * 3f) * Mathf.Sin(Mathf.PI * u * 3f), Mathf.Lerp(porch - 0.5f, -0.5f, v));
        g.shown = GrownShown.Whole;
        GiantGrowth.Woven(g, Awning, 30, 12, 0.035f);
        g.shown = GrownShown.Plain;
        g.Leaf(1, 1, (i, j) => Awning(i, j), Weed);
        g.shown = GrownShown.Always;
        for (int k = 0; k < 4; k++)
        {
            float x = Mathf.Lerp(0.2f, h.wide - 0.2f, k / 3f), low = ground(new Vector2(x, -0.35f));
            GiantGrowth.Pole(g, new Vector3(x, low, -0.35f), new Vector3(x, 2.65f, -0.35f), 0.075f, k);
            GiantGrowth.Pad(g, new Vector3(x, low, -0.35f), 0.28f, k);
            if (k < 3) GiantGrowth.Lamp(r, g, new Vector3(Mathf.Lerp(0.2f, h.wide - 0.2f, (k + 0.5f) / 3f), 2.36f, -0.4f), 0.35f, 0.19f);
        }
        GiantGrowth.Pole(g, new Vector3(-0.2f, 2.42f, -0.36f), new Vector3(h.wide + 0.2f, 2.42f, -0.36f), 0.065f, 6);
        foreach (float x in new[] { 1.1f, h.wide - 1.1f })
        {
            foreach (float s in new[] { -0.32f, 0.32f }) CapGrowth.Rope(g, new Vector3(x + s, 2.4f, 1f), new Vector3(x + s, 0.48f, 1f), 0f, 0.025f, 1);
            r.Box(WornThicket, new Vector3(x - 0.42f, 0.44f, 0.82f), new Vector3(x + 0.42f, 0.49f, 1.18f));
        }
        Poled(g, cx, z => GiantGrowth.Narrowed(f, (z - f.front) / f.Length) - 0.35f, porch - 0.2f, h.deep - 0.81f);
        Stairs(r, g, cx, 1.8f, 0.45f, ground);
        Entered(r, cx, porch, 1.2f, LeafHigh);
        GiantRooms.Inn(r, g, room, shape, GiantHousehold.Of(h.household.name));
        Sign(g, new Vector3(-0.35f, ground(new Vector2(-0.35f, 0.2f)), 0.2f), 3.4f - ground(new Vector2(-0.35f, 0.2f)), "cup", 5);
    }

    static void Tent(KitRecipe r, SettlementBuilding h, Func<Vector2, float> ground)
    {
        var g = new Grown(r) { thrifty = true };
        float cx = h.wide * 0.5f, ridge = h.eaves + h.rise, z0 = 0.9f, z1 = h.deep - 0.5f;
        const int frames = 6;
        Raft(r, g, h, ground, 0.6f, h.wide - 0.6f, 0f, h.deep - 0.3f, 0.3f);
        float Sag(float t) => ridge - 0.5f * Mathf.Sin(Mathf.PI * Mathf.Repeat(t * (frames - 1f), 1f)) * 0.35f;
        for (int k = 0; k < frames; k++)
        {
            float z = Mathf.Lerp(z0, z1, k / (frames - 1f));
            foreach (float side in new[] { -1f, 1f })
            {
                float foot = ground(new Vector2(cx + side * (cx + 0.1f), z));
                GiantGrowth.Pole(g, new Vector3(cx + side * (cx + 0.1f), foot, z), new Vector3(cx - side * 0.75f, ridge + 0.95f, z + 0.05f * side), 0.1f, k * 2 + (int)side);
                GiantGrowth.Pad(g, new Vector3(cx + side * (cx + 0.1f), foot, z), 0.38f, k);
            }
            GiantGrowth.Turns(g, new Vector3(cx, ridge + 0.1f, z), Vector3.forward, 0.2f, 5, 0.035f, k is 0 or frames - 1 ? CityLooks.Dulse : null);
        }
        GiantGrowth.Pole(g, new Vector3(cx, ridge, -0.4f), new Vector3(cx, ridge, h.deep + 0.3f), 0.09f, 3);
        Vector3 Side(float side, float u, float v)
        {
            float z = Mathf.Lerp(-0.1f, h.deep - 0.1f, u), panel = Mathf.Sin(Mathf.PI * Mathf.Repeat(u * (frames - 1f), 1f));
            float x = cx + side * Mathf.Lerp(0.05f, cx - 0.1f, v), y = Mathf.Lerp(Sag(u), -0.12f, v) - 0.3f * panel * Mathf.Sin(Mathf.PI * v);
            return new Vector3(x, y + 0.08f, z);
        }
        g.shown = GrownShown.Whole;
        foreach (float side in new[] { -1f, 1f })
        {
            GiantGrowth.Woven(g, (u, v) => Side(side, u, v), 80, 30, 0.04f, CityLooks.OldWeed, CityLooks.DriedWeed, within: new Vector3(cx, 0.5f, 6f), indoors: p => p.y > 0f && p.z > z0 + 0.6f && p.z < h.deep - 0.4f);
            GiantGrowth.Woven(g, (u, v) => Side(side, u, 0.97f) - new Vector3(side * 0.12f * v, 0.6f * v, 0f), 80, 5, 0.02f, CityLooks.OldWeed, CityLooks.DriedWeed, within: new Vector3(cx, -0.3f, 6f), indoors: _ => false);
            GiantGrowth.Net(g, (u, v) => Side(side, 0.05f + 0.9f * u, 0.42f + 0.56f * v) + new Vector3(side * 0.16f, 0.12f, 0f), 20, 6, 0.022f);
        }
        GiantGrowth.Woven(g, (u, v) => { float t = Mathf.Lerp(0.002f, 0.998f, u), x = -0.42f + 0.84f * v; return Side(Mathf.Sign(x), t, Mathf.Abs(x) / (cx - 0.15f)) + new Vector3(0f, 0.05f, 0f); }, 60, 4, 0.02f);
        g.shown = GrownShown.Plain;
        foreach (float side in new[] { -1f, 1f }) g.Leaf(1, 1, (i, j) => Side(side, i, j), Weed);
        g.shown = GrownShown.Always;
        float wall = z0 + 0.6f, wide = 2.2f, high = 2.4f, door = wide * 0.5f + 0.04f;
        float Slope(float x) => Mathf.Lerp(ridge, -0.12f, Mathf.Abs(x) / (cx - 0.1f)) - 0.12f;
        foreach (float z in new[] { wall, h.deep - 0.4f })
            foreach (float side in new[] { -1f, 1f })
            {
                bool front = z < 3f;
                float from = front ? door : 0f;
                GiantGrowth.Woven(g, (u, v) => new Vector3(cx + side * Mathf.Lerp(from, cx - 0.35f, u), v * Slope(Mathf.Lerp(from, cx - 0.35f, u)), z), 14, 14, 0.03f);
                if (!front) continue;
                GiantGrowth.Woven(g, (u, v) => new Vector3(cx + side * door * u, Mathf.Lerp(high + 0.05f, Slope(door * u), v), z), 6, 8, 0.03f);
                GiantGrowth.Pole(g, new Vector3(cx + side * (door + 0.05f), 0f, z - 0.03f), new Vector3(cx + side * (door + 0.05f), Slope(door), z - 0.03f), 0.08f, 5);
            }
        g.within = true;
        g.Sheet(6, 10, (i, j) => new Vector3(Mathf.Lerp(0.7f, h.wide - 0.7f, i / 6f), FloorTop, Mathf.Lerp(wall, z1, j / 10f)), (_, j) => j % 2 == 0 ? Thicket : WornThicket);
        g.within = false;
        Stairs(r, g, cx, 2.6f, 0.2f, ground);
        Entered(r, cx, wall, wide, high, true);
        var shape = new GiantShape { cx = cx, z0 = wall, z1 = h.deep - 0.4f, half = _ => cx - 0.9f, roof = (x, _) => Slope(x) - 0.25f };
        var room = GiantRooms.Lit(r, shape, wide, 5.6f);
        GiantRooms.Store(r, g, room, shape);
        GiantGrowth.Lamp(r, g, new Vector3(cx + 0.5f, ridge - 0.5f, 0.2f), 0.7f, 0.24f);
        GiantGrowth.Lamp(r, g, new Vector3(cx - 0.6f, ridge - 0.6f, 0.2f), 1.05f, 0.2f);
    }

    static void Well(KitRecipe r, SettlementBuilding h, Func<Vector2, float> ground)
    {
        var g = new Grown(r) { thrifty = true };
        var mid = new Vector3(h.wide * 0.5f, 0f, h.deep * 0.5f);
        Vector3 On(float a, float reach, float up) => mid + new Vector3(Mathf.Cos(a) * reach, up, Mathf.Sin(a) * reach);
        float Low(float a, float reach) => ground(new Vector2(mid.x + Mathf.Cos(a) * reach, mid.z + Mathf.Sin(a) * reach));
        const int frames = 9;
        g.Sheet(36, 5, (i, j) => On(Round * i / 36f, 3.35f * (1f - j / 5f), -0.42f + 0.012f * CapGrowth.Wave(Round * i / 36f + j, 4, 2, 6)), (_, j) => j == 0 ? CityLooks.HidePale : CityLooks.Slate, true);
        g.Sheet(40, 4, (i, j) =>
        {
            float a = Round * i / 40f, v = j / 4f, lip = 1f + 0.05f * CapGrowth.Wave(a, 9, 3, 7);
            return On(a, Mathf.Lerp(4.6f, 2.75f, v) * lip, Mathf.Lerp(Low(a, 4.6f) - 0.08f, -0.5f, Mathf.Pow(v, 3f)) + 0.62f * Mathf.Sin(Mathf.PI * Mathf.Min(1f, v * 1.12f)));
        }, (_, j) => j == 3 ? CityLooks.HideDark : j == 2 ? CityLooks.HidePale : CityLooks.Hide, true);
        for (int k = 0; k < frames; k++)
        {
            float a = Round * (k + 0.25f) / frames, next = Round * (k + 1.25f) / frames;
            foreach (float s in new[] { -0.13f, 0.13f })
            {
                float foot = Low(a + s, 4.85f);
                GiantGrowth.Pole(g, On(a + s, 4.85f, foot), On(a - 0.4f * s, 3.7f, h.eaves + 0.75f), 0.085f, k * 2 + (s > 0f ? 1 : 0));
                GiantGrowth.Pad(g, On(a + s, 4.85f, foot), 0.3f, k);
            }
            GiantGrowth.Turns(g, On(a, 3.86f, h.eaves + 0.2f), On(a, 3.7f, 1f) - On(a, 4.85f, 0f), 0.17f, 5, 0.03f, k % 3 == 0 ? CityLooks.Dulse : null);
            GiantGrowth.Pole(g, On(a, 3.9f, h.eaves), On(next, 3.9f, h.eaves), 0.065f, k);
            if (k % 3 == 1) continue;
            GiantGrowth.Lamp(r, g, On((a + next) * 0.5f, 3.75f, h.eaves), 0.35f + 0.2f * (k % 2), 0.21f);
        }
        Vector3 Petal(float u, float v)
        {
            float a = u, flare = Mathf.Lerp(3.2f, 5.35f, v), up = h.eaves + 0.35f + 1.25f * Mathf.Pow(v, 0.7f) + 0.1f * Mathf.Sin(frames * a);
            return On(a, flare, up);
        }
        g.shown = GrownShown.Whole;
        for (int row = 1; row >= 0; row--)
        {
            int n = 20;
            for (int k = 0; k < n; k++)
                foreach (bool under in new[] { false, true })
                {
                    float a = Round * (k + 0.5f * row) / n, off = under ? -0.05f - 0.07f * row - 0.03f * (k % 2) : 0f;
                    string look = under ? k % 3 == row ? GiantGrowth.WornScale : Scale : k % 7 == 3 ? CityLooks.OldScale : k % 3 == 0 ? GiantGrowth.WornScale : Scale;
                    if (under) g.Sheet(5, 4, (i, j) => Petal(a + (i / 5f - 0.5f) * 0.36f * Mathf.Sqrt(1f - 0.8f * Mathf.Pow(j / 4f, 3f)), 0.42f * row + 0.62f * j / 4f) + Vector3.up * off, (_, _) => look, false, false);
                    else GiantGrowth.ScaleOn(g, (u, v) => Petal(-u, v), -a, 0.42f * row, 0.38f, 0.62f, 0.07f, look, CityLooks.ScaleEdge, true, false);
                }
        }
        g.shown = GrownShown.Plain;
        g.Sheet(18, 1, (i, j) => Petal(Round * i / 18f, j), (_, _) => Scale, true);
        g.Sheet(18, 1, (i, j) => Petal(Round * i / 18f, j), (_, _) => CityLooks.ScaleInner, true, true);
        g.shown = GrownShown.Always;
        for (int k = 0; k < 3; k++)
        {
            float a = Round * (k + 0.2f) / 3f;
            CapGrowth.Rope(g, On(a, 3.3f, h.eaves), On(a, 2.5f, 0.15f), 0f, 0.03f, 2);
            CapGrowth.Boulder(g, On(a, 2.5f, -0.1f), new Vector3(0.2f, 0.3f, 0.2f), 0f, k, WornWeed);
        }
        float lipTop = Low(-Mathf.PI * 0.5f, 4.6f) + 0.47f;
        r.Threshold(new Vector3(mid.x - 0.5f, lipTop, 0f), new Vector3(mid.x + 0.5f, lipTop + 1.95f, 0.85f), 0f);
        r.Room(new Vector3(mid.x - 0.45f, lipTop, 0.68f), new Vector3(mid.x + 0.45f, lipTop + 1.95f, 1.3f), false);
        r.Door(mid.x, 1.1f, 2.1f, 0f, lipTop);
    }

    static void Brow(KitRecipe r, SettlementBuilding h, Func<Vector2, float> ground)
    {
        var g = new Grown(r) { thrifty = true };
        float cx = h.wide * 0.5f, half = cx - 0.55f, wall = 3f, back = h.deep - 1f;
        var f = new ShellForm { at = new Vector3(cx, 0f, 0f), half = half, eaves = h.eaves, rise = h.rise, front = 1.2f, wall = wall, ends = back, back = h.deep - 0.1f, lip = 1.9f, droop = 0.3f, close = 0.8f, number = 41, bands = 7, rows = 35, across = 17, crest = true };
        GiantGrowth.Shell(g, f);
        Walls(r, g, f, wall, back, 0.5f, 2.6f, 2.75f, false);
        Hoop(g, f, 0.006f, 0.15f, 2.7f, 3);
        int n = 0;
        for (int k = 0; k <= 7; k++)
        {
            float z = Mathf.Lerp(1.5f, h.deep - 1.2f, k / 7f), wide = GiantGrowth.Narrowed(f, (z - f.front) / f.Length);
            foreach (float side in new[] { -1f, 1f })
            {
                float x = cx + side * (wide + 0.18f), low = ground(new Vector2(x, z));
                GiantGrowth.Pole(g, new Vector3(x + side * 0.35f, low, z), new Vector3(x - side * 0.15f, GiantGrowth.RoofAt(f, wide * 0.93f, z) + 0.5f, z), 0.17f, n++);
                GiantGrowth.Pad(g, new Vector3(x + side * 0.35f, low, z), 0.55f, n);
                GiantGrowth.Turns(g, new Vector3(x - side * 0.02f, h.eaves * 0.8f, z), Vector3.up, 0.2f, 6, 0.045f, k % 2 == 0 ? CityLooks.Dulse : null);
            }
        }
        g.within = true;
        g.Sheet(26, 84, (i, j) =>
        {
            float z = Mathf.Lerp(1.4f, back, j / 84f), wide = GiantGrowth.Narrowed(f, (z - f.front) / f.Length) - 0.5f, x = cx + Mathf.Lerp(-wide, wide, i / 26f);
            return new Vector3(x, FloorTop, z);
        }, (i, j) => U(i, j, 8841) < 0.05f ? CityLooks.HidePale : CityLooks.Hide);
        g.within = false;
        g.Sheet(8, 1, (i, j) => new Vector3(cx - half + half * i / 4f, j == 0 ? FloorTop : ground(new Vector2(cx - half + half * i / 4f, 1.4f)) - 0.05f, 1.4f), (_, _) => CityLooks.HideDark);
        for (float y = FloorTop - 0.04f, z = 1.36f; y - ground(new Vector2(cx, z)) > 0.06f && z > -3f; y -= 0.17f, z -= 0.3f)
            foreach (float o in new[] { -0.08f, 0.07f }) g.Tube(new[] { new Vector3(cx - 1.9f, y - 0.06f, z + o), new Vector3(cx, y - 0.06f, z + o), new Vector3(cx + 1.9f, y - 0.06f, z + o) }, _ => 0.085f, 7, (_, _) => o < 0f ? Thicket : WornThicket);
        Eye(r, g, f, h);
        Entered(r, cx, wall, 2.6f, 2.68f, true);
        var shape = Shape(f, wall, back, 0.55f);
        var room = GiantRooms.Lit(r, shape, 2.6f, 9f, false);
        GiantRooms.Hall(r, g, room, shape, 20.5f, h.eaves * 0.98f);
        foreach (float side in new[] { -1f, 1f })
        {
            GiantGrowth.Lamp(r, g, GiantGrowth.OnShell(f, side * 0.42f, 0.004f) - Vector3.up * 0.3f, 1.3f, 0.42f);
            GiantGrowth.Lamp(r, g, GiantGrowth.OnShell(f, side * 0.68f, 0.004f) - Vector3.up * 0.3f, 0.7f, 0.3f);
            for (int k = 0; k < 5; k++) GiantGrowth.KnottedCord(g, GiantGrowth.OnShell(f, side * (0.12f + 0.05f * k), 0.004f) - Vector3.up * 0.3f, 1.6f - 0.22f * k, 5, k * 3 + (int)side);
        }
        GiantGrowth.Fist(g, GiantGrowth.OnShell(f, 0f, 0.004f) - Vector3.up * 0.55f, 0.6f, 5);
        Drum(g, new Vector3(cx + 3.6f, ground(new Vector2(cx + 3.6f, -1.6f)), -1.6f), 1.5f);
    }

    static void Eye(KitRecipe r, Grown g, ShellForm f, SettlementBuilding h)
    {
        const float middle = 20.5f, long_ = 3.4f, tall = 1.25f;
        float up = h.eaves * 0.98f, out_ = f.at.x - GiantGrowth.Narrowed(f, (middle - f.front) / f.Length) - 0.42f;
        Vector3 At(float u, float v)
        {
            float lens = tall * Mathf.Pow(Mathf.Max(0f, 1f - u * u), 0.8f);
            return new Vector3(out_ - 0.32f * (1f - u * u) * (1f - v * v), up + lens * v + 0.35f * (1f - u * u) - 0.2f, middle + long_ * u);
        }
        g.Leaf(16, 6, (a, b) => At(-1f + a / 8f, -1f + b / 3f), CityLooks.PearlLit);
        foreach (var (reach, proud, look) in new[] { (1f, 0.06f, CityLooks.Dulse), (0.42f, 0.12f, CityLooks.HideDark) })
            g.Sheet(20, 2, (i, j) =>
            {
                float a = Round * i / 20f, off = reach * (1f - j / 2f);
                var p = At(Mathf.Cos(a) * off / long_, Mathf.Sin(a) * off / tall);
                return p - Vector3.right * proud;
            }, (_, _) => look, true, false);
        for (int k = 1; k < 9; k++)
        {
            if (k is 4 or 5) continue;
            float u = -1f + 2f * k / 9f;
            g.Tube(new[] { At(u, -1f), At(u, 0f) - Vector3.right * 0.03f, At(u, 1f) }, _ => 0.03f, 4, (_, _) => Thicket);
        }
        foreach (float v in new[] { -1f, 1f })
            foreach (float past in new[] { 1f, 1.22f })
            {
                var path = new Vector3[17];
                for (int k = 0; k < 17; k++)
                {
                    float u = -1.06f + 2.12f * k / 16f;
                    var p = At(Mathf.Clamp(u, -1f, 1f), v * past);
                    p.z = middle + long_ * u * past;
                    path[k] = p - Vector3.right * 0.05f;
                }
                g.Tube(path, _ => past > 1f ? 0.14f : 0.1f, 7, (_, _) => past > 1f ? CityLooks.OldScale : Thicket);
            }
        r.Glow(SolidShape.Dome, CityLooks.PearlLit, new Vector3(out_ - 0.8f, up, middle - 1.6f), Vector3.one * 1.3f, Quaternion.identity);
        r.Glow(SolidShape.Dome, CityLooks.PearlLit, new Vector3(out_ - 0.8f, up, middle + 1.6f), Vector3.one * 1.3f, Quaternion.identity);
    }

    public static void Drum(Grown g, Vector3 foot, float size)
    {
        g.Handled(HandWords.Drum, () =>
        {
            foreach (float s in new[] { -1f, 1f })
            {
                GiantGrowth.Pole(g, foot + new Vector3(s * size * 0.75f, 0f, 0.12f), foot + new Vector3(s * size * 0.62f, size * 1.55f, 0f), 0.05f * size + 0.02f, 3 + (int)s);
                GiantGrowth.Pad(g, foot + new Vector3(s * size * 0.75f, 0f, 0.12f), 0.2f * size, 4);
            }
            GiantGrowth.Pole(g, foot + new Vector3(-size * 0.8f, size * 1.42f, 0f), foot + new Vector3(size * 0.8f, size * 1.42f, 0f), 0.05f * size, 2);
            var at = foot + Vector3.up * size * 0.78f;
            for (int k = 0; k < 4; k++)
            {
                float a = Round * (k + 0.5f) / 4f;
                CapGrowth.Rope(g, at + new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * size * 0.45f, foot + new Vector3(Mathf.Sign(Mathf.Cos(a)) * size * 0.68f, size * (Mathf.Sin(a) > 0f ? 1.4f : 0.2f), 0f), 0f, 0.03f, 1);
            }
            g.Sheet(20, 4, (i, j) =>
            {
                float a = Round * i / 20f, v = j / 4f;
                return at + new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * (size * 0.45f * (1f + 0.12f * Mathf.Sin(Mathf.PI * v))) + Vector3.forward * (size * 0.34f * (v - 0.5f));
            }, (i, j) => j is 0 or 3 ? CityLooks.Dulse : i % 5 == 0 ? CityLooks.Rope : CityLooks.OldScale, true, true);
            foreach (float s in new[] { -1f, 1f })
                g.Sheet(20, 2, (i, j) => at + new Vector3(Mathf.Cos(Round * i / 20f), Mathf.Sin(Round * i / 20f), 0f) * (size * 0.45f * (1f - j / 2f)) + Vector3.forward * (s * size * 0.17f), (_, j) => j == 0 ? GiantGrowth.Pearl : CityLooks.HidePale, true, s > 0f);
        });
    }
}
