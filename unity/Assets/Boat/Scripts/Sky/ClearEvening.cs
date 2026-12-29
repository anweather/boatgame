using UnityEngine;

// The clear evening (#1814, after the user's photographs of 28 December 2026; off, -clear-evening turns it on): a second kind of evening beside the violet afterglow. The sky between the clouds stays blue to near the line, pale and a little green low down, yellow only at the sun's own place, and only the clouds take the colour: rose and peach, soft grey-mauve under them. Which evening is which kind is the weather's word and never chance: dry clear air is blue, damp air, fog, a veil or a front close by is violet, and between them the two are mixed (Of). -clear-evening and a number from 0 to 1 holds the mix whatever the weather. It is drawn as the fourth number of _Afterglow by a compiled form of its own (Keyword), so off costs nothing (ClearEvening.hlsl).
public static class ClearEvening
{
    public const string Flag = "-clear-evening", Keyword = "SKY_CLEAR_EVENING";

    public const float DampFrom = 0.42f, DampWhole = 0.6f, FrontFrom = 0.8f, FrontWhole = 1f, VeilFrom = 0.15f, VeilWhole = 0.5f, FogWhole = 0.3f, WholeBelow = -0.6f, ByTheWeather = -1f;

    public static readonly bool On = System.Array.IndexOf(CommandLine.Given, Flag) >= 0;

    public static readonly float Held = HeldAt(CommandLine.Given);

    public static float HeldAt(string[] args) => CommandLine.Strength(args, Flag, ByTheWeather, 1f, ByTheWeather);

    static float Eased(float from, float to, float x)
    {
        float t = Mathf.Clamp01((x - from) / (to - from));
        return t * t * (3f - 2f * t);
    }

    public static float Of(WeatherCells.Local here, float fog)
    {
        float damp = Eased(DampFrom, DampWhole, here.humidity), front = Eased(FrontFrom, FrontWhole, here.cirrus);
        float veil = Eased(VeilFrom, VeilWhole, Mathf.Max(Mathf.Max(here.high, here.mid), Mathf.Max(here.overcast, Mathf.Max(here.stratus, here.rainSheet))));
        return (1f - damp) * (1f - front) * (1f - veil) * (1f - Eased(0f, FogWhole, fog));
    }

    public static float Shown(WeatherCells.Local here, float fog, bool on, float held) => !on ? 0f : held >= 0f ? Mathf.Clamp01(held) : Of(here, fog);

    public static bool Drawn(string looks, float afterglow) => On && afterglow > 0f && (looks == SkyLooks.All || looks == SkyLooks.Mixed);
}
