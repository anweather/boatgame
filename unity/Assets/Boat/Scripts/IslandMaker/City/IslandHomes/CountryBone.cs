using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The bone people away from their city (HomesHand): goose keepers, eel catchers, rye growers and net menders on whatever island the plan gives them. Their houses (CountryBoneKit), who does what, and what stands between the houses: skin boats drawn up, eels and fish on racks, a ring of drums for a well, kale and rye in beds edged with old ribs, geese, one lamp on a bent rib at the landing, and the one thing of true whale's bone each place has and is proud of.
public sealed class CountryBone : HomesHand
{
    public override string People => "bone";
    public override string Country => "the bone people";
    public override (string name, string shown)[] Goods { get; } = new[] { ("smoked eel", "fish"), ("baleen combs", "combs"), ("goose-fat candles", "lamps"), ("rye loaves", "loaves"), ("skin buckets", "casks"), ("eel-skin rope", "ropes"), ("hand drums", "drums") };
    public override string[] Finds { get; } = new[] { "a whale's ear bone behind the last house, painted with a red ring: hold it to your ear in the wind", "a whale's ear bone set where nobody walks, for one who did not come home", "a whale's ear bone with a chart of the near islands scratched on it" };
    public override PersonDress Dress => PersonDress.Coat;
    public override string[] Cloths { get; } = { CityLooks.BoneHide, CityLooks.DarkHide, CityLooks.PaleHide, CityLooks.BoneHide, CityLooks.OldOchre, CityLooks.DarkHide };
    public override PlaceGlow[] Glows { get; } = { new(CityLooks.GutPane, 0.13f, 0.35f, ball: 0f, body: 0.4f), new(CityLooks.OilFlame, 0.34f), new(CityLooks.Ember, 0.15f), new(CityLooks.Glow, 0f, 0f), new(CityLooks.HomeFlameHigh, 0.94f, 0.5f, burns: true) };
    public override PlaceKit Kit { get; } = Kept(CountryBoneKit.Kinds, CountryBoneKit.Make);

    static readonly Dictionary<string, BoneHome> trades = new()
    {
        ["goose keeper"] = H("casks", "herbs", "beds", CityLooks.PaleHide, CityLooks.Ochre, 1, true),
        ["rye grower"] = H("loaves", "herbs", "casks", CityLooks.BoneHide, CityLooks.OldOchre, 3, true),
        ["eel catcher"] = H("crab pots", "fish", "beds", CityLooks.DarkHide, CityLooks.Ochre, 2),
        ["fisher"] = H("nets", "nets", "beds", CityLooks.BoneHide, CityLooks.DarkHide, 0),
        ["net mender"] = H("nets", "needles", "chest", CityLooks.PaleHide, CityLooks.OldOchre, 1),
        ["hide scraper"] = H("hides", "furs", "casks", CityLooks.DarkHide, CityLooks.BoneHide, 3),
        ["comb cutter"] = H("combs", "combs", "chest", CityLooks.PaleHide, CityLooks.Ochre, 0),
        ["weaver"] = H("loom", "cloths", "beds", CityLooks.PaleHide, CityLooks.DarkHide, 1),
        ["boat mender"] = H("boat", "adzes", "beds", CityLooks.BoneHide, CityLooks.Ochre, 2),
        ["herb wife"] = H("herbs", "herbs", "chest", CityLooks.PaleHide, CityLooks.OldOchre, 2),
        ["drum maker"] = H("drums", "drum", "chest", CityLooks.BoneHide, CityLooks.Ochre, 1),
        ["rope twister"] = H("ropes", "ropes", "casks", CityLooks.DarkHide, CityLooks.OldOchre, 3),
        ["lamp keeper"] = H("casks", "gut", "beds", CityLooks.PaleHide, CityLooks.Ochre, 0, true),
        ["old whaler"] = H("casks", "harpoon", "bed", CityLooks.DarkHide, CityLooks.DarkHide, 2),
    };

    static BoneHome H(string work, string hung, string back, string wall, string mat, int face, bool lamp = false) => new() { work = work, wallHung = hung, back = back, upper = "", wall = wall, mat = mat, face = face, lamp = lamp, sign = "", floor = BoneParts.OldRye };

    public static BoneHome HomeOf(string name)
    {
        foreach (var (trade, home) in trades)
            if (name.Contains($" {trade}'s")) return home;
        return null;
    }

    static float U(int seed, int k, int salt) => HomesHands.U(seed, k, salt);

    public override List<HomesLot> Lots(HomesKind kind, int homes, int seed)
    {
        var lots = new List<HomesLot>();
        HomesLot House(string trade, int k, bool large = false) => Peopled(new HomesLot { kit = CountryBoneKit.House, form = "burrow", trade = trade, wide = (large ? 5.3f : 4.6f) + 0.4f * U(seed, k, 9831), deep = (large ? 8.2f : 6.6f) + 0.8f * U(seed, k, 9833), high = (large ? 3.75f : 3.4f) + 0.3f * U(seed, k, 9835) }, k);
        HomesLot Hut(string trade, int k)
        {
            float wide = 4.75f + 0.45f * U(seed, k, 9837);
            return Peopled(new HomesLot { kit = CountryBoneKit.Hut, form = "hut", trade = trade, wide = wide, deep = wide + 1f, high = 4.05f + 0.35f * U(seed, k, 9839) }, k);
        }
        HomesLot Byre(string what, HomesPart part, int k) => new() { kit = CountryBoneKit.Byre, form = what, trade = what, part = part, wide = 3.9f + 0.5f * U(seed, k, 9841), deep = 5f + 0.9f * U(seed, k, 9843), high = 2.75f + 0.25f * U(seed, k, 9845) };
        HomesLot Peopled(HomesLot l, int k)
        {
            HomesHands.Household(l, seed, k);
            return l;
        }
        var order = trades.Keys.Skip(2).OrderBy(t => U(seed, t.Length * 7 + t[0], 9847)).ToList();
        if (kind == HomesKind.Farmstead)
        {
            var main = House(U(seed, 0, 9849) < 0.5f ? "goose keeper" : "rye grower", 0, true);
            main.grown = 2;
            main.children = Mathf.Max(1, main.children);
            main.old = 0;
            lots.Add(main);
            lots.Add(Byre("goose house", HomesPart.Barn, 1));
            if (homes > 3) lots.Add(Peopled(Hut("old whaler", 2), 2));
            if (homes > 3)
            {
                lots[^1].grown = lots[^1].children = 0;
                lots[^1].old = U(seed, 2, 9851) < 0.5f ? 2 : 1;
            }
            if (homes > 4) lots.Add(Byre("hay store", HomesPart.Store, 3));
            lots.Add(Byre(HomesLot.BoatHouse, HomesPart.Work, 4));
            return lots;
        }
        for (int k = 0; k < homes; k++) lots.Add(k == 0 ? House(order[0], 0, true) : U(seed, k, 9853) < 0.42f ? Hut(order[k % order.Count], k) : House(order[k % order.Count], k));
        lots.Insert(Mathf.Min(3, lots.Count), Byre(kind == HomesKind.Hamlet ? "smoke house" : HomesLot.BoatHouse, HomesPart.Work, 20));
        if (kind == HomesKind.Village) lots.Add(Byre("goose house", HomesPart.Barn, 21));
        return lots;
    }

    public override SettlementBuilding Building(HomesHouse h, int seed, string biome) => new(h.at, h.front, h.lot.wide, h.lot.deep, h.floor, h.lot.high, 0f, CountryBoneKit.Wall(biome), CityLooks.BoneTurf, false, false, seed, new SettlementHousehold(h.lot.form, h.lot.called, h.lot.part == HomesPart.Home, CottageTrade.Fisher, h.lot.standing, h.lot.People), VillageWalling.Plank, h.lot.kit);

    public override bool Marked => true;

    public override void Mark(KitRecipe r, int seed)
    {
        r.Begin(KitPart.Beam, CityLooks.BoneIvory);
        foreach (int side in new[] { -1, 1 })
        {
            var from = new Vector3(2.4f * side, -0.3f, 0f);
            for (int k = 0; k < 6; k++)
            {
                float a = (k + 1f) / 6f;
                var to = new Vector3(side * 2.4f * Mathf.Cos(a * 1.35f), HomesBrow.High * Mathf.Sin(a * 1.35f) / Mathf.Sin(1.35f), 0f);
                float thick = Mathf.Lerp(0.72f, 0.34f, a);
                r.Add(SolidShape.Box, CityLooks.BoneIvory, (from + to) * 0.5f, new Vector3(thick, (to - from).magnitude + 0.08f, thick * 1.3f), Quaternion.FromToRotation(Vector3.up, (to - from).normalized));
                from = to;
            }
        }
        r.Add(SolidShape.Box, CityLooks.OldOchre, new Vector3(0f, 6.1f, 0f), new Vector3(2.7f, 3.3f, 0.08f), Quaternion.identity);
        r.Add(SolidShape.Box, CityLooks.BoneIvory, new Vector3(0f, 7.8f, 0f), new Vector3(3.7f, 0.22f, 0.22f), Quaternion.identity);
    }

    public override float DoorOff(HomesHouse h) => h.lot.kit == CountryBoneKit.House ? BoneHouses.DoorOff(h.lot.wide, h.seed) : 0f;

    public override KitRecipe Piece(string type, int seed)
    {
        var r = BoneParts.Piece(type, seed);
        r.Begin(KitPart.Arch, BoneSkin.Ivory);
        return r;
    }

    public static void Mound(KitRecipe p, string look, Vector3 at, Vector3 size, int seed) => new Grown(p).Sheet(9, 3, (i, j) =>
    {
        float a = 2f * Mathf.PI * i / 9f, u = Mathf.PI * 0.5f * j / 3f, k = Mathf.Cos(u) * (1f + 0.1f * KitNoise.Hash(seed, i, 9861));
        return at + new Vector3(Mathf.Cos(a) * size.x * 0.5f * k, Mathf.Sin(u) * size.y, Mathf.Sin(a) * size.z * 0.5f * k);
    }, (_, _) => look, true);

    static void SkinBoat(KitRecipe r, int seed, float length, bool propped)
    {
        const int along = 8;
        float beam = length * 0.15f;
        Vector3 At(int i, float up, int side)
        {
            float t = 2f * i / along - 1f, full = Mathf.Pow(Mathf.Max(0f, 1f - t * t), 0.7f), sheer = 0.34f * t * t, keel = 0.3f * Mathf.Pow(Mathf.Abs(t), 3f);
            return new Vector3(side * beam * full * Mathf.Pow(up, 0.6f), Mathf.Lerp(keel, 0.62f + sheer, up), t * length * 0.5f);
        }
        foreach (int side in new[] { -1, 1 })
        {
            foreach (bool inner in new[] { false, true })
                new Grown(r) { least = 0.1f }.Sheet(along, 3, (i, j) => At(i, j / 3f, side) + (inner ? new Vector3(-side * 0.03f, 0.03f, 0f) * Mathf.Clamp01(4f * (i / (float)along) * (1f - i / (float)along)) : Vector3.zero), (i, _) => inner ? BoneSkin.PaleHide : U(seed, i, 9863) < 0.2f ? BoneSkin.Hide : BoneSkin.DarkHide, false, side < 0 != inner);
            var rail = new List<Vector3>();
            for (int i = 0; i <= along; i++) rail.Add(At(i, 1f, side) + Vector3.up * 0.02f);
            BoneSkin.Rib(r, rail, 0.05f, 0.045f, seed + side, BoneSkin.Honey, 0f, 5, 8);
            var stem = new List<Vector3>();
            for (int j = 0; j <= 4; j++) stem.Add(new Vector3(0f, Mathf.Lerp(0.3f, 1.06f, j / 4f), side * length * (0.478f + 0.006f * j)));
            BoneSkin.Rib(r, stem, 0.1f, 0.06f, seed + 5 + side, BoneSkin.Honey, 0f, 5, 4, false, false);
            if (propped) BoneSkin.Rod(r, BoneSkin.Grey, new Vector3(side * beam * 1.5f, -0.35f, 0.4f), new Vector3(side * beam * 0.95f, 0.5f, 0.3f), 0.06f);
        }
        foreach (float z in new[] { -0.22f, 0.06f, 0.3f }) BoneSkin.Rod(r, BoneSkin.Grey, new Vector3(-beam * 0.74f, 0.5f, z * length), new Vector3(beam * 0.74f, 0.5f, z * length), 0.13f, 0.12f);
        BoneSkin.Rod(r, CityLooks.OldLog, new Vector3(-0.12f, 0.6f, -length * 0.3f), new Vector3(0.18f, 0.66f, length * 0.26f), 0.035f);
    }

    static void Goose(KitRecipe r, Vector3 at, float turn, int seed)
    {
        var by = Quaternion.Euler(0f, turn, 0f);
        bool feeds = U(seed, 1, 9865) < 0.45f;
        string body = U(seed, 2, 9867) < 0.7f ? CityLooks.WhiteBoard : CityLooks.Dulled;
        void Part(SolidShape shape, string look, Vector3 p, Vector3 size, float pitch) => r.Add(shape, look, at + by * p, size, by * Quaternion.Euler(pitch, 0f, 0f));
        Part(SolidShape.Dome, body, new Vector3(0f, 0.32f, 0f), new Vector3(0.27f, 0.28f, 0.52f), -6f);
        Part(SolidShape.Dome, body, new Vector3(0f, 0.27f, 0f), new Vector3(0.25f, 0.2f, 0.46f), 174f);
        Part(SolidShape.Box, body, feeds ? new Vector3(0f, 0.27f, 0.31f) : new Vector3(0f, 0.52f, 0.24f), new Vector3(0.07f, 0.38f, 0.08f), feeds ? 118f : 14f);
        Part(SolidShape.Box, CityLooks.OchreBoard, feeds ? new Vector3(0f, 0.13f, 0.53f) : new Vector3(0f, 0.7f, 0.37f), new Vector3(0.05f, 0.05f, 0.13f), feeds ? 55f : 8f);
        foreach (float s in new[] { -0.06f, 0.06f }) Part(SolidShape.Box, CityLooks.OchreBoard, new Vector3(s, 0.09f, 0f), new Vector3(0.025f, 0.2f, 0.03f), 0f);
    }

    static void Rack(KitRecipe r, int seed, float length, bool fish)
    {
        int bays = Mathf.Max(1, Mathf.RoundToInt(length / 2.6f));
        for (int i = 0; i <= bays; i++)
        {
            float z = length * i / bays;
            foreach (int s in new[] { -1, 1 }) BoneSkin.Rib(r, new[] { new Vector3(s * 0.85f, -0.25f, z), new Vector3(s * 0.72f, 0.9f, z), new Vector3(-s * 0.12f, 2.35f + 0.2f * U(seed, i, 9869), z) }, 0.085f, 0.045f, seed + i * 2 + s, null, 0f, 5, 4);
        }
        BoneSkin.Rod(r, BoneSkin.Grey, new Vector3(0f, 2.1f, -0.25f), new Vector3(0f, 2.12f, length + 0.25f), 0.055f, 0.05f);
        foreach (int s in new[] { -1, 1 }) BoneSkin.Rod(r, BoneSkin.Grey, new Vector3(s * 0.52f, 1.42f, -0.2f), new Vector3(s * 0.52f, 1.44f, length + 0.2f), 0.045f, 0.04f);
        for (int i = 0; i < length / 0.42f; i++)
            foreach (var (x, y) in new[] { (0f, 2.08f), (0.52f, 1.4f), (-0.52f, 1.4f) })
            {
                if (U(seed, i * 3 + (int)(x * 9f), 9871) > 0.74f) continue;
                var at = new Vector3(x, y, 0.2f + 0.42f * i);
                if (fish) BoneSkin.Fish(r, at, 0.5f + 0.18f * U(seed, i, 9873), 90f, seed + i);
                else BoneParts.Slab(r, i % 3 == 0 ? BoneSkin.DarkKelp : BoneSkin.Kelp, at + Vector3.down * 0.45f, new Vector3(0.03f, 0.9f, 0.26f), Quaternion.Euler(0f, 20f * KitNoise.Hash(seed, i, 9875), 4f));
            }
    }

    static void Well(KitRecipe r, int seed)
    {
        const float reach = 0.78f;
        for (int i = 0; i < 8; i++) BoneSkin.Drum(r, new Vector3(Mathf.Cos(0.785f * i) * reach, -0.12f, Mathf.Sin(0.785f * i) * reach), 0.62f, 0.72f + 0.08f * (i % 2), seed + i, i % 3 == 0 ? BoneSkin.Moss : null);
        r.near.Add(new KitSolid(SolidShape.Smooth, CityLooks.Slate, r.parts.Count - 1, new Vector3(0f, 0.4f, 0f), new Vector3(reach * 1.7f, 0.04f, reach * 1.7f), Quaternion.identity, 16));
        foreach (int s in new[] { -1, 1 }) BoneSkin.Rib(r, new[] { new Vector3(s * 1.25f, -0.25f, 0f), new Vector3(s * 1.2f, 1.4f, 0f), new Vector3(-s * 0.1f, 2.5f, 0f) }, 0.11f, 0.05f, seed + s, null, 0.2f, 6, 5);
        BoneParts.Cord(r, new Vector3(0f, 2.25f, 0f), new Vector3(0.1f, 1f, 0f), 0.03f);
        BoneParts.Basket(r, new Vector3(0.1f, 0.78f, 0f), 0.34f, 0.28f, seed);
        BoneParts.Slab(r, BoneSkin.Grey, new Vector3(0f, 0.17f, -1.55f), new Vector3(1.3f, 0.4f, 0.6f), Quaternion.Euler(0f, 6f, 0f), KitPart.Tub);
        BoneParts.Slab(r, CityLooks.Slate, new Vector3(0f, 0.36f, -1.55f), new Vector3(1.1f, 0.05f, 0.42f), Quaternion.Euler(0f, 6f, 0f), KitPart.Tub);
    }

    static void Lamp(KitRecipe r, int seed, float high)
    {
        for (int i = 0; i < 4; i++) BoneSkin.Drum(r, new Vector3(0.42f * Mathf.Cos(1.57f * i), -0.2f, 0.42f * Mathf.Sin(1.57f * i)), 0.5f, 0.5f, seed + i, i == 1 ? BoneSkin.Moss : null);
        BoneSkin.Rib(r, new[] { new Vector3(0f, -0.3f, 0f), new Vector3(-0.35f, high * 0.45f, 0f), new Vector3(-0.1f, high * 0.85f, 0f), new Vector3(0.75f, high, 0f) }, 0.17f, 0.06f, seed, null, 0.2f, 7, 9);
        BoneSkin.Lamp(r, new Vector3(0.7f, high - 0.02f, 0f), 0.45f, seed, 1.5f, false, 0.8f);
        foreach (bool back in new[] { false, true }) new Grown(r).Sheet(2, 4, (u, v) => new Vector3(-0.22f + (u / 2f - 0.5f) * 0.3f, high * 0.74f - 0.3f * v, 0.12f + 0.06f * Mathf.Sin(u + v * 1.4f)), (_, v) => v == 1 ? CityLooks.Linen : BoneSkin.Ochre, false, back);
    }

    static void Gate(KitRecipe r, int seed, float half, float high)
    {
        foreach (int s in new[] { -1, 1 })
        {
            BoneSkin.Rib(r, new[] { new Vector3(s * half, -0.5f, 0f), new Vector3(s * half * 1.25f, high * 0.38f, 0f), new Vector3(s * half * 0.85f, high * 0.76f, 0f), new Vector3(-s * 0.32f, high * 1.04f, 0.05f * s) }, 0.27f, 0.09f, seed + s, BoneSkin.Ivory, 0.2f, 8, 12);
            BoneSkin.Drum(r, new Vector3(s * half, -0.25f, 0f), 0.95f, 0.62f, seed + 9 + s, s > 0 ? BoneSkin.Moss : null);
        }
        BoneSkin.Rod(r, BoneSkin.Honey, new Vector3(-half * 0.92f, high * 0.7f, 0f), new Vector3(half * 0.92f, high * 0.7f, 0f), 0.07f, 0.06f);
        for (int i = 0; i < 5; i++) BoneParts.Slab(r, i % 2 == 0 ? BoneParts.Baleen : CityLooks.OldOchre, new Vector3((i - 2) * half * 0.32f, high * 0.7f - 0.36f, 0f), new Vector3(0.16f, 0.62f + 0.16f * U(seed, i, 9877), 0.025f), Quaternion.Euler(0f, 0f, 4f * KitNoise.Hash(seed, i, 9879)));
    }

    static void Bench(KitRecipe r, int seed, float length) => BoneGreat.Bench(r, Vector3.zero, 0f, length, seed);

    static void Fire(KitRecipe r, int seed)
    {
        for (int k = 0; k < 7; k++) BoneSkin.Drum(r, new Vector3(0.6f * Mathf.Cos(0.898f * k), -0.05f, 0.6f * Mathf.Sin(0.898f * k)), 0.36f, 0.3f, seed + k, k % 3 == 0 ? CityLooks.Soot : null);
        BoneHomes.Flame(r, new Vector3(0f, 0.05f, 0f), 0.55f, seed);
        foreach (float a in new[] { 0.4f, 2.5f, 4.6f }) BoneSkin.Rib(r, new[] { new Vector3(0.85f * Mathf.Cos(a), 0f, 0.85f * Mathf.Sin(a)), new Vector3(0.5f * Mathf.Cos(a), 0.9f, 0.5f * Mathf.Sin(a)), new Vector3(-0.06f * Mathf.Cos(a), 1.75f, -0.06f * Mathf.Sin(a)) }, 0.05f, 0.035f, seed, null, 0f, 5, 4);
        BoneSkin.Drum(r, new Vector3(0f, 0.62f, 0f), 0.46f, 0.32f, seed + 20, CityLooks.Soot);
        BoneSkin.Smoke(r, new Vector3(0f, 1.5f, 0f), 0.8f);
    }

    static void Stall(KitRecipe r, int seed, string goods)
    {
        BoneLandingKit.Counter(r, new Vector3(0f, 0f, 0f), 0f, 2.1f, seed);
        BoneHomes.Goods(r, new Vector3(0f, 0.87f, 0f), goods, seed);
        r.glows.Clear();
        foreach (int s in new[] { -1, 1 }) BoneSkin.Rib(r, new[] { new Vector3(s * 1.25f, -0.2f, 0.5f), new Vector3(s * 1.3f, 1.3f, 0.5f), new Vector3(s * 1.1f, 2.35f, 0.1f) }, 0.08f, 0.045f, seed + s, null, 0f, 5, 5);
        BoneSkin.Sail(r, new Vector3(-1.2f, 2.1f, 0.75f), new Vector3(1.2f, 2.1f, 0.75f), new Vector3(1.25f, 2.36f, -0.75f), new Vector3(-1.25f, 2.36f, -0.75f), 0.12f, CityLooks.BoneHide, CityLooks.DarkHide, seed, CityLooks.OldOchre);
        foreach (int s in new[] { -1, 1 }) BoneSkin.Rod(r, BoneSkin.Grey, new Vector3(s * 1.25f, -0.2f, -0.75f), new Vector3(s * 1.25f, 2.36f, -0.75f), 0.06f, 0.05f);
    }

    static void Fence(KitRecipe r, int seed, Vector3 to)
    {
        for (int i = 0; i < 3; i++) BoneSkin.Rod(r, BoneSkin.BoneOf(seed + i, 0.5f), to * ((i + 0.5f) / 3f) - Vector3.up * 0.2f, to * ((i + 0.5f) / 3f) + new Vector3(0.08f * KitNoise.Hash(seed, i, 9881), 0.95f + 0.25f * U(seed, i, 9883), 0.08f * KitNoise.Hash(seed, i, 9885)), 0.07f, 0.045f);
        BoneSkin.Rod(r, BoneSkin.Grey, Vector3.up * 0.68f, to + Vector3.up * 0.7f, 0.05f, 0.045f);
    }

    static void Row(KitRecipe r, int seed, float wide, bool kale)
    {
        BoneParts.Slab(r, CityLooks.EarthFloor, new Vector3(0f, 0.04f, 0f), new Vector3(wide, 0.2f, 0.5f), Quaternion.identity);
        for (float a = -wide * 0.5f + 0.3f; a < wide * 0.5f - 0.1f; a += kale ? 0.62f : 0.34f)
        {
            float high = kale ? 0.42f : 0.75f + 0.3f * U(seed, (int)(a * 9f), 9887);
            r.near.Add(new KitSolid(SolidShape.Pyramid, kale ? CityLooks.LeafDeep : BoneParts.Rye, r.parts.Count - 1, new Vector3(a, high * 0.5f + 0.08f, 0.05f * KitNoise.Hash(seed, (int)(a * 5f), 9889)), new Vector3(kale ? 0.46f : 0.16f, high, kale ? 0.4f : 0.14f), Quaternion.Euler(9f * KitNoise.Hash(seed, (int)(a * 7f), 9891), 60f * a, 5f), 6));
        }
    }

    static void Peat(KitRecipe r, int seed)
    {
        for (int layer = 0; layer < 4; layer++)
            for (int i = 0; i < 5 - layer; i++) BoneParts.Slab(r, (layer + i) % 3 == 0 ? CityLooks.Soot : CityLooks.OldLog, new Vector3((i - (4 - layer) * 0.5f) * 0.4f, 0.12f + 0.21f * layer, 0.03f * KitNoise.Hash(seed, layer * 5 + i, 9893)), new Vector3(0.37f, 0.2f, 0.85f), Quaternion.Euler(0f, 7f * KitNoise.Hash(seed, layer * 5 + i, 9895), 0f));
    }

    static void Line(KitRecipe r, int seed, int kind)
    {
        foreach (float x in new[] { -1.4f, 1.4f }) BoneSkin.Rib(r, new[] { new Vector3(x, -0.2f, 0f), new Vector3(x * 1.08f, 1.1f, 0f), new Vector3(x * 0.96f, 2.05f, 0f) }, 0.08f, 0.045f, seed, null, 0f, 5, 4);
        BoneParts.Cord(r, new Vector3(-1.38f, 1.98f, 0f), new Vector3(1.38f, 1.96f, 0f), 0.025f);
        for (int i = 0; i < 5; i++)
        {
            var at = new Vector3(-1f + 0.5f * i, 1.95f, 0f);
            if (kind == 0) BoneSkin.Fish(r, at, 0.55f, 0f, seed + i);
            else foreach (bool back in new[] { false, true }) new Grown(r).Sheet(2, 3, (u, v) => at + new Vector3((u / 2f - 0.5f) * 0.44f, -0.3f * v * (1f + 0.3f * (i % 2)), 0.05f * Mathf.Sin(u * 2f + v + i)), (_, _) => i == 1 ? BoneSkin.Ochre : i == 3 ? CityLooks.Woad : i == 2 ? BoneSkin.Hide : CityLooks.Linen, false, back);
        }
    }

    public override HomesOdd Brow => Odd.First(o => o.name == "the tally rib");

    public override IReadOnlyList<HomesOdd> Odd { get; } = new HomesOdd[]
    {
        new() { name = "the jaw seat", told = "two jawbones of a small whale lashed to stand, and a board hung between them: whoever is waited for is watched for from here", place = HomesPlace.Height, high = 6f, reach = 1.9f, make = (r, seed) =>
        {
            Gate(r, seed, 1.8f, 6.2f);
            foreach (int s in new[] { -1, 1 }) BoneParts.Cord(r, new Vector3(s * 0.62f, 3.05f, 0f), new Vector3(s * 0.6f, 0.55f, 0f), 0.035f);
            BoneParts.Slab(r, CityLooks.OldPlank, new Vector3(0f, 0.52f, 0f), new Vector3(1.45f, 0.06f, 0.42f), Quaternion.identity, KitPart.Plank);
        } },
        new() { name = "the tally rib", told = "one great rib set on end, a notch cut in it for every whale seen to pass, forty winters of them", place = HomesPlace.Height, high = 9.6f, reach = 1.4f, make = (r, seed) =>
        {
            for (int i = 0; i < 5; i++) BoneSkin.Drum(r, new Vector3(0.75f * Mathf.Cos(1.257f * i), -0.2f, 0.75f * Mathf.Sin(1.257f * i)), 0.75f, 0.6f, seed + i, i % 2 == 0 ? BoneSkin.Moss : null);
            BoneSkin.Rib(r, new[] { new Vector3(0f, -0.4f, 0f), new Vector3(-0.95f, 3.6f, 0f), new Vector3(-0.7f, 7.2f, 0f), new Vector3(1.6f, 9.8f, 0f) }, 0.52f, 0.15f, seed, BoneSkin.Ivory, 0.15f, 9, 12);
            for (int i = 0; i < 14; i++) BoneParts.Slab(r, i % 5 == 4 ? BoneSkin.Ochre : CityLooks.Soot, new Vector3(-0.42f - 0.22f * Mathf.Sin(i * 0.2f), 0.7f + 0.2f * i, -0.36f), new Vector3(i % 5 == 4 ? 0.42f : 0.26f, 0.035f, 0.05f), Quaternion.Euler(0f, 0f, 10f));
        } },
        new() { name = "the boat that is a roof", told = "the boat that brought their grandparents, turned over on four posts, and everybody's place to sit in the rain", place = HomesPlace.Heart, reach = 2.6f, make = (r, seed) =>
        {
            foreach (float x in new[] { -0.95f, 0.95f }) foreach (float z in new[] { -1.7f, 1.7f }) BoneSkin.Rod(r, BoneSkin.Grey, new Vector3(x, -0.3f, z), new Vector3(x * 0.96f, 2.1f, z), 0.15f, 0.13f);
            BoneHomes.Set(r, new Vector3(0f, 2.8f, 0f), 0f, p => SkinBoat(p, seed, 6.6f, false), false);
            Turned(r, 2.8f);
            foreach (float x in new[] { -0.62f, 0.62f }) BoneHomes.Set(r, new Vector3(x, 0f, 0f), 90f, p => Bench(p, seed + (int)(x * 4f), 2.6f), false);
            BoneSkin.Lamp(r, new Vector3(0f, 2.05f, 0f), 0.2f, seed, 1f, false, 0.3f);
        } },
        new() { name = "the humming frame", told = "strips of baleen strung in a rib's bow: it hums before the wind turns, and they plant and launch by it", place = HomesPlace.Height, high = 3.6f, reach = 1.6f, make = (r, seed) =>
        {
            foreach (int s in new[] { -1, 1 }) BoneSkin.Drum(r, new Vector3(s * 1.3f, -0.25f, 0f), 0.8f, 0.6f, seed + s);
            BoneSkin.Rib(r, new[] { new Vector3(-1.3f, -0.3f, 0f), new Vector3(-1.45f, 1.8f, 0f), new Vector3(0f, 3.7f, 0f), new Vector3(1.45f, 1.8f, 0f), new Vector3(1.3f, -0.3f, 0f) }, 0.2f, 0.17f, seed, BoneSkin.Ivory, 0f, 8, 14);
            BoneSkin.Rod(r, BoneSkin.Honey, new Vector3(-1.4f, 0.55f, 0f), new Vector3(1.4f, 0.55f, 0f), 0.1f, 0.09f);
            for (int i = 0; i < 9; i++)
            {
                float x = -1.08f + 0.27f * i, top = 3.55f - 1.35f * x * x * 0.9f;
                BoneParts.Slab(r, i % 4 == 0 ? CityLooks.OldOchre : BoneParts.Baleen, new Vector3(x, (top + 0.55f) * 0.5f, 0f), new Vector3(0.09f, top - 0.55f, 0.015f), Quaternion.Euler(0f, 28f, 0f));
            }
        } },
        new() { name = "the little skull", told = "a young whale's skull the tide left at the door one winter; every child here has sat in it, and it is never moved", place = HomesPlace.Shore, reach = 1.9f, make = (r, seed) =>
        {
            foreach (int s in new[] { -1, 1 })
                new Grown(r).Sheet(8, 5, (i, j) =>
                {
                    float t = i / 8f, half = Mathf.Lerp(1.15f, 0.14f, Mathf.Pow(t, 0.75f)), high = Mathf.Lerp(1.25f, 0.2f, Mathf.Pow(t, 0.6f)) * (0.75f + 0.25f * Mathf.Sin(3.1f * t)), a = Mathf.PI * 0.5f * j / 5f;
                    return new Vector3(s * half * Mathf.Cos(a) * (1f + 0.08f * Mathf.Sin(5f * t)), -0.12f + high * Mathf.Sin(a), -1.5f + 3.6f * t);
                }, (i, j) => i is 1 or 2 && j == 1 ? CityLooks.Opening : j == 0 ? BoneSkin.Moss : BoneSkin.Ivory, false, s < 0);
            foreach (int s in new[] { -1, 1 }) BoneSkin.Rib(r, new[] { new Vector3(s * 1.2f, 0f, -1.3f), new Vector3(s * 1.35f, 0.12f, 0.3f), new Vector3(s * 0.45f, 0.14f, 2.4f) }, 0.16f, 0.08f, seed + s, BoneSkin.Honey, 0f, 6, 8);
        } },
        new() { name = "the goose tower", told = "nine drums of an old whale's back piled into a tower with a hutch on top, because a fox swam over once", place = HomesPlace.Heart, reach = 1.5f, make = (r, seed) =>
        {
            for (int i = 0; i < 6; i++) BoneSkin.Drum(r, new Vector3(0.05f * KitNoise.Hash(seed, i, 9897), -0.2f + 0.56f * i, 0.05f * KitNoise.Hash(seed, i, 9899)), 1.35f - 0.07f * i, 0.58f, seed + i, i == 1 ? BoneSkin.Moss : null);
            BoneParts.Slab(r, CityLooks.OldPlank, new Vector3(0f, 3.2f, 0f), new Vector3(1.9f, 0.09f, 1.9f), Quaternion.identity, KitPart.Plank);
            Mound(r, BoneSkin.DarkKelp, new Vector3(0f, 3.24f, 0f), new Vector3(1.6f, 1.15f, 1.6f), seed);
            r.Add(SolidShape.Round, CityLooks.Opening, new Vector3(0f, 3.55f, -0.74f), new Vector3(0.4f, 0.1f, 0.42f), Quaternion.Euler(80f, 0f, 0f));
            Goose(r, new Vector3(0.72f, 3.24f, -0.5f), 150f, seed);
        } },
    };

    static void Turned(KitRecipe r, float about)
    {
        foreach (var g in r.grown)
        {
            for (int i = 0; i < g.vertices.Count; i++)
                if (g.vertices[i].y > about - 0.05f) g.vertices[i] = new Vector3(-g.vertices[i].x, 2f * about - g.vertices[i].y - 0.1f + 0.35f, g.vertices[i].z);
            for (int i = 0; i < g.normals.Count; i++)
                if (g.vertices[i].y > 2.2f) g.normals[i] = new Vector3(-g.normals[i].x, -g.normals[i].y, g.normals[i].z);
        }
        for (int i = 0; i < r.near.Count; i++)
        {
            var s = r.near[i];
            if (s.at.y > about) r.near[i] = new KitSolid(s.shape, s.look, s.part, new Vector3(-s.at.x, 2f * about - s.at.y + 0.25f, s.at.z), s.size, s.turn, s.tris, s.course, s.bone);
        }
    }

    public override void Lay(HomesLaying l)
    {
        var laid = l.laid;
        int seed = laid.home.Seed;
        var stuff = CountryBoneKit.StuffOf(laid.home.island.recipe.biome.id);
        bool farm = laid.home.kind == HomesKind.Farmstead, village = laid.home.kind == HomesKind.Village;
        Vector2 shore = laid.landing, sea = laid.seaward, along = new(-sea.y, sea.x);
        Action<KitRecipe, int> Own(Action<KitRecipe, int> make) => (r, s) =>
        {
            make(r, s);
            CountryBoneKit.Restuffed(r, stuff);
        };
        if (laid.houses.Count == 0) return;
        l.taken.Add((laid.well, 1.6f, "the well", 0f));
        l.Put("the well", laid.well, HomesLaying.Heading(laid.well - laid.middle), Own(Well));
        if (laid.odd != null)
        {
            l.taken.Add((laid.oddAt, laid.odd.reach, laid.odd.name, 0f));
            var look = laid.odd.place == HomesPlace.Shore ? along : laid.byTheShore ? shore - laid.oddAt : sea;
            l.Put(laid.odd.name, laid.oddAt, HomesLaying.Heading(look), laid.odd.make);
        }
        var inland = shore - sea * 6.5f;
        l.Loose("the landing's lamp", inland + along * 2.6f, HomesLaying.Heading(sea) - 90f, 0.8f, Own((r, s) => Lamp(r, s, 4.6f)), false, true, 60);
        int boats = farm ? 1 : village ? 4 : 2 + (int)(1.9f * U(seed, 31, 9901));
        for (int k = 0; k < boats; k++)
        {
            float off = (k % 2 == 0 ? 1f : -1f) * (3.6f + 3.1f * (k / 2) + 0.8f * U(seed, k, 9903));
            var at = shore - sea * (3.6f + 2.2f * U(seed, k, 9905)) + along * off;
            l.Loose("a boat", at, HomesLaying.Heading(sea) + 16f * KitNoise.Hash(seed, k, 9907), 1.7f, Own((r, s) => SkinBoat(r, s, 5f + 1.2f * U(s, 1, 9909), true)), false, true, 40, 0.25f);
        }
        if (!farm)
        {
            var way = laid.ways.Where(w => w.line.Length > 2).OrderBy(w => w.line.Min(p => Vector2.Distance(p, shore - sea * 12f))).Select(w => w.line).FirstOrDefault();
            if (way != null)
            {
                int k = Enumerable.Range(1, way.Length - 2).OrderBy(i => Mathf.Abs(Vector2.Distance(way[i], shore) - 13f)).First();
                var facing = (way[k + 1] - way[k - 1]).normalized;
                bool clear = laid.houses.All(h => h.Outside(way[k]) > 2.6f);
                if (clear)
                {
                    var side = new Vector2(-facing.y, facing.x);
                    foreach (int s in new[] { -1, 1 }) l.taken.Add((way[k] + side * (s * 1.7f), 0.7f, "", 0f));
                    l.Put("the gate of true bone", way[k], HomesLaying.Heading(facing), (r, s) => Gate(r, s, 1.7f, village ? 5.4f : 4.6f));
                }
            }
            l.Loose("the common fire", laid.middle + (laid.middle - laid.well).normalized * 1.4f, 0f, 1.1f, Own(Fire), false, false, 60);
            var hearth = l.taken.LastOrDefault(t => t.what == "the common fire");
            if (hearth.what != null)
                for (int k = 0; k < (village ? 4 : 3); k++)
                {
                    float a = HomesLaying.Heading(laid.ground.Weather) + 75f * (k - 1);
                    l.Loose("a bench", hearth.at + IslandShape.Compass(a) * 2.7f, a, 0.75f, Own((r, s) => Bench(r, s, 2.1f)));
                }
        }
        else l.Loose("a bench", laid.houses[0].Door(this) + laid.houses[0].Across * 2.1f + laid.houses[0].front * 0.6f, HomesLaying.Heading(laid.houses[0].front), 0.6f, Own((r, s) => Bench(r, s, 1.9f)));
        string goods = HomesReason.Of(laid).good.shown;
        var market = farm ? laid.middle + (laid.byTheShore ? (shore - laid.middle).normalized : sea) * 7f : shore - sea * 15f + along * -3f;
        l.Loose("the stall", market, HomesLaying.Heading(farm ? laid.middle - market : sea) + (farm ? 180f : 0f), 1.45f, Own((r, s) => Stall(r, s, goods)), false, true, 60, 0.8f);
        for (int k = 0; k < (farm ? 1 : village ? 4 : 2); k++)
        {
            var at = farm ? laid.houses[0].Spot(-laid.houses[0].lot.wide, -2f) : shore - sea * (9f + 3f * (k % 2)) + along * (k % 2 == 0 ? 1f : -1f) * (7f + 4.5f * (k / 2));
            bool fish = k % 2 == 0;
            l.Long(fish ? "a fish rack" : "a kelp rack", at, HomesLaying.Heading(along), village ? 5.2f : 2.6f, 1.05f, Own((r, s) => Rack(r, s, village ? 5.2f : 2.6f, fish)));
        }
        foreach (var bed in laid.beds)
        {
            bool kale = bed.crop % 3 == 1;
            for (float b = -bed.deep * 0.5f + 0.6f; b < bed.deep * 0.5f - 0.3f; b += 0.95f)
                l.Put("a garden row", bed.Spot(0f, b), HomesLaying.Heading(bed.Up), (r, s) => Row(r, s, bed.wide - 0.8f, kale), level: bed.floor, near: true);
            Vector2 c0 = bed.Spot(-bed.wide * 0.5f - 0.35f, -bed.deep * 0.5f - 0.35f), c1 = bed.Spot(bed.wide * 0.5f + 0.35f, -bed.deep * 0.5f - 0.35f), c2 = bed.Spot(bed.wide * 0.5f + 0.35f, bed.deep * 0.5f + 0.35f), c3 = bed.Spot(-bed.wide * 0.5f - 0.35f, bed.deep * 0.5f + 0.35f);
            var gap = Vector2.Lerp(c0, c1, 0.35f);
            foreach (var (a, b) in new[] { (c0, gap), (Vector2.Lerp(c0, c1, 0.5f), c1), (c1, c2), (c2, c3), (c3, c0) }) l.Run("a rib fence", a, b, 1.9f, (r, s, to) => { Fence(r, s, to); CountryBoneKit.Restuffed(r, stuff); });
        }
        foreach (var h in laid.houses) Beside(l, h, Own);
        if (farm) Yarded(l, Own);
        int flocks = farm ? 1 : village ? 2 : 1;
        for (int k = 0; k < flocks; k++)
        {
            var from = laid.houses.FirstOrDefault(h => h.lot.form == "goose house") ?? laid.houses[^1];
            var at = k == 0 ? from.Spot(1.5f, from.lot.deep * 0.5f + 4f) : laid.well + IslandShape.Compass(200f * U(seed, k, 9911)) * 6f;
            for (int i = 0; i < 6; i++)
            {
                float a = 2.4f * i + seed;
                l.Loose("a goose", at + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (0.7f * Mathf.Sqrt(i + 1f)), 77f * i + seed, 0.3f, (r, s) => Goose(r, Vector3.zero, 0f, s), true, true, 8);
            }
        }
        if (laid.home.island.recipe.biome.id == "whalefall") HillBones(l);
        l.Loose("the thing to find", Hidden(laid), 40f, 0.45f, (r, s) => Find(r, s), true, false, 60);
        if (village) HomesJetty.Lay(l, CityLooks.OldPlank, CityLooks.WornPlank, BoneSkin.Grey, r => CountryBoneKit.Restuffed(r, stuff));
    }

    void Yarded(HomesLaying l, Func<Action<KitRecipe, int>, Action<KitRecipe, int>> own)
    {
        var laid = l.laid;
        int seed = laid.home.Seed;
        for (int k = 0; k < 3; k++)
        {
            var h = laid.houses[k % Mathf.Max(1, laid.houses.Count - laid.apart.Count)];
            var at = laid.middle + IslandShape.Compass(HomesLaying.Heading(h.at - laid.middle) + 60f + 100f * k) * (15f + 5f * U(seed, k, 9944));
            l.Loose("a haycock", at, 0f, 1.5f, own((r, s) =>
            {
                Mound(r, BoneParts.OldRye, Vector3.down * 0.05f, new Vector3(2.7f, 2.1f + 0.4f * U(s, 1, 9945), 2.7f), s);
                BoneSkin.Rod(r, BoneSkin.Grey, new Vector3(0f, 1.6f, 0f), new Vector3(0.08f, 3f, 0.05f), 0.07f, 0.05f);
            }), false, false, 40);
        }
        l.Loose("a sledge", laid.middle + laid.houses[0].Across * -5f, 70f, 1.1f, own((r, s) =>
        {
            foreach (int side in new[] { -1, 1 }) BoneSkin.Rib(r, new[] { new Vector3(side * 0.42f, 0.42f, -1.15f), new Vector3(side * 0.42f, 0.06f, -0.8f), new Vector3(side * 0.42f, 0.05f, 1f) }, 0.08f, 0.07f, s + side, BoneSkin.Honey, 0f, 5, 6);
            for (int i = 0; i < 5; i++) BoneParts.Slab(r, CityLooks.OldPlank, new Vector3(0f, 0.2f, -0.65f + 0.38f * i), new Vector3(1.02f, 0.05f, 0.28f), Quaternion.identity);
            BoneParts.Basket(r, new Vector3(0.1f, 0.22f, 0.5f), 0.55f, 0.4f, s, BoneParts.NewKelp);
        }), true, false, 40);
        l.Loose("the bird scarer", laid.beds.Count > 0 ? laid.beds[0].Spot(laid.beds[0].wide * 0.5f + 1.3f, 0f) : laid.middle + laid.seaward * 9f, HomesLaying.Heading(laid.seaward), 0.5f, own((r, s) =>
        {
            BoneSkin.Rod(r, BoneSkin.Grey, new Vector3(0f, -0.3f, 0f), new Vector3(0.05f, 1.75f, 0f), 0.08f, 0.06f);
            BoneSkin.Rod(r, BoneSkin.Grey, new Vector3(-0.75f, 1.32f, 0f), new Vector3(0.75f, 1.38f, 0f), 0.06f, 0.05f);
            foreach (bool back in new[] { false, true }) new Grown(r).Sheet(4, 3, (i, j) => new Vector3((i / 4f - 0.5f) * (1.3f - 0.25f * j), 1.4f - 0.32f * j, 0.09f * Mathf.Sin(i * 1.9f + j)), (_, _) => CityLooks.OldOchre, false, back);
            BoneSkin.Drum(r, new Vector3(0.05f, 1.66f, 0f), 0.32f, 0.3f, s, BoneSkin.Ivory);
        }), true, false, 20);
    }

    static void HillBones(HomesLaying l)
    {
        var laid = l.laid;
        int seed = laid.home.Seed;
        for (int row = 0; row < 2; row++)
        {
            float a = HomesLaying.Heading(laid.middle - laid.landing) + (row == 0 ? 38f : -44f) + 20f * U(seed, row, 9941);
            Vector2 from = laid.middle + IslandShape.Compass(a) * (34f + 8f * row), way = IslandShape.Compass(a + 90f + 25f * U(seed, row, 9943));
            for (int i = 0; i < 6; i++)
            {
                int k = i;
                l.Loose("bones of the hill", from + way * (3.4f * i), HomesLaying.Heading(way) + 90f, 0.6f, (r, s) =>
                {
                    float h = (6.5f - 1.6f * row) * (0.5f + 0.55f * Mathf.Sin(Mathf.PI * (k + 0.7f) / 6f));
                    BoneSkin.Rib(r, new[] { new Vector3(-0.1f, -0.8f, 0f), new Vector3(-0.25f, h * 0.4f, 0f), new Vector3(h * 0.12f, h * 0.76f, 0.15f), new Vector3(h * 0.42f, h, 0.3f) }, 0.36f, 0.12f, s, null, 0.35f, 6, 7);
                }, false, false, 4);
            }
        }
    }

    static Vector2 Hidden(HomesLaid laid)
    {
        var h = laid.houses.OrderByDescending(h => Vector2.Distance(h.at, laid.landing)).First();
        return h.Spot(h.lot.wide * 0.4f, -h.lot.deep * 0.5f - 1.6f);
    }

    static void Find(KitRecipe r, int seed)
    {
        BoneSkin.Drum(r, new Vector3(0f, -0.12f, 0f), 0.62f, 0.42f, seed, BoneSkin.Moss);
        new Grown(r).Sheet(10, 5, (i, j) =>
        {
            float a = 2f * Mathf.PI * i / 10f, b = Mathf.PI * j / 5f, k = 0.17f * (1f + 0.5f * Mathf.Cos(a));
            return new Vector3(Mathf.Sin(b) * Mathf.Cos(a) * k * 1.3f, 0.45f - 0.15f * Mathf.Cos(b), Mathf.Sin(b) * Mathf.Sin(a) * k);
        }, (_, _) => BoneSkin.Honey, true);
        BoneParts.Slab(r, BoneSkin.Ochre, new Vector3(0f, 0.32f, 0f), new Vector3(0.44f, 0.03f, 0.34f), Quaternion.Euler(0f, 20f, 0f));
    }

    void Beside(HomesLaying l, HomesHouse h, Func<Action<KitRecipe, int>, Action<KitRecipe, int>> own)
    {
        int seed = h.seed;
        float side = U(seed, 1, 9921) < 0.5f ? -1f : 1f, w = h.lot.wide * 0.5f, d = h.lot.deep * 0.5f, turn = HomesLaying.Heading(h.front);
        l.Loose("a peat stack", h.Spot(side * (w + 0.85f), d * 0.2f), turn + 90f, 0.65f, own(Peat), true, false, 10);
        string trade = h.lot.trade;
        if (trade is "fisher" or "net mender") l.Loose("nets", h.Spot(-side * (w + 1.1f), d * 0.6f), turn, 0.75f, own(BoneThings.Nets));
        else if (trade is "eel catcher") l.Loose("baskets", h.Spot(-side * (w + 1.1f), d * 0.6f), turn, 0.8f, own(BoneThings.Baskets));
        else if (trade is "hide scraper") l.Loose("hides", h.Spot(-side * (w + 1.4f), d * 0.4f), turn + 90f * side, 1f, own((r, s) => BoneHomes.Work(r, "hides", s)));
        else if (trade is "boat mender") l.Loose("a boat being made", h.Spot(-side * (w + 1.6f), d * 0.3f), turn, 1.2f, own((r, s) => BoneHomes.Work(r, "boat", s)));
        else if (h.lot.part == HomesPart.Home) l.Loose("pots", h.Spot(-side * (w + 0.8f), d * 0.7f), turn, 0.6f, own((r, s) => BoneThings.Pots(r, s, 3)), true, false, 10);
        if (h.lot.part != HomesPart.Home) return;
        if (U(seed, 2, 9923) < 0.7f) l.Loose("a drying line", h.Spot(side * 0.6f, -d - 2f), turn + 12f, 1.35f, own((r, s) => Line(r, s, U(s, 1, 9925) < 0.35f ? 0 : 1)), true, false, 14);
        Vector2 a = h.Spot(side * (w + 0.3f), -d - 0.1f), b = h.Spot(side * (w + 1.8f), -d - 3.4f), c = h.Spot(-side * w, -d - 4.2f);
        l.Run("a rib fence", a, b, 1.9f, (r, s, to) => own((q, t) => Fence(q, t, to))(r, s));
        l.Run("a rib fence", b, c, 1.9f, (r, s, to) => own((q, t) => Fence(q, t, to))(r, s));
    }
}
