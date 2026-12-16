using UnityEngine;

// The torches' rules (B83, GLOSSARY: torch): where the village's stand (two on the dock's head, lit from dusk to dawn while they stand there, and a rack of spares by the fire), how a burning one goes out at once in water and dies down in rain over RainOutSeconds of steady rain, never coming back by itself, and how one held to the village's lit fire is lit again, or one brought to another burning torch when either is in a hand. Pure numbers of the place, the clock and the weather (D2); LooseThings keeps the torches and asks these.
public static class Torches
{
    public const int FirstId = 50, OnPosts = 2, Spares = 4, Places = OnPosts + Spares;
    public const float Length = 0.8f, Thick = 0.045f, HeadThick = 0.1f, HeadLong = 0.2f, Mass = 1.2f, Size = 0.45f, Lamp = 1.6f, PostLamp = Size * 7f,
        Drowns = 0.02f, FireWithin = 1.6f, TorchWithin = 1f, LightsFrom = 0.5f, Drizzle = 0.05f, SteadyRain = 0.5f, RainLooks = 1f, Gone = 0.01f, SunkIn = 0.15f;
    public const float RainOutDefault = 60f;

    public static float RainOutSeconds = RainOutDefault;

    static readonly Vector3[] placeAt = new Vector3[Places];
    static readonly Quaternion[] placeTurn = new Quaternion[Places];

    public static bool Placed { get; private set; }

    public static void SetPlace(int i, Vector3 at, Quaternion turn)
    {
        placeAt[i] = at;
        placeTurn[i] = turn;
        Placed = true;
    }

    public static void Forget() => Placed = false;

    public static Vector3 PlaceAt(int i) => placeAt[i];

    public static Quaternion PlaceTurn(int i) => placeTurn[i];

    public static bool OnAPost(int slot) => slot >= 0 && slot < OnPosts;

    public static Quaternion Upright(float yaw) => Quaternion.Euler(-90f, yaw, 0f);

    public static Vector3 HeadOf(Vector3 middle, Quaternion turn) => middle + turn * Vector3.forward * (Length * 0.5f);

    public static float Daylight(float hour) => Mathf.Clamp01(Mathf.Min(hour - 6f, 19f - hour) / 2f);

    public static bool LitByTheVillage(float hour) => hour < WeatherAhead.FireOut || hour > WeatherAhead.FireLit;

    public static float Rained(float flame, float rain, float seconds)
    {
        if (flame <= 0f || rain < Drizzle || seconds <= 0f) return Mathf.Max(flame, 0f);
        float wet = Mathf.Min(1f, rain / SteadyRain);
        float left = flame - seconds * wet / Mathf.Max(RainOutSeconds, 0.1f);
        return left <= Gone ? 0f : left;
    }

    public static bool Drowned(float headHeight, float seaHeight) => headHeight < seaHeight + Drowns;

    public static bool Near(Vector3 head, Vector3 fire, float within) => (head - fire).sqrMagnitude < within * within;

    public static void ReadFlags(string[] args)
    {
        RainOutSeconds = RainOutDefault;
        int i = System.Array.IndexOf(args, "-torch-rain-out");
        if (i >= 0 && i + 1 < args.Length && float.TryParse(args[i + 1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float s) && s > 0f) RainOutSeconds = s;
    }
}
