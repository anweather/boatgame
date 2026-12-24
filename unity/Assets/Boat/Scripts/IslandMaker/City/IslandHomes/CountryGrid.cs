using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The people of the white grid on islands that have no grid (HomesHand). When a family leaves the salt city it is given one cord, a cell long, cut from the cord the city was laid out with; everything they make here is measured with it. So a farmstead is one square of a town of a thousand: a white cell house (one square room under a flat roof one sleeps on, a stair up its flank, one tall windcatcher), set square to the sea and to every other house, and all round it the pegs and cords of the houses that are not built yet. The empty cell beside them is swept every morning. Their trades are by the cord too, and on the cord by the door there is a knot for each of them, as high as they stood that year. On the brow of an inland farm's hill stands the first corner of the great store. What is raised is wrapped from the salt quarter's kit (SaltParts, SaltThings, SaltQuarterKit's vault), restuffed for the island (Turned).
public sealed class CountryGrid : CountryHand
{
    public const string Cell = "country cell house", Vault = "country salt vault";
    public static readonly string[] Kinds = { Cell, Vault };
    const float Side = 7f, Flank = 1.05f, Thick = 0.4f, Roof = SaltQuarterKit.Roof, Ceiling = SaltQuarterKit.Ceiling, DoorAt = 4.5f, Shaft = 1.9f;
    const string Block = SaltParts.Block, Pillar = SaltParts.Pillar, Old = SaltParts.Old, Rose = SaltParts.Rose, Palm = SaltParts.Palm, Grey = SaltParts.GreyPalm, Pink = SaltParts.Pink, Deep = SaltParts.Deep, Bush = SaltParts.Bush, Frond = SaltParts.Frond, Blue = SaltParts.Blue, Rope = CityLooks.Rope, Linen = CityLooks.Linen;

    public override string People => "grid";
    public override string Keeps => "Flamingo";
    public override string Country => "the people of the white grid";
    public override bool Squared => true;
    public override (string name, string shown)[] Goods { get; } = new[] { ("salt stamped by the cell", "salt"), ("mats one cord square", "cloth"), ("blue tiles", "glass"), ("knotted cord", "dates") };
    static readonly string[] makers = { "salt presser", "mat weaver", "tile maker", "cord maker" };
    public override string[] Finds { get; } = new[] { "a peg with a house's number on it, a long way out in the grass", "a white tile with a child's foot in it", "the end of the first cord, buried in a jar" };
    public override PersonDress Dress => PersonDress.Robe;
    public override string[] Cloths { get; } = { CityLooks.Linen, SaltParts.Pink, SaltParts.Bush, CityLooks.Linen, SaltParts.Deep, SaltParts.Rose };
    public override PlaceGlow[] Glows { get; } = { new(CityLooks.LampFlame, 0.6f, 1.5f), new(CityLooks.Glow, 0.16f, 0.4f, ball: 0f), new(CityLooks.OilPane, 0.16f, 0.3f, ball: 0f, body: 0.4f), new(CityLooks.Ember, 0.15f), new(CityLooks.HomeFlameHigh, 0.94f, 0.5f, burns: true) };
    public override PlaceKit Kit { get; } = Kept(Kinds, Make);
    protected override string[] Planks { get; } = { CityLooks.OldPlank, CityLooks.WornPlank, CityLooks.OldLog };
    protected override string Beast => "a flamingo";
    protected override string Edging => "a white kerb";
    protected override int Herd => 4;
    protected override float BoatReach => 2.2f;
    protected override bool BoatNearWays => false;

    static readonly Dictionary<string, (string work, string own)> trades = new()
    {
        ["salt presser"] = ("scales", "weights"),
        ["mat weaver"] = ("loom", "feathers"),
        ["tile maker"] = ("tiles", "weights"),
        ["cord maker"] = ("ropes", "scales"),
        ["peg cutter"] = ("carvings", "ropes"),
        ["pan keeper"] = ("pan map", "brine clock"),
        ["water steward"] = ("yokes", "brine clock"),
        ["lamp maker"] = ("panes", "crystals"),
        ["baker"] = ("loaves", "tiles"),
        ["shrimper"] = ("shrimp", "nets"),
        ["teacher"] = ("pan map", "drums"),
        ["old measurer"] = ("rakes", "drums"),
    };

    static string TradeOf(string name)
    {
        foreach (var trade in trades.Keys)
            if (name.Contains($" {trade}")) return trade;
        return "old measurer";
    }

    static bool Green(string biome) => !(biome is "salt" or "glass" or "thorn" or "dryreef" or "ice" or "whalefall");

    protected override void Restuffed(KitRecipe r, string biome) => Turned(r, biome);

    static void Turned(KitRecipe r, string biome)
    {
        if (!Green(biome)) return;
        CountryLooks.Turned(r, look => look switch
        {
            SaltParts.Palm => CityLooks.OldPlank,
            SaltParts.GreyPalm => CityLooks.WornPlank,
            SaltParts.Frond => CityLooks.HomeStraw,
            _ => look,
        });
    }

    static KitRecipe Make(SettlementBuilding h, Func<Vector2, float> below)
    {
        KitRecipe r;
        if (h.kit == Vault)
        {
            var home = new SettlementHousehold($"raker {(h.household.name.Contains("boat") ? 1 : h.household.name.Contains("store") ? 3 : 0)}", h.household.name, h.household.lived, CottageTrade.Fisher, Standing.Low, h.household.people);
            r = SaltQuarterKit.Make(new SettlementBuilding(h.at, h.front, h.wide, h.deep, h.floor, h.eaves, h.rise, Block, SaltParts.Sand, false, false, h.seed, home, h.walling, SaltQuarterKit.Vault)).Shifted(Vector3.zero, h.kit, h.wide, h.deep);
        }
        else r = House(h);
        r.block.Clear();
        r.Block(SolidShape.Box, Block, V(0f, 0f, h.kit == Vault ? 1.4f : 0f), V(h.kit == Vault ? h.wide : Side, h.kit == Vault ? 3f : Roof + 0.6f, h.deep));
        if (h.kit == Cell) r.Block(SolidShape.Box, Block, V(Thick, Roof, h.deep - Thick - Shaft), V(Thick + Shaft, h.rise, h.deep - Thick));
        if (h.household.lived) BoneSkin.Smoke(r, h.kit == Vault ? V(h.wide * 0.5f, 5f, h.deep * 0.8f) : V(Side - 0.9f, Roof + 1.4f, Side - 0.9f), 0.6f);
        Turned(r, h.wall.Substring(8));
        return r;
    }

    static KitRecipe House(SettlementBuilding h)
    {
        int seed = h.seed;
        var r = new KitRecipe(SaltParts.Id, h.kit, BuildingRole.House, false, h.wide, h.deep, seed) { floor = 0f };
        float w = Side, d = h.deep, t = Thick, low = -0.6f, top = Roof + 0.72f, arrive = d - 1.35f;
        SaltWalling Form(int more) => new() { seed = seed + more, thick = t, crust = 0.12f, proud = 0.03f };
        var front = Form(0);
        front.With(new SaltParts.Hole(DoorAt, 0f, 1.04f, 2.45f, 1.9f), new SaltParts.Hole(1.75f, 1.05f, 1.15f, 1.25f, 0.75f, SaltParts.HoleKind.Pane));
        SaltParts.Wall(r, V(0f, 0f, 0f), V(w, 0f, 0f), low, top, Vector3.back, front);
        var left = Form(1).With(new SaltParts.Hole(d * 0.34f, 1.15f, 0.7f, 1.1f, 0.65f, SaltParts.HoleKind.Pane));
        SaltParts.Wall(r, V(0f, 0f, 0f), V(0f, 0f, d), low, top, Vector3.left, left);
        var back = Form(2).With(new SaltParts.Hole(w * 0.6f, 1.2f, 0.7f, 1.05f, 0.6f, SaltParts.HoleKind.Pane));
        SaltParts.Wall(r, V(0f, 0f, d), V(w, 0f, d), low, top, Vector3.forward, back);
        SaltParts.Wall(r, V(w, 0f, 0f), V(w, 0f, arrive), low, top, Vector3.right, Form(3));
        SaltParts.Wall(r, V(w, 0f, arrive), V(w, 0f, d), low, Roof + 0.01f, Vector3.right, Form(4));
        SaltQuarterKit.Slab(r, 0.05f, 0.05f, w - 0.05f, d - 0.05f, low, 0f, SaltParts.Sand);
        SaltQuarterKit.Paved(r, t, t, w - t, d - t, 0f, seed, SaltParts.Sand, Old, 1f);
        float half = Shaft * 0.5f, tx = t + half, tz = d - t - half, inside = half - 0.26f;
        SaltQuarterKit.Slab(r, t - 0.05f, t - 0.05f, w - t + 0.05f, d - t + 0.05f, Ceiling, Roof, Block, (tx - inside, tz - inside, tx + inside, tz + inside));
        SaltQuarterKit.Joists(r, t, w - t, t, tz - inside - 0.05f, Ceiling, true, seed);
        SaltParts.WindTower(r, tx, tz, Shaft, Roof, h.rise, seed);
        SaltParts.Stairs(r, V(w + Flank * 0.5f, 0f, 0.7f), Vector3.forward, Flank, Roof, arrive - 0.7f, Block, true, 0.6f);
        r.Box(Block, V(w, low, arrive), V(w + Flank, Roof, d));
        r.Begin(KitPart.Stair, Old);
        r.Box(Old, V(DoorAt - 0.85f, low, -0.5f), V(DoorAt + 0.85f, -0.02f, 0.02f));
        r.Begin(KitPart.Beam, Grey);
        for (float x = 0.8f; x < w - 0.5f; x += 1.35f) SaltParts.Bar(r, Grey, V(x, Roof - 0.16f, 0.3f), V(x, Roof - 0.2f, -0.4f), 0.11f);
        SaltQuarterKit.Leaf(r, DoorAt, 1.04f, 1.9f, t);
        r.Door(DoorAt, 1.04f, 2.05f, 0f, 0f);
        r.Threshold(V(DoorAt - 0.36f, 0f, 0f), V(DoorAt + 0.36f, 2.1f, t + 0.7f), 0f);
        SaltParts.BlueTile(r, V(DoorAt + 0.95f, 1.5f, -0.05f), Vector3.back, 0.34f);
        Sleeping(r, seed, w, d);
        Within(r, h, w, d, t);
        r.Room(V(DoorAt - 0.35f, 0f, t + 0.7f), V(DoorAt + 0.35f, 2f, t + 1.6f));
        var room = new KitStorey { lo = V(t, 0f, t), hi = V(w - t, Ceiling, d - t), faces = true };
        room.doors.Add(V(DoorAt, 1.1f, t));
        room.Open((V(1.75f, 1.6f, t), 1f));
        room.Open((V(t, 1.7f, d * 0.34f), 0.8f));
        room.Open((V(w * 0.6f, 1.7f, d - t), 0.8f));
        room.lamp = V(3.4f, 2.2f, 3.3f);
        room.small.Add((V(3.4f, 2.05f, 3.3f), 0.32f, CityLooks.LampFlame));
        room.small.Add((V(t + 1.2f, 1.25f, d - t - 1f), 0.26f, CityLooks.LampFlame));
        r.storeys.Add(room);
        return r;
    }

    static void Sleeping(KitRecipe r, int seed, float w, float d)
    {
        SaltThings.Put(r, "bed under the sky", 2.6f, Roof, 0.55f, 0f, SaltThings.StringBed(seed % 2 == 0 ? Pink : Deep));
        foreach (float x in new[] { 1.2f, 4.6f })
            foreach (float z in new[] { 0.62f, 2.7f }) SaltParts.Bar(r, Palm, V(x, Roof, z), V(x, Roof + (z < 1f ? 1.95f : 2.3f), z), 0.07f);
        SaltParts.Awning(r, V(1f, Roof + 2.32f, 2.85f), V(4.8f, Roof + 2.32f, 2.85f), V(4.8f, Roof + 1.92f, 0.4f), V(1f, Roof + 1.92f, 0.4f), seed % 3 == 0 ? Deep : Pink, 0.2f, seed, Linen);
        SaltParts.Jar(r, V(5.6f, Roof, 0.85f), 0.44f, 0.6f, Rose, 10, Blue, true);
    }

    static void Within(KitRecipe r, SettlementBuilding h, float w, float d, float t)
    {
        int seed = h.seed, people = Mathf.Max(1, h.household.people);
        string home = h.household.name, trade = TradeOf(home);
        var (work, own) = trades[trade];
        var room = new SaltRoom(r, home, t + 0.02f, t + 0.02f, w - t - 0.02f, d - t - 0.02f, 0f, new Vector2(DoorAt, t + 0.2f)).Keep(DoorAt - 0.62f, t, DoorAt + 0.62f, t + 1.15f);
        SaltThings.Put(r, "mat", 3.13f, 0.03f, 2.4f, 0f, SaltThings.Rug(seed % 2 == 0 ? Rose : Linen, Deep, 2.4f, 1.7f));
        room.Against(1, "bed under the tower", 1.98f, 1.42f, Bed(seed % 2 == 0 ? Deep : Pink, Mathf.Min(people, 2)), 0f);
        room.Against(3, "jar oven", 1.26f, 1.16f, SaltThings.Oven(seed), 1f);
        room.Middle("half done", 1.7f, 0.95f, HalfDone(trade, seed), 0.44f, 0.46f);
        room.Against(2, work, 1.7f, 0.6f, SaltThings.Trade(work, seed), 0.28f);
        room.Against(3, "water jar", 0.6f, 0.58f, SaltThings.WaterJar(seed), 0.55f);
        if (people > 2) room.Against(1, people > 3 ? "cradle" : "chest", 1.1f, 0.62f, people > 3 ? SaltThings.Cradle() : SaltThings.Chest(Grey, Pink), 0.62f);
        room.Against(3, "crocks", 0.52f, 0.54f, SaltThings.Crocks(1, seed), 0.35f);
        SaltThings.Put(r, "shelf", 5.55f, 1.35f, d - t, 180f, SaltThings.Shelf(seed, Rose, Pillar, Blue, SaltParts.Glass));
        SaltThings.Put(r, "clothes", t, 1.9f, d * 0.6f, 90f, SaltThings.Clothes(seed, Linen, Pink, Bush));
        SaltThings.Put(r, own + " on the wall", w - t, 0f, 0f, -90f, _ => { });
        SaltThings.Put(r, "the family's cord", 3.45f, 0f, t, 0f, Cord(people, seed));
        r.Within = true;
        void Dado(Vector3 lo, Vector3 hi, Vector3 lift)
        {
            r.Box(Rose, lo, V(hi.x, 0.82f, hi.z));
            r.Box(Deep, V(lo.x, 0.82f, lo.z) - lift, V(hi.x, 0.88f, hi.z) + lift);
        }
        Dado(V(t, 0f, t), V(t + 0.014f, 0f, d - t), Vector3.zero);
        Dado(V(w - t - 0.014f, 0f, t), V(w - t, 0f, d - t), Vector3.zero);
        Dado(V(t, 0f, d - t - 0.014f), V(w - t, 0f, d - t), Vector3.zero);
        Dado(V(t, 0f, t), V(DoorAt - 0.56f, 0f, t + 0.014f), Vector3.zero);
        r.Within = false;
        SaltThings.Put(r, "hanging lantern", 3.4f, Ceiling - 0.1f, 3.3f, 0f, k =>
        {
            SaltParts.Bar(k, Rope, V(0f, -0.6f, 0f), Vector3.zero, 0.02f);
            SaltParts.Lantern(k, V(0f, -0.86f, 0f), 0.3f, false);
        });
    }

    static Action<KitRecipe> Bed(string cover, int sleeps) => k =>
    {
        k.Begin(KitPart.Plank, Block);
        k.Box(Block, V(-0.99f, 0f, 0f), V(0.99f, 0.36f, 1.4f));
        for (int i = 0; i < 6; i++) SaltParts.BlueTile(k, V(-0.8f + 0.32f * i, 0.18f, 1.41f), Vector3.forward, 0.2f);
        k.Box(Linen, V(-0.96f, 0.36f, 0.03f), V(0.96f, 0.52f, 1.36f));
        k.Box(cover, V(-0.34f, 0.51f, 0.01f), V(0.99f, 0.575f, 1.42f));
        k.Box(Linen, V(-0.46f, 0.52f, 0.01f), V(-0.3f, 0.59f, 1.42f));
        for (int i = 0; i < 3; i++) k.Box(cover == Deep ? Pink : Deep, V(0.02f + 0.3f * i, 0.572f, 0f), V(0.12f + 0.3f * i, 0.582f, 1.425f));
        foreach (float z in new[] { 0.38f, 1.02f }) k.Add(SolidShape.Smooth, z < 0.5f ? Pink : Linen, V(-0.7f, 0.6f, z), V(0.38f, 0.17f, 0.54f), Quaternion.Euler(0f, 0f, 12f));
        k.Add(SolidShape.Smooth, Bush, V(0.74f, 0.62f, 0.7f), V(0.4f, 0.1f, 0.9f), Quaternion.identity);
        SaltParts.Lantern(k, V(-0.8f, 1.35f, 0.16f), 0.24f, true);
        k.Rest(V(0f, 0.58f, 0.7f), 90f, true, sleeps);
    };

    static Action<KitRecipe> Cord(int people, int seed) => k =>
    {
        k.Begin(KitPart.Beam, Rope);
        SaltParts.Bar(k, Rope, V(0f, 0.05f, 0.05f), V(0f, 2.3f, 0.05f), 0.035f);
        k.Add(SolidShape.Round, Pillar, V(0f, 2.33f, 0.05f), Vector3.one * 0.11f, Quaternion.identity);
        for (int i = 0; i < people + 3; i++)
        {
            float y = i < 2 ? 1.62f + 0.13f * i : 0.62f + 0.16f * (i - 2) + 0.08f * U(seed, i, 11401);
            k.Add(SolidShape.Round, i % 3 == 0 ? Deep : i % 3 == 1 ? Blue : Pink, V(0f, y, 0.05f), Vector3.one * 0.1f, Quaternion.identity);
            SaltParts.Slat(k, i % 3 == 0 ? Deep : i % 3 == 1 ? Blue : Pink, V(0f, y, 0.07f), V(0.13f, y - 0.05f, 0.05f), 0.05f, 0.015f, Vector3.forward);
        }
    };

    static Action<KitRecipe> HalfDone(string trade, int seed) => k =>
    {
        k.Begin(KitPart.Plank, Palm);
        k.Box(Palm, V(-0.8f, 0.34f, 0.05f), V(0.8f, 0.4f, 0.88f));
        foreach (float x in new[] { -0.62f, 0.62f }) k.Box(Block, V(x - 0.12f, 0f, 0.16f), V(x + 0.12f, 0.34f, 0.76f));
        const float y = 0.4f;
        switch (trade)
        {
            case "salt presser" or "pan keeper" or "shrimper":
                for (int i = 0; i < 5; i++)
                {
                    float x = -0.62f + 0.24f * (i % 3), z = 0.24f + 0.26f * (i / 3);
                    k.Box(Pillar, V(x - 0.1f, y, z - 0.1f), V(x + 0.1f, y + 0.09f, z + 0.1f));
                    k.Box(Deep, V(x - 0.05f, y + 0.09f, z - 0.012f), V(x + 0.05f, y + 0.096f, z + 0.012f));
                    k.Box(Deep, V(x - 0.012f, y + 0.09f, z - 0.05f), V(x + 0.012f, y + 0.096f, z + 0.05f));
                }
                foreach (var (x0, z0, x1, z1) in new[] { (0.14f, 0.2f, 0.42f, 0.23f), (0.14f, 0.45f, 0.42f, 0.48f), (0.14f, 0.23f, 0.17f, 0.45f), (0.39f, 0.23f, 0.42f, 0.45f) }) k.Box(Grey, V(x0, y, z0), V(x1, y + 0.13f, z1));
                k.Add(SolidShape.Dome, Pillar, V(0.28f, y + 0.07f, 0.34f), V(0.2f, 0.12f, 0.2f), Quaternion.identity);
                SaltParts.Heap(k, V(0.5f, y, 0.66f), 0.2f, 0.17f, Pillar, seed, true, 9);
                SaltParts.Slat(k, Grey, V(-0.1f, y + 0.03f, 0.74f), V(0.2f, y + 0.05f, 0.7f), 0.07f, 0.02f, Vector3.up);
                break;
            case "mat weaver" or "teacher":
                k.Box(Linen, V(-0.72f, y, 0.12f), V(0.3f, y + 0.015f, 0.82f));
                for (int i = 0; i < 5; i++) k.Box(i % 2 == 0 ? Pink : Deep, V(-0.66f + 0.19f * i, y + 0.012f, 0.12f), V(-0.58f + 0.19f * i, y + 0.022f, 0.82f));
                for (int i = 0; i < 9; i++) SaltParts.Slat(k, i % 3 == 0 ? Pink : Frond, V(0.28f, y + 0.015f, 0.16f + 0.077f * i), V(0.62f + 0.12f * U(seed, i, 11403), y + 0.02f, 0.14f + 0.083f * i), 0.03f, 0.01f, Vector3.up);
                k.Add(SolidShape.Round, Deep, V(0.68f, y + 0.06f, 0.7f), Vector3.one * 0.13f, Quaternion.identity);
                break;
            case "tile maker" or "lamp maker":
                for (int i = 0; i < 9; i++)
                {
                    float x = -0.6f + 0.25f * (i % 3), z = 0.2f + 0.25f * (i / 3);
                    if (i == 8) continue;
                    k.Box(Pillar, V(x - 0.11f, y, z - 0.11f), V(x + 0.11f, y + 0.035f, z + 0.11f));
                    if (i < 5) k.Add(SolidShape.Box, Blue, V(x, y + 0.037f, z), V(0.13f, 0.01f, 0.13f), Quaternion.Euler(0f, 45f, 0f));
                    if (i < 4) k.Box(Blue, V(x - 0.1f, y + 0.034f, z + 0.075f), V(x + 0.1f, y + 0.042f, z + 0.1f));
                }
                SaltParts.Jar(k, V(0.42f, y, 0.3f), 0.18f, 0.16f, Rose);
                k.Add(SolidShape.Smooth, Blue, V(0.42f, y + 0.155f, 0.3f), V(0.13f, 0.02f, 0.13f), Quaternion.identity);
                SaltParts.Bar(k, Palm, V(0.42f, y + 0.12f, 0.3f), V(0.6f, y + 0.36f, 0.4f), 0.02f);
                k.Box(Blue, V(0.5f, y, 0.62f), V(0.66f, y + 0.004f, 0.7f));
                break;
            case "baker":
                for (int i = 0; i < 6; i++) k.Add(SolidShape.Dome, CityLooks.OchreBoard, V(-0.6f + 0.25f * (i % 3), y + 0.05f, 0.28f + 0.3f * (i / 3)), V(0.22f, 0.11f, 0.22f), Quaternion.identity);
                k.Add(SolidShape.Smooth, Pillar, V(0.4f, y + 0.07f, 0.45f), V(0.4f, 0.14f, 0.36f), Quaternion.identity);
                k.Box(Linen, V(0.16f, y, 0.2f), V(0.66f, y + 0.006f, 0.72f));
                break;
            default:
                for (int c = 0; c < 4; c++) k.Add(SolidShape.Smooth, c % 2 == 0 ? Rope : Frond, V(-0.45f, y + 0.04f + 0.07f * c, 0.46f), V(0.5f - 0.05f * c, 0.09f, 0.5f - 0.05f * c), Quaternion.identity);
                SaltParts.Bar(k, Rope, V(-0.25f, y + 0.03f, 0.3f), V(0.74f, y + 0.03f, 0.24f), 0.035f);
                for (int i = 0; i < 5; i++) k.Add(SolidShape.Round, i < 3 ? Deep : Rope, V(-0.1f + 0.19f * i, y + 0.04f, 0.29f - 0.012f * i), Vector3.one * 0.075f, Quaternion.identity);
                k.Box(Grey, V(-0.1f, y, 0.5f), V(0.66f, y + 0.02f, 0.56f));
                for (int i = 0; i < 6; i++) k.Box(Deep, V(-0.08f + 0.14f * i, y + 0.02f, 0.5f), V(-0.065f + 0.14f * i, y + 0.024f, 0.56f));
                k.Add(SolidShape.Smooth, Deep, V(0.55f, y + 0.05f, 0.74f), V(0.17f, 0.1f, 0.17f), Quaternion.identity);
                break;
        }
    };

    public override List<HomesLot> Lots(HomesKind kind, int homes, int seed)
    {
        var lots = new List<HomesLot>();
        HomesLot House(string trade, int k, float high)
        {
            var l = new HomesLot { kit = Cell, form = high > 9f ? "tall cell house" : "cell house", trade = trade, wide = Side + Flank, deep = Side, high = high };
            HomesHands.Household(l, seed, k);
            return l;
        }
        HomesLot Barrel(string trade, HomesPart part) => new() { kit = Vault, form = trade == HomesLot.BoatHouse ? HomesLot.BoatHouse : "salt vault", trade = trade, part = part, wide = 4.7f, deep = 8.9f, high = 1f };
        string first = makers[Good(seed, makers.Length)];
        var order = trades.Keys.Take(11).Where(t => t != first).OrderBy(t => U(seed, t.Length * 13 + t[1], 11405)).ToList();
        if (kind == HomesKind.Farmstead)
        {
            var main = House(first, 0, 9.6f);
            main.grown = 2;
            main.children = Mathf.Max(1, main.children);
            main.old = U(seed, 4, 11407) < 0.5f ? 1 : 0;
            lots.Add(main);
            lots.Add(Barrel("salt store", HomesPart.Barn));
            lots.Add(Barrel(HomesLot.BoatHouse, HomesPart.Work));
            return lots;
        }
        for (int k = 0; k < homes; k++) lots.Add(House(k == 0 ? first : k == 2 ? "old measurer" : order[k % order.Count], k, k == 0 ? 10.4f : 6.9f + 2.2f * U(seed, k, 11409)));
        lots.Insert(Mathf.Min(3, lots.Count), Barrel("salt store", HomesPart.Barn));
        if (kind == HomesKind.Village) lots.Add(Barrel(HomesLot.BoatHouse, HomesPart.Work));
        return lots;
    }

    public override SettlementBuilding Building(HomesHouse h, int seed, string biome) => new(h.at, h.front, h.lot.wide, h.lot.deep, h.floor, h.lot.kit == Vault ? 1f : Roof, h.lot.kit == Vault ? 3.4f : h.lot.high, $"country {biome}", SaltParts.Sand, false, false, seed, new SettlementHousehold(h.lot.form, h.lot.called, h.lot.part == HomesPart.Home, CottageTrade.Fisher, h.lot.standing, h.lot.People), VillageWalling.Limewash, h.lot.kit);

    public override float DoorOff(HomesHouse h) => h.lot.kit == Cell ? DoorAt - h.lot.wide * 0.5f : SaltQuarterKit.VaultDoor(h.seed, h.lot.wide) - h.lot.wide * 0.5f;

    static void Peg(KitRecipe r, Vector3 at, float high = 0.62f)
    {
        r.Begin(KitPart.Post, Palm);
        SaltParts.Bar(r, Palm, at + V(0f, -0.35f, 0f), at + V(0.02f, high, 0f), 0.085f);
        SaltParts.Bar(r, Deep, at + V(0.015f, high - 0.16f, 0f), at + V(0.02f, high - 0.04f, 0f), 0.1f);
    }

    protected override void Well(KitRecipe r, int seed)
    {
        r.Begin(KitPart.Tub, Block);
        foreach (var (x0, z0, x1, z1) in new[] { (-1.05f, -1.05f, 1.05f, -0.75f), (-1.05f, 0.75f, 1.05f, 1.05f), (-1.05f, -0.75f, -0.75f, 0.75f), (0.75f, -0.75f, 1.05f, 0.75f) })
        {
            r.Box(Block, V(x0, -0.5f, z0), V(x1, 0.6f, z1));
            r.Box(Blue, V(x0 - 0.02f, 0.5f, z0 - 0.02f), V(x1 + 0.02f, 0.68f, z1 + 0.02f));
        }
        r.Box(CityLooks.FreshWater, V(-0.75f, -0.4f, -0.75f), V(0.75f, 0.32f, 0.75f));
        foreach (float x in new[] { -0.9f, 0.9f })
            foreach (float z in new[] { -0.9f, 0.9f }) r.Box(Pillar, V(x - 0.13f, 0.6f, z - 0.13f), V(x + 0.13f, 2.5f, z + 0.13f));
        SaltParts.Domed(r, V(0f, 2.5f, 0f), 1.45f, 1.05f, Block, Pillar, 12);
        r.Box(Pillar, V(-1.08f, 2.42f, -1.08f), V(1.08f, 2.58f, 1.08f));
        SaltParts.Bar(r, Rope, V(0f, 2.45f, 0f), V(0f, 1.2f, 0f), 0.025f);
        SaltParts.Jar(r, V(0f, 0.78f, 0f), 0.32f, 0.4f, Rose, 10, Blue);
        SaltParts.Jar(r, V(1.35f, 0f, 0.3f), 0.42f, 0.56f, Rose, 10, Blue, true);
    }

    protected override void Lamp(KitRecipe r, int seed, float high)
    {
        r.Begin(KitPart.Post, Pillar);
        r.Box(Old, V(-0.5f, -0.5f, -0.5f), V(0.5f, 0.3f, 0.5f));
        r.Add(SolidShape.Pyramid, Pillar, V(0f, high * 0.5f - 0.2f, 0f), V(0.72f, high + 0.4f, 0.72f), Quaternion.identity);
        r.Box(Pillar, V(-0.3f, high - 1.15f, -0.3f), V(0.3f, high - 1f, 0.3f));
        foreach (float x in new[] { -0.24f, 0.24f })
            foreach (float z in new[] { -0.24f, 0.24f }) r.Box(Grey, V(x - 0.025f, high - 1f, z - 0.025f), V(x + 0.025f, high - 0.3f, z + 0.025f));
        r.Add(SolidShape.Pyramid, Pillar, V(0f, high - 0.12f, 0f), V(0.72f, 0.36f, 0.72f), Quaternion.identity);
        r.Glow(SolidShape.Round, CityLooks.LampFlame, V(0f, high - 0.65f, 0f), V(0.36f, 0.5f, 0.36f), Quaternion.identity);
    }

    protected override void Boat(KitRecipe r, int seed) => SaltQuarterWorks.BargeOf(r, seed % 3 == 0 ? 8.2f : 6f, seed % 6 == 0, seed);

    protected override void Fire(KitRecipe r, int seed)
    {
        r.Begin(KitPart.Tub, Block);
        foreach (var (x0, z0, x1, z1) in new[] { (-0.8f, -0.8f, 0.8f, -0.5f), (-0.8f, 0.5f, 0.8f, 0.8f), (-0.8f, -0.5f, -0.5f, 0.5f), (0.5f, -0.5f, 0.8f, 0.5f) }) r.Box(Old, V(x0, -0.4f, z0), V(x1, 0.34f, z1));
        BoneHomes.Flame(r, V(0f, 0.1f, 0f), 0.56f, seed);
        foreach (float s in new[] { -1f, 1f }) SaltParts.Bar(r, Grey, V(s * 0.65f, 0.3f, 0f), V(0f, 1.75f, 0f), 0.05f);
        SaltParts.Bar(r, CityLooks.Tarred, V(0f, 1.7f, 0f), V(0f, 1f, 0f), 0.025f);
        r.Add(SolidShape.Round, CityLooks.Soot, V(0f, 0.86f, 0f), V(0.48f, 0.34f, 0.48f), Quaternion.identity);
        BoneSkin.Smoke(r, V(0f, 1.5f, 0f), 0.8f);
    }

    protected override void Bench(KitRecipe r, int seed)
    {
        r.Begin(KitPart.Plank, Block);
        foreach (float x in new[] { -0.6f, 0.6f }) r.Box(Block, V(x - 0.16f, -0.3f, -0.2f), V(x + 0.16f, 0.38f, 0.2f));
        r.Box(Palm, V(-0.85f, 0.38f, -0.24f), V(0.85f, 0.45f, 0.24f));
        r.Add(SolidShape.Smooth, seed % 2 == 0 ? Pink : Deep, V(-0.35f, 0.5f, 0f), V(0.55f, 0.12f, 0.42f), Quaternion.identity);
    }

    protected override void Stall(KitRecipe r, int seed, string goods) => SaltQuarterWorks.StallOf(r, goods, 6 * (seed % 20) + 1);

    protected override void Rack(KitRecipe r, int seed, float length)
    {
        r.Begin(KitPart.Beam, Grey);
        int n = Mathf.RoundToInt(length / 1.7f);
        for (int k = 0; k <= n; k++) SaltParts.Bar(r, Grey, V(0f, -0.3f, length * k / n), V(0f, 1.85f, length * k / n), 0.08f);
        foreach (float y in new[] { 1.1f, 1.78f }) SaltParts.Bar(r, Palm, V(0f, y, -0.15f), V(0f, y, length + 0.15f), 0.05f);
        for (float z = 0.25f; z < length - 0.1f; z += 0.24f)
        {
            int k = Mathf.RoundToInt(z / 0.24f);
            r.Add(SolidShape.Dome, k % 3 == 0 ? Rose : CityLooks.Stockfish, V(0f, 1.47f, z), V(0.07f, 0.56f, 0.17f), Quaternion.Euler(0f, 18f * KitNoise.Hash(seed, k, 11411), 0f));
            if (k % 2 == 0) r.Add(SolidShape.Dome, CityLooks.Stockfish, V(0f, 0.82f, z), V(0.06f, 0.48f, 0.15f), Quaternion.identity);
        }
    }

    protected override void Row(KitRecipe r, int seed, float wide, int crop)
    {
        r.Box(CityLooks.EarthFloor, V(-wide * 0.5f, -0.05f, -0.24f), V(wide * 0.5f, 0.1f, 0.24f));
        for (float a = -wide * 0.5f + 0.35f; a < wide * 0.5f - 0.1f; a += 0.56f) r.Add(crop == 1 ? SolidShape.Pyramid : SolidShape.Dome, crop == 2 ? CityLooks.Leafage : crop == 0 ? Bush : CityLooks.LeafLight, V(a, 0.22f, 0f), V(0.46f, 0.42f + 0.1f * U(seed, (int)(a * 9f), 11413), 0.44f), Quaternion.identity);
    }

    protected override void Edge(KitRecipe r, int seed, Vector3 to)
    {
        float turn = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg, along = new Vector2(to.x, to.z).magnitude;
        var by = Quaternion.Euler(0f, turn, 0f);
        for (int k = 0; k < 2; k++)
        {
            float z = along * (k + 0.5f) / 2f;
            r.Add(SolidShape.Box, (seed + k) % 4 == 1 ? Old : Block, by * V(0f, 0.1f + to.y * z / along, z), V(0.26f, 0.62f, along * 0.5f + 0.01f), by);
        }
        r.Add(SolidShape.Pyramid, Pillar, V(0f, 0.55f, 0f), V(0.3f, 0.34f, 0.3f), by);
    }

    protected override void Animal(KitRecipe r, int seed) => SaltQuarterWorks.FlamingoOf(r, seed % 97);

    protected override void Fuel(KitRecipe r, int seed)
    {
        if (seed % 2 == 0)
        {
            for (int k = 0; k < 9; k++) r.Box(k % 4 == 1 ? Old : Pillar, V(-0.6f + 0.4f * (k % 3), 0.28f * (k / 3), -0.2f), V(-0.24f + 0.4f * (k % 3), 0.26f + 0.28f * (k / 3), 0.2f));
            r.Box(Bush, V(-0.66f, 0.84f, -0.26f), V(0.6f, 0.88f, 0.26f));
        }
        else SaltParts.Heap(r, Vector3.zero, 0.7f, 0.6f, Pillar, seed);
    }

    protected override void Line(KitRecipe r, int seed)
    {
        foreach (float x in new[] { -1.4f, 1.4f }) SaltParts.Bar(r, Grey, V(x, -0.3f, 0f), V(x, 2.2f, 0f), 0.08f);
        SaltParts.Washing(r, V(-1.4f, 2.12f, 0f), V(1.4f, 2.12f, 0f), seed, Linen, Pink, Bush, Deep);
    }

    protected override void Find(KitRecipe r, int seed)
    {
        Peg(r, Vector3.zero, 0.9f);
        r.Box(Pillar, V(-0.16f, 0.5f, -0.07f), V(0.2f, 0.74f, -0.03f));
        for (int k = 0; k < 4; k++) r.Box(Deep, V(-0.12f + 0.075f * k, 0.55f, -0.08f), V(-0.09f + 0.075f * k, 0.69f, -0.068f));
    }

    protected override void ByTheHouse(HomesLaying l, HomesHouse h, float side, Func<Action<KitRecipe, int>, Action<KitRecipe, int>> own)
    {
        float w = h.lot.wide * 0.5f, d = h.lot.deep * 0.5f, turn = HomesLaying.Heading(h.front);
        l.Loose("jars", h.Spot(-side * (w + 0.6f), d * 0.5f), turn, 0.5f, own((r, s) =>
        {
            SaltParts.Jar(r, V(-0.2f, 0f, 0f), 0.46f, 0.66f, Rose, 10, Blue, true);
            SaltParts.Basket(r, V(0.32f, 0f, 0.1f), 0.44f, 0.3f, s % 2 == 0 ? Pillar : null, s);
        }), true, false, 12);
        if (h.lot.part == HomesPart.Home) Corded(l, h, side, own);
    }

    static void Corded(HomesLaying l, HomesHouse h, float side, Func<Action<KitRecipe, int>, Action<KitRecipe, int>> own)
    {
        float w = h.lot.wide * 0.5f, d = h.lot.deep * 0.5f, near = side * (w + 1.2f), far = side * (w + 1.2f + Side);
        var corners = new[] { h.Spot(near, d), h.Spot(far, d), h.Spot(far, -d), h.Spot(near, -d) };
        for (int k = 0; k < 4; k++)
        {
            Vector2 a = corners[k], b = corners[(k + 1) % 4];
            if (l.High(a) < 0.5f || l.laid.houses.Any(o => o.Outside(a) < 0.3f)) continue;
            l.Run("a cord", a, b, Side, (r, s, to) => own((q, _) =>
            {
                Peg(q, Vector3.zero);
                Peg(q, to);
                SaltParts.Bar(q, Linen, V(0f, 0.5f, 0f), to + V(0f, 0.5f, 0f), 0.035f);
                var rag = Vector3.Lerp(V(0f, 0.5f, 0f), to + V(0f, 0.5f, 0f), 0.5f);
                SaltParts.Slat(q, Deep, rag, rag + V(0.03f, -0.3f, 0f), 0.12f, 0.015f, Vector3.right);
            })(r, s));
        }
    }

    protected override (string name, float half, float high)? Gate => ("the numbered gate", 1.5f, 4.2f);

    protected override void GateMade(KitRecipe r, int seed, float half, float high)
    {
        r.Begin(KitPart.Wall, Block);
        foreach (int s in new[] { -1, 1 })
        {
            float x = s * (half + 0.45f);
            r.Box(Block, V(x - 0.45f, -0.6f, -0.45f), V(x + 0.45f, high - 0.5f, 0.45f));
            r.Box(Pillar, V(x - 0.52f, high - 0.5f, -0.52f), V(x + 0.52f, high - 0.32f, 0.52f));
            r.Add(SolidShape.Pyramid, Pillar, V(x, high, 0f), V(0.7f, 0.66f, 0.7f), Quaternion.identity);
            for (int k = 0; k < 3; k++) SaltParts.BlueTile(r, V(x, 1.2f + 0.5f * k, -0.47f), Vector3.back, 0.3f);
        }
        SaltParts.Bar(r, Palm, V(-half - 0.2f, high - 0.75f, 0f), V(half + 0.2f, high - 0.75f, 0f), 0.13f);
        for (int k = 0; k < 6; k++) SaltParts.Slat(r, k % 2 == 0 ? Pink : Linen, V(-half + 0.25f + k * (2f * half - 0.5f) / 5f, high - 0.8f, 0f), V(-half + 0.25f + k * (2f * half - 0.5f) / 5f, high - 1.25f, 0.06f), 0.3f, 0.02f, Vector3.forward);
    }

    protected override void Own(HomesLaying l, Func<Action<KitRecipe, int>, Action<KitRecipe, int>> own)
    {
        var laid = l.laid;
        bool farm = laid.home.kind == HomesKind.Farmstead;
        Vector2 sea = laid.seaward, along = new(-sea.y, sea.x);
        float turn = HomesLaying.Heading(sea);
        for (int k = 0; k < (farm ? 3 : 6); k++) l.Loose("a small pan", laid.landing - sea * (6.5f + 3.6f * (k / 2)) + along * ((k % 2 == 0 ? -1f : 1f) * 8.5f), turn, 1.75f, own((r, s) => Pan(r, s)), false, false, 40, 0.5f);
        l.Loose("pegs in a stack", laid.houses[0].Spot(-laid.houses[0].lot.wide * 0.5f - 1.4f, -2.6f), turn, 0.7f, own((r, s) =>
        {
            for (int k = 0; k < 12; k++) SaltParts.Bar(r, k % 3 == 0 ? Grey : Palm, V(-0.45f + 0.1f * (k % 5) + 0.05f * (k / 5), 0.06f + 0.09f * (k / 5), -0.55f), V(-0.45f + 0.1f * (k % 5) + 0.05f * (k / 5), 0.06f + 0.09f * (k / 5), 0.55f), 0.09f);
            r.Add(SolidShape.Smooth, Linen, V(0.42f, 0.12f, 0f), V(0.5f, 0.24f, 0.5f), Quaternion.identity);
        }), true, false, 30);
    }

    static void Pan(KitRecipe r, int seed)
    {
        const float s = 1.5f;
        r.Begin(KitPart.Tub, Old);
        foreach (var (x0, z0, x1, z1) in new[] { (-s, -s, s, -s + 0.22f), (-s, s - 0.22f, s, s), (-s, -s + 0.22f, -s + 0.22f, s - 0.22f), (s - 0.22f, -s + 0.22f, s, s - 0.22f) }) r.Box(Block, V(x0, -0.8f, z0), V(x1, 0.36f, z1));
        r.Box(SaltParts.Pans[1 + seed % 3], V(-s + 0.2f, -0.7f, -s + 0.2f), V(s - 0.2f, 0.27f, s - 0.2f));
        if (seed % 2 == 0) SaltParts.Heap(r, V(0.55f, 0.26f, 0.5f), 0.42f, 0.36f, Pillar, seed, true, 10);
        SaltParts.Bar(r, Grey, V(-s + 0.1f, 0.38f, -0.9f), V(-s + 0.3f, 0.38f, 1f), 0.05f);
    }

    static void Corner(KitRecipe r, int seed, float high, float arm)
    {
        var a = new SaltWalling { seed = seed, thick = 1.1f, batter = 0.05f, crust = 0f, stain = 0.5f, proud = 0.09f, capped = false };
        var b = new SaltWalling { seed = seed + 1, thick = 1.1f, batter = 0.05f, crust = 0f, stain = 0.5f, proud = 0.09f, capped = false };
        a.With(new SaltParts.Hole(arm * 0.6f, 0f, 1.5f, 3f, 1.8f));
        float half = arm * 0.5f;
        SaltParts.Wall(r, V(-half, 0f, -half), V(half, 0f, -half), -1.2f, high * 0.56f, Vector3.back, a);
        SaltParts.Wall(r, V(-half, 0f, -half), V(-half, 0f, half), -1.2f, high * 0.56f, Vector3.left, b);
        r.Begin(KitPart.Wall, Block);
        const int steps = 9;
        for (int k = 0; k < steps; k++)
        {
            float y0 = high * (0.56f + 0.44f * k / steps), y1 = high * (0.56f + 0.44f * (k + 1) / steps), run = arm * (1f - (k + 1f) / (steps + 1f));
            string look = k % 3 == 1 ? Old : k % 3 == 2 ? Pillar : Block;
            r.Box(look, V(-half, y0, -half), V(-half + run, y1, -half + 1.02f));
            r.Box(look, V(-half, y0, -half + 1.02f), V(-half + 1.02f, y1, -half + run));
        }
        for (int k = 0; k < 4; k++) r.Box(k % 2 == 0 ? Pillar : Old, V(0.9f + 0.62f * (k % 3), 0.5f * (k / 3) - 0.1f, 0.4f), V(1.46f + 0.62f * (k % 3), 0.5f * (k / 3) + 0.4f, 0.95f));
        SaltParts.Bar(r, Linen, V(-half + 0.5f, high, -half + 0.5f), V(half, 0.5f, half), 0.03f);
        Peg(r, V(half, 0f, half));
    }

    public override HomesOdd Brow { get; } = new() { name = "the first corner", told = "one white corner of the great store, as high as it will be when a thousand people need it; they lay a block a year and there are two walls of it already", high = 12.5f, reach = 4.2f, make = (r, seed) => Corner(r, seed, 12.5f, 6f) };

    public override IReadOnlyList<HomesOdd> Odd { get; } = new HomesOdd[]
    {
        new() { name = "the empty cell", told = "a square of white kerb with nothing in it, swept every morning, and a full water jar at its door: it is the next family's, whoever they are", place = HomesPlace.Heart, high = 2.2f, reach = 2.9f, make = (r, seed) =>
        {
            const float s = 2.4f;
            r.Begin(KitPart.Floor, SaltParts.Sand);
            r.Box(SaltParts.Sand, V(-s, -0.9f, -s), V(s, 0.36f, s));
            foreach (var (x0, z0, x1, z1) in new[] { (-s, -s, -0.55f, -s + 0.25f), (0.55f, -s, s, -s + 0.25f), (-s, s - 0.25f, s, s), (-s, -s + 0.25f, -s + 0.25f, s - 0.25f), (s - 0.25f, -s + 0.25f, s, s - 0.25f) }) r.Box(Block, V(x0, -0.9f, z0), V(x1, 0.52f, z1));
            foreach (float x in new[] { -0.68f, 0.68f }) r.Box(Pillar, V(x - 0.14f, 0f, -s - 0.02f), V(x + 0.14f, 2.1f, -s + 0.27f));
            r.Box(Palm, V(-0.95f, 2.1f, -s), V(0.95f, 2.24f, -s + 0.25f));
            SaltParts.BlueTile(r, V(0f, 1.9f, -s - 0.02f), Vector3.back, 0.34f);
            SaltParts.Jar(r, V(1.15f, 0f, -s - 0.35f), 0.46f, 0.66f, Rose, 10, Blue, true);
            for (int k = 0; k < 6; k++) SaltParts.Bar(r, Frond, V(1.7f + 0.03f * k, 0.68f, 1.98f), V(1.5f + 0.07f * k, 0.38f, 1.8f), 0.02f);
            SaltParts.Bar(r, Palm, V(1.75f, 0.62f, 1.98f), V(1.98f, 1.82f, 2.18f), 0.035f);
            SaltParts.Bar(r, Linen, V(-s + 0.1f, 0.56f, -s + 0.2f), V(s - 0.1f, 0.56f, s - 0.1f), 0.03f);
        } },
        new() { name = "the measuring stone", told = "a white stone exactly one cord high, and the cord itself in a niche in it: strangers are measured too, and told how many of them go to a house", place = HomesPlace.Shore, high = 4.4f, reach = 1.5f, make = (r, seed) =>
        {
            r.Begin(KitPart.Post, Pillar);
            r.Box(Old, V(-0.95f, -0.6f, -0.95f), V(0.95f, 0.3f, 0.95f));
            for (int k = 0; k < 7; k++) r.Box(k % 2 == 0 ? Block : Pillar, V(-0.6f, 0.3f + 0.58f * k, -0.6f), V(0.6f, 0.88f + 0.58f * k, 0.6f));
            r.Add(SolidShape.Pyramid, Pillar, V(0f, 4.6f, 0f), V(1.35f, 0.5f, 1.35f), Quaternion.identity);
            for (int k = 0; k < 12; k++) r.Box(k % 3 == 2 ? Deep : Blue, V(-0.62f, 0.55f + 0.31f * k, -0.63f), V(k % 3 == 2 ? 0.1f : -0.25f, 0.6f + 0.31f * k, -0.59f));
            SaltParts.Bar(r, Rope, V(0.32f, 4.2f, -0.66f), V(0.32f, 0.45f, -0.66f), 0.05f);
            for (int k = 0; k < 6; k++) r.Add(SolidShape.Round, Deep, V(0.32f, 0.7f + 0.62f * k, -0.67f), Vector3.one * 0.13f, Quaternion.identity);
        } },
    };
}
