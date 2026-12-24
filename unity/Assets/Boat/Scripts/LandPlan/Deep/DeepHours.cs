// The day of the city under the sea, from -1 (midnight) over 0 (noon) to 1 (midnight again), as its page and the game's clock tell it (briefs 329 and 361): when the street's lamps tire, and when somebody goes along and feeds them one after another.
using UnityEngine;

public struct DeepFed
{
    public float to, low, flares;
}

public static class DeepHours
{
    public const float LampFrom = 66f, LampEvery = 8.9f, Tires = 0.4f, Feeds = 0.55f, Fed = 0.73f, FedAll = -999f, FedNone = 999f;
    public const int Lamps = 13;

    public static float OfTheClock(float hour) => Mathf.Repeat(hour, 24f) / 12f - 1f;

    static float Soft(float a, float b, float v)
    {
        float t = Mathf.Clamp01((v - a) / (b - a));
        return t * t * (3f - 2f * t);
    }

    public static bool Feeding(float h) => h >= Feeds && h <= Fed;

    public static float FeederAt(float h)
    {
        float s = (h - Feeds) / (Fed - Feeds) * Lamps;
        int i = Mathf.Min(Lamps - 1, Mathf.FloorToInt(s));
        return LampFrom - LampEvery * (i - 1 + Soft(0f, 0.55f, s - i));
    }

    public static DeepFed Burns(float h)
    {
        float low = 1f - 0.86f * Soft(Tires, Feeds - 0.02f, h);
        if (Feeding(h)) return new DeepFed { to = FeederAt(h) - 1.5f, low = low, flares = 0.55f };
        return h > Fed || h < Tires ? new DeepFed { to = FedAll, low = 1f, flares = 0f } : new DeepFed { to = FedNone, low = low, flares = 0f };
    }
}
