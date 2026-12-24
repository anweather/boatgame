// The world of a seed as the game lays it (-all-new: the made islands with home, the wreck cay, the forest island, the valley isle, the near isle and the Evening Door handed in), held for the page's questions, and its first saying: every island's place, kind and grant before any is made.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class WorldHeld
{
    public const int Home = 1, Cay = 2, Forest = 3, Valley = 4, Near = 5, Door = 6;

    public static ThinGround ValleyGround, DoorGround;
    static MadeGround nearGround;

    public readonly int seed;
    public readonly PaceSettings pace = PaceSettings.Default, foglessPace = Fogless();
    public readonly List<PlacedIsland> placed;
    public readonly Dictionary<int, PlacedIsland> byKey = new();
    public readonly WorldSites sites;
    public readonly WindBelts belts;
    public readonly SeaCurrents currents;
    public readonly WhaleRoads whales;
    public readonly PlacedSea sea;
    public readonly HashSet<int> rocs = new();

    static PaceSettings Fogless()
    {
        var p = PaceSettings.Default;
        p[Fog.FogDays] = 0f;
        return p;
    }

    public static float LandReach(int key, IslandPlan plan) => key == Door ? EveningDoorPlace.LandReach : plan.Grown != null ? plan.half * 0.85f : Mathf.Min(plan.half, plan.radius * 1.3f);

    public WorldHeld(int seed)
    {
        this.seed = seed;
        var world = new IslandWorld(new IslandOptions(homePlaces: true, cayMade: true, homePlanted: true))
        {
            ValleyGround = ValleyGround,
            EveningDoorGround = DoorGround,
            NearIsleGround = nearGround ??= NearIsleHanded.Ground(),
        };
        IslandWorld.Use(world);
        PlanFacesFilled.Fill();
        HomeLane.FoundBy(new NearestCity());
        var handMade = world.HandMade(seed);
        placed = IslandLayout.All(seed, handMade);
        sites = WorldSites.Make(seed, placed);
        sites.LayWays(handMade);
        foreach (var p in placed) byKey[p.key] = p;
        world.Source = new OutlinedIslands(seed, placed);
        belts = new WindBelts(seed, pace);
        currents = new SeaCurrents(belts, placed.Select(p => (p.centre, p.recipe.radius * Mathf.Sqrt(p.recipe.stretch))));
        whales = new WhaleRoads(seed, pace.DaySeconds);
        sea = new PlacedSea(this);
        foreach (var p in RocIsland.Among(placed, sites.GrantOf, LegendSettings.Default)) rocs.Add(p.key);
    }

    public IEnumerable<(int key, string name, IslandPlan plan)> Handed()
    {
        yield return (Home, "Home", IslandPlan.Home(seed));
        yield return (Cay, "The wreck cay", IslandPlan.Wreck(seed));
        yield return (Forest, "The forest island", IslandPlan.Forest(seed));
        yield return (Near, "The near isle", IslandPlan.NearIsle(seed));
        if (IslandPlan.Valley(seed) is { } valley) yield return (Valley, "The valley isle", valley);
        if (IslandPlan.EveningDoor(seed) is { } door) yield return (Door, "The Evening Door", door);
    }

    public static string Hex(Color c)
    {
        int B(float v) => Mathf.RoundToInt(Mathf.Clamp01(v) * 255f);
        return $"#{B(c.r):x2}{B(c.g):x2}{B(c.b):x2}";
    }

    public string Told()
    {
        var o = new Said().Open();
        o.Of("seed", seed).Of("west", World.West).Of("south", World.South).Of("around", World.Around).Of("northSouth", World.NorthSouth).Of("square", World.Square);
        o.Of("day", pace.DaySeconds).Of("startHour", pace.startHour, 2).At(IslandPlan.Home(seed).DockHead, "dock");
        var seas = new System.Text.StringBuilder();
        for (int j = 0; j < World.SquaresNorthSouth; j++)
            for (int i = 0; i < World.SquaresAround; i++) seas.Append((int)IslandLayout.SeaOf(seed, i - World.SquaresAround / 2, j - World.SquaresNorthSouth / 2));
        o.Of("seas", seas.ToString());
        o.Row("islands");
        foreach (var p in placed) Island(o, p);
        o.End().Row("handed");
        foreach (var (key, name, plan) in Handed())
            o.Open().Of("key", key).Of("name", name).Of("x", plan.centre.x).Of("z", plan.centre.y).Of("reach", plan.half).Of("land", LandReach(key, plan)).Of("high", plan.Grown != null ? GrownHome.Peak : plan.peak).Close();
        o.End().Row("lanes");
        foreach (var l in sites.lanes)
        {
            o.Open().Of("from", sites.NameOf(l.fromKey)).Of("to", sites.NameOf(l.toKey)).Of("traders", l.traders).Of("km", l.way == null ? l.km : l.way.length / 1000f, 1).Of("days", l.way == null ? 0 : GameDay.Of(l.Sailing), 1);
            o.Of("fromGoods", l.fromGoods ?? System.Array.Empty<string>()).Of("toGoods", l.toGoods ?? System.Array.Empty<string>()).Row("way");
            if (l.way != null)
                for (float m = 0f; m <= l.way.length; m += 400f) o.At(l.way.At(m, out _));
            o.End().Close();
        }
        o.End().Row("towns");
        foreach (var t in TownSpots.All) o.Open().Of("key", t.key).Of("x", t.centre.x).Of("z", t.centre.y).Of("reach", t.Half).Of("village", t.key.EndsWith("village")).Close();
        o.End();
        var (empty, off) = EmptiestSea();
        o.Open("emptiest").Of("x", empty.x).Of("z", empty.y).Of("off", off).Close();
        o.Of("raftReach", AskPace.Default.raftReachKm, 1).Of("canoeReach", AskPace.Default.canoeReachKm, 1);
        return o.Close().ToString();
    }

    (Vector2 at, float off) EmptiestSea()
    {
        var shores = placed.Select(p => (p.centre, p.recipe.LandReach)).Concat(Handed().Select(h => (h.plan.centre, LandReach(h.key, h.plan)))).ToArray();
        var best = Vector2.zero;
        float most = 0f;
        for (float z = World.South; z < IceWall.Line; z += 1000f)
            for (float x = World.West; x < World.East; x += 1000f)
            {
                var at = new Vector2(x, z);
                float off = float.MaxValue;
                foreach (var (centre, reach) in shores)
                {
                    off = Mathf.Min(off, World.Distance(at, centre) - reach);
                    if (off <= most) break;
                }
                if (off <= most) continue;
                most = off;
                best = at;
            }
        return (best, most);
    }

    public string Rock(PlacedIsland p) => CliffsKept.RockOf(p.recipe.biome.id);

    void Island(Said o, PlacedIsland p)
    {
        var r = p.recipe;
        var grant = sites.GrantOf(p);
        var settings = LegendSettings.Default;
        o.Open().Of("key", p.key).Of("i", p.i).Of("j", p.j).Of("x", p.centre.x).Of("z", p.centre.y).Of("reach", r.Reach).Of("land", r.radius);
        o.Of("biome", r.biome.id).Of("kind", r.biome.name).Of("name", sites.NameOf(p.key)).Of("scale", r.scale.ToString()).Of("form", r.form.ToString()).Of("peak", r.peak);
        o.Of("ha", r.EstimatedLand / 1e4f, 1).Of("sea", p.sea.ToString()).Of("grant", grant.ToString()).Of("strange", r.strangeness, 2).Of("warm", r.warmth, 2).Of("wet", r.wetness, 2);
        o.Of("oddity", r.biome.oddity).Of("rock", Rock(p)).Of("reef", r.reef.ToString()).Of("low", Hex(r.biome.Look(IslandGround.Low).colour)).Of("sand", Hex(r.biome.beach.colour));
        o.Of("km", World.Distance(p.centre, World.HomeCentre) / 1000f, 1);
        if (sites.ThemeOf(p) is { } theme) o.Of("city", theme.id).Of("cityKind", theme.name).Of("mark", theme.mark);
        if (WorldSites.Quiet(p)) o.Of("quiet", true);
        var legends = new List<string>();
        if (rocs.Contains(p.key)) legends.Add("the giant bird's shadow");
        if (UnicornIsland.Has(p, grant, settings)) legends.Add("the tracks that glow");
        if (p.key == sites.dinosaurKey) legends.Add("the dinosaurs");
        if (r.biome.id == WorldSites.GiantBiome) legends.Add("a sleeping giant");
        if (legends.Count > 0) o.Of("legends", legends);
        o.Close();
    }
}
