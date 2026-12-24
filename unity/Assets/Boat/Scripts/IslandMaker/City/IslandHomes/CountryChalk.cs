using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The chalk people away from their city (HomesHand): shepherds, spinners and cider makers. Their cottage is the city's own row cottage standing by itself, lower, older, in their island's stone and straw (Stuff: flint and chalk on the downs, clay and grey straw on dry islands, rubble elsewhere), their forge, wash house and boat house open sheds with a hearth; between the houses a roofed well, sheep in a hurdle fold and loose on the green, a cart, straw stacks, dyed cloth on a line, low flint walls round the beds, small clinker boats, and the one odd thing of the place.
public sealed class CountryChalk : HomesHand
{
    public const string Cottage = "country chalk cottage", Byre = "country chalk byre";
    public static readonly string[] Kinds = { Cottage, Byre };

    const string White = ChalkParts.White, Flint = ChalkParts.Flint, Sarsen = ChalkParts.Sarsen, Oak = ChalkParts.Oak, Dark = ChalkParts.DarkOak, Grey = ChalkParts.GreyOak, Ash = ChalkParts.Ash, Straw = ChalkParts.Straw, OldStraw = ChalkParts.OldStraw, Wool = ChalkParts.Wool, Iron = ChalkParts.Iron, Linen = ChalkParts.Linen, Rope = ChalkParts.Rope;

    public override string People => "chalk";
    public override string Keeps => "Sheep";
    public override string Country => "the chalk people";
    public override (string name, string shown)[] Goods { get; } = new[] { ("cheese", "loaves"), ("spun wool", "cloth"), ("cider", "casks"), ("sheepskins", "cloth"), ("tallow candles", "lamps"), ("flint knives", "teeth") };
    public override string[] Finds { get; } = new[] { "a flint with a hole through it, hung where the wind takes it", "a small white horse cut in the turf behind the last house", "a sheep's bell with another island's mark" };
    public override PersonDress Dress => PersonDress.Coat;
    public override string[] Cloths { get; } = { CityLooks.Linen, CityLooks.BoneHide, CityLooks.Woad, CityLooks.OldOchre, CityLooks.Linen, CityLooks.DarkHide };
    public override PlaceGlow[] Glows { get; } = Array.Empty<PlaceGlow>();
    public override PlaceKit Kit { get; } = Kept(Kinds, Make);

    static float U(int seed, int k, int salt) => HomesHands.U(seed, k, salt);

    static string Stuff(string biome) => biome switch
    {
        "downs" => "bands",
        "thorn" or "salt" or "dryreef" or "glass" => "clay",
        _ => "rubble",
    };

    static void Restuffed(KitRecipe r, string stuff)
    {
        if (stuff == "bands")
        {
            CountryLooks.Turned(r, look => look == Straw ? CityLooks.HomeThatch : look == OldStraw ? CityLooks.HomeGrey : look);
            return;
        }
        bool clay = stuff == "clay";
        CountryLooks.Turned(r, look => look switch
        {
            Flint => clay ? CityLooks.Cob : CityLooks.Rubble,
            White => clay ? CityLooks.OldLimewash : CityLooks.Dulled,
            Sarsen => clay ? CityLooks.Rubble : CityLooks.Damp,
            Straw => clay ? CityLooks.HomeGrey : CityLooks.HomeThatch,
            OldStraw => clay ? CityLooks.HomeGrey : CityLooks.OldThatch,
            _ => look,
        });
    }

    static KitRecipe Make(SettlementBuilding h, Func<Vector2, float> below)
    {
        bool byre = h.kit == Byre;
        var own = new SettlementBuilding(h.at, h.front, h.wide, h.deep, h.floor, h.eaves, h.rise, h.wall == "clay" || h.wall == "rubble" ? U(h.seed, 1, 9971) < 0.5f ? "limed" : "flint" : U(h.seed, 1, 9971) < 0.4f ? "flint" : U(h.seed, 2, 9971) < 0.5f ? "bands" : "limed", h.roof, h.lean, h.chimney, h.seed, h.household, h.walling, byre ? ChalkQuarterKit.Shed : ChalkQuarterKit.Cottage);
        var made = ChalkQuarterKit.Make(own, below);
        lock (stuffed)
        {
            if (stuffed.Contains(made)) return made;
            Restuffed(made, h.wall);
            stuffed.Add(made);
        }
        return made;
    }

    static readonly HashSet<KitRecipe> stuffed = new();

    static readonly string[] trades = { "shepherd", "spinner", "shearer", "net maker", "thread seller", "sawyer", "rope walker", "lamp lighter", "trenail maker", "caulker", "horse scourer" };

    public override List<HomesLot> Lots(HomesKind kind, int homes, int seed)
    {
        var lots = new List<HomesLot>();
        HomesLot House(string trade, int k)
        {
            var l = new HomesLot { kit = Cottage, form = trade, trade = trade, wide = 6.4f + 1.1f * U(seed, k, 9973), deep = 5.6f + 0.5f * U(seed, k, 9975), high = 2.42f + 0.2f * U(seed, k, 9977), standing = U(seed, k, 9979) < 0.45f ? Standing.Low : Standing.Middle };
            HomesHands.Household(l, seed, k);
            return l;
        }
        HomesLot Shed(string what, HomesPart part, int k) => new() { kit = Byre, form = what, trade = what, part = part, wide = 5.6f + 1f * U(seed, k, 9981), deep = 5f + 0.5f * U(seed, k, 9983), high = 2.5f + 0.2f * U(seed, k, 9985) };
        var order = trades.OrderBy(t => U(seed, t.Length * 11 + t[1], 9987)).ToList();
        if (kind == HomesKind.Farmstead)
        {
            var main = House(U(seed, 0, 9989) < 0.6f ? "shepherd" : "shearer", 0);
            main.wide += 0.7f;
            main.grown = 2;
            main.children = Mathf.Max(1, main.children);
            main.old = 0;
            lots.Add(main);
            lots.Add(Shed("forge", HomesPart.Barn, 1));
            if (homes > 3)
            {
                lots.Add(House("spinner", 2));
                lots[^1].grown = lots[^1].children = 0;
                lots[^1].old = U(seed, 2, 9991) < 0.5f ? 2 : 1;
            }
            if (homes > 4) lots.Add(Shed("wash house", HomesPart.Store, 3));
            lots.Add(Shed(HomesLot.BoatHouse, HomesPart.Work, 4));
            return lots;
        }
        for (int k = 0; k < homes; k++) lots.Add(House(order[k % order.Count], k));
        lots.Insert(Mathf.Min(3, lots.Count), Shed(kind == HomesKind.Hamlet ? "wash house" : HomesLot.BoatHouse, HomesPart.Work, 20));
        if (kind == HomesKind.Village) lots.Add(Shed("forge", HomesPart.Barn, 21));
        return lots;
    }

    public override SettlementBuilding Building(HomesHouse h, int seed, string biome) => new(h.at, h.front, h.lot.wide, h.lot.deep, h.floor, h.lot.high, h.lot.kit == Byre ? 1.7f : 3.1f, Stuff(biome), ChalkParts.Straw, false, false, seed, new SettlementHousehold(h.lot.form == HomesLot.BoatHouse ? "tar house" : h.lot.form, h.lot.called, h.lot.part == HomesPart.Home, CottageTrade.Farmer, h.lot.standing, h.lot.People), VillageWalling.Rubble, h.lot.kit);

    public override float DoorOff(HomesHouse h) => h.lot.kit == Cottage ? -0.1f * h.lot.wide : 0f;

    public override KitRecipe Piece(string type, int seed)
    {
        var r = new KitRecipe("chalk", type, BuildingRole.Street, true, 1f, 1f, seed);
        r.Begin(KitPart.Plank, Oak);
        return r;
    }

    static void Box(KitRecipe r, string look, float x0, float y0, float z0, float x1, float y1, float z1) => r.Box(look, new Vector3(x0, y0, z0), new Vector3(x1, y1, z1));

    static void Bar(KitRecipe r, string look, Vector3 a, Vector3 b, float thick) => ChalkParts.Bar(r, look, a, b, thick, SolidShape.Box);

    static void Well(KitRecipe r, int seed)
    {
        for (int i = 0; i < 8; i++)
        {
            float a = 45f * i;
            r.Add(SolidShape.Box, i % 3 == 0 ? White : Flint, Quaternion.Euler(0f, a, 0f) * new Vector3(0f, 0.26f, 0.85f), new Vector3(0.78f, 1f, 0.34f), Quaternion.Euler(0f, a, 0f));
        }
        r.Add(SolidShape.Round, ChalkParts.Spring, new Vector3(0f, 0.35f, 0f), new Vector3(1.45f, 0.06f, 1.45f), Quaternion.identity);
        foreach (int s in new[] { -1, 1 }) Bar(r, Dark, new Vector3(s * 1.05f, -0.2f, 0f), new Vector3(s * 1.05f, 2.15f, 0f), 0.15f);
        ChalkParts.Bar(r, Ash, new Vector3(-1.15f, 1.5f, 0f), new Vector3(1.3f, 1.5f, 0f), 0.16f);
        ChalkParts.Bar(r, Rope, new Vector3(0.1f, 1.45f, 0.06f), new Vector3(0.1f, 0.95f, 0.06f), 0.04f);
        r.Add(SolidShape.Round, Oak, new Vector3(0.1f, 0.82f, 0.06f), new Vector3(0.32f, 0.32f, 0.32f), Quaternion.identity);
        foreach (int s in new[] { -1, 1 }) r.Add(SolidShape.Box, s < 0 ? Straw : OldStraw, new Vector3(0f, 2.42f, s * 0.42f), new Vector3(2.75f, 0.16f, 1.15f), Quaternion.Euler(s * 38f, 0f, 0f));
    }

    static void Lamp(KitRecipe r, int seed, float high)
    {
        Box(r, Sarsen, -0.28f, -0.4f, -0.28f, 0.28f, 0.45f, 0.28f);
        Box(r, White, -0.14f, 0.45f, -0.14f, 0.14f, 1.3f, 0.14f);
        Bar(r, Dark, new Vector3(0f, 1.2f, 0f), new Vector3(0f, high, 0f), 0.17f);
        Bar(r, Dark, new Vector3(0f, high - 0.14f, 0f), new Vector3(0f, high - 0.14f, -1f), 0.12f);
        Bar(r, Dark, new Vector3(0f, high - 0.85f, 0f), new Vector3(0f, high - 0.18f, -0.6f), 0.09f);
        r.Add(SolidShape.Pyramid, Straw, new Vector3(0f, high + 0.2f, -0.25f), new Vector3(0.85f, 0.55f, 1.7f), Quaternion.identity);
        ChalkParts.Lamp(r, new Vector3(0f, high - 0.18f, -0.85f), 0.4f, 1.6f);
    }

    static void Boat(KitRecipe r, int seed, float length) => Boat(r, seed, length, U(seed, 1, 9993) < 0.5f ? ChalkParts.Blue : Wool, Oak);

    public static void Boat(KitRecipe r, int seed, float length, string band, string side)
    {
        float half = length * 0.17f, deep = length * 0.13f + 0.12f;
        Vector3 P(int i, int j, float shrink)
        {
            float s = j / 8f * 2f - 1f, h = half * shrink * Mathf.Sqrt(Mathf.Max(0f, 1f - Mathf.Pow(Mathf.Abs(s), 2.4f))) * (s < 0f ? 1f - 0.2f * s * s : 1f), a = (i / 3f - 1f) * Mathf.PI * 0.5f, top = deep * (0.72f + 0.42f * s * s);
            return new Vector3(Mathf.Sin(a) * h, 0.22f + top - (top + deep * 0.3f * (1f - s * s)) * Mathf.Pow(Mathf.Max(0f, Mathf.Cos(a)), 0.7f), s * length * 0.5f);
        }
        var g = new Grown(r) { least = 0.1f };
        g.Sheet(6, 8, (i, j) => P(i, j, 1f), (i, _) => i is 0 or 5 ? band : side, false, true);
        g.Sheet(6, 8, (i, j) => P(i, j, 0.93f) + Vector3.up * 0.03f, (_, _) => Dark);
        foreach (float z in new[] { -0.2f, 0.04f, 0.26f }) r.Add(SolidShape.Box, Ash, new Vector3(0f, 0.22f + deep * 0.5f, length * z), new Vector3(half * 1.75f, 0.06f, 0.26f), Quaternion.identity);
        Bar(r, Ash, new Vector3(-0.15f, 0.3f + deep * 0.6f, -length * 0.36f), new Vector3(0.2f, 0.3f + deep * 0.62f, length * 0.3f), 0.06f);
        foreach (int s in new[] { -1, 1 }) Bar(r, Grey, new Vector3(s * half * 1.5f, -0.3f, 0.3f), new Vector3(s * half * 0.98f, 0.5f, 0.2f), 0.08f);
    }

    static void Bench(KitRecipe r)
    {
        foreach (float x in new[] { -0.75f, 0.35f }) Box(r, Sarsen, x, -0.2f, -0.2f, x + 0.4f, 0.4f, 0.2f);
        Box(r, Oak, -1f, 0.4f, -0.24f, 1f, 0.5f, 0.24f);
    }

    static void Fire(KitRecipe r, int seed)
    {
        for (int k = 0; k < 9; k++) r.Add(SolidShape.Dome, k % 3 == 0 ? White : Flint, new Vector3(0.68f * Mathf.Cos(0.698f * k), 0.08f, 0.68f * Mathf.Sin(0.698f * k)), new Vector3(0.38f, 0.32f, 0.34f), Quaternion.Euler(0f, 40f * k, 0f));
        ChalkThings.Fire(r, new Vector3(0f, 0.05f, 0f), seed, 1.5f);
        foreach (int s in new[] { -1, 1 }) Bar(r, Iron, new Vector3(s * 0.95f, -0.2f, 0f), new Vector3(s * 0.85f, 1.35f, 0f), 0.05f);
        Bar(r, Iron, new Vector3(-0.95f, 1.3f, 0f), new Vector3(0.95f, 1.3f, 0f), 0.05f);
        ChalkThings.Pot(r, new Vector3(0f, 0.62f, 0f), 0.5f);
        BoneSkin.Smoke(r, new Vector3(0f, 1.5f, 0f), 0.8f);
    }

    static void Stall(KitRecipe r, int seed, string goods)
    {
        Box(r, Oak, -1.15f, 0.82f, -0.42f, 1.15f, 0.9f, 0.42f);
        foreach (float x in new[] { -1f, 0.88f }) foreach (float z in new[] { -0.36f, 0.24f }) Box(r, Grey, x, -0.2f, z, x + 0.12f, 0.82f, z + 0.12f);
        for (int i = 0; i < 6; i++)
        {
            var at = new Vector3(-0.85f + 0.34f * i, 0.9f, 0.08f * KitNoise.Hash(seed, i, 9995));
            switch (goods)
            {
                case "loaves": r.Add(SolidShape.Round, i % 2 == 0 ? CityLooks.OchreBoard : Straw, at + Vector3.up * 0.09f, new Vector3(0.34f, 0.18f, 0.34f), Quaternion.identity); break;
                case "casks": ChalkParts.Barrel(r, at, 0.26f, 0.36f); break;
                case "lamps": r.Add(SolidShape.Round, Linen, at + Vector3.up * 0.16f, new Vector3(0.09f, 0.32f, 0.09f), Quaternion.identity); break;
                case "teeth": r.Add(SolidShape.Pyramid, Flint, at + Vector3.up * 0.04f, new Vector3(0.1f, 0.34f, 0.06f), Quaternion.Euler(78f, 40f * i, 0f)); break;
                default: r.Add(SolidShape.Dome, i % 3 == 0 ? ChalkParts.Blue : i % 3 == 1 ? Wool : ChalkParts.Rose, at + Vector3.up * 0.1f, new Vector3(0.3f, 0.22f, 0.4f), Quaternion.Euler(0f, 20f * i, 0f)); break;
            }
        }
        foreach (float x in new[] { -1.25f, 1.25f }) foreach (float z in new[] { -0.7f, 0.7f }) Bar(r, Dark, new Vector3(x, -0.3f, z), new Vector3(x, z > 0f ? 2.5f : 2.1f, z), 0.09f);
        foreach (int s in new[] { -1, 1 }) r.Add(SolidShape.Box, s < 0 ? ChalkParts.Blue : Linen, new Vector3(s * 0.7f, 2.33f, 0f), new Vector3(1.4f, 0.04f, 1.75f), Quaternion.Euler(-15f, 0f, 0f));
    }

    static void Stack(KitRecipe r, int seed)
    {
        float high = 1.5f + 0.4f * U(seed, 1, 9997);
        foreach (int i in new[] { 0, 1, 2 }) r.Add(SolidShape.Round, Sarsen, new Vector3(0.9f * Mathf.Cos(2.09f * i), 0.1f, 0.9f * Mathf.Sin(2.09f * i)), new Vector3(0.45f, 0.5f, 0.45f), Quaternion.identity);
        r.Add(SolidShape.Round, Straw, new Vector3(0f, 0.3f + high * 0.5f, 0f), new Vector3(2.7f, high, 2.7f), Quaternion.identity);
        r.Add(SolidShape.Cone, OldStraw, new Vector3(0f, 0.3f + high + 0.6f, 0f), new Vector3(3.1f, 1.3f, 3.1f), Quaternion.identity);
    }

    static void Hedge(KitRecipe r, int seed, Vector3 to)
    {
        float turn = Mathf.Atan2(-to.z, to.x) * Mathf.Rad2Deg, long_ = new Vector2(to.x, to.z).magnitude;
        for (int i = 0; i < 3; i++)
        {
            float t = (i + 0.5f) / 3f;
            r.Add(SolidShape.Box, i % 2 == 0 ? Flint : White, to * t + Vector3.up * (0.3f + 0.03f * KitNoise.Hash(seed, i, 9999)), new Vector3(long_ / 3f + 0.04f, 0.95f, 0.38f), Quaternion.Euler(0f, turn + 2f * KitNoise.Hash(seed, i, 9998), 0f));
        }
        r.Add(SolidShape.Box, Sarsen, to * 0.5f + Vector3.up * 0.8f, new Vector3(long_ + 0.05f, 0.12f, 0.46f), Quaternion.Euler(0f, turn, Mathf.Atan2(to.y, long_) * Mathf.Rad2Deg));
    }

    static void Row(KitRecipe r, int seed, float wide, int crop)
    {
        Box(r, CityLooks.EarthFloor, -wide * 0.5f, -0.05f, -0.24f, wide * 0.5f, 0.12f, 0.24f);
        for (float a = -wide * 0.5f + 0.3f; a < wide * 0.5f - 0.1f; a += crop == 1 ? 0.6f : 0.36f)
        {
            float high = crop == 1 ? 0.36f : 0.6f + 0.3f * U(seed, (int)(a * 9f), 10001);
            r.Add(crop == 1 ? SolidShape.Dome : SolidShape.Pyramid, crop == 1 ? ChalkParts.Greens : crop == 2 ? CityLooks.LeafDeep : Straw, new Vector3(a, high * 0.5f + 0.06f, 0f), new Vector3(crop == 1 ? 0.46f : 0.18f, high, crop == 1 ? 0.42f : 0.16f), Quaternion.Euler(0f, 60f * a, 0f));
        }
    }

    static void Line(KitRecipe r, int seed)
    {
        foreach (float x in new[] { -1.45f, 1.45f }) Bar(r, Ash, new Vector3(x, -0.3f, 0f), new Vector3(x * 1.02f, 2.1f, 0f), 0.08f);
        Bar(r, Rope, new Vector3(-1.45f, 2f, 0f), new Vector3(1.45f, 2f, 0f), 0.03f);
        string[] dyes = { ChalkParts.Blue, Linen, ChalkParts.Gold, ChalkParts.PaleBlue, Wool, ChalkParts.Rose };
        for (int k = 0; k < 3; k++) ChalkParts.Cloth(r, dyes[(seed + k * 2) % dyes.Length], new Vector3(-1.3f + 0.92f * k, 1.98f, 0f), new Vector3(-0.55f + 0.92f * k, 1.98f, 0f), 0.9f + 0.5f * U(seed, k, 10003), seed + k, 0.18f, 3, 0.05f);
    }

    static void Cart(KitRecipe r, int seed)
    {
        Box(r, Oak, -0.65f, 0.62f, -1.1f, 0.65f, 0.72f, 1.1f);
        foreach (float x in new[] { -0.65f, 0.6f }) Box(r, Grey, x, 0.72f, -1.1f, x + 0.05f, 1.05f, 1.1f);
        foreach (int s in new[] { -1, 1 })
        {
            r.Add(SolidShape.Round, Oak, new Vector3(s * 0.78f, 0.52f, 0f), new Vector3(1.05f, 0.1f, 1.05f), Quaternion.Euler(0f, 0f, 90f));
            Bar(r, Ash, new Vector3(s * 0.42f, 0.66f, 1f), new Vector3(s * 0.4f, 0.12f, 2.5f), 0.08f);
        }
        for (int i = 0; i < 3; i++) r.Add(SolidShape.Dome, i == 1 ? Straw : Wool, new Vector3(0.1f * KitNoise.Hash(seed, i, 10005), 0.98f, -0.65f + 0.6f * i), new Vector3(1.05f, 0.62f, 0.75f), Quaternion.identity);
    }

    public override HomesOdd Brow => Odd.First(o => o.name == "the little mill");

    public override IReadOnlyList<HomesOdd> Odd { get; } = new HomesOdd[]
    {
        new() { name = "the little mill", told = "a post mill no bigger than a cart, set up by a child who is now the oldest there: it grinds pepper, and tells the wind to every boat", place = HomesPlace.Height, high = 8.5f, reach = 2.1f, make = (r, seed) =>
        {
            foreach (int s in new[] { 0, 1 }) r.Add(SolidShape.Box, Dark, new Vector3(0f, 0.3f, 0f), new Vector3(3.4f, 0.24f, 0.26f), Quaternion.Euler(0f, 45f + 90f * s, 0f));
            ChalkParts.Bar(r, Dark, new Vector3(0f, -0.3f, 0f), new Vector3(0f, 3.6f, 0f), 0.36f);
            for (int i = 0; i < 4; i++) { var o = Quaternion.Euler(0f, 45f + 90f * i, 0f) * Vector3.forward; Bar(r, Dark, o * 1.5f + Vector3.up * 0.35f, Vector3.up * 2.2f + o * 0.15f, 0.14f); }
            Box(r, Linen, -0.85f, 3.2f, -1.05f, 0.85f, 5.4f, 1.05f);
            r.Add(SolidShape.Prism, Straw, new Vector3(0f, 5.85f, 0f), new Vector3(2f, 0.95f, 2.4f), Quaternion.identity);
            for (int i = 0; i < 4; i++)
            {
                var by = Quaternion.Euler(0f, 0f, 24f + 90f * i);
                Bar(r, Ash, new Vector3(0f, 5f, -1.3f), new Vector3(0f, 5f, -1.3f) + by * new Vector3(0f, 3.3f, 0f), 0.11f);
                r.Add(SolidShape.Box, i % 2 == 0 ? Linen : ChalkParts.Blue, new Vector3(0f, 5f, -1.34f) + by * new Vector3(0.36f, 1.95f, 0f), new Vector3(0.68f, 2.5f, 0.03f), by * Quaternion.Euler(0f, 12f, 0f));
            }
            ChalkParts.Bar(r, Dark, new Vector3(0f, 5f, -1f), new Vector3(0f, 5f, -1.45f), 0.2f);
        } },
        new() { name = "the promise stone", told = "a stone taller than a man with a hole through it: two who make a bargain shake hands through the hole, and it has never been broken", place = HomesPlace.Height, high = 3.4f, reach = 1.5f, make = (r, seed) =>
        {
            foreach (int s in new[] { -1, 1 }) r.Add(SolidShape.Box, Sarsen, new Vector3(s * 0.62f, 1.3f, 0f), new Vector3(0.7f, 3.5f, 0.62f), Quaternion.Euler(0f, 0f, -4f * s));
            r.Add(SolidShape.Box, Sarsen, new Vector3(0f, 0.35f, 0f), new Vector3(1f, 1.7f, 0.58f), Quaternion.identity);
            r.Add(SolidShape.Dome, Sarsen, new Vector3(0f, 2.95f, 0f), new Vector3(1.95f, 1.1f, 0.64f), Quaternion.Euler(0f, 0f, 5f));
            r.Add(SolidShape.Box, Sarsen, new Vector3(0f, 2.3f, 0f), new Vector3(0.9f, 0.7f, 0.58f), Quaternion.identity);
            for (int i = 0; i < 5; i++) r.Add(SolidShape.Dome, i % 2 == 0 ? White : Flint, new Vector3(1.1f * Mathf.Cos(1.26f * i), 0.06f, 0.95f * Mathf.Sin(1.26f * i)), new Vector3(0.3f, 0.24f, 0.28f), Quaternion.identity);
            ChalkParts.Cloth(r, ChalkParts.Blue, new Vector3(-0.85f, 2.35f, -0.36f), new Vector3(-0.45f, 2.4f, -0.36f), 0.8f, seed, 0.12f, 2, 0f);
        } },
        new() { name = "the mast on the green", told = "the mast of the only ship ever ordered from here, and never paid for; ribbons go up it at every wedding", place = HomesPlace.Heart, high = 12f, reach = 1.4f, make = (r, seed) =>
        {
            Box(r, Oak, -0.5f, -0.2f, -0.5f, 0.5f, 0.5f, 0.5f);
            for (int i = 0; i < 4; i++) { var o = Quaternion.Euler(0f, 90f * i, 0f) * Vector3.forward; Bar(r, Oak, o * 1.15f + Vector3.down * 0.1f, Vector3.up * 1.3f, 0.12f); }
            ChalkParts.Bar(r, Ash, new Vector3(0f, 0f, 0f), new Vector3(0.12f, 11.6f, 0f), 0.26f);
            Bar(r, Ash, new Vector3(-1.5f, 8.7f, 0f), new Vector3(1.7f, 8.8f, 0f), 0.11f);
            string[] dyes = { ChalkParts.Blue, ChalkParts.Gold, Linen, ChalkParts.Rose, ChalkParts.PaleBlue };
            for (int i = 0; i < 5; i++) ChalkParts.Cloth(r, dyes[i], new Vector3(-1.4f + 0.66f * i, 8.68f, 0f), new Vector3(-1.12f + 0.66f * i, 8.7f, 0f), 2.4f + 1.5f * U(seed, i, 10007), seed + i, 0.4f, 1, 0f);
            ChalkParts.Cloth(r, ChalkParts.Blue, new Vector3(0.12f, 11.5f, 0f), new Vector3(1.3f, 11.4f, 0.1f), 0.5f, seed, 0.2f, 3, 0f);
        } },
        new() { name = "the fog bell", told = "a ship's bell on a gallows by the water: rung by whoever wakes first in a fog, and answered, some mornings, from where no island is", place = HomesPlace.Shore, high = 3.6f, reach = 1.4f, make = (r, seed) =>
        {
            foreach (int s in new[] { -1, 1 }) { Bar(r, Dark, new Vector3(s * 0.95f, -0.4f, 0f), new Vector3(s * 0.8f, 3f, 0f), 0.2f); Bar(r, Dark, new Vector3(s * 0.95f, -0.2f, 0.9f), new Vector3(s * 0.85f, 1.8f, 0f), 0.12f); }
            Box(r, Dark, -1.2f, 2.95f, -0.12f, 1.2f, 3.18f, 0.12f);
            foreach (int s in new[] { -1, 1 }) r.Add(SolidShape.Box, Straw, new Vector3(0f, 3.4f, s * 0.3f), new Vector3(2.7f, 0.12f, 0.8f), Quaternion.Euler(s * 36f, 0f, 0f));
            r.Add(SolidShape.Round, CityLooks.OchreBoard, new Vector3(0f, 2.45f, 0f), new Vector3(0.5f, 0.55f, 0.5f), Quaternion.identity);
            r.Add(SolidShape.Round, CityLooks.OchreBoard, new Vector3(0f, 2.17f, 0f), new Vector3(0.72f, 0.12f, 0.72f), Quaternion.identity);
            Bar(r, Rope, new Vector3(0f, 2.1f, 0f), new Vector3(0.05f, 1.1f, 0f), 0.04f);
        } },
        new() { name = "the bee wall", told = "nine straw hives in the holes of an old wall: they are told of every birth and every death, before anybody else", place = HomesPlace.Heart, high = 2f, reach = 2.2f, make = (r, seed) =>
        {
            Box(r, Flint, -2.1f, -0.3f, -0.3f, 2.1f, 0.62f, 0.4f);
            Box(r, Flint, -2.1f, 0.62f, 0.2f, 2.1f, 1.75f, 0.4f);
            for (int i = 0; i <= 4; i++) Box(r, White, -2.1f + 0.985f * i, 0.62f, -0.3f, -1.84f + 0.985f * i, 1.6f, 0.2f);
            Box(r, Sarsen, -2.2f, 1.6f, -0.36f, 2.2f, 1.78f, 0.46f);
            for (int i = 0; i < 4; i++) { r.Add(SolidShape.Dome, i % 2 == 0 ? Straw : OldStraw, new Vector3(-1.48f + 0.985f * i, 0.9f, -0.06f), new Vector3(0.56f, 0.62f, 0.5f), Quaternion.identity); r.Add(SolidShape.Box, CityLooks.Opening, new Vector3(-1.48f + 0.985f * i, 0.68f, -0.31f), new Vector3(0.14f, 0.07f, 0.03f), Quaternion.identity); }
        } },
    };

    public override bool Marked => true;

    public override void Mark(KitRecipe r, int seed)
    {
        r.Begin(KitPart.Wall, CityLooks.Limewash);
        for (int k = 0; k < 4; k++)
        {
            float wide = 3.5f - 0.6f * k, high = HomesBrow.High * 0.25f;
            r.Add(SolidShape.Box, k == 3 ? CityLooks.Tarred : CityLooks.Limewash, new Vector3(0f, high * (k + 0.5f) - 0.2f, 0f), new Vector3(wide, high + 0.05f, wide), Quaternion.Euler(0f, 4f * k, 0f));
        }
    }

    public override void Lay(HomesLaying l)
    {
        var laid = l.laid;
        if (laid.houses.Count == 0) return;
        int seed = laid.home.Seed;
        string stuff = Stuff(laid.home.island.recipe.biome.id);
        bool farm = laid.home.kind == HomesKind.Farmstead, village = laid.home.kind == HomesKind.Village;
        Vector2 shore = laid.landing, sea = laid.seaward, along = new(-sea.y, sea.x);
        Action<KitRecipe, int> Own(Action<KitRecipe, int> make) => (r, s) =>
        {
            make(r, s);
            Restuffed(r, stuff);
        };
        l.taken.Add((laid.well, 1.5f, "the well", 0f));
        l.Put("the well", laid.well, HomesLaying.Heading(laid.well - laid.middle), Own(Well));
        if (laid.odd != null)
        {
            l.taken.Add((laid.oddAt, laid.odd.reach, laid.odd.name, 0f));
            l.Put(laid.odd.name, laid.oddAt, HomesLaying.Heading(laid.odd.place == HomesPlace.Heart ? laid.oddAt - laid.middle : -sea), Own(laid.odd.make));
        }
        l.Loose("the landing's lamp", shore - sea * 6.5f + along * 2.6f, HomesLaying.Heading(sea) + 180f, 0.7f, Own((r, s) => Lamp(r, s, 4.4f)), false, true, 60);
        int boats = farm ? 1 : village ? 4 : 2 + (int)(1.9f * U(seed, 31, 10011));
        for (int k = 0; k < boats; k++)
        {
            float off = (k % 2 == 0 ? 1f : -1f) * (3.6f + 3.1f * (k / 2) + 0.8f * U(seed, k, 10013));
            l.Loose("a boat", shore - sea * (3.6f + 2.2f * U(seed, k, 10015)) + along * off, HomesLaying.Heading(sea) + 16f * KitNoise.Hash(seed, k, 10017), 1.7f, Own((r, s) => Boat(r, s, 4.6f + 1.2f * U(s, 1, 10019))), false, true, 40, 0.25f);
        }
        if (!farm)
        {
            l.Loose("the common fire", laid.middle + (laid.middle - laid.well).normalized * 1.4f, 0f, 1.1f, Own(Fire), false, false, 60);
            var hearth = l.taken.LastOrDefault(t => t.what == "the common fire");
            if (hearth.what != null)
                for (int k = 0; k < (village ? 4 : 3); k++)
                {
                    float a = HomesLaying.Heading(laid.ground.Weather) + 75f * (k - 1);
                    l.Loose("a bench", hearth.at + IslandShape.Compass(a) * 2.8f, a, 0.75f, Own((r, _) => Bench(r)));
                }
        }
        else l.Loose("a bench", laid.houses[0].Door(this) - laid.houses[0].Across * 2.2f + laid.houses[0].front * 0.7f, HomesLaying.Heading(laid.houses[0].front), 0.6f, Own((r, _) => Bench(r)));
        string goods = HomesReason.Of(laid).good.shown;
        var market = farm ? laid.middle + (laid.byTheShore ? (shore - laid.middle).normalized : sea) * 7f : shore - sea * 15f + along * -3f;
        l.Loose("the stall", market, HomesLaying.Heading(farm ? laid.middle - market : sea) + (farm ? 180f : 0f), 1.45f, Own((r, s) => Stall(r, s, goods)), false, true, 60, 0.8f);
        foreach (var bed in laid.beds)
        {
            for (float b = -bed.deep * 0.5f + 0.6f; b < bed.deep * 0.5f - 0.3f; b += 0.95f) l.Put("a garden row", bed.Spot(0f, b), HomesLaying.Heading(bed.Up), (r, s) => Row(r, s, bed.wide - 0.8f, bed.crop % 3), level: bed.floor, near: true);
            Vector2 c0 = bed.Spot(-bed.wide * 0.5f - 0.35f, -bed.deep * 0.5f - 0.35f), c1 = bed.Spot(bed.wide * 0.5f + 0.35f, -bed.deep * 0.5f - 0.35f), c2 = bed.Spot(bed.wide * 0.5f + 0.35f, bed.deep * 0.5f + 0.35f), c3 = bed.Spot(-bed.wide * 0.5f - 0.35f, bed.deep * 0.5f + 0.35f);
            foreach (var (a, b) in new[] { (c0, Vector2.Lerp(c0, c1, 0.35f)), (Vector2.Lerp(c0, c1, 0.5f), c1), (c1, c2), (c2, c3), (c3, c0) }) l.Run("a low wall", a, b, 2.1f, (r, s, to) => { Hedge(r, s, to); Restuffed(r, stuff); }, 0.3f);
        }
        var byre = laid.houses.FirstOrDefault(h => h.lot.part == HomesPart.Barn) ?? laid.houses[^1];
        l.Loose("the fold", byre.Spot(byre.lot.wide * 0.5f + 3.4f, 0.5f), HomesLaying.Heading(byre.front), 2.3f, Own((r, s) =>
        {
            BoneHomes.Set(r, new Vector3(-1.7f, 0f, -1.6f), 0f, p => ChalkThings.Hurdles(p, 3.4f, 3.2f, 0.95f), false);
            for (int k = 0; k < 4; k++) ChalkQuarterWorks.Sheep(r, new Vector3(-0.9f + 0.75f * (k % 3), 0f, -0.75f + 1.3f * (k / 2) + 0.2f * (k % 2)), 70f * k + s % 90, k);
        }), false, false, 90);
        for (int k = 0; k < (farm ? 7 : 6); k++)
        {
            float a = 137.5f * k + seed % 360, off = 9f + 2.1f * k;
            l.Loose("a sheep", laid.middle + IslandShape.Compass(a) * off, 77f * k + seed % 97, 0.5f, Own((r, s) => ChalkQuarterWorks.Sheep(r, Vector3.zero, 0f, s)), true, false, 12, 1f);
        }
        l.Loose("a cart", byre.Spot(-byre.lot.wide * 0.5f - 1.6f, byre.lot.deep * 0.5f + 1f), HomesLaying.Heading(byre.front) + 25f, 1.4f, Own(Cart), false, true, 40);
        for (int k = 0; k < (farm ? 3 : 1); k++) l.Loose("a straw stack", laid.middle + IslandShape.Compass(HomesLaying.Heading(byre.at - laid.middle) + 50f + 90f * k) * (15f + 4f * U(seed, k, 10021)), 0f, 1.7f, Own(Stack), false, false, 50);
        foreach (var h in laid.houses) Beside(l, h, Own);
        var last = laid.houses.OrderByDescending(h => Vector2.Distance(h.at, laid.landing)).First();
        l.Loose("the thing to find", last.Spot(last.lot.wide * 0.4f, -last.lot.deep * 0.5f - 1.6f), 40f, 0.45f, Own((r, _) =>
        {
            Bar(r, Ash, new Vector3(0f, -0.2f, 0f), new Vector3(0.08f, 1.5f, 0f), 0.06f);
            Bar(r, Rope, new Vector3(0.08f, 1.48f, 0f), new Vector3(0.16f, 1.1f, 0f), 0.02f);
            foreach (int s in new[] { -1, 1 }) r.Add(SolidShape.Box, ChalkParts.Flint, new Vector3(0.16f + s * 0.09f, 0.98f, 0f), new Vector3(0.1f, 0.26f, 0.09f), Quaternion.Euler(0f, 0f, 12f * s));
        }), true, false, 60);
        if (village) HomesJetty.Lay(l, Oak, Grey, Dark);
    }

    void Beside(HomesLaying l, HomesHouse h, Func<Action<KitRecipe, int>, Action<KitRecipe, int>> own)
    {
        int seed = h.seed;
        float side = U(seed, 1, 10031) < 0.5f ? -1f : 1f, w = h.lot.wide * 0.5f, d = h.lot.deep * 0.5f, turn = HomesLaying.Heading(h.front);
        if (h.lot.part != HomesPart.Home) return;
        l.Loose("a wood pile", h.Spot(side * (w + 0.7f), 0f), turn + 90f, 0.6f, own((r, s) =>
        {
            for (int layer = 0; layer < 3; layer++)
                for (int i = 0; i < 4 - layer; i++) r.Add(SolidShape.Round, (i + layer) % 2 == 0 ? Oak : Grey, new Vector3((i - (3 - layer) * 0.5f) * 0.3f, 0.12f + 0.25f * layer, 0f), new Vector3(0.28f, 0.95f, 0.28f), Quaternion.Euler(90f, 0f, 0f));
        }), true, false, 10);
        if (h.lot.trade is "net maker") l.Loose("nets", h.Spot(-side * (w + 1.1f), d * 0.6f), turn, 0.75f, own(BoneThings.Nets));
        else l.Loose("barrels", h.Spot(-side * (w + 0.7f), d * 0.7f), turn, 0.55f, own((r, s) =>
        {
            ChalkParts.Barrel(r, new Vector3(-0.22f, -0.03f, 0f), 0.48f, 0.66f);
            ChalkParts.Basket(r, new Vector3(0.32f, 0f, 0.12f), 0.42f, 0.34f, s % 2 == 0 ? Wool : ChalkParts.Greens);
        }), true, false, 10);
        if (U(seed, 2, 10033) < 0.75f) l.Loose("a drying line", h.Spot(side * 0.6f, -d - 2.2f), turn + 12f, 1.4f, own(Line), true, false, 14);
        Vector2 a = h.Spot(side * (w + 0.5f), -d - 0.2f), b = h.Spot(side * (w + 1.9f), -d - 3.6f), c = h.Spot(-side * w * 0.4f, -d - 4.4f);
        l.Run("a low wall", a, b, 2.1f, (r, s, to) => own((q, t) => Hedge(q, t, to))(r, s), 0.3f);
        l.Run("a low wall", b, c, 2.1f, (r, s, to) => own((q, t) => Hedge(q, t, to))(r, s), 0.3f);
        if (U(seed, 3, 10035) < 0.8f) l.Loose("a bush by the door", h.Spot(side * w * 0.72f, d + 0.5f), 0f, 0.4f, (r, s) => ChalkParts.Bush(r, Vector3.zero, new Vector3(0.9f, 1f, 0.7f), s, true), true, false, 4);
    }
}
