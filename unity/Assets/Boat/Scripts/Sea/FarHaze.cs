using System;
using UnityEngine;

// The far haze (F02, D20, unity/docs/sky-and-light.md "The far haze"): the colour of the air at the horizon on every bearing, the one answer to "what colour is the far distance" that the sky under the horizon, the far sea, the far islands, their rain and cap and the fog wall all ask (Air.hlsl's FarHaze). It is the sky's own sums at the horizon without its clouds, sun disc, moon and stars (Sky.shader's: the air marched toward the sun, the low sun's warmth, the night's glow, the gloom where the eye is, the cloud deck along the bearing, the haze under it, a storm's murk and a fog's greying toward the weather's grey), worked out on a ring of bearings, the expensive part every half second and the rest each frame; the shaders read the same ring (AirInPlay writes it, _FarHaze) and its mean is the scene's fog colour.
public sealed class FarHaze
{
    public const int Ways = 128;
    public const int AirSteps = 24;
    public const float DeckFull = 0.3f, UnderDeckLight = 0.12f, DeckReach = 25000f, DeckHazeDepth = 0.04f, DeckBaseFade = 400f, DeckBelowLeast = 0.15f;
    public const float DryDeckHaze = 0.12f, WetDeckHazeFull = 0.3f, MurkShieldFull = 0.6f, MurkDepth = 0.4f, LowestRise = 0.02f, HazeRise = 0.005f;
    public const float SunLowFrom = 0.1f, GloomDims = 0.55f;
    public const int DeckSamples = 6, DeckNearSamples = 3;
    public static readonly Vector3 LowSunWarmth = new(1f, 0.62f, 0.36f), DeckGreyTint = new(0.94f, 1f, 1.08f), Luminance709 = new(0.2126f, 0.7152f, 0.0722f);

    public struct Sky
    {
        public Vector3 sun, sunColor, nightGlow, horizon, grey;
        public float exposure, eyeKm, night, gloom, wet, murk, fogDepth;
    }

    public struct Deck
    {
        public float deck, under, near;
    }

    public readonly Vector4[] ring = new Vector4[Ways];
    readonly Vector3[] air = new Vector3[Ways];
    readonly Deck[] decks = new Deck[Ways];

    public static Vector3 Way(int i)
    {
        float a = i * 2f * Mathf.PI / Ways;
        return new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
    }

    public static float WayOf(Vector3 direction)
    {
        float turn = Mathf.Atan2(direction.z, direction.x) / (2f * Mathf.PI);
        return (turn - Mathf.Floor(turn)) * Ways;
    }

    public Vector3 At(Vector3 direction)
    {
        float way = WayOf(direction);
        int below = (int)Mathf.Floor(way) % Ways;
        float t = way - Mathf.Floor(way);
        var c = Through(Ring(below - 1), Ring(below), Ring(below + 1), Ring(below + 2), t);
        return new Vector3(Mathf.Max(c.x, 0f), Mathf.Max(c.y, 0f), Mathf.Max(c.z, 0f));
    }

    Vector3 Ring(int way)
    {
        var c = ring[(way + Ways) % Ways];
        return new Vector3(c.x, c.y, c.z);
    }

    public static Vector3 Through(Vector3 before, Vector3 from, Vector3 to, Vector3 after, float t)
    {
        float t2 = t * t, t3 = t2 * t;
        return 0.5f * (2f * from + (to - before) * t + (2f * before - 5f * from + 4f * to - after) * t2 + (3f * from - before - 3f * to + after) * t3);
    }

    public Vector3 Mean
    {
        get
        {
            Vector3 sum = Vector3.zero;
            foreach (var c in ring) sum += new Vector3(c.x, c.y, c.z);
            return sum / Ways;
        }
    }

    public static Vector3 AirToward(Vector3 way, Vector3 sun, float eyeKm, int steps = AirSteps) => Atmosphere.Sky(way, sun, Mathf.Max(eyeKm, 0.001f), steps);

    public void Lit(Vector3 sun, float eyeKm)
    {
        for (int i = 0; i < Ways; i++) air[i] = AirToward(Way(i), sun, eyeKm);
    }

    public void Decked(Func<int, Deck> along)
    {
        for (int i = 0; i < Ways; i++) decks[i] = along(i);
    }

    public void Fill(Sky s)
    {
        for (int i = 0; i < Ways; i++)
        {
            var c = Seen(air[i], Way(i), s, decks[i]);
            ring[i] = new Vector4(c.x, c.y, c.z, 1f);
        }
    }

    public void Fill(Vector3 colour)
    {
        for (int i = 0; i < Ways; i++) ring[i] = new Vector4(colour.x, colour.y, colour.z, 1f);
    }

    public static Deck Along(Vector3 way, Vector2 eye, float eyeHeight, float cloudBase, IWorldShape shape, Func<Vector2, float> deckAt)
    {
        float shaded = 0f, all = 0f, below = 0f, last = 0f, near = 0f;
        for (int k = 0; k < DeckSamples; k++)
        {
            float t = 1500f * Mathf.Pow(2f, k);
            float w = Mathf.Exp(-t / DeckReach) * (t - last);
            last = t;
            all += w;
            float height = eyeHeight + shape.Drop(t, 0f);
            float inside = Mathf.Clamp01((cloudBase - height) / DeckBaseFade);
            if (inside <= 0f) continue;
            below += w * inside;
            float here = deckAt(eye + new Vector2(way.x, way.z) * t);
            shaded += w * inside * here;
            if (k < DeckNearSamples) near += here * inside / DeckNearSamples;
        }
        return new Deck { deck = shaded / all, under = shaded / Mathf.Max(below, DeckBelowLeast * all), near = near };
    }

    public static float DeckOf(float dark, float overcast, float rainSheet, float stratus) =>
        Mathf.Clamp01(Mathf.Max(Mathf.Max(dark, overcast * 0.6f), Mathf.Max(rainSheet * 0.8f, stratus * 0.7f)) / DeckFull);

    public static Vector3 Seen(Vector3 airToward, Vector3 way, Sky s, Deck k)
    {
        var atmos = Mul(airToward * s.exposure, s.sunColor);
        float low = 1f - Mathf.Clamp01(s.sun.y / SunLowFrom);
        float nu = Mathf.Clamp01(Vector3.Dot(way, s.sun));
        atmos = Mul(atmos, Vector3.Lerp(Vector3.one, LowSunWarmth, low * nu * nu * nu * nu));
        var lit = k.under > 0f ? Vector3.Lerp(atmos, DeckGrey(atmos, s.horizon), k.under) : atmos;
        float above = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-0.01f, 0.03f, 0f));
        lit += s.nightGlow * (s.night * above);
        var sky = Vector3.Lerp(lit * Mathf.Lerp(1f, GloomDims, s.gloom), DeckGrey(atmos, s.horizon), k.deck);
        sky = Vector3.Lerp(sky, s.grey, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(s.murk / MurkShieldFull)));
        float near = k.near * Mathf.Lerp(DryDeckHaze, 1f, s.wet);
        if (near > 0f)
        {
            float deep = DeckHazeDepth * near / HazeRise;
            sky = Vector3.Lerp(DeckGrey(atmos, s.horizon), sky, Mathf.Exp(-deep * deep));
        }
        if (s.fogDepth > 0f) sky = Vector3.Lerp(s.grey, sky, Mathf.Exp(-s.fogDepth / LowestRise));
        if (s.murk > 0f)
        {
            float far = MurkDepth * s.murk / LowestRise;
            sky = Vector3.Lerp(s.grey, sky, Mathf.Exp(-far * far));
        }
        return sky;
    }

    public static Vector3 DeckGrey(Vector3 air, Vector3 horizon)
    {
        var grey = DeckGreyTint * (Vector3.Dot(horizon, Luminance709) * UnderDeckLight);
        return grey * Mathf.Min(1f, Vector3.Dot(air, Luminance709) / Mathf.Max(Vector3.Dot(grey, Luminance709), 1e-6f));
    }

    static Vector3 Mul(Vector3 a, Vector3 b) => new(a.x * b.x, a.y * b.y, a.z * b.z);
}
