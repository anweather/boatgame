using UnityEngine;

// How bright the open shade stands beside the sun (#1644): the sky's light on things is brought back to the strength it had before the haze under the horizon was dimmed (SkyAmbient.Kept, some three times by day), and that share is raised to the power Strength: 1 all of it, the shade nearly as bright as the sunlight, as it was before D65; 0, the game's own, none, the shade as dark as measured clear skies make it (-shade-kept <0 to 1>, -not shade-kept for 1). Late in the day the whole land dims with its shade: EveningLight; a room keeps the light it had (IndoorLight.Lifted, KitIndoors.hlsl).
public static class ShadeKept
{
    public const string Flag = "-shade-kept";

    public static float Strength = Asked(CommandLine.Given);

    public static float Asked(string[] args) => AllLooks.Strength(args, Flag, off: 1f, judged: 0f, most: 1f);

    public static float Of(float kept) => Strength >= 1f ? kept : Mathf.Pow(Mathf.Max(kept, 1f), Strength);

    public static float Lost(float kept) => Mathf.Max(kept, 1f) / Mathf.Max(Of(kept), 1e-4f);
}
