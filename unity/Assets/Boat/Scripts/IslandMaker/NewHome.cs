using System.Collections.Generic;
using UnityEngine;

// The island the old song leads to (S05, D8): out of every island of a world, the one that can take the whole village. Each rule is a number with its reason, in NewHomeRules; an island that fails one costs that rule's weight, each rule weighing more than all those before it, so the rules give way in the order they are written and only when no island passes them all; water and the landing never do. Of the islands that cost the least it is the one nearest home. The islands are looked at best first and only as far as they need to be: the recipe, then the ground, then the sites laid round the village's ground, then who could see it. Plain sums of the seed, the same every time; seconds, so once a world and on a worker.
public enum NewHomeRule
{
    NoHermitSeesIt,
    NoVillageSeesIt,
    NoBigHunter,
    AVoyageAway,
    ClearOfTheLanes,
    RoomToGrow,
    LandEnough,
    WarmEnough,
    NotStrange,
    AnchorageForTheShip,
    RoomForTheVillage,
}

public static class NewHomeRules
{
    public const float NearestKm = 20f, FarthestKm = 60f, LaneClearKm = 10f, StrangenessUnder = 0.4f, WarmFrom = 0.5f;
    public const float VillageRound = 55f, SteepestGround = 0.3f, LowestGround = 2.5f, HighestGround = 30f, GentleShare = 0.7f;
    public const float FireFrom = 60f, FireTo = 220f, GrowApart = 2f * VillageRound, GrowWithin = 3f * VillageRound, SteepestWalk = 0.6f, LongestRow = ShipAccess.LongestRow;
    public const float SeenOver = 2000000f;
    public const float SmallestLand = SiteRules.SmallLand;
    public const BodySize BiggestHunter = BodySize.Small;

    static readonly string[] sourWater = { "salt", "rust", "mangrove", "ashgarden", "cone" };

    public static bool FreshLakes(Biome biome) => System.Array.IndexOf(sourWater, biome.id) < 0;

    public static bool FreshSite(SiteType type) => type.id is "spring" or "waterfall";

    public static int Weight(NewHomeRule rule) => 1 << (int)rule;

    public static string Words(NewHomeRule rule) => rule switch
    {
        NewHomeRule.LandEnough => "a small island, under 8 ha",
        NewHomeRule.RoomToGrow => "no room for as much again",
        NewHomeRule.AVoyageAway => "not 20 to 60 km from home",
        NewHomeRule.ClearOfTheLanes => "within 10 km of a sea lane",
        NewHomeRule.WarmEnough => "too cold for what the village grows",
        NewHomeRule.NoBigHunter => "a hunter bigger than a fox",
        NewHomeRule.NotStrange => "a strange biome",
        NewHomeRule.NoHermitSeesIt => "in sight of a hermit's hut",
        NewHomeRule.NoVillageSeesIt => "in sight of a farm, a village or a city",
        NewHomeRule.AnchorageForTheShip => "no anchorage within a row",
        _ => "no room for the village",
    };
}

public sealed class NewHomeGround
{
    public Vector2 fire, grow;
    public float height, growHeight, share, growShare;
    public bool room, roomToGrow;

    public KeptLand Kept()
    {
        var kept = new KeptLand { radius = NewHomeRules.VillageRound };
        if (room) kept.middles.Add(fire);
        if (room && roomToGrow) kept.middles.Add(grow);
        return kept;
    }
}

public sealed class NewHome
{
    public int worldSeed;
    public PlacedIsland island;
    public IslandShape shape;
    public IslandSites sites;
    public Landing landing;
    public Anchorage anchorage;
    public NewHomeGround ground;
    public string water;
    public float km, waterFrom, laneKm, highest;
    public readonly List<NewHomeRule> gaveWay = new();
    public int looked, shaped, settled, neighbours, passing;

    public Vector2 Centre => island.centre;

    public static NewHome Of(int worldSeed, IList<Vector3> avoid = null)
    {
        var placed = IslandLayout.All(worldSeed, avoid);
        return Of(worldSeed, placed, WorldSites.Make(worldSeed, placed));
    }

    public static NewHome On(IslandShape shape, IslandSites sites, int worldSeed) => new NewHomeSearch(worldSeed, null, null, 0f).On(shape, sites);

    public static NewHome Of(int worldSeed, List<PlacedIsland> placed, WorldSites world, float worldRadius = NewHomeRules.SeenOver) => new NewHomeSearch(worldSeed, placed, world, worldRadius).Best();
}

public sealed class NewHomeSearch
{
    const float Cell = 5f, Around = 340f;
    const int FireStep = 2, Impossible = 1 << 20;

    enum Stage
    {
        Recipe,
        Shaped,
        Settled,
        Seen,
        Walked,
    }

    sealed class Candidate
    {
        public PlacedIsland island;
        public float km, laneKm;
        public int cost;
        public Stage stage;
        public NewHome home;

        public float OutsideTheBand => Mathf.Max(0f, Mathf.Max(NewHomeRules.NearestKm - km, km - NewHomeRules.FarthestKm));
    }

    readonly int worldSeed;
    readonly List<PlacedIsland> placed;
    readonly WorldSites world;
    readonly float worldRadius;
    readonly Dictionary<int, List<(Vector2 at, float eye, bool hermit)>> dwellings = new();
    int shaped, settled;

    public NewHomeSearch(int worldSeed, List<PlacedIsland> placed, WorldSites world, float worldRadius)
    {
        this.worldSeed = worldSeed;
        this.placed = placed;
        this.world = world;
        this.worldRadius = worldRadius;
    }

    public NewHome Best() => Best(1).Count > 0 ? best[0] : null;

    public NewHome On(IslandShape shape, IslandSites sites)
    {
        var c = new Candidate();
        return Landed(c, shape, sites) && c.home.ground.room ? c.home : null;
    }

    readonly List<NewHome> best = new();

    public List<NewHome> Best(int most)
    {
        best.Clear();
        var open = new List<Candidate>();
        foreach (var p in placed)
        {
            if (world.GrantOf(p) == SiteGrant.City) continue;
            var c = new Candidate { island = p, km = World.Distance(p.centre, World.HomeCentre) / 1000f, laneKm = LaneKm(p.centre) };
            Recipe(c);
            open.Add(c);
        }
        while (open.Count > 0 && best.Count < most)
        {
            int at = 0;
            for (int k = 1; k < open.Count; k++)
                if (Before(open[k], open[at])) at = k;
            var next = open[at];
            open.RemoveAt(at);
            if (next.stage == Stage.Walked)
            {
                best.Add(Told(next));
                continue;
            }
            Further(next);
            if (next.cost < Impossible) open.Add(next);
        }
        return best;
    }

    static bool Before(Candidate a, Candidate b)
    {
        if (a.cost != b.cost) return a.cost < b.cost;
        if (a.OutsideTheBand != b.OutsideTheBand) return a.OutsideTheBand < b.OutsideTheBand;
        return a.km != b.km ? a.km < b.km : a.island.key < b.island.key;
    }

    NewHome Told(Candidate c)
    {
        var h = c.home;
        h.looked = placed.Count;
        h.shaped = shaped;
        h.settled = settled;
        h.neighbours = dwellings.Count;
        foreach (NewHomeRule rule in System.Enum.GetValues(typeof(NewHomeRule)))
            if ((c.cost & NewHomeRules.Weight(rule)) != 0) h.gaveWay.Add(rule);
        return h;
    }

    static void Fails(Candidate c, NewHomeRule rule, bool fails)
    {
        if (fails) c.cost |= NewHomeRules.Weight(rule);
    }

    static void Recipe(Candidate c)
    {
        var r = c.island.recipe;
        Fails(c, NewHomeRule.AVoyageAway, c.km < NewHomeRules.NearestKm || c.km > NewHomeRules.FarthestKm);
        Fails(c, NewHomeRule.ClearOfTheLanes, c.laneKm < NewHomeRules.LaneClearKm);
        Fails(c, NewHomeRule.WarmEnough, r.warmth < NewHomeRules.WarmFrom);
        Fails(c, NewHomeRule.NotStrange, r.biome.strangeness >= NewHomeRules.StrangenessUnder);
        Fails(c, NewHomeRule.LandEnough, r.EstimatedLand < NewHomeRules.SmallestLand);
        float village = Mathf.PI * NewHomeRules.VillageRound * NewHomeRules.VillageRound;
        Fails(c, NewHomeRule.RoomForTheVillage, r.EstimatedLand < village);
    }

    void Further(Candidate c)
    {
        if (c.stage == Stage.Recipe) Shaped(c);
        else if (c.stage == Stage.Shaped) Settled(c);
        else if (c.stage == Stage.Settled) OutOfSight(c);
        else Walked(c);
        c.stage++;
    }

    void Shaped(Candidate c)
    {
        shaped++;
        var shape = IslandMaker.Fitted(c.island.recipe, out _);
        if (!Landed(c, shape, null)) c.cost |= Impossible;
        Fails(c, NewHomeRule.NoBigHunter, IslandNature.For(shape.recipe, SiteRules.SizeOf(shape.recipe.EstimatedLand)).animals.Exists(a => a.Hunts && a.body > NewHomeRules.BiggestHunter));
    }

    void Settled(Candidate c)
    {
        settled++;
        var h = c.home;
        for (int again = 0; ; again++)
        {
            h.shape.kept = h.ground.Kept();
            h.sites = SitePlanner.Plan(h.shape, world.GrantOf(c.island));
            IslandMaker.Work(h.shape, h.sites);
            if (Holds(h)) break;
            if (again == 0 && Landed(c, h.shape, h.sites))
            {
                h = c.home;
                continue;
            }
            c.cost |= Impossible;
            return;
        }
        Fails(c, NewHomeRule.LandEnough, h.sites.land < NewHomeRules.SmallestLand);
        h.water = Water(h);
        if (h.water == null) c.cost |= Impossible;
    }

    void Walked(Candidate c)
    {
        var h = c.home;
        IslandMaker.Tread(h.shape, h.sites);
        if (!Holds(h) || (h.water = Water(h)) == null) c.cost |= Impossible;
    }

    static bool Holds(NewHome h)
    {
        var landings = IslandCheck.Landings(h.shape);
        var landing = landings.Find(l => (l.shore - h.landing.shore).sqrMagnitude < Cell * Cell);
        if (landing == null) return false;
        var anchorage = ShipAccess.All(h.shape, landings).Find(a => a.landing == landing.shore && a.row <= NewHomeRules.LongestRow);
        if (anchorage == null && h.anchorage != null) return false;
        var ground = h.ground;
        if (ground.room && (GentleAt(h.shape, ground.fire) < NewHomeRules.GentleShare || !Walked(h.shape, landing.shore, ground.fire))) return false;
        if (ground.roomToGrow && GentleAt(h.shape, ground.grow) < NewHomeRules.GentleShare) return false;
        h.landing = landing;
        h.anchorage = anchorage;
        return true;
    }

    bool Landed(Candidate c, IslandShape shape, IslandSites sites)
    {
        int least = int.MaxValue;
        float row = float.MaxValue;
        NewHome found = null;
        var landings = IslandCheck.Landings(shape);
        var anchorages = ShipAccess.All(shape, landings);
        var lattice = new Lattice(shape);
        foreach (var l in landings)
        {
            var anchorage = anchorages.Find(a => a.landing == l.shore && a.row <= NewHomeRules.LongestRow);
            var ground = GroundAbove(lattice, l);
            int cost = (anchorage == null ? NewHomeRules.Weight(NewHomeRule.AnchorageForTheShip) : 0) + (ground.room ? 0 : NewHomeRules.Weight(NewHomeRule.RoomForTheVillage)) + (ground.roomToGrow ? 0 : NewHomeRules.Weight(NewHomeRule.RoomToGrow));
            float r = anchorage?.row ?? NewHomeRules.LongestRow;
            if (cost > least || (cost == least && r >= row)) continue;
            least = cost;
            row = r;
            found = new NewHome { worldSeed = worldSeed, island = c.island, shape = shape, sites = sites, landing = l, anchorage = anchorage, ground = ground, km = c.km, laneKm = c.laneKm };
        }
        if (found == null) return false;
        c.home = found;
        c.cost |= least;
        return true;
    }

    sealed class Lattice
    {
        public readonly IslandShape shape;
        public readonly int half, across;
        readonly float[] heights;
        readonly sbyte[] gentle;

        public Lattice(IslandShape shape)
        {
            this.shape = shape;
            half = Mathf.CeilToInt(shape.recipe.Reach / Cell);
            across = 2 * half + 1;
            heights = new float[across * across];
            gentle = new sbyte[across * across];
            for (int c = 0; c < heights.Length; c++) heights[c] = float.NaN;
        }

        public Vector2 At(int i, int j) => new Vector2((i - half) * Cell, (j - half) * Cell);

        public float Height(int i, int j)
        {
            int c = j * across + i;
            if (float.IsNaN(heights[c])) heights[c] = shape.Height(At(i, j));
            return heights[c];
        }

        public bool Gentle(int i, int j)
        {
            if (i < 1 || j < 1 || i >= across - 1 || j >= across - 1) return false;
            int c = j * across + i;
            if (gentle[c] != 0) return gentle[c] > 0;
            float h = Height(i, j);
            bool good = Lies(h) && Eases(Height(i + 1, j) - Height(i - 1, j), Height(i, j + 1) - Height(i, j - 1)) && Dry(shape, At(i, j), h);
            gentle[c] = (sbyte)(good ? 1 : -1);
            return good;
        }
    }

    static bool Lies(float h) => h >= NewHomeRules.LowestGround && h <= NewHomeRules.HighestGround;

    static bool Eases(float gx, float gz) => gx * gx + gz * gz <= NewHomeRules.SteepestGround * NewHomeRules.SteepestGround * 4f * Cell * Cell;

    static bool Dry(IslandShape shape, Vector2 p, float h)
    {
        if (shape.LakeOn(p) != null) return false;
        foreach (var r in shape.rivers)
            if (r.InWater(p, h)) return false;
        return true;
    }

    const int RoundCells = (int)(NewHomeRules.VillageRound / Cell);

    static int Wide(int dj) => Mathf.FloorToInt(Mathf.Sqrt(RoundCells * RoundCells - dj * dj));

    public static float GentleAt(IslandShape shape, Vector2 middle)
    {
        int cells = 0, good = 0;
        for (int dj = -RoundCells; dj <= RoundCells; dj++)
            for (int di = -Wide(dj); di <= Wide(dj); di++)
            {
                cells++;
                var p = middle + new Vector2(di, dj) * Cell;
                float h = shape.Height(p);
                if (!Lies(h) || !Dry(shape, p, h)) continue;
                if (Eases(shape.Height(p + new Vector2(Cell, 0f)) - shape.Height(p - new Vector2(Cell, 0f)), shape.Height(p + new Vector2(0f, Cell)) - shape.Height(p - new Vector2(0f, Cell)))) good++;
            }
        return good / (float)cells;
    }

    static NewHomeGround GroundAbove(Lattice lattice, Landing landing)
    {
        int n = 2 * Mathf.RoundToInt(Around / Cell) + 1;
        int left = Mathf.RoundToInt(landing.shore.x / Cell) + lattice.half - n / 2, low = Mathf.RoundToInt(landing.shore.y / Cell) + lattice.half - n / 2;
        var sums = new int[(n + 1) * n];
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++) sums[j * (n + 1) + i + 1] = sums[j * (n + 1) + i] + (lattice.Gentle(left + i, low + j) ? 1 : 0);
        var across = new int[2 * RoundCells + 1];
        int cells = 0;
        for (int dj = -RoundCells; dj <= RoundCells; dj++)
        {
            across[dj + RoundCells] = Wide(dj);
            cells += 2 * Wide(dj) + 1;
        }
        var shares = new float[n * n];
        for (int j = RoundCells; j < n - RoundCells; j += FireStep)
            for (int i = RoundCells; i < n - RoundCells; i += FireStep)
            {
                if (!lattice.Gentle(left + i, low + j)) continue;
                int sum = 0;
                for (int dj = -RoundCells; dj <= RoundCells; dj++)
                {
                    int row = (j + dj) * (n + 1), wide = across[dj + RoundCells];
                    sum += sums[row + i + wide + 1] - sums[row + i - wide];
                }
                shares[j * n + i] = sum / (float)cells;
            }
        var best = new NewHomeGround();
        float bestScore = float.MinValue;
        for (int c = 0; c < shares.Length; c++)
        {
            if (shares[c] <= 0f) continue;
            int i = c % n, j = c / n;
            var fire = lattice.At(left + i, low + j);
            float from = (fire - landing.shore).magnitude;
            if (from < NewHomeRules.FireFrom || from > NewHomeRules.FireTo) continue;
            bool room = shares[c] >= NewHomeRules.GentleShare;
            float score = (room ? 10f : 0f) + shares[c] - from / 1000f;
            if (score + 11f < bestScore) continue;
            var ground = new NewHomeGround { fire = fire, height = lattice.Height(left + i, low + j), share = shares[c], room = room };
            if (room) Grown(shares, n, i, j, ground, (x, y) => lattice.At(left + x, low + y));
            score += ground.roomToGrow ? 10f + ground.growShare : 0f;
            if (score <= bestScore || !Walked(lattice.shape, landing.shore, fire)) continue;
            bestScore = score;
            best = ground;
        }
        if (best.roomToGrow) best.growHeight = lattice.shape.Height(best.grow);
        return best;
    }

    static void Grown(float[] shares, int n, int i, int j, NewHomeGround ground, System.Func<int, int, Vector2> at)
    {
        int reach = Mathf.FloorToInt(NewHomeRules.GrowWithin / Cell);
        reach -= reach % FireStep;
        for (int dj = -reach; dj <= reach; dj += FireStep)
            for (int di = -reach; di <= reach; di += FireStep)
            {
                float apart = Mathf.Sqrt(di * di + dj * dj) * Cell;
                if (apart < NewHomeRules.GrowApart || apart > NewHomeRules.GrowWithin || i + di < 0 || j + dj < 0 || i + di >= n || j + dj >= n) continue;
                float share = shares[(j + dj) * n + i + di];
                if (share < NewHomeRules.GentleShare || share <= ground.growShare) continue;
                ground.roomToGrow = true;
                ground.growShare = share;
                ground.grow = at(i + di, j + dj);
            }
    }

    static bool Walked(IslandShape shape, Vector2 shore, Vector2 fire)
    {
        float run = (fire - shore).magnitude, last = 0f;
        for (float t = Cell; t <= run; t += Cell)
        {
            float h = shape.Height(Vector2.Lerp(shore, fire, t / run));
            if (h <= 0f || Mathf.Abs(h - last) > NewHomeRules.SteepestWalk * Cell) return false;
            last = h;
        }
        return true;
    }

    static string Water(NewHome h)
    {
        float from = float.MaxValue;
        string found = null;
        var fire = h.ground.room ? h.ground.fire : h.landing.shore;
        foreach (var r in h.shape.rivers)
            foreach (var p in r.plan.river)
                if ((p.at - fire).magnitude < from)
                {
                    from = (p.at - fire).magnitude;
                    found = "a stream";
                }
        foreach (var s in h.sites.sites)
            if (NewHomeRules.FreshSite(s.type) && (s.at - fire).magnitude < from)
            {
                from = (s.at - fire).magnitude;
                found = s.type.name;
            }
        var draft = new IslandDraft(h.shape, 97);
        h.highest = draft.Highest;
        if (NewHomeRules.FreshLakes(h.shape.recipe.biome))
            for (int c = 0; c < draft.grounds.Length; c++)
            {
                if (draft.grounds[c] != IslandGround.Lake) continue;
                float d = (draft.At(c % draft.cells, c / draft.cells) - fire).magnitude;
                if (d >= from) continue;
                from = d;
                found = "a lake";
            }
        h.waterFrom = from;
        return found;
    }

    void OutOfSight(Candidate c)
    {
        float top = c.home.highest + c.home.shape.recipe.biome.canopy;
        var centre = c.island.centre;
        if (Views.AcrossTheSea(HomeStands + Views.Eye, top, c.km * 1000f, worldRadius)) SeenBy(c, false);
        var near = new List<(float metres, PlacedIsland island)>();
        foreach (var p in placed)
        {
            float d = World.Distance(p.centre, centre);
            if (p != c.island && Views.AcrossTheSea(p.recipe.peak * HighestOverPeak + Views.Eye, top, d - p.recipe.LandReach, worldRadius)) near.Add((d, p));
        }
        near.Sort((a, b) => a.metres != b.metres ? a.metres.CompareTo(b.metres) : a.island.key.CompareTo(b.island.key));
        foreach (var (_, p) in near)
        {
            if ((c.cost & NewHomeRules.Weight(NewHomeRule.NoVillageSeesIt)) != 0) return;
            foreach (var home in Dwellings(p))
                if (Views.AcrossTheSea(home.eye, top, World.Distance(home.at, centre), worldRadius)) SeenBy(c, home.hermit);
        }
    }

    static void SeenBy(Candidate c, bool hermit)
    {
        Fails(c, NewHomeRule.NoHermitSeesIt, true);
        Fails(c, NewHomeRule.NoVillageSeesIt, !hermit);
    }

    const float HomeStands = 3f, CityStands = 12f, HighestOverPeak = 1.2f;

    List<(Vector2 at, float eye, bool hermit)> Dwellings(PlacedIsland p)
    {
        if (dwellings.TryGetValue(p.key, out var known)) return known;
        var eyes = new List<(Vector2, float, bool)>();
        var grant = world.GrantOf(p);
        if (grant == SiteGrant.City) eyes.Add((p.centre, CityStands + Views.Eye, false));
        else
            foreach (var s in SitePlanner.Plan(IslandMaker.Fitted(p.recipe, out _), grant).sites)
                if (s.type.kind == SiteKind.Settlement) eyes.Add((p.centre + s.at, Mathf.Max(0f, s.height) + Views.Eye, s.type.tier == SiteTier.Minor));
        return dwellings[p.key] = eyes;
    }

    float LaneKm(Vector2 at)
    {
        float nearest = float.MaxValue;
        foreach (var lane in world.lanes)
        {
            var a = World.Near(lane.a, at);
            var ab = World.Offset(lane.a, lane.b);
            float t = ab.sqrMagnitude < 1f ? 0f : Mathf.Clamp01(Vector2.Dot(at - a, ab) / ab.sqrMagnitude);
            nearest = Mathf.Min(nearest, World.Distance(at, a + ab * t));
        }
        return nearest / 1000f;
    }
}
