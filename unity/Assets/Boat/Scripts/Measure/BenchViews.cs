using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// The frame-rate check's views (BenchRun, tools/measure/bench.mjs): the kept table, those asked for on the command line (an arrival, a sail, a great city, the isles), and the numbers the views of a kind share. Each is set directly and not from the seed's storms, the home waters or the pace (T06).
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
        new() { name = "mouth-wet",     clock = 99288, hour = 10.5f, at = new Vector3(-535.2f, 8f, -359.4f), yaw = 315f, pitch = -5f, named = true, ownSky = true, weather = Fair },
        new() { name = "mouth-dry",     clock = 2400, hour = 10.5f, at = new Vector3(-535.2f, 8f, -359.4f), yaw = 315f, pitch = -5f, named = true, weather = Fair },
        new() { name = "home-noon",     clock = 2400, hour = 12f,   at = new Vector3(851f, 3f, 435f), yaw = 261f, pitch = 2f, named = true, weather = Fair },
        new() { name = "beach-walk",    clock = 2400, hour = 12f,   at = new Vector3(155.8f, 3f, 290.3f), yaw = 358f, pitch = -10f, named = true, weather = Fair },
        new() { name = "beach-down",    clock = 2400, hour = 12f,   at = new Vector3(156.6f, 2.6f, 300.2f), yaw = 60f, pitch = -45f, named = true, weather = Fair },
        new() { name = "gathering-dusk", clock = 2400, hour = 18.3f, at = new Vector3(110f, 5.3f, 318.5f), yaw = 237f, pitch = -4f, named = true, weather = Fair },
        new() { name = "gathering-noon", clock = 2400, hour = 12f,  at = new Vector3(110f, 5.3f, 318.5f), yaw = 237f, pitch = -4f, named = true, weather = Fair },
        new() { name = "cliff-foot",    clock = 2400, hour = 12f,   at = new Vector3(-978f, 4f, -430f), yaw = 0f, pitch = 22f, named = true, weather = Fair },
        new() { name = "cliff-raft",    clock = 2400, hour = 12f,   at = new Vector3(-978f, 3f, -635f), yaw = 0f, pitch = 8f, named = true, weather = Fair },
        new() { name = "door-bay",      clock = 2400, hour = 15.6f, at = new Vector3(41310f, 6f, 240f), yaw = 79f, pitch = 13f, named = true, weather = Fair },
        new() { name = "door-arch",     clock = 2400, hour = 15.6f, at = new Vector3(41655f, 6f, 290f), yaw = 90f, pitch = 30f, named = true, weather = Fair },
        new() { name = "dock-noon",     clock = 2400, hour = 12f,   place = "village-day", named = true, weather = Fair },
        new() { name = "midnight-sea",  clock = 2400, hour = 0f,    at = new Vector3(0f, 4f, 0f), yaw = 150f, pitch = 14f, named = true, weather = Fair },
        new() { name = "gorge-pool",    clock = 2400, hour = 12f,   at = new Vector3(22579.3f, 23.4f, 9697f), yaw = 327f, pitch = 22f, named = true, weather = Fair },
        new() { name = "rik-cliffs",    clock = 2400, hour = 15.5f, at = new Vector3(-10643f, 3f, 18287f), yaw = 307f, pitch = 4f, named = true, weather = Fair },
        new() { name = "great-storm",   clock = 660,  hour = 15.5f, at = new Vector3(-8000f, 4f, 12000f), yaw = 315f, pitch = 16f, named = true, weather = ViewWeather.Under(3f, HighVeil).WithStorm(12f, 315f, 1f) },
        new() { name = "nest-sunset",   clock = 2400, hour = 18.1f, at = new Vector3(0f, 19.3f, 0f), yaw = 265f, pitch = -2f, named = true, weather = Fair },
        new() { name = "under-way",     clock = 2400, hour = 15.5f, aboard = true, underWay = true, ownSky = true, weather = Fair },
    };

    public const float HoleAlong = 1.5f, BesideBy = 5f;
    public const float ValleyFireOff = 40f, ValleyEyeOver = 3f;
    public const float ArriveFrom = 5200f, ArriveTo = 1400f, ArriveSpeed = 60f;

    public const float SailFrom = 15000f, SailTo = 500f, SailEvery = 250f, SailSpeed = 120f, SailClearly = 1.5f, SailPixel = 1f;

    public static float From(BenchView v) => v.sail ? SailFrom : ArriveFrom;

    public static readonly Vector2 ArriveWay = new(0.6f, -0.8f), PassSide = new(0.8f, 0.6f);

    public static Vector3 SailAt(IslandPlan p, float along, float level)
    {
        var at = p.centre + ArriveWay * along + PassSide * (p.half + SailTo);
        return new Vector3(at.x, level + 3f, at.y);
    }

    public static Quaternion Toward(IslandPlan p, Vector3 at) => Quaternion.LookRotation(new Vector3(p.centre.x - at.x, 0f, p.centre.y - at.z)) * Quaternion.Euler(-2f, 0f, 0f);

    public static float To(BenchView v) => v.sail ? SailTo : ArriveTo;

    public static IslandPlan Arriving(string arrive, int seed) => arrive switch
    {
        "wreck" => IslandPlan.Wreck(seed),
        "forest" => IslandPlan.Forest(seed),
        _ when arrive.StartsWith("at:") => NearestTo(At(arrive.Substring(3)), seed) ?? IslandPlan.Home(seed),
        _ => IslandPlan.Home(seed),
    };

    public static float OffShore(BenchView v, IslandPlan p) => v.arrive.StartsWith("at:") ? p.half : 0f;

    public static string Drawn(Sky sky, Sea sea, Vector3 eye) => WeatherDrawn.Said(sky, sea, eye);

    public static List<BenchView> AskedArrivals() => Asked("-bench-arrive", false);

    public static List<BenchView> AskedSails() => Asked("-bench-sail", true);

    public const string IslesFlag = "-bench-isles";
    public static readonly string[] IslePlaces = { "valley-off", "valley-beach", "valley-inland", "forest-off", "forest-beach", "forest-inland" };

    public static List<BenchView> AskedIsles()
    {
        var asked = new List<BenchView>();
        if (!CommandLine.Has(IslesFlag)) return asked;
        foreach (var place in IslePlaces) asked.Add(new BenchView { name = place, clock = 2400, hour = 15.5f, place = place, weather = Fair });
        return asked;
    }

    public const string CityFlag = "-bench-city", CityHoursFlag = "-bench-city-hours";
    public const float CityEyeOver = 3f, CityLooksUp = 1f, CitySettleMost = 120f, CityShownWithin = 2500f;

    public static List<BenchView> AskedCities()
    {
        var asked = new List<BenchView>();
        if (!(SwitchValue.After(CityFlag) is { } offs)) return asked;
        var hours = (SwitchValue.After(CityHoursFlag) ?? "15.5").Split(',');
        var inv = CultureInfo.InvariantCulture;
        foreach (var hour in hours)
            foreach (var km in offs.Split(','))
                asked.Add(CityView($"city-{km}km-h{hour}", float.Parse(km, inv) * 1000f, float.Parse(hour, inv)));
        return asked;
    }

    public static BenchView CityView(string name, float off, float hour) => new() { name = name, clock = 2400, hour = hour, city = off, weather = Fair };

    const float NearIsleOff = 150f, NearIsleOver = 2f;

    public static BenchView? NearIsleView(string name, int seed)
    {
        if (name != "near-isle" && name != "near-isle-ashore") return null;
        var isle = IslandPlan.NearIsle(seed);
        if (isle == null) return null;
        var home = (World.HomeCentre - isle.centre).normalized;
        bool ashore = name == "near-isle-ashore";
        var at = ashore ? isle.centre : isle.centre + home * (isle.half + NearIsleOff);
        var toward = ashore ? home : -home;
        return new BenchView { name = name, clock = 2400, hour = 15.5f, at = new Vector3(at.x, ashore ? Mathf.Max(0f, isle.Height(at)) + NearIsleOver : 3f, at.y), yaw = Mathf.Atan2(toward.x, toward.y) * Mathf.Rad2Deg, named = true, weather = Fair };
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

    static List<BenchView> Asked(string flag, bool sail)
    {
        var asked = new List<BenchView>();
        bool past = sail && CommandLine.Has("-bench-sail-past");
        if (!(SwitchValue.After(flag) is { } all)) return asked;
        foreach (var one in all.Split(';', System.StringSplitOptions.RemoveEmptyEntries))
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
        var inv = CultureInfo.InvariantCulture;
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

    public static Vector3 ArriveAt(IslandPlan p, float from, float level)
    {
        var at = p.centre + ArriveWay * from;
        return new Vector3(at.x, level + 3f, at.y);
    }
}
