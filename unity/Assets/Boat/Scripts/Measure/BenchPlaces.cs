using UnityEngine;

// Where a bench view that names a place stands (BenchView.place): the eye, and the way it looks in degrees, worked out from the seed's islands.
public static class BenchPlaces
{
    const float IsleOff = 1000f, IsleBeachIn = 12f, IsleInland = 400f, RidgeFlankShare = 0.55f;
    const float Afoot = 1.7f, Low = 1.6f, OverTheSea = 3f, OverTheDock = 2.5f;

    readonly struct Stand
    {
        public readonly Vector3 at;
        public readonly float yaw, pitch;

        public Stand(Vector3 at, float yaw, float pitch)
        {
            this.at = at;
            this.yaw = yaw;
            this.pitch = pitch;
        }

        public Stand(Vector3 at, Vector2 toward, float pitch) : this(at, Mathf.Atan2(toward.x, toward.y) * Mathf.Rad2Deg, pitch) { }
    }

    public static Vector2 Over(BenchView v, int seed) => new Vector2(v.at.x, v.at.z) + (v.onForest ? IslandPlan.ForestCentreFrom(IslandPlan.Home(seed)) : Vector2.zero);

    public static Vector2 ForestMiddle(int seed) => IslandPlan.Forest(seed).centre;

    public static float ForestGround(Vector2 xz, int seed) => IslandPlan.Forest(seed).Height(xz);

    public static float ForestReach => IslandPlan.ForestHalf;

    public static void Place(string place, int seed, out Vector3 at, out float yaw, out float pitch)
    {
        var stand = Of(place, seed);
        (at, yaw, pitch) = (stand.at, stand.yaw, stand.pitch);
    }

    static Stand Of(string place, int seed) => place switch
    {
        "falls-pool" => Falls(seed, 10f, false),
        "falls-sea" => Falls(seed, 400f, true),
        "shrine" => Shrine(seed),
        "ridge-flank" => RidgeFlank(IslandPlan.Home(seed)),
        "ridge-top" => RidgeTop(IslandPlan.Home(seed)),
        "wreck-beach" => WreckBeach(IslandPlan.Wreck(seed)),
        "village-night" => InTheVillage(IslandPlan.Home(seed)),
        "village-day" => OffTheDock(IslandPlan.Home(seed), 30f, 6f),
        "dock-night" => OffTheDock(IslandPlan.Home(seed), 0f, 2f),
        "reef-under" => UnderTheReef(IslandPlan.Home(seed)),
        "the-storm" => new Stand(CastawayPlaces.StormAt + Vector3.up * OverTheSea, 321f, 4f),
        "surf" => Surf(IslandPlan.Wreck(seed)),
        "flax" => AtTheFlax(seed),
        "valley-off" or "valley-beach" or "valley-inland" or "forest-off" or "forest-beach" or "forest-inland" => OnAnIsle(place, seed),
        _ => Nowhere,
    };

    static Stand Nowhere => new(Vector3.zero, 0f, 0f);

    static Vector3 On(IslandPlan p, Vector2 xz, float above) => new(xz.x, Mathf.Max(0f, p.Height(xz)) + above, xz.y);

    static Stand Falls(int seed, float down, bool atSea)
    {
        var forest = IslandPlan.Forest(seed);
        var t = forest.tall;
        var way = -t.FallsWay;
        var from = t.Pool + way * down;
        var lip = t.Pool - way * TallLand.PoolBack;
        return new Stand(atSea ? new Vector3(from.x, OverTheSea, from.y) : On(forest, from, Afoot), lip - from, atSea ? 3f : 12f);
    }

    static Stand Shrine(int seed)
    {
        var forest = IslandPlan.Forest(seed);
        var t = forest.tall;
        return new Stand(On(forest, t.shrineLedge + t.shrineOutward * 3f, Afoot), -t.shrineOutward, -6f);
    }

    static Vector2 TopOf(IslandPlan home) => home.Grown != null ? home.Grown.HighestAt : home.centre;

    static Stand RidgeFlank(IslandPlan home)
    {
        var top = TopOf(home);
        var from = Vector2.Lerp(home.village, top, RidgeFlankShare);
        return new Stand(On(home, from, Afoot), top - from, 6f);
    }

    static Stand RidgeTop(IslandPlan home)
    {
        var top = TopOf(home);
        return new Stand(On(home, top + (home.village - top).normalized * 6f, Afoot), home.village - top, -8f);
    }

    static Stand WreckBeach(IslandPlan wreck) => new(On(wreck, wreck.village, Low), wreck.villageWay, 2f);

    static Stand InTheVillage(IslandPlan home) => new(On(home, home.village - home.villageWay * 9f, Low), home.villageWay, 4f);

    static Stand OffTheDock(IslandPlan home, float turned, float pitch)
    {
        var from = home.DockHead + home.villageWay * 10f;
        var back = new Stand(new Vector3(from.x, OverTheDock, from.y), -home.villageWay, pitch);
        return new Stand(back.at, back.yaw + turned, pitch);
    }

    static Stand UnderTheReef(IslandPlan home)
    {
        var p = home.UnderTheReef(out var dir);
        return new Stand(new Vector3(p.x, -2f, p.y), new Vector2(-dir.y, dir.x), -12f);
    }

    static Stand Surf(IslandPlan wreck)
    {
        var side = new Vector2(wreck.villageWay.y, -wreck.villageWay.x);
        var from = wreck.dockFrom - side * 6f;
        return new Stand(new Vector3(from.x, 1.2f, from.y), side, -4f);
    }

    static Stand AtTheFlax(int seed)
    {
        var isle = Flax.FirstIsland(seed);
        if (!Flax.Landing(isle, out var stand, out var water)) return Nowhere;
        var to = new Vector2(stand.x - water.x, stand.z - water.z).normalized;
        return new Stand(On(isle, new Vector2(stand.x, stand.z) - to * 3.5f, Low), to, -8f);
    }

    static Stand OnAnIsle(string place, int seed)
    {
        int dash = place.IndexOf('-');
        if (!IsleLanding(place.Substring(0, dash), seed, out var isle, out var shore, out var inward)) return Nowhere;
        return place.Substring(dash + 1) switch
        {
            "off" => new Stand(On(isle, shore - inward * IsleOff, OverTheSea), inward, 3f),
            "beach" => new Stand(On(isle, shore + inward * IsleBeachIn, Low), inward, 2f),
            _ => new Stand(On(isle, shore + inward * IsleInland, Low), inward, 2f),
        };
    }

    public static bool IsleLanding(string isle, int seed, out IslandPlan plan, out Vector2 shore, out Vector2 inward)
    {
        if (isle == "valley")
        {
            plan = IslandPlan.Valley(seed);
            shore = inward = default;
            if (plan == null) return false;
            shore = IslandPlan.ValleyShore(plan);
            inward = -IslandPlan.Compass(IslandPlan.ValleyLanding);
            return true;
        }
        plan = IslandPlan.Forest(seed);
        shore = plan.tall.landing;
        inward = (plan.tall.landing - plan.tall.landingWater).normalized;
        return true;
    }
}
