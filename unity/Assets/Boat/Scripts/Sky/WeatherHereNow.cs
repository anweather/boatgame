using UnityEngine;

// The weather here and now (R09, R04, D22; GLOSSARY: weather here and now): one plain value a frame, what the sky's weather is where the eye is (the wind felt and its gusts, the first breeze and the first trip's gust, the cloud's parts, rain, fog, the storm overhead and the nearest, the light and the air). Sky makes it (Sky.Now: the cloud, rain, the wind, the calm, the fog bank and the storm here each half second in HereNow; the clock, the hour, the first breeze and the gust each frame in Gust; the light, the air and the nearest storm stay the sky's own for now) and says so (Sky.Felt, Sky.Framed); the sea, life and the gust's shader globals read it, and Sky writes into none of them. Of works the whole value out from the weather's own sums (WeatherCells, Storms, WeatherHere, Fog, LandAndSeaBreeze, Air) for the core's tests and the bench's weather lines; GustComing and SquallOf are the sky's own sums.
public struct WeatherHereNow
{
    public const float GustRuns = 14f, GustWide = 70f, FogTold = 1.7308f, FogShapeOfLook = 1.5f, SkyDepthInFog = 3f, SunLowest = 0.05f, NearestReach = 60000f;
    static readonly Color DeckGrey = new(0.45f, 0.48f, 0.52f);

    public struct Asked
    {
        public int seed;
        public Vector2 at;
        public double world, weather;
        public float hour, latitude, drift, hourShift;
        public bool hourByHand;
        public PaceSettings pace;
        public WeatherCells.Local? force;
        public System.Action<Vector2, WeatherCells.Systems> held;
        public Fog.Amounts? heldFog;
        public bool drivesSea;
        public SeaWeather seaBefore;
        public WeatherHere.FirstBreeze firstBreeze;
        public Vector2 gustPlace;
        public SkyLight skyLight;
        public Vector4 flash;
        public float sunThroughCloud;
        public WeatherCells.Systems systems;
    }

    public struct Nearest
    {
        public bool any;
        public Vector2 at;
        public float km, bearing, built, size;
    }

    public struct Squall
    {
        public Vector4 at, way;
    }

    public struct CloudLook
    {
        public float cirrus, veiled, gloom, murk;
    }

    public struct FogHere
    {
        public Fog.Amounts bank;
        public float see, share, look, seen, density, added, depth;
        public Color colour, grey;
    }

    public struct SkyLight
    {
        public Vector3 horizon;
        public Vector4 sunLight, nightGlow;
        public float adapt, exposure, moonLit;
    }

    public struct LightHere
    {
        public Vector3 sunWay, warmth;
        public float night, underCloud, throughCloud, throughFog;
        public SkyLight sky;
    }

    public Vector2 at;
    public double world, weather;
    public float hour;
    public bool hourByHand;
    public int seed;
    public bool forced, drivesSea;
    public Vector2 drift;
    public WeatherCells.Systems systems;

    public WeatherCells.Local sky;
    public CloudLook cloudLook;
    public float rain;

    public Vector2 ownWind, wind;
    public LandAndSeaBreeze.Here breeze;
    public float calm, still;
    public SeaWeather own, sea;

    public WeatherHere.FirstBreeze firstBreeze;
    public float gustComing;
    public bool gustWarning;
    public Squall squall;

    public float stormOverhead;
    public Nearest nearestStorm;

    public FogHere fog;
    public LightHere light;
    public Air air;

    public static WeatherHereNow Of(Asked a)
    {
        var s = a.systems ?? new WeatherCells.Systems();
        var pace = a.pace;
        var n = new WeatherHereNow
        {
            at = a.at,
            world = a.world,
            weather = a.weather,
            hour = a.hour,
            hourByHand = a.hourByHand,
            seed = a.seed,
            forced = a.force != null,
            drivesSea = a.drivesSea,
            systems = s,
            firstBreeze = a.firstBreeze,
        };
        var toward = WeatherCells.Steering(a.seed) * 8f;
        n.drift = new Vector2((float)(toward.x * a.drift * a.weather), (float)(toward.y * a.drift * a.weather));
        if (a.held != null) a.held(a.at, s);
        else WeatherCells.Now(a.seed, a.weather, pace, a.at, s, hourShift: a.hourShift);
        if (a.force != null) s.weatherTime = double.NaN;
        n.sky = a.force ?? WeatherCells.At(a.seed, a.at, n.drift, s);
        var seen = n.sky.Seen;
        n.rain = Mathf.Max(n.sky.Rain, seen.rainSheet);
        n.cloudLook = new CloudLook
        {
            cirrus = a.force != null ? 0.45f : Mathf.Lerp(0.3f, 0.85f, n.sky.cirrus),
            veiled = Veiled(seen),
            gloom = Mathf.Max(Mathf.Max(seen.Dark, seen.overcast * 0.6f), Mathf.Max(seen.rainSheet * 0.9f, seen.stratus * 0.8f)),
            murk = Sky.Murk(seen),
        };

        n.breeze = LandAndSeaBreeze.At(a.seed, a.at, a.hour, pace, n.sky.overcast);
        n.ownWind = WeatherCells.Wind(a.seed, a.at, s, out float still, out float calm);
        n.calm = calm;
        n.still = still;
        n.wind = LandAndSeaBreeze.Blow(n.ownWind, RuiningStorm.Hushes(n.sky.storm, a.at, s.ruin), n.breeze, still);
        if (a.drivesSea)
        {
            n.own = WeatherHere.Felt(a.seaBefore, n.wind, n.sky, still, a.seed, a.weather, pace);
            n.sea = WeatherHere.Breeze(n.own, a.world, a.firstBreeze);
        }
        else
        {
            n.own = a.seaBefore;
            n.sea = a.seaBefore;
            n.sea.seaBelow = 0f;
        }
        n.gustComing = GustComing(a.world, a.firstBreeze.gustStrikes);
        n.gustWarning = !double.IsNaN(a.firstBreeze.gustStrikes) && a.world >= a.firstBreeze.gustStrikes - StartingWind.Warns && a.world < a.firstBreeze.gustStrikes;
        n.squall = SquallOf(a.world, a.firstBreeze, a.gustPlace);

        n.stormOverhead = n.sky.storm;
        n.nearestStorm = NearestStorm(a.at, s);

        n.light = new LightHere
        {
            sunWay = Sky.SunDirection(a.hour, a.latitude),
            underCloud = Mathf.Lerp(1f, 0.3f, seen.Dark) * Mathf.Lerp(1f, 0.7f, seen.overcast) * n.cloudLook.veiled * Mathf.Lerp(1f, 0.4f, n.sky.stratus),
            throughCloud = a.sunThroughCloud,
            sky = a.skyLight,
        };
        n.light.warmth = Sky.SunWarmth(n.light.sunWay.y);
        n.light.night = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-0.04f, -0.2f, n.light.sunWay.y));

        n.fog = FogOf(a, n, pace);
        n.light.throughFog = Mathf.Exp(-n.fog.depth / Mathf.Max(n.light.sunWay.y, SunLowest));
        n.air = Air.Of(Air.Clear, seen.Dark, seen.rainSheet, seen.humidity, n.fog.density, n.fog.look, n.fog.depth, n.cloudLook.murk, n.fog.colour);
        return n;
    }

    public readonly float Shadowed => WeatherHere.Shadowed(ownWind, wind, sky, breeze, RuiningStorm.Hushes(sky.storm, at, systems.ruin), still) * WeatherHere.PastTheFirstBreeze(world, firstBreeze);

    public readonly WeatherCells.Local WeatherAt(Vector2 xz) => forced ? sky : WeatherCells.At(seed, xz, drift, systems);

    static float Veiled(WeatherCells.Local h) => Mathf.Lerp(1f, 0.85f, h.high) * Mathf.Lerp(1f, 0.35f, h.mid) * Mathf.Lerp(1f, 0.5f, h.rainSheet);

    public static float GustComing(double world, double strikes)
    {
        if (double.IsNaN(strikes)) return 0f;
        double t = world - strikes;
        if (t < -StartingWind.Warns) return 0f;
        if (t < 0.0) return (float)((t + StartingWind.Warns) / StartingWind.Warns);
        if (t < StartingWind.Holds) return 1f;
        return Mathf.Clamp01(1f - (float)(t - StartingWind.Holds) / StartingWind.Rises);
    }

    public static Squall SquallOf(double world, WeatherHere.FirstBreeze b, Vector2 place)
    {
        double t = double.IsNaN(b.gustStrikes) ? double.NegativeInfinity : world - b.gustStrikes;
        float shown = double.IsInfinity(t) ? 0f : Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-StartingWind.Warns, -StartingWind.Warns + 2f, (float)t))
            * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(StartingWind.Holds, StartingWind.Holds + 20f, (float)t)));
        var way = b.toward.sqrMagnitude > 0.01f ? b.toward.normalized : Vector2.up;
        return new Squall
        {
            at = shown > 0f ? new Vector4(place.x, place.y, (float)(-t * GustRuns), shown) : Vector4.zero,
            way = new Vector4(way.x, way.y, GustWide, GustRuns * StartingWind.Holds),
        };
    }

    public static Nearest NearestStorm(Vector2 at, WeatherCells.Systems s)
    {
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
        if (best > NearestReach) return default;
        return new Nearest { any = true, at = at + way, km = best / 1000f, bearing = Mathf.Repeat(Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg, 360f), built = built, size = size };
    }

    static FogHere FogOf(Asked a, WeatherHereNow n, PaceSettings pace)
    {
        var f = new FogHere
        {
            bank = a.heldFog ?? (a.force != null || a.held != null || double.IsPositiveInfinity(a.firstBreeze.until) ? default : Fog.At(a.seed, a.at, a.weather, pace, a.systems != null ? a.systems.hourShift : a.hourShift)),
        };
        f.see = Fog.SeeFar(f.bank, pace);
        float thick = Mathf.Clamp(pace[Fog.FogSee], 1f, Fog.Clear);
        f.share = Mathf.Clamp01(Mathf.Log(Fog.Clear / Mathf.Clamp(f.see, thick, Fog.Clear)) / Mathf.Log(Fog.Clear / thick));
        f.look = Mathf.Pow(f.share, FogShapeOfLook);
        f.seen = Fog.DrawnSee(f.look, FogTold / Mathf.Max(Air.Clear, 1e-6f), thick);
        f.density = f.look > 0f ? FogTold / f.seen : 0f;
        f.added = Air.Beyond(f.density, Air.Clear);
        f.depth = SkyDepthInFog * f.look * f.look * f.look;
        var h = new Color(a.skyLight.horizon.x, a.skyLight.horizon.y, a.skyLight.horizon.z).gamma;
        var c = Color.Lerp(new Color(Mathf.Clamp01(h.r), Mathf.Clamp01(h.g), Mathf.Clamp01(h.b)), DeckGrey * h.maxColorComponent, n.cloudLook.gloom) * Sky.FogDimmed(n.cloudLook.gloom, n.cloudLook.murk);
        if (n.cloudLook.murk > 0f && a.flash.x > 0f)
        {
            var lit = c.linear;
            float k = Sky.MurkFlash * n.cloudLook.murk;
            c = new Color(lit.r + a.flash.x * k, lit.g + a.flash.y * k, lit.b + a.flash.z * k, lit.a).gamma;
        }
        f.colour = c;
        f.grey = Air.Grey(c);
        return f;
    }

    public readonly string Line()
    {
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        var h = sky;
        string line = string.Format(inv, "wind {0:0.00} gusts {1:0.00} swell {2:0.0} m; cloud {3:0.00} deck {4:0.00} tops {5:0.00} veils {6:0.00}/{7:0.00} stratus {8:0.00} cirrus {9:0.00} rain {10:0.00} storm overhead {11:0.00}; ",
            sea.windStrength, sea.gusts, sea.swellHeight, h.humidity, h.overcast, h.tops, h.high, h.mid, h.stratus, h.cirrus, rain, stormOverhead);
        line += nearestStorm.any
            ? string.Format(inv, "nearest storm {0:0.0} km at {1:0} deg, built {2:0.00}, size {3:0.00}", nearestStorm.km, nearestStorm.bearing, nearestStorm.built, nearestStorm.size)
            : "no storm within 60 km";
        if (fog.look > 0f) line += string.Format(inv, "; fog {0:0.00}, seen {1:0} m", fog.look, fog.seen);
        return line;
    }
}
