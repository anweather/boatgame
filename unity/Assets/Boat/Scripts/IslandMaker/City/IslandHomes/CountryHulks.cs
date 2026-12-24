using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The people of the lashed ships who went ashore (HomesHand): net menders, tar boilers and wreck pickers on the islands round their city. Every house has a hull for a roof (HullHouse): a wreck sawn through, turned over and tarred, its bow to the weather, its sawn end closed with planks and a door, a knotted hawser hung over it (docs/design/cities/hulks/region.md); the room under it is laid as the bone country's low house is (BoneHouses). Between the houses nets on frames, casks, crates, tar pots, boats, washing on a signal line, and the one great piece of a ship each place has set up.
public sealed class CountryHulks : HomesHand
{
    public const string HullHouse = "country hull house", Half = "country half hull";
    public static readonly string[] Kinds = { HullHouse, Half };
    public const float Bow = 3f;

    const string Tar = RigShapes.Tar, OldTar = RigShapes.OldTar, Brown = RigShapes.Brown, Pale = RigShapes.Bleached, Weed = RigShapes.Weed, Red = RigShapes.Red, Plank = CityLooks.WornPlank, OldPlank = CityLooks.OldPlank, Rope = CityLooks.Rope;

    public override string People => "hulks";
    public override string Keeps => "Hen";
    public override string Country => "the people of the lashed ships";
    public override (string name, string shown)[] Goods { get; } = new[] { ("caulking tar", "casks"), ("old nails", "teeth"), ("patched sailcloth", "cloth"), ("dried cod", "fish"), ("mended blocks", "combs"), ("rope", "ropes") };
    public override string[] Finds { get; } = new[] { "a ship's name board, face down for a step", "a figurehead's hand nailed over a door, a ring on it", "a bottle walled in by the hearth stack, with a bearing in it" };
    public override PersonDress Dress => PersonDress.Light;
    public override string[] Cloths { get; } = { CityLooks.OldSail, CityLooks.TanSail, CityLooks.Cloth, CityLooks.Madder, CityLooks.OldSail, CityLooks.DarkHide };
    public override PlaceGlow[] Glows { get; } = { new(CityLooks.OiledLamp, 0.5f), new(CityLooks.GutPane, 0.13f, 0.35f, ball: 0f, body: 0.4f), new(CityLooks.OilFlame, 0.34f), new(CityLooks.Ember, 0.15f), new(CityLooks.Glow, 0f, 0f), new(CityLooks.HomeFlameHigh, 0.94f, 0.5f, burns: true) };
    public override PlaceKit Kit { get; } = Kept(Kinds, Make);

    static float U(int seed, int k, int salt) => HomesHands.U(seed, k, salt);

    static readonly Dictionary<string, BoneHome> trades = new()
    {
        ["tar boiler"] = H("casks", "ropes", "casks", CityLooks.OldSail, CityLooks.Madder, true),
        ["wreck picker"] = H("ribs", "adzes", "chest", CityLooks.TanSail, CityLooks.Woad),
        ["rope walker"] = H("ropes", "ropes", "beds", CityLooks.OldSail, CityLooks.Cloth),
        ["sail patcher"] = H("sail", "needles", "chest", CityLooks.TanSail, CityLooks.Madder, true),
        ["crab catcher"] = H("crab pots", "nets", "beds", CityLooks.Cloth, CityLooks.Woad),
        ["cod splitter"] = H("fish", "fish", "table", CityLooks.OldSail, CityLooks.TanSail),
        ["lamp trimmer"] = H("casks", "gut", "beds", CityLooks.TanSail, CityLooks.Madder, true),
        ["log keeper"] = H("chart", "chart", "chest", CityLooks.OldSail, CityLooks.Woad, true),
        ["boat patcher"] = H("boat", "adzes", "beds", CityLooks.Cloth, CityLooks.Madder),
        ["oar cutter"] = H("ribs", "paddles", "table", CityLooks.OldSail, CityLooks.Woad),
        ["old bosun"] = H("ropes", "chart", "bed", CityLooks.TanSail, CityLooks.Madder, true),
        ["hen keeper"] = H("casks", "nets", "beds", CityLooks.Cloth, CityLooks.Madder, true),
    };

    static BoneHome H(string work, string hung, string back, string wall, string mat, bool lamp = false) => new() { work = work, wallHung = hung, back = back, upper = "", wall = wall, mat = mat, face = 3, lamp = lamp, sign = "", floor = BoneParts.OldRye };

    public static BoneHome HomeOf(string name)
    {
        foreach (var (trade, home) in trades)
            if (name.Contains($" {trade}'s")) return home;
        return null;
    }

    static void Woody(KitRecipe r) => CountryLooks.Turned(r, look => look switch
    {
        CityLooks.BoneIvory or BoneParts.Rib => CityLooks.Drift,
        CityLooks.BoneHoney or BoneParts.Oiled => Brown,
        CityLooks.BoneGrey or CityLooks.BoneMoss or BoneParts.OldRib or BoneParts.OldBone => CityLooks.GreyLog,
        BoneParts.Vertebra => Brown,
        BoneParts.Baleen => OldTar,
        BoneParts.OldBaleen => Plank,
        CityLooks.BoneHide => CityLooks.TanSail,
        CityLooks.DarkHide => OldTar,
        CityLooks.PaleHide => CityLooks.OldSail,
        CityLooks.Ochre => CityLooks.Madder,
        CityLooks.KelpThatch or BoneParts.Kelp or BoneParts.NewKelp => CityLooks.Net,
        _ => look,
    });

    static KitRecipe Make(SettlementBuilding h, Func<Vector2, float> below)
    {
        var r = new KitRecipe(HulkLandingKit.Id, h.kit, h.kit == Half ? BuildingRole.Works : BuildingRole.PoorHouse, h.kit == Half, h.wide, h.deep, h.seed) { floor = BoneParts.Floor };
        if (h.kit == HullHouse)
        {
            var own = new SettlementBuilding(h.at, h.front, h.wide, h.deep - Bow, h.floor, h.eaves, h.rise, h.wall, h.roof, h.lean, h.chimney, h.seed, h.household, h.walling, BoneLandingKit.RibHouse);
            BoneHouses.Make(r, own, (into, f) => Hulled(into, f.shell, f.mid, f.seed, Bow - 0.35f), (into, f) => Below(into, f, h));
            KitRoomed.Burn(r, null, CityLooks.GutPane);
            Hawser(r, h);
        }
        else Halved(r, h);
        Woody(r);
        return r;
    }

    static void Hulled(KitRecipe r, BoneShell s, float mid, int seed, float bow)
    {
        const int strakes = 9;
        int along = 9, nose = 6;
        float length = s.back - s.front;
        string side = U(seed, 1, 10101) < 0.45f ? Tar : U(seed, 1, 10101) < 0.75f ? Brown : Pale, belly = U(seed, 2, 10101) < 0.6f ? Weed : OldTar;
        Vector3 P(int hand, float t, float u, float off)
        {
            Vector2 p = s.At(t), o = s.Out(t);
            float v = Mathf.Clamp01((u - length) / bow), full = Mathf.Sqrt(Mathf.Max(0f, 1f - v * v)), lift = 0.55f * v * v * (0.3f + 0.7f * t);
            return new Vector3(mid + hand * (p.x + o.x * off) * full, p.y + o.y * off + lift * p.y / s.high, s.Face(p.y) - 0.2f + u + 0.2f + 0.35f * v * p.y / s.high);
        }
        foreach (int hand in new[] { -1, 1 })
        {
            for (int c = 0; c < strakes; c++)
            {
                float t0 = c / (float)strakes, t1 = (c + 1f) / strakes;
                int row = c;
                float U_(int i) => i <= along ? length * i / along : length + bow * (i - along) / nose;
                new Grown(r) { shown = GrownShown.Whole }.Sheet(along + nose, 1, (i, j) => P(hand, j == 0 ? t0 : t1 + 0.012f, U_(i), j == 0 ? 0.15f : 0.1f), (i, _) => U(seed, row * 31 + i / 3 + hand, 10103) < 0.1f ? OldPlank : U(seed, row * 37 + i / 4 + hand * 3, 10105) < 0.09f ? Pale : row >= 5 ? belly : side, false, hand < 0);
            }
            new Grown(r) { shown = GrownShown.Plain }.Sheet(4, 4, (i, j) => P(hand, j / 4f, i <= 2 ? length * i / 2f : length + bow * (i - 2) / 2f, 0.12f), (_, j) => j >= 2 ? belly : side, false, hand < 0);
            var rail = new List<Vector3>();
            for (int i = 0; i <= 8; i++) rail.Add(P(hand, 0.02f, i <= 5 ? length * i / 5f : length + bow * (i - 5) / 3f, 0.2f));
            BoneSkin.Rib(r, rail, 0.17f, 0.12f, seed + hand, Brown, 0f, 5, 9);
        }
        var keel = new List<Vector3>();
        for (int i = 0; i <= 9; i++)
        {
            float u = -0.12f + (length + bow + 0.12f) * i / 9f;
            keel.Add(P(1, 1f, Mathf.Max(0f, u), 0.12f) + new Vector3(0f, 0.06f, Mathf.Min(0f, u)));
        }
        for (int i = 3; i >= 0; i--) keel.Add(P(1, i / 4f, length + bow, 0.1f) + Vector3.down * (i == 0 ? 0.2f : 0f));
        BoneSkin.Rib(r, keel, 0.16f, 0.14f, seed + 9, OldTar, 0f, 5, 14);
        int patches = 1 + (int)(2.4f * U(seed, 3, 10107));
        for (int k = 0; k < patches; k++)
        {
            int hand = U(seed, k, 10109) < 0.5f ? -1 : 1;
            float t = 0.3f + 0.3f * U(seed, k, 10111), u = length * (0.15f + 0.55f * U(seed, k, 10113)), wide = 1f + 0.8f * U(seed, k, 10115);
            new Grown(r).Sheet(2, 2, (i, j) => P(hand, t + 0.11f * j, u + wide * i * 0.5f, 0.2f), (_, _) => k == 0 ? CityLooks.TanSail : Plank, false, hand < 0);
        }
    }

    static readonly Dictionary<string, string> likeness = new()
    {
        ["tar boiler"] = "the caulker's hull",
        ["wreck picker"] = "the salvage seller's hull",
        ["rope walker"] = "the rope walker's hull",
        ["sail patcher"] = "the sail patcher's hull",
        ["crab catcher"] = "the crab man's half hull",
        ["cod splitter"] = "the cook's hull",
        ["lamp trimmer"] = "the lamp trimmer's hull",
        ["log keeper"] = "the widow's half hull",
        ["boat patcher"] = "the block maker's stern",
        ["oar cutter"] = "the oar maker's hull",
        ["old bosun"] = "the lasher's hull",
        ["hen keeper"] = "the oakum pickers' half hull",
    };

    static HulkHousehold Like(string name)
    {
        foreach (var (trade, hull) in likeness)
            if (name.Contains($" {trade}'s")) return HulkHousehold.Of(hull);
        return HulkHousehold.Of("the lasher's hull");
    }

    static void Below(KitRecipe r, BoneFrame f, SettlementBuilding h)
    {
        var inner = f.shell.In(0.13f);
        float mid = f.mid, z0 = f.room0, z1 = f.room1, floor = BoneParts.Floor, half = Mathf.Min(inner.HalfAt(0.55f), inner.half) - 0.04f;
        var who = Like(h.household.name);
        Strakes(r, f, inner);
        var room = new HulkRoom(h.household.name, HulkInside.Box(mid - half, z0 + 0.04f, mid + half, z1 - 0.12f), floor, h.eaves - 0.35f, new Vector2(f.door, z0 + 0.5f)) { roof = p => Mathf.Max(0f, inner.HighAt(p.x - mid) - floor - 0.05f) };
        room.Doorway(f.door, z0, 0.96f);
        room.Leave(new Vector2(f.door, z0 + 0.55f), Vector2.right, 1.02f, 0.6f);
        int people = Mathf.Max(1, h.household.people);
        float s = f.door < mid ? 1f : -1f;
        room.Stand(HulkThings.Stove(), new Vector2(BoneHouses.FireAt(f).x, BoneHouses.FireAt(f).z), 180f);
        room.Put(HulkThings.Bunk(who.cover, CityLooks.Linen, people > 1), new Vector2(mid - s * half, z1 - 0.9f));
        if (people > 2) room.Put(people > 3 ? HulkThings.Stacked(who.cover, who.second, 2) : HulkThings.Bunk(who.second, CityLooks.Linen, false), new Vector2(mid + s * half, z1 - 0.8f));
        room.Put(HulkThings.Work(who.trade), new Vector2(mid + s * half, z0 + 1.1f));
        room.Put(HulkThings.Own(who), new Vector2(mid - s * half, z0 + 1.6f), true, false);
        room.Put(HulkThings.Water(), new Vector2(mid - s * half, z0 + 0.9f), true, false);
        room.Put(HulkThings.Galley(people), new Vector2(mid + s * 0.3f, z1), true, false);
        room.Stand(HulkThings.LowTable(people), new Vector2(mid - s * 0.7f, Mathf.Lerp(z0, z1, 0.42f)), 90f, false);
        room.Put(HulkThings.Chest(Red, h.seed % 5), new Vector2(mid - s * half, z1 - 2.6f), true, false);
        var lit = HulkInside.Storey(r, room, 0.2f);
        lit.faces = true;
        lit.doors.Add(new Vector3(f.door, 1.2f, z0));
        var g = new Grown(r) { within = true, shown = GrownShown.Whole };
        HulkInside.Fill(r, g, room, lit, Vector3.down, h.seed, true);
        HulkInside.Lamps(r, g, room, lit, Vector3.down, new Vector2(mid, Mathf.Lerp(z0, z1, 0.36f)));
        for (int k = 0; k < lit.small.Count; k++) lit.small[k] = (lit.small[k].at, Mathf.Min(0.7f, (lit.small[k].look == CityLooks.Ember ? 0.09f : 0.5f) * lit.small[k].size), lit.small[k].look);
        lit.fireMost = 0.8f;
        r.Room(new Vector3(f.door - 0.34f, floor, z0 + 0.45f), new Vector3(f.door + 0.34f, 2f, z0 + 1.2f));
    }

    static void Strakes(KitRecipe r, BoneFrame f, BoneShell s)
    {
        var g = new Grown(r) { within = true, shown = GrownShown.Whole };
        int along = Mathf.Max(3, Mathf.RoundToInt((s.back - s.front) / 0.8f));
        const int up = 14;
        Vector3 On(int side, float t, float z, float off) => new(f.mid + side * Mathf.Max(0f, s.At(t).x - off * s.Out(t).x), s.At(t).y - off * s.Out(t).y, z);
        foreach (int side in new[] { -1, 1 })
        {
            int hand = side;
            g.Sheet(along, up, (i, j) => On(hand, j / (float)up, Mathf.Lerp(s.Face(s.At(j / (float)up).y) + 0.02f, s.back, i / (float)along), 0f), (i, j) => U(f.seed + hand, j * 7 + (i + 2 * j) / 4, 10181) is var u && u < 0.06f ? Pale : u < 0.42f ? OldPlank : u < 0.62f ? Plank : Brown, false, side > 0);
            for (int k = 0; k <= along; k++)
            {
                float z = Mathf.Lerp(f.room0 + 0.12f, f.room1 - 0.16f, k / (float)along);
                for (int j = 0; j < 6; j++) RigShapes.Spar(g, On(side, j / 6f, z, 0.05f), On(side, (j + 1f) / 6f, z, 0.05f), 0.055f, 0.055f, OldTar, 5);
            }
        }
        RigShapes.Spar(g, new Vector3(f.mid, s.high - 0.12f, f.room0 + 0.1f), new Vector3(f.mid, s.high - 0.12f, f.room1 - 0.1f), 0.11f, 0.11f, OldTar, 6);
        float aft = f.room1 - 0.03f;
        for (int k = 0; k < 9; k++)
        {
            float y0 = s.high * k / 9f, y1 = s.high * (k + 1f) / 9f, w = s.HalfAt(y0);
            RigShapes.Slab(g, k == 5 ? CityLooks.Woad : k % 3 == 1 ? Plank : OldPlank, new Vector3(f.mid, (y0 + y1) * 0.5f, aft), new Vector3(2f * w, y1 - y0 + 0.02f, k % 2 == 0 ? 0.05f : 0.07f), Quaternion.identity);
        }
        float board = s.high * 5.5f / 9f;
        for (int k = 0; k < 7; k++) RigShapes.Slab(g, CityLooks.OldSail, new Vector3(f.mid - 0.42f + 0.14f * k, board, aft - 0.03f), new Vector3(k % 3 == 0 ? 0.1f : 0.03f, 0.17f, 0.01f), Quaternion.Euler(0f, 0f, 18f * (k % 2)));
        float y = 2.3f, beam = s.HalfAt(y);
        if (s.high < y + 0.5f) return;
        for (int k = 0; k < 2; k++)
        {
            float z = Mathf.Lerp(f.room0, f.room1, 0.2f + 0.68f * k);
            RigShapes.Slab(g, Brown, new Vector3(f.mid, y, z), new Vector3(2f * beam, 0.07f, 0.26f), Quaternion.identity);
            for (int j = 0; j < 3; j++) g.Tube(new[] { new Vector3(f.mid - 0.55f + 0.42f * j, y + 0.13f, z - 0.3f), new Vector3(f.mid - 0.55f + 0.42f * j, y + 0.13f, z + 0.3f) }, _ => 0.09f, 7, (_, _) => j == 0 ? CityLooks.OldSail : j == 1 ? CityLooks.TanSail : CityLooks.Madder);
        }
    }

    static void Hawser(KitRecipe r, SettlementBuilding h)
    {
        var own = new SettlementBuilding(h.at, h.front, h.wide, h.deep - Bow, h.floor, h.eaves, h.rise, h.wall, h.roof, h.lean, h.chimney, h.seed, h.household, h.walling, BoneLandingKit.RibHouse);
        var f = BoneHouses.FrameOf(own);
        float y = 2.62f, half = f.shell.HalfAt(y) + 0.1f, z = f.shell.Face(y) - 0.3f;
        var line = new List<Vector3>();
        for (int i = 0; i <= 8; i++) line.Add(new Vector3(f.mid + half * (i / 4f - 1f), y - 0.24f * (1f - Mathf.Pow(i / 4f - 1f, 2f)), z));
        BoneSkin.Rib(r, line, 0.11f, 0.1f, h.seed, Rope, 0f, 5, 8);
        BoneSkin.Drum(r, new Vector3(f.mid, y - 0.4f, z), 0.3f, 0.3f, h.seed, Rope, false, 1.15f);
        foreach (float x in new[] { -0.07f, 0.07f }) BoneSkin.Rod(r, Rope, new Vector3(f.mid + x, y - 0.35f, z), new Vector3(f.mid + x * 2.2f, y - 0.85f, z), 0.06f, 0.035f);
    }

    static void Halved(KitRecipe r, SettlementBuilding h)
    {
        int seed = h.seed;
        float mid = h.wide * 0.5f, front = 0.45f, back = h.deep - 2.2f;
        var s = new BoneShell(mid - 0.2f, h.eaves, front, back, 0.15f, 1.6f);
        Hulled(r, s, mid, seed, 1.9f);
        BoneSkin.Lining(r, s, mid, OldPlank, OldTar);
        foreach (int hand in new[] { -1, 1 })
        {
            BoneSkin.Rod(r, Brown, new Vector3(mid + hand * 0.68f, -0.2f, front), new Vector3(mid + hand * 0.68f, Mathf.Min(2.3f, h.eaves - 0.5f), front), 0.13f, 0.12f);
            float from = mid + hand * 0.72f, to = mid + hand * (s.half - 0.12f);
            foreach (float y in new[] { 0.3f, 0.62f, 0.94f }) BoneParts.Slab(r, y < 0.5f ? OldTar : Plank, new Vector3((from + to) * 0.5f, y, front - 0.03f), new Vector3(Mathf.Abs(to - from), 0.27f, 0.05f), Quaternion.Euler(0f, 0f, 1.5f * hand));
        }
        BoneParts.InnerFloor(r, mid - s.half + 0.15f, front - 0.05f, mid + s.half - 0.15f, s.back, BoneParts.OldRye);
        r.Door(mid, 1.15f, 1.95f, front, BoneParts.Floor);
        r.Threshold(new Vector3(mid - 0.5f, BoneParts.Floor, front - 0.25f), new Vector3(mid + 0.5f, 1.9f, front + 0.5f), front);
        r.Room(new Vector3(mid - 0.75f, BoneParts.Floor, front + 0.3f), new Vector3(mid + 0.75f, 1.9f, s.back - 1.3f));
        BoneHomes.Set(r, new Vector3(mid - s.half + 0.65f, BoneParts.Floor, front + 1.1f), 90f, p => BoneHomes.Work(p, "casks", seed));
        BoneHomes.Set(r, new Vector3(mid + 0.1f, BoneParts.Floor, s.back - 0.15f), 180f, p => BoneHomes.Work(p, h.household.use == HomesLot.BoatHouse ? "ropes" : "nets", seed));
        var room = new KitStorey { lo = new Vector3(mid - s.half + 0.3f, BoneParts.Floor, front + 0.1f), hi = new Vector3(mid + s.half - 0.3f, h.eaves - 0.25f, s.back - 0.1f), faces = true };
        room.doors.Add(new Vector3(mid, 1.1f, front));
        r.storeys.Add(room);
        r.Block(SolidShape.Prism, OldTar, new Vector3(0.1f, 0f, 0.3f), new Vector3(h.wide - 0.1f, h.eaves, h.deep - 0.4f));
    }

    public override List<HomesLot> Lots(HomesKind kind, int homes, int seed)
    {
        var lots = new List<HomesLot>();
        HomesLot House(string trade, int k, bool large = false)
        {
            var l = new HomesLot { kit = HullHouse, form = "burrow", trade = trade, wide = (large ? 5.4f : 4.7f) + 0.4f * U(seed, k, 10121), deep = Bow + (large ? 8f : 6.7f) + 0.7f * U(seed, k, 10123), high = (large ? 3.7f : 3.4f) + 0.35f * U(seed, k, 10125) };
            HomesHands.Household(l, seed, k);
            return l;
        }
        HomesLot Shed(string what, HomesPart part, int k) => new() { kit = Half, form = what, trade = what, part = part, wide = 4.2f + 0.5f * U(seed, k, 10127), deep = 7f + 0.8f * U(seed, k, 10129), high = 3f + 0.25f * U(seed, k, 10131) };
        var order = trades.Keys.Take(10).OrderBy(t => U(seed, t.Length * 13 + t[2], 10133)).ToList();
        if (kind == HomesKind.Farmstead)
        {
            var main = House(U(seed, 0, 10135) < 0.5f ? "hen keeper" : "crab catcher", 0, true);
            main.grown = 2;
            main.children = Mathf.Max(1, main.children);
            main.old = 0;
            lots.Add(main);
            lots.Add(Shed("hay hull", HomesPart.Barn, 1));
            if (homes > 3)
            {
                lots.Add(House("old bosun", 2));
                lots[^1].grown = lots[^1].children = 0;
                lots[^1].old = U(seed, 2, 10137) < 0.5f ? 2 : 1;
            }
            lots.Add(Shed(HomesLot.BoatHouse, HomesPart.Work, 4));
            return lots;
        }
        for (int k = 0; k < homes; k++) lots.Add(House(order[k % order.Count], k, k == 0));
        lots.Insert(Mathf.Min(3, lots.Count), Shed(kind == HomesKind.Hamlet ? "net hull" : HomesLot.BoatHouse, HomesPart.Work, 20));
        if (kind == HomesKind.Village) lots.Add(Shed("salvage hull", HomesPart.Barn, 21));
        return lots;
    }

    public override SettlementBuilding Building(HomesHouse h, int seed, string biome) => new(h.at, h.front, h.lot.wide, h.lot.deep, h.floor, h.lot.high, 0f, OldTar, Tar, false, false, seed, new SettlementHousehold(h.lot.form, h.lot.called, h.lot.part == HomesPart.Home, CottageTrade.Fisher, h.lot.standing, h.lot.People), VillageWalling.Plank, h.lot.kit);

    public override float DoorOff(HomesHouse h) => h.lot.kit == HullHouse ? BoneHouses.DoorOff(h.lot.wide, h.seed) : 0f;

    public override KitRecipe Piece(string type, int seed)
    {
        var r = new KitRecipe(HulkLandingKit.Id, type, BuildingRole.Street, true, 1f, 1f, seed);
        r.Begin(KitPart.Plank, Plank);
        return r;
    }

    static void Spar(KitRecipe r, string look, Vector3 a, Vector3 b, float from, float to) => RigShapes.Spar(new Grown(r), a, b, from, to, look, 7);

    static void Slab(KitRecipe r, string look, Vector3 at, Vector3 size, float turn = 0f, float tip = 0f) => r.Add(SolidShape.Box, look, at, size, Quaternion.Euler(tip, turn, 0f));

    static void Well(KitRecipe r, int seed)
    {
        RigShapes.Cask(new Grown(r), new Vector3(0f, -0.35f, 0f), 1.15f, 0.88f, false, 0f, Brown, CityLooks.Slate);
        foreach (int s in new[] { -1, 1 }) Spar(r, OldTar, new Vector3(s * 1.15f, -0.3f, 0f), new Vector3(s * 0.1f, 2.6f, 0f), 0.07f, 0.05f);
        RigShapes.Line(new Grown(r), new Vector3(0f, 2.45f, 0f), new Vector3(0.05f, 1.1f, 0f), 0f, 0.03f, 1);
        r.Add(SolidShape.Round, Plank, new Vector3(0.05f, 0.98f, 0f), new Vector3(0.3f, 0.28f, 0.3f), Quaternion.identity);
        Slab(r, OldPlank, new Vector3(0f, 0.16f, -1.45f), new Vector3(1.4f, 0.42f, 0.55f));
        Slab(r, CityLooks.Slate, new Vector3(0f, 0.36f, -1.45f), new Vector3(1.2f, 0.05f, 0.4f));
    }

    static void Lamp(KitRecipe r, int seed, float high)
    {
        Slab(r, Brown, new Vector3(0f, 0.1f, 0f), new Vector3(0.8f, 0.5f, 0.8f), 20f);
        Spar(r, OldTar, new Vector3(0f, -0.3f, 0f), new Vector3(0.05f, high, 0f), 0.12f, 0.08f);
        Spar(r, OldTar, new Vector3(-0.35f, high - 0.35f, 0f), new Vector3(1.15f, high - 0.05f, 0f), 0.05f, 0.04f);
        RigShapes.Lantern(r, new Grown(r), new Vector3(1.02f, high - 0.1f, 0f), 0.35f, 0.24f);
        foreach (int s in new[] { -1, 1 }) RigShapes.Line(new Grown(r), new Vector3(0f, high - 0.3f, 0f), new Vector3(0f, -0.05f, s * 1.3f), 0.05f, 0.03f, 3);
    }

    static void Mast(KitRecipe r, int seed)
    {
        const float top = 11.5f, up = 3.5f, reach = 5.6f;
        Vector3 V(float x, float y, float z) => new(x, y, z);
        var g = new Grown(r);
        foreach (float a in new[] { 25f, 115f, 205f, 295f }) Slab(r, Brown, Quaternion.Euler(0f, a, 0f) * V(0f, 0.22f, 0.42f), V(0.3f, 0.95f, 0.3f), a);
        Spar(r, OldTar, V(0f, -0.5f, 0f), V(0.12f, top, -0.1f), 0.19f, 0.1f);
        Vector3 left = V(-3f, up + 0.25f, reach * 0.86f), right = V(3f, up, reach * 0.86f), back = V(-2.3f, up + 0.6f, -1.7f), aft = V(2.3f, up + 0.5f, -1.7f), head = V(0.1f, top - 1.4f, -0.1f);
        Spar(r, Pale, back, V(-0.1f, up + 0.7f, 0f), 0.05f, 0.07f);
        Spar(r, Pale, aft, V(0.1f, up + 0.7f, 0f), 0.05f, 0.07f);
        Spar(r, Brown, V(-0.1f, up + 0.75f, 0f), left, 0.09f, 0.06f);
        Spar(r, Brown, V(0.1f, up + 0.75f, 0f), right, 0.09f, 0.06f);
        RigShapes.Awning(g, back, aft, right, left, 0.3f, seed, CityLooks.TanSail);
        foreach (var p in new[] { left, right, back, aft }) RigShapes.Line(g, head, p, 0.12f, 0.026f, 3);
        Spar(r, OldTar, V(-2.1f, 8.4f, -0.1f), V(2.2f, 8.7f, -0.1f), 0.08f, 0.06f);
        for (int k = 0; k < 7; k++) r.Add(SolidShape.Round, k % 3 == 0 ? CityLooks.OldSail : CityLooks.TanSail, V(-1.7f + 0.56f * k, 8.32f + 0.04f * k, -0.1f), V(0.42f, 0.56f, 0.42f), Quaternion.Euler(0f, 0f, 94f));
        RigShapes.Bunting(g, V(0.12f, top - 0.1f, -0.1f), right, 0.5f, seed);
        for (int k = 0; k < 3; k++) RigShapes.Line(g, V(-1.2f + 1.2f * k, up + 0.05f, 3f), V(-1.2f + 1.2f * k, up - 0.55f - 0.2f * (k % 2), 3f), 0f, 0.02f, 1);
        for (int k = 0; k < 3; k++) r.Add(SolidShape.Round, k == 1 ? Red : CityLooks.Woad, V(-1.2f + 1.2f * k, up - 0.7f - 0.2f * (k % 2), 3f), V(0.3f, 0.34f, 0.3f), Quaternion.identity);
    }

    static void Netted(KitRecipe r, int seed, float length)
    {
        int bays = Mathf.Max(1, Mathf.RoundToInt(length / 2.6f));
        for (int i = 0; i <= bays; i++) Spar(r, i % 2 == 0 ? OldTar : Pale, new Vector3(0f, -0.3f, length * i / bays), new Vector3(0.05f, 2.25f, length * i / bays), 0.07f, 0.05f);
        Spar(r, Pale, new Vector3(0.03f, 2.15f, -0.2f), new Vector3(0.03f, 2.18f, length + 0.2f), 0.045f, 0.04f);
        RigShapes.Net(new Grown(r), new Vector3(0.05f, 2.12f, 0.1f), new Vector3(0.05f, 2.12f, length - 0.1f), new Vector3(0.75f, 0.12f, length - 0.1f), new Vector3(0.75f, 0.12f, 0.1f), 0.12f, 0.42f);
        for (int i = 0; i < length / 0.7f; i++) r.Add(SolidShape.Dome, i % 3 == 0 ? Red : Pale, new Vector3(0.75f, 0.14f, 0.3f + 0.7f * i), new Vector3(0.16f, 0.14f, 0.16f), Quaternion.identity);
    }

    static void Fire(KitRecipe r, int seed)
    {
        r.Add(SolidShape.Round, CityLooks.Soot, new Vector3(0f, 0.14f, 0f), new Vector3(1.35f, 0.36f, 1.35f), Quaternion.identity);
        for (int k = 0; k < 6; k++) r.Add(SolidShape.Dome, CityLooks.Rubble, new Vector3(0.8f * Mathf.Cos(1.047f * k), 0.06f, 0.8f * Mathf.Sin(1.047f * k)), new Vector3(0.4f, 0.34f, 0.36f), Quaternion.identity);
        BoneHomes.Flame(r, new Vector3(0f, 0.3f, 0f), 0.6f, seed);
        BoneSkin.Smoke(r, new Vector3(0f, 1.6f, 0f), 0.8f);
    }

    static void Bench(KitRecipe r, int seed)
    {
        foreach (float x in new[] { -0.75f, 0.75f }) RigShapes.Cask(new Grown(r), new Vector3(x, -0.05f, 0f), 0.45f, 0.2f, false, 0f, Brown);
        Slab(r, U(seed, 1, 10141) < 0.5f ? Plank : OldTar, new Vector3(0f, 0.45f, 0f), new Vector3(2.1f, 0.08f, 0.44f), 1.5f);
    }

    static void Stall(KitRecipe r, int seed, string goods)
    {
        foreach (float x in new[] { -0.85f, 0.85f }) RigShapes.Cask(new Grown(r), new Vector3(x, -0.05f, 0f), 0.85f, 0.32f, false, 0f, Brown);
        Slab(r, Plank, new Vector3(0f, 0.85f, 0f), new Vector3(2.4f, 0.08f, 0.8f), 1f);
        var g = new Grown(r);
        for (int i = 0; i < 6; i++)
        {
            var at = new Vector3(-0.9f + 0.36f * i, 0.89f, 0.07f * KitNoise.Hash(seed, i, 10143));
            switch (goods)
            {
                case "casks": RigShapes.Cask(g, at, 0.3f, 0.12f, false, 0f, i % 2 == 0 ? OldTar : Brown); break;
                case "ropes": RigShapes.Coil(g, at + Vector3.up * 0.03f, 0.13f, 2, 0.05f); break;
                case "fish": Slab(r, BoneParts.SplitFish, at + Vector3.up * 0.04f, new Vector3(0.2f, 0.05f, 0.52f), 12f * KitNoise.Hash(seed, i, 10145)); break;
                case "teeth": Slab(r, CityLooks.Tarred, at + Vector3.up * 0.03f, new Vector3(0.05f, 0.05f, 0.42f), 50f * KitNoise.Hash(seed, i, 10147)); break;
                case "combs": r.Add(SolidShape.Round, i % 2 == 0 ? Brown : Pale, at + Vector3.up * 0.1f, new Vector3(0.24f, 0.13f, 0.24f), Quaternion.Euler(74f, 30f * i, 0f)); break;
                default: Slab(r, i % 3 == 0 ? CityLooks.Madder : i % 3 == 1 ? CityLooks.TanSail : CityLooks.OldSail, at + Vector3.up * 0.07f, new Vector3(0.3f, 0.12f + 0.05f * (i % 2), 0.5f), 6f * i); break;
            }
        }
        foreach (float x in new[] { -1.3f, 1.3f }) foreach (float z in new[] { -0.75f, 0.75f }) Spar(r, OldTar, new Vector3(x, -0.3f, z), new Vector3(x, z > 0f ? 2.5f : 2.15f, z), 0.055f, 0.045f);
        RigShapes.Awning(new Grown(r), new Vector3(-1.4f, 2.16f, -0.95f), new Vector3(1.4f, 2.16f, -0.95f), new Vector3(1.4f, 2.52f, 0.9f), new Vector3(-1.4f, 2.52f, 0.9f), 0.12f, seed, CityLooks.OldSail);
    }

    static void Crates(KitRecipe r, int seed)
    {
        Slab(r, Plank, new Vector3(-0.35f, 0.3f, 0f), new Vector3(0.7f, 0.64f, 0.7f), 10f);
        Slab(r, OldPlank, new Vector3(0.38f, 0.24f, 0.12f), new Vector3(0.62f, 0.52f, 0.62f), -14f);
        if (U(seed, 1, 10149) < 0.6f) Slab(r, Brown, new Vector3(-0.28f, 0.86f, 0.04f), new Vector3(0.52f, 0.48f, 0.52f), 32f);
        RigShapes.Coil(new Grown(r), new Vector3(0.42f, 0.52f, 0.1f), 0.22f, 3);
    }

    static void Row(KitRecipe r, int seed, float wide, int crop)
    {
        Slab(r, CityLooks.EarthFloor, new Vector3(0f, 0.04f, 0f), new Vector3(wide, 0.2f, 0.5f));
        for (float a = -wide * 0.5f + 0.3f; a < wide * 0.5f - 0.1f; a += crop == 1 ? 0.6f : 0.4f)
        {
            float high = crop == 1 ? 0.36f : 0.55f + 0.3f * U(seed, (int)(a * 9f), 10151);
            r.Add(crop == 1 ? SolidShape.Dome : SolidShape.Pyramid, crop == 2 ? CityLooks.Leafage : CityLooks.LeafDeep, new Vector3(a, high * 0.5f + 0.06f, 0f), new Vector3(crop == 1 ? 0.46f : 0.24f, high, crop == 1 ? 0.42f : 0.2f), Quaternion.Euler(0f, 60f * a, 0f));
        }
    }

    static void Boards(KitRecipe r, int seed, Vector3 to)
    {
        float turn = Mathf.Atan2(-to.z, to.x) * Mathf.Rad2Deg, long_ = new Vector2(to.x, to.z).magnitude;
        for (int i = 0; i < 4; i++) r.Add(SolidShape.Box, U(seed, i, 10153) < 0.3f ? Pale : U(seed, i, 10155) < 0.5f ? OldTar : Plank, to * ((i + 0.5f) / 4f) + Vector3.up * (0.42f + 0.07f * KitNoise.Hash(seed, i, 10157)), new Vector3(long_ / 4f * 0.72f, 1.05f, 0.05f), Quaternion.Euler(3f * KitNoise.Hash(seed, i, 10159), turn, 3f * KitNoise.Hash(seed, i, 10161)));
        r.Add(SolidShape.Box, Brown, to * 0.5f + Vector3.up * 0.55f, new Vector3(long_, 0.08f, 0.07f), Quaternion.Euler(0f, turn, Mathf.Atan2(to.y, long_) * Mathf.Rad2Deg));
    }

    static void Hen(KitRecipe r, int seed)
    {
        string body = U(seed, 1, 10163) < 0.5f ? CityLooks.OchreBoard : CityLooks.Dulled;
        r.Add(SolidShape.Dome, body, new Vector3(0f, 0.22f, 0f), new Vector3(0.2f, 0.24f, 0.32f), Quaternion.identity);
        r.Add(SolidShape.Box, body, new Vector3(0f, 0.33f, 0.13f), new Vector3(0.07f, 0.18f, 0.08f), Quaternion.Euler(-12f, 0f, 0f));
        r.Add(SolidShape.Box, CityLooks.Madder, new Vector3(0f, 0.43f, 0.14f), new Vector3(0.03f, 0.06f, 0.08f), Quaternion.identity);
        r.Add(SolidShape.Box, CityLooks.Soot, new Vector3(0f, 0.32f, -0.18f), new Vector3(0.05f, 0.18f, 0.12f), Quaternion.Euler(-35f, 0f, 0f));
    }

    public override HomesOdd Brow => Odd.First(o => o.name == "the crow's nest");

    public override IReadOnlyList<HomesOdd> Odd { get; } = new HomesOdd[]
    {
        new() { name = "the crow's nest", told = "a mainmast stepped in the hill with its crow's nest still on it: whoever cannot sleep sits up there, and has called three ships off the rocks", place = HomesPlace.Height, high = 12.5f, reach = 1.7f, make = (r, seed) =>
        {
            var g = new Grown(r);
            for (int i = 0; i < 6; i++) r.Add(SolidShape.Dome, CityLooks.Rubble, new Vector3(0.75f * Mathf.Cos(1.047f * i), 0.1f, 0.75f * Mathf.Sin(1.047f * i)), new Vector3(0.75f, 0.7f, 0.7f), Quaternion.identity);
            RigShapes.Spar(g, new Vector3(0f, -0.4f, 0f), new Vector3(0.15f, 12.5f, 0f), 0.22f, 0.11f, OldTar, 8);
            RigShapes.Top(g, new Vector3(0.1f, 9.4f, 0f), 0.95f, 0.16f);
            RigShapes.Shrouds(g, new Vector3(0.1f, 9.1f, 0f), new[] { new Vector3(-0.35f, 0f, 1.5f), new Vector3(0.05f, 0f, 1.6f), new Vector3(0.45f, 0f, 1.5f) });
            RigShapes.Spar(g, new Vector3(-2.3f, 7.6f, 0f), new Vector3(2.4f, 7.8f, 0f), 0.09f, 0.06f, OldTar, 6);
            RigShapes.Bunting(g, new Vector3(0.14f, 12.2f, 0f), new Vector3(-2.2f, 7.7f, 0f), 0.4f, seed);
        } },
        new() { name = "the steering wheel", told = "a ship's wheel set upright on the green, still turning: every child here has steered the whole island home", place = HomesPlace.Heart, high = 2f, reach = 1.4f, make = (r, seed) =>
        {
            Slab(r, Brown, new Vector3(0f, 0.55f, 0.25f), new Vector3(0.42f, 1.7f, 0.42f));
            Slab(r, Plank, new Vector3(0f, 0.04f, -0.3f), new Vector3(1.9f, 0.18f, 1.7f), 4f);
            for (int i = 0; i < 12; i++)
            {
                var a = Quaternion.Euler(0f, 0f, 30f * i);
                r.Add(SolidShape.Box, Brown, new Vector3(0f, 1.2f, -0.06f) + a * new Vector3(0f, 0.62f, 0f), new Vector3(0.34f, 0.1f, 0.1f), a);
                if (i % 2 == 0) r.Add(SolidShape.Box, Pale, new Vector3(0f, 1.2f, -0.06f) + a * new Vector3(0f, 0.42f, 0f), new Vector3(0.05f, 0.84f, 0.05f), a);
            }
            r.Add(SolidShape.Round, CityLooks.OchreBoard, new Vector3(0f, 1.2f, -0.08f), new Vector3(0.24f, 0.2f, 0.24f), Quaternion.Euler(90f, 0f, 0f));
        } },
        new() { name = "the lady of the shore", told = "a figurehead set up facing the sea she came out of; boats touch her hand for luck, and it is worn to a stump", place = HomesPlace.Shore, high = 4f, reach = 1.4f, make = (r, seed) =>
        {
            Spar(r, OldTar, new Vector3(0f, -0.4f, -0.5f), new Vector3(0f, 3f, 0.35f), 0.2f, 0.15f);
            r.Add(SolidShape.Cone, CityLooks.Woad, new Vector3(0f, 1.75f, 0.35f), new Vector3(1.05f, 2f, 0.85f), Quaternion.Euler(-14f, 0f, 0f));
            r.Add(SolidShape.Dome, CityLooks.OldSail, new Vector3(0f, 2.85f, 0.2f), new Vector3(0.62f, 0.66f, 0.46f), Quaternion.Euler(-14f, 0f, 0f));
            r.Add(SolidShape.Dome, Pale, new Vector3(0f, 3.36f, 0.24f), new Vector3(0.3f, 0.4f, 0.32f), Quaternion.identity);
            r.Add(SolidShape.Dome, CityLooks.OchreBoard, new Vector3(0f, 3.44f, 0.16f), new Vector3(0.4f, 0.42f, 0.4f), Quaternion.identity);
            foreach (int s in new[] { -1, 1 }) Spar(r, Pale, new Vector3(s * 0.28f, 2.95f, 0.25f), new Vector3(s * 0.34f, s > 0 ? 2.75f : 2.2f, s > 0 ? 0.95f : 0.35f), 0.075f, 0.05f);
        } },
        new() { name = "the wall of names", told = "the name boards of every wreck they have picked, nailed up side by side: thirty-one, and one left blank", place = HomesPlace.Heart, high = 3f, reach = 2.1f, make = (r, seed) =>
        {
            foreach (float x in new[] { -1.85f, 0f, 1.85f }) Spar(r, OldTar, new Vector3(x, -0.4f, 0.1f), new Vector3(x, 3f, 0.1f), 0.1f, 0.09f);
            for (int row = 0; row < 6; row++)
                for (int k = 0; k < 2; k++)
                {
                    float wide = 1.4f + 0.45f * U(seed, row * 2 + k, 10171);
                    string look = row == 5 && k == 1 ? Pale : new[] { CityLooks.Madder, CityLooks.Woad, OldTar, Brown, CityLooks.OchreBoard }[(int)(4.99f * U(seed, row * 2 + k, 10173))];
                    var at = new Vector3((k == 0 ? -0.95f : 0.95f) + 0.12f * KitNoise.Hash(seed, row * 2 + k, 10175), 0.6f + 0.4f * row, 0f);
                    r.Add(SolidShape.Box, look, at, new Vector3(wide, 0.3f, 0.05f), Quaternion.Euler(0f, 0f, 3f * KitNoise.Hash(seed, row * 2 + k, 10177)));
                    if (look != Pale) r.Add(SolidShape.Box, CityLooks.OldSail, at + Vector3.back * 0.03f, new Vector3(wide * 0.7f, 0.05f, 0.02f), Quaternion.identity);
                }
        } },
    };

    public override bool Marked => true;

    public override void Mark(KitRecipe r, int seed)
    {
        r.Begin(KitPart.Beam, CityLooks.ShipOakDark);
        r.Add(SolidShape.Box, CityLooks.ShipOakDark, new Vector3(0f, HomesBrow.High * 0.5f, 0f), new Vector3(0.42f, HomesBrow.High + 0.8f, 0.42f), Quaternion.identity);
        r.Add(SolidShape.Box, CityLooks.ShipOakDark, new Vector3(0f, HomesBrow.High * 0.88f, 0.2f), new Vector3(5.6f, 0.22f, 0.22f), Quaternion.Euler(0f, 0f, 7f));
        r.Add(SolidShape.Box, CityLooks.ShipCanvasOld, new Vector3(0f, HomesBrow.High * 0.63f, 0.2f), new Vector3(4.9f, 5f, 0.06f), Quaternion.Euler(0f, 0f, 5f));
        r.Add(SolidShape.Box, CityLooks.BillOrange, new Vector3(0.5f, HomesBrow.High * 0.64f, 0.27f), new Vector3(1.9f, 1.9f, 0.06f), Quaternion.Euler(0f, 0f, 48f));
        foreach (int side in new[] { -1, 1 })
        {
            Vector3 a = new(side * 2.6f, 0f, -0.7f), b = new(0f, HomesBrow.High * 0.8f, 0f);
            r.Add(SolidShape.Box, CityLooks.Rope, (a + b) * 0.5f, new Vector3(0.05f, (b - a).magnitude, 0.05f), Quaternion.FromToRotation(Vector3.up, (b - a).normalized));
        }
    }

    public override void Lay(HomesLaying l)
    {
        var laid = l.laid;
        if (laid.houses.Count == 0) return;
        int seed = laid.home.Seed;
        bool farm = laid.home.kind == HomesKind.Farmstead, village = laid.home.kind == HomesKind.Village;
        Vector2 shore = laid.landing, sea = laid.seaward, along = new(-sea.y, sea.x);
        l.taken.Add((laid.well, 1.6f, "the well", 0f));
        l.Put("the well", laid.well, HomesLaying.Heading(laid.well - laid.middle), Well);
        if (laid.odd != null)
        {
            l.taken.Add((laid.oddAt, laid.odd.reach, laid.odd.name, 0f));
            l.Put(laid.odd.name, laid.oddAt, HomesLaying.Heading(laid.odd.place == HomesPlace.Heart ? laid.oddAt - laid.middle : sea), laid.odd.make);
        }
        l.Loose("the landing's lamp", shore - sea * 6.5f + along * 2.6f, HomesLaying.Heading(sea) - 90f, 0.8f, (r, s) => Lamp(r, s, 4.8f), false, true, 60);
        int boats = farm ? 1 : village ? 4 : 2 + (int)(1.9f * U(seed, 31, 10181));
        for (int k = 0; k < boats; k++)
        {
            float off = (k % 2 == 0 ? 1f : -1f) * (3.6f + 3.1f * (k / 2) + 0.8f * U(seed, k, 10183));
            l.Loose("a boat", shore - sea * (3.6f + 2.2f * U(seed, k, 10185)) + along * off, HomesLaying.Heading(sea) + 16f * KitNoise.Hash(seed, k, 10187), 1.7f, (r, s) => CountryChalk.Boat(r, s, 4.8f + 1.2f * U(s, 1, 10189), U(s, 2, 10191) < 0.35f ? Red : Pale, U(s, 3, 10193) < 0.5f ? OldTar : Brown), false, true, 40, 0.25f);
        }
        if (!farm)
        {
            l.Loose("the common fire", laid.middle + (laid.middle - laid.well).normalized * 1.4f, 0f, 1.1f, Fire, false, false, 60);
            var hearth = l.taken.LastOrDefault(t => t.what == "the common fire");
            if (hearth.what != null)
                for (int k = 0; k < (village ? 4 : 3); k++)
                {
                    float a = HomesLaying.Heading(laid.ground.Weather) + 75f * (k - 1);
                    l.Loose("a bench", hearth.at + IslandShape.Compass(a) * 2.8f, a, 0.75f, Bench);
                }
        }
        else l.Loose("a bench", laid.houses[0].Door(this) + laid.houses[0].Across * 2.1f + laid.houses[0].front * 0.7f, HomesLaying.Heading(laid.houses[0].front), 0.6f, Bench);
        var lee = laid.middle + laid.Lee * 3f;
        l.Loose("the yard's mast", lee, HomesLaying.Heading(laid.middle - lee), 1.5f, Mast, false, false, 160);
        string goods = HomesReason.Of(laid).good.shown;
        var market = farm ? laid.middle + (laid.byTheShore ? (shore - laid.middle).normalized : sea) * 7f : shore - sea * 15f + along * -3f;
        l.Loose("the stall", market, HomesLaying.Heading(farm ? laid.middle - market : sea) + (farm ? 180f : 0f), 1.5f, (r, s) => Stall(r, s, goods), false, true, 60, 0.8f);
        for (int k = 0; k < (farm ? 1 : village ? 4 : 2); k++)
        {
            var at = farm ? laid.houses[0].Spot(-laid.houses[0].lot.wide, -2f) : shore - sea * (9f + 3f * (k % 2)) + along * (k % 2 == 0 ? 1f : -1f) * (7f + 4.5f * (k / 2));
            l.Long("a kelp rack", at, HomesLaying.Heading(along), village ? 5.2f : 3.9f, 0.95f, (r, s) => Netted(r, s, village ? 5.2f : 3.9f));
        }
        if (!farm && laid.houses.Count > 3)
        {
            var (a, b) = (laid.houses[0], laid.houses[1]);
            l.Loose("the tar pot", shore - sea * 9f - along * 4.5f, 0f, 1f, (r, s) =>
            {
                Fire(r, s);
                r.Add(SolidShape.Round, CityLooks.Soot, new Vector3(0f, 1.05f, 0f), new Vector3(0.95f, 0.65f, 0.95f), Quaternion.identity);
                r.Add(SolidShape.Round, CityLooks.HullTar, new Vector3(0f, 1.38f, 0f), new Vector3(0.8f, 0.03f, 0.8f), Quaternion.identity);
                for (int i = 0; i < 3; i++) Spar(r, CityLooks.Tarred, new Vector3(0.7f * Mathf.Cos(2.09f * i), 0f, 0.7f * Mathf.Sin(2.09f * i)), new Vector3(0.38f * Mathf.Cos(2.09f * i), 0.85f, 0.38f * Mathf.Sin(2.09f * i)), 0.04f, 0.04f);
            }, false, false, 60);
        }
        foreach (var bed in laid.beds)
        {
            for (float b = -bed.deep * 0.5f + 0.6f; b < bed.deep * 0.5f - 0.3f; b += 0.95f) l.Put("a garden row", bed.Spot(0f, b), HomesLaying.Heading(bed.Up), (r, s) => Row(r, s, bed.wide - 0.8f, bed.crop % 3), level: bed.floor, near: true);
            Vector2 c0 = bed.Spot(-bed.wide * 0.5f - 0.35f, -bed.deep * 0.5f - 0.35f), c1 = bed.Spot(bed.wide * 0.5f + 0.35f, -bed.deep * 0.5f - 0.35f), c2 = bed.Spot(bed.wide * 0.5f + 0.35f, bed.deep * 0.5f + 0.35f), c3 = bed.Spot(-bed.wide * 0.5f - 0.35f, bed.deep * 0.5f + 0.35f);
            foreach (var (a, b) in new[] { (c0, Vector2.Lerp(c0, c1, 0.35f)), (Vector2.Lerp(c0, c1, 0.5f), c1), (c1, c2), (c2, c3), (c3, c0) }) l.Run("a board fence", a, b, 1.9f, Boards);
        }
        for (int k = 0; k < 7; k++) l.Loose("a goose", laid.middle + IslandShape.Compass(137.5f * k + seed % 360) * (4f + 1.1f * k), 77f * k, 0.25f, Hen, true, true, 8, 1f);
        foreach (var h in laid.houses) Beside(l, h);
        var last = laid.houses.OrderByDescending(h => Vector2.Distance(h.at, laid.landing)).First();
        l.Loose("the thing to find", last.Spot(last.lot.wide * 0.4f, -last.lot.deep * 0.5f - 1.6f), 40f, 0.55f, (r, s) =>
        {
            Slab(r, CityLooks.Madder, new Vector3(0f, 0.16f, 0f), new Vector3(1f, 0.05f, 0.3f), 14f, 24f);
            Slab(r, CityLooks.OldSail, new Vector3(0f, 0.2f, -0.02f), new Vector3(0.62f, 0.02f, 0.05f), 14f, 24f);
        }, true, false, 60);
        if (village) HomesJetty.Lay(l, Plank, OldPlank, OldTar);
    }

    void Beside(HomesLaying l, HomesHouse h)
    {
        int seed = h.seed;
        float side = U(seed, 1, 10201) < 0.5f ? -1f : 1f, w = h.lot.wide * 0.5f, d = h.lot.deep * 0.5f, turn = HomesLaying.Heading(h.front);
        if (h.lot.part != HomesPart.Home) return;
        l.Loose("a peat stack", h.Spot(side * (w + 0.9f), d * 0.5f), turn + 90f, 0.7f, Crates, true, false, 12);
        if (h.lot.trade is "crab catcher") l.Loose("nets", h.Spot(-side * (w + 1f), d * 0.6f), turn, 0.8f, (r, s) => { BoneHomes.Work(r, "crab pots", s); Woody(r); });
        else if (h.lot.trade is "boat patcher") l.Loose("a boat being made", h.Spot(-side * (w + 1.6f), d * 0.3f), turn, 1.2f, (r, s) => { BoneHomes.Work(r, "boat", s); Woody(r); });
        else l.Loose("nets", h.Spot(-side * (w + 1f), d * 0.6f), turn, 0.7f, (r, s) => RigShapes.NetHeap(new Grown(r), Vector3.zero, 1.2f, 0.9f, 0.4f, s, CityLooks.Net));
        if (U(seed, 2, 10203) < 0.75f) l.Loose("a drying line", h.Spot(side * 0.8f, -d - 1.8f), turn + 12f, 1.35f, (r, s) =>
        {
            foreach (float x in new[] { -1.45f, 1.45f }) Spar(r, OldTar, new Vector3(x, -0.3f, 0f), new Vector3(x, 2.1f, 0f), 0.05f, 0.04f);
            RigShapes.Line(new Grown(r), new Vector3(-1.45f, 2.05f, 0f), new Vector3(1.45f, 2.05f, 0f), 0.08f, 0.025f, 3);
            string[] cloths = { CityLooks.OldSail, CityLooks.Madder, CityLooks.TanSail, CityLooks.Woad };
            for (int k = 0; k < 4; k++) RigShapes.Cloth(new Grown(r), new Vector3(-1.3f + 0.66f * k, 1.98f, 0f), new Vector3(-0.8f + 0.66f * k, 1.98f, 0f), 0.6f + 0.5f * U(s, k, 10205), s + k, cloths[(s + k) % 4]);
        }, true, false, 14);
        Vector2 a = h.Spot(side * (w + 0.4f), -d + 1.5f), b = h.Spot(side * (w + 2f), -d - 2.6f), c = h.Spot(-side * w * 0.5f, -d - 3.6f);
        l.Run("a board fence", a, b, 1.9f, Boards);
        l.Run("a board fence", b, c, 1.9f, Boards);
    }
}
