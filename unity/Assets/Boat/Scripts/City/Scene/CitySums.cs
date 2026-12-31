using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The sums of a great city's lay worked off the main thread (C78): everything CityScene.Lay needs that touches no Unity object, run on a worker once the city's island is raised, in the order the lay took them on the main thread before (so the same plan lays the same city): the paving's streets, squares, door quays and open ground (CityPaving), the plots' buildings (CityBlocks.Add), the market and its floor, the door paths, the fronts (CityFronts), the buildings' tiles and their meshes' vertices (CityHouses.TilesOf), the street signs' spots (CitySigns.SignSpots), the street furniture and its tiles (CityFurniture.Lay), and the bone city's cobbles' pixels for each surface not yet made (CityGround.CobblesWorked), and (C79) the ground's skins cut into tiles with their normals summed (CityGround.CutUp), so each is a mesh made in one short job; the island's ground is read through its own locked tiles (MadeGround). Since C79 the cobbles' pixels are worked alongside the rest and the buildings' tiles side by side (each kit's recipe in one tile only, its leaves never read there). What each part took on the worker is kept (took, clock()), for the lay's log. The main thread then only makes the meshes, the colliders and the objects from it.
public sealed class CitySums
{
    public readonly CityPlan plan;
    readonly System.Func<Vector2, float> ground;
    readonly float line, sea;
    readonly HashSet<CityPaving.Surface> cobbledAlready;

    public CityPaving paving;
    public PavedStreets paved;
    public StreetWeeds weeds;
    public StreetSides sides;
    List<(PavingGrowth, Vector3, Vector2)> weedsPaved = new();
    public CityBlocks blocks;
    public CityFronts fronts;
    public EarthworksLaid earthworks;
    public StreetSteps steps;
    public CityBoardwalks.Laid boardwalks;
    public CityUnderfoot underfoot;
    public CityDecks.Laid decks;
    public IslandShape shape;
    public string afarFolder, afarShipped;
    public System.Func<double> clock = () => 0.0;
    public Hinterland hinterland;
    public CityFarmsteads.Said farmsteads = new();
    public CityHamlets.Said hamlets = new();
    public CityVillages.Said villages = new();
    public CityFieldWalls.Said fieldWalls = new();
    public List<TerraceFlights.Way> stairs = new();
    public CityFurniture furniture;
    public SquaresLaid squares;
    public ShipsLaid ships;
    public CityHouses.Tiled houses;
    public LayingPieces pieces;
    public List<SignPost> signs;
    public int signsMoved, signsLeftOut;
    public string frontsSaid = "";
    public readonly Dictionary<CityPaving.Surface, Color32[]> cobbles = new();
    public readonly List<CityGround.Cut> cuts = new();
    public readonly List<(string part, double ms)> took = new();
    public double cobblesAlongside;

    public const string Earthworks = "the squares' walls and cuts", Flags = "paved streets", Streets = "streets", Plots = "plots", Market = "market", DoorPaths = "door paths", Fronts = "fronts", Tiles = "buildings' tiles", Signs = "signs' spots", Furniture = "furniture", Cobbles = "cobbles", Cut = "the ground cut into tiles", Farmsteads = "the hinterland's farmsteads and hamlets";
    public const string Stairs = "the terrace stairs", Lived = "the squares lived in", Afloat = "ships";

    public CitySums(CityPlan plan, System.Func<Vector2, float> ground, float line, float sea, HashSet<CityPaving.Surface> cobbledAlready)
    {
        this.plan = plan;
        this.ground = ground;
        this.line = line;
        this.sea = sea;
        this.cobbledAlready = cobbledAlready;
    }

    double from;

    void Begin() => from = clock();

    void Took(string part) => took.Add((part, (clock() - from) * 1000.0));

    public double Ms
    {
        get
        {
            double ms = 0.0;
            foreach (var t in took) ms += t.ms;
            return ms;
        }
    }

    public string Said()
    {
        var parts = new List<string>();
        foreach (var (part, ms) in took) parts.Add(string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0} {1:0} ms", part, ms));
        return string.Join(", ", parts) + string.Format(System.Globalization.CultureInfo.InvariantCulture, " (the cobbles {0:0} ms alongside the rest, the tiles side by side)", cobblesAlongside);
    }

    void Ships()
    {
        Begin();
        paving = new CityPaving(plan);
        blocks = new CityBlocks();
        underfoot = new CityUnderfoot(ground);
        bool grained = KitBuildings.Grained(CityThemes.KitOf(plan.theme).id);
        ships = new ShipsLaid(LandFirst.By.Ships(plan), grained);
        ships.As(blocks, underfoot);
        fronts = new CityFronts();
        steps = new StreetSteps();
        weeds = new StreetWeeds(weedsPaved);
        Took(Afloat);
        Begin();
        Countryside();
        blocks.DressPieces();
        Took(Farmsteads);
        Begin();
        houses = CityHouses.TilesOf(blocks, grained, afarFolder, afarShipped);
        Took(Tiles);
        Begin();
        signs = ShipSigns.Spots(plan, ships.made);
        Furnish();
        Took(Signs);
    }

    SleeperShown.Laid sleeper;

    void Furnish()
    {
        furniture = new CityFurniture();
        foreach (var (at, _) in ships.made.lamps)
        {
            var on = new Vector2(at.x, at.z);
            furniture.placed.Add(new CityFurniture.Placed(CitySkyline.LampPost, null, on, Vector2.up, Vector3.up * (at.y - ground(on))));
        }
        foreach (var at in ships.made.bollards) furniture.placed.Add(new CityFurniture.Placed("bollard", null, new Vector2(at.x, at.z), Vector2.up));
    }

    void Countryside()
    {
        if (shape == null || !CityFarmsteads.Lays(plan)) return;
        hinterland = shape.hinterland ?? Hinterland.Plan(shape, new IslandSites { city = plan });
        farmsteads = CityFarmsteads.Lay(plan, hinterland.places, blocks, ground, sea, shape.ways);
        hamlets = CityHamlets.Lay(plan, hinterland.places, blocks, ground, sea, shape.ways);
        villages = CityVillages.Lay(plan, hinterland, blocks, ground, sea, shape.ways);
        fieldWalls = CityFieldWalls.Lay(plan, hinterland, blocks, ground, shape.ways, shape.Left is { } left ? left.InTheBed : null);
    }

    void Pave()
    {
        paved = new PavedStreets(plan, ground, blocks.StopPaving(), paving.paths);
        paved.Replaces(paving);
        underfoot.Paved(paved);
        weedsPaved = new List<(PavingGrowth, Vector3, Vector2)>(paved.Growths());
        Took(Flags);
        Begin();
    }

    public void Sum()
    {
        if (plan.ships != null) Ships();
        else Land();
        pieces = new LayingPieces(this, plan);
    }

    void Land()
    {
        double cobblesFrom = clock();
        var pixels = new System.Collections.Concurrent.ConcurrentDictionary<CityPaving.Surface, Color32[]>();
        double cobblesTook = 0.0;
        var cobbling = System.Threading.Tasks.Task.Run(() =>
        {
            System.Threading.Tasks.Parallel.ForEach((CityPaving.Surface[])System.Enum.GetValues(typeof(CityPaving.Surface)), s =>
            {
                if (cobbledAlready.Contains(s)) return;
                var p = CityGround.CobblesWorked(plan.theme.id, s);
                if (p != null) pixels[s] = p;
            });
            cobblesTook = (clock() - cobblesFrom) * 1000.0;
        });
        Begin();
        paving = new CityPaving(plan);
        foreach (var s in plan.streets) paving.Street(s, ground, line);
        bool bare = !(CommandLine.Has(PavedStreets.Flag) && PavedStreets.PavingOf(plan) != null && !CityFloors.Earthen(plan));
        foreach (var a in plan.areas)
            if (a.kind == "market" && bare) paving.Earth(a, ground, CityPaving.Reach(plan, a, ground, sea));
            else if (a.kind == "market") continue;
            else if (CityJoins.IsJoint(a)) paving.Joint(a, ground);
            else paving.Square(a, ground);
        foreach (var e in plan.waterfront) paving.DoorQuay(e, ground);
        paving.Open(plan, ground);
        Took(Streets);
        Begin();
        blocks = new CityBlocks();
        foreach (var p in plan.plots) blocks.Add(p, ground, sea, plan.slip);
        Took(Plots);
        Begin();
        blocks.Market(plan, ground);
        underfoot = new CityUnderfoot(ground);
        blocks.Walkways(plan, ground, sea, underfoot);
        decks = CityDecks.Lay(plan, blocks, underfoot, ground, sea);
        CityGround.QuaysUnderfoot(plan, underfoot, ground);
        paving.MarketFloor(blocks.marketAt, blocks.marketFront, blocks.marketWide, blocks.marketDeep, ground);
        Took(Market);
        Begin();
        paving.DoorPaths(plan, blocks.Doors(undressed: true), ground);
        paving.DoorPaths(plan, blocks, ground);
        Took(DoorPaths);
        Begin();
        if (CommandLine.Has(PavedStreets.Flag) && PavedStreets.PavingOf(plan) != null) Pave();
        StreetBridges.Lay(plan, blocks, underfoot, ground, paved);
        earthworks = EarthworksLaid.Lay(plan, blocks, shape != null ? shape.beds.runs : System.Array.Empty<EarthRun>(), ground);
        steps = StreetSteps.Lay(plan, blocks, underfoot.At);
        GreatBones.Lay(plan, blocks, ground);
        CapsAbove.Lay(plan, blocks, ground);
        BrinePans.Lay(plan, blocks, ground);
        SquareFlights.Lay(plan, blocks, underfoot);
        if (shape != null) SquareEdges.Lay(plan, blocks, shape.beds.runs, ground);
        GirthRopes.Lay(plan, blocks, ground);
        sleeper = SleeperShown.Lay(plan, blocks, shape, ground);
        boardwalks = CityBoardwalks.Lay(plan, blocks, underfoot, ground, sea);
        steps.Ramps(plan, ground);
        Took(Earthworks);
        Begin();
        if (CommandLine.Has(SquaresLaid.Flag))
        {
            squares = SquaresLaid.Lay(plan, blocks, p => CityDecks.Stands(plan, underfoot, p));
            squares.Uncovers(paving);
            Took(Lived);
            Begin();
        }
        fronts = new CityFronts();
        fronts.Lay(plan, blocks, ground, sea, paving.paths);
        frontsSaid = fronts.Said();
        Took(Fronts);
        Begin();
        Countryside();
        Took(Farmsteads);
        Begin();
        stairs = CityStairs.Lay(plan, blocks, ground);
        blocks.DressPieces();
        Took(Stairs);
        Begin();
        houses = CityHouses.TilesOf(blocks, KitBuildings.Grained(CityThemes.KitOf(plan.theme).id), afarFolder, afarShipped);
        Took(Tiles);
        Begin();
        signs = CitySigns.SignSpots(plan, underfoot.At);
        signsMoved = CitySigns.SignsMoved;
        signsLeftOut = CitySigns.SignsLeftOut;
        Took(Signs);
        Begin();
        furniture = new CityFurniture { squares = squares, flames = sleeper.flames };
        furniture.Lay(plan, underfoot.At, blocks.kept, blocks.stallsHeld, blocks.Doors(), sea);
        sides = StreetSides.Lay(plan, blocks, underfoot, ground, sea);
        furniture.Beside(plan, sides);
        weeds = new StreetWeeds(weedsPaved.Concat(sides.growths));
        Took(Furniture);
        Begin();
        cobbling.Wait();
        foreach (var s in paving.skins.Keys)
            if (pixels.TryGetValue(s, out var p)) cobbles[s] = p;
        Took(Cobbles);
        cobblesAlongside = cobblesTook;
        Begin();
        foreach (var k in paving.skins.Values)
            if (k.Count > 0) cuts.AddRange(CityGround.CutUp(k));
        Took(Cut);
    }
}
