using System.Collections.Generic;
using UnityEngine;

// A great city's plan (C30): its streets, its plots (each with its building type by name and size, the way it fronts, and whether it is open inside or only a front), its quarters, the market, the great building, the quay (dredged, or floating on the giant), the shipyard where its theme has one, the poor quarter, the street's furniture and the signs and what each carries, and since C52 its landward edge (CityWall); laid on the island's own ground by its theme's layout rule (CityLayouts), never in the sea, on a cliff or across a street. K35: a home's households (one to three people each, by the seed), and where the city's ground holds under LeastHouseholds homes, several households a home, the bigger homes first, and its storeys (one for every HouseholdsAStorey households). C123: a street of the city's one main street is marked (CityStreet.main) and carries its order's floor (CityStreet.floor).
public sealed class CityArea
{
    public string kind;
    public Vector2 at, front = Vector2.up, floorAt;
    public float width, depth, radius, floor, top = float.NegativeInfinity;
    public int plots;
    public bool whole, asItLies;
    public SquareShelf shelf;
    public SquareForm form;

    public float Off(Vector2 p) => form != null ? form.Off(p) : (p - at).magnitude - radius;
    public string quarter, name, use;
    public readonly List<CityThing> things = new();
}

public sealed class CityQuarter
{
    public string name, kind;
    public Vector2 at;
}

public sealed class CityThing
{
    public string kind;
    public Vector2 at, facing;
}

public sealed class CitySign
{
    public string on, picture, words;
    public Vector2 at, facing;
}

public sealed class CityPlan
{
    public CityTheme theme;
    public CityMaterials materials;
    public string name;
    public int people, housesWanted, poorWanted;
    public Vector2 centre, quay, seaward, market, quayEnd, anchorage, wind = Vector2.up;
    public int fieldCells;
    public readonly List<Vector2> caps = new();
    public float radius, landShare, marketRadius;
    public bool floatingQuay, spread, wornEdges, boarded, rock, lashed, uncut, hall = true;
    public readonly List<Vector3> planted = new(), oldTrees = new();
    public SquareForm marketForm;
    public readonly List<SquareOblong> pans = new(), hards = new();
    public readonly List<(Vector2 at, Vector2 way, float half, float high, bool jaw)> bones = new();

    public CityAbove above;
    public IslandRecipe sleeper;

    public float OffTheMarket(Vector2 p) => marketForm != null ? marketForm.Off(p) : (p - market).magnitude - marketRadius;
    public ShipsAt ships;
    public CityPlot great, shipyard;
    public CitySlip slip;
    public readonly List<CityStreet> streets = new();
    public readonly List<CityPlot> plots = new(), open = new();
    public readonly List<CityArea> areas = new();
    public readonly List<CityQuarter> quarters = new();
    public readonly List<CityThing> furniture = new();
    public readonly List<CityQuarterEdge> quarterEdges = new();
    public readonly List<CitySign> signs = new();
    public readonly List<CityStair> stairs = new(), cutBack = new(), bankStairs = new();
    public readonly List<List<Vector2>> terraceLanes = new();
    public readonly List<Vector2> quayLandings = new();
    public readonly List<List<CityThing>> landingBollards = new();
    public readonly List<(Vector2 from, Vector2 to)> toTheQuay = new();
    public readonly List<(Vector2 from, Vector2 nearest)> landingsOff = new();
    public CityWall wall;
    public CityJoins.Said joins;
    public CityPlaces.Said places;
    public SquareStairs.Said squareStairs;
    public readonly List<string> gave = new(), absent = new();
    public readonly List<CityEdge> waterfront = new();
    public readonly List<List<Vector2>> movedLines = new();
    public int lanesNarrowed, packed, gardens, dressed, edged, squares, squaresCut, spurs, unforked, nearestSpurs, offTheWall, suburbs, offTheStreets, knits, rungs, lateRungs, raisedDoors, doorQuays, setDown, offTheBeds, offTheLine, doorsSetDown, doorsRaised, levelled;
    public float dropped, reach = float.NegativeInfinity, moved, edgeBank;

    public Vector2 Laid(Vector2 islandAt) => islandAt + centre;

    public CityPlanRules Rules => theme.Rules;

    public int Houses => Count(BuildingRole.House) + Count(BuildingRole.PoorHouse);

    public CityStreet Main => streets.Find(s => s.kind == CityStreetKind.Main);

    public int Count(BuildingRole role) => plots.FindAll(p => p.type.role == role).Count;

    public SortedDictionary<string, int> CountByType()
    {
        var counts = new SortedDictionary<string, int>();
        foreach (var p in plots) counts[p.type.name] = counts.TryGetValue(p.type.name, out var n) ? n + 1 : 1;
        return counts;
    }

    public SortedDictionary<string, int> FurnitureByKind()
    {
        var counts = new SortedDictionary<string, int>();
        foreach (var f in furniture) counts[f.kind] = counts.TryGetValue(f.kind, out var n) ? n + 1 : 1;
        return counts;
    }

    public float WalkMetres
    {
        get
        {
            float most = 0f;
            foreach (var s in streets)
                if (s.kind == CityStreetKind.Main || s.kind == CityStreetKind.Spine || s.kind == CityStreetKind.Stair || s.kind == CityStreetKind.Dike && s.name != null) most += s.Length;
            return most;
        }
    }
}
