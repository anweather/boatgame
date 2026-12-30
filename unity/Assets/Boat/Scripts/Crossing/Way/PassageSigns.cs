using UnityEngine;

// What sea and sky say at a place and a moment of a passage, and how plainly (0 not at all, 1 so that nobody misses it): the sun and the north star, the steady swell and an island's lee in it, the foam where a stream begins, a cloud that stands still over a wide island, the green a lagoon throws on it, birds going home at dusk, a village's smoke, and the land itself. Home gives the same signs of itself, so each can be learnt with the answer in sight. Worked out from the passage alone, nothing rolled and nothing kept, so everyone aboard sees the same. The page draws these numbers and the scripted sailors read them with their own errors.
public static class PassageSigns
{
    public struct Settings
    {
        public float landWide, landHigh, nightSees, moonSees, cloudSeen, greenSeen, birdsOut, smokeSeen, foamSeen, streamLine, fireSeen;

        public static Settings Usual => new Settings { landWide = 0.0087f, landHigh = 0.0035f, nightSees = 0.25f, moonSees = 0.5f, cloudSeen = 5500f, greenSeen = 4200f, birdsOut = 3500f, smokeSeen = 3600f, foamSeen = 260f, streamLine = 2000f, fireSeen = 2700f };
    }

    public struct Seen
    {
        public float hour, night, overcast, northBank, sun, star, starHeight, swellHeight, lee, crossing, foam, foamAway, stream, land, landAway, cloud, green, birds, smoke;
        public Vector3 sunWay;
        public Vector2 swellToward, flow, wind, isleWay, foamWay;
    }

    public const float EyeHeight = 2.4f, BirdsFrom = 16.8f, BirdsTo = 18.4f, CloudFrom = 9.5f, CloudTo = 21f, CloudEases = 1.6f, CloudInTheDark = 0.45f, GreenTo = 18.8f;

    static float Shows(float away, float seen) => 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.75f * seen, seen, away));

    static float Between(float v, float from, float to, float eases) => Mathf.Clamp01((v - from) / eases) * Mathf.Clamp01((to - v) / eases);

    public static float LandSeen(WayPassage p, float night, Settings by) => LandSeen(p, p.reach, night, by);

    static float LandSeen(WayPassage p, float reach, float night, Settings by)
    {
        float light = Mathf.Lerp(1f, Mathf.Lerp(by.nightSees, by.moonSees, p.moon), night), tall = p.top / by.landHigh;
        return Mathf.Min(Mathf.Min(reach, tall), 2f * p.radius / by.landWide) * light;
    }

    public static Seen At(WayPassage p, Vector2 at, float seconds, Settings by)
    {
        var s = new Seen { hour = p.SkyHour(seconds), overcast = p.Overcast(seconds), northBank = p.NorthBank(seconds) };
        float latitude = NightStars.PoleStands(at.y);
        s.sunWay = Sky.SunDirection(s.hour, latitude);
        s.night = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-0.02f, -0.2f, s.sunWay.y));
        s.sun = s.sunWay.y > 0.01f ? 1f - Mathf.InverseLerp(0.68f, 0.82f, s.overcast) : 0f;
        s.starHeight = latitude;
        s.star = Mathf.InverseLerp(-0.06f, -0.16f, s.sunWay.y) * (1f - Mathf.InverseLerp(0.6f, 0.75f, s.northBank));
        var (toward, height, _) = Swells.Far(p.seed, 9000.0 * p.number + seconds);
        s.swellToward = toward;
        s.lee = SwellBend.Lee(p.isleInSwell, toward, at) * SwellBend.Lee(p.homeInSwell, toward, at);
        float left = SwellBend.Bent(p.isleInSwell, toward, at, 1f), right = SwellBend.Bent(p.isleInSwell, toward, at, -1f);
        s.crossing = Mathf.Sqrt(left * left + right * right);
        s.swellHeight = height * s.lee;
        s.flow = p.currents.Stream(at);
        s.stream = p.currents.StreamShare(at);
        s.wind = p.Wind(at, seconds);
        float across = p.belts.Across(at), off = (across - Mathf.Floor(across) - 0.5f) * p.belts.width, line = Mathf.Abs(off) - by.streamLine;
        s.foamAway = Mathf.Abs(line);
        s.foam = Shows(s.foamAway, by.foamSeen) * Mathf.Lerp(1f, 0.35f, s.night);
        s.foamWay = new Vector2(0f, line * off > 0f ? -1f : 1f);
        var to = p.isle - at;
        s.isleWay = to.sqrMagnitude > 1f ? to.normalized : Vector2.up;
        s.landAway = p.ToShore(at);
        s.land = Shows(s.landAway, LandSeen(p, p.ReachAt(seconds), s.night, by));
        float day = Between(s.hour, CloudFrom, CloudTo, CloudEases), light = 1f - s.night;
        s.cloud = p.cloud ? day * Mathf.Lerp(CloudInTheDark, 1f, light) * Shows(s.landAway, by.cloudSeen) : 0f;
        s.green = p.lagoon ? light * Between(s.hour, 6.2f, GreenTo, 0.7f) * Shows(s.landAway, by.greenSeen) : 0f;
        s.birds = Between(s.hour, BirdsFrom, BirdsTo, 0.3f) * Shows(s.landAway, by.birdsOut);
        s.smoke = p.lived ? light * Shows(s.landAway, by.smokeSeen) : 0f;
        return s;
    }

    public struct Home
    {
        public float land, cloud, birds, fire, away;
        public Vector2 way;
    }

    public static Home OfHome(WayPassage p, Vector2 at, float seconds, Settings by)
    {
        float hour = p.SkyHour(seconds);
        float light = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-0.02f, -0.2f, Sky.SunDirection(hour, NightStars.PoleStands(at.y)).y));
        var to = p.home - at;
        float away = Mathf.Max(0f, to.magnitude - WayPassage.HomeRadius);
        return new Home
        {
            away = away,
            way = to.sqrMagnitude > 1f ? to.normalized : Vector2.up,
            land = Shows(away, p.reach * Mathf.Lerp(by.nightSees, 1f, light)),
            cloud = Between(hour, CloudFrom, CloudTo, CloudEases) * Mathf.Lerp(CloudInTheDark, 1f, light) * Shows(away, by.cloudSeen),
            birds = Between(hour, BirdsFrom, BirdsTo, 0.3f) * Shows(away, by.birdsOut),
            fire = (1f - light) * Shows(away, by.fireSeen),
        };
    }
}
