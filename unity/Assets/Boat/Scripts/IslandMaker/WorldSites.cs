using System.Collections.Generic;
using UnityEngine;

// Which islands may hold a great site, over the whole world (D29, D33). Five great cities stand round the world, one in each fifth of it east to west and turn about north and south of the middle, each on the island nearest its mark, a large island before a medium one up to 30 km nearer, and one always on the back of a sleeping giant (the giant city, the user's wish); the nearest city to home lies within the canoe's reach of it (K29: when none does, the one nearest home moves to the island within 24 km of home nearest where it stood, a large one before a medium one 30 km nearer, never one IslandSizes has made bigger (D63), and one 12 km or more from home, past the raft's reach, before any nearer); then every other island that would be a destination keeps its great site only if no great site stands within 9 km of it (15 km of a city), taken in an order fixed by the seed, so great sites spread evenly. The cities are joined by sea lanes, each city to its two nearest, and traders sail each lane on a timetable from the seed (SeaLane): where a trader is is a sum of the time, once LayWays has laid each lane's way round the islands (SeaWays), the hand-made ones handed in as circles; at the city nearest home one lane's ships come round to lie on home's side of the island, where a crew sailing in meets them, when none lie there already (CallOnHomesSide: an island of 300 ha and more hid them all, D63); until then a lane is only its straight line. Each city is given its theme (C30, CityThemes.Assign: the giant city the giant's, the hulks' where the ground fits, the rest by greatest fit, no theme twice, the city nearest home never a kind that builds no ships, #1657; on the game's own seed the city nearest home, not the giant's or the hulks', is then made the bone city, trading kinds with any city that held bone, C67) and every island its name in the world's syllables.
public enum SiteGrant
{
    Own,
    None,
    Great,
    City,
    Wild,
}

public sealed class WorldSites
{
    public const int Cities = 5, CityClear = 2, GreatClear = 1;
    public const float GreatClearKm = 9f, CityClearKm = 15f, CitiesApartKm = 30f, HomeCityWithinKm = 24f, HomeCityBeyondKm = 12f;
    public const float LargeIsWorth = 30000f;
    public const string GiantBiome = "giant";
    public const float GiantRoomIsWorth = 80f, SeenFromTheCalmLane = 2000f, CallsOffTheCalmLane = 1500f;
    public const int WeatherSalt = 900, GameSeed = 1;
    public static string GameSeedsNearestCity => System.Array.Find(CityThemes.All, t => t.nearestOnGameSeed).id;

    public readonly int worldSeed;
    public readonly Dictionary<Vector2Int, SiteGrant> grants = new();
    public readonly List<Vector2Int> cities = new();
    public readonly List<int> cityKeys = new();
    public readonly Dictionary<int, SiteGrant> byKey = new();
    readonly Dictionary<int, Vector2> centres = new();
    public readonly List<SeaLane> lanes = new();
    public readonly Dictionary<int, CityTheme> themes = new();
    public readonly Dictionary<int, string> names = new();
    public int giantKey = -1, dinosaurKey = -1, passedOver = -1;

    readonly List<PlacedIsland> placed;

    WorldSites(int worldSeed, List<PlacedIsland> placed)
    {
        this.worldSeed = worldSeed;
        this.placed = placed;
    }

    public SiteGrant GrantOf(int i, int j) => grants.TryGetValue(new Vector2Int(i, j), out var g) ? g : SiteGrant.None;

    public static Vector2 Middle(Vector2Int square) => new Vector2(square.x * IslandRecipe.Square, square.y * IslandRecipe.Square);

    public static int Apart(Vector2Int a, Vector2Int b)
    {
        int dx = Mathf.Abs(a.x - b.x) % World.SquaresAround;
        dx = Mathf.Min(dx, World.SquaresAround - dx);
        return Mathf.Max(dx, Mathf.Abs(a.y - b.y));
    }

    public static WorldSites Make(int worldSeed, System.Func<int, int, bool> holdsIsland, float cityWithinKm = HomeCityWithinKm)
    {
        var placed = new List<PlacedIsland>();
        int west = -World.SquaresAround / 2, south = -World.SquaresNorthSouth / 2;
        for (int j = south; j < south + World.SquaresNorthSouth; j++)
            for (int i = west; i < west + World.SquaresAround; i++)
            {
                if ((i == 0 && j == 0) || !holdsIsland(i, j)) continue;
                placed.Add(new PlacedIsland { key = IslandRecipe.Key(i, j) * 16, i = i, j = j, centre = Middle(new Vector2Int(i, j)), sea = Seascape.Scattered, recipe = IslandRecipe.Roll(worldSeed, i, j) });
            }
        return Make(worldSeed, placed, cityWithinKm);
    }

    public static WorldSites Make(int worldSeed, List<PlacedIsland> placed, float cityWithinKm = HomeCityWithinKm)
    {
        var w = Chosen(worldSeed, placed, cityWithinKm);
        var home = World.HomeCentre;
        var order = new List<(PlacedIsland p, float key)>();
        foreach (var p in placed) order.Add((p, Seeded.Unit(worldSeed, p.key, 61)));
        var themed = new List<(int, IslandRecipe, float)>();
        foreach (var p in placed)
            if (w.cityKeys.Contains(p.key)) themed.Add((p.key, p.recipe, World.Distance(p.centre, home)));
        var given = CityThemes.Assign(themed, w.giantKey);
        if (worldSeed == GameSeed) CityThemes.NearestTakes(given, themed, w.giantKey, LandFirst.Nearest(GameSeedsNearestCity));
        foreach (var kv in given) w.themes[kv.Key] = kv.Value;
        var book = new NameBook();
        foreach (var key in w.cityKeys) w.names[key] = book.Take(key);
        var keys = new List<int>();
        foreach (var p in placed)
            if (!w.names.ContainsKey(p.key)) keys.Add(p.key);
        keys.Sort();
        foreach (var key in keys) w.names[key] = book.Take(key);
        order.Sort((a, b) => a.key.CompareTo(b.key));
        var great = new List<(Vector2 at, bool city)>();
        foreach (var c in w.cityKeys) great.Add((w.centres[c], true));
        foreach (var (p, _) in order)
        {
            if (w.byKey.ContainsKey(p.key)) continue;
            if (Quiet(p) || SiteRules.ProfileOf(p.recipe) != IslandProfile.Destination)
            {
                w.Grant(p, SiteGrant.None);
                continue;
            }
            bool clear = true;
            foreach (var g in great)
                if (World.Distance(g.at, p.centre) < (g.city ? CityClearKm : GreatClearKm) * 1000f) clear = false;
            w.Grant(p, clear ? SiteGrant.Great : SiteGrant.None);
            if (clear) great.Add((p.centre, false));
        }
        w.Join();
        CityIslands.Grow(w, placed);
        var wild = DinosaurIsland.Choose(w, placed);
        if (wild != null)
        {
            w.Grant(wild, SiteGrant.Wild);
            w.dinosaurKey = wild.key;
        }
        if (IslandWorld.Current.OldLand)
            foreach (var p in placed)
                if (w.GrantOf(p) is not (SiteGrant.City or SiteGrant.Wild))
                {
                    p.recipe.Granted = w.GrantOf(p);
                    p.recipe.Aged();
                }
        return w;
    }

    static WorldSites Chosen(int worldSeed, List<PlacedIsland> placed, float cityWithinKm)
    {
        CityIslands.AsPlaced(placed);
        var w = new WorldSites(worldSeed, placed);
        foreach (var p in placed) w.centres[p.key] = p.centre;
        var marks = new List<Vector2>();
        for (int k = 0; k < Cities; k++) marks.Add(Mark(worldSeed, k));
        int giantMark = -1;
        float giantKm = float.MaxValue;
        PlacedIsland giant = null;
        foreach (var p in placed)
        {
            if (p.resized || Quiet(p) || p.recipe.biome.id != GiantBiome || SiteRules.SizeOf(p.recipe.EstimatedLand) < SiteSize.Small) continue;
            for (int k = 0; k < marks.Count; k++)
            {
                float km = World.Distance(marks[k], p.centre) - Mathf.Sqrt(p.recipe.EstimatedLand) * GiantRoomIsWorth;
                if (km < giantKm)
                {
                    giantKm = km;
                    giantMark = k;
                    giant = p;
                }
            }
        }
        if (giant != null)
        {
            w.Grant(giant, SiteGrant.City);
            w.giantKey = giant.key;
        }
        for (int k = 0; k < Cities; k++)
        {
            if (k == giantMark) continue;
            PlacedIsland best = null;
            float bestKm = float.MaxValue;
            foreach (var p in placed)
            {
                var size = SiteRules.SizeOf(p.recipe.EstimatedLand);
                if (p.resized || Quiet(p) || size < SiteSize.Medium) continue;
                bool crowded = false;
                foreach (var c in w.cityKeys) crowded |= World.Distance(w.centres[c], p.centre) < CitiesApartKm * 1000f;
                if (crowded) continue;
                float km = World.Distance(marks[k], p.centre) + (size >= SiteSize.Large ? 0f : LargeIsWorth);
                if (km < bestKm)
                {
                    bestKm = km;
                    best = p;
                }
            }
            if (best != null) w.Grant(best, SiteGrant.City);
        }
        w.CityNearHome(placed, World.HomeCentre, giant?.key, cityWithinKm);
        return w;
    }

    public static (List<int> cities, int passedOver) CitiesOf(int worldSeed, List<PlacedIsland> placed)
    {
        var w = Chosen(worldSeed, placed, HomeCityWithinKm);
        return (w.cityKeys, w.passedOver);
    }

    public static List<Vector2> CityCentres(int worldSeed, List<PlacedIsland> placed)
    {
        var w = Chosen(worldSeed, placed, HomeCityWithinKm);
        return w.cityKeys.ConvertAll(w.CentreOf);
    }

    public static Vector2 Mark(int worldSeed, int k)
    {
        float shift = Seeded.Unit(worldSeed, 7, 62);
        float x = World.West + (k + 0.25f + 0.5f * shift) * World.Around / Cities;
        float y = (k % 2 == 0 ? 1f : -1f) * World.NorthSouth * (0.2f + 0.1f * Seeded.Unit(worldSeed, k, 63));
        return new Vector2(x, y);
    }

    void Grant(PlacedIsland p, SiteGrant grant)
    {
        byKey[p.key] = grant;
        if (p.k == 0) grants[new Vector2Int(p.i, p.j)] = grant;
        if (grant != SiteGrant.City) return;
        cityKeys.Add(p.key);
        cities.Add(new Vector2Int(p.i, p.j));
    }

    void CityNearHome(List<PlacedIsland> placed, Vector2 home, int? giantKey, float withinKm)
    {
        float within = withinKm * 1000f, nearest = float.MaxValue, moveKm = float.MaxValue;
        int move = -1;
        for (int c = 0; c < cityKeys.Count; c++)
        {
            float d = World.Distance(centres[cityKeys[c]], home);
            nearest = Mathf.Min(nearest, d);
            if (cityKeys[c] != giantKey && d < moveKm)
            {
                moveKm = d;
                move = c;
            }
        }
        if (move < 0 || nearest <= within) return;
        PlacedIsland best = null, old = null;
        float bestKm = float.MaxValue;
        foreach (var p in placed)
        {
            if (p.key == cityKeys[move]) old = p;
            var size = SiteRules.SizeOf(p.recipe.EstimatedLand);
            float fromHome = World.Distance(p.centre, home);
            if (p.resized || size < SiteSize.Medium || fromHome > within || Quiet(p)) continue;
            bool crowded = false;
            for (int c = 0; c < cityKeys.Count; c++) crowded |= c != move && World.Distance(centres[cityKeys[c]], p.centre) < CitiesApartKm * 1000f;
            if (crowded) continue;
            float km = World.Distance(centres[cityKeys[move]], p.centre) + (size >= SiteSize.Large ? 0f : LargeIsWorth) + (fromHome < HomeCityBeyondKm * 1000f ? 2f * LargeIsWorth : 0f);
            if (km < bestKm)
            {
                bestKm = km;
                best = p;
            }
        }
        if (best == null || old == null) return;
        passedOver = old.key;
        byKey.Remove(old.key);
        if (old.k == 0) grants.Remove(new Vector2Int(old.i, old.j));
        byKey[best.key] = SiteGrant.City;
        if (best.k == 0) grants[new Vector2Int(best.i, best.j)] = SiteGrant.City;
        cityKeys[move] = best.key;
        cities[move] = new Vector2Int(best.i, best.j);
    }

    public SiteGrant GrantOf(PlacedIsland p) => byKey.TryGetValue(p.key, out var g) ? g : SiteGrant.None;

    public static bool Quiet(PlacedIsland p) => EveningDoorPlace.InQuiet(p.centre, (p.asPlaced ?? p.recipe).LandReach);

    public static KeptLand NobodyLivesOn(PlacedIsland p) => Quiet(p) ? new KeptLand() : null;

    public Vector2 CentreOf(int key) => centres[key];

    public CityTheme ThemeOf(int key) => themes.TryGetValue(key, out var t) ? t : null;

    public CityTheme ThemeOf(PlacedIsland p) => GrantOf(p) == SiteGrant.City ? ThemeOf(p.key) : null;

    public static Vector2 WeatherFrom(int worldSeed)
    {
        float a = Seeded.Cell(worldSeed, 0, 0, WeatherSalt) * Mathf.PI * 2f;
        return -new Vector2(Mathf.Cos(a), Mathf.Sin(a));
    }

    public string NameOf(int key) => names.TryGetValue(key, out var n) ? n : CityNames.For(key);

    public CityOrder OrderOf(PlacedIsland p)
    {
        var theme = ThemeOf(p);
        return theme == null ? null : new CityOrder { theme = theme, name = NameOf(p.key), key = p.key, weatherFrom = WeatherFrom(worldSeed) };
    }

    void Join()
    {
        var seen = new HashSet<(int, int)>();
        for (int a = 0; a < cities.Count; a++)
        {
            var near = new List<int>();
            for (int b = 0; b < cities.Count; b++)
                if (b != a) near.Add(b);
            near.Sort((x, y) => World.Distance(centres[cityKeys[a]], centres[cityKeys[x]]).CompareTo(World.Distance(centres[cityKeys[a]], centres[cityKeys[y]])));
            for (int n = 0; n < Mathf.Min(2, near.Count); n++)
            {
                int b = near[n];
                var key = (Mathf.Min(a, b), Mathf.Max(a, b));
                if (!seen.Add(key)) continue;
                float km = World.Distance(centres[cityKeys[a]], centres[cityKeys[b]]) / 1000f;
                lanes.Add(new SeaLane { from = cities[key.Item1], to = cities[key.Item2], fromKey = cityKeys[key.Item1], toKey = cityKeys[key.Item2], a = centres[cityKeys[key.Item1]], b = centres[cityKeys[key.Item2]], km = km });
            }
        }
    }

    public void LayWays(IReadOnlyList<Vector3> handMade)
    {
        var byKeyPlaced = new Dictionary<int, PlacedIsland>();
        foreach (var p in placed) byKeyPlaced[p.key] = p;
        var others = new List<SeaCircle>();
        foreach (var lane in lanes)
        {
            var from = byKeyPlaced[lane.fromKey];
            var to = byKeyPlaced[lane.toKey];
            others.Clear();
            foreach (var p in placed)
                if (p != from && p != to) others.Add(Circle(p));
            foreach (var h in handMade) others.Add(new SeaCircle(new Vector2(h.x, h.y), h.z));
            others.Add(new SeaCircle(EveningDoorPlace.Centre, EveningDoorPlace.Quiet));
            var way = SeaWays.Lay(Circle(from), Circle(to), others);
            lane.fromGoods = from.recipe.biome.goods;
            lane.toGoods = to.recipe.biome.goods;
            Sail(lane, way);
        }
        CallOnHomesSide(byKeyPlaced, handMade);
    }

    void Sail(SeaLane lane, SeaWay way) => lane.Sail(way, Seeded.Unit(worldSeed, lane.from.x * 97 + lane.to.x, 65 + lane.to.y) * SeaLane.LeavesEvery);

    void CallOnHomesSide(Dictionary<int, PlacedIsland> byKeyPlaced, IReadOnlyList<Vector3> handMade)
    {
        var home = World.HomeCentre;
        int port = -1;
        foreach (int c in cityKeys)
            if (port < 0 || World.Distance(centres[c], home) < World.Distance(centres[port], home)) port = c;
        if (port < 0) return;
        var island = Circle(byKeyPlaced[port]);
        var homeward = World.Offset(island.at, home).normalized;
        float round = island.reach + SeaWays.Clear + SeaWays.Touch;
        float Off(SeaLane lane)
        {
            var end = World.Offset(island.at, lane.way.At(lane.fromKey == port ? 0f : lane.way.length, out _));
            return Vector2.SignedAngle(homeward, end);
        }
        var calling = new List<SeaLane>();
        foreach (var lane in lanes)
            if (lane.way != null && (lane.fromKey == port || lane.toKey == port)) calling.Add(lane);
        if (calling.Exists(l => Mathf.Abs(Off(l)) < 90f && round * Mathf.Sin(Mathf.Abs(Off(l)) * Mathf.Deg2Rad) < SeenFromTheCalmLane)) return;
        calling.Sort((x, y) => Mathf.Abs(Off(x)).CompareTo(Mathf.Abs(Off(y))));
        var others = new List<SeaCircle>();
        foreach (var lane in calling)
        {
            int far = lane.fromKey == port ? lane.toKey : lane.fromKey;
            others.Clear();
            foreach (var p in placed)
                if (p.key != far) others.Add(Circle(p));
            foreach (var h in handMade) others.Add(new SeaCircle(new Vector2(h.x, h.y), h.z));
            others.Add(new SeaCircle(EveningDoorPlace.Centre, EveningDoorPlace.Quiet));
            float side = Mathf.Sign(Off(lane)), turned = Mathf.Asin(Mathf.Min(1f, CallsOffTheCalmLane / round));
            foreach (float a in new[] { side * turned, -side * turned })
            {
                var at = new Vector2(homeward.x * Mathf.Cos(a) - homeward.y * Mathf.Sin(a), homeward.x * Mathf.Sin(a) + homeward.y * Mathf.Cos(a)) * round;
                var calls = new SeaCircle(World.Wrap(island.at + at), -SeaWays.Clear);
                var way = lane.fromKey == port ? SeaWays.Lay(calls, Circle(byKeyPlaced[far]), others) : SeaWays.Lay(Circle(byKeyPlaced[far]), calls, others);
                if (way == null || way.clear < SeaWays.Clear) continue;
                Sail(lane, way);
                return;
            }
        }
    }

    static SeaCircle Circle(PlacedIsland p) => new SeaCircle(p.centre, p.recipe.Reach);

    public TraderPlace TraderAt(SeaLane lane, int trader, double time) => lane.At(trader, time);

    public void TradersNear(Vector2 at, float within, double time, List<TraderPlace> into)
    {
        into.Clear();
        foreach (var lane in lanes) lane.Near(at, within, time, into);
    }
}
