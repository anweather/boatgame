using System.Collections.Generic;
using UnityEngine;

// A great city's plan (C30): its streets, its plots (each with its building type by name and size, the way it fronts, and whether it is open inside or only a front), its quarters, the market, the great building, the quay (dredged, or floating on the giant), the shipyard where its theme has one, the poor quarter, the street's furniture and the signs and what each carries, and since C52 its landward edge (CityWall); laid on the island's own ground by its theme's layout rule (CityLayouts), never in the sea, on a cliff or across a street. K35: a home's households (one to three people each, by the seed), and where the city's ground holds under LeastHouseholds homes, several households a home, the bigger homes first, and its storeys (one for every HouseholdsAStorey households). C123: a street of the city's one main street is marked (CityStreet.main) and carries its order's floor (CityStreet.floor).
public enum CityStreetKind
{
    Main,
    Street,
    Lane,
    Stair,
    Dike,
    Spine,
    Rib,
    Girth,
    Walkway,
    Bridge,
    Gallery,
    Terrace,
}

public sealed class CityStreet
{
    public string name;
    public CityStreetKind kind;
    public RoadRank rank;
    public Way way;
    public bool cut, island, borrowed, level, main;
    public StreetFloor floor;

    public float Length => way.Length;
}

public enum CityEdgeKind
{
    Quay,
    Embankment,
    Boardwalk,
}

public sealed class CityStair
{
    public CityStreet street;
    public Vector3 top, foot;
    public Vector3? carriedFrom;
    public CityArea square;
    public TerraceFlights.Way laid;
}

public sealed class CityEdge
{
    public CityEdgeKind kind;
    public CityStreet street;
    public float from, to, top, half;
    public bool door;
    public readonly List<Vector2> line = new(), edge = new(), moorings = new();
    public readonly List<float> alongs = new(), heights = new();

    public float HeightAt(float along)
    {
        for (int k = 1; k < alongs.Count; k++)
            if (along <= alongs[k]) return Mathf.Lerp(heights[k - 1], heights[k], Mathf.InverseLerp(alongs[k - 1], alongs[k], along));
        return heights.Count > 0 ? heights[heights.Count - 1] : float.NegativeInfinity;
    }

    public float Length => to - from;
}

public sealed class CityPlot
{
    public BuildingType type;
    public CityZone zone;
    public Standing standing;
    public Vector2 at, front;
    public float width, depth, floor;
    public string quarter, name, sign;
    public int form = -1, side, dwellers, storeys;
    public int[] households;
    public bool mirrored, fallback, byYard, row;
    public CityStreet street;
    public string use;

    public bool Open => type.open;

    public Vector2 Side => new Vector2(front.y, -front.x);

    public Vector2 Building => at + front * (depth * 0.5f - BuildingDepth * 0.5f);

    public HouseForm Form => form >= 0 && type.forms != null && form < type.forms.Length ? type.forms[form] : null;

    public float BuildingWidth => Mathf.Min(Form?.width ?? type.width, width);

    public float BuildingDepth => Mathf.Min(Form?.depth ?? type.depth, depth);

    public IEnumerable<Vector2> Points(float step, bool building = false)
    {
        float w = building ? BuildingWidth : width, d = building ? BuildingDepth : depth;
        var c = building ? Building : at;
        int nw = Mathf.Max(1, Mathf.CeilToInt(w / step)), nd = Mathf.Max(1, Mathf.CeilToInt(d / step));
        for (int j = 0; j <= nd; j++)
            for (int i = 0; i <= nw; i++) yield return c + Side * (w * (i / (float)nw - 0.5f)) + front * (d * (j / (float)nd - 0.5f));
    }
}

public sealed class CityArea
{
    public string kind;
    public Vector2 at, front = Vector2.up;
    public float width, depth, radius, top = float.NegativeInfinity;
    public int plots;
    public bool whole;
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
    public bool floatingQuay, spread;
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

    public Vector2 Laid(Vector2 islandAt) => islandAt + centre;
    public readonly List<CityEdge> waterfront = new();
    public readonly List<List<Vector2>> movedLines = new();
    public int lanesNarrowed, packed, gardens, dressed, edged, squares, squaresCut, spurs, unforked, nearestSpurs, offTheWall, suburbs, offTheStreets, knits, rungs, lateRungs, raisedDoors, doorQuays, setDown, offTheBeds, offTheLine, doorsSetDown, doorsRaised, levelled;
    public float dropped, reach = float.NegativeInfinity, moved, edgeBank;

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

public static class CityPlans
{
    public const float Across = 600f, WalkPace = 3.2f, HarbourRadius = 150f, PontoonLongest = 160f, PontoonStep = 2f;
    public const float Radius = Across * 0.5f;
    public const int SizeFrom = 600, SizeTo = 1500, SizeAHouse = 5, MostShops = 5, HouseholdSalt = 1293, LeastHouseholds = 120, HouseholdsAStorey = 2;
    public static readonly int[] HouseholdShares = { 60, 30, 10 };
    public const float PoorShare = 0.25f, HoldsAt = 0.4f, WaterfrontRise = 6f, WaterfrontDeep = 2f;
    public const float Cell = 2f, Margin = 220f, StreetClear = 0.5f, PlotLowest = 0.6f, StreetLowest = 0.4f, WetLowest = 0.45f, CliffSlope = 0.9f, PlotMostRise = 5f, BuildingMostRise = 1.5f;
    public const float LeastStreet = 12f, Densify = 4f, MarketRadius = 30f, QuayLength = 60f, QuayDepth = 12f, PlotGap = 1f, NearPad = 4f;
    public const int Stalls = 12, MostPlaceRings = 40, Bollards = 6, Troughs = 3;
    public const float LampEvery = 25f, BenchEvery = 60f, BerthDepth = 1.2f, Freeboard = 1.5f, FlagshipDepth = 4f;

    public static float DeckAt(float seaHeight, BuildingType berth) => seaHeight + (berth.role == BuildingRole.PoorHouse || berth.role == BuildingRole.Sacred ? Freeboard * 0.3f : Freeboard);

    public static float WalkSeconds(float metres) => metres / WalkPace;

    public static int HousesOf(int seed) => (SizeFrom + (int)(Seeded.Plan(seed, 1290) * (SizeTo - SizeFrom + 1))) / SizeAHouse;

    public static int HouseholdOf(int seed, int home)
    {
        int u = (int)(Seeded.Unit(seed, home, HouseholdSalt) * 100f), sum = 0;
        for (int k = 0; k < HouseholdShares.Length; k++)
        {
            sum += HouseholdShares[k];
            if (u < sum) return k + 1;
        }
        return HouseholdShares.Length;
    }

    public static float HouseholdMean
    {
        get
        {
            int all = 0, people = 0;
            for (int k = 0; k < HouseholdShares.Length; k++)
            {
                all += HouseholdShares[k];
                people += HouseholdShares[k] * (k + 1);
            }
            return people / (float)System.Math.Max(1, all);
        }
    }

    public static bool Home(CityPlot p) => p.type.role == BuildingRole.House || p.type.role == BuildingRole.PoorHouse;

    public static int[] HouseholdsAHome(List<CityPlot> homes) => HouseholdsAHome(homes, 0, null);

    public static int[] HouseholdsAHome(List<CityPlot> homes, int wanted, System.Func<CityPlot, bool> first)
    {
        int n = homes.Count, all = System.Math.Max(System.Math.Max(n, LeastHouseholds), wanted);
        var order = new List<int>();
        for (int k = 0; k < n; k++) order.Add(k);
        order.Sort((a, b) =>
        {
            if (first != null && first(homes[a]) != first(homes[b])) return first(homes[a]) ? -1 : 1;
            int c = (homes[b].BuildingWidth * homes[b].BuildingDepth).CompareTo(homes[a].BuildingWidth * homes[a].BuildingDepth);
            return c != 0 ? c : a.CompareTo(b);
        });
        var count = new int[n];
        for (int r = 0; r < n; r++) count[order[r]] = all / n + (r < all % n ? 1 : 0);
        return count;
    }

    public static int StoreysOf(CityPlot p) => p.households == null || p.households.Length <= 1 ? p.type.floors : System.Math.Max(p.type.floors, (p.households.Length + HouseholdsAStorey - 1) / HouseholdsAStorey);

    public static bool Holds(CityPlot p) => p.width + 0.01f >= p.type.width && p.depth + 0.01f >= p.type.depth;

    public static bool Tall(CityPlan plan, CityPlot p)
    {
        if (plan.theme == null || plan.Rules.tallFloors <= 0 || p.type.role != BuildingRole.House || !Holds(p) || p.depth + 0.01f < plan.Rules.tallDepth) return false;
        var look = LookAt(plan, p.at);
        if (look != null && look.floors > 0) return look.floors >= plan.Rules.tallFloors;
        return !plan.Rules.tallMiddleOnly || p.standing == Standing.Middle;
    }

    public static CityQuarter QuarterAt(CityPlan plan, Vector2 at)
    {
        CityQuarter best = null;
        foreach (var q in plan.quarters)
            if (best == null || (q.at - at).sqrMagnitude < (best.at - at).sqrMagnitude) best = q;
        return best;
    }

    public static CityQuarterLook LookAt(CityPlan plan, Vector2 at) => plan.theme == null || !plan.Rules.Quartered ? null : plan.Rules.LookOf(QuarterAt(plan, at)?.kind);

    public static int StoreysOf(CityPlan plan, CityPlot p) => Tall(plan, p) ? System.Math.Max(plan.Rules.tallFloors, StoreysOf(p)) : StoreysOf(p);

    public static int HouseholdsWanted(CityPlan plan, int homes) => plan.theme != null && plan.Rules.mostHouseholds > 1 ? System.Math.Min(plan.housesWanted, homes * plan.Rules.mostHouseholds) : 0;

    public static int Households(CityPlan plan, int seed)
    {
        var homes = plan.plots.FindAll(Home);
        int wanted = HouseholdsWanted(plan, homes.Count);
        var count = wanted > 0 ? HouseholdsAHome(homes, wanted, p => Tall(plan, p)) : HouseholdsAHome(homes);
        int household = 0, people = 0;
        for (int k = 0; k < homes.Count; k++)
        {
            var p = homes[k];
            p.households = new int[count[k]];
            p.dwellers = 0;
            for (int h = 0; h < count[k]; h++)
            {
                p.households[h] = HouseholdOf(seed, household++);
                p.dwellers += p.households[h];
            }
            p.storeys = StoreysOf(plan, p);
            people += p.dwellers;
        }
        return people;
    }
}

public sealed class CityWork
{
    public const byte Free = 0, Road = 1, Plot = 2, Kept = 3;
    public const float ContourEvery = 4f, ContourStep = 12f, ContourJump = 16f, StreetClearOf = 1f;
    public const int MostRays = 720, MostTrims = 3, TrimPoints = 2;

    public readonly IslandShape shape;
    public readonly CityPlan plan;
    public readonly CityTheme theme;
    public readonly int seed;
    public readonly NameBook names = new();
    readonly Vector2 origin;
    readonly int n;
    readonly byte[] cells;
    readonly float[] heights;
    readonly bool[] lakes, known;
    readonly Dictionary<CityPlot, List<int>> marked = new();
    readonly HashSet<int> rowCells = new();
    public bool wet, afloat, nearestSpur;
    public Vector2 greatAt, headward = Vector2.up;
    public System.Func<Vector2, bool> reach, blocked;
    public System.Func<CityStreet, bool> serves = _ => true;
    public float narrow, shallow;
    public int spare;
    public readonly Dictionary<CityStreet, List<CityPlot>> formed = new();
    public readonly Dictionary<Way, Way> islandWays = new();
    public readonly Dictionary<CityArea, List<Vector2>> meets = new();
    public readonly Dictionary<CityArea, List<Vector2>> rims = new();
    public CityArea harbour;
    public readonly HashSet<CityStreet> joining = new();
    public readonly List<CityStreet> coreLanes = new();

    public CityPlanRules Rules => theme.Rules;

    public CityWork(IslandShape shape, CityPlan plan, int seed)
    {
        this.shape = shape;
        this.plan = plan;
        theme = plan.theme;
        this.seed = seed;
        float reach = plan.radius + CityPlans.Margin;
        origin = plan.centre - new Vector2(reach, reach);
        n = Mathf.CeilToInt(2f * reach / CityPlans.Cell) + 1;
        cells = new byte[n * n];
        heights = new float[n * n];
        lakes = new bool[n * n];
        known = new bool[n * n];
        names.Take(seed);
    }

    public float U(int k) => Seeded.Plan(seed, 1300 + k);

    public string Name(int salt, string word, bool owner = false) => owner ? names.Take(seed, salt) + "'s " + word : names.Take(seed, salt) + " " + word;

    int Index(Vector2 p)
    {
        int i = Mathf.RoundToInt((p.x - origin.x) / CityPlans.Cell), j = Mathf.RoundToInt((p.y - origin.y) / CityPlans.Cell);
        return i < 0 || j < 0 || i >= n || j >= n ? -1 : j * n + i;
    }

    Vector2 At(int c) => origin + new Vector2(c % n, c / n) * CityPlans.Cell;

    public float H(Vector2 p) => H(p, out _);

    public float H(Vector2 p, out bool lake)
    {
        int c = Index(p);
        if (c < 0)
        {
            return shape.Height(p, out _, out lake);
        }
        if (!known[c])
        {
            heights[c] = shape.Height(At(c), out _, out lakes[c]);
            known[c] = true;
        }
        lake = lakes[c];
        return heights[c];
    }

    public bool Land(Vector2 p, float lowest = CityPlans.StreetLowest)
    {
        float h = H(p, out bool lake);
        if (afloat) return h <= -CityPlans.BerthDepth && !lake;
        return wet ? h >= CityPlans.WetLowest || lake : h >= lowest && !lake;
    }

    public byte State(Vector2 p)
    {
        int c = Index(p);
        return c < 0 ? Kept : cells[c];
    }

    public void Mark(Vector2 a, Vector2 b, float half, byte state)
    {
        var lo = Vector2.Min(a, b) - Vector2.one * (half + CityPlans.Cell);
        var hi = Vector2.Max(a, b) + Vector2.one * (half + CityPlans.Cell);
        var ab = b - a;
        float len2 = Mathf.Max(ab.sqrMagnitude, 1e-4f);
        for (float y = lo.y; y <= hi.y; y += CityPlans.Cell)
            for (float x = lo.x; x <= hi.x; x += CityPlans.Cell)
            {
                var p = new Vector2(x, y);
                int c = Index(p);
                if (c < 0) continue;
                var q = At(c);
                float t = Mathf.Clamp01(Vector2.Dot(q - a, ab) / len2);
                if ((a + ab * t - q).magnitude <= half && cells[c] < state + 1) cells[c] = state;
            }
    }

    public void MarkCircle(Vector2 at, float radius, byte state)
    {
        for (float y = -radius; y <= radius; y += CityPlans.Cell)
            for (float x = -radius; x <= radius; x += CityPlans.Cell)
            {
                if (x * x + y * y > radius * radius) continue;
                int c = Index(at + new Vector2(x, y));
                if (c >= 0 && cells[c] == Free) cells[c] = state;
            }
    }

    public void MarkPlot(CityPlot p)
    {
        var mine = new List<int>();
        foreach (var q in p.Points(CityPlans.Cell * 0.5f))
        {
            int c = Index(q);
            if (c < 0 || cells[c] != Free) continue;
            cells[c] = Plot;
            mine.Add(c);
        }
        marked[p] = mine;
        if (p.row) rowCells.UnionWith(mine);
    }

    public bool Fits(CityPlot p)
    {
        float lowest = float.MaxValue, highest = float.MinValue;
        int wetPoints = 0, allPoints = 0;
        int nw = Mathf.Max(1, Mathf.CeilToInt(p.width / CityPlans.Cell)), nd = Mathf.Max(1, Mathf.CeilToInt(p.depth / CityPlans.Cell));
        var row = new float[nw + 1];
        bool slip = p.type.role == BuildingRole.Shipyard && !p.type.floating;
        for (int j = 0; j <= nd; j++)
        {
            float before = float.NaN;
            for (int i = 0; i <= nw; i++)
            {
                var q = p.at + p.Side * (p.width * (i / (float)nw - 0.5f)) + p.front * (p.depth * (j / (float)nd - 0.5f));
                int c = Index(q);
                if (c < 0 || cells[c] != Free && !(p.row && cells[c] == Plot && rowCells.Contains(c))) return false;
                float h = H(q, out bool lake);
                if (afloat)
                {
                    if (h > -CityPlans.BerthDepth || lake) return false;
                    continue;
                }
                if (p.type.water && !lake && h >= -CityPlans.WaterfrontDeep)
                {
                    if (h < CityPlans.PlotLowest) wetPoints++;
                    allPoints++;
                }
                else if (wet ? h < CityPlans.WetLowest && !lake : h < CityPlans.PlotLowest || lake) return false;
                float step = Mathf.Min(p.width / nw, p.depth / nd);
                if (!slip && !float.IsNaN(before) && Mathf.Abs(h - before) > CityPlans.CliffSlope * p.width / nw) return false;
                if (!slip && j > 0 && Mathf.Abs(h - row[i]) > CityPlans.CliffSlope * p.depth / nd) return false;
                before = h;
                row[i] = h;
                lowest = Mathf.Min(lowest, h);
                highest = Mathf.Max(highest, h);
            }
        }
        if (afloat)
        {
            p.floor = CityPlans.Freeboard;
            return true;
        }
        if (wetPoints * 2 > allPoints && !p.type.wades && !slip) return false;
        if (highest - lowest > CityPlans.PlotMostRise + (p.type.water ? CityPlans.WaterfrontDeep : 0f) && !slip) return false;
        float bl = float.MaxValue, bh = float.MinValue;
        foreach (var q in p.Points(CityPlans.Cell, true))
        {
            float h = H(q);
            bl = Mathf.Min(bl, h);
            bh = Mathf.Max(bh, h);
        }
        if (bh - bl > (p.type.water ? CityPlans.WaterfrontRise : CityPlans.BuildingMostRise) && !slip) return false;
        foreach (var q in p.Points(CityPlans.Cell * 2f, true))
            if (shape.GroundAt(q) == IslandGround.Cliff) return false;
        p.floor = bh;
        return true;
    }

    public void Unplace(CityPlot p)
    {
        plan.plots.Remove(p);
        if (!marked.TryGetValue(p, out var mine)) return;
        foreach (int c in mine) cells[c] = Free;
        marked.Remove(p);
    }

    public CityPlot Put(BuildingType type, Vector2 at, Vector2 front, float width, float depth)
    {
        var p = new CityPlot { type = type, at = at, front = front.normalized, width = width, depth = depth };
        if ((reach != null && !reach(at)) || !Fits(p)) return null;
        MarkPlot(p);
        plan.plots.Add(p);
        return p;
    }

    public CityPlot PutBack(CityPlot p)
    {
        if ((reach != null && !reach(p.at)) || !Fits(p)) return null;
        MarkPlot(p);
        plan.plots.Add(p);
        return p;
    }

    public CityPlot PlaceNear(BuildingType type, Vector2 target, Vector2? facing = null, float within = 120f, System.Func<CityPlot, bool> ok = null)
    {
        float w = type.width + CityPlans.NearPad, d = type.depth + CityPlans.NearPad;
        int rings = Mathf.Min(CityPlans.MostPlaceRings, Mathf.CeilToInt(within / 6f));
        for (int r = 0; r <= rings; r++)
        {
            int around = r == 0 ? 1 : Mathf.Max(6, r * 6);
            for (int k = 0; k < around; k++)
            {
                float a = (k + 0.5f * (r % 2)) * Mathf.PI * 2f / around;
                var at = target + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (r * 6f);
                var toward = facing ?? (target - at);
                if (toward.sqrMagnitude < 1e-3f) toward = NearestStreet(at) - at;
                if (toward.sqrMagnitude < 1e-3f) toward = Vector2.up;
                foreach (var f in new[] { toward, new Vector2(-toward.y, toward.x) })
                {
                    var p = new CityPlot { type = type, at = at, front = f.normalized, width = w, depth = d };
                    if ((reach != null && !reach(at)) || !Fits(p) || (ok != null && !ok(p))) continue;
                    MarkPlot(p);
                    plan.plots.Add(p);
                    return p;
                }
            }
        }
        return null;
    }

    public Vector2 NearestStreet(Vector2 at)
    {
        var best = at;
        float most = float.MaxValue;
        foreach (var s in plan.streets)
        {
            s.way.Nearest(at, out _);
            foreach (var p in s.way.points)
            {
                float d = (new Vector2(p.x, p.z) - at).sqrMagnitude;
                if (d < most)
                {
                    most = d;
                    best = new Vector2(p.x, p.z);
                }
            }
        }
        return best;
    }

    public static List<Vector2> Line(Vector2 a, Vector2 b)
    {
        var line = new List<Vector2>();
        int steps = Mathf.Max(1, Mathf.CeilToInt((b - a).magnitude / CityPlans.Densify));
        for (int k = 0; k <= steps; k++) line.Add(Vector2.Lerp(a, b, k / (float)steps));
        return line;
    }

    public bool Inside(Vector2 p, float share = 1f) => (p - plan.centre).magnitude <= plan.radius * share;

    public List<CityStreet> Street(List<Vector2> line, CityStreetKind kind, RoadRank rank, string name = null, System.Func<Vector2, bool> keep = null)
    {
        var made = new List<CityStreet>();
        var piece = new List<Vector2>();
        void Close()
        {
            float len = 0f;
            for (int k = 1; k < piece.Count; k++) len += (piece[k] - piece[k - 1]).magnitude;
            if (piece.Count >= 2 && len >= CityPlans.LeastStreet)
            {
                var trimmed = new List<Vector2>(piece);
                CityStreet s = null;
                for (int tries = 0; tries < MostTrims && s == null && trimmed.Count >= 2; tries++)
                {
                    s = Lay(new List<Vector2>(trimmed), kind, rank, made.Count == 0 ? name : null);
                    if (s != null || trimmed.Count < 2 * TrimPoints + 2) break;
                    trimmed.RemoveRange(trimmed.Count - TrimPoints, TrimPoints);
                    trimmed.RemoveRange(0, TrimPoints);
                }
                if (s != null) made.Add(s);
            }
            piece.Clear();
        }
        float half = Rules.HalfOf(rank) + StreetClearOf;
        for (int k = 0; k < line.Count; k++)
        {
            var p = line[k];
            var d = line[Mathf.Min(line.Count - 1, k + 1)] - line[Mathf.Max(0, k - 1)];
            var n = d.sqrMagnitude > 1e-6f ? new Vector2(-d.y, d.x).normalized * half : Vector2.zero;
            bool ok = (keep == null ? Inside(p) : keep(p)) && Land(p) && State(p) != Plot && State(p + n) != Plot && State(p - n) != Plot && (blocked == null || rank == RoadRank.Major || !blocked(p));
            if (ok) piece.Add(p);
            else Close();
        }
        Close();
        return made;
    }

    public CityStreet Lay(List<Vector2> line, CityStreetKind kind, RoadRank rank, string name)
    {
        var way = WayFinder.Along(shape.Height, line, CityLayouts.WayOf(rank));
        if (afloat)
        {
            for (int k = 0; k < way.points.Count; k++) way.points[k] = new Vector3(way.points[k].x, CityPlans.Freeboard, way.points[k].z);
            way.steps = 0;
        }
        way.halfWidth = Rules.HalfOf(rank);
        way.laid = true;
        way.Seal();
        if (Blocked(way) || blocked != null && rank != RoadRank.Major && way.points.Exists(q => blocked(new Vector2(q.x, q.z)))) return null;
        var s = new CityStreet { name = name, kind = kind, rank = rank, way = way };
        Add(s);
        return s;
    }

    public bool Blocked(Way way)
    {
        var pts = way.points;
        for (int k = 1; k < pts.Count; k++)
        {
            var a = new Vector2(pts[k - 1].x, pts[k - 1].z);
            var b = new Vector2(pts[k].x, pts[k].z);
            var d = b - a;
            if (d.sqrMagnitude < 1e-6f) continue;
            var n = new Vector2(-d.y, d.x).normalized;
            for (float t = 0f; t <= 1f; t += 0.5f)
                for (float o = -way.halfWidth; o <= way.halfWidth + 1e-3f; o += CityPlans.Cell * 0.5f)
                    if (State(Vector2.Lerp(a, b, t) + n * o) == Plot) return true;
        }
        foreach (var e in new[] { pts[0], pts[pts.Count - 1] })
            for (int k = 0; k < 16; k++)
                for (float r = CityPlans.Cell; r <= way.halfWidth + 1e-3f; r += CityPlans.Cell)
                    if (State(new Vector2(e.x, e.z) + new Vector2(Mathf.Cos(k * Mathf.PI / 8f), Mathf.Sin(k * Mathf.PI / 8f)) * r) == Plot) return true;
        return false;
    }

    public CityStreet Bridge(Vector2 a, Vector2 b, float high)
    {
        var way = WayFinder.Span(a, H(a) + high, b, H(b) + high, IslandMaker.BridgeSag);
        way.laid = true;
        var s = new CityStreet { kind = CityStreetKind.Bridge, rank = RoadRank.Lane, way = way };
        plan.streets.Add(s);
        return s;
    }

    public void Add(CityStreet s)
    {
        plan.streets.Add(s);
        var pts = s.way.points;
        if (s.kind == CityStreetKind.Bridge) return;
        float half = s.way.halfWidth + CityPlans.StreetClear;
        for (int k = 1; k < pts.Count; k++) Mark(new Vector2(pts[k - 1].x, pts[k - 1].z), new Vector2(pts[k].x, pts[k].z), half, Road);
    }

    public void Take(CityStreet s)
    {
        plan.streets.Remove(s);
        var pts = s.way.points;
        float half = s.way.halfWidth + CityPlans.StreetClear;
        var lo = new Vector2(float.MaxValue, float.MaxValue);
        var hi = new Vector2(float.MinValue, float.MinValue);
        for (int k = 0; k < pts.Count; k++)
        {
            var q = new Vector2(pts[k].x, pts[k].z);
            lo = Vector2.Min(lo, q);
            hi = Vector2.Max(hi, q);
            if (k > 0) Mark(new Vector2(pts[k - 1].x, pts[k - 1].z), q, half, Free, Road);
        }
        lo -= Vector2.one * (half + CityPlans.Cell + Rules.majorHalf * 2f);
        hi += Vector2.one * (half + CityPlans.Cell + Rules.majorHalf * 2f);
        foreach (var o in plan.streets)
        {
            if (o.kind == CityStreetKind.Bridge) continue;
            var op = o.way.points;
            float oh = o.way.halfWidth + CityPlans.StreetClear;
            for (int k = 1; k < op.Count; k++)
            {
                var a = new Vector2(op[k - 1].x, op[k - 1].z);
                var b = new Vector2(op[k].x, op[k].z);
                if (Mathf.Max(a.x, b.x) < lo.x || Mathf.Min(a.x, b.x) > hi.x || Mathf.Max(a.y, b.y) < lo.y || Mathf.Min(a.y, b.y) > hi.y) continue;
                Mark(a, b, oh, Road);
            }
        }
        MarkCircle(plan.market, plan.marketRadius, Kept);
    }

    public void Mark(Vector2 a, Vector2 b, float half, byte state, byte only)
    {
        var lo = Vector2.Min(a, b) - Vector2.one * (half + CityPlans.Cell);
        var hi = Vector2.Max(a, b) + Vector2.one * (half + CityPlans.Cell);
        var ab = b - a;
        float len2 = Mathf.Max(ab.sqrMagnitude, 1e-4f);
        for (float y = lo.y; y <= hi.y; y += CityPlans.Cell)
            for (float x = lo.x; x <= hi.x; x += CityPlans.Cell)
            {
                int c = Index(new Vector2(x, y));
                if (c < 0 || cells[c] != only) continue;
                var q = At(c);
                float t = Mathf.Clamp01(Vector2.Dot(q - a, ab) / len2);
                if ((a + ab * t - q).magnitude <= half) cells[c] = state;
            }
    }

    public bool Placed(CityPlot p) => marked.ContainsKey(p);

    public int FrontAlong(CityStreet s, int side, System.Func<Vector2, BuildingType> pick, float frontage, float depth, int most, float from = 0f, float to = float.MaxValue)
    {
        if (most <= 0 || s.kind == CityStreetKind.Bridge) return 0;
        var pts = s.way.points;
        var first = pick(new Vector2(pts[0].x, pts[0].z));
        if (first?.forms != null) return HouseForms.FrontAlong(this, s, side, first, depth, most, from, to);
        float half = s.way.halfWidth + CityPlans.StreetClear + CityPlans.PlotGap;
        int placed = 0;
        float walked = 0f, next = from + frontage * 0.5f;
        for (int k = 1; k < pts.Count && placed < most; k++)
        {
            var a = new Vector2(pts[k - 1].x, pts[k - 1].z);
            var b = new Vector2(pts[k].x, pts[k].z);
            float len = (b - a).magnitude;
            if (len < 1e-3f) continue;
            var along = (b - a) / len;
            var normal = new Vector2(-along.y, along.x) * side;
            for (int guard = 0; next <= walked + len && next + frontage * 0.5f <= to && guard < 64 && placed < most; guard++)
            {
                var p = a + along * (next - walked);
                var type = pick(p);
                if (type != null)
                {
                    bool done = false;
                    foreach (float d in new[] { depth, Mathf.Min(depth, Mathf.Max(type.depth + CityPlans.PlotGap, depth * 0.6f)) })
                    {
                        var put = Put(type, p + normal * (half + d * 0.5f), -normal, frontage - CityPlans.PlotGap, d);
                        if (put == null) continue;
                        put.street = s;
                        put.side = side;
                        placed++;
                        done = true;
                        break;
                    }
                    next += done ? frontage : frontage * 0.5f;
                }
                else next += frontage;
            }
            walked += len;
        }
        return placed;
    }

    public int UphillSide(CityStreet s)
    {
        var pts = s.way.points;
        int m = pts.Count / 2;
        var a = new Vector2(pts[Mathf.Max(0, m - 1)].x, pts[Mathf.Max(0, m - 1)].z);
        var b = new Vector2(pts[Mathf.Min(pts.Count - 1, m + 1)].x, pts[Mathf.Min(pts.Count - 1, m + 1)].z);
        var along = (b - a).normalized;
        var normal = new Vector2(-along.y, along.x);
        var mid = new Vector2(pts[m].x, pts[m].z);
        return shape.Natural(mid + normal * 12f) >= shape.Natural(mid - normal * 12f) ? 1 : -1;
    }

    public List<List<Vector2>> Contour(float height, Vector2 pivot, float share = 1f)
    {
        var lines = new List<List<Vector2>>();
        var line = new List<Vector2>();
        var toCentre = plan.centre - pivot;
        float dist = toCentre.magnitude, reach = plan.radius * share;
        float mid = Mathf.Atan2(toCentre.y, toCentre.x), span = dist > reach ? Mathf.Asin(reach / dist) : Mathf.PI;
        float near = Mathf.Max(0f, dist - reach), far = dist + reach;
        int rays = Mathf.Clamp(Mathf.CeilToInt(2f * span * Mathf.Max(dist, reach) / ContourEvery), 8, MostRays);
        Vector2? last = null;
        for (int r = 0; r <= rays; r++)
        {
            float a = mid - span + 2f * span * r / rays;
            var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            Vector2? hit = null;
            if (shape.Natural(pivot + way * near) >= height)
            {
                float lo = near;
                for (float t = near + ContourStep; t <= far + ContourStep; t += ContourStep)
                {
                    if (shape.Natural(pivot + way * t) < height)
                    {
                        float hi = t;
                        for (int k = 0; k < 5; k++)
                        {
                            float m = (lo + hi) * 0.5f;
                            if (shape.Natural(pivot + way * m) < height) hi = m;
                            else lo = m;
                        }
                        hit = pivot + way * ((lo + hi) * 0.5f);
                        break;
                    }
                    lo = t;
                }
            }
            bool inside = hit.HasValue && Inside(hit.Value, share);
            bool ok = inside && (!last.HasValue || (hit.Value - last.Value).magnitude < ContourJump);
            if (!ok && line.Count > 0)
            {
                lines.Add(line);
                line = new List<Vector2>();
            }
            if (inside) line.Add(hit.Value);
            last = inside ? hit : null;
        }
        if (line.Count > 0) lines.Add(line);
        return lines;
    }

    public List<Vector2> Route(List<Vector2> from, System.Func<Vector2, bool> goal, System.Func<Vector2, bool> pass, int most)
    {
        var prev = new Dictionary<int, int>();
        var queue = new Queue<int>();
        foreach (var f in from)
        {
            int c = Index(f);
            if (c < 0 || prev.ContainsKey(c)) continue;
            prev[c] = -1;
            queue.Enqueue(c);
        }
        int found = -1;
        while (queue.Count > 0 && found < 0 && prev.Count < most)
        {
            int c = queue.Dequeue();
            int i = c % n, j = c / n;
            for (int dj = -1; dj <= 1 && found < 0; dj++)
                for (int di = -1; di <= 1 && found < 0; di++)
                {
                    if (di == 0 && dj == 0) continue;
                    int a = i + di, b = j + dj;
                    if (a < 0 || b < 0 || a >= n || b >= n) continue;
                    int m = b * n + a;
                    if (prev.ContainsKey(m)) continue;
                    var p = At(m);
                    if (!pass(p)) continue;
                    prev[m] = c;
                    if (goal(p)) found = m;
                    else queue.Enqueue(m);
                }
        }
        if (found < 0) return null;
        var path = new List<Vector2>();
        for (int c = found; c >= 0; c = prev[c]) path.Add(At(c));
        path.Reverse();
        return path;
    }

    public int FreeLandCells(float share)
    {
        int count = 0;
        for (int c = 0; c < cells.Length; c++)
        {
            if (cells[c] != Free) continue;
            var p = At(c);
            if (!Inside(p, share)) continue;
            if (H(p) >= CityPlans.PlotLowest) count++;
        }
        return count;
    }

    public float LandShare(Vector2 at, float radius)
    {
        int land = 0, all = 0;
        for (float y = -radius; y <= radius; y += 10f)
            for (float x = -radius; x <= radius; x += 10f)
            {
                if (x * x + y * y > radius * radius) continue;
                all++;
                if (shape.Height(at + new Vector2(x, y)) > CityPlans.PlotLowest) land++;
            }
        return all == 0 ? 0f : land / (float)all;
    }
}
