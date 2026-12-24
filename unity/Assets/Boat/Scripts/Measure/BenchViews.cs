using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// The frame-rate check's views (FrameMeter's bench, tools/measure/bench.mjs): each a place, a clock, an hour and the weather it is drawn in, set directly and not from the seed's storms, the home waters or the pace (T06).
public struct ViewWeather
{
    public float wind;
    public WeatherCells.Local sky;
    public float stormKm, stormBearing, stormSize;
    public Vector2 windToward;
    public float swellHeight, swellLength;
    public Vector2 swellToward;
    public float glass;
    public float fog;

    public const float NoStorm = -1f;

    public static readonly Vector2 FairWindToward = new(0.8f, 0.6f), FairSwellToward = new(1f, -0.2f);

    public static ViewWeather Fair(float wind, float cloud) => new()
    {
        wind = wind,
        sky = new WeatherCells.Local { humidity = cloud },
        stormKm = NoStorm,
        windToward = FairWindToward,
        swellHeight = 0.6f,
        swellLength = 90f,
        swellToward = FairSwellToward,
    };

    public static ViewWeather Under(float wind, WeatherCells.Local sky)
    {
        var w = Fair(wind, sky.humidity);
        w.sky = sky;
        return w;
    }

    public static ViewWeather StormOverhead => new()
    {
        wind = 5.4f,
        sky = Castaway.StormSky,
        stormKm = 0f,
        stormSize = 1f,
        windToward = new Vector2(-0.6f, -0.8f),
        swellHeight = 6f,
        swellLength = 260f,
        swellToward = new Vector2(-0.6f, -0.8f),
    };

    public readonly ViewWeather WithStorm(float km, float bearing, float size)
    {
        var w = this;
        w.stormKm = km;
        w.stormBearing = bearing;
        w.stormSize = size;
        return w;
    }

    public readonly ViewWeather Glassy()
    {
        var w = this;
        w.wind = 0f;
        w.glass = 1f;
        return w;
    }

    public readonly ViewWeather WithSwell(float height, float length)
    {
        var w = this;
        w.swellHeight = height;
        w.swellLength = length;
        return w;
    }

    public readonly ViewWeather InFog()
    {
        var w = this;
        w.fog = 1f;
        return w;
    }

    public readonly bool Overhead => stormKm == 0f;

    public readonly bool InSight => stormKm > 0f;

    public readonly Vector2 StormFrom(Vector2 eye)
    {
        float b = stormBearing * Mathf.Deg2Rad;
        return eye + new Vector2(Mathf.Sin(b), Mathf.Cos(b)) * (stormKm * 1000f);
    }

    public readonly void Hold(int seed, Vector2 eye, WeatherCells.Systems into)
    {
        WeatherCells.Hold(seed, eye, Overhead ? default : sky, into);
        if (InSight) Storms.Hold(seed, StormFrom(eye), stormSize, into);
    }

    public readonly SeaWeather Sea => new()
    {
        windStrength = wind,
        gusts = Mathf.Clamp01(0.15f + 0.55f * sky.storm + 0.25f * sky.rainSheet),
        windToward = windToward,
        swellHeight = swellHeight,
        swellLength = swellLength,
        swellToward = swellToward,
    };
}

public struct BenchView
{
    public string name;
    public double clock;
    public float hour;
    public Vector3 at;
    public float yaw, pitch;
    public bool aboard, torch, castles, ship, sail, past, ownSky, underWay;
    public int fire, holes;
    public bool valley, valleyWake;
    public float valleyFire;
    public float city;
    public bool beside, onForest, named;
    public string place, arrive, cast;
    public ViewWeather weather;
}

public static class BenchViews
{
    const float FairCloud = 0.4f;
    static readonly WeatherCells.Local Deck = new() { humidity = 0.9f, overcast = 0.6f, stratus = 0.7f };
    static readonly WeatherCells.Local GreyVeil = new() { humidity = 0.94f, overcast = 0.53f, high = 1f, mid = 1f, cirrus = 0.8f, rainSheet = 0.23f };
    static readonly WeatherCells.Local HighVeil = new() { humidity = 0.72f, overcast = 0.26f, high = 1f, mid = 0.14f, cirrus = 1f };
    static readonly WeatherCells.Local FirstVeil = new() { humidity = 0.62f, overcast = 0.27f, high = 0.5f, cirrus = 1f };
    static readonly ViewWeather Fair = ViewWeather.Fair(2f, FairCloud);
    static readonly ViewWeather TheStartsStorm = ViewWeather.Under(2f, GreyVeil).WithStorm(28f, 321f, 0.75f);
    static readonly ViewWeather TheFirstMorning = ViewWeather.Under(2f, FirstVeil).WithStorm(18f, 335f, 0.75f);

    public static readonly BenchView[] All =
    {
        new() { name = "aboard-fair",   clock = 2400, hour = 15.5f, aboard = true, weather = Fair },
        new() { name = "fair-sea",      clock = 2400, hour = 15.5f, at = new Vector3(0f, 4f, 0f), yaw = 150f, pitch = 8f, weather = Fair },
        new() { name = "deck",          clock = 1100, hour = 15.5f, at = new Vector3(0f, 4f, 0f), yaw = 150f, pitch = 12f, weather = ViewWeather.Under(2f, Deck) },
        new() { name = "storm-far",     clock = 660,  hour = 15.5f, at = new Vector3(0f, 4f, 0f), yaw = 321f, pitch = 13f, weather = TheStartsStorm },
        new() { name = "storm-near",    clock = 660,  hour = 15.5f, at = new Vector3(-8000f, 4f, 12000f), yaw = 315f, pitch = 14f, weather = ViewWeather.Under(2f, HighVeil).WithStorm(14f, 315f, 0.75f) },
        new() { name = "swell-sea",     clock = 2400, hour = 15.5f, at = new Vector3(0f, 4f, 0f), yaw = 150f, pitch = 8f, weather = Fair.WithSwell(1.1f, 177f) },
        new() { name = "sunset",        clock = 2400, hour = 18.1f, at = new Vector3(0f, 4f, 0f), yaw = 265f, pitch = 6f, weather = Fair },
        new() { name = "island",        clock = 2400, hour = 15.5f, at = new Vector3(0f, 3f, 0f), yaw = 0f, pitch = 2f, weather = Fair.WithStorm(20f, 20f, 0.5f) },
        new() { name = "island-ashore", clock = 2400, hour = 15.5f, at = new Vector3(0f, 6f, 300f), yaw = 200f, pitch = -6f, weather = Fair },
        new() { name = "hurricane",     clock = 660,  hour = 15.5f, at = new Vector3(0f, 6f, 0f), yaw = 321f, pitch = 4f, weather = ViewWeather.Under(6f, GreyVeil).WithStorm(28f, 321f, 0.75f) },
        new() { name = "looking-down",  clock = 2400, hour = 15.5f, at = new Vector3(0f, 4f, 0f), yaw = 150f, pitch = -35f, weather = ViewWeather.Fair(3f, FairCloud) },
        new() { name = "sea-from-250",  clock = 2400, hour = 15.5f, at = new Vector3(0f, 250f, 0f), yaw = 150f, pitch = -5f, weather = Fair },
        new() { name = "sea-from-500",  clock = 2400, hour = 15.5f, at = new Vector3(0f, 500f, 0f), yaw = 150f, pitch = -30f, weather = Fair },
        new() { name = "wreck-beach",   clock = 60,   hour = 10f,   place = "wreck-beach",   weather = TheFirstMorning },
        new() { name = "village-night", clock = 2400, hour = 21f,   place = "village-night", weather = Fair },
        new() { name = "dock-night",    clock = 2400, hour = 21f,   place = "dock-night",    weather = Fair },
        new() { name = "reef-under",    clock = 2400, hour = 13f,   place = "reef-under",    weather = Fair },
        new() { name = "the-storm",     clock = 660,  hour = 15.5f, place = "the-storm",     weather = ViewWeather.StormOverhead },
        new() { name = "surf",          clock = 60,   hour = 10f,   place = "surf",          weather = TheFirstMorning },
        new() { name = "flax",          clock = 2400, hour = 15.5f, place = "flax",          weather = Fair },
        new() { name = "glass",         clock = 2400, hour = 15.5f, at = new Vector3(0f, 2.5f, 0f), yaw = 150f, pitch = 2f, weather = Fair.Glassy() },
        new() { name = "glass-night",   clock = 2400, hour = 22f,   at = new Vector3(0f, 2.5f, 0f), yaw = 150f, pitch = 2f, weather = Fair.Glassy() },
        new() { name = "torch-night",   clock = 2400, hour = 21f,   place = "village-night", torch = true, weather = Fair },
        new() { name = "fog-sea",       clock = 2400, hour = 15.5f, at = new Vector3(0f, 4f, 0f), yaw = 150f, pitch = 8f, weather = Fair.InFog() },
        new() { name = "fog-island",    clock = 2400, hour = 15.5f, at = new Vector3(0f, 3f, 0f), yaw = 0f, pitch = 2f, weather = Fair.WithStorm(20f, 20f, 0.5f).InFog() },
        new() { name = "fog-night",     clock = 2400, hour = 21f,   place = "village-night", torch = true, weather = Fair.InFog() },
        new() { name = "forest-under",  clock = 2400, hour = 15.5f, at = new Vector3(-3.1f, 8.7f, 206.9f), onForest = true, yaw = 141f, pitch = 8f, weather = Fair },
        new() { name = "cliff-storm",   clock = 660,  hour = 15.5f, at = new Vector3(192.8f, 6f, -415.6f), onForest = true, yaw = 321.5f, pitch = 10f, weather = ViewWeather.StormOverhead },
        new() { name = "forest-sea",    clock = 2400, hour = 15.5f, at = new Vector3(-158.1f, 3f, 645.9f), onForest = true, yaw = 169f, pitch = 6f, weather = Fair },
        new() { name = "falls-pool",    clock = 2400, hour = 15.5f, place = "falls-pool", weather = Fair },
        new() { name = "falls-sea",     clock = 2400, hour = 15.5f, place = "falls-sea",  weather = Fair },
        new() { name = "shrine",        clock = 2400, hour = 10f,   place = "shrine",     weather = Fair },
        new() { name = "ridge-flank",   clock = 2400, hour = 15.5f, place = "ridge-flank", weather = Fair },
        new() { name = "ridge-top",     clock = 2400, hour = 15.5f, place = "ridge-top",   weather = Fair },
        new() { name = "castles",       clock = 60,   hour = 10f,   place = "wreck-beach",   castles = true, weather = TheFirstMorning },
        new() { name = "seam-sea",      clock = 2400, hour = 15.5f, at = new Vector3(World.East, 4f, 0f), yaw = 150f, pitch = 8f, weather = Fair.WithSwell(1.1f, 177f) },
        new() { name = "seam-off",      clock = 2400, hour = 15.5f, at = new Vector3(World.East - World.SeamBand - 5000f, 4f, 0f), yaw = 150f, pitch = 8f, weather = Fair.WithSwell(1.1f, 177f) },
        new() { name = "ship-wheel",    clock = 2400, hour = 15.5f, ship = true, weather = Fair },
        new() { name = "ship-fire",     clock = 2400, hour = 15.5f, ship = true, fire = 500, weather = Fair },
        new() { name = "ship-side",     clock = 2400, hour = 15.5f, ship = true, beside = true, weather = Fair },
        new() { name = "ship-holed",    clock = 2400, hour = 15.5f, ship = true, beside = true, holes = 9, weather = Fair },
        new() { name = "valley-meadow", clock = 2400, hour = 15.5f, valley = true, weather = Fair },
        new() { name = "valley-fire",   clock = 2400, hour = 15.5f, valley = true, valleyFire = 60f, weather = Fair },
        new() { name = "valley-blaze",  clock = 2400, hour = 15.5f, valley = true, valleyFire = 300f, weather = Fair },
        new() { name = "valley-wake",   clock = 2400, hour = 15.5f, valley = true, valleyWake = true, weather = Fair },
        new() { name = "arrive-home",   clock = 2400, hour = 15.5f, arrive = "home",   weather = Fair },
        new() { name = "arrive-wreck",  clock = 2400, hour = 15.5f, arrive = "wreck",  weather = Fair },
        new() { name = "arrive-forest", clock = 2400, hour = 15.5f, arrive = "forest", weather = Fair },
        new() { name = "village-weather", clock = 2400, hour = 15.5f, place = "village-day", ownSky = true, weather = Fair },
        new() { name = "cast-meteor",   clock = 2400, hour = 15.5f, at = new Vector3(0f, 4f, 0f), yaw = 150f, pitch = 8f, cast = "meteor", weather = Fair },
        new() { name = "cast-wave",     clock = 2400, hour = 15.5f, at = new Vector3(0f, 4f, 0f), yaw = 150f, pitch = 8f, cast = "wave", weather = Fair },
        new() { name = "cast-bolt",     clock = 2400, hour = 15.5f, at = new Vector3(0f, 4f, 0f), yaw = 150f, pitch = 8f, cast = "lightning", weather = Fair },
        new() { name = "cast-berg",     clock = 2400, hour = 15.5f, at = new Vector3(0f, 4f, 0f), yaw = 150f, pitch = 8f, cast = "iceberg", weather = Fair },
        new() { name = "ice-wall",      clock = 4200, hour = 15.5f, at = new Vector3(0f, 3f, 55200f), yaw = 0f, pitch = 8f, named = true, weather = Fair },
        new() { name = "ice-close",     clock = 4200, hour = 15.5f, at = new Vector3(0f, 3f, 55880f), yaw = 0f, pitch = 24f, named = true, weather = Fair },
        new() { name = "home-noon",     clock = 2400, hour = 12f,   at = new Vector3(851f, 3f, 435f), yaw = 261f, pitch = 2f, named = true, weather = Fair },
        new() { name = "beach-walk",    clock = 2400, hour = 12f,   at = new Vector3(155.8f, 3f, 290.3f), yaw = 358f, pitch = -10f, named = true, weather = Fair },
        new() { name = "beach-down",    clock = 2400, hour = 12f,   at = new Vector3(156.6f, 2.6f, 300.2f), yaw = 60f, pitch = -45f, named = true, weather = Fair },
        new() { name = "gathering-dusk", clock = 2400, hour = 18.3f, at = new Vector3(110f, 5.3f, 318.5f), yaw = 237f, pitch = -4f, named = true, weather = Fair },
        new() { name = "gathering-noon", clock = 2400, hour = 12f,  at = new Vector3(110f, 5.3f, 318.5f), yaw = 237f, pitch = -4f, named = true, weather = Fair },
        new() { name = "cliff-foot",    clock = 2400, hour = 12f,   at = new Vector3(-978f, 4f, -430f), yaw = 0f, pitch = 22f, named = true, weather = Fair },
        new() { name = "cliff-raft",    clock = 2400, hour = 12f,   at = new Vector3(-978f, 3f, -635f), yaw = 0f, pitch = 8f, named = true, weather = Fair },
        new() { name = "door-bay",      clock = 2400, hour = 15.6f, at = new Vector3(41310f, 6f, 240f), yaw = 79f, pitch = 13f, named = true, weather = Fair },
        new() { name = "door-arch",     clock = 2400, hour = 15.6f, at = new Vector3(41655f, 6f, 290f), yaw = 90f, pitch = 30f, named = true, weather = Fair },
        new() { name = "under-way",     clock = 2400, hour = 15.5f, aboard = true, underWay = true, ownSky = true, weather = Fair },
    };

    public const float HoleAlong = 1.5f, BesideBy = 5f;
    public const float ValleyFireOff = 40f, ValleyEyeOver = 3f;
    public const float ArriveFrom = 5200f, ArriveTo = 1400f, ArriveSpeed = 60f;

    public static float ArriveSeconds => (ArriveFrom - ArriveTo) / ArriveSpeed;

    public const float SailFrom = 15000f, SailTo = 500f, SailEvery = 250f, SailSpeed = 120f, SailClearly = 1.5f, SailPixel = 1f;

    public static float From(BenchView v) => v.sail ? SailFrom : ArriveFrom;

    public static readonly Vector2 ArriveWay = new(0.6f, -0.8f), PassSide = new(0.8f, 0.6f);

    public static Vector3 SailAt(IslandPlan p, float along, float level)
    {
        var at = p.centre + ArriveWay * along + PassSide * (p.half + SailTo);
        return new Vector3(at.x, level + 3f, at.y);
    }

    public static float To(BenchView v) => v.sail ? SailTo : ArriveTo;

    public static IslandPlan Arriving(string arrive, int seed) => arrive switch
    {
        "wreck" => IslandPlan.Wreck(seed),
        "forest" => IslandPlan.Forest(seed),
        _ when arrive.StartsWith("at:") => NearestTo(At(arrive.Substring(3)), seed) ?? IslandPlan.Home(seed),
        _ => IslandPlan.Home(seed),
    };

    public static float OffShore(BenchView v, IslandPlan p) => v.arrive.StartsWith("at:") ? p.half : 0f;

    public static List<BenchView> AskedArrivals(string[] args) => Asked(args, "-bench-arrive", false);

    public static List<BenchView> AskedSails(string[] args) => Asked(args, "-bench-sail", true);

    public const string IslesFlag = "-bench-isles";
    public const float IsleOff = 1000f, IsleBeachIn = 12f, IsleInland = 400f;
    public static readonly string[] IslePlaces = { "valley-off", "valley-beach", "valley-inland", "forest-off", "forest-beach", "forest-inland" };

    public static List<BenchView> AskedIsles(string[] args)
    {
        var asked = new List<BenchView>();
        if (System.Array.IndexOf(args, IslesFlag) < 0) return asked;
        foreach (var place in IslePlaces) asked.Add(new BenchView { name = place, clock = 2400, hour = 15.5f, place = place, weather = Fair });
        return asked;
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

    public const string CityFlag = "-bench-city", CityHoursFlag = "-bench-city-hours";
    public const float CityEyeOver = 3f, CityLooksUp = 1f, CitySettleMost = 120f, CityShownWithin = 2500f;

    public static List<BenchView> AskedCities(string[] args)
    {
        var asked = new List<BenchView>();
        int k = System.Array.IndexOf(args, CityFlag);
        if (k < 0 || k + 1 >= args.Length) return asked;
        int h = System.Array.IndexOf(args, CityHoursFlag);
        var hours = h >= 0 && h + 1 < args.Length ? args[h + 1].Split(',') : new[] { "15.5" };
        var inv = CultureInfo.InvariantCulture;
        foreach (var hour in hours)
            foreach (var km in args[k + 1].Split(','))
                asked.Add(new BenchView { name = $"city-{km}km-h{hour}", clock = 2400, hour = float.Parse(hour, inv), city = float.Parse(km, inv) * 1000f, weather = Fair });
        return asked;
    }

    static int citySeed = int.MinValue;
    static Vector2 cityAt;

    public static Vector2 NearestCityTo(int seed)
    {
        if (citySeed == seed) return cityAt;
        citySeed = seed;
        if (!new NearestCity().Find(seed, World.HomeCentre, out cityAt)) cityAt = World.HomeCentre;
        return cityAt;
    }

    public static Vector3 CityEye(Vector2 city, float away, float level)
    {
        var toHome = World.HomeCentre - city;
        var way = toHome.sqrMagnitude > 1f ? toHome.normalized : Vector2.up;
        var at = city + way * away;
        return new Vector3(at.x, level + CityEyeOver, at.y);
    }

    static List<BenchView> Asked(string[] args, string flag, bool sail)
    {
        var asked = new List<BenchView>();
        bool past = sail && System.Array.IndexOf(args, "-bench-sail-past") >= 0;
        int k = System.Array.IndexOf(args, flag);
        if (k < 0 || k + 1 >= args.Length) return asked;
        foreach (var one in args[k + 1].Split(';', System.StringSplitOptions.RemoveEmptyEntries))
        {
            int a = one.IndexOf('@');
            if (a <= 0) continue;
            asked.Add(new BenchView { name = one.Substring(0, a), clock = 2400, hour = 15.5f, arrive = "at:" + one.Substring(a + 1), sail = sail, past = past, weather = Fair });
        }
        return asked;
    }

    static Vector2 At(string xz)
    {
        var parts = xz.Split(',');
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        return new Vector2(float.Parse(parts[0], inv), float.Parse(parts[1], inv));
    }

    static IslandPlan NearestTo(Vector2 xz, int seed)
    {
        var near = new List<IslandPlan>();
        IslandPlan.Near(seed, xz, 2000f, near);
        IslandPlan best = null;
        foreach (var p in near)
            if (best == null || (p.centre - xz).sqrMagnitude < (best.centre - xz).sqrMagnitude) best = p;
        return best;
    }

    public const float RidgeFlankShare = 0.55f;

    public static Vector3 ArriveAt(IslandPlan p, float from, float level)
    {
        var at = p.centre + ArriveWay * from;
        return new Vector3(at.x, level + 3f, at.y);
    }

    public static Vector2 ForestMiddle(int seed) => IslandPlan.Forest(seed).centre;

    public static float ForestGround(Vector2 xz, int seed) => IslandPlan.Forest(seed).Height(xz);

    public static float ForestReach => IslandPlan.ForestHalf;

    public static Vector2 Over(BenchView v, int seed) => new Vector2(v.at.x, v.at.z) + (v.onForest ? IslandPlan.ForestCentreFrom(IslandPlan.Home(seed)) : Vector2.zero);

    public static void Place(string place, int seed, out Vector3 at, out float yaw, out float pitch)
    {
        var home = IslandPlan.Home(seed);
        var wreck = IslandPlan.Wreck(seed);
        float Yaw(Vector2 d) => Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg;
        Vector3 On(IslandPlan p, Vector2 xz, float above) => new(xz.x, Mathf.Max(0f, p.Height(xz)) + above, xz.y);
        pitch = 2f;
        switch (place)
        {
            case "falls-pool":
            case "falls-sea":
                {
                    var forest = IslandPlan.Forest(seed);
                    var t = forest.tall;
                    var down = -t.FallsWay;
                    var from = t.Pool + down * (place == "falls-pool" ? 10f : 400f);
                    at = place == "falls-pool" ? On(forest, from, 1.7f) : new Vector3(from.x, 3f, from.y);
                    var lip = t.Pool - down * TallLand.PoolBack;
                    yaw = Yaw(lip - from); pitch = place == "falls-pool" ? 12f : 3f; break;
                }
            case "shrine":
                {
                    var forest = IslandPlan.Forest(seed);
                    var t = forest.tall;
                    var from = t.shrineLedge + t.shrineOutward * 3f;
                    at = On(forest, from, 1.7f);
                    yaw = Yaw(-t.shrineOutward); pitch = -6f; break;
                }
            case "ridge-flank":
            case "ridge-top":
                {
                    var top = home.Grown != null ? home.Grown.HighestAt : home.centre;
                    var from = place == "ridge-top" ? top + (home.village - top).normalized * 6f : Vector2.Lerp(home.village, top, RidgeFlankShare);
                    at = On(home, from, 1.7f);
                    yaw = place == "ridge-top" ? Yaw(home.village - top) : Yaw(top - from); pitch = place == "ridge-top" ? -8f : 6f; break;
                }
            case "wreck-beach":
                at = On(wreck, wreck.village, 1.6f); yaw = Yaw(wreck.villageWay); break;
            case "village-night":
                {
                    var from = home.village - home.villageWay * 9f;
                    at = On(home, from, 1.6f); yaw = Yaw(home.villageWay); pitch = 4f; break;
                }
            case "village-day":
                {
                    var from = home.DockHead + home.villageWay * 10f;
                    at = new Vector3(from.x, 2.5f, from.y); yaw = Yaw(-home.villageWay) + 30f; pitch = 6f; break;
                }
            case "dock-night":
                {
                    var from = home.DockHead + home.villageWay * 10f;
                    at = new Vector3(from.x, 2.5f, from.y); yaw = Yaw(-home.villageWay); pitch = 2f; break;
                }
            case "reef-under":
                {
                    var p = home.UnderTheReef(out var dir);
                    at = new Vector3(p.x, -2f, p.y); yaw = Yaw(new Vector2(-dir.y, dir.x)); pitch = -12f; break;
                }
            case "the-storm":
                at = Castaway.StormAt + Vector3.up * 3f; yaw = 321f; pitch = 4f; break;
            case "surf":
                {
                    var side = new Vector2(wreck.villageWay.y, -wreck.villageWay.x);
                    var from = wreck.dockFrom - side * 6f;
                    at = new Vector3(from.x, 1.2f, from.y); yaw = Yaw(side); pitch = -4f; break;
                }
            case "flax":
                {
                    var isle = Flax.FirstIsland(seed);
                    if (!Flax.Landing(isle, out var stand, out var water)) goto default;
                    var to = new Vector2(stand.x - water.x, stand.z - water.z).normalized;
                    at = On(isle, new Vector2(stand.x, stand.z) - to * 3.5f, 1.6f); yaw = Yaw(to); pitch = -8f; break;
                }
            case "valley-off":
            case "valley-beach":
            case "valley-inland":
            case "forest-off":
            case "forest-beach":
            case "forest-inland":
                {
                    int dash = place.IndexOf('-');
                    if (!IsleLanding(place.Substring(0, dash), seed, out var isle, out var shore, out var inward)) goto default;
                    string where = place.Substring(dash + 1);
                    var from = where == "off" ? shore - inward * IsleOff : shore + inward * (where == "beach" ? IsleBeachIn : IsleInland);
                    at = On(isle, from, where == "off" ? 3f : 1.6f); yaw = Yaw(inward); pitch = where == "off" ? 3f : 2f; break;
                }
            default:
                at = Vector3.zero; yaw = pitch = 0f; break;
        }
    }

    public static string Drawn(Sky sky, Sea sea, Vector3 eye)
    {
        var inv = CultureInfo.InvariantCulture;
        string wind = sea != null ? string.Format(inv, "wind {0:0.00} gusts {1:0.00} swell {2:0.0} m", sea.weather.windStrength, sea.weather.gusts, sea.weather.swellHeight) : "no sea";
        if (sky == null) return wind + "; no sky";
        var h = sky.Here;
        string here = string.Format(inv, "cloud {0:0.00} deck {1:0.00} tops {2:0.00} veils {3:0.00}/{4:0.00} stratus {5:0.00} cirrus {6:0.00} rain {7:0.00} storm overhead {8:0.00}",
            h.humidity, h.overcast, h.tops, h.high, h.mid, h.stratus, h.cirrus, Mathf.Max(h.Rain, h.rainSheet), h.storm);
        string fog = sky.FogLook > 0f ? string.Format(inv, "; fog {0:0.00}, seen {1:0} m", sky.FogLook, sky.FogSeen) : "";
        return $"{wind}; {here}; {NearestStorm(sky, new Vector2(eye.x, eye.z))}{fog}";
    }

    static string NearestStorm(Sky sky, Vector2 at)
    {
        var s = sky.Systems;
        float best = float.MaxValue, built = 0f, size = 0f;
        Vector2 way = Vector2.zero;
        for (int i = 0; i < s.cellCount; i++)
        {
            var c = s.cells[i];
            if (!c.fate || c.intensity < 0.3f || (c.at - at).magnitude >= best) continue;
            best = (c.at - at).magnitude; way = c.at - at; built = c.intensity; size = 0.75f;
        }
        for (int i = 0; i < Storms.Count(s); i++)
        {
            var site = s.sites[i];
            if (site.towers < 0.3f || (site.at - at).magnitude >= best) continue;
            best = (site.at - at).magnitude; way = site.at - at; built = site.towers; size = site.size;
        }
        if (best > 60000f) return "no storm within 60 km";
        float bearing = Mathf.Repeat(Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg, 360f);
        return string.Format(CultureInfo.InvariantCulture, "nearest storm {0:0.0} km at {1:0} deg, built {2:0.00}, size {3:0.00}", best / 1000f, bearing, built, size);
    }
}
