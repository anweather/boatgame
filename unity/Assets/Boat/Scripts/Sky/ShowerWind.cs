using UnityEngine;

// The wind round a shower (#1722, -clouds-breathe, off; GLOSSARY: a cloud that breathes): each shower the sky draws (Showers) draws the wind in while its heap grows, leaves a light place before its rain, and with the rain sends cold air out from under it: a gust with a hard edge that runs on ahead of the rain, weaker the farther it has run and still running some minutes after the last drop, and light air behind. So that a crew can see it in time and choose a side, a shower that breathes grows for ten minutes and not two, rains three times as long, and stands twice as far from the next. It is a push laid on the weather's own wind (Laid), so the side the wind blows to gains by it and the side the wind comes from loses. Its strength goes by the shower's width; no gust of it takes the wind past Safest, which no mast minds, for a gust may never do harm; a stronger wind is left as strong as it was. The gust's edge is a storm's (GustFront.Share), so the sea draws the dark line where the wind begins (StormOnTheSea). A shower the sky holds back (Showers.Heaped at its middle) breathes as little as it shows. A pure function of the seed, the clock, the place and the pace (D2).
public static class ShowerWind
{
    public static readonly WeatherSetting Breathes = new("cloudsBreathe", 0f, 0f, 2f, "how hard a shower draws the wind in before its rain and blows it out with it (0: not at all, the wind as before; 1 when no number is given)", "clouds breathe {0:0.##}", 0.5f, bare: 1f);

    public const float LivesLonger = 3f, GrowsLonger = 5f, StandsFarther = 2f;
    public const float Pull = 2.6f, Push = 8f, Small = 0.75f, Safest = 11f, Carried = 0.35f, OneSided = 0.3f;
    public const float RunsAhead = 2600f, RunsIn = 260f, Dies = 0.45f, Lingers = 480f;
    public const float PullReach = 2.6f, PullBehind = 0.45f;
    public const float Light = 0.55f, LightWide = 750f, LightBehind = 0.5f, BehindReach = 2.4f;
    public const float FrontWide = 350f, FrontGusts = 0.3f, LineSeenWithin = 9000f, SeaOver = 5f, BirdsLow = 5f;

    public struct Felt
    {
        public Vector2 push;
        public float light, front;

        public readonly bool Any => light > 0f || push.sqrMagnitude > 0f;
    }

    public static bool On(WeatherCells.Systems s) => s.pace[Breathes] > 0f && s.showerCount > 0;

    public static float Longer(PaceSettings pace) => pace[Breathes] > 0f ? LivesLonger : 1f;

    public static float Grows(PaceSettings pace) => Showers.Grows * (pace[Breathes] > 0f ? GrowsLonger : 1f);

    public static float Farther(PaceSettings pace) => pace[Breathes] > 0f ? StandsFarther : 1f;

    public static float After(PaceSettings pace) => pace[Breathes] > 0f ? Lingers : 0f;

    public static float Beyond(PaceSettings pace) => pace[Breathes] > 0f ? Mathf.Max(PullReach * Showers.MostRadius, RunsAhead) : 0f;

    public static float Size(float radius) => Mathf.Lerp(Small, 1f, Mathf.InverseLerp(Showers.LeastRadius, Showers.MostRadius, radius));

    public static float DrawsIn(float since) => S(-Showers.Grows * GrowsLonger, -0.4f * Showers.Grows * GrowsLonger, since) * S(Showers.Begins, 0f, since);

    public static float BlowsOut(float since, float lasts) => S(0f, Showers.Begins, since) * S(lasts + Lingers, lasts, since);

    public static float Ran(float since) => RunsAhead * (1f - Mathf.Exp(-Mathf.Max(since, 0f) / RunsIn));

    public static float SeaLevel(in Showers.Shower c) => WeatherCells.Strength(Mathf.Min(Safest, SeaOver + Push * Size(c.radius)));

    public static GustFront.Blow Blow(in Showers.Shower c, Vector2 way)
    {
        float lead = Ran(c.since);
        return new GustFront.Blow
        {
            at = c.at, way = way, moves = OneSided, radius = c.radius, lead = lead, ran = c.since,
            gale = BlowsOut(c.since, (float)(c.ends - c.begins)) * Mathf.Lerp(1f, Dies, lead / RunsAhead) * c.shown,
        };
    }

    public static Storms.Disc Cloud(in Showers.Shower c, Vector2 way) => new()
    {
        at = c.at, from = c.at - way, to = c.at + way, shower = true, wide = c.radius, storm = c.rain * Mathf.Min(c.shown, 1f), towers = c.grown * Mathf.Min(c.shown, 1f),
    };

    public static Felt Of(in Showers.Shower c, Vector2 way, Vector2 p)
    {
        var felt = new Felt();
        if (c.shown <= 0f) return felt;
        var off = p - c.at;
        float d = off.magnitude;
        if (d >= PullReach * c.radius + RunsAhead) return felt;
        var radial = d > 1f ? off / d : way;
        float ahead = Vector2.Dot(radial, way), size = Size(c.radius), before = S(-0.4f, 0.5f, ahead);
        float draws = DrawsIn(c.since) * c.shown;
        if (draws > 0f)
            felt.push = radial * (-Pull * size * draws * S(0f, c.radius, d) * S(PullReach * c.radius, c.radius, d) * Mathf.Lerp(PullBehind, 1f, before));
        var blow = Blow(c, way);
        if (blow.gale <= 0f) return felt;
        float share = GustFront.Share(blow, p, out _, out float toEdge);
        felt.push += (radial * S(0f, 0.5f * c.radius, d) + way * (Carried * before)) * (Push * size * share);
        felt.front = share * S(FrontWide, 0f, toEdge);
        float behind = S(0.1f, -0.5f, ahead);
        float light = Light * before * S(-LightWide, -0.35f * LightWide, toEdge) * S(GustFront.RiseMetres, 0f, toEdge);
        light = Mathf.Max(light, LightBehind * behind * S(BehindReach * c.radius, 1.2f * c.radius, d) * S(0.3f * c.radius, c.radius, d));
        felt.light = light * Mathf.Clamp01(blow.gale * 1.5f);
        return felt;
    }

    public static void Settle(int seed, double weather, WeatherCells.Systems s)
    {
        int count = s.showerCount;
        if (s.pace[Breathes] <= 0f || count == 0) return;
        var by = WeatherCells.Steering(seed) * Showers.Drift;
        var drifted = new Vector2((float)(by.x * weather), (float)(by.y * weather));
        s.showerCount = 0;
        for (int k = 0; k < count; k++) s.showers[k].shown = Showers.Heaped(WeatherCells.At(seed, s.showers[k].at, drifted, s)) * s.pace[Breathes];
        s.showerCount = count;
    }

    public static void Add(Vector2 xz, WeatherCells.Systems s, ref WeatherCells.Local l)
    {
        if (!On(s)) return;
        for (int k = 0; k < s.showerCount; k++)
        {
            var felt = Of(s.showers[k], s.ahead, xz);
            l.breath.push += felt.push;
            l.breath.light = Mathf.Max(l.breath.light, felt.light);
            l.breath.front = Mathf.Max(l.breath.front, felt.front);
        }
    }

    public static Vector2 Laid(Vector2 wind, in WeatherCells.Local h)
    {
        if (!h.breath.Any) return wind;
        float storm = Mathf.Clamp01(Mathf.Max(h.blow, h.storm / 0.75f)), own = wind.magnitude;
        var laid = wind * (1f - Mathf.Clamp01(h.breath.light)) + h.breath.push;
        float speed = laid.magnitude, most = Mathf.Max(own, Safest);
        if (speed > most) laid *= most / speed;
        return Vector2.Lerp(laid, wind, storm);
    }

    public static float Held(in WeatherCells.Local h) => Mathf.Clamp01(Mathf.Max(h.breath.light / Light, h.breath.front));

    public static float BirdsAt(float high, float sea, float held) => high <= sea + BirdsLow ? high : Mathf.Lerp(high, sea + BirdsLow, held);

    static float S(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }
}
