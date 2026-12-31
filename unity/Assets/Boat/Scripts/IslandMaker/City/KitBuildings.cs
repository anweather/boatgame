using System.Collections.Generic;
using UnityEngine;

// The great cities' building types and furniture as building kit recipes (C31, D18): eight cities a world can draw from (the chalk city on green downs, the terraced cone, the white grid on salt pans, the bone city on a whalefall, the city on the sleeping giant's back, the stilt city in the mangroves, the town in the mushroom caps, the cliff city of the birds), each with its building types and its furniture made from its own island's entries alone, and the shapes they share (a walled shell, an inside's floor and faces, a sign: a thing hung out and a board for a name in the city's own lettering). A city is asked for by its name, its biome, its great site's id or its city theme's id, a type by its name or its role; Make sizes a type to a plot's frontage and depth, Street gives a row of houses no two alike, from the seed. A part a city's kit does not have is its own placeholder, never another kit's (C109): Own gives the city's part or the placeholder asked for, People magenta figures (MissingPeople), DoorLamp and Missing a block of the part's size (MissingSize) in the missing look (CityLooks.Missing, the library's magenta-and-black checker). A country settlement asks its city's kit by role (C110): Settlement gives the kit's own piece for a SettlementRole (one of its types, its furniture or its fronts), else a block of the part's own size in the missing look; Play the kit's play thing, FieldWall its field wall along a field's edge (MissingRun: a block a length, each on its ground, where it has none); HomeOf its house or poor house by role. The plain shapes in a kit's footing (the well-head, the trough, the inn's fire: KitCity.PlainKinds) stand only where its plain names them (DrawsPlain; C116: only bone's names them, so every other kit's are the missing look's blocks of their sizes until it designs its own, or names its own piece for the kind in its streetPieces, as chalk its sarsen well-head, C117).
public static class FurnitureKind
{
    public const string Seat = "seat", Bed = "bed", Table = "table", Store = "store", Lamp = "lamp", Hearth = "hearth", MarketStall = "stall", Sign = "sign", Water = "water", Tie = "tie";
    public static readonly string[] Common = { Seat, Bed, Table, Store, Lamp, Hearth, MarketStall, Sign, Water, Tie };

    public static bool IsCommon(string kind) => System.Array.IndexOf(Common, kind) >= 0;
}

public sealed class KitType
{
    public readonly string name, tells;
    public readonly BuildingRole role;
    public readonly bool open;
    public readonly float frontage, depth;
    public readonly System.Action<KitRecipe> make;
    public string kind = "", stands = "", use = "";
    public int floors = 1;
    public CityZone zone;
    public string sign, word, trade, berth;
    public bool smoky, noisy, water, wades, floating, laid, sized, varied;

    public string Kind => kind.Length > 0 ? kind : name;

    public bool Common => FurnitureKind.IsCommon(Kind);

    public static KitType Piece(string kind, string name, float frontage, float depth, System.Action<KitRecipe> make, string tells, string stands = "", string use = "") =>
        new KitType(name, BuildingRole.Furniture, false, frontage, depth, make, tells) { kind = kind, stands = stands, use = use };

    public static KitType Street(string name, float frontage, float depth, System.Action<KitRecipe> make, string tells, string stands) =>
        new KitType(name, BuildingRole.Furniture, false, frontage, depth, make, tells) { stands = stands, varied = true };

    public KitType EachItsOwn()
    {
        varied = true;
        return this;
    }

    public KitType(string name, BuildingRole role, bool open, float frontage, float depth, System.Action<KitRecipe> make, string tells)
    {
        this.name = name;
        this.role = role;
        this.open = open;
        this.frontage = frontage;
        this.depth = depth;
        this.make = make;
        this.tells = tells;
        zone = CityZones.ByRole(role);
        water = noisy = role == BuildingRole.Shipyard;
        laid = role != BuildingRole.Market && role != BuildingRole.Street && role != BuildingRole.Furniture;
    }

    public KitNeed Need => new KitNeed(name, role, frontage, depth, zone, floors, sign, word, trade, smoky, noisy, water, wades, floating, berth, laid);

    public bool Sits => tells.Contains("sit");
}

public sealed class KitRooms
{
    public readonly System.Func<string, bool> furnished, home;
    public readonly System.Func<KitRecipe, KitHousehold, KitFurnished> furnish;

    public KitRooms(System.Func<string, bool> furnished, System.Func<string, bool> home, System.Func<KitRecipe, KitHousehold, KitFurnished> furnish)
    {
        this.furnished = furnished;
        this.home = home;
        this.furnish = furnish;
    }
}

public sealed class KitCity : IKit
{
    public readonly string id, biome, site, title, lettering;
    public readonly KitType[] types;
    public KitType[] furniture;
    public BuildingRole[] must = System.Array.Empty<BuildingRole>();
    public PavingSubstance paving;
    public EarthworkLooks earthwork = EarthworkLooks.Plain;
    public HillLooks hill;
    public KitFloors floors = KitFloors.Earth;
    public System.Func<string, int, KitRecipe> beside;
    public Dictionary<string, string> streetPieces = new();
    public Dictionary<string, Vector3> flames = new();
    public KitPlaceThing[] placeThings = System.Array.Empty<KitPlaceThing>();
    public string footing = CityLooks.Stone, doorLamp, villagePlay;
    public KitGround ground;
    public KitType[] play = System.Array.Empty<KitType>();
    public bool wallOfPieces;
    public string[] brine;
    public string brineHeap, livingRock, greatRib;
    public string[] solidIndoors = System.Array.Empty<string>();
    public KitPeople people;
    public Color[] dyes;
    public string[] waiting = System.Array.Empty<string>();
    public bool braced, leaded, stepsLaid;

    public bool Stepped => dress != null || stepsLaid && CityFloors.On;
    public SquareKit squares;
    public string underFloor;
    public System.Func<float, float, float, KitRecipe> walkway;
    public System.Func<int, KitRecipe> moored;
    public System.Func<int, float, float, float, int, KitRecipe> deck;
    public System.Func<float, float, int, KitRecipe> lashing;
    public System.Func<int, float, float, List<(float from, float to, float half)>> walked;
    public System.Func<float, float, int, KitRecipe> ashore;
    public System.Func<string, float, float, int, KitRecipe> grown;
    public Dictionary<string, Color> burning;
    public AboveKit above;
    public Dictionary<string, string> grownPieces;
    public KitType[] grownFurniture;

    public bool Lashed => walkway != null;

    public System.Func<KitRecipe, int, int, KitRecipe> dress;
    public System.Action<KitRecipe, PlotSides, bool, bool, int> sides;
    public Dictionary<string, System.Func<float, float, int, KitRecipe>> following = new();
    public string streetWall, bareGround;
    public bool grained;
    public KitGlow glow;
    public KitRooms rooms;
    public System.Func<KitRecipe, string> doorStuff;
    public Dictionary<SettlementRole, string> settlementPieces = new();
    public System.Func<IReadOnlyList<float>, int, KitRecipe> fieldWall;
    public KitStair stair;
    public static readonly string[] PlainKinds = { "well-head", "trough", "inn fire" };
    public string[] plain = System.Array.Empty<string>();
    KitNeed[] needs;

    public KitCity(string id, string biome, string site, string title, string lettering, KitType[] types, KitType[] furniture)
    {
        this.id = id;
        this.biome = biome;
        this.site = site;
        this.title = title;
        this.lettering = lettering;
        this.types = types;
        this.furniture = furniture;
    }

    public KitType Type(string name)
    {
        string n = name.Trim().ToLowerInvariant();
        foreach (var t in types)
            if (t.name == n) return t;
        BuildingRole? role = n switch
        {
            "house" or "houses" or "residential" => BuildingRole.House,
            "great" or "great building" or "landmark" or "temple" => BuildingRole.Great,
            "market" or "market square" => BuildingRole.Market,
            "shop" => BuildingRole.Shop,
            "work" or "industrial" => BuildingRole.Works,
            _ => null,
        };
        if (role == null) return null;
        foreach (var t in types)
            if (t.role == role) return t;
        return null;
    }

    public KitCity WithSquares(SquareStuff stuff)
    {
        squares = stuff.Kit;
        beside = (kind, seed) => StreetBeside.Make(stuff, kind, seed);
        return this;
    }

    public KitCity InTheStreet(KitType[] pieces, Dictionary<string, string> named, Dictionary<string, Vector3> flames)
    {
        var all = new List<KitType>(furniture);
        all.AddRange(pieces);
        furniture = all.ToArray();
        streetPieces = named;
        this.flames = flames;
        return this;
    }

    public KitType Piece(string name) => System.Array.Find(furniture, f => f.name == name) ?? (grownFurniture != null ? System.Array.Find(grownFurniture, f => f.name == name) : null);

    public KitType PlayThing(string name) => System.Array.Find(play, t => t.name == name);

    public string Id => id;

    public IReadOnlyList<KitNeed> Needs => needs ??= System.Array.ConvertAll(types, t => t.Need);

    public IReadOnlyList<BuildingRole> Must => must;

    public string StreetPiece(string kind) => streetPieces.TryGetValue(kind, out var piece) ? piece : Piece(kind)?.name;

    public IReadOnlyList<KitPlaceThing> PlaceThings => placeThings;

    public string Footing => footing;

    public KitGround Ground => ground;

    public IReadOnlyList<string> Play => System.Array.ConvertAll(play, t => t.name);

    public bool WallOfPieces => wallOfPieces;

    public IReadOnlyList<string> SolidIndoors => solidIndoors;

    public string DoorLamp => doorLamp;

    public KitPeople People => people;

    public KitGlow Glow => glow;

    public string SettlementPiece(SettlementRole role) => settlementPieces.TryGetValue(role, out var piece) ? piece : null;

    public KitType OfRole(BuildingRole role) => System.Array.Find(types, t => t.role == role);
}

public static class KitBuildings
{
    public const float WallThick = 0.45f, DoorWide = 1.1f, DoorHigh = 2.1f, WindowWide = 0.8f, WindowHigh = 1.1f, Storey = 2.8f;
    public const float SignOut = 0.9f, SignBoard = 0.7f;

    public static readonly KitCity[] All =
    {
        ChalkKit.City, ConeKit.City.WithSquares(ConeSquares.Stuff), SaltKit.City.WithSquares(SaltSquares.Stuff), BoneKit.City.WithSquares(BoneSquares.Stuff), GiantKit.City.WithSquares(GiantSquares.Stuff),
        StiltKit.City.WithSquares(StiltSquares.Stuff), CapKit.City.WithSquares(CapSquares.Stuff), RookeryKit.City.WithSquares(RookerySquares.Stuff), HulkKit.City.WithSquares(HulkSquares.Stuff),
    };

    public static KitCity City(string name)
    {
        string n = name.Trim().ToLowerInvariant();
        foreach (var c in All)
            if (c.id == n || c.biome == n || c.site == n) return c;
        var theme = CityThemes.Find(n);
        return theme != null && theme.kit != n ? City(theme.kit) : null;
    }

    public static KitCity Of(string id) => System.Array.Find(All, c => c.id == id);

    public static IKit Face(string city) => City(city);

    public static T Own<T>(string city, System.Func<KitCity, T> part, System.Func<KitCity, T> missing = null) where T : class
    {
        var own = city != null ? City(city) : null;
        return own == null ? null : part(own) ?? missing?.Invoke(own);
    }

    public const string DoorLampKind = "door lamp";

    public static bool DrawsPlain(KitCity c, string kind) => System.Array.IndexOf(c != null ? c.plain : KitCity.PlainKinds, kind) >= 0;

    public static readonly KitPeople MissingPeople = new(CityLooks.Missing, new[] { new KitCloth(CityLooks.Missing) }, CityLooks.Missing, CityLooks.Missing);

    public const string WaitingFlag = "-chalk-houses", WholeFlag = "-city-houses-whole";

    public static bool WaitingLaid => CommandLine.Has(WaitingFlag);

    public static string FlagOf(string city) => City(city) == ChalkKit.City ? WaitingFlag : WholeFlag;

    public static bool Waits(string city, string kind) => kind != null && System.Array.IndexOf(City(city)?.waiting ?? System.Array.Empty<string>(), kind) >= 0;

    public static KitRecipe Dressed(KitRecipe r, int street, int house) => r != null && City(r.city)?.dress is { } dress ? dress(r, street, house) : r;

    public static bool Grained(string city) => City(city) is { } c && (c.dress != null || c.grained) && CommandLine.Has(FlagOf(city));

    public static string BareGround(string city) => Grained(city) ? City(city).bareGround : null;

    public static string StreetWall(string city) => Grained(city) ? City(city).streetWall : null;

    public static KitPeople People(string city) => Own(city, c => c.people ?? (Grained(c.id) && c.dyes != null ? CityCloths.Of(c.dyes, PeopleFor(false)) : null), c => PeopleFor(Undrawn.Marked));

    public static KitPeople PeopleFor(bool marked) => marked ? MissingPeople : ChalkKit.City.people;

    public static string DoorStuff(KitRecipe r) => Own(r.city, c => c.doorStuff)?.Invoke(r);

    public static KitRecipe DoorLamp(string city) => Own(city, c => c.doorLamp != null ? Furniture(c.id, c.doorLamp) : null, c => Missing(c.id, DoorLampKind));

    public static Vector3 MissingSize(string kind) => kind switch
    {
        FurnitureKind.MarketStall or "raft stall" => new Vector3(2.4f, 2.2f, 1.5f),
        "lamp post" => new Vector3(0.3f, 2.6f, 0.3f),
        DoorLampKind or "inn lamp" => new Vector3(0.3f, 0.6f, 0.3f),
        "bench" or "inn bench" => new Vector3(1.6f, 0.45f, 0.45f),
        "inn table" => new Vector3(1.8f, 0.75f, 0.7f),
        "bollard" => new Vector3(0.4f, 0.8f, 0.4f),
        "censer" => new Vector3(0.6f, 1f, 0.6f),
        "well-head" => new Vector3(1.4f, 0.8f, 1.4f),
        "trough" => new Vector3(1.6f, 0.6f, 0.6f),
        "inn fire" => new Vector3(1f, 0.3f, 1f),
        CitySquares.Stone => new Vector3(1.4f, 3.6f, 0.9f),
        "fish rack" => new Vector3(3f, 1.8f, 1f),
        "net rack" => new Vector3(2.5f, 2f, 0.5f),
        "boat drawn up" => new Vector3(1.4f, 0.8f, 4.5f),
        "shed" => new Vector3(3f, 2.4f, 2.5f),
        "handcart" => new Vector3(1.2f, 0.9f, 2.2f),
        "woodpile" => new Vector3(2f, 1.2f, 0.8f),
        "water butt" => new Vector3(0.8f, 1f, 0.8f),
        "washing line" => new Vector3(4f, 1.9f, 0.2f),
        "flint yard wall" => new Vector3(2f, 1.6f, 0.5f),
        "quickset hedge" => new Vector3(2f, 1.5f, 0.9f),
        "chalk step" => new Vector3(2f, 0.4f, 0.6f),
        _ => Vector3.one,
    };

    public static KitRecipe Missing(string city, string kind) => Missing(city, kind, MissingSize(kind));

    public static KitRecipe Missing(string city, string kind, Vector3 size) => Missing(city, kind, size, Undrawn.Marked);

    public static KitRecipe Missing(string city, string kind, Vector3 size, bool marked)
    {
        var c = marked && city != null ? City(city) : null;
        if (c == null) return null;
        var r = new KitRecipe(c.id, kind, BuildingRole.Furniture, false, size.x, size.z, 0);
        Slab(r, KitPart.Post, CityLooks.Missing, Vector3.zero, size);
        return r;
    }

    public static float MissingHigh(SettlementRole role) => role switch
    {
        SettlementRole.Crop or SettlementRole.Greens or SettlementRole.Chest or SettlementRole.Boat or SettlementRole.Midden => 0.6f,
        SettlementRole.YardWall or SettlementRole.Landing => 1f,
        SettlementRole.Fence => 1.2f,
        _ => 1.6f,
    };

    public static string KindOf(SettlementRole role) => role.ToString().ToLowerInvariant();

    public static KitRecipe Settlement(string city, SettlementRole role, float frontage, float depth, int seed) =>
        Own(city, c => Settled(c, c.SettlementPiece(role), frontage, depth, seed), c => Missing(c.id, KindOf(role), new Vector3(frontage, MissingHigh(role), depth)));

    static KitRecipe Settled(KitCity c, string piece, float frontage, float depth, int seed)
    {
        if (piece == null) return null;
        if (System.Array.Exists(c.types, t => t.name == piece)) return Make(c.id, piece, frontage, depth, seed);
        var own = c.Piece(piece);
        if (own != null) return own.sized ? Front(c.id, own, frontage, seed) : Furniture(c.id, piece);
        var front = System.Array.Find(Fronts(c.id), t => t.name == piece) ?? HinterlandKind(c.id, piece);
        return front != null ? Front(c.id, front, frontage, seed) : null;
    }

    public const string PlayKind = "play thing";
    public const float PlayHigh = 1.2f;

    public static KitRecipe Play(string city, string thing, float frontage, float depth) =>
        Own(city, c => PlayThing(c.id, thing) ?? (c.villagePlay != null ? Furniture(c.id, c.villagePlay) : null), c => Missing(c.id, PlayKind, new Vector3(frontage, PlayHigh, depth)));

    public static string HomeOf(string city, BuildingRole role) => City(city)?.OfRole(role)?.name;

    public const string FieldWallKind = "field wall";

    public const float FieldWallStep = BoneFieldWall.Step, FieldWallWide = BoneFieldWall.Wide, FieldWallHigh = BoneFieldWall.High;

    public static KitRecipe FieldWall(string city, IReadOnlyList<float> rise, int seed) =>
        Own(city, c => c.fieldWall?.Invoke(rise, seed), c => MissingRun(c.id, rise, FieldWallStep, FieldWallWide, FieldWallHigh));

    public static KitRecipe MissingRun(string city, IReadOnlyList<float> rise, float step, float wide, float high) => MissingRun(city, rise, step, wide, high, Undrawn.Marked);

    public static KitRecipe MissingRun(string city, IReadOnlyList<float> rise, float step, float wide, float high, bool marked)
    {
        var c = marked && city != null ? City(city) : null;
        if (c == null) return null;
        var r = new KitRecipe(c.id, FieldWallKind, BuildingRole.Furniture, true, rise.Count * step, wide, 0);
        r.Begin(KitPart.Wall, CityLooks.Missing);
        for (int k = 0; k < rise.Count; k++) r.Box(CityLooks.Missing, new Vector3(k * step, rise[k], 0f), new Vector3((k + 1) * step, rise[k] + high, wide));
        return r;
    }

    public static KitRecipe PlayThing(string city, string name)
    {
        var c = City(city);
        var t = c?.PlayThing(name);
        if (t == null) return null;
        var r = new KitRecipe(c.id, t.name, BuildingRole.Furniture, false, t.frontage, t.depth, 0);
        t.make(r);
        return r;
    }

    public static KitRecipe Make(string city, string type, float frontage, float depth, int seed, int variant = -1)
    {
        var c = City(city);
        var t = c?.Type(type) ?? HinterlandKind(city, type);
        if (t == null) return null;
        var v = new KitVariant(variant >= 0 ? variant : Mathf.FloorToInt(Seeded.Unit(seed, 71) * KitVariant.Count));
        var r = new KitRecipe(c.id, t.name, t.role, t.open, frontage, depth, seed, v);
        t.make(r);
        if (c.braced) KitBraces.Hold(r);
        return YardCleared && t.role == BuildingRole.Shipyard && !t.floating && System.Array.Exists(CityThemes.All, x => x.kit == c.id && x.buildsShips) ? Cleared(r, t.role) : r;
    }

    public static bool YardCleared;

    public static KitRecipe Cleared(KitRecipe r, BuildingRole role)
    {
        var bare = new KitRecipe(r.city, r.type, role, r.open, r.frontage, r.depth, r.seed, r.variant);
        if (r.HoldsShip) bare.ShipOn(r.shipLo, r.shipHi);
        return bare;
    }

    public static KitRecipe Make(KitCity c, KitType t, int seed, int variant = -1) => Make(c.id, t.name, t.frontage, t.depth, seed, variant);

    public static KitRecipe Furniture(string city, string piece, int seed = 0)
    {
        var c = City(city);
        var t = c?.Piece(piece);
        if (t == null) return null;
        var r = t.varied ? new KitRecipe(c.id, t.name, BuildingRole.Furniture, false, t.frontage, t.depth, seed, new KitVariant(seed)) : new KitRecipe(c.id, t.name, BuildingRole.Furniture, false, t.frontage, t.depth, 0);
        t.make(r);
        return r;
    }

    public static Vector3? FlameOf(KitCity c, string piece)
    {
        if (c == null || piece == null || !c.flames.TryGetValue(piece, out var at)) return null;
        var t = c.Piece(piece);
        return at - new Vector3(t.frontage * 0.5f, 0f, t.depth * 0.5f);
    }

    public static KitType HinterlandKind(string city, string type) => City(city) != BoneKit.City ? null : type == BoneFarmstead.Name ? BoneFarmstead.Kind : type == BoneHamlet.Name ? BoneHamlet.Kind : type == BoneVillage.Name ? BoneVillage.Kind : type == BoneHamlet.DugoutKind.name ? BoneHamlet.DugoutKind : null;

    public static KitType[] Fronts(string city) => City(city) == BoneKit.City ? BoneKit.Fronts : System.Array.Empty<KitType>();

    public static KitRecipe Front(string city, KitType t, float frontage, int seed)
    {
        var c = City(city);
        if (c == null || t == null) return null;
        var r = new KitRecipe(c.id, t.name, BuildingRole.Furniture, false, frontage, t.depth, seed);
        t.make(r);
        return r;
    }

    static readonly int[] steps = { 1, 5, 7, 11, 13, 17, 19, 23, 25, 29, 31, 35, 37, 41, 43, 47 };

    public static int[] Variants(int seed, int count)
    {
        int a = steps[Mathf.FloorToInt(Seeded.Unit(seed, 72) * steps.Length) % steps.Length];
        int b = Mathf.FloorToInt(Seeded.Unit(seed, 73) * KitVariant.Count);
        var v = new int[count];
        for (int i = 0; i < count; i++) v[i] = (a * i + b) % KitVariant.Count;
        return v;
    }

    public static List<KitRecipe> Street(string city, string type, IReadOnlyList<Vector2> plots, int seed)
    {
        var v = Variants(seed, plots.Count);
        var list = new List<KitRecipe>();
        for (int i = 0; i < plots.Count; i++) list.Add(Make(city, type, plots[i].x, plots[i].y, seed * 31 + i, v[i]));
        return list;
    }

    public static void Shell(KitRecipe r, string wall, string corner, string plinthLook, float x0, float z0, float w, float d, float high, float thick, float plinth, KitOpening[] front, KitOpening[] back = null, KitOpening[] left = null, KitOpening[] right = null)
    {
        var none = new KitOpening[0];
        KitParts.Wall(r, wall, corner, plinthLook, new Vector3(x0, r.floor, z0), true, w, high, thick, plinth, front ?? none);
        KitParts.Wall(r, wall, corner, plinthLook, new Vector3(x0, r.floor, z0 + d - thick), true, w, high, thick, plinth, back ?? none);
        KitParts.Wall(r, wall, null, plinthLook, new Vector3(x0, r.floor, z0 + thick), false, d - thick * 2f, high, thick, plinth, left ?? none);
        KitParts.Wall(r, wall, null, plinthLook, new Vector3(x0 + w - thick, r.floor, z0 + thick), false, d - thick * 2f, high, thick, plinth, right ?? none);
    }

    public static void Inner(KitRecipe r, string floorLook, string faceLook, float x0, float z0, float w, float d, float thick, float high)
    {
        r.Inside = true;
        float y = r.floor;
        KitParts.Floor(r, floorLook, new Vector3(x0 + thick, y, z0 + thick), new Vector3(x0 + w - thick, y + 0.05f, z0 + d - thick));
        if (faceLook != null)
        {
            float f = 0.02f;
            KitParts.Panel(r, faceLook, new Vector3(x0 + thick, y, z0 + d - thick - f), new Vector3(x0 + w - thick, y + high, z0 + d - thick));
            KitParts.Panel(r, faceLook, new Vector3(x0 + thick, y, z0 + thick), new Vector3(x0 + thick + f, y + high, z0 + d - thick));
            KitParts.Panel(r, faceLook, new Vector3(x0 + w - thick - f, y, z0 + thick), new Vector3(x0 + w - thick, y + high, z0 + d - thick));
        }
    }

    public static KitOpening[] Front(KitRecipe r, float w, float doorX, int windows, float sill = 0.9f, float upper = -1f)
    {
        var list = new List<KitOpening> { new KitOpening(doorX - DoorWide * 0.5f, DoorWide, DoorHigh) };
        float gap = (w - 1.2f) / Mathf.Max(1, windows);
        for (int i = 0; i < windows; i++)
        {
            float x = 0.6f + gap * (i + 0.5f) - WindowWide * 0.5f;
            if (Mathf.Abs(x + WindowWide * 0.5f - doorX) < DoorWide * 0.5f + WindowWide * 0.5f + 0.2f) continue;
            list.Add(new KitOpening(x, WindowWide, WindowHigh, sill));
        }
        if (upper > 0f)
            for (int i = 0; i < windows; i++)
                list.Add(new KitOpening(0.6f + gap * (i + 0.5f) - WindowWide * 0.5f, WindowWide, WindowHigh * 0.9f, upper));
        return list.ToArray();
    }

    public static void Slab(KitRecipe r, KitPart part, string look, Vector3 lo, Vector3 hi)
    {
        r.Begin(part, look);
        r.Box(look, lo, hi);
    }

    public static void Legs(KitRecipe r, string look, float x0, float z0, float x1, float z1, float high, float thick, bool round = true)
    {
        foreach (var p in new[] { new Vector3(x0, 0f, z0), new Vector3(x1, 0f, z0), new Vector3(x0, 0f, z1), new Vector3(x1, 0f, z1) })
        {
            if (round) KitParts.Post(r, look, p, high, thick);
            else Slab(r, KitPart.Post, look, p - new Vector3(thick * 0.5f, 0f, thick * 0.5f), p + new Vector3(thick * 0.5f, high, thick * 0.5f));
        }
    }

    public static void Sign(KitRecipe r, string bracket, string board, string thing, Vector3 at, float side, SolidShape shape, Vector3 thingSize)
    {
        at.z = Mathf.Max(at.z, thingSize.z * 0.5f + 0.05f);
        KitParts.Beam(r, bracket, at, at + new Vector3(side * SignOut, 0f, 0f), 0.06f, false);
        KitParts.Plank(r, board, at + new Vector3(side * 0.15f - (side < 0 ? SignBoard : 0f), -0.45f, -0.03f), at + new Vector3(side * 0.15f + (side > 0 ? SignBoard : 0f), -0.12f, 0.03f));
        r.Begin(KitPart.Panel, thing);
        r.Add(shape, thing, at + new Vector3(side * (SignOut - 0.1f), -0.25f - thingSize.y * 0.5f, 0f), thingSize, Quaternion.identity);
    }
}
