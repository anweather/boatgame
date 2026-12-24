using System.Collections.Generic;
using UnityEngine;

// The bone city's rooms furnished (C63): for each walled kind its layouts (where the hearth, the beds, the table and the trade's things go, by zone of the room, either hand), and from who lives or works there the pieces wanted and their forms: a home's sleeping places by its grown and its children (a bed for two for a couple, a bed for one, the children's platform; a poor household's rolled rye mats, a pair rolled together for every two of them, or, in about SleepApart of the poor households by the seed, a mat each laid apart, C66), its hearth always (but in a kelp hut, whose room is about a metre across under the heap: there the sleeping mats come first and the hearth, its smallest, only where it still fits, else the household cooks at the street's fire), a table, stools, chests, a shelf and lamps by how well off it is (the plot's standing; a kelp hut is poor), a hanging store, more for a bigger household, and its home craft's thing by the door when it is worked at the door, else by the hearth; a trade's bench and things by its kind, their number by the seed and its standing. The forms go plain to fine (a, b, c): the poor take a or b, the middling any, the well off b or c, by the seed. The layout and its hand are the seed's.
public static class BoneRooms
{
    const int LayoutFrom = 6301, HandFrom = 6302, FormFrom = 6303, CountFrom = 6304, ApartFrom = 6305;
    public const float SleepApart = 0.5f;

    sealed class Layout
    {
        public readonly string name;
        public readonly Dictionary<string, KitZone[]> zones = new();

        public Layout(string name, params (string role, KitZone[] zones)[] roles)
        {
            this.name = name;
            foreach (var (role, z) in roles) zones[role] = z;
        }

        public KitZone Zone(string role, int n)
        {
            if (!zones.TryGetValue(role, out var z) || z.Length == 0) return KitZone.Middle;
            return z[n % z.Length];
        }
    }

    static (string, KitZone[]) R(string role, params KitZone[] z) => (role, z);

    const string HearthRole = "hearth", SleepRole = "sleep", TableRole = "table", StoolRole = "stool", ChestRole = "chest", ShelfRole = "shelf", HangRole = "hanging", LampRole = "lamp", CraftRole = "craft";
    const string BenchRole = "bench", StockRole = "stock", RackRole = "rack", JarRole = "jars", CaskRole = "cask", SeatRole = "seat";

    static readonly Layout[] HouseLayouts =
    {
        new Layout("hearth in the middle", R(HearthRole, KitZone.Middle), R(SleepRole, KitZone.BackLeft, KitZone.BackRight, KitZone.Left, KitZone.Right), R(TableRole, KitZone.FrontRight),
            R(StoolRole, KitZone.ByTable, KitZone.ByHearth), R(ChestRole, KitZone.Left, KitZone.FrontLeft), R(ShelfRole, KitZone.Right), R(HangRole, KitZone.FrontLeft, KitZone.Back), R(LampRole, KitZone.ByTable, KitZone.Back)),
        new Layout("hearth at the back", R(HearthRole, KitZone.Back), R(SleepRole, KitZone.Left, KitZone.Right, KitZone.FrontLeft), R(TableRole, KitZone.Middle),
            R(StoolRole, KitZone.ByTable, KitZone.ByHearth), R(ChestRole, KitZone.FrontLeft, KitZone.FrontRight), R(ShelfRole, KitZone.FrontRight), R(HangRole, KitZone.Right, KitZone.Left), R(LampRole, KitZone.ByTable, KitZone.ByHearth)),
        new Layout("beds across the back", R(HearthRole, KitZone.Middle), R(SleepRole, KitZone.Back, KitZone.BackLeft, KitZone.BackRight), R(TableRole, KitZone.Left),
            R(StoolRole, KitZone.ByTable, KitZone.ByHearth), R(ChestRole, KitZone.Right, KitZone.FrontRight), R(ShelfRole, KitZone.FrontLeft), R(HangRole, KitZone.FrontRight, KitZone.Right), R(LampRole, KitZone.ByHearth, KitZone.Left)),
        new Layout("a sleeping side", R(HearthRole, KitZone.Right), R(SleepRole, KitZone.Left, KitZone.BackLeft, KitZone.FrontLeft), R(TableRole, KitZone.Back),
            R(StoolRole, KitZone.ByTable, KitZone.ByHearth), R(ChestRole, KitZone.BackRight, KitZone.FrontRight), R(ShelfRole, KitZone.BackRight), R(HangRole, KitZone.FrontRight), R(LampRole, KitZone.ByTable, KitZone.Right)),
    };

    static readonly Layout[] HutLayouts =
    {
        new Layout("hearth in the middle", R(HearthRole, KitZone.Middle), R(SleepRole, KitZone.Back, KitZone.Left, KitZone.Right), R(HangRole, KitZone.FrontRight, KitZone.FrontLeft),
            R(ChestRole, KitZone.Right), R(TableRole, KitZone.Left), R(StoolRole, KitZone.ByHearth), R(LampRole, KitZone.ByHearth), R(ShelfRole, KitZone.Right)),
        new Layout("hearth by the wall", R(HearthRole, KitZone.Back), R(SleepRole, KitZone.Left, KitZone.Right, KitZone.FrontLeft), R(HangRole, KitZone.FrontRight),
            R(ChestRole, KitZone.Right), R(TableRole, KitZone.Middle), R(StoolRole, KitZone.ByHearth), R(LampRole, KitZone.ByHearth), R(ShelfRole, KitZone.Left)),
        new Layout("sleeping at the back", R(HearthRole, KitZone.Left), R(SleepRole, KitZone.BackRight, KitZone.Right, KitZone.Back), R(HangRole, KitZone.FrontLeft),
            R(ChestRole, KitZone.FrontRight), R(TableRole, KitZone.ByHearth), R(StoolRole, KitZone.ByHearth), R(LampRole, KitZone.ByHearth), R(ShelfRole, KitZone.Back)),
        new Layout("hearth by the door", R(HearthRole, KitZone.FrontLeft), R(SleepRole, KitZone.Back, KitZone.Right, KitZone.BackRight), R(HangRole, KitZone.FrontRight),
            R(ChestRole, KitZone.Right), R(TableRole, KitZone.Middle), R(StoolRole, KitZone.ByHearth), R(LampRole, KitZone.ByHearth), R(ShelfRole, KitZone.Back)),
    };

    static readonly Layout[] WorkshopLayouts =
    {
        new Layout("the rack at the back", R(RackRole, KitZone.Back), R(BenchRole, KitZone.Middle), R(LampRole, KitZone.Left), R(StoolRole, KitZone.ByBench)),
        new Layout("the rack to one side", R(RackRole, KitZone.Left), R(BenchRole, KitZone.Back), R(LampRole, KitZone.Right), R(StoolRole, KitZone.ByBench)),
        new Layout("the block by the door", R(RackRole, KitZone.Right), R(BenchRole, KitZone.ByDoor), R(LampRole, KitZone.Back), R(StoolRole, KitZone.ByBench)),
    };

    static readonly Layout[] CarverLayouts =
    {
        new Layout("the bench at the back", R(BenchRole, KitZone.Back), R(StockRole, KitZone.Left), R(ShelfRole, KitZone.Right), R(StoolRole, KitZone.ByBench), R(LampRole, KitZone.ByBench)),
        new Layout("the bench to one side", R(BenchRole, KitZone.Left), R(StockRole, KitZone.BackRight), R(ShelfRole, KitZone.Back), R(StoolRole, KitZone.ByBench), R(LampRole, KitZone.Right)),
        new Layout("the bench by the door", R(BenchRole, KitZone.ByDoor), R(StockRole, KitZone.Back), R(ShelfRole, KitZone.Left), R(StoolRole, KitZone.ByBench), R(LampRole, KitZone.BackRight)),
    };

    static readonly Layout[] OilLayouts =
    {
        new Layout("jars down one side", R(JarRole, KitZone.Left), R(ShelfRole, KitZone.Right), R(LampRole, KitZone.Back), R(ChestRole, KitZone.BackRight), R(StoolRole, KitZone.FrontRight)),
        new Layout("jars at the back", R(JarRole, KitZone.Back, KitZone.BackLeft, KitZone.BackRight), R(ShelfRole, KitZone.Left), R(LampRole, KitZone.Right), R(ChestRole, KitZone.FrontLeft), R(StoolRole, KitZone.FrontRight)),
        new Layout("jars either side", R(JarRole, KitZone.Left, KitZone.Right), R(ShelfRole, KitZone.Back), R(LampRole, KitZone.FrontLeft), R(ChestRole, KitZone.BackLeft), R(StoolRole, KitZone.Middle)),
    };

    static readonly Layout[] BaleenLayouts =
    {
        new Layout("the bench under the windows", R(BenchRole, KitZone.Left), R(RackRole, KitZone.Right, KitZone.BackRight), R(StockRole, KitZone.Back), R(StoolRole, KitZone.ByBench), R(ChestRole, KitZone.FrontRight), R(LampRole, KitZone.ByBench)),
        new Layout("the bench at the back", R(BenchRole, KitZone.Back), R(RackRole, KitZone.Left, KitZone.FrontLeft), R(StockRole, KitZone.Right), R(StoolRole, KitZone.ByBench), R(ChestRole, KitZone.FrontRight), R(LampRole, KitZone.ByBench)),
        new Layout("the racks down both sides", R(BenchRole, KitZone.Middle), R(RackRole, KitZone.Left, KitZone.Right), R(StockRole, KitZone.BackLeft), R(StoolRole, KitZone.ByBench), R(ChestRole, KitZone.BackRight), R(LampRole, KitZone.Back)),
    };

    static readonly Layout[] ScreenLayouts =
    {
        new Layout("the horses in the middle", R(BenchRole, KitZone.Middle, KitZone.Back), R(StockRole, KitZone.Left, KitZone.Right, KitZone.BackLeft), R(RackRole, KitZone.BackRight, KitZone.FrontRight), R(ChestRole, KitZone.FrontLeft), R(LampRole, KitZone.ByBench)),
        new Layout("the horses by the walls", R(BenchRole, KitZone.Left, KitZone.Right), R(StockRole, KitZone.Back, KitZone.BackLeft, KitZone.BackRight), R(RackRole, KitZone.FrontLeft, KitZone.FrontRight), R(ChestRole, KitZone.Middle), R(LampRole, KitZone.ByBench)),
        new Layout("the stacks by the door", R(BenchRole, KitZone.Back, KitZone.BackLeft), R(StockRole, KitZone.FrontLeft, KitZone.FrontRight, KitZone.Left), R(RackRole, KitZone.Right, KitZone.BackRight), R(ChestRole, KitZone.Left), R(LampRole, KitZone.ByBench)),
    };

    static readonly Layout[] InnLayouts =
    {
        new Layout("tables either side of the hearth", R(TableRole, KitZone.FrontLeft, KitZone.FrontRight, KitZone.BackLeft), R(SeatRole, KitZone.ByTable), R(CaskRole, KitZone.Back, KitZone.BackRight), R(SleepRole, KitZone.BackLeft, KitZone.BackRight),
            R(LampRole, KitZone.ByTable), R(ChestRole, KitZone.Right)),
        new Layout("tables along the walls", R(TableRole, KitZone.Left, KitZone.Right, KitZone.FrontLeft), R(SeatRole, KitZone.ByTable), R(CaskRole, KitZone.FrontRight, KitZone.BackRight), R(SleepRole, KitZone.Back, KitZone.BackLeft),
            R(LampRole, KitZone.ByTable), R(ChestRole, KitZone.BackRight)),
        new Layout("tables by the door, beds at the back", R(TableRole, KitZone.FrontLeft, KitZone.FrontRight, KitZone.Left), R(SeatRole, KitZone.ByTable), R(CaskRole, KitZone.Right, KitZone.Left), R(SleepRole, KitZone.BackLeft, KitZone.BackRight, KitZone.Back),
            R(LampRole, KitZone.ByTable), R(ChestRole, KitZone.Back)),
    };

    static Layout[] LayoutsOf(string type) => type switch
    {
        "rib house" => HouseLayouts,
        "kelp hut" => HutLayouts,
        "workshop" => WorkshopLayouts,
        "bone carver" => CarverLayouts,
        "oil seller" => OilLayouts,
        "baleen maker" => BaleenLayouts,
        "baleen screen-house" => ScreenLayouts,
        "inn" => InnLayouts,
        _ => null,
    };

    public static bool Furnished(string type) => LayoutsOf(type) != null;

    public static bool Home(string type) => type == "rib house" || type == "kelp hut";

    public static int LayoutCount(string type) => LayoutsOf(type)?.Length ?? 0;

    public static string LayoutName(string type, int k) => LayoutsOf(type) is { } l ? l[((k % l.Length) + l.Length) % l.Length].name : "";

    public static readonly Dictionary<string, string> CraftPieces = new()
    {
        ["net"] = BoneFurnitureParts.NetFrame,
        ["basket"] = BoneFurniture.BasketHeap,
        ["band loom"] = BoneFurnitureParts.BandLoom,
        ["treenails"] = BoneFurniture.TreenailBlock,
        ["cord"] = BoneFurnitureParts.CordTwister,
        ["quern"] = BoneFurniture.Quern,
        ["carving"] = BoneFurniture.CarvingBlock,
    };

    public static int LayoutOf(KitRecipe r, KitHousehold h) => Mathf.FloorToInt(Seeded.Unit(h.seed, LayoutFrom) * LayoutCount(r.type)) % Mathf.Max(1, LayoutCount(r.type));

    public static bool HandOf(KitHousehold h) => Seeded.Unit(h.seed, HandFrom) < 0.5f;

    public static KitFurnished Furnish(KitRecipe r, KitHousehold h) => Furnish(r, h, LayoutOf(r, h), HandOf(h));

    public static KitFurnished Furnish(KitRecipe r, KitHousehold h, int layout, bool mirrored)
    {
        var all = LayoutsOf(r.type);
        if (all == null || !r.Walled) return null;
        var l = all[((layout % all.Length) + all.Length) % all.Length];
        var wants = Home(r.type) ? HomeWants(h, l, r.type == "kelp hut") : TradeWants(r.type, h, l);
        return KitRoomPlan.Furnish(r, h, l.name, wants, mirrored);
    }

    public static int FormOf(KitHousehold h, int k)
    {
        float u = Seeded.Unit(h.seed, FormFrom, k);
        return h.WellOff switch
        {
            0 => u < 0.6f ? 0 : 1,
            2 => u < 0.4f ? 1 : 2,
            _ => Mathf.Min(2, Mathf.FloorToInt(u * 3f)),
        };
    }

    static int CountOf(KitHousehold h, int k, int from, int to) => from + Mathf.Min(to - from, Mathf.FloorToInt(Seeded.Unit(h.seed, CountFrom, k) * (to - from + 1)));

    static List<KitWant> HomeWants(KitHousehold h, Layout l, bool hut)
    {
        var w = new List<KitWant>();
        var used = new Dictionary<string, int>();
        int pieceNo = 0;
        void Want(string role, string piece, bool must = false)
        {
            int n = used.TryGetValue(role, out int u) ? u : 0;
            used[role] = n + 1;
            w.Add(new KitWant(piece, FormOf(h, pieceNo++), l.Zone(role, n), must, role == SleepRole && piece != BoneFurniture.Mat ? BoneFurniture.Mat : null));
        }
        if (!hut) Want(HearthRole, BoneFurniture.Hearth, true);
        int grown = h.Grown, children = h.children;
        if (h.WellOff == 0)
        {
            bool apart = Seeded.Unit(h.seed, ApartFrom) < SleepApart;
            for (int left = h.people, k = 0; left > 0; k++)
            {
                used[SleepRole] = k + 1;
                bool pair = left >= 2 && !apart;
                w.Add(new KitWant(BoneFurniture.Mat, pair ? 1 : FormOf(h, pieceNo++) == 0 ? 0 : 2, l.Zone(SleepRole, k), true));
                left -= pair ? 2 : 1;
            }
        }
        else
        {
            if (grown >= 2) Want(SleepRole, BoneFurniture.BedForTwo, true);
            for (int k = 0; k < grown - 2; k++) Want(SleepRole, BoneFurniture.Bed, true);
            if (grown == 1) Want(SleepRole, BoneFurniture.Bed, true);
            if (children >= 2) Want(SleepRole, BoneFurniture.Platform, true);
            else if (children == 1) Want(SleepRole, BoneFurniture.Bed, true);
        }
        if (hut)
        {
            used[HearthRole] = 1;
            w.Add(new KitWant(BoneFurniture.Hearth, 0, l.Zone(HearthRole, 0)));
        }
        if (h.craft != null && CraftPieces.TryGetValue(h.craft, out var craft))
        {
            used[CraftRole] = 1;
            w.Add(new KitWant(craft, FormOf(h, pieceNo++), h.craftAtDoor ? KitZone.ByDoor : KitZone.ByHearth));
        }
        if ((h.people >= 2 && h.WellOff >= 1) || h.WellOff == 2) Want(TableRole, BoneFurniture.Table);
        int stools = h.WellOff == 0 ? 0 : Mathf.Min(h.people, h.WellOff == 2 ? 3 : 2);
        for (int k = 0; k < stools; k++) Want(StoolRole, BoneFurniture.Stool);
        int chests = h.WellOff + (h.people >= 3 && h.WellOff >= 1 ? 1 : 0);
        for (int k = 0; k < chests; k++) Want(ChestRole, BoneFurnitureParts.Chest);
        Want(HangRole, BoneFurnitureParts.Hanging);
        if (h.people >= 3) Want(HangRole, BoneFurnitureParts.Hanging);
        if (h.WellOff == 2 || (h.WellOff == 1 && h.people >= 3)) Want(ShelfRole, BoneFurnitureParts.Shelf);
        for (int k = 0; k < h.WellOff; k++) Want(LampRole, BoneFurnitureParts.Lamp);
        return w;
    }

    static List<KitWant> TradeWants(string type, KitHousehold h, Layout l)
    {
        var w = new List<KitWant>();
        var used = new Dictionary<string, int>();
        int pieceNo = 0;
        void Want(string role, string piece, bool must = false)
        {
            int n = used.TryGetValue(role, out int u) ? u : 0;
            used[role] = n + 1;
            w.Add(new KitWant(piece, FormOf(h, pieceNo++), l.Zone(role, n), must));
        }
        void Many(string role, string piece, int from, int to, bool must = false)
        {
            int n = CountOf(h, pieceNo, from, to);
            for (int k = 0; k < n; k++) Want(role, piece, must && k == 0);
        }
        switch (type)
        {
            case "workshop":
                Want(RackRole, BoneFurnitureParts.ToolRack, true);
                Want(BenchRole, BoneFurnitureParts.WorkBlock, true);
                if (h.WellOff >= 1) Want(LampRole, BoneFurnitureParts.Lamp);
                Want(StoolRole, BoneFurniture.Stool);
                break;
            case "bone carver":
                Want(BenchRole, BoneFurnitureParts.CarverBench, true);
                Want(StoolRole, BoneFurniture.Stool);
                Many(StockRole, BoneFurniture.BoneHeap, 1, 2);
                Want(ShelfRole, BoneFurnitureParts.Shelf);
                Want(LampRole, BoneFurnitureParts.Lamp);
                break;
            case "oil seller":
                Many(JarRole, BoneFurniture.OilJars, 2, 4, true);
                Want(ShelfRole, BoneFurnitureParts.Shelf);
                Want(LampRole, BoneFurnitureParts.Lamp);
                Want(ChestRole, BoneFurnitureParts.Chest);
                Want(StoolRole, BoneFurniture.Stool);
                break;
            case "baleen maker":
                Want(BenchRole, BoneFurnitureParts.CombBench, true);
                Want(StoolRole, BoneFurniture.Stool);
                Many(RackRole, BoneFurnitureParts.PlateRack, 1, 2);
                Want(StockRole, BoneFurnitureParts.PlateStack);
                Want(ChestRole, BoneFurnitureParts.Chest);
                Want(LampRole, BoneFurnitureParts.Lamp);
                break;
            case "baleen screen-house":
                Many(BenchRole, BoneFurniture.SplittingHorse, 1, 2, true);
                Many(StockRole, BoneFurnitureParts.PlateStack, 2, 3);
                Many(RackRole, BoneFurnitureParts.PlateRack, 1, 2);
                Want(ChestRole, BoneFurnitureParts.Chest);
                Want(LampRole, BoneFurnitureParts.Lamp);
                break;
            case "inn":
                int tables = CountOf(h, 90, 2, 3);
                for (int k = 0; k < tables; k++)
                {
                    Want(TableRole, BoneFurniture.LongTable, k == 0);
                    Want(SeatRole, BoneFurnitureParts.InnBench);
                    Want(SeatRole, BoneFurnitureParts.InnBench);
                }
                Many(CaskRole, BoneFurnitureParts.Cask, 2, 4);
                Many(SleepRole, BoneFurniture.Bed, 1, 3);
                Want(LampRole, BoneFurnitureParts.Lamp);
                Want(LampRole, BoneFurnitureParts.Lamp);
                Want(ChestRole, BoneFurnitureParts.Chest);
                break;
        }
        return w;
    }
}
