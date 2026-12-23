using UnityEngine;

// A storm's gust front (GLOSSARY: gust front; experiment #1142): its cold wind running out ahead of its rain. A drifting storm's edge of wind stands the pace's gustFront metres ahead of the rain on the side it drifts to and closes to the rain behind; a standing storm's stands so far out all round. Inside the edge the wind rises over RiseMetres to the storm's own strength (WeatherHere.StormWind) and blows out from the storm; under the rain it is as strong as it ever was. A storm still building sends it out too: it spreads from the middle to the edge in RunsOutFor seconds, up in RisesIn at any one place, and reaches the edge as long before the rain begins there as the storm would take to drift the gustFront metres, so a storm that grows overhead warns as one that comes across does. Every storm that blows at a moment is one Blow in the weather's buffer (WeatherCells.Systems.blows), laid by Storms.Gather. It dies away over HomeEdge metres before the home waters (homeKm), where no storm's rain comes either, so no storm had to move for it. With gustFront 0 a storm's wind is its rain's, as before. A pure function of the storm, the place and the clock (D2).
public static class GustFront
{
    public static readonly WeatherSetting Lead = new("gustFront", 600f, 0f, 1500f, "how far ahead of its rain a storm's wind runs out, in metres (0: the wind comes with the rain)", "gust front {0:0} m", 100f);

    public const float RiseMetres = 100f, CarriedAlong = 0.6f, RunsOutFor = 60f, RisesIn = 26f, RainBeginsAt = 0.6f, Moves = 1500f, HomeEdge = 300f;

    public struct Blow
    {
        public Vector2 at, way;
        public float radius, lead, size, moves, gale, ran;
    }

    public static float RunsOutBefore(float size, float lead, float builds) => RainBeginsAt * builds + lead / Storms.Speed(size) + RunsOutFor;

    public static void Lay(WeatherCells.Systems into, Vector2 at, Vector2 drift, float size, float gale, float ran)
    {
        float lead = into.pace[Lead];
        if (lead <= 0f || gale <= 0f || ran <= 0f) return;
        if (into.blows == null || into.blowCount == into.blows.Length) System.Array.Resize(ref into.blows, Mathf.Max(32, 2 * into.blowCount));
        float drifts = drift.magnitude;
        into.blows[into.blowCount++] = new Blow
        {
            at = at, way = drifts > 1f ? drift / drifts : Vector2.zero, moves = S(0f, Moves, drifts),
            radius = Storms.Radius(size), lead = lead, size = size, gale = gale, ran = ran,
        };
    }

    public static float Share(in Blow b, Vector2 p, out Vector2 toward, out float toEdge)
    {
        var off = p - b.at;
        float d = off.magnitude;
        var radial = d > 1f ? off / d : b.way;
        float edge = b.radius + b.lead * Mathf.Lerp(1f, S(-0.2f, 0.5f, Vector2.Dot(radial, b.way)), b.moves);
        toEdge = edge - d;
        toward = radial * S(0f, 0.5f * b.radius, d) + b.way * (CarriedAlong * b.moves);
        if (toEdge <= 0f) return 0f;
        return S(0f, RiseMetres, toEdge) * S(0f, RisesIn, b.ran - RunsOutFor * d / edge) * b.gale;
    }

    public static void Add(Vector2 xz, WeatherCells.Systems s, ref WeatherCells.Local l)
    {
        if (s.blowCount == 0) return;
        float shares = 0f, sizes = 0f, homeKm = s.pace[Storms.HomeKm] * 1000f;
        float reaches = Mathf.Lerp(S(homeKm, homeKm + HomeEdge, World.Distance(xz, s.homeAt)), 1f, s.pace[Storms.HomeShare]);
        if (reaches <= 0f) return;
        var way = Vector2.zero;
        for (int i = 0; i < s.blowCount; i++)
        {
            ref readonly var b = ref s.blows[i];
            float reach = b.radius + b.lead;
            if ((xz - b.at).sqrMagnitude >= reach * reach) continue;
            float share = reaches * Share(b, xz, out var toward, out _);
            if (share <= 0f) continue;
            l.blow = Mathf.Max(l.blow, share);
            shares += share;
            sizes += share * b.size;
            way += toward * share;
        }
        if (shares <= 0f) return;
        l.blowSize = sizes / shares;
        l.blowToward = way.sqrMagnitude > 1e-8f ? way.normalized : Vector2.zero;
    }

    public static Vector2 Turned(Vector2 wind, in WeatherCells.Local h)
    {
        if (h.blow <= 0f || h.blowToward.sqrMagnitude < 0.5f) return wind;
        float speed = wind.magnitude;
        var way = (speed > 1e-4f ? wind / speed : Vector2.zero) * (1f - h.blow) + h.blowToward * h.blow;
        return way.sqrMagnitude > 1e-8f ? way.normalized * Mathf.Max(speed, h.blow) : wind;
    }

    static float S(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }
}
