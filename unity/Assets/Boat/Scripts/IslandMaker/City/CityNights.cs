// The great cities' nights as data (C111; the study docs/design/studies/city-kind/, round 5): each night look by its id, the id a city kind's record names (CityKind.night). Today one, warm-windows: the warm oil light of the windows, lamps and fires, its colours as they were in CityWindows, CityLamps and CitySkyline, which every city has until its own night is made (chalk's in its round 15). Unlit is the night of a city laid with no day handed (the workbench): never dark. WarmFlame is the scene builder's lamp glow (its flames' material).
using UnityEngine;

public static class CityNights
{
    public const string WarmWindows = "warm-windows";

    public static readonly NightLook Warm = new(WarmWindows, window: new Color(1f, 0.52f, 0.2f), flame: new Color(1f, 0.72f, 0.36f), light: new Color(1f, 0.62f, 0.3f), farLamp: new Color(1f, 0.72f, 0.36f), farFire: new Color(1.4f, 0.7f, 0.3f), wisp: new Color(0.95f, 0.5f, 0.22f));

    public static readonly NightLook[] All = { Warm };

    public static readonly CityNight Unlit = new(Warm, 0f, 0f, 0f, 0f);

    public static Color WarmFlame => Warm.flame;

    public static NightLook Of(string id) => System.Array.Find(All, n => n.id == id);
}
