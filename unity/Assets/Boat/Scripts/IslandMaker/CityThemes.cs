using System.Collections.Generic;
using UnityEngine;

// The great cities' themes (C30, the cities' design): eight ways a people builds a great city, each with the biomes and landforms it fits, its layout rule, its building types by name and size, its roof, house, colour and mark that the towns round it take after, and what is done only there; the five cities of a world are given five of them by greatest fit, the giant city always the giant's. A city's materials are always its own island's biome's, named from that biome's entries.
public enum CityLayout
{
    StreetAndPlots,
    ContourTerraces,
    DikesAndPans,
    SpineAndRibs,
    Girths,
    StiltRings,
    CapsAndBridges,
    CliffGalleries,
    Hulks,
}

public enum CityZone
{
    Waterfront,
    Market,
    Craft,
    Dwelling,
    Civic,
    Store,
    Garden,
}

public enum Standing
{
    Middle,
    High,
    Low,
}

public enum ZoneBy
{
    Wind,
    Height,
}

public sealed class BuildingType
{
    public string name, sign, word, trade, berth, kit, kitCity;
    public BuildingRole role;
    public CityZone zone;
    public float width, depth, cutInto;
    public int floors = 1;
    public bool open, smoky, water, noisy, wades, merged, workshop, floating;
    public HouseForm[] forms;

    public BuildingType(string name, BuildingRole role, float width, float depth, int floors = 1)
    {
        this.name = name;
        this.role = role;
        this.width = width;
        this.depth = depth;
        this.floors = floors;
        open = role == BuildingRole.Great || role == BuildingRole.Shop;
    }
}

public sealed class CityMaterials
{
    public static readonly string[] KitLooks = { "worn plank", "tarred plank", "rope", "sailcloth" };

    public string wall, frame, roof, panel, footing;

    public IEnumerable<string> Names()
    {
        yield return wall;
        yield return frame;
        yield return roof;
        yield return panel;
        yield return footing;
    }

    public string Line() => $"walls of {wall}, frames of {frame}, roofs of {roof}, panels of {panel}, footings of {footing}";

    public static CityMaterials For(CityTheme theme, Biome biome)
    {
        if (theme.home == biome.id) return theme.own;
        if (theme.afloat) return new CityMaterials { wall = biome.wrecks.Length > 0 ? biome.wrecks[0] : KitLooks[0], frame = KitLooks[0], roof = KitLooks[3], panel = KitLooks[1], footing = KitLooks[2] };
        var n = Natures.Of(biome.id);
        string Stone(params StoneKind[] kinds)
        {
            foreach (var k in kinds)
                foreach (var s in n.stones)
                    if (s.kind == k && s.place != StonePlace.Beach) return s.name;
            foreach (var k in kinds)
                foreach (var s in n.stones)
                    if (s.kind == k) return s.name;
            return null;
        }
        string Plant(params PlantLayer[] layers)
        {
            foreach (var l in layers)
                foreach (var p in n.plants)
                    if (p.layer == l) return p.name;
            return null;
        }
        string anyStone = n.stones.Count > 0 ? n.stones[0].name : biome.goods[0];
        string wall = Stone(StoneKind.Slabs, StoneKind.Columns, StoneKind.Boulders, StoneKind.Crust, StoneKind.Bone, StoneKind.Crystals, StoneKind.Glass, StoneKind.Ice) ?? anyStone;
        string frame = Plant(PlantLayer.Canopy, PlantLayer.Understory) ?? wall;
        string roof = theme.roofOfStone ? wall : Plant(PlantLayer.Ground, PlantLayer.Shore, PlantLayer.Understory) ?? wall;
        string panel = Plant(PlantLayer.Understory, PlantLayer.Ground, PlantLayer.Canopy) ?? wall;
        string footing = Stone(StoneKind.Boulders, StoneKind.Slabs, StoneKind.Columns, StoneKind.Pebbles) ?? wall;
        return new CityMaterials { wall = wall, frame = frame, roof = roof, panel = panel, footing = footing };
    }
}

public sealed class CityTheme
{
    public string id, name, home, plan, house, roof, colour, mark, silhouette, onlyHere, majors, zoning, kit, yardInstead;
    public float leastFront;
    public WallStyle wall;
    public readonly List<(string name, string why)> byDesign = new();
    public ZoneBy zoneBy = ZoneBy.Wind;
    public CityLayout layout;
    public CityMaterials own;
    public readonly Dictionary<string, float> biomes = new();
    public readonly Dictionary<Landform, float> forms = new();
    public float otherForms = 0.7f;
    public bool levels = true, floats, uncut, afloat, shipyard = true, roofOfStone, buildsShips = true;
    public readonly Dictionary<ReefKind, float> reefs = new();
    public float terrace;
    public BuildingType[] buildings;
    public OpenUse[] open;
    public bool wellShrine, gateYards, innFire, nearestOnGameSeed, breaksShips;
    public string ownBiome;
    public float firstWhereFits;
    public string[] quarterWords;

    public float Fit(string biome, Landform form, ReefKind reef = ReefKind.None) => (biomes.TryGetValue(biome, out var b) ? b : 0f) * (forms.TryGetValue(form, out var f) ? f : otherForms) * (reefs.TryGetValue(reef, out var r) ? r : 1f);

    public float Fit(IslandRecipe recipe) => Fit(recipe.biome.id, recipe.form, recipe.reef);

    public BuildingType Of(BuildingRole role)
    {
        foreach (var b in buildings)
            if (b.role == role) return b;
        return null;
    }

    public List<BuildingType> All(BuildingRole role) => new List<BuildingType>(System.Array.FindAll(buildings, b => b.role == role));

    public bool Needed(BuildingType b) => b.role == BuildingRole.Works && !b.workshop || b.role == BuildingRole.Shipyard || b.role == BuildingRole.Store || b.role == BuildingRole.Sacred;
}

public static class CityThemes
{
    public const string Workshop = "workshop", Pontoon = "floating pontoon";
    public const float HulksFitLeast = 0.5f, YardWide = 16f, YardDeep = 40f;

    static BuildingType B(string name, BuildingRole role, float w, float d, int floors = 1) => new BuildingType(name, role, w, d, floors);

    static BuildingType Shop(string name, string word, string sign, float w, float d, int floors = 1) => new BuildingType(name, BuildingRole.Shop, w, d, floors) { sign = sign, word = word };

    static CityTheme T(string id, string name, string home, CityLayout layout, string biomes, string forms)
    {
        var t = new CityTheme { id = id, name = name, home = home, layout = layout };
        foreach (var pair in biomes.Split(' '))
        {
            var kv = pair.Split('=');
            t.biomes[kv[0]] = float.Parse(kv[1], System.Globalization.CultureInfo.InvariantCulture);
        }
        foreach (var pair in forms.Split(' '))
        {
            var kv = pair.Split('=');
            if (kv[0] == "other") t.otherForms = float.Parse(kv[1], System.Globalization.CultureInfo.InvariantCulture);
            else t.forms[(Landform)System.Enum.Parse(typeof(Landform), kv[0])] = float.Parse(kv[1], System.Globalization.CultureInfo.InvariantCulture);
        }
        return t;
    }

    static readonly string[] Smoky = { "tar boiler", "tannery", "tar shed", "forge", "try-works", "brine boiler", "glass kiln", "smokehouse", "bark tannery", "guano store", "dye house", "scale-curing racks", "goat pen", "obsidian works" };
    static readonly string[] Noisy = { "smithy", "forge", "obsidian works", "tar shed", "windmill", "spore mill", "try-works", "net loft" };
    static readonly string[] Watery = { "shipyard slip", "black-sand slip", "spine slip", "canoe yards", "mending slip", "salting house", "try-works", "fish landing", "kelp drying racks" };
    static readonly string[] Wading = { "fish landing" };
    static readonly (string name, string trade)[] Trades =
    {
        ("smithy", "smith"), ("forge", "smith"), ("loom hall", "weaver"), ("windmill", "miller"), ("spore mill", "miller"), ("tithe barn", "grower"), ("tannery", "tanner"),
        ("bark tannery", "tanner"), ("tar shed", "shipwright"), ("try-works", "whaler"), ("brine boiler", "salter"), ("salting house", "salter"), ("glass kiln", "glassmaker"),
        ("obsidian works", "knapper"), ("dye house", "dyer"), ("lantern works", "lantern maker"), ("guano store", "guano trader"), ("net loft", "net maker"),
        ("scale-curing racks", "scale curer"), ("baleen screen-house", "baleen maker"), ("oil store", "whaler"), ("fish landing", "fisher"), ("smokehouse", "fisher"),
    };

    public static readonly CityTheme[] All = Make();

    static void Kit(CityTheme t, string kit, string pairs)
    {
        t.kit = kit;
        foreach (var b in t.buildings) b.kitCity = kit;
        foreach (var pair in pairs.Split(';'))
        {
            bool same = pair.Contains("==");
            var kv = pair.Replace("==", "=").Split('=');
            var b = System.Array.Find(t.buildings, x => x.name == kv[0].Trim());
            if (b == null) continue;
            b.kit = kv[1].Trim();
            b.merged = same;
        }
    }

    public static KitCity KitOf(CityTheme t) => KitBuildings.City(t.kit);

    public static bool HasRecipe(CityTheme t, BuildingType b)
    {
        var c = KitBuildings.City(b.kitCity ?? t.kit);
        return c != null && b.kit != null && (c.Type(b.kit) != null || c.Piece(b.kit) != null);
    }

    public static BuildingType SameAs(CityTheme t, BuildingType b)
    {
        if (!b.merged || b.kit == null || b.kit == b.name) return null;
        var into = System.Array.Find(t.buildings, x => x.name == b.kit);
        return into != null && into.kit == into.name ? into : null;
    }

    public static bool OwnRecipe(CityTheme t, BuildingType b) => HasRecipe(t, b) && (b.kit == b.name || SameAs(t, b) != null);

    static void Finish(CityTheme t, string store, string sacred)
    {
        var list = new List<BuildingType>(t.buildings);
        if (t.Of(BuildingRole.Store) == null) list.Add(B(store, BuildingRole.Store, 10f, 16f, 2));
        if (t.Of(BuildingRole.Sacred) == null) list.Add(B(sacred, BuildingRole.Sacred, 24f, 24f));
        list.Add(B("fish landing", BuildingRole.Works, 6f, 12f));
        var house = t.Of(BuildingRole.House);
        list.Add(new BuildingType(Workshop, BuildingRole.Works, house.width, house.depth, house.floors) { workshop = true });
        foreach (var b in list)
        {
            b.zone = b.role == BuildingRole.House || b.role == BuildingRole.PoorHouse ? CityZone.Dwelling
                : b.role == BuildingRole.Great || b.role == BuildingRole.Sacred ? CityZone.Civic
                : b.role == BuildingRole.Shop ? (b.name == "inn" ? CityZone.Waterfront : CityZone.Market)
                : b.role == BuildingRole.Store ? CityZone.Store
                : b.role == BuildingRole.Shipyard ? CityZone.Waterfront : CityZone.Craft;
            b.smoky = System.Array.IndexOf(Smoky, b.name) >= 0;
            b.water = System.Array.IndexOf(Watery, b.name) >= 0 || b.role == BuildingRole.Shipyard;
            b.noisy = System.Array.IndexOf(Noisy, b.name) >= 0 || b.role == BuildingRole.Shipyard;
            if (b.water) b.zone = CityZone.Waterfront;
            b.wades = System.Array.IndexOf(Wading, b.name) >= 0;
            foreach (var (name, trade) in Trades)
                if (name == b.name) b.trade = trade;
        }
        t.buildings = list.ToArray();
    }

    static CityTheme[] Make()
    {
        var chalk = T("chalk", "the chalk city", "downs", CityLayout.StreetAndPlots,
            "downs=1 moor=0.6 pines=0.5 palms=0.4 thorn=0.3 bamboo=0.3 jungle=0.2 ice=0.2 organ=0.2 glowmoss=0.2",
            "Rolling=1.2 Ridge=1 Dome=1 Mesa=0.9 Shelf=0.8 other=0.7");
        chalk.own = new CityMaterials { wall = "flint nodules", frame = "oak", roof = "wheat", panel = "hawthorn", footing = "chalk" };
        chalk.plan = "one street and its plots: narrow plots square to the main street and the cross street, back lanes behind, a bank round it with gates";
        chalk.house = "a narrow two-floored house, gable to the street, a long yard behind";
        chalk.roof = "steep thatch";
        chalk.colour = "dark stone checked with pale";
        chalk.mark = "the white horse cut in the hill";
        chalk.silhouette = "a dark-flecked white town on a green shoulder, its thatch a gold band, windmills on the skyline and the yard's sheer legs over the harbour";
        chalk.onlyHere = "the ship is ordered here, and her frames rise on the slip over the day she takes";
        chalk.terrace = 0f;
        chalk.quarterWords = new[] { "Market", "Quay", "Rows", "Hill", "Yards", "Fields" };
        chalk.buildings = new[]
        {
            B("flint house", BuildingRole.House, 7f, 12f, 2), B("lean-to cottage", BuildingRole.PoorHouse, 5f, 7f),
            B("wool hall", BuildingRole.Great, 14f, 40f), B("shipyard slip", BuildingRole.Shipyard, YardWide, YardDeep),
            B("tithe barn", BuildingRole.Works, 10f, 30f), B("loom hall", BuildingRole.Works, 10f, 28f), B("windmill", BuildingRole.Works, 7f, 7f, 3),
            B("tannery", BuildingRole.Works, 10f, 14f), B("tar shed", BuildingRole.Works, 8f, 12f),
            Shop("bakery", "bakery", "a loaf", 8f, 12f, 2), Shop("chandlery", "chandlery", "a sail", 8f, 14f, 2), Shop("smithy", "smithy", "a hammer", 9f, 12f),
            Shop("fishmonger", "fish shop", "a fish", 7f, 10f), Shop("inn", "inn", "a tankard", 12f, 18f, 2), Shop("cider house", "cider house", "an apple", 8f, 12f),
        };

        var cone = T("cone", "the terraced cone", "cone", CityLayout.ContourTerraces,
            "cone=1 ashgarden=0.9 geode=0.7 rust=0.7 jungle=0.5 pines=0.4 bamboo=0.4 glass=0.3 birdmount=0.3 organ=0.3 dryreef=0.3",
            "Caldera=1.2 Dome=1.1 Spires=1 Ridge=1 Mesa=0.9 Rolling=0.8 Shelf=0.5 other=0.8");
        cone.own = new CityMaterials { wall = "ropy lava", frame = "ohia", roof = "ropy lava", panel = "tree fern", footing = "clinker lava" };
        cone.plan = "contour terraces: every terrace a street with one row of houses backed against the next face up, one stair street straight up the fall line";
        cone.house = "a two-floored terrace house, a dark storey under a pale one, its back against the terrace face";
        cone.roof = "flat, a walk";
        cone.colour = "black and pale grey, red blossom at every door";
        cone.mark = "the plume";
        cone.silhouette = "the cone and its plume ringed with fine level lines, lit at night like a contour chart climbing the black mountain, a fire on the top";
        cone.onlyHere = "climb the stair street at dawn with the fire-keepers and read tomorrow's wind from the plume's lean";
        cone.roofOfStone = true;
        cone.terrace = 4.5f;
        cone.quarterWords = new[] { "Terrace", "Quay", "Steps", "Heights", "Forges", "Gardens" };
        cone.buildings = new[]
        {
            B("terrace house", BuildingRole.House, 6f, 10f, 2), B("fern hut", BuildingRole.PoorHouse, 4f, 6f),
            B("fire temple", BuildingRole.Great, 24f, 24f), B("black-sand slip", BuildingRole.Shipyard, YardWide, YardDeep),
            B("forge", BuildingRole.Works, 6f, 12f), B("bath house", BuildingRole.Works, 14f, 18f), B("plume watchtower", BuildingRole.Works, 5f, 5f, 4),
            B("obsidian works", BuildingRole.Works, 12f, 16f),
            Shop("knapper", "blade shop", "a blade", 6f, 10f), Shop("sulphur seller", "sulphur shop", "a flame", 6f, 10f), Shop("bakery", "bakery", "a loaf", 6f, 10f, 2),
            Shop("fishmonger", "fish shop", "a fish", 6f, 10f), Shop("inn", "inn", "a tankard", 10f, 14f, 2),
        };

        var salt = T("grid", "the white grid", "salt", CityLayout.DikesAndPans,
            "salt=1 thorn=0.7 glass=0.7 dryreef=0.6 palms=0.4 mangrove=0.3 downs=0.2",
            "Shelf=1.2 Crescent=1 Mesa=1 Rolling=0.9 Caldera=0.9 Dome=0.7 other=0.5");
        salt.own = new CityMaterials { wall = "salt crust", frame = "date palm", roof = "date palm", panel = "gypsum crystals", footing = "salt pillars" };
        salt.plan = "a square grid of dikes set square to the shore at the quay, houses along the dikes on the higher cells, pans in the low ones, every street straight";
        salt.house = "a one-floored courtyard house, square, round its own court, a windcatcher tower on it";
        salt.roof = "flat, with a windcatcher";
        salt.colour = "white on white";
        salt.mark = "the square windcatcher";
        salt.silhouette = "on a low white island a forest of square towers and one stepped white mass, pink light under the clouds";
        salt.onlyHere = "salt the catch: fresh fish turned into salted fish that keeps";
        salt.terrace = 0f;
        salt.buildsShips = false;
        salt.quarterWords = new[] { "Crossing", "Quay", "Pans", "Courts", "Boilers", "Pans" };
        salt.buildings = new[]
        {
            B("courtyard house", BuildingRole.House, 12f, 12f), B("pan-worker's row house", BuildingRole.PoorHouse, 6f, 8f),
            B("salt store", BuildingRole.Great, 30f, 30f), B("salting house", BuildingRole.Works, 10f, 30f), B("brine boiler", BuildingRole.Works, 8f, 10f),
            B("glass kiln", BuildingRole.Works, 8f, 8f), B("mending slip", BuildingRole.Shipyard, YardWide, YardDeep),
            Shop("salter", "salt shop", "a barrel", 10f, 10f), Shop("dyer", "dye shop", "a pink cloth", 10f, 10f), Shop("glassblower", "glass shop", "a glass", 8f, 8f),
            Shop("date seller", "date shop", "a palm", 8f, 8f), Shop("inn", "inn", "a tankard", 12f, 12f),
        };

        var bone = T("bone", "the bone city", "whalefall", CityLayout.SpineAndRibs,
            "whalefall=1 ice=0.6 dryreef=0.5 moor=0.3 organ=0.3 pines=0.3",
            "Crescent=1.2 Ridge=1.1 Twins=1 Dome=0.9 Shelf=0.9 other=0.8");
        bone.own = new CityMaterials { wall = "rib arches", frame = "rib arches", roof = "kelp forest", panel = "baleen", footing = "vertebra boulders" };
        bone.plan = "a spine and its ribs: a spine street along the island's long axis, rib lanes bending back toward the tail, houses between each pair";
        bone.house = "a low house of two arches with its roof laid to the ground and screens at the ends";
        bone.roof = "arched to the ground";
        bone.colour = "bone white, kelp brown and black";
        bone.mark = "the rib arch";
        bone.silhouette = "white arches against the sky, a cloud of gulls, black smoke from the try-works, the rib hall lit at night like a lantern";
        bone.onlyHere = "sit a night in the rib hall and hear the ghost whale sing, and learn from the whalers which way the whales will pass";
        bone.terrace = 3f;
        bone.quarterWords = new[] { "Bay", "Quay", "Tail", "Skull", "Try-works", "Wrack" };
        bone.buildings = new[]
        {
            B("rib house", BuildingRole.House, 5f, 9f), B("kelp hut", BuildingRole.PoorHouse, 4f, 6f),
            B("rib hall", BuildingRole.Great, 20f, 60f), B("spine slip", BuildingRole.Shipyard, YardWide, YardDeep),
            B("try-works", BuildingRole.Works, 10f, 12f), B("baleen screen-house", BuildingRole.Works, 8f, 12f), B("oil store", BuildingRole.Works, 8f, 10f),
            B("kelp drying racks", BuildingRole.Works, 4f, 20f),
            Shop("bone carver", "bone shop", "a carved rib", 5f, 9f), Shop("oil seller", "oil shop", "a lamp", 5f, 9f), Shop("baleen maker", "baleen shop", "a comb", 5f, 9f),
            Shop("fishmonger", "fish shop", "a fish", 5f, 9f), Shop("inn", "inn", "a tankard", 10f, 14f),
        };

        var giant = T("giant", "the city on the giant's back", "giant", CityLayout.Girths, "giant=1", "other=1");
        giant.own = new CityMaterials { wall = "weed meadow", frame = "back thicket", roof = "giant's scale", panel = "weed meadow", footing = "barnacle shore" };
        giant.plan = "girths: great ropes across the back from flank to flank, houses lashed in rows along each, a spine walk from the brow to the tail; nothing cut into the giant";
        giant.house = "a small house of poles and woven panels lashed to a rope at four points";
        giant.roof = "curved shell-shingle";
        giant.colour = "grey hide and glinting scale";
        giant.mark = "the lashing knot";
        giant.silhouette = "a low grey hump fringed with roofs that glint like fish scale, a slow spout at dawn, and not where the chart says";
        giant.onlyHere = "be aboard at the giant's hour, when it opens an eye: the stalls pack up, the girths creak and the whole city turns under your feet";
        giant.levels = false;
        giant.floats = true;
        giant.uncut = true;
        giant.quarterWords = new[] { "Well", "Pontoon", "Flank", "Spine", "Racks", "Meadow" };
        giant.buildings = new[]
        {
            B("girth house", BuildingRole.House, 4f, 7f), B("flank hut", BuildingRole.PoorHouse, 3.5f, 5f),
            B("brow house", BuildingRole.Great, 10f, 30f), B("blowhole well-house", BuildingRole.Works, 10f, 10f), B("scale-curing racks", BuildingRole.Works, 3f, 12f),
            B("goat pen", BuildingRole.Works, 8f, 8f), new BuildingType(Pontoon, BuildingRole.Shipyard, YardWide, YardDeep) { floating = true },
            Shop("scale seller", "scale shop", "a scale", 4f, 7f), Shop("pearl seller", "pearl shop", "a pearl", 4f, 7f), Shop("rope maker", "rope shop", "a knot", 4f, 7f),
            Shop("fishmonger", "fish shop", "a fish", 4f, 7f), Shop("inn", "inn", "a cup", 6f, 10f),
        };

        var stilt = T("stilt", "the stilt city", "mangrove", CityLayout.StiltRings,
            "mangrove=1 palms=0.6 jungle=0.5 bamboo=0.4 salt=0.2",
            "Shelf=1.2 Crescent=1.1 Rolling=0.9 other=0.7");
        stilt.own = new CityMaterials { wall = "nipa palm", frame = "red mangrove", roof = "nipa palm", panel = "nipa palm", footing = "black mangrove" };
        stilt.plan = "rings and spokes over the swamp: boardwalk rings round the quay with channels between them, spokes out from the quay, houses on stilts along the rings";
        stilt.house = "a small house on stilts with a ladder to the water and a canoe under it";
        stilt.roof = "high-peaked palm thatch";
        stilt.colour = "mangrove green and grey mud, red-brown bark";
        stilt.mark = "the heron";
        stilt.silhouette = "a fan of peaked thatch on stilts over grey mud, lamps doubled in still channels at night";
        stilt.onlyHere = "the tide makes the streets: at high water the channels between the rings are lanes for canoes, at low water they are mud and the boardwalks the only way";
        stilt.levels = false;
        stilt.quarterWords = new[] { "Water Market", "Quay", "Outer Ring", "Inner Ring", "Canoe Yards", "Gardens" };
        stilt.buildings = new[]
        {
            B("stilt house", BuildingRole.House, 5f, 8f), B("raft hut", BuildingRole.PoorHouse, 4f, 5f),
            B("tide temple", BuildingRole.Great, 16f, 16f), B("canoe yards", BuildingRole.Shipyard, YardWide, YardDeep),
            B("smokehouse", BuildingRole.Works, 6f, 8f), B("bark tannery", BuildingRole.Works, 8f, 10f), B("honey store", BuildingRole.Works, 4f, 4f),
            Shop("crab seller", "crab shop", "a crab", 5f, 8f), Shop("tanner", "bark shop", "a bark roll", 5f, 8f), Shop("honey seller", "honey shop", "a hive", 5f, 8f),
            Shop("fishmonger", "fish shop", "a fish", 5f, 8f), Shop("inn", "inn", "a cup", 8f, 10f),
        };

        var caps = T("caps", "the town in the caps", "fungus", CityLayout.CapsAndBridges,
            "fungus=1 glowmoss=0.8 bamboo=0.6 jungle=0.6 pines=0.3",
            "Dome=1 Twins=1 Caldera=1 other=0.8");
        caps.own = new CityMaterials { wall = "giant cap", frame = "giant cap", roof = "giant cap", panel = "puffball", footing = "soft tuff" };
        caps.plan = "caps and bridges: the houses ring the stems of the giant caps and climb into them, rope bridges join cap to cap, the low roots below";
        caps.house = "a round house ringed round a stem under a cap, a room up in the cap";
        caps.roof = "the cap itself, a dome";
        caps.colour = "red-brown caps, pale stems, a glow at dusk";
        caps.mark = "the glowing cap";
        caps.silhouette = "domes of red caps over the wood, rope bridges strung between them, the whole town glowing at dusk";
        caps.onlyHere = "walk the rope bridges at dusk when the wood lights up, and find the rings of caps that were not there yesterday";
        caps.levels = false;
        caps.quarterWords = new[] { "Spore Market", "Quay", "Low Roots", "Caps", "Dye Works", "Gardens" };
        caps.buildings = new[]
        {
            B("cap house", BuildingRole.House, 6f, 6f, 2), B("root hut", BuildingRole.PoorHouse, 4f, 5f),
            B("queen cap hall", BuildingRole.Great, 20f, 20f, 3), B("spore mill", BuildingRole.Works, 8f, 10f), B("dye house", BuildingRole.Works, 8f, 10f),
            B("lantern works", BuildingRole.Works, 6f, 8f), B("root slip", BuildingRole.Shipyard, YardWide, YardDeep),
            Shop("lantern seller", "lantern shop", "a glowing cap", 6f, 6f), Shop("dyer", "dye shop", "a cloth", 6f, 6f), Shop("flour seller", "flour shop", "a loaf", 6f, 6f),
            Shop("eel seller", "fish shop", "an eel", 6f, 6f), Shop("inn", "inn", "a cup", 8f, 8f, 2),
        };

        var cliff = T("cliff", "the cliff city of the birds", "birdmount", CityLayout.CliffGalleries,
            "birdmount=1 organ=0.9 moor=0.5 rust=0.4 ice=0.4 geode=0.3 cone=0.3",
            "Spires=1.2 Mesa=1.1 Ridge=1 Dome=0.9 other=0.6");
        cliff.own = new CityMaterials { wall = "guano-white rock", frame = "basalt boulders", roof = "tussock grass", panel = "low scrub", footing = "basalt boulders" };
        cliff.plan = "galleries: ledges cut level along the steep face one above another, the houses' fronts on the ledge and their rooms cut into the rock, a stair and rope lifts between";
        cliff.house = "a front of stone on a ledge with its rooms cut back into the rock";
        cliff.roof = "the rock itself, a turf lip over the door";
        cliff.colour = "white-streaked rock and dark doorways";
        cliff.mark = "the gannet";
        cliff.silhouette = "a white cliff stepped with dark doorways in rows among a million birds, rope lifts hanging down to the water";
        cliff.onlyHere = "ride the rope lift up the face at dusk when every bird at sea comes home";
        cliff.roofOfStone = true;
        cliff.terrace = 6f;
        cliff.quarterWords = new[] { "Egg Market", "Quay", "Nest Ledges", "Galleries", "Lifts", "Turf" };
        cliff.buildings = new[]
        {
            B("gallery house", BuildingRole.House, 6f, 4f, 2), B("nest-ledge hut", BuildingRole.PoorHouse, 4f, 3.5f),
            B("gannet hall", BuildingRole.Great, 18f, 12f, 2), B("guano store", BuildingRole.Works, 8f, 6f), B("rope lift house", BuildingRole.Works, 4f, 4f),
            B("egg cellar", BuildingRole.Works, 6f, 4f), B("net loft", BuildingRole.Works, 6f, 4f, 2), B("cave slip", BuildingRole.Shipyard, YardWide, YardDeep),
            Shop("egg seller", "egg shop", "an egg", 6f, 4f), Shop("feather seller", "feather shop", "a feather", 6f, 4f), Shop("guano trader", "guano shop", "a sack", 6f, 4f),
            Shop("fishmonger", "fish shop", "a fish", 6f, 4f), Shop("inn", "inn", "a cup", 8f, 5f, 2),
        };
        var hulks = T("hulks", "the city of lashed hulks", null, CityLayout.Hulks,
            "mangrove=0.9 palms=0.8 dryreef=0.7 thorn=0.5 jungle=0.4 bamboo=0.4 salt=0.4 downs=0.3 pines=0.2 moor=0.2 ice=0.2 cone=0.2 organ=0.2 whalefall=0.3 birdmount=0.2 fungus=0.2 glowmoss=0.2 glass=0.2 rust=0.2 geode=0.2 ashgarden=0.2",
            "Crescent=1.3 Shelf=1.1 other=0.8");
        hulks.reefs[ReefKind.Barrier] = 1.3f;
        hulks.reefs[ReefKind.Fringing] = 1.1f;
        hulks.reefs[ReefKind.None] = 0.9f;
        hulks.plan = "a packing of hulls round a moored flagship, bows to the prevailing swell: broad gangways from the shore's landing to the flagship and a ring of plank round it, planks between the hulls, ladders down into them";
        hulks.house = "a hull, its stern cabin above and its hold below, lashed to its neighbours";
        hulks.roof = "a sailcloth awning over a deck";
        hulks.colour = "tarred black hulls, grey salvaged plank, patched sailcloth";
        hulks.mark = "the knotted hawser";
        hulks.silhouette = "a thicket of masts with no ship under way, lanterns swinging in rows at night, the sound of hulls grinding and rigging";
        hulks.onlyHere = "bring a wreck in: the yard warps it into the pack, and it becomes a street; when the swell runs the whole city works and creaks, and the planks rise and fall underfoot";
        hulks.levels = false;
        hulks.buildsShips = false;
        hulks.breaksShips = true;
        hulks.floats = true;
        hulks.afloat = true;
        hulks.roofOfStone = false;
        hulks.quarterWords = new[] { "Flagship", "Gangway", "Bilges", "Sterns", "Yard", "Moorings" };
        hulks.buildings = new[]
        {
            B("middling hull", BuildingRole.House, 8f, 26f, 2), B("half-sunk hull", BuildingRole.PoorHouse, 7f, 20f),
            B("flagship", BuildingRole.Great, 14f, 50f, 3), B("breaking yard", BuildingRole.Shipyard, 16f, 50f), B("great hull", BuildingRole.Store, 12f, 36f, 2),
            B("tar boiler", BuildingRole.Works, 6f, 10f), B("smokehouse", BuildingRole.Works, 6f, 10f), B("net loft", BuildingRole.Works, 6f, 10f, 2),
            B("drowned bell", BuildingRole.Sacred, 10f, 10f),
            Shop("chandler", "chandlery", "a sail", 6f, 16f), Shop("salvage seller", "salvage hull", "an anchor", 6f, 16f), Shop("rope maker", "rope hull", "a knot", 6f, 16f),
            Shop("fishmonger", "fish hull", "a fish", 6f, 16f), Shop("inn", "inn", "a lantern", 8f, 26f, 2),
        };
        Finish(hulks, "great hull", "drowned bell");
        foreach (var b in hulks.buildings)
            b.berth = b.role == BuildingRole.Great || b.role == BuildingRole.Store || b.role == BuildingRole.Shipyard ? "ship" : b.name == "net loft" || b.name == "fish landing" ? "motor canoe" : "longship";
        hulks.majors = "a ring: the gangway from the landing out to the flagship and the ring of plank round it";
        hulks.zoning = "by the wind and the fire: the tar boilers and smokehouses downwind on the outermost hulls, where a burning hull can be cut loose; the market on the flagship's deck; the rich in the high sterns upwind, the poor in the half-sunk hulls downwind";
        Finish(chalk, "warehouse", "burial ground");
        Finish(cone, "pumice store", "ash field");
        Finish(salt, "salt barn", "burial ground");
        Finish(bone, "bone store", "bone garden");
        Finish(giant, "pontoon store", "sea-burial stair");
        giant.buildings = System.Array.FindAll(giant.buildings, b => b.name != "fish landing");
        giant.byDesign.Add(("fish landing", "none by design: the catch is landed on the floating pontoon, since nothing is built on the giant's wet flanks"));
        stilt.buildings = new List<BuildingType>(stilt.buildings) { B("burial island", BuildingRole.Sacred, 16f, 16f) }.ToArray();
        Finish(stilt, "stilt store", "burial island");
        Finish(caps, "spore store", "rot garden");
        Finish(cliff, "rock store", "sky burial ledge");
        foreach (var b in cliff.buildings) b.cutInto = b.role == BuildingRole.Great ? 24f : b.role == BuildingRole.Sacred ? 0f : 8f;
        cone.zoneBy = giant.zoneBy = ZoneBy.Height;
        chalk.majors = "a cross: the main street from the quay through the market and on up to the wool hall, and the cross street";
        cone.majors = "a stair: one stair street straight up the fall line from the quay to the fire temple, and the market's terrace round it";
        salt.majors = "a square: the quay dike to the market and the ring of great dikes round the market's block";
        bone.majors = "a spine: one street along the island's long axis from the quay end to the skull";
        giant.majors = "a T: the spine walk from brow to tail, and the girth from the floating quay across to it";
        stilt.majors = "a fan: boardwalk spokes out from the quay";
        caps.majors = "a ring: a road round the queen cap that every cap's lane joins";
        cliff.majors = "a zigzag: the cliff stair switching back up the face from the quay";
        chalk.zoning = "by the wind: the tannery and tar sheds downwind along the shore, the rich upwind on the hill";
        cone.zoning = "by height above the vents: the forges and the smoke low by the black sand, the rich high on the cone";
        salt.zoning = "by pan and dike, and the wind: the boilers and kilns downwind among the pans, the courts upwind";
        bone.zoning = "by the wind: the try-works downwind at the tail on the wrack, the skull end upwind for the rich";
        giant.zoning = "by wet flank and dry spine (the giant turns, so no downwind stays put): racks and pens on the wet flanks, the rich on the dry spine";
        stilt.zoning = "by the wind and the tide: smokehouses and the bark tannery downwind on the outer ring, the rich upwind on the inner";
        caps.zoning = "by the wind: the dye house downwind in the low roots, the rich upwind in the high caps";
        cliff.zoning = "by the wind: the guano store downwind at the face's end, the rich upwind on the high galleries";
        Kit(chalk, "chalk", "flint house=flint house; lean-to cottage=lean-to cottage; wool hall=wool hall; shipyard slip=shipyard slip; tithe barn=tithe barn; loom hall=loom hall; windmill=windmill; tannery=tannery; tar shed=tar shed; bakery=bakery; chandlery=chandlery; smithy=smithy; fishmonger=fishmonger; inn=inn; cider house=cider house; warehouse=warehouse; burial ground=burial ground; fish landing=fish landing; workshop=workshop");
        Kit(cone, "cone", "terrace house=terrace house; fern hut=fern hut; fire temple=fire temple; black-sand slip=black-sand slip; forge=forge; bath house=bath house; plume watchtower=plume watchtower; obsidian works=obsidian works; knapper=knapper; sulphur seller=sulphur seller; bakery=bakery; fishmonger=fishmonger; inn=inn; pumice store=pumice store; ash field=ash field; fish landing=fish landing; workshop=workshop");
        Kit(salt, "salt", "courtyard house=courtyard house; pan-worker's row house=pan-worker's row house; salt store=salt store; salting house=salting house; brine boiler=brine boiler; glass kiln=glass kiln; mending slip=mending slip; salter=salter; dyer=dyer; glassblower=glassblower; date seller=date seller; inn=inn; salt barn=salt barn; burial ground=burial ground; fish landing=fish landing; workshop=workshop");
        Kit(bone, "bone", "rib house=rib house; kelp hut=kelp hut; rib hall=rib hall; spine slip=spine slip; try-works=try-works; baleen screen-house=baleen screen-house; oil store=oil store; kelp drying racks=kelp drying racks; bone carver=bone carver; oil seller=oil seller; baleen maker=baleen maker; fishmonger=fishmonger; inn=inn; bone store=bone store; bone garden=bone garden; fish landing=fish landing; workshop=workshop");
        Kit(giant, "giant", "girth house=girth house; flank hut=flank hut; brow house=brow house; blowhole well-house=blowhole well-house; scale-curing racks=scale-curing racks; goat pen=goat pen; scale seller=scale seller; pearl seller=pearl seller; rope maker=rope maker; fishmonger=fishmonger; inn=inn; pontoon store=pontoon store; sea-burial stair=sea-burial stair; floating pontoon=floating pontoon; workshop=workshop");
        Kit(stilt, "stilt", "stilt house=stilt house; raft hut=raft hut; tide temple=tide temple; canoe yards=canoe yards; smokehouse=smokehouse; bark tannery=bark tannery; honey store=honey store; crab seller=crab seller; tanner=tanner; honey seller=honey seller; fishmonger=fishmonger; inn=inn; stilt store=stilt store; burial island=burial island; fish landing=fish landing; workshop=workshop");
        Kit(caps, "cap", "cap house=cap house; root hut=root hut; queen cap hall=queen cap hall; spore mill=spore mill; dye house=dye house; lantern works=lantern works; root slip=root slip; lantern seller=lantern seller; dyer=dyer; flour seller=flour seller; eel seller=eel seller; inn=inn; spore store=spore store; rot garden=rot garden; fish landing=fish landing; workshop=workshop");
        Kit(cliff, "rookery", "gallery house=gallery house; nest-ledge hut=nest-ledge hut; gannet hall=gannet hall; guano store=guano store; rope lift house=rope lift house; egg cellar=egg cellar; net loft=net loft; cave slip=cave slip; egg seller=egg seller; feather seller=feather seller; guano trader=guano trader; fishmonger=fishmonger; inn=inn; rock store=rock store; sky burial ledge=sky burial ledge; fish landing=fish landing; workshop=workshop");
        hulks.kit = "hulks";
        foreach (var b in hulks.buildings)
        {
            b.kit = b.name;
            b.kitCity = hulks.kit;
        }
        bone.open = new[] { new OpenUse("a yard"), new OpenUse("a kelp drying ground", OpenWhere.Water), new OpenUse("a boat hauled up", OpenWhere.Water), new OpenUse("a bone midden", OpenWhere.Downwind), new OpenUse("a garden patch") };
        chalk.open = new[] { new OpenUse("a kitchen garden"), new OpenUse("an apple garth"), new OpenUse("a hurdle fold", OpenWhere.Edge), new OpenUse("a drying green"), new OpenUse("a boat drawn up", OpenWhere.Water) };
        cone.open = new[] { new OpenUse("a terrace garden"), new OpenUse("an ash heap", OpenWhere.Downwind), new OpenUse("a sulphur drying floor", OpenWhere.Edge), new OpenUse("a fern patch"), new OpenUse("a canoe drawn up", OpenWhere.Water) };
        salt.open = new[] { new OpenUse("a date-palm court"), new OpenUse("a salt heap"), new OpenUse("a shaded mat court"), new OpenUse("a goat yard", OpenWhere.Edge), new OpenUse("a boat drawn up", OpenWhere.Water) };
        giant.open = new[] { new OpenUse("a weed meadow"), new OpenUse("a goat tether"), new OpenUse("a net-mending ground"), new OpenUse("a lashing ground for loose gear", OpenWhere.Edge), new OpenUse("a boat lashed down", OpenWhere.Water) };
        stilt.open = new[] { new OpenUse("a fish drying deck"), new OpenUse("a canoe berth", OpenWhere.Water), new OpenUse("a stack of crab pots"), new OpenUse("a mud garden", OpenWhere.Edge), new OpenUse("a hive log stand") };
        caps.open = new[] { new OpenUse("a spawn bed"), new OpenUse("a spore drying floor"), new OpenUse("a puffball patch"), new OpenUse("a stone fire pit clear of the flesh", OpenWhere.Edge), new OpenUse("a boat drawn up", OpenWhere.Water) };
        cliff.open = new[] { new OpenUse("a cleit yard where birds dry"), new OpenUse("a turf patch"), new OpenUse("an egg-sorting ground"), new OpenUse("a rope coiling ground", OpenWhere.Edge), new OpenUse("a boat hauled up", OpenWhere.Water) };
        hulks.open = new[] { new OpenUse("a berth for small boats"), new OpenUse("a salvage raft"), new OpenUse("a net-drying float"), new OpenUse("a crab-pot raft", OpenWhere.Edge), new OpenUse("a stripped hull kept for her timbers") };
        bone.wellShrine = bone.gateYards = true;
        bone.nearestOnGameSeed = true;
        chalk.innFire = stilt.innFire = cliff.innFire = true;
        giant.ownBiome = WorldSites.GiantBiome;
        hulks.firstWhereFits = HulksFitLeast;
        chalk.leastFront = 8f;
        cone.leastFront = 6.5f;
        salt.leastFront = 10f;
        bone.leastFront = 5.5f;
        chalk.wall = CityWalls.Chalk;
        bone.wall = CityWalls.Bone;
        bone.Of(BuildingRole.House).forms = HouseForms.Bone;
        giant.leastFront = 4.5f;
        stilt.leastFront = 5.5f;
        caps.leastFront = 6.5f;
        cliff.leastFront = 6.5f;
        hulks.leastFront = 8.5f;
        return new[] { chalk, cone, salt, bone, giant, stilt, caps, cliff, hulks };
    }

    public static CityTheme Find(string id) => System.Array.Find(All, t => t.id == id);

    public static CityTheme OwnOf(string biome) => System.Array.Find(All, t => t.ownBiome != null && t.ownBiome == biome);

    public static bool Apart(CityTheme t) => t.ownBiome != null || t.firstWhereFits > 0f;

    public static CityTheme Best(Biome biome, Landform form)
    {
        if (OwnOf(biome.id) is { } own) return own;
        CityTheme best = null;
        float most = -1f;
        foreach (var t in All)
        {
            if (Apart(t)) continue;
            float f = t.Fit(biome.id, form);
            if (f > most)
            {
                most = f;
                best = t;
            }
        }
        return best;
    }

    public static Dictionary<int, CityTheme> Assign(IList<(int key, IslandRecipe recipe, float fromHome)> cities, int giantKey)
    {
        var given = new Dictionary<int, CityTheme>();
        var taken = new HashSet<string>();
        if (giantKey >= 0)
        {
            var own = OwnOf(WorldSites.GiantBiome);
            given[giantKey] = own;
            taken.Add(own.id);
        }
        foreach (var first in All)
        {
            if (first.firstWhereFits <= 0f) continue;
            int firstKey = -1;
            float firstFit = first.firstWhereFits;
            foreach (var c in cities)
            {
                float f = first.Fit(c.recipe);
                if (c.key != giantKey && f >= firstFit && (firstKey < 0 || f > firstFit))
                {
                    firstFit = f;
                    firstKey = c.key;
                }
            }
            if (firstKey >= 0)
            {
                given[firstKey] = first;
                taken.Add(first.id);
            }
        }
        var pairs = new List<(float fit, float fromHome, int key, CityTheme theme)>();
        foreach (var c in cities)
            foreach (var t in All)
                if (t.ownBiome == null && c.key != giantKey) pairs.Add((t.Fit(c.recipe), c.fromHome, c.key, t));
        pairs.Sort((a, b) => a.fit != b.fit ? b.fit.CompareTo(a.fit) : a.fromHome != b.fromHome ? a.fromHome.CompareTo(b.fromHome) : a.key != b.key ? a.key.CompareTo(b.key) : System.Array.IndexOf(All, a.theme).CompareTo(System.Array.IndexOf(All, b.theme)));
        foreach (var p in pairs)
        {
            if (given.ContainsKey(p.key) || taken.Contains(p.theme.id)) continue;
            given[p.key] = p.theme;
            taken.Add(p.theme.id);
        }
        return given;
    }

    public static void NearestTakes(Dictionary<int, CityTheme> given, IList<(int key, IslandRecipe recipe, float fromHome)> cities, int giantKey, string kind)
    {
        int nearest = -1;
        float nearestKm = float.MaxValue;
        foreach (var c in cities)
        {
            if (c.key == giantKey || !given.TryGetValue(c.key, out var t) || t.firstWhereFits > 0f) continue;
            if (c.fromHome < nearestKm)
            {
                nearestKm = c.fromHome;
                nearest = c.key;
            }
        }
        if (nearest < 0 || given[nearest].id == kind) return;
        var was = given[nearest];
        foreach (var c in cities)
            if (given.TryGetValue(c.key, out var t) && t.id == kind) given[c.key] = was;
        given[nearest] = Find(kind);
    }
}
