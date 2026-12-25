using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Who lives behind each door of the white salt city's quarter and what is therefore in their rooms (docs/design/studies/city-from-ground/quarters/salt/kinds.md): a household's trade fills the front room, its beds the sleeping rooms and the roof, its cushions, tray and one thing only it has the great room under the wind tower; a raker's vault holds one room and a loft. Set out by SaltRoom, so that every bed, table and oven is walked to from the door.
public static class SaltRooms
{
    const string Pink = SaltParts.Pink, Deep = SaltParts.Deep, Bush = SaltParts.Bush, Rose = SaltParts.Rose, Old = SaltParts.Old, Pillar = SaltParts.Pillar, Linen = CityLooks.Linen, Glass = SaltParts.Glass, Frond = SaltParts.Frond, Palm = SaltParts.Palm;

    public static readonly Dictionary<string, (string work, string own, string ground, string said)> Trades = new()
    {
        ["gate keeper"] = ("ropes", "scales", Deep, "the scales the first gate keeper weighed the first load on"),
        ["chief weigher"] = ("scales", "weights", Rose, "seven weights of salt, each cut from the one before"),
        ["rope twister"] = ("ropes", "yokes", Bush, "the yokes her mother carried water on"),
        ["mat weaver"] = ("loom", "feathers", Frond, "a rack of flamingo feathers for the finest mats"),
        ["lamp maker"] = ("panes", "crystals", Linen, "crystals grown on strings, for lamps not made yet"),
        ["flock reader"] = ("feathers", "stilts", Pink, "the stilts he waded to the nests on as a boy"),
        ["midwife"] = ("yokes", "cradle", Linen, "the cradle every child of the quarter has slept in"),
        ["crystal grower"] = ("crystals", "carvings", Rose, "a flock of birds carved in salt"),
        ["water steward"] = ("yokes", "brine clock", Deep, "a brine clock, to share the water by"),
        ["salt carver"] = ("carvings", "drums", Pillar, "three drums, for when his hands are cut"),
        ["pan keeper"] = ("pan map", "brine clock", Pink, "every pan of the city on one table, filled by hand each dawn"),
        ["date grower"] = ("dates", "ropes", Bush, "the climbing ropes, one for each tree"),
        ["barge captain"] = ("barge", "nets", Deep, "a model of the barge that did not come home"),
        ["teacher"] = ("pan map", "drums", Linen, "drums, to count by"),
        ["baker"] = ("loaves", "tiles", Frond, "tiles pressed by the children"),
        ["tile maker"] = ("tiles", "weights", Rose, "tiles for the pools, before the blue goes on"),
        ["dyer"] = ("vats", "loom", Deep, "the loom she weaves her own cloth on"),
        ["salter"] = ("scales", "weights", Pillar, "weights nobody else may touch"),
        ["date seller"] = ("dates", "loaves", Bush, "date bread, baked at night"),
        ["glass seller"] = ("panes", "crystals", Pink, "the first glass he blew, crooked"),
        ["inn"] = ("barge", "drums", Pink, "a drum for any guest who can play it"),
    };

    static readonly (string work, string own, string said)[] Rakers =
    {
        ("rakes", "drums", "a drum, played on the last evening of the harvest"), ("nets", "barge", "a toy barge that floats in the brine"), ("rakes", "feathers", "feathers, sorted by pink"), ("shrimp", "nets", "a net for shrimp, mended all over"),
        ("rakes", "carvings", "salt beasts cut with a rake's tooth"), ("shrimp", "stilts", "stilts, for all six of them"), ("rakes", "loom", "half a loom, and half a blanket"), ("nets", "crystals", "a crystal as big as a fist, not for sale"),
        ("rakes", "weights", "a false weight, kept as a warning"), ("shrimp", "yokes", "the old yoke, worn to the shoulder"), ("rakes", "brine clock", "a brine clock of their own making"),
    };

    public static string SaidOf(SettlementBuilding h) => h.kit == SaltQuarterKit.Vault ? Rakers[RakerOf(h)].said : Trades.TryGetValue(h.household.use, out var t) ? t.said : null;

    static int RakerOf(SettlementBuilding h) => int.TryParse(h.household.use.Split(' ').Last(), out int n) ? n % Rakers.Length : 0;

    public static void Furnish(KitRecipe r, SettlementBuilding h, SaltCourtHouses.CourtPlan c, float work0, float work1, float workDoor, float cookDoor, string dado)
    {
        int seed = h.seed, people = People(h);
        var (work, own, ground, _) = Trades[h.household.use];
        float w = c.w, d = c.d, t = c.t, ti = c.ti, x1 = w - t;
        string home = h.household.name, a = seed % 2 == 0 ? Pink : Deep, b = seed % 2 == 0 ? Rose : Linen;
        if (c.shop) ShopRoom(r, h, c, work, seed);
        else
        {
            var room = new SaltRoom(r, home, work0, t, work1, c.front, 0f, new Vector2(workDoor, c.front - 0.1f)).Keep(workDoor - 0.6f, c.front - 0.95f, workDoor + 0.6f, c.front);
            WorkRoomThings(work0, work1, seed, work, a, b, room);
            foreach (var extra in new[] { "cushions", "crocks", "baskets" }) r.placed.Remove("left out: " + extra);
            Dado(r, dado, work0, t, work1, c.front, false);
        }
        if (c.kitchen > 0f)
        {
            var cook = new SaltRoom(r, home, c.kitchen + 0.13f, t, x1, c.front, 0f, new Vector2(cookDoor, c.front - 0.1f)).Keep(cookDoor - 0.55f, c.front - 0.9f, cookDoor + 0.55f, c.front);
            cook.Against(3, "jar oven", 1.26f, 1.16f, SaltThings.Oven(seed), 0.2f);
            cook.Against(0, "crocks", 1.05f, 0.54f, SaltThings.Crocks(2, seed), 0.1f);
            cook.Hung(2, "shelf", 0.35f, 1.4f, SaltThings.Shelf(seed + 1, Rose, Pillar, CityLooks.OchreBoard));
            cook.Lamp(0.4f, 0.5f, SaltQuarterKit.Ceiling);
        }
        bool elsewhere = false;
        float z0 = c.back + ti, z1 = d - t, archMid = (t + c.split) * 0.5f;
        var great = new SaltRoom(r, home, t, z0, c.split, z1, 0f, new Vector2(archMid, z0 + 0.1f)).Keep(c.split - 1.0f, z0 + 0.1f, c.split, z0 + 1.35f);
        great.Middle("rug", Mathf.Min(2.6f, c.split - t - 1.2f), 1.5f, SaltThings.Rug(ground, ground == Deep ? Rose : Deep, Mathf.Min(2.6f, c.split - t - 1.2f), 1.5f), 0.5f, 0.45f, 0f, true);
        great.Against(1, "cushions", 2f, 0.95f, SaltThings.Cushions(a, b, false), 0.62f);
        great.Middle("low tray", 1f, 1f, SaltThings.Tray(seed % 3 == 0 ? Pillar : Rose, seed), 0.48f, 0.36f);
        great.Against(2, own, own == "cradle" ? 1.15f : 2f, own == "cradle" ? 0.66f : 0.95f, own == "cradle" ? SaltThings.Cradle() : SaltTradeThings.Trade(own, seed + 1), 0.35f);
        if (r.placed.Remove("left out: " + own)) elsewhere = true;
        great.Against(1, "water jar", 0.62f, 0.58f, SaltThings.WaterJar(seed), 0.02f);
        if (c.kitchen <= 0f || c.shop) great.Against(2, "crocks", 1.05f, 0.54f, SaltThings.Crocks(2, seed), 0.1f);
        great.Hung(3, "hanging", 0.68f, 2.35f, SaltThings.Hanging(ground == Deep ? Rose : Deep, ground == Deep ? Deep : Linen, seed, 1.0f, 1.3f));
        great.Lamp(0.55f, 0.35f, SaltQuarterKit.Ceiling);
        var sleep = new SaltRoom(r, home, c.split + 0.25f, z0, x1, z1, 0f, new Vector2(c.split + 0.35f, z0 + 0.72f)).Keep(c.split + 0.25f, z0 + 0.2f, c.split + 0.95f, z0 + 1.25f);
        int beds = 0, sleepers = people;
        if (c.inn) sleepers = 9;
        void Bed(SaltRoom room, int wall, float from, int sleeps = 1)
        {
            if (beds >= sleepers) return;
            int before = room.leftOut.Count;
            room.Against(wall, "string bed", 1.98f, sleeps > 1 ? 1.42f : 0.98f, SaltThings.StringBed(beds % 2 == 0 ? a : Rose, sleeps), from);
            if (room.leftOut.Count == before) beds += sleeps;
            else r.placed.Remove("left out: string bed");
        }
        bool pair = people >= 3 && !c.inn;
        Bed(sleep, 1, 0.9f, pair ? 2 : 1);
        if (!c.tall || c.inn || people > 4) Bed(sleep, 3, 0.2f);
        if (elsewhere)
        {
            sleep.Against(0, own, 2f, 0.95f, SaltTradeThings.Trade(own, seed + 1), 1f);
            if (r.placed.Remove("left out: " + own)) SaltThings.Put(r, own, c.split + 1.5f, 1.35f, z1 - 0.35f, 180f, k => k.Place(Small(own, seed), 0f, 0f, 0f, 0f));
        }
        sleep.Against(3, "chest", 1.06f, 0.56f, SaltThings.Chest(seed % 2 == 0 ? Palm : Rose, Pink), 0.1f);
        sleep.Hung(2, "clothes", 0.75f, 1.75f, SaltThings.Clothes(seed, Linen, a, Bush));
        sleep.Lamp(0.5f, 0.5f, SaltQuarterKit.Ceiling);
        float tower = h.household.standing == Standing.High ? 2.35f : 2.05f;
        if (c.tall)
        {
            float set = c.back + 1.12f + 0.28f, door = w * 0.62f;
            var up = new SaltRoom(r, home, t, set, x1, z1, SaltQuarterKit.Roof, new Vector2(door, set + 0.1f)).Keep(door - 0.6f, set, door + 0.6f, set + 0.95f).Filled(t, z1 - tower, t + tower, z1);
            for (int k = 0; k < (c.inn ? 6 : 4); k++) Bed(up, k % 2 == 0 ? 1 : 3, k < 2 ? 0.95f : 0.4f);
            UpperRoomThings(r, c, seed, t, home, up);
        }
        else
        {
            var roof = new SaltRoom(r, home, t, c.back + 0.25f, x1, z1, SaltQuarterKit.Roof, new Vector2(c.stairX + 0.45f, c.back + 0.3f)).Keep(c.stairX - 0.2f, c.back, x1, c.back + 1.1f).Filled(t, z1 - tower - 0.12f, t + tower + 0.12f, z1);
            for (int k = 0; k < 4; k++) Bed(roof, k % 2 == 0 ? 1 : 3, 0.95f - 0.3f * k);
            roof.Against(1, "string bed", 1.98f, 0.98f, SaltThings.StringBed(Rose), 0.95f);
            roof.Against(0, "cushions", 2f, 0.95f, SaltThings.Cushions(a, b), 0.3f);
            roof.Against(3, "crocks", 0.52f, 0.54f, SaltThings.Crocks(1, seed + 2), 0.5f);
            foreach (var extra in new[] { "string bed", "cushions", "crocks" }) r.placed.Remove("left out: " + extra);
            roof.Middle("roof mat", 1.9f, 0.9f, SaltThings.Rug(Bush, Frond, 1.9f, 0.9f), 0.45f, 0.3f, 0f, true);
            RoofShade(r, seed, t, x1, z1, tower);
        }
        for (int k = beds; k < sleepers; k++) great.Against(k % 2 == 0 ? 3 : 1, "mat to sleep on", 1.86f, 0.84f, SaltThings.RolledBed(a), 0.5f);
        if (r.placed.Contains("left out: mat to sleep on")) r.placed.Add("a sleeper with no bed");
        r.Threshold(new Vector3(workDoor > 0f ? workDoor - 0.35f : t + 0.4f, 0f, c.front - 0.4f), new Vector3(workDoor > 0f ? workDoor + 0.35f : t + 1.1f, 2f, c.court0 + 0.4f), c.front + 0.2f);
        if (dado != null && !c.shop) Dado(r, dado, t, z0, c.split, z1, true, true, false);
        Dado(r, dado == Rose ? Old : Rose, c.split + 0.25f, z0, x1, z1, true, false);
    }

    static void RoofShade(KitRecipe r, int seed, float t, float x1, float z1, float tower)
    {
        float px = t + tower + 0.4f;
        r.Begin(KitPart.Post, Palm);
        foreach (float x in new[] { px, x1 - 0.12f }) SaltParts.Bar(r, Palm, new Vector3(x, SaltQuarterKit.Roof, z1 - 1.95f), new Vector3(x, SaltQuarterKit.Roof + 2.15f, z1 - 1.95f), 0.08f);
        SaltParts.Bar(r, Palm, new Vector3(px - 0.2f, SaltQuarterKit.Roof + 2.12f, z1 - 1.95f), new Vector3(x1, SaltQuarterKit.Roof + 2.12f, z1 - 1.95f), 0.07f);
        if (seed % 2 == 0) SaltParts.Matting(r, new Vector3(px, SaltQuarterKit.Roof + 2.2f, z1 - 2f), x1 - px - 0.1f, 2f, true, seed + 6, Bush, 0.1f);
        else SaltParts.Awning(r, new Vector3(px, SaltQuarterKit.Roof + 2.3f, z1), new Vector3(x1, SaltQuarterKit.Roof + 2.3f, z1), new Vector3(x1, SaltQuarterKit.Roof + 2.12f, z1 - 1.95f), new Vector3(px, SaltQuarterKit.Roof + 2.12f, z1 - 1.95f), seed % 3 == 0 ? Deep : Pink, 0.3f, seed);
    }

    static void WorkRoomThings(float work0, float work1, int seed, string work, string a, string b, SaltRoom room)
    {
        room.Against(0, work, 2.1f, 0.95f, SaltTradeThings.Trade(work, seed), 0.5f);
        room.Against(work1 - work0 > 3.4f ? 3 : 2, "work bench", 1.3f, 0.66f, SaltThings.Bench(1.3f, seed % 2 == 0 ? Rose : Palm, seed), 0.3f);
        room.Against(2, "baskets", 0.7f, 0.6f, k => SaltParts.Basket(k, new Vector3(0f, 0f, 0.32f), 0.58f, 0.42f, Pillar, seed), 0.8f);
        room.Hung(3, "shelf", 0.4f, 1.45f, SaltThings.Shelf(seed, Pillar, Glass, Rose));
        room.Against(1, "cushions", 2f, 0.95f, SaltThings.Cushions(b, a), 0.9f);
        room.Against(2, "crocks", 1.05f, 0.54f, SaltThings.Crocks(2, seed + 3), 0.2f);
        room.Middle("rug", 1.7f, 1f, SaltThings.Rug(b, a, 1.7f, 1f), 0.5f, 0.5f, 0f, true);
        room.Hung(0, "hanging", 0.12f, 2.35f, SaltThings.Hanging(a, Linen, seed + 9, 0.8f, 1.1f));
        room.Lamp(0.5f, 0.55f, SaltQuarterKit.Ceiling);
    }

    static void UpperRoomThings(KitRecipe r, SaltCourtHouses.CourtPlan c, int seed, float t, string home, SaltRoom up)
    {
        string spare = new[] { "loom", "nets", "carvings", "ropes", "feathers" }[seed % 5];
        up.Against(1, spare, 2f, 0.95f, SaltTradeThings.Trade(spare, seed + 4), 0.7f);
        up.Against(3, "crocks", 1.05f, 0.54f, SaltThings.Crocks(2, seed + 5), 0.9f);
        up.Hung(1, "shelf", 0.42f, 1.5f, SaltThings.Shelf(seed + 7, Pillar, Rose, Glass));
        up.Against(2, "chest", 1.06f, 0.56f, SaltThings.Chest(Rose, Linen), 0f);
        up.Hung(1, "hanging", 0.66f, 2.1f, SaltThings.Hanging(Pink, Deep, seed + 2, 0.9f, 1f));
        up.Middle("rug", 1.6f, 0.9f, SaltThings.Rug(Bush, Rose, 1.6f, 0.9f), 0.7f, 0.5f, 0f, true);
        up.Lamp(0.62f, 0.5f, 2.45f);
        var walk = new SaltRoom(r, home, t, c.back + 0.2f, c.stairX - 0.1f, c.back + 1.08f, SaltQuarterKit.Roof, new Vector2(c.stairX - 0.2f, c.back + 0.6f));
        walk.Against(2, "crocks", 0.52f, 0.5f, SaltThings.Crocks(1, seed), 0.5f);
    }

    static void Dado(KitRecipe r, string look, float x0, float z0, float x1, float z1, bool rear = true, bool left = true, bool right = true)
    {
        r.Within = true;
        r.Begin(KitPart.Panel, look);
        float high = 0.82f;
        if (!rear)
        {
            r.Box(look, new Vector3(x0, 0f, z0), new Vector3(x1, high, z0 + 0.012f));
            r.Box(Deep, new Vector3(x0, high, z0), new Vector3(x1, high + 0.05f, z0 + 0.014f));
        }
        else r.Box(look, new Vector3(x0, 0f, z1 - 0.012f), new Vector3(x1, high, z1));
        if (right) r.Box(look, new Vector3(x1 - 0.012f, 0f, z0), new Vector3(x1, high, z1));
        if (left) r.Box(look, new Vector3(x0, 0f, z0), new Vector3(x0 + 0.012f, high, z1));
        if (rear) r.Box(Deep, new Vector3(x0, high, z1 - 0.014f), new Vector3(x1, high + 0.05f, z1));
        if (right) r.Box(Deep, new Vector3(x1 - 0.014f, high, z0), new Vector3(x1, high + 0.05f, z1));
        if (left) r.Box(Deep, new Vector3(x0, high, z0), new Vector3(x0 + 0.014f, high + 0.05f, z1));
        r.Within = false;
    }

    static void ShopRoom(KitRecipe r, SettlementBuilding h, SaltCourtHouses.CourtPlan c, string work, int seed)
    {
        float t = c.t, x1 = c.w - c.t, door = t + 0.76f, each = (c.w - 1.2f) / (c.inn ? 3 : 2), first = 0.6f + each * 0.5f;
        var room = new SaltRoom(r, h.household.name, t, t, x1, c.front, 0f, new Vector2(first, t + 0.1f)).Keep(door - 0.6f, c.front - 1f, door + 0.6f, c.front).Keep(first - 0.7f, t, first + 0.7f, t + 0.8f).Keep(first, c.front * 0.5f - 0.35f, door, c.front * 0.5f + 0.35f);
        if (c.inn)
        {
            room.Middle("low tray", 1f, 1f, SaltThings.Tray(Rose, seed), 0.42f, 0.4f);
            room.Middle("low tray", 1f, 1f, SaltThings.Tray(Pillar, seed + 1), 0.74f, 0.4f);
            for (int k = 0; k < 3; k++) room.Against(1, "cushions", 2f, 0.95f, SaltThings.Cushions(k % 2 == 0 ? Pink : Deep, Rose), 0.45f + 0.25f * k);
            room.Against(3, "jar oven", 1.26f, 1.16f, SaltThings.Oven(seed), 0.5f);
            room.Against(1, work, 2f, 0.95f, SaltTradeThings.Trade(work, seed), 1f);
            room.Hung(1, "hanging", 0.3f, 2.5f, SaltThings.Hanging(Deep, Linen, seed, 1.5f, 1.5f)).Hung(1, "hanging", 0.46f, 2.5f, SaltThings.Hanging(Rose, Deep, seed + 1, 1.2f, 1.4f)).Hung(1, "shelf", 0.86f, 1.4f, SaltThings.Shelf(seed, Glass, Rose, Pillar)).Hung(3, "hanging", 0.5f, 2.5f, SaltThings.Hanging(Pink, Deep, seed + 2, 2f, 1.4f));
            room.Lamp(0.4f, 0.5f, SaltQuarterKit.Ceiling).Lamp(0.75f, 0.5f, SaltQuarterKit.Ceiling);
            return;
        }
        room.Middle("counter", 2.3f, 0.6f, SaltThings.Bench(2.3f, h.household.use switch { SaltCourtHouses.Dyer => Deep, SaltCourtHouses.DateSeller => CityLooks.DarkWood, SaltCourtHouses.Salter => Pillar, _ => Glass }, seed), 0.72f, 0.22f);
        room.Against(1, work, 2.1f, 0.95f, SaltTradeThings.Trade(work, seed), 1f);
        room.Against(3, "shelf stand", 1.3f, 0.66f, SaltThings.Bench(1.3f, Rose, seed + 2), 0.6f);
        room.Hung(3, "shelf", 0.5f, 1.5f, SaltThings.Shelf(seed, Pillar, Glass, Pink, Rose));
        if (h.household.use == SaltCourtHouses.Dyer)
            for (int k = 0; k < 6; k++)
                SaltThings.Put(r, "cloth hung to sell", t + 1.6f + 1.15f * k, SaltQuarterKit.Ceiling - 0.2f, c.front - 0.75f - 0.25f * (k % 2), 0f, y => SaltParts.Washing(y, new Vector3(-0.62f, 0f, 0f), new Vector3(0.62f, 0f, 0f), seed + k, new[] { Pink, Deep, Rose, Linen }[k % 4]));
        room.Hung(1, "hanging", 0.55f, 2.6f, SaltThings.Hanging(h.household.use == SaltCourtHouses.Dyer ? Pink : Linen, Deep, seed, 1.2f, 0.95f));
        room.Lamp(0.55f, 0.5f, SaltQuarterKit.Ceiling);
    }

    public static int People(SettlementBuilding h) => 2 + (int)(SaltParts.U(h.seed, 12, 8401) * (h.kit == SaltQuarterKit.Vault ? 2.99f : 3.99f));

    public const float Loft = 2.12f;

    public static void Raker(KitRecipe r, SettlementBuilding h, float x0, float x1, float z0, float z1, float crown, float door)
    {
        int seed = h.seed, people = People(h);
        var (work, own, _) = Rakers[RakerOf(h)];
        float from = z1 - 2.75f, mid = (x0 + x1) * 0.5f, lx = LadderHead(h).x;
        string home = h.household.name;
        r.Begin(KitPart.Decking, Palm);
        for (int k = 0; k < 9; k++) r.Box(k % 3 == 1 ? SaltParts.GreyPalm : Palm, new Vector3(x0 + 0.02f, Loft - 0.09f, from + (z1 - from) * k / 9f), new Vector3(x1 - 0.02f, Loft, from + (z1 - from) * (k + 1f) / 9f - 0.015f));
        foreach (float x in new[] { x0 + 0.12f, x1 - 0.12f, door < mid ? x0 + 1.35f : x1 - 1.35f }) SaltParts.Bar(r, Palm, new Vector3(x, 0f, from + 0.08f), new Vector3(x, Loft + (Mathf.Abs(x - mid) < 1.2f ? 0.85f : -0.05f), from + 0.08f), 0.12f);
        SaltParts.Bar(r, Palm, new Vector3(x0, Loft - 0.15f, from + 0.08f), new Vector3(x1, Loft - 0.15f, from + 0.08f), 0.13f);
        float rail0 = lx > mid ? x0 + 0.5f : lx + 0.42f, rail1 = lx > mid ? lx - 0.42f : x1 - 0.5f;
        SaltParts.Bar(r, Palm, new Vector3(rail0, Loft + 0.8f, from + 0.08f), new Vector3(rail1, Loft + 0.8f, from + 0.08f), 0.05f);
        SaltParts.Ladder(r, LadderFoot(h), LadderHead(h), 0.5f, 0.75f);
        var room = new SaltRoom(r, home, x0 + 0.02f, z0, x1 - 0.02f, z1, 0f, new Vector2(door, z0 + 0.1f)).Keep(door - 0.62f, z0, door + 0.62f, z0 + 1.05f).Keep(lx - 0.5f, from - 1.5f, lx + 0.5f, from + 0.1f);
        int beds = 0;
        room.Against(1, "string bed", 1.98f, people > 3 ? 1.42f : 0.98f, SaltThings.StringBed(seed % 2 == 0 ? Pink : Bush, people > 3 ? 2 : 1), door < mid ? 0.95f : 0.05f);
        beds += people > 3 ? 2 : 1;
        room.Against(door < mid ? 3 : 2, "jar oven", 1.26f, 1.16f, SaltThings.Oven(seed), 0f);
        room.Middle("low tray", 1f, 1f, SaltThings.Tray(Rose, seed), 0.5f, 0.42f);
        room.Against(door < mid ? 2 : 3, work, 1.7f, work == "rakes" ? 0.5f : 0.6f, SaltTradeThings.Trade(work, seed), 0.45f);
        room.Against(1, "crocks", 0.52f, 0.54f, SaltThings.Crocks(1, seed), 0.5f);
        room.Against(door < mid ? 2 : 3, "water jar", 0.6f, 0.58f, SaltThings.WaterJar(seed), 0.98f);
        room.Against(door < mid ? 2 : 3, "cushions", 2f, 0.95f, SaltThings.Cushions(Pink, Bush), 0.1f);
        r.placed.Remove("left out: cushions");
        room.Middle("rug", 1.6f, 1.2f, SaltThings.Rug(seed % 2 == 0 ? Rose : Bush, Deep, 1.6f, 1.2f), 0.5f, 0.45f, 0f, true);
        room.Hung(1, "clothes", door < mid ? 0.2f : 0.8f, 1.85f, SaltThings.Clothes(seed, Linen, Pink, Bush));
        r.Within = true;
        foreach (float x in new[] { x0 + 0.012f, x1 - 0.012f })
        {
            r.Box(seed % 2 == 0 ? Rose : CityLooks.OldPlait, new Vector3(x - 0.012f, 0f, z0), new Vector3(x + 0.012f, 0.86f, z1));
            r.Box(Deep, new Vector3(x - 0.014f, 0.86f, z0), new Vector3(x + 0.014f, 0.91f, z1));
        }
        r.Within = false;
        SaltThings.Put(r, "hanging lantern", mid, crown - 0.2f, (z0 + from) * 0.5f, 0f, k =>
        {
            SaltParts.Bar(k, CityLooks.Rope, new Vector3(0f, -1.25f, 0f), Vector3.zero, 0.02f);
            SaltParts.Lantern(k, new Vector3(0f, -1.5f, 0f), 0.3f, false);
        });
        float reach = Mathf.Min(1.3f, (x1 - x0) * 0.5f);
        var loft = new SaltRoom(r, home, mid - reach, from + 0.2f, mid + reach, z1, Loft, new Vector2(Mathf.Clamp(lx, mid - reach + 0.25f, mid + reach - 0.25f), from + 0.35f)).Keep(lx - 0.5f, from, lx + 0.5f, from + 0.75f);
        for (int k = 0; beds < people && k < 4; k++, beds++) SaltThings.Put(r, "mat to sleep on", mid + 0.1f * k, Loft, z1 - 0.04f - 0.86f * k, 180f, SaltThings.RolledBed(k % 2 == 0 ? Rose : Pink));
        loft.Against(lx > mid ? 2 : 3, own, 0.6f, 0.4f, k => k.Place(Small(own, seed), 0f, 0f, 0f, 0f), 0f, true);
        r.Threshold(new Vector3(lx - 0.3f, Loft, from), new Vector3(lx + 0.3f, Loft + 1.7f, from + 0.6f), from);
        r.Room(new Vector3(door - 0.35f, 0f, z0 + 0.5f), new Vector3(door + 0.35f, 1.9f, z0 + 1f));
    }

    static KitRecipe Small(string own, int seed)
    {
        var whole = new KitRecipe(SaltParts.Id, own, BuildingRole.Street, true, 0f, 0f, seed);
        SaltTradeThings.Trade(own, seed)(whole);
        var k = new KitRecipe(SaltParts.Id, own, BuildingRole.Street, true, 0f, 0f, seed);
        foreach (var s in whole.near) k.near.Add(new KitSolid(s.shape, s.look, -1, s.at * 0.52f, s.size * 0.52f, s.turn, s.tris));
        return k;
    }

    public static Vector3 LadderFoot(SettlementBuilding h)
    {
        var top = LadderHead(h);
        return new Vector3(top.x, 0f, top.z - 0.95f);
    }

    public static Vector3 LadderHead(SettlementBuilding h)
    {
        bool left = SaltParts.U(h.seed, 2, 8233) < 0.5f;
        return new Vector3(h.wide * 0.5f + (left ? 0.7f : -0.7f), Loft, h.deep - 0.42f - 2.75f);
    }
}
