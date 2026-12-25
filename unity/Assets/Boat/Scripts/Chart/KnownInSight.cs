using UnityEngine;

// Whether land the crew knows is in sight (#1670): an island on its chart that stands out from the sea to an eye at its height, over the world's curve, through the air as it is and by the light there is; at night an island with a settlement the crew has been in shows its lights as well. Off unless started with -no-arrow-at-sea, whose number says what counts as known: 1 any charted island, 2 only one seen from near, landed on or walked.
public sealed class KnownInSight
{
    public const string Flag = "-no-arrow-at-sea";
    public const float AnyCharted = 1f, FromNear = 2f;

    public static readonly float Asked = CommandLine.Strength(CommandLine.Given, Flag, 0f, FromNear);

    public static bool On => Asked > 0f;

    public float standsWide = 0.0087f, standsHigh = 0.0035f;
    public float darkNight = 0.25f, moonNight = 0.5f;
    public float villageLights = 2700f, cityLights = 8000f;
    public float duskFrom = 17.5f, duskTo = 19f, dawnFrom = 5f, dawnTo = 6.5f;
    public Charted knownFrom = Asked >= FromNear ? Charted.Aloft : Charted.Glimpsed;

    public float Darkness(float hour) => Mathf.Max(Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(duskFrom, duskTo, hour)), 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(dawnFrom, dawnTo, hour)));

    public float ByLight(float see, float hour, float moon) => see * Mathf.Lerp(1f, Mathf.Lerp(darkNight, moonNight, Mathf.Clamp01(moon)), Darkness(hour));

    public bool StandsOut(ChartedIsland island, Vector2 eye, float eyeHeight, float see, float curve)
    {
        float d = Off(island, eye);
        if (d > see || island.width / d < standsWide) return false;
        float past = Mathf.Max(0f, d - Mathf.Sqrt(2f * curve * Mathf.Max(eyeHeight, 0.1f)));
        return (island.top - past * past / (2f * curve)) / d > standsHigh;
    }

    static float Off(ChartedIsland island, Vector2 eye) => Mathf.Max(1f, World.Distance(eye, island.Centre) - island.width * 0.5f);

    public ChartedIsland Of(Chart chart, Vector2 eye, float eyeHeight, float clear, float hour, float moon)
    {
        if (chart == null) return null;
        float see = ByLight(clear, hour, moon), curve = chart.settings.curveRadius;
        ChartedIsland nearest = null;
        float least = float.MaxValue;
        foreach (var island in chart.islands.Values)
        {
            if (island.Best < knownFrom) continue;
            float d = Off(island, eye);
            if (d >= least || !StandsOut(island, eye, eyeHeight, see, curve) && !Lit(chart, island, d, clear, hour)) continue;
            least = d;
            nearest = island;
        }
        return nearest;
    }

    bool Lit(Chart chart, ChartedIsland island, float d, float clear, float hour)
    {
        if (d > cityLights || d > clear || Darkness(hour) < 0.5f) return false;
        foreach (var place in chart.visited.Values)
            if (Mathf.Abs(place.x - island.x) < island.half && Mathf.Abs(place.y - island.y) < island.half && d <= (place.city ? cityLights : villageLights)) return true;
        return false;
    }
}
