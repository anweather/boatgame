using UnityEngine;

// The wind as a low's fronts go by (GLOSSARY: front): how far the wind belts give way to the weather's own wind there (Share: from AheadFromKm before the warm front, all through the stretch between the two fronts, and for KeptBehindKm behind the cold front, whole wherever the low is half as deep as a full one or more), so the wind goes round at each front and stays round; the wind rising evenly over RisesOverKm ahead of the warm front (Rise) in place of a blow at the line; and how gusty the air is behind the cold front (Gusty). All of it is for outside the home waters, whose wind WeatherCells keeps as it was. Distances in km ahead of a front's line, or along it from the low's middle.
public static class FrontWind
{
    public const float AheadFromKm = 9f, AheadFullKm = 6f, KeptBehindKm = 30f, GoneBehindKm = 36f, RisesOverKm = 30f, RisesBy = 0.3f, NoneAt = 0.2f, WholeAt = 0.55f, GustsUp = 0.2f;
    const float Length = WeatherCells.FrontLength * 0.001f;

    public static float Rise(float warm, float aheadKm) =>
        RisesBy * warm * (aheadKm >= 0f ? Mathf.Clamp01(1f - aheadKm / RisesOverKm) : S(-3f, 0f, aheadKm));

    public static float Share(float depth, float warm, float cold, float alongWarm, float aheadWarm, float alongCold, float aheadCold, float fromLow)
    {
        float before = warm * S(AheadFromKm, AheadFullKm, aheadWarm) * S(-3f, -0.5f, aheadWarm);
        float between = depth * S(Length + 10f, Length - 10f, fromLow) * S(0.5f, -0.5f, aheadWarm) * S(-0.5f, 0.5f, aheadCold) * S(-5f, 5f, alongWarm);
        float behind = Mathf.Max(cold * S(6f, 3f, aheadCold), Behind(depth, alongCold, aheadCold)) * S(-GoneBehindKm, -KeptBehindKm, aheadCold);
        return S(NoneAt, WholeAt, Mathf.Max(Mathf.Max(before, between), behind));
    }

    public static float Gusty(float depth, float alongCold, float aheadCold) =>
        S(NoneAt, WholeAt, Behind(depth, alongCold, aheadCold) * S(-GoneBehindKm, -KeptBehindKm, aheadCold));

    static float Behind(float depth, float alongCold, float aheadCold) =>
        depth * S(-10f, 0f, alongCold) * S(Length + 15f, Length - 5f, alongCold) * S(0.5f, -0.5f, aheadCold);

    static float S(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }
}
