using System.Collections.Generic;
using UnityEngine;

// The search for the island the old song leads to (S05, D8): every island told by its recipe first, the ones that fail fewest and lightest rules shaped, settled and walked in turn, till the best is sure.
public sealed class NewHomeSearch
{
    const int Impossible = 1 << 20;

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

    public static float GentleAt(IslandShape shape, Vector2 middle) => NewHomeClearing.GentleAt(shape, middle);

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
        var landing = landings.Find(l => (l.shore - h.landing.shore).sqrMagnitude < NewHomeClearing.Cell * NewHomeClearing.Cell);
        if (landing == null) return false;
        var anchorage = ShipAccess.All(h.shape, landings).Find(a => a.landing == landing.shore && a.row <= NewHomeRules.LongestRow);
        if (anchorage == null && h.anchorage != null) return false;
        var ground = h.ground;
        if (ground.room && (NewHomeClearing.GentleAt(h.shape, ground.fire) < NewHomeRules.GentleShare || !NewHomeClearing.Walked(h.shape, landing.shore, ground.fire))) return false;
        if (ground.roomToGrow && NewHomeClearing.GentleAt(h.shape, ground.grow) < NewHomeRules.GentleShare) return false;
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
        var lattice = new NewHomeClearing.Lattice(shape);
        foreach (var l in landings)
        {
            var anchorage = anchorages.Find(a => a.landing == l.shore && a.row <= NewHomeRules.LongestRow);
            var ground = NewHomeClearing.GroundAbove(lattice, l);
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
