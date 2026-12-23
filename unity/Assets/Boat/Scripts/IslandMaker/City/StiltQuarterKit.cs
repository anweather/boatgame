using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The kinds of building of the stilt city's landing quarter (docs/design/cities/stilt/architecture.md; the study, docs/design/studies/city-from-ground/quarters/stilt/kinds.md), each a building kit recipe made from the settlement plan's building and the mud under it, beside the old StiltKit and using only its furniture: the stilt house (gable or long side to the boardwalk, low or a flight higher, its porch, its back deck with a ladder to the water; the inn is its widest), the raft hut (a low nipa hut on a raft of logs that floats or lies on the mud), the stilt store (two storeys on shell-collared stilts, its gable and hoist to the water), the market shop (one kind in four trades: the honey seller's spire, the tanner's roof on poles hung with red cloth, the crab seller's open shed with its pen, the fishmonger's long awning), the water market (awnings over the low deck) and the tide temple (a great round hat of nipa on the tallest stilts, a second small one over the mark keepers' lookout). The front, z = 0, is the side on the boardwalk; y = 0 is the building's own floor, h.floor over the sea at high water.
public static class StiltQuarterKit
{
    public const string Id = "stilt", House = "stilt house", Raft = "raft hut", Store = "stilt store", Shop = "market shop", WaterMarket = "water market", Temple = "tide temple";
    public static readonly string[] Kinds = { House, Raft, Store, Shop, WaterMarket, Temple };
    public const string Honey = "honey seller", Tanner = "tanner", Crab = "crab seller", Fishmonger = "fishmonger", Inn = "inn";
    public const float FloorTop = 0f, DoorHigh = 2.02f, TallStep = 0.75f, LowStep = 0.16f, StepRun = 0.95f, LookoutUp = 7.9f, TempleDeep = 21f;

    const string Mangrove = StiltParts.Mangrove, Black = StiltParts.Black, Nipa = StiltParts.Nipa, Mud = StiltParts.Mud, Shell = StiltParts.Shell, Tannin = StiltParts.Tannin, Wax = StiltParts.Wax, Mat = StiltParts.Mat;

    static float U(int seed, int k, int salt) => StiltParts.U(seed, k, salt);

    public static bool Tall(SettlementBuilding h) => h.kit == House && h.eaves > 2.5f;

    public static bool SideOn(SettlementBuilding h) => h.sideOn;

    public static KitRecipe Make(SettlementBuilding h, Func<Vector2, float> below = null)
    {
        var role = h.kit switch { Temple => BuildingRole.Great, House => BuildingRole.House, Raft => BuildingRole.PoorHouse, _ => BuildingRole.Works };
        var r = new KitRecipe(Id, h.kit, role, h.kit is WaterMarket or Temple, h.wide, h.deep, h.seed) { floor = FloorTop };
        float sea = -h.floor;
        below ??= _ => sea - 0.6f;
        switch (h.kit)
        {
            case House: HouseOf(r, h, below, sea); break;
            case Raft: RaftOf(r, h, below, sea); break;
            case Store: StoreOf(r, h, below, sea); break;
            case Shop: ShopOf(r, h, below, sea); break;
            case WaterMarket: MarketOf(r, h, below, sea); break;
            case Temple: TempleOf(r, h, below, sea); break;
            default: throw new ArgumentException($"the stilt quarter has no kind {h.kit}: one of {string.Join(", ", Kinds)}");
        }
        return r;
    }

    public static string[] Features(SettlementBuilding h)
    {
        string With(bool has, string what) => (has ? "+" : "-") + what;
        return new[] { h.household.use, With(Tall(h), "tall"), With(SideOn(h), "side on"), With(h.wide > 5.6f, "wide"), h.wall, h.roof, h.household.standing.ToString(), With(h.mirrored, "mirrored") };
    }

    public static string Said(SettlementBuilding h)
    {
        if (h.kit != House) return h.household.name;
        string wall = h.wall == Mud ? "bare mud walls" : h.wall == CityLooks.Limewash ? "fresh limed walls" : "old limed walls";
        return $"{h.household.name}: {(Tall(h) ? "a flight up" : "low")}, {(SideOn(h) ? "long side" : "gable")} to the boardwalk, {wall}";
    }

    static void Steps(KitRecipe r, float x0, float x1, float z0, float z1, float from)
    {
        r.Begin(KitPart.Stair, Black);
        int n = Mathf.Max(2, Mathf.CeilToInt(-from / 0.19f));
        for (int k = 1; k < n; k++)
        {
            float y = Mathf.Lerp(from, 0f, (float)k / n), a = Mathf.Lerp(z0, z1, (k - 1f) / (n - 1f)), b = Mathf.Lerp(z0, z1, k / (n - 1f));
            r.Box(StiltParts.BoardLook(r.seed, k, 0.5f), new Vector3(x0, y - 0.09f, a - 0.03f), new Vector3(x1, y, b));
        }
        foreach (float x in new[] { x0 - 0.04f, x1 + 0.04f }) StiltParts.Slat(r, Mangrove, new Vector3(x, from - 0.05f, z0), new Vector3(x, -0.05f, z1), 0.07f, 0.24f, Vector3.right);
    }

    static void Entered(KitRecipe r, float x0, float z0, float x1, float z1, float door, float wide, float high, float face)
    {
        const float t = 0.07f;
        float b = KitRecipe.Body + 0.05f, leaf = 0.12f;
        r.Door(door, wide, high, face, FloorTop);
        r.Threshold(new Vector3(door - wide * 0.5f + 0.06f, FloorTop, face), new Vector3(door + wide * 0.5f - 0.06f, FloorTop + high - 0.08f, z0 + t + leaf + b), face);
        r.Room(new Vector3(x0 + t + b, FloorTop, z0 + t + leaf + b), new Vector3(x1 - t - b, FloorTop + high, z1 - t - b));
    }

    static void Hang(KitRecipe r, float door, float wide, float high, float wall) => TimberParts.Hang(r, U(r.seed, 9, 6101) < 0.5f ? Black : CityLooks.WornPlank, door, wall + 0.07f + 0.01f + TimberParts.LeafThick, wide, high, FloorTop, wall - 0.07f, 1, false);

    static void Floored(KitRecipe r, float x0, float z0, float x1, float z1)
    {
        r.Within = true;
        r.Begin(KitPart.Floor, CityLooks.WornPlank);
        int n = Mathf.Max(2, Mathf.RoundToInt((x1 - x0) / 0.21f));
        for (int k = 0; k < n; k++)
        {
            float pick = U(r.seed, k, 6105);
            r.Box(pick < 0.84f ? CityLooks.WornPlank : CityLooks.OldPlank, new Vector3(Mathf.Lerp(x0, x1, (float)k / n) + (k > 0 ? 0.004f : 0f), FloorTop, z0), new Vector3(Mathf.Lerp(x0, x1, (k + 1f) / n) - (k < n - 1 ? 0.004f : 0f), FloorTop + 0.012f + 0.005f * U(r.seed, k, 6107), z1));
        }
        r.Within = false;
    }

    public static float RaftDoor(SettlementBuilding h) => 0.075f;

    static KitRecipe Piece(string name) => KitBuildings.Furniture(Id, name);

    const float OverTheDoor = 0.62f, WalkedUnder = 1.8f, SkirtDrop = 0.42f;

    static void HouseOf(KitRecipe r, SettlementBuilding h, Func<Vector2, float> below, float sea)
    {
        bool tall = Tall(h), side = SideOn(h), inn = h.household.use == Inn, rich = h.household.standing == Standing.High, poor = h.household.standing == Standing.Low;
        int seed = h.seed;
        float w = h.wide, d = h.deep, z0 = tall ? StepRun : 0f, step = tall ? TallStep : LowStep, porch = inn ? 2.3f : side ? 1.5f : 1.75f, ledge = 1.05f;
        float x0 = 0.35f, x1 = w - 0.35f, zf = z0 + porch, zb = d - ledge, top = h.eaves, mid = w * 0.5f;
        float door = inn ? mid : w * (U(seed, 1, 6111) < 0.34f ? 0.32f : U(seed, 1, 6111) < 0.67f ? 0.5f : 0.67f), wide = inn ? 1.25f : 0.98f;
        StiltParts.Under(r, 0.05f, z0 + 0.05f, w - 0.05f, d, 0f, below, sea, seed, 2.5f, 0.22f, false, 0.45f);
        StiltParts.Deck(r, 0f, z0, w, d, 0f, true, seed, 0.14f);
        if (tall) Steps(r, door - 0.62f, door + 0.62f, 0.02f, z0, -step);
        else StiltParts.Slat(r, Black, new Vector3(0f, -0.2f, 0.04f), new Vector3(w, -0.2f, 0.04f), 0.08f, 0.24f, Vector3.forward);

        var entry = new StiltParts.Hole(door, 0f, wide, Mathf.Min(DoorHigh, top - 0.42f));
        var front = new List<StiltParts.Hole> { entry };
        var windows = new List<(int wall, StiltParts.Hole hole)>();
        float left = door - wide * 0.5f - x0, right = x1 - door - wide * 0.5f;
        if (left > 1.5f) front.Add(new StiltParts.Hole(inn ? x0 + left * 0.5f : x0 + 0.2f + 0.5f * Mathf.Min(1f, left - 0.8f), 0.85f, Mathf.Min(1f, left - 0.8f), 0.85f));
        if (right > 1.5f) front.Add(new StiltParts.Hole(inn ? x1 - right * 0.5f : x1 - 0.2f - 0.5f * Mathf.Min(1f, right - 0.8f), 0.85f, Mathf.Min(1f, right - 0.8f), 0.85f));
        if (inn)
        {
            front.Add(new StiltParts.Hole(x0 + left * 0.24f, 0.85f, 1f, 0.85f));
            front.Add(new StiltParts.Hole(x1 - right * 0.24f, 0.85f, 1f, 0.85f));
        }
        foreach (var p in front.Skip(1)) windows.Add((StiltRoom.Front, p));
        float worn = poor ? 0f : rich ? 0.22f : 0.45f;
        StiltParts.Daubed(r, true, x0, x1, zf, -1, 0f, top, h.wall, worn, front, seed + 1);
        StiltParts.Framed(r, true, zf, -1, entry, false, 0f, seed);
        foreach (var p in front.Skip(1)) StiltParts.Framed(r, true, zf, -1, p, true, 20f + 45f * U(seed, (int)(p.x * 10f), 6113), seed + 3);
        var back = new List<StiltParts.Hole> { new(mid + (door < mid ? 0.7f : -0.7f), 0.03f, 0.95f, entry.high) };
        StiltParts.Daubed(r, true, x0, x1, zb, 1, 0f, top, h.wall, worn, back, seed + 2);
        StiltParts.Framed(r, true, zb, 1, back[0], false, 0f, seed);
        StiltParts.Slat(r, Black, new Vector3(back[0].x - 0.08f, 0.02f, zb + 0.02f), new Vector3(back[0].x + back[0].wide + 0.08f, 0.02f, zb + 0.02f), 0.3f, 0.08f, Vector3.up);
        bool aside = U(seed, 8, 6127) < 0.6f;
        for (int k = 0; k < 5; k++)
        {
            float each = aside ? 0.1f : 0.226f, x = back[0].Middle + (aside ? door < mid ? 0.56f - each * k : -0.56f + each * k : each * (k - 2)), swing = 0.02f * (k % 2);
            StiltParts.Slat(r, Tannin, new Vector3(x, entry.high + 0.08f, zb + 0.18f + swing), new Vector3(x, 0.05f, zb + 0.19f + swing + (aside ? 0.03f * (k % 3) : 0f)), each * 1.12f, 0.03f, Vector3.forward);
        }
        for (int s = 0; s < 2; s++)
        {
            float x = s == 0 ? x0 : x1, len = zb - zf;
            var holes = new List<StiltParts.Hole>();
            int panes = len > 5.4f ? 2 : 1;
            for (int i = 0; i < panes; i++)
                if (U(seed, s * 3 + i, 6115) < 0.85f) holes.Add(new StiltParts.Hole(zf + len * (i + 0.5f) / panes, 0.9f, 0.95f, 0.8f));
            StiltParts.Daubed(r, false, zf, zb, x, s == 0 ? -1 : 1, 0f, top, h.wall, worn, holes, seed + 4 + s);
            foreach (var p in holes) windows.Add((s == 0 ? StiltRoom.Left : StiltRoom.Right, p));
            foreach (var p in holes) StiltParts.Framed(r, false, x, s == 0 ? -1 : 1, p, U(seed, s * 3 + (int)p.x, 6117) < 0.8f, 8f + 50f * U(seed, s + (int)p.x, 6119), seed + 5);
        }
        foreach (float x in new[] { x0, x1 })
            foreach (float z in new[] { zf, (zf + zb) * 0.5f, zb }) KitParts.Post(r, StiltParts.GreyPole, new Vector3(x, 0f, z), top, 0.17f);
        r.Begin(KitPart.Beam, Mangrove);
        foreach (float x in new[] { x0, x1 }) StiltParts.Bar(r, Mangrove, new Vector3(x, top, z0 + 0.15f), new Vector3(x, top, d - 0.3f), 0.18f);
        foreach (float z in new[] { zf, zb }) StiltParts.Bar(r, Mangrove, new Vector3(x0 - 0.45f, top + 0.02f, z), new Vector3(x1 + 0.45f, top + 0.02f, z), 0.16f);

        float age = rich ? 0.22f : poor ? 0.75f : 0.32f + 0.35f * U(seed, 2, 6121), low = side ? Mathf.Max(top - 0.3f, WalkedUnder + SkirtDrop) : top;
        int posts = inn ? 6 : side || w > 5.6f ? 4 : 3;
        for (int k = 0; k < posts; k++)
        {
            float x = Mathf.Lerp(0.18f, w - 0.18f, (float)k / (posts - 1));
            if (Mathf.Abs(x - door) < 0.7f) x = door + (x < door ? -0.78f : 0.78f);
            float high = side ? low - 0.25f : top;
            KitParts.Post(r, StiltParts.GreyPole, new Vector3(x, 0f, z0 + 0.16f), high, 0.14f);
            r.Begin(KitPart.Beam, Mangrove);
            foreach (float s in new[] { -1f, 1f })
                if (x + s * 0.45f > 0.05f && x + s * 0.45f < w - 0.05f) StiltParts.Bar(r, StiltParts.GreyPole, new Vector3(x, high - 0.5f, z0 + 0.16f), new Vector3(x + s * 0.45f, high - 0.02f, z0 + 0.16f), 0.07f);
        }
        StiltParts.Roof f;
        if (side)
        {
            f = new StiltParts.Roof(false, zf - 0.1f, zb + 0.1f, x0, x1, top, h.rise, 0.55f, 0.75f, 0.75f, inn ? 0.3f : 0.22f, 0.65f, 0.65f);
            StiltParts.Gabled(r, f, seed, age, trimmed: p => p.z < zf && Mathf.Abs(p.x - door) < OverTheDoor);
            StiltParts.Gable(r, f, x0, top, seed, true);
            StiltParts.Gable(r, f, x1, top, seed + 1, true);
            r.Begin(KitPart.Beam, Mangrove);
            StiltParts.Bar(r, Mangrove, new Vector3(0f, low - 0.25f, z0 + 0.16f), new Vector3(w, low - 0.25f, z0 + 0.16f), 0.13f);
            Skirt(r, -0.35f, w + 0.35f, z0 - 0.35f, zf - 0.05f, low - SkirtDrop, top + 0.28f, seed + 7, age, door);
        }
        else
        {
            f = new StiltParts.Roof(true, x0, x1, z0 + 0.1f, zb, top, h.rise, 0.68f, 0.35f, 0.55f, tall ? 0.34f : 0.24f, tall ? 1.05f : 0.75f, 0.5f);
            StiltParts.Gabled(r, f, seed, age);
            StiltParts.Gable(r, f, zf - 0.02f, top, seed, true);
            StiltParts.Gable(r, f, zb + 0.02f, top, seed + 1, h.household.people >= 4);
            r.Begin(KitPart.Beam, Mangrove);
            StiltParts.Bar(r, Mangrove, new Vector3(-0.1f, top, z0 + 0.16f), new Vector3(w + 0.1f, top, z0 + 0.16f), 0.15f);
        }

        float railTo = door - 0.75f;
        if (railTo > 0.8f) StiltParts.Rail(r, new Vector3(0.12f, 0f, z0 + 0.12f), new Vector3(railTo, 0f, z0 + 0.12f), 0.82f, seed);
        if (w - door - 0.75f > 0.8f) StiltParts.Rail(r, new Vector3(door + 0.75f, 0f, z0 + 0.12f), new Vector3(w - 0.12f, 0f, z0 + 0.12f), 0.82f, seed + 1);
        float lad = back[0].Middle < mid ? w - 0.7f : 0.7f;
        StiltParts.Ladder(r, new Vector3(lad, 0f, d + 0.02f), new Vector3(lad, below(new Vector2(lad, d)) - 0.15f, d + 0.5f), 0.62f, sea, seed);
        StiltParts.Lamp(r, new Vector3(door + (door < mid ? 0.95f : -0.95f), (side ? low - 0.3f : top) - 0.02f, z0 + 0.3f), 0.42f, seed);
        if (rich || U(seed, 4, 6123) < 0.5f)
        {
            float bx = door < mid ? w - 0.55f : 0.55f;
            StiltParts.Jar(r, new Vector3(bx, 0f, z0 + 0.6f), 0.62f, 0.86f, CityLooks.OldPlank, Black, seed);
            StiltParts.Slat(r, StiltParts.GreyPole, new Vector3(bx, (side ? low - 0.4f : top - 0.1f), z0 + 0.1f), new Vector3(bx, 0.95f, z0 + 0.55f), 0.09f, 0.05f, Vector3.right);
        }
        if (U(seed, 5, 6125) < 0.6f)
        {
            float pz = d * 0.55f, hang = Mathf.Clamp(Mathf.Max(sea + 0.2f, below(new Vector2(mid, pz)) + 0.15f), -3f, -1.1f);
            StiltParts.Bar(r, Mangrove, new Vector3(mid - 1.1f, -0.52f, pz), new Vector3(mid + 1.1f, -0.52f, pz), 0.1f);
            for (int k = 0; k < 3; k++)
            {
                StiltParts.Bar(r, CityLooks.Rope, new Vector3(mid + 0.8f * (k - 1), -0.5f, pz), new Vector3(mid + 0.8f * (k - 1), hang + 0.36f, pz), 0.025f);
                StiltParts.CrabPot(r, new Vector3(mid + 0.8f * (k - 1), hang, pz), 0.6f, 35f * k, seed + k);
            }
        }
        Floored(r, x0 + 0.07f, zf + 0.07f, x1 - 0.07f, zb - 0.07f);
        Entered(r, x0, zf, x1, zb, door, wide, entry.high, zf - 0.07f);
        Hang(r, door, wide, entry.high, zf);
        StiltInside.Furnish(r, h, () =>
        {
            StiltInside.House(r, h, f, x0, zf, x1, zb, top, door, wide, back[0].Middle, windows);
            return StiltInside.Left();
        });
        if (inn) r.sign = "cup";
        r.Block(SolidShape.Box, h.wall, new Vector3(x0, 0f, zf), new Vector3(x1, top, zb));
        r.Block(SolidShape.Prism, Nipa, new Vector3(-0.3f, top - 0.4f, z0), new Vector3(w + 0.3f, top + h.rise, d), side ? 90f : 0f);
        if (inn) SignOf(r, new Vector3(door + 1.9f, low - 0.35f, z0 - 0.1f), "cup", seed);
    }

    static void Skirt(KitRecipe r, float x0, float x1, float z0, float z1, float low, float high, int seed, float age, float door = float.NaN)
    {
        r.Begin(KitPart.ShingleRoof, Nipa);
        int n = Mathf.Max(2, Mathf.RoundToInt((x1 - x0) / 0.8f)), rows = Mathf.Max(2, Mathf.RoundToInt(new Vector2(z1 - z0, high - low).magnitude / 0.46f)), k = 0;
        for (int c = 0; c < rows; c++)
            for (int i = 0; i < n; i++, k++)
            {
                float v0 = (float)c / rows, v1 = Mathf.Min(1f, (c + 1.4f) / rows), xa = Mathf.Lerp(x0, x1, (float)i / n), xb = Mathf.Lerp(x0, x1, (i + 1f) / n), m = (xa + xb) * 0.5f;
                StiltParts.Leafed(r, StiltParts.Thatched(seed, m, c * 0.18f, k, age), new Vector3(m, Mathf.Lerp(low, high, v0), Mathf.Lerp(z0, z1, v0) - 0.08f * U(seed, k, 6133)), new Vector3(m, Mathf.Lerp(low, high, v1), Mathf.Lerp(z0, z1, v1)), new Vector3((xb - xa) * 1.03f, 0f, 0f), seed, k);
            }
        int teeth = Mathf.RoundToInt((x1 - x0) / 0.15f);
        for (int i = 0; i < teeth; i++)
        {
            float x = Mathf.Lerp(x0, x1, (i + 0.5f) / teeth), drop = 0.1f + 0.2f * U(seed, i, 6135);
            if (Mathf.Abs(x - door) < OverTheDoor) drop *= StiltParts.Trimmed;
            StiltParts.Slat(r, U(seed, i, 6137) < 0.5f ? StiltParts.OldNipa : StiltParts.GreyNipa, new Vector3(x, low + 0.03f, z0), new Vector3(x, low - drop, z0 - 0.06f), 0.13f, 0.025f, Vector3.back);
        }
    }

    static void SignOf(KitRecipe r, Vector3 hook, string what, int seed)
    {
        r.sign = what;
        r.Begin(KitPart.Panel, Black);
        foreach (float s in new[] { -0.42f, 0.42f }) StiltParts.Bar(r, CityLooks.Rope, hook + new Vector3(s, 0f, 0f), hook + new Vector3(s, -0.3f, 0f), 0.03f);
        StiltParts.Lettered(r, hook + new Vector3(0f, -0.48f, 0f), Vector3.right, 1.25f, 0.36f, 6, seed);
        var at = hook + new Vector3(0f, -0.98f, 0f);
        StiltParts.Bar(r, CityLooks.Rope, hook + new Vector3(0f, -0.66f, 0f), at + new Vector3(0f, 0.2f, 0f), 0.025f);
        switch (what)
        {
            case "crab":
                r.Add(SolidShape.Dome, Tannin, at, new Vector3(0.52f, 0.2f, 0.14f), Quaternion.identity);
                foreach (float s in new[] { -1f, 1f })
                {
                    StiltParts.Bar(r, Tannin, at + new Vector3(s * 0.2f, 0.02f, 0f), at + new Vector3(s * 0.4f, 0.18f, 0f), 0.06f);
                    r.Add(SolidShape.Prism, Tannin, at + new Vector3(s * 0.4f, 0.26f, 0f), new Vector3(0.17f, 0.17f, 0.07f), Quaternion.Euler(0f, 0f, s * 20f));
                    for (int k = 0; k < 3; k++) StiltParts.Bar(r, Tannin, at + new Vector3(s * 0.2f, -0.04f, 0f), at + new Vector3(s * (0.4f - 0.06f * k), -0.12f - 0.05f * k, 0f), 0.035f);
                }
                break;
            case "fish":
                StiltParts.Slat(r, Shell, at + new Vector3(-0.3f, 0f, 0f), at + new Vector3(0.24f, 0f, 0f), 0.24f, 0.07f, Vector3.forward, SolidShape.Round);
                r.Add(SolidShape.Prism, Shell, at + new Vector3(0.32f, 0f, 0f), new Vector3(0.28f, 0.2f, 0.05f), Quaternion.Euler(0f, 0f, 90f));
                break;
            case "hive":
                for (int k = 0; k < 4; k++) r.Add(SolidShape.Round, k % 2 == 0 ? Wax : Nipa, at + new Vector3(0f, 0.16f - 0.1f * k, 0f), new Vector3(new[] { 0.2f, 0.32f, 0.34f, 0.26f }[k], 0.11f, new[] { 0.2f, 0.32f, 0.34f, 0.26f }[k]), Quaternion.identity);
                break;
            case "bark roll":
                r.Add(SolidShape.Round, Tannin, at, new Vector3(0.26f, 0.62f, 0.26f), Quaternion.Euler(0f, 0f, 90f));
                foreach (float s in new[] { -0.18f, 0.18f }) r.Add(SolidShape.Round, CityLooks.Rope, at + new Vector3(s, 0f, 0f), new Vector3(0.29f, 0.05f, 0.29f), Quaternion.Euler(0f, 0f, 90f));
                break;
            default:
                r.Add(SolidShape.Round, Wax, at, new Vector3(0.26f, 0.32f, 0.26f), Quaternion.identity);
                r.Add(SolidShape.Round, Wax, at + new Vector3(0f, -0.2f, 0f), new Vector3(0.14f, 0.1f, 0.14f), Quaternion.identity);
                break;
        }
    }

    static void RaftOf(KitRecipe r, SettlementBuilding h, Func<Vector2, float> below, float sea)
    {
        float w = h.wide, d = h.deep, front = 1.35f;
        int seed = h.seed, logs = Mathf.RoundToInt(w / 0.42f);
        r.Begin(KitPart.Beam, Mangrove);
        for (int k = 0; k < logs; k++)
        {
            float x = w * (k + 0.5f) / logs, a = -0.25f * U(seed, k, 6141), b = d + 0.3f * U(seed, k, 6143);
            r.Add(SolidShape.Smooth, k % 3 == 1 ? Black : Mangrove, new Vector3(x, -0.38f, (a + b) * 0.5f), new Vector3(0.44f, b - a, 0.4f), Quaternion.Euler(90f, 0f, 0f));
        }
        foreach (float z in new[] { 0.35f, d * 0.5f, d - 0.35f }) StiltParts.Bar(r, Black, new Vector3(-0.1f, -0.16f, z), new Vector3(w + 0.1f, -0.16f, z), 0.15f);
        StiltParts.Deck(r, 0.1f, 0.1f, w - 0.1f, d - 0.15f, 0f, true, seed, 0.45f, 0.12f);
        float x0 = 0.45f, x1 = w - 0.3f, zb = d - 0.45f, wall = 1.62f, mid = (x0 + x1) * 0.5f, high = 1.85f;
        string mat = StiltParts.OldNipa, pale = StiltParts.GreyNipa;
        r.Begin(KitPart.Panel, mat);
        foreach (float x in new[] { x0, x1 })
        {
            for (int k = 0; k < 4; k++) r.Box(k % 2 == 0 ? mat : pale, new Vector3(x - 0.04f, k * wall / 4f, front), new Vector3(x + 0.04f, (k + 1f) * wall / 4f + 0.01f, zb));
            foreach (float z in new[] { front, zb }) KitParts.Post(r, Mangrove, new Vector3(x, 0f, z), wall + 0.1f, 0.12f);
        }
        r.Begin(KitPart.Panel, mat);
        for (int k = 0; k < 4; k++) r.Box(k % 2 == 0 ? pale : mat, new Vector3(x0, k * wall / 4f, zb - 0.04f), new Vector3(x1, (k + 1f) * wall / 4f + 0.01f, zb + 0.04f));
        foreach (float x in new[] { x0, x1 }) StiltParts.Bar(r, Mangrove, new Vector3(x + (x < mid ? 0.02f : -0.02f), wall + 0.05f, front - 0.1f), new Vector3(x + (x < mid ? 0.02f : -0.02f), wall + 0.05f, zb + 0.1f), 0.17f);
        float dw = 0.9f, door = mid;
        for (int k = 0; k < 4; k++)
        {
            string l = k % 2 == 0 ? mat : pale;
            r.Box(l, new Vector3(x0, k * wall / 4f, front - 0.04f), new Vector3(door - dw * 0.5f, (k + 1f) * wall / 4f + 0.01f, front + 0.04f));
            r.Box(l, new Vector3(door + dw * 0.5f, k * wall / 4f, front - 0.04f), new Vector3(x1, (k + 1f) * wall / 4f + 0.01f, front + 0.04f));
        }
        var f = new StiltParts.Roof(true, x0, x1, front - 0.35f, zb, wall, h.rise, 0.62f, 0.55f, 0.35f, 0.16f, 0.4f, 0.2f);
        StiltParts.Gabled(r, f, seed, 0.72f, true, 0.42f, 1.2f);
        float gap = high + 0.04f;
        StiltParts.Gable(r, f, zb, wall, seed, false, mat, false);
        r.Begin(KitPart.Panel, mat);
        for (float y = gap; y < f.High(0.93f, f.TAt(front)); y += 0.2f)
        {
            float half = f.HalfAt(y + 0.07f, f.TAt(front)) - 0.03f;
            if (half > 0.08f) r.Box(pale, new Vector3(mid - half, y, front - 0.03f), new Vector3(mid + half, y + 0.21f, front + 0.03f));
        }
        StiltParts.Bar(r, Mangrove, new Vector3(x0 - 0.1f, high, front), new Vector3(x1 + 0.1f, high, front), 0.1f);
        string cloth = U(seed, 3, 6145) < 0.75f ? Tannin : CityLooks.OldLimewash;
        r.Begin(KitPart.Panel, cloth);
        for (int k = 0; k < 2; k++) StiltParts.Slat(r, cloth, new Vector3(door + 0.3f + 0.13f * k, high - 0.02f, front - 0.07f), new Vector3(door + 0.36f + 0.1f * k, 0.22f, front - 0.12f - 0.05f * k), 0.17f, 0.04f, Vector3.back);
        float corner = U(seed, 5, 6147) < 0.5f ? 0.18f : w - 0.18f;
        float foot = below(new Vector2(corner, 0.2f)) - 0.4f;
        StiltParts.Stilt(r, new Vector3(corner, foot, -0.18f), new Vector3(corner, 1.7f, -0.18f), 0.17f, sea, seed);
        r.Add(SolidShape.Round, CityLooks.Rope, new Vector3(corner, 0.35f, -0.18f), new Vector3(0.26f, 0.16f, 0.26f), Quaternion.identity);
        StiltParts.Basket(r, new Vector3(w - corner, 0f, 0.55f), 0.5f, 0.4f, U(seed, 6, 6149) < 0.5f ? Shell : null, seed);
        StiltParts.CrabPot(r, new Vector3(corner < w * 0.5f ? 0.62f : w - 0.62f, 0f, 0.85f), 0.62f, 40f, seed);
        r.Within = true;
        r.Begin(KitPart.Floor, Mat);
        r.Box(Mat, new Vector3(x0 + 0.06f, 0f, front + 0.1f), new Vector3(x1 - 0.06f, 0.015f, zb - 0.06f));
        r.Within = false;
        float b2 = KitRecipe.Body + 0.05f;
        r.Door(door, dw, high, front - 0.04f, 0f);
        r.Threshold(new Vector3(door - dw * 0.5f + 0.06f, 0f, front - 0.04f), new Vector3(door + dw * 0.5f - 0.36f, high, front + 0.5f), front - 0.04f);
        r.Room(new Vector3(mid - 0.55f, 0f, front + 0.4f), new Vector3(mid + 0.55f, high, zb - b2 - 0.05f));
        StiltInside.Furnish(r, h, () =>
        {
            StiltInside.Raft(r, h, f, x0 + 0.05f, front + 0.05f, x1 - 0.05f, zb - 0.05f, wall, door, dw);
            return StiltInside.Left();
        });
        r.Block(SolidShape.Box, mat, new Vector3(x0, -0.5f, front), new Vector3(x1, wall, zb));
        r.Block(SolidShape.Prism, Nipa, new Vector3(-0.2f, wall - 0.4f, front - 0.6f), new Vector3(w + 0.2f, wall + h.rise, d));
    }

    static void StoreOf(KitRecipe r, SettlementBuilding h, Func<Vector2, float> below, float sea)
    {
        int seed = h.seed;
        float w = h.wide, d = h.deep, z0 = StepRun + 0.9f, x0 = 0.55f, x1 = w - 0.55f, zb = d - 0.7f, low = 2.75f, top = h.eaves, mid = w * 0.5f, step = TallStep;
        StiltParts.Under(r, 0.15f, StepRun + 0.05f, w - 0.15f, d - 0.05f, 0f, below, sea, seed, 2.7f, 0.34f, true, 0.2f);
        StiltParts.Deck(r, 0f, StepRun, w, d, 0f, true, seed, 0.3f);
        Steps(r, mid - 1.6f, mid + 1.6f, 0f, StepRun, -step);
        float wide = 2.0f;
        var entry = new StiltParts.Hole(mid, 0f, wide, 2.25f);
        var front = new List<StiltParts.Hole> { entry };
        StiltParts.Daubed(r, true, x0, x1, z0, -1, 0f, low, h.wall, 0.55f, front, seed + 1, false);
        var up = new List<StiltParts.Hole> { new(mid, low + 0.25f, 1.7f, 1.75f) };
        foreach (float x in new[] { x0 + 1.15f, x1 - 1.15f }) up.Add(new StiltParts.Hole(x, low + 0.65f, 0.75f, 0.85f));
        StiltParts.Daubed(r, true, x0 - 0.25f, x1 + 0.25f, z0 - 0.35f, -1, low, top, h.wall, 0f, up, seed + 2);
        StiltParts.Framed(r, true, z0, -1, entry, false, 0f, seed);
        foreach (var p in up) StiltParts.Framed(r, true, z0 - 0.35f, -1, new StiltParts.Hole(p.Middle, p.y, p.wide, p.high), p.wide < 1f, 35f, seed);
        var lowers = new List<(int wall, StiltParts.Hole hole)>();
        var uppers = up.Select(p => (StiltRoom.Front, p)).ToList();
        StiltParts.Slat(r, Tannin, new Vector3(mid - 0.45f, low + 2.02f, z0 - 0.5f), new Vector3(mid - 0.45f, low + 0.5f, z0 - 0.55f), 0.7f, 0.04f, Vector3.back);
        for (int s = 0; s < 2; s++)
        {
            float x = s == 0 ? x0 : x1;
            int o = s == 0 ? -1 : 1;
            var lower = new List<StiltParts.Hole>();
            var upper = new List<StiltParts.Hole>();
            for (int i = 0; i < 3; i++)
            {
                float z = Mathf.Lerp(z0, zb, (i + 0.5f) / 3f);
                if (U(seed, s * 4 + i, 6151) < 0.6f) lower.Add(new StiltParts.Hole(z, 1.35f, 0.7f, 0.55f));
                upper.Add(new StiltParts.Hole(z, low + 0.7f, 0.85f, 0.8f));
            }
            StiltParts.Daubed(r, false, z0, zb, x, o, 0f, low, h.wall, 0.55f, lower, seed + 5 + s, false);
            StiltParts.Daubed(r, false, z0 - 0.35f, zb + 0.2f, x + o * 0.25f, o, low, top, h.wall, 0f, upper, seed + 7 + s);
            foreach (var p in lower) lowers.Add((s == 0 ? StiltRoom.Left : StiltRoom.Right, p));
            foreach (var p in upper) uppers.Add((s == 0 ? StiltRoom.Left : StiltRoom.Right, p));
            foreach (var p in lower) StiltParts.Framed(r, false, x, o, p, false, 0f, seed);
            foreach (var p in upper) StiltParts.Framed(r, false, x + o * 0.25f, o, p, true, 12f + 40f * U(seed, (int)p.x, 6153), seed);
            r.Begin(KitPart.Beam, Mangrove);
            StiltParts.Bar(r, Mangrove, new Vector3(x + o * 0.2f, low - 0.02f, z0 - 0.7f), new Vector3(x + o * 0.2f, low - 0.02f, zb + 0.5f), 0.26f);
            for (int i = 0; i <= 5; i++)
            {
                float z = Mathf.Lerp(z0, zb, i / 5f);
                KitParts.Post(r, StiltParts.GreyPole, new Vector3(x + o * 0.05f, 0f, z), low, 0.22f);
                KitParts.Post(r, StiltParts.GreyPole, new Vector3(x + o * 0.3f, low, z), top - low, 0.18f);
                var (_, stairTo, stairHole) = StiltInside.StoreStair(z0 + 0.07f, zb - 0.07f, low + 0.06f);
                bool overStair = s == 0 && z > stairHole - 0.3f && z < stairTo + 0.3f;
                r.Add(SolidShape.Round, Black, new Vector3(x + o * (overStair ? 0.45f : 0.2f), low - 0.16f, z), new Vector3(0.24f, overStair ? 1f : 1.5f, 0.24f), Quaternion.Euler(0f, 0f, 90f));
            }
        }
        StiltParts.Daubed(r, true, x0, x1, zb, 1, 0f, low, h.wall, 0.55f, Array.Empty<StiltParts.Hole>(), seed + 9, false);
        var rear = new List<StiltParts.Hole> { new(mid, low + 0.25f, 1.5f, 1.7f) };
        StiltParts.Daubed(r, true, x0 - 0.25f, x1 + 0.25f, zb + 0.2f, 1, low, top, h.wall, 0f, rear, seed + 10);
        StiltParts.Framed(r, true, zb + 0.2f, 1, rear[0], false, 0f, seed);
        r.Begin(KitPart.Beam, Mangrove);
        foreach (float z in new[] { z0 - 0.35f, zb + 0.2f })
        {
            StiltParts.Bar(r, Mangrove, new Vector3(x0 - 0.7f, low - 0.02f, z), new Vector3(x1 + 0.7f, low - 0.02f, z), 0.26f);
            StiltParts.Bar(r, Mangrove, new Vector3(x0 - 0.8f, top + 0.02f, z), new Vector3(x1 + 0.8f, top + 0.02f, z), 0.22f);
        }
        var f = new StiltParts.Roof(true, x0 - 0.25f, x1 + 0.25f, z0 - 0.35f, zb + 0.2f, top, h.rise, 0.95f, 1.0f, 0.8f, 0.26f, 1.7f, 0.9f);
        StiltParts.Gabled(r, f, seed, 0.42f, true, 0.5f, 1.7f);
        StiltParts.Gable(r, f, z0 - 0.36f, top, seed, true);
        StiltParts.Gable(r, f, zb + 0.22f, top, seed + 1, true);
        float beam = top + h.rise * 0.62f;
        r.Begin(KitPart.Beam, Mangrove);
        StiltParts.Bar(r, Mangrove, new Vector3(mid, beam, z0 + 0.6f), new Vector3(mid, beam + 0.12f, -1.55f), 0.26f);
        foreach (float s in new[] { -1f, 1f }) StiltParts.Bar(r, Mangrove, new Vector3(mid + s * 0.7f, beam - 1f, z0 - 0.4f), new Vector3(mid, beam, -0.7f), 0.13f);
        r.Add(SolidShape.Round, Black, new Vector3(mid, beam - 0.18f, -1.35f), new Vector3(0.42f, 0.14f, 0.42f), Quaternion.Euler(0f, 0f, 90f));
        StiltParts.Bar(r, CityLooks.Rope, new Vector3(mid + 0.1f, beam - 0.15f, -1.4f), new Vector3(mid + 0.1f, 1.45f - step, -1.4f), 0.05f);
        StiltParts.Bar(r, CityLooks.Rope, new Vector3(mid - 0.1f, beam - 0.15f, -1.4f), new Vector3(mid - 0.35f, low + 1.2f, z0 - 0.4f), 0.04f);
        StiltParts.Basket(r, new Vector3(mid + 0.1f, 0.75f - step, -1.4f), 0.85f, 0.62f, Tannin, seed);
        for (int k = 0; k < 3; k++) StiltParts.Jar(r, new Vector3(0.75f + 0.62f * k, 0f, StepRun + 0.4f), 0.5f + 0.1f * U(seed, k, 6155), 0.75f, k == 1 ? Wax : CityLooks.OldPlank, Black, seed + k);
        StiltParts.Basket(r, new Vector3(w - 0.8f, 0f, StepRun + 0.42f), 0.7f, 0.5f, Shell, seed + 5);
        Floored(r, x0 + 0.07f, z0 + 0.07f, x1 - 0.07f, zb - 0.07f);
        r.Within = true;
        r.Begin(KitPart.Decking, CityLooks.OldPlank);
        var (_, upTo, hole) = StiltInside.StoreStair(z0 + 0.07f, zb - 0.07f, low + 0.06f);
        float well = x0 + 0.07f + StiltInside.StoreWide + 0.02f;
        int boards = Mathf.RoundToInt((x1 - x0 + 0.4f) / 0.3f);
        for (int k = 0; k < boards; k++)
        {
            float a = Mathf.Lerp(x0 - 0.2f, x1 + 0.2f, (float)k / boards), b = Mathf.Lerp(x0 - 0.2f, x1 + 0.2f, (k + 1f) / boards) - 0.008f;
            string board = U(seed, k, 6157) < 0.8f ? CityLooks.WornPlank : CityLooks.OldPlank;
            if (a >= well) r.Box(board, new Vector3(a, low, z0 - 0.28f), new Vector3(b, low + 0.06f, zb + 0.13f));
            else
            {
                r.Box(board, new Vector3(a, low, z0 - 0.28f), new Vector3(Mathf.Max(b, well), low + 0.06f, hole));
                r.Box(board, new Vector3(a, low, upTo), new Vector3(Mathf.Max(b, well), low + 0.06f, zb + 0.13f));
            }
        }
        r.Within = false;
        Entered(r, x0, z0, x1, zb, mid, wide, entry.high, z0 - 0.07f);
        TimberParts.Hang(r, Black, mid, z0 + 0.07f + 0.01f + TimberParts.LeafThick, wide, entry.high, FloorTop, z0 - 0.07f, 1, true);
        StiltInside.Furnish(r, h, () =>
        {
            StiltInside.Store(r, h, f, x0, z0, x1, zb, low, mid, wide, lowers, uppers);
            return StiltInside.Left();
        });
        r.Block(SolidShape.Box, h.wall, new Vector3(x0, 0f, z0), new Vector3(x1, top, zb));
        r.Block(SolidShape.Prism, Nipa, new Vector3(-0.4f, top - 0.4f, z0 - 1f), new Vector3(w + 0.4f, top + h.rise, d + 0.4f));
    }

    static void ShopOf(KitRecipe r, SettlementBuilding h, Func<Vector2, float> below, float sea)
    {
        switch (h.household.use)
        {
            case Honey: HoneyOf(r, h, below, sea); break;
            case Tanner: TannerOf(r, h, below, sea); break;
            case Crab: CrabOf(r, h, below, sea); break;
            case Fishmonger: FishOf(r, h, below, sea); break;
            default: throw new ArgumentException($"no such shop: {h.household.use}");
        }
    }

    static void ShopRoom(KitRecipe r, SettlementBuilding h, float x0, float z0, float x1, float z1, float door, float wide, Func<float, float, float> ceiling, float high, IReadOnlyList<(int wall, StiltParts.Hole hole)> windows) => StiltInside.Furnish(r, h, () =>
    {
        StiltInside.Shop(r, h, x0, z0, x1, z1, door, wide, ceiling, high, windows);
        return StiltInside.Left();
    });

    static void Base(KitRecipe r, SettlementBuilding h, Func<Vector2, float> below, float sea, float roots = 0.35f)
    {
        StiltParts.Under(r, 0.05f, 0.05f, h.wide - 0.05f, h.deep - 0.05f, 0f, below, sea, h.seed, 2.4f, 0.21f, false, roots);
        StiltParts.Deck(r, 0f, 0f, h.wide, h.deep, 0f, true, h.seed, 0.22f);
    }

    static void HoneyOf(KitRecipe r, SettlementBuilding h, Func<Vector2, float> below, float sea)
    {
        int seed = h.seed;
        float w = h.wide, d = h.deep, zf = 1.9f, x0 = 0.5f, x1 = w - 0.5f, zb = d - 0.5f, top = h.eaves, mid = w * 0.5f, wide = 1.05f;
        Base(r, h, below, sea, 0.6f);
        var entry = new StiltParts.Hole(mid, 0f, wide, DoorHigh);
        StiltParts.Daubed(r, true, x0, x1, zf, -1, 0f, top, CityLooks.Limewash, 0.2f, new List<StiltParts.Hole> { entry, new(x0 + 0.62f, 1.2f, 0.45f, 0.9f), new(x1 - 0.62f, 1.2f, 0.45f, 0.9f) }, seed + 1);
        StiltParts.Framed(r, true, zf, -1, entry, false, 0f, seed);
        foreach (float x in new[] { x0 + 0.62f, x1 - 0.62f }) StiltParts.Framed(r, true, zf, -1, new StiltParts.Hole(x, 1.2f, 0.45f, 0.9f), false, 0f, seed);
        for (int s = 0; s < 2; s++)
        {
            var hole = new StiltParts.Hole((zf + zb) * 0.5f, 1.2f, 0.8f, 0.9f);
            StiltParts.Daubed(r, false, zf, zb, s == 0 ? x0 : x1, s == 0 ? -1 : 1, 0f, top, CityLooks.Limewash, 0.2f, new[] { hole }, seed + 2 + s);
            StiltParts.Framed(r, false, s == 0 ? x0 : x1, s == 0 ? -1 : 1, hole, true, 30f, seed);
        }
        StiltParts.Daubed(r, true, x0, x1, zb, 1, 0f, top, CityLooks.Limewash, 0.2f, Array.Empty<StiltParts.Hole>(), seed + 5);
        foreach (float x in new[] { x0, x1 })
            foreach (float z in new[] { zf, zb }) KitParts.Post(r, Mangrove, new Vector3(x, 0f, z), top + 0.1f, 0.2f);
        float reach = (x1 - x0) * 0.5f + 0.75f, rise = h.rise;
        var centre = new Vector3(mid, top - 0.42f, (zf + zb) * 0.5f);
        StiltParts.Hat(r, centre, v => (reach * Mathf.Pow(1f - 0.97f * v, 1.35f), rise * (0.62f * v + 0.38f * v * v)), 4, 1f, seed, 0.3f, 0.46f, 0.8f, true, 44);
        KitParts.Post(r, Mangrove, centre + Vector3.up * (rise + 0.5f), 1f, 0.09f);
        for (int k = 0; k < 3; k++) r.Add(SolidShape.Round, Wax, centre + Vector3.up * (rise + 1.05f + 0.2f * k), new Vector3(0.34f - 0.09f * k, 0.18f, 0.34f - 0.09f * k), Quaternion.identity);
        foreach (float x in new[] { 0.2f, w - 0.2f }) KitParts.Post(r, Mangrove, new Vector3(x, 0f, 0.2f), 2.35f, 0.13f);
        r.Begin(KitPart.Beam, Mangrove);
        StiltParts.Bar(r, Mangrove, new Vector3(-0.1f, 2.35f, 0.2f), new Vector3(w + 0.1f, 2.35f, 0.2f), 0.12f);
        Skirt(r, -0.2f, w + 0.2f, -0.25f, zf - 0.05f, 2.25f, 2.95f, seed + 3, 0.35f);
        for (int side = 0; side < 2; side++)
            for (int k = 0; k < 3; k++)
            {
                float x = side == 0 ? 0.42f + 0.5f * k : w - 0.42f - 0.5f * k;
                if (Mathf.Abs(x - mid) < 0.72f) continue;
                StiltParts.Jar(r, new Vector3(x, 0f, 0.55f + 0.45f * (k % 2)), 0.42f + 0.08f * U(seed, k + side * 3, 6161), 0.6f + 0.2f * U(seed, k, 6163), U(seed, k + side * 3, 6165) < 0.65f ? Wax : Tannin, Black, seed + k);
            }
        foreach (float x in new[] { 0.45f, w - 0.45f })
        {
            float y = 1.55f;
            StiltParts.Bar(r, Black, new Vector3(x, y, 0.45f), new Vector3(x, y, 1.45f), 0.3f);
            r.Add(SolidShape.Round, Wax, new Vector3(x, y, 0.44f), new Vector3(0.2f, 0.05f, 0.2f), Quaternion.Euler(90f, 0f, 0f));
            foreach (float z in new[] { 0.65f, 1.25f }) StiltParts.Bar(r, CityLooks.Rope, new Vector3(x, y, z), new Vector3(x, 2.5f, z), 0.03f);
        }
        SignOf(r, new Vector3(mid, 2.28f, -0.1f), "hive", seed);
        StiltParts.Lamp(r, new Vector3(mid + 0.95f, 2.35f, 0.2f), 0.4f, seed);
        Floored(r, x0 + 0.07f, zf + 0.07f, x1 - 0.07f, zb - 0.07f);
        Entered(r, x0, zf, x1, zb, mid, wide, DoorHigh, zf - 0.07f);
        Hang(r, mid, wide, DoorHigh, zf);
        float Peak(float x, float z)
        {
            float v = (1f - Mathf.Pow(Mathf.Clamp01(Mathf.Max(Mathf.Abs(x - centre.x), Mathf.Abs(z - centre.z)) / reach), 1f / 1.35f)) / 0.97f;
            return centre.y + rise * (0.62f * v + 0.38f * v * v) - 0.25f;
        }
        ShopRoom(r, h, x0, zf, x1, zb, mid, wide, Peak, top + rise * 0.8f, new[] { (StiltRoom.Front, new StiltParts.Hole(x0 + 0.62f, 1.2f, 0.45f, 0.9f)), (StiltRoom.Front, new StiltParts.Hole(x1 - 0.62f, 1.2f, 0.45f, 0.9f)), (StiltRoom.Left, new StiltParts.Hole((zf + zb) * 0.5f, 1.2f, 0.8f, 0.9f)), (StiltRoom.Right, new StiltParts.Hole((zf + zb) * 0.5f, 1.2f, 0.8f, 0.9f)) });
        r.Block(SolidShape.Box, CityLooks.Limewash, new Vector3(x0, 0f, zf), new Vector3(x1, top, zb));
        r.Block(SolidShape.Pyramid, Nipa, new Vector3(mid - reach, top - 0.4f, centre.z - reach), new Vector3(mid + reach, top + rise, centre.z + reach));
    }

    static void TannerOf(KitRecipe r, SettlementBuilding h, Func<Vector2, float> below, float sea)
    {
        int seed = h.seed;
        float w = h.wide, d = h.deep, x0 = 0.3f, x1 = w - 0.3f, zb = d - 0.35f, top = h.eaves, mid = w * 0.5f;
        Base(r, h, below, sea);
        foreach (float x in new[] { x0, x1 })
            foreach (float z in new[] { 0.35f, d * 0.5f, zb }) KitParts.Post(r, Mangrove, new Vector3(x, 0f, z), top, 0.18f);
        r.Begin(KitPart.Beam, Mangrove);
        foreach (float x in new[] { x0, x1 }) StiltParts.Bar(r, Mangrove, new Vector3(x, top, 0f), new Vector3(x, top, d), 0.16f);
        foreach (float z in new[] { 0.35f, zb }) StiltParts.Bar(r, Mangrove, new Vector3(x0 - 0.4f, top, z), new Vector3(x1 + 0.4f, top, z), 0.16f);
        var f = new StiltParts.Roof(true, x0, x1, 0.35f, zb, top, h.rise, 0.6f, 0.45f, 0.45f, 0.26f, 1f, 0.6f);
        StiltParts.Gabled(r, f, seed, 0.4f);
        StiltParts.Gable(r, f, zb, top, seed, true);
        for (int k = 0; k < 5; k++)
        {
            float x = mid + (k - 2) * 0.52f, half = f.HalfAt(top + 0.45f, f.TAt(0.35f));
            if (Mathf.Abs(x - mid) + 0.25f < half) StiltParts.Slat(r, k % 2 == 0 ? Tannin : CityLooks.Madder, new Vector3(x, top + 0.42f + 0.62f * (1f - Mathf.Abs(k - 2) / 2.4f), 0.3f), new Vector3(x, top - 0.28f, 0.24f), 0.5f, 0.03f, Vector3.back);
        }
        for (int s = 0; s < 2; s++)
        {
            float x = s == 0 ? x0 : x1;
            for (int k = 0; k < 3; k++) StiltParts.Hung(r, new Vector3(x, top - 0.08f, 0.8f + 1.65f * k), new Vector3(x, top - 0.08f, 2.3f + 1.65f * k), 1.35f + 0.5f * U(seed, k + s * 3, 6171), (k + s) % 3 == 1 ? CityLooks.Madder : Tannin, seed + k + s * 5, 0.05f, 4);
        }
        float zw = d * 0.62f;
        StiltParts.Daubed(r, true, x0, x1, zw, -1, 0f, top, Mud, 0f, new List<StiltParts.Hole> { new(mid, 0f, 1.1f, DoorHigh) }, seed, false);
        StiltParts.Framed(r, true, zw, -1, new StiltParts.Hole(mid, 0f, 1.1f, DoorHigh), false, 0f, seed);
        for (int s = 0; s < 2; s++) StiltParts.Daubed(r, false, zw, zb, s == 0 ? x0 : x1, s == 0 ? -1 : 1, 0f, top, Mud, 0f, Array.Empty<StiltParts.Hole>(), seed + s, false);
        StiltParts.Daubed(r, true, x0, x1, zb, 1, 0f, top, Mud, 0f, Array.Empty<StiltParts.Hole>(), seed + 3, false);
        for (int k = 0; k < 7; k++)
        {
            int row = k < 4 ? 0 : 1;
            float z = 0.75f + 0.36f * (k < 4 ? k : k - 3.5f);
            r.Begin(KitPart.Tub, Tannin);
            r.Add(SolidShape.Round, k % 3 == 1 ? Mangrove : Tannin, new Vector3(0.85f, 0.18f + 0.32f * row, z), new Vector3(0.35f, 0.95f, 0.35f), Quaternion.Euler(0f, 0f, 90f));
        }
        StiltParts.Jar(r, new Vector3(w - 0.75f, 0f, 0.95f), 0.85f, 0.7f, Black, Tannin, seed);
        StiltParts.Jar(r, new Vector3(w - 0.75f, 0f, 1.9f), 0.7f, 0.62f, Black, Tannin, seed + 1);
        SignOf(r, new Vector3(mid, top - 0.05f, 0.05f), "bark roll", seed);
        StiltParts.Lamp(r, new Vector3(x1 - 0.3f, top, 0.35f), 0.5f, seed);
        Floored(r, x0 + 0.07f, zw + 0.07f, x1 - 0.07f, zb - 0.07f);
        Entered(r, x0, zw, x1, zb, mid, 1.1f, DoorHigh, zw - 0.07f);
        Hang(r, mid, 1.1f, DoorHigh, zw);
        ShopRoom(r, h, x0, zw, x1, zb, mid, 1.1f, StiltInside.Under(f), top + h.rise, Array.Empty<(int, StiltParts.Hole)>());
        r.Block(SolidShape.Box, Tannin, new Vector3(x0, 0f, 0.3f), new Vector3(x1, top, zb));
        r.Block(SolidShape.Prism, Nipa, new Vector3(-0.2f, top - 0.3f, 0f), new Vector3(w + 0.2f, top + h.rise, d));
    }

    static void CrabOf(KitRecipe r, SettlementBuilding h, Func<Vector2, float> below, float sea)
    {
        int seed = h.seed;
        float w = h.wide, d = h.deep, x0 = 0.3f, x1 = w - 0.3f, zb = d - 0.4f, top = h.eaves, mid = w * 0.5f, zw = d * 0.5f;
        Base(r, h, below, sea);
        foreach (float z in new[] { 0.25f, zb })
            for (int k = 0; k < 4; k++) KitParts.Post(r, Mangrove, new Vector3(Mathf.Lerp(x0, x1, k / 3f), 0f, z), top, 0.16f);
        r.Begin(KitPart.Beam, Mangrove);
        foreach (float z in new[] { 0.25f, zb }) StiltParts.Bar(r, Mangrove, new Vector3(-0.1f, top, z), new Vector3(w + 0.1f, top, z), 0.15f);
        var f = new StiltParts.Roof(false, 0.25f, zb, x0, x1, top, h.rise, 0.75f, 0.6f, 0.6f, 0.2f, 0.5f, 0.5f);
        StiltParts.Gabled(r, f, seed, 0.6f);
        StiltParts.Gable(r, f, x0, top, seed, false);
        StiltParts.Gable(r, f, x1, top, seed + 1, false);
        var entry = new StiltParts.Hole(mid, 0f, 1f, Mathf.Min(DoorHigh, top - 0.1f));
        r.Begin(KitPart.Panel, Mat);
        StiltParts.Daubed(r, true, x0, x1, zw, -1, 0f, top, Mat, 0f, new List<StiltParts.Hole> { entry }, seed, false);
        StiltParts.Framed(r, true, zw, -1, entry, false, 0f, seed);
        for (int s = 0; s < 2; s++) StiltParts.Daubed(r, false, zw, zb, s == 0 ? x0 : x1, s == 0 ? -1 : 1, 0f, top, CityLooks.Plait, 0f, Array.Empty<StiltParts.Hole>(), seed + s, false);
        StiltParts.Daubed(r, true, x0, x1, zb, 1, 0f, top, Mat, 0f, Array.Empty<StiltParts.Hole>(), seed + 3, false);
        foreach (var (a, b) in new[] { (0.45f, mid - 0.7f), (mid + 0.7f, w - 0.45f) })
        {
            r.Begin(KitPart.Plank, Black);
            r.Box(Black, new Vector3(a, 0.72f, 0.45f), new Vector3(b, 0.81f, 1.15f));
            foreach (float x in new[] { a + 0.15f, b - 0.15f }) r.Box(Mangrove, new Vector3(x - 0.05f, 0f, 0.55f), new Vector3(x + 0.05f, 0.72f, 1.05f));
            int pots = Mathf.Max(1, Mathf.FloorToInt((b - a) / 0.72f));
            for (int k = 0; k < pots; k++) StiltParts.CrabPot(r, new Vector3(Mathf.Lerp(a, b, (k + 0.5f) / pots), 0.81f, 0.8f), 0.6f, 50f * k, seed + k);
        }
        for (int k = 0; k < 5; k++) r.Add(SolidShape.Dome, Tannin, new Vector3(0.75f + 0.34f * k + (k > 2 ? 2.4f : 0f), 0.87f, 0.6f), new Vector3(0.24f, 0.11f, 0.17f), Quaternion.Euler(0f, 60f * k, 0f));
        float pen = d + 2.6f;
        for (int k = 0; k < 22; k++)
        {
            float t = k / 21f * (w + 5.2f), x, z;
            if (t < 2.6f) (x, z) = (0f, d + t);
            else if (t < 2.6f + w) (x, z) = (t - 2.6f, pen);
            else (x, z) = (w, pen - (t - 2.6f - w));
            float g = below(new Vector2(x, Mathf.Min(z, d))) - 0.3f;
            KitParts.Post(r, k % 3 == 0 ? Mangrove : Black, new Vector3(x + 0.08f * U(seed, k, 6181), g, z), sea + 0.55f + 0.35f * U(seed, k, 6183) - g, 0.1f);
        }
        SignOf(r, new Vector3(mid, top - 0.1f, -0.12f), "crab", seed);
        StiltParts.Lamp(r, new Vector3(x0 + 0.6f, top, 0.25f), 0.45f, seed);
        Floored(r, x0 + 0.07f, zw + 0.07f, x1 - 0.07f, zb - 0.07f);
        Entered(r, x0, zw, x1, zb, mid, 1f, entry.high, zw - 0.07f);
        Hang(r, mid, 1f, entry.high, zw);
        ShopRoom(r, h, x0, zw, x1, zb, mid, 1f, StiltInside.Under(f), top + h.rise, Array.Empty<(int, StiltParts.Hole)>());
        r.Block(SolidShape.Box, Mat, new Vector3(x0, 0f, zw), new Vector3(x1, top, zb));
        r.Block(SolidShape.Prism, Nipa, new Vector3(-0.3f, top - 0.3f, -0.4f), new Vector3(w + 0.3f, top + h.rise, d), 90f);
    }

    static void FishOf(KitRecipe r, SettlementBuilding h, Func<Vector2, float> below, float sea)
    {
        int seed = h.seed;
        float w = h.wide, d = h.deep, x0 = 0.3f, x1 = w - 0.3f, zw = d - 2.7f, zb = d - 0.35f, top = h.eaves, mid = w * 0.5f, low = 2.2f;
        Base(r, h, below, sea);
        var entry = new StiltParts.Hole(mid + 1.2f, 0f, 1.05f, DoorHigh);
        StiltParts.Daubed(r, true, x0, x1, zw, -1, 0f, top, CityLooks.OldLimewash, 0.5f, new List<StiltParts.Hole> { entry, new(x0 + 1.4f, 1f, 1.2f, 0.8f) }, seed);
        StiltParts.Framed(r, true, zw, -1, entry, false, 0f, seed);
        StiltParts.Framed(r, true, zw, -1, new StiltParts.Hole(x0 + 1.4f, 1f, 1.2f, 0.8f), false, 0f, seed);
        for (int s = 0; s < 2; s++) StiltParts.Daubed(r, false, zw, zb, s == 0 ? x0 : x1, s == 0 ? -1 : 1, 0f, top - 0.5f, CityLooks.OldLimewash, 0.5f, Array.Empty<StiltParts.Hole>(), seed + s);
        StiltParts.Daubed(r, true, x0, x1, zb, 1, 0f, top - 0.7f, CityLooks.OldLimewash, 0.5f, Array.Empty<StiltParts.Hole>(), seed + 3);
        Skirt(r, -0.4f, w + 0.4f, -0.55f, zw + 0.45f, low, top + 0.62f, seed + 7, 0.45f);
        r.Begin(KitPart.ShingleRoof, Nipa);
        int n = Mathf.RoundToInt((w + 0.8f) / 0.8f);
        for (int c = 0; c < 5; c++)
            for (int i = 0; i < n; i++)
            {
                float v0 = c / 5f, v1 = Mathf.Min(1f, (c + 1.4f) / 5f), m = Mathf.Lerp(-0.4f, w + 0.4f, (i + 0.5f) / n), za = Mathf.Lerp(d + 0.35f, zw + 0.3f, v0), zc = Mathf.Lerp(d + 0.35f, zw + 0.3f, v1), ya = Mathf.Lerp(top - 1.05f, top + 0.62f, v0), yc = Mathf.Lerp(top - 1.05f, top + 0.62f, v1);
                StiltParts.Leafed(r, StiltParts.Thatched(seed, m, c * 0.2f, c * 20 + i, 0.5f), new Vector3(m, ya, za), new Vector3(m, yc, zc), new Vector3((w + 0.8f) / n * 1.03f, 0f, 0f), seed, c * 20 + i);
            }
        foreach (float x in new[] { x0, mid - 0.4f, x1 }) KitParts.Post(r, Mangrove, new Vector3(x, 0f, 0.2f), low + 0.2f, 0.15f);
        r.Begin(KitPart.Beam, Mangrove);
        StiltParts.Bar(r, Mangrove, new Vector3(-0.2f, low + 0.2f, 0.2f), new Vector3(w + 0.2f, low + 0.2f, 0.2f), 0.13f);
        StiltParts.Bar(r, Mangrove, new Vector3(0f, low - 0.18f, 0.42f), new Vector3(w, low - 0.18f, 0.42f), 0.06f);
        for (int k = 0; k < Mathf.RoundToInt(w / 0.34f); k++)
        {
            float x = 0.35f + 0.34f * k;
            if (x > w - 0.3f || U(seed, k, 6193) < 0.18f || Mathf.Abs(x - entry.Middle) < 0.55f) continue;
            StiltParts.Fish(r, new Vector3(x, low - 0.2f, 0.42f), 0.42f + 0.3f * U(seed, k, 6195), 90f * U(seed, k, 6197), U(seed, k, 6199) < 0.35f ? CityLooks.Smoked : CityLooks.Stockfish);
        }
        r.Begin(KitPart.Plank, Black);
        r.Box(Black, new Vector3(0.45f, 0.68f, 0.9f), new Vector3(mid + 0.1f, 0.78f, 1.6f));
        foreach (float x in new[] { 0.65f, mid - 0.1f }) r.Box(Mangrove, new Vector3(x - 0.06f, 0f, 1f), new Vector3(x + 0.06f, 0.68f, 1.5f));
        for (int k = 0; k < 6; k++) r.Add(SolidShape.Box, k % 3 == 0 ? CityLooks.Smoked : Shell, new Vector3(0.75f + 0.36f * k, 0.81f, 1.22f), new Vector3(0.16f, 0.07f, 0.48f), Quaternion.Euler(0f, 12f * (k % 3 - 1), 0f));
        StiltParts.Jar(r, new Vector3(w - 0.6f, 0f, 1.1f), 0.8f, 1f, CityLooks.OldPlank, Black, seed);
        StiltParts.Basket(r, new Vector3(0.7f, 0f, 2.2f), 0.7f, 0.42f, CityLooks.Stockfish, seed);
        StiltParts.Basket(r, new Vector3(1.5f, 0f, 2.3f), 0.6f, 0.36f, Shell, seed + 1);
        SignOf(r, new Vector3(x0 + 1.4f, low + 0.15f, -0.1f), "fish", seed);
        StiltParts.Lamp(r, new Vector3(mid + 0.25f, low + 0.2f, 0.2f), 0.4f, seed);
        Floored(r, x0 + 0.07f, zw + 0.07f, x1 - 0.07f, zb - 0.07f);
        Entered(r, x0, zw, x1, zb, entry.Middle, 1.05f, DoorHigh, zw - 0.07f);
        Hang(r, entry.Middle, 1.05f, DoorHigh, zw);
        float Slope(float x, float z) => Mathf.Min(Mathf.Lerp(low, top + 0.62f, (z + 0.55f) / (zw + 1f)), Mathf.Lerp(top - 1.05f, top + 0.62f, (d + 0.35f - z) / (d + 0.05f - zw))) - 0.22f;
        ShopRoom(r, h, x0, zw, x1, zb, entry.Middle, 1.05f, Slope, top + 0.6f, new[] { (StiltRoom.Front, new StiltParts.Hole(x0 + 1.4f, 1f, 1.2f, 0.8f)) });
        r.Block(SolidShape.Box, CityLooks.OldLimewash, new Vector3(x0, 0f, zw), new Vector3(x1, top, zb));
    }

    public static readonly (float x, float z, float wide, float deep, float eaves, float rise, bool along)[] Awnings =
    {
        (-9.1f, 0.2f, 4.6f, 6.4f, 2.5f, 2.3f, true), (-4.2f, -1.7f, 4.4f, 3.6f, 2.15f, 1.0f, false), (4.1f, 2f, 4.6f, 4.2f, 2.8f, 2.1f, false), (9.6f, -0.3f, 3.9f, 6.2f, 2.4f, 1.8f, true),
    };

    static void MarketOf(KitRecipe r, SettlementBuilding h, Func<Vector2, float> below, float sea)
    {
        int seed = h.seed;
        float w = h.wide, d = h.deep, mid = w * 0.5f, deep = d * 0.5f, scale = w / 24f;
        StiltParts.Under(r, 0.1f, 0.1f, w - 0.1f, d - 0.1f, 0f, below, sea, seed, 2.8f, 0.24f, false, 0.12f);
        StiltParts.Deck(r, 0f, 0f, w, d, 0f, false, seed, 0.3f, 0.14f);
        int n = 0;
        foreach (var (ax, az, aw, ad, eaves, rise, along) in Awnings)
        {
            n++;
            float cx = mid + ax * scale, cz = deep + az, hx = aw * 0.5f, hz = ad * 0.5f, x0 = cx - hx, x1 = cx + hx, z0 = cz - hz, z1 = cz + hz;
            foreach (float x in new[] { x0, x1 })
                foreach (float z in new[] { z0, z1 })
                {
                    KitParts.Post(r, Mangrove, new Vector3(x, -0.3f, z), eaves + 0.3f, 0.15f);
                    r.Begin(KitPart.Beam, Mangrove);
                    StiltParts.Bar(r, Mangrove, new Vector3(x, eaves - 0.55f, z), new Vector3(x + (x < cx ? 0.5f : -0.5f), eaves, z), 0.07f);
                }
            r.Begin(KitPart.Beam, Mangrove);
            foreach (float x in new[] { x0, x1 }) StiltParts.Bar(r, Mangrove, new Vector3(x, eaves, z0 - 0.3f), new Vector3(x, eaves, z1 + 0.3f), 0.12f);
            foreach (float z in new[] { z0, z1 }) StiltParts.Bar(r, Mangrove, new Vector3(x0 - 0.3f, eaves, z), new Vector3(x1 + 0.3f, eaves, z), 0.12f);
            var f = along ? new StiltParts.Roof(true, x0, x1, z0, z1, eaves, rise, 0.65f, 0.5f, 0.5f, 0.3f, 0.8f, 0.8f) : new StiltParts.Roof(false, z0, z1, x0, x1, eaves, rise, 0.65f, 0.5f, 0.5f, 0.3f, 0.8f, 0.8f);
            StiltParts.Gabled(r, f, seed + n * 11, 0.25f + 0.15f * n, true, 0.46f, 1.4f);
            string cloth = n % 2 == 0 ? Tannin : CityLooks.Madder;
            if (n is 1 or 4) StiltParts.Hung(r, new Vector3(n == 1 ? x0 : x1, eaves - 0.05f, z0 + 0.2f), new Vector3(n == 1 ? x0 : x1, eaves - 0.05f, z1 - 0.2f), 1.1f, cloth, seed + n, 0.06f, 7);
            else StiltParts.Hung(r, new Vector3(x0 + 0.2f, eaves - 0.05f, n == 2 ? z0 : z1), new Vector3(x1 - 0.2f, eaves - 0.05f, n == 2 ? z0 : z1), 0.55f, cloth, seed + n, 0.06f, 7);
            StiltParts.Lamp(r, new Vector3(cx, eaves + rise * 0.35f, cz), rise * 0.35f + 0.42f, seed + n);
            Spread(r, new Vector3(cx, 0f, cz), hx, hz, n, seed);
            float edge = az > 0f ? z0 : z1;
            for (int k = 0; k < 6; k++)
            {
                float x = Mathf.Lerp(x0 + 0.35f, x1 - 0.35f, k / 5f);
                if (Mathf.Abs(x - mid) < 1.3f) continue;
                if (n % 2 == 0) StiltParts.Fish(r, new Vector3(x, eaves - 0.12f, edge), 0.34f + 0.2f * U(seed, k + n * 9, 6221), 20f * k, k % 2 == 0 ? CityLooks.Smoked : CityLooks.Stockfish);
                else
                {
                    StiltParts.Bar(r, CityLooks.Rope, new Vector3(x, eaves, edge), new Vector3(x, eaves - 0.3f, edge), 0.02f);
                    r.Add(SolidShape.Dome, k % 2 == 0 ? Wax : Tannin, new Vector3(x, eaves - 0.38f, edge), new Vector3(0.2f, 0.22f, 0.2f), Quaternion.identity);
                }
            }
        }
        StiltParts.Canopy(r, new Vector3(mid - 1.5f, 3.35f, deep - 3.6f), new Vector3(mid + 2.2f, 3.6f, deep - 3.3f), new Vector3(mid + 1.7f, 3.75f, deep + 0.2f), new Vector3(mid - 1.7f, 3.45f, deep + 0.1f), 0.22f, Tannin, seed);
        StiltParts.Canopy(r, new Vector3(mid + 6.1f, 3.05f, deep - 3.2f), new Vector3(mid + 7.6f, 3.0f, deep - 3.2f), new Vector3(mid + 7.6f, 2.9f, deep + 2.4f), new Vector3(mid + 6.1f, 3.1f, deep + 2.4f), 0.2f, CityLooks.Madder, seed + 1);
        foreach (var (x, z) in new[] { (mid - 1.5f, deep - 3.6f), (mid + 2.2f, deep - 3.3f), (mid + 1.7f, deep + 0.2f), (mid - 1.7f, deep + 0.1f) }) KitParts.Post(r, Mangrove, new Vector3(x, -0.3f, z), 4f, 0.13f);
        for (int k = 0; k < 9; k++)
        {
            float x = mid + new[] { -6.4f, -5.6f, -2.2f, 2.5f, 3.3f, 6.7f, 7.4f, 6.4f, -2.5f }[k] * scale, z = deep + new[] { 2.4f, 1.6f, 3.4f, -3.3f, -2.5f, 3.2f, 2.3f, -2.9f, 2.5f }[k];
            switch (k % 4)
            {
                case 0: StiltParts.Basket(r, new Vector3(x, 0f, z), 0.78f, 0.44f, Wares[k % 4][0], seed + k); break;
                case 1: StiltParts.Jar(r, new Vector3(x, 0f, z), 0.6f, 0.9f, k == 5 ? Wax : CityLooks.OldPlank, Black, seed + k); break;
                case 2: StiltParts.Basket(r, new Vector3(x, 0f, z), 0.6f, 0.3f, Wares[k % 4][1], seed + k); StiltParts.Basket(r, new Vector3(x + 0.5f, 0f, z + 0.25f), 0.5f, 0.34f, null, seed + k); break;
                default: StiltParts.CrabPot(r, new Vector3(x, 0f, z), 0.7f, 30f, seed + k); StiltParts.CrabPot(r, new Vector3(x + 0.1f, 0.43f, z), 0.62f, 60f, seed + k); break;
            }
        }
        r.Door(mid, 2.4f, 2.2f, 0f, 0f);
        r.Threshold(new Vector3(mid - 1f, 0f, 0f), new Vector3(mid + 1f, 2.1f, 0.6f), 0f);
        r.Room(new Vector3(mid - 0.55f, 0f, 0.4f), new Vector3(mid + 0.75f, 2.1f, d - 0.4f), false);
        foreach (var (ax, az, aw, ad, eaves, rise, along) in Awnings)
            r.Block(SolidShape.Prism, Nipa, new Vector3(mid + ax * scale - aw * 0.5f, eaves, deep + az - ad * 0.5f), new Vector3(mid + ax * scale + aw * 0.5f, eaves + rise, deep + az + ad * 0.5f), along ? 0f : 90f);
        r.Block(SolidShape.Box, Black, new Vector3(0f, -0.2f, 0f), new Vector3(w, 0f, d));
    }

    static readonly string[][] Wares =
    {
        new[] { CityLooks.Stockfish, Shell, CityLooks.Smoked }, new[] { Tannin, CityLooks.Madder, StiltParts.GreyNipa }, new[] { CityLooks.Madder, Wax, StiltParts.GreyNipa }, new[] { Shell, Tannin, CityLooks.Stockfish },
    };

    static void Spread(KitRecipe r, Vector3 c, float hx, float hz, int which, int seed)
    {
        var wares = Wares[which % 4];
        void Heap(float x, float z, int k)
        {
            float pick = U(seed + which, k, 6211), size = 0.62f + 0.72f * U(seed + which, k, 6213);
            var p = new Vector3(x + 0.34f * (U(seed + which, k, 6231) - 0.5f), 0f, z + 0.34f * (U(seed + which, k, 6233) - 0.5f));
            if (pick < 0.42f) StiltParts.Basket(r, p, 0.62f * size, 0.36f * size, wares[k % 3], seed + k);
            else if (pick < 0.6f) StiltParts.Jar(r, p, 0.46f * size, 0.66f * size, k % 3 == 0 ? Wax : CityLooks.OldPlank, Black, seed + k);
            else if (pick < 0.78f)
            {
                StiltParts.CrabPot(r, p, 0.56f * size, 40f * k, seed + k);
                if (k % 2 == 0) StiltParts.CrabPot(r, p + Vector3.up * (0.36f * size), 0.5f * size, 70f * k, seed + k + 9);
            }
            else
                for (int j = 0; j < 3; j++) r.Add(SolidShape.Round, j == 1 ? CityLooks.OldLimewash : wares[(j + 1) % 3] == Shell ? Tannin : wares[(j + 1) % 3], p + new Vector3(j == 2 ? 0.12f : 0.24f * j, 0.12f + (j == 2 ? 0.2f : 0f), 0f), new Vector3(0.23f, 0.85f, 0.23f), Quaternion.Euler(90f, 6f * j, 0f));
        }
        bool ends = which is 1 or 4;
        float outer = which == 1 ? -1f : 1f;
        int n = 0;
        if (ends)
        {
            float x = c.x + outer * (hx - 0.5f);
            for (float z = c.z - hz + 0.5f; z < c.z + hz - 0.3f; z += 0.72f, n++)
            {
                Heap(x + 0.1f * U(seed, n, 6215), z, n);
                if (U(seed + which, n, 6217) < 0.55f) Heap(x - outer * (0.72f + 0.15f * U(seed, n, 6219)), z + 0.2f, n + 20);
            }
            r.Begin(KitPart.Plank, Black);
            r.Box(Black, new Vector3(c.x - 0.45f - outer * 0.55f, 0.46f, c.z - 1.5f), new Vector3(c.x + 0.45f - outer * 0.55f, 0.55f, c.z + 1.5f));
            foreach (float z in new[] { -1.2f, 1.2f }) r.Box(StiltParts.GreyPole, new Vector3(c.x - 0.36f - outer * 0.55f, 0f, c.z + z - 0.07f), new Vector3(c.x + 0.36f - outer * 0.55f, 0.46f, c.z + z + 0.07f));
            for (int k = 0; k < 7; k++)
            {
                var p = new Vector3(c.x - outer * 0.55f + 0.2f * (k % 2 * 2 - 1), 0.55f, c.z - 1.25f + 0.41f * k);
                if (k % 3 == 1) StiltParts.Jar(r, p, 0.24f, 0.34f, Wax, Black, seed + k);
                else StiltParts.Basket(r, p, 0.36f, 0.16f, wares[k % 3], seed + k);
            }
        }
        else
        {
            float side = which == 2 ? -1f : 1f, z = c.z + side * (hz - 0.5f);
            for (float x = c.x - hx + 0.45f; x < c.x + hx - 0.3f; x += 0.74f, n++)
            {
                Heap(x, z + 0.1f * U(seed, n, 6215), n + 40);
                if (U(seed + which, n, 6217) < 0.6f) Heap(x + 0.25f, z - side * (0.75f + 0.15f * U(seed, n, 6219)), n + 60);
            }
        }
        r.Begin(KitPart.Panel, Mat);
        r.Box(Mat, new Vector3(c.x - hx * 0.55f, 0f, c.z - hz * 0.4f), new Vector3(c.x + hx * 0.3f, 0.02f, c.z + hz * 0.45f));
        r.Place(Piece("root stool"), c.x + (ends ? outer * 0.7f : -0.9f), c.z + (ends ? 0.9f : 0f), 40f, 0f);
    }

    static void TempleOf(KitRecipe r, SettlementBuilding h, Func<Vector2, float> below, float sea)
    {
        int seed = h.seed;
        float half = h.wide * 0.5f, cx = half, cz = h.deep * 0.5f, reach = half - 0.35f, step = h.floor - StiltQuarter.WalkLevel, stairs = 3.2f;
        var c = new Vector3(cx, 0f, cz);
        Vector3 On(float degrees, float out_, float y) => c + new Vector3(Mathf.Sin(degrees * Mathf.Deg2Rad), 0f, -Mathf.Cos(degrees * Mathf.Deg2Rad)) * out_ + Vector3.up * y;
        r.Begin(KitPart.Decking, Black);
        int boards = Mathf.RoundToInt(reach * 2f / 0.31f);
        for (int k = 0; k < boards; k++)
        {
            float z = -reach + (k + 0.5f) * reach * 2f / boards, x = Mathf.Sqrt(Mathf.Max(0f, reach * reach - z * z)) - 0.05f - 0.08f * U(seed, k, 6201);
            if (z < -reach + 0.35f) continue;
            float cut = z < -reach + stairs - 0.35f ? 2.3f : 0f;
            float well = Mathf.Abs(z) < StiltHeart.Well ? Mathf.Sqrt(StiltHeart.Well * StiltHeart.Well - z * z) : 0f;
            if (well > 0f) cut = well;
            if (cut <= 0f) r.Box(StiltParts.BoardLook(seed, k, 0.62f), new Vector3(cx - x, -StiltParts.Board, cz + z - 0.145f), new Vector3(cx + x, -0.01f * U(seed, k, 6203), cz + z + 0.145f));
            else
                foreach (float s in new[] { -1f, 1f })
                    if (x > cut + 0.1f) r.Box(StiltParts.BoardLook(seed, k, 0.62f), new Vector3(cx + (s < 0 ? -x : cut), -StiltParts.Board, cz + z - 0.145f), new Vector3(cx + (s < 0 ? -cut : x), 0f, cz + z + 0.145f));
        }
        int treads = Mathf.CeilToInt(step / 0.18f);
        r.Begin(KitPart.Stair, Black);
        float zs = cz - reach + 0.05f;
        for (int k = 1; k <= treads; k++)
        {
            float y = -step + step * k / (treads + 1f), a = zs + stairs * (k - 1f) / treads - 0.35f, b = a + stairs / treads + 0.04f;
            r.Box(StiltParts.BoardLook(seed, k, 0.55f), new Vector3(cx - 2.25f, y - 0.1f, a), new Vector3(cx + 2.25f, y, b));
        }
        r.Begin(KitPart.Decking, Black);
        for (int k = 0; k < 6; k++) r.Box(StiltParts.BoardLook(seed, k + 90, 0.6f), new Vector3(cx - 2.6f, -step - 0.02f - StiltParts.Board, zs - 0.34f - 0.3f * (k + 1) + 0.01f), new Vector3(cx + 2.6f, -step - 0.02f, zs - 0.34f - 0.3f * k));
        r.Begin(KitPart.Post, Mangrove);
        foreach (float s in new[] { -1f, 1f }) StiltParts.Bar(r, Mangrove, new Vector3(cx + s * 2.2f, below(new Vector2(cx + s * 2.2f, zs - 1.7f)) - 0.5f, zs - 1.7f), new Vector3(cx + s * 2.2f, -step - 0.1f, zs - 1.7f), 0.26f);
        foreach (float s in new[] { -1f, 1f })
        {
            StiltParts.Slat(r, Mangrove, new Vector3(cx + s * 2.32f, -step - 0.1f, zs - 0.4f), new Vector3(cx + s * 2.32f, -0.05f, zs + stairs - 0.35f), 0.12f, 0.34f, Vector3.right);
            KitParts.Post(r, Mangrove, new Vector3(cx + s * 2.42f, -step - 0.2f, zs - 0.35f), 2.7f, 0.24f);
            r.Add(SolidShape.Round, Shell, new Vector3(cx + s * 2.42f, -step + 2.4f, zs - 0.35f), new Vector3(0.34f, 0.2f, 0.34f), Quaternion.identity);
            StiltParts.Lamp(r, new Vector3(cx + s * 2.42f, -step + 2.4f, zs - 0.62f), 0.36f, seed + (int)s);
        }
        const float eaves = 3.05f;
        for (int k = 0; k < 24; k++)
        {
            float a = 15f * k + 15f;
            if (Mathf.Abs(Mathf.DeltaAngle(a, 0f)) < 8f) continue;
            bool main = k % 2 == 0;
            float out_ = reach - 0.45f, g = below(new Vector2(On(a, out_, 0f).x, On(a, out_, 0f).z)) - 0.5f;
            var head = On(a, out_, -StiltParts.Board);
            StiltParts.Stilt(r, On(a, out_ + 0.35f, g), head, main ? 0.4f : 0.28f, sea, seed + k, main);
            if (!main) continue;
            r.Begin(KitPart.Post, Mangrove);
            StiltParts.Bar(r, Mangrove, On(a, out_, 0f), On(a, out_ - 0.25f, eaves + 0.05f), 0.34f);
            for (int m = 0; m < 4; m++) r.Add(SolidShape.Round, Shell, On(a, out_ + 0.32f - 0.02f * m, sea + 0.35f + 0.42f * m), new Vector3(0.45f, 0.07f, 0.45f), Quaternion.identity);
            foreach (float s in new[] { -1f, 1f }) StiltParts.Bar(r, Mangrove, On(a, out_ - 0.15f, eaves - 0.85f), On(a + s * 5f, out_ - 0.22f, eaves - 0.05f), 0.12f);
        }
        for (int k = 0; k < 8; k++)
        {
            float a = 45f * k + 22.5f, g = below(new Vector2(On(a, 4.4f, 0f).x, On(a, 4.4f, 0f).z)) - 0.5f;
            StiltParts.Stilt(r, On(a, 4.4f, g), On(a, 4.4f, -StiltParts.Board), 0.42f, sea, seed + 40 + k);
            r.Begin(KitPart.Post, Mangrove);
            StiltParts.Bar(r, Mangrove, On(a, 4.4f, 0f), On(a, 3.05f, LookoutUp + 2.95f), 0.4f);
            foreach (float y in new[] { 1.1f, 1.45f }) r.Add(SolidShape.Round, y < 1.3f ? Shell : Tannin, On(a, 4.4f - y * 0.14f, y), new Vector3(0.5f, 0.2f, 0.5f), Quaternion.identity);
        }
        r.Begin(KitPart.Beam, Mangrove);
        for (int k = 0; k < 12; k++)
        {
            StiltParts.Bar(r, Mangrove, On(30f * k + 15f, reach - 0.7f, eaves - 0.02f), On(30f * k + 45f, reach - 0.7f, eaves - 0.02f), 0.22f);
            if (k < 11) StiltParts.Bar(r, Mangrove, On(30f * k + 15f, reach - 0.35f, -0.45f), On(30f * k + 45f, reach - 0.35f, -0.45f), 0.24f);
        }
        float skirt = reach + 1.35f;
        (float reach, float up) Low(float v) => (Mathf.Lerp(skirt, 3.75f, 1f - Mathf.Pow(1f - v, 1.3f)), (LookoutUp - eaves + 0.25f) * (0.42f * v + 0.58f * v * v));
        StiltParts.Hat(r, c + Vector3.up * (eaves - 0.45f), Low, 32, 0f, seed, 0.38f, 0.55f, 1.05f, false, 420);
        r.Begin(KitPart.Beam, StiltParts.GreyPole);
        for (int k = 0; k < 24; k++)
            for (int m = 0; m < 6; m++)
            {
                var (a0, u0) = Low(0.03f + 0.155f * m);
                var (a1, u1) = Low(0.03f + 0.155f * (m + 1f));
                StiltParts.Bar(r, StiltParts.GreyPole, On(15f * k + 7.5f, a0, eaves - 0.45f + u0 + 0.2f), On(15f * k + 7.5f, a1, eaves - 0.45f + u1 + 0.2f), 0.09f);
            }
        const int sides = 16;
        for (int k = 0; k < sides; k++)
        {
            float a = 360f * (k + 0.5f) / sides, wide = 2f * 3.7f * Mathf.Tan(Mathf.PI / sides) + 0.06f;
            r.Add(SolidShape.Box, Shell, On(a, 3.68f, LookoutUp - 0.12f), new Vector3(wide, 0.34f, 0.14f), Quaternion.Euler(0f, -a, 0f));
            StiltParts.Bar(r, Mangrove, On(a, 3.62f, LookoutUp), On(a, 3.72f, LookoutUp + 1.08f), 0.1f);
            StiltParts.Bar(r, Mangrove, On(a, 3.72f, LookoutUp + 1.05f), On(a + 360f / sides, 3.72f, LookoutUp + 1.05f), 0.1f);
            StiltParts.Bar(r, Mangrove, On(a, 3.68f, LookoutUp + 0.58f), On(a + 360f / sides, 3.68f, LookoutUp + 0.58f), 0.06f);
        }
        float upper = LookoutUp + 2.75f, crown = h.eaves + h.rise - upper;
        StiltParts.Hat(r, c + Vector3.up * (upper - 0.35f), v => (4.75f * Mathf.Pow(1f - 0.965f * v, 1.5f), crown * (0.55f * v + 0.45f * v * v)), 20, 0f, seed + 3, 0.3f, 0.52f, 0.95f, true, 330);
        r.Begin(KitPart.Beam, Mangrove);
        for (int k = 0; k < 8; k++) StiltParts.Bar(r, Mangrove, On(45f * k + 22.5f, 3.1f, upper + 0.15f), On(45f * k + 67.5f, 3.1f, upper + 0.15f), 0.2f);
        var tip = c + Vector3.up * (upper + crown);
        KitParts.Post(r, Mangrove, tip - Vector3.up * 0.4f, 1.5f, 0.13f);
        StiltParts.Heron(r, tip + Vector3.up * 1.05f, 2.1f, 205f);
        for (int k = 0; k < 12; k++)
        {
            float a = 30f * k + 30f;
            if (Mathf.Abs(Mathf.DeltaAngle(a, 0f)) < 28f) continue;
            StiltParts.Rail(r, On(a - 14f, reach - 0.45f, 0f), On(a + 14f, reach - 0.45f, 0f), 0.95f, seed + k);
            if (k % 2 == 0) StiltParts.Hung(r, On(a - 10f, reach - 0.75f, eaves - 0.12f), On(a + 10f, reach - 0.75f, eaves - 0.12f), 0.55f, k % 4 == 0 ? Tannin : CityLooks.Madder, seed + k, 0.12f, 6);
            StiltParts.Lamp(r, On(a, reach - 0.9f, eaves - 0.05f), 0.4f, seed + k);
        }
        StiltHeart.Lay(r, On, c, LookoutUp, reach, eaves, sea, below(new Vector2(cx, cz)), seed);
        r.Door(cx, 4.4f, 2.4f, cz - reach + stairs - 0.35f, 0f);
        r.Threshold(new Vector3(cx - 1.9f, 0f, cz - reach + stairs - 0.35f), new Vector3(cx + 1.9f, 2.3f, cz - reach + stairs + 0.6f), cz - reach + stairs - 0.35f);
        r.Room(new Vector3(cx - 1.8f, 0f, cz - reach + stairs), new Vector3(cx + 1.8f, 2.3f, cz - 4.9f), false);
        r.Block(SolidShape.Cone, Nipa, new Vector3(cx - skirt, eaves - 0.4f, cz - skirt), new Vector3(cx + skirt, LookoutUp + 1f, cz + skirt));
        r.Block(SolidShape.Cone, Nipa, new Vector3(cx - 4.7f, upper, cz - 4.7f), new Vector3(cx + 4.7f, upper + crown, cz + 4.7f));
        r.Block(SolidShape.Round, Mangrove, new Vector3(cx - 4.4f, -3f, cz - 4.4f), new Vector3(cx + 4.4f, upper, cz + 4.4f));
    }
}
