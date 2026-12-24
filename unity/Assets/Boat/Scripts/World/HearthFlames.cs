using System.Collections.Generic;
using UnityEngine;

// A hearth's flames as one sum of the moment (#1709, -soft-flames, off): the few cards a fire is at a time t, each of the game's own baked fire (World/FireOption, Flame.shader) turned to the eye about the upright, a broad body rooted in its wood, tongues that rise from round the bed, split and are gone, the coals' glow at its foot, a few sparks climbing in turns, and smoke that begins where the flames end; and Glow, the light the same cards give now, for the ground and the faces round it. No state and no rolls: the same second is the same fire for everybody. Laid as OfTheGame it is the bonfire the game has had since X40, card for card in size, number and life.
public static class HearthFlames
{
    public const string Flag = "-soft-flames";
    public enum Kind { Smoke, Body, Tongue, Spark }

    public readonly struct Card
    {
        public readonly Kind kind;
        public readonly Vector3 foot;
        public readonly float wide, high, seed, age, bright, lean;

        public Card(Kind kind, Vector3 foot, float wide, float high, float seed, float age, float bright, float lean = 0f)
        {
            this.kind = kind;
            this.foot = foot;
            this.wide = wide;
            this.high = high;
            this.seed = seed;
            this.age = age;
            this.bright = bright;
            this.lean = lean;
        }
    }

    public const int Bodies = 2, Tongues = 7, Sparks = 11, Coals = 3, Puffs = 7;
    public const float SmokeFrom = 1.05f, SmokeRise = 0.62f, SmokeLasts = 5.5f;

    public static bool On { get; set; } = CommandLine.Has(Flag);

    static float U(int seed, int k, int turn, int salt)
    {
        uint h = (uint)seed * 374761393u + (uint)k * 668265263u + (uint)turn * 2246822519u + (uint)salt * 3266489917u;
        h = (h ^ h >> 13) * 1274126177u;
        return ((h ^ h >> 16) & 0xffffffu) / 16777216f;
    }

    static (int turn, float age) Lived(double t, float lasts, float from)
    {
        double turns = t / lasts + from;
        int turn = (int)System.Math.Floor(turns);
        return (turn, (float)(turns - turn));
    }

    static float Shown(float age, float up, float down) => Mathf.Clamp01(age / up) * Mathf.Clamp01((1f - age) / down);

    static Vector3 Round(float a, float r) => new(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r);

    public static void At(List<Card> into, Vector3 bed, float size, double t, int seed, Vector2 wind)
    {
        into.Clear();
        for (int k = 0; k < Puffs; k++)
        {
            var (turn, age) = Lived(t, SmokeLasts, k / (float)Puffs);
            float up = SmokeRise * SmokeLasts * (age - 0.25f * age * age), wide = size * (0.34f + 1.5f * age);
            var at = bed + Vector3.up * (size * SmokeFrom + up) + Round(6.283f * U(seed, k, turn, 1), 0.12f * size) + new Vector3(wind.x, 0f, wind.y) * (SmokeLasts * age * age * 0.7f);
            into.Add(new Card(Kind.Smoke, at, wide, wide, U(seed, k, turn, 2), age, Shown(age, 0.16f, 0.7f)));
        }
        for (int k = 0; k < Bodies; k++)
        {
            var (turn, age) = Lived(t, 2.9f, k / (float)Bodies);
            float a = 6.283f * U(seed, k, turn, 3);
            into.Add(new Card(Kind.Body, bed + Round(a, 0.1f * size) + Vector3.down * (0.4f * size), size * (1.55f + 0.35f * U(seed, k, turn, 4)), size * (1.3f + 0.5f * U(seed, k, turn, 5)), U(seed, k, turn, 6), 0.45f * age, Shown(age, 0.3f, 0.35f)));
        }
        for (int k = 0; k < Tongues; k++)
        {
            var (turn, age) = Lived(t, 1.15f + 0.09f * k, k * 0.618f);
            float a = 6.283f * (k + 0.6f * U(seed, k, turn, 7)) / Tongues, out_ = 0.34f * size * Mathf.Sqrt(U(seed, k, turn, 8)), inner = 1f - out_ / (0.6f * size);
            float high = size * (1.1f + 1.25f * U(seed, k, turn, 9)) * (0.55f + 0.45f * inner);
            into.Add(new Card(Kind.Tongue, bed + Round(a, out_) + Vector3.up * (0.2f * high * age * age - 0.34f * size), size * (0.6f + 0.3f * U(seed, k, turn, 10)), high, U(seed, k, turn, 11), age, Shown(age, 0.14f, 0.45f), -0.16f * out_ / size + 0.05f * Vector2.Dot(wind, new Vector2(Mathf.Cos(a), Mathf.Sin(a)))));
        }
        for (int k = 0; k < Coals; k++)
            into.Add(new Card(Kind.Spark, bed + Round(2.1f * k + seed, 0.17f * size) + Vector3.down * (0.4f * size), size * (0.72f + 0.1f * k), size * 0.42f, 0f, 0.5f, 0.3f + 0.07f * Mathf.Sin((float)(t % 628.0) * (1.3f + 0.7f * k) + k)));
        for (int k = 0; k < Sparks; k++)
        {
            var (turn, age) = Lived(t, 1.3f + 0.13f * k, k * 0.382f);
            float a = 6.283f * U(seed, k, turn, 12), up = size * (0.5f + (1.6f + 1.5f * U(seed, k, turn, 13)) * (age - 0.3f * age * age)), sway = 0.16f * size * Mathf.Sin(7f * age + 6.283f * U(seed, k, turn, 14)) * age;
            var at = bed + Round(a, (0.16f + 0.4f * age * U(seed, k, turn, 15)) * size) + Round(a + 1.57f, sway) + Vector3.up * up + new Vector3(wind.x, 0f, wind.y) * (0.5f * age * age);
            float wide = 0.022f * size * (1f - 0.5f * age);
            into.Add(new Card(Kind.Spark, at, wide, wide * 1.8f, U(seed, k, turn, 16), age, U(seed, k, turn, 17) < 0.7f ? Shown(age, 0.05f, 0.5f) : 0f));
        }
    }

    public static void OfTheGame(List<Card> into, Vector3 bed, float size, double t, int seed)
    {
        into.Clear();
        for (int k = 0; k < 3; k++)
        {
            var (turn, age) = Lived(t, 3f, k / 3f);
            float high = size * (1.65f + 0.74f * U(seed, k, turn, 21));
            into.Add(new Card(Kind.Body, bed + Round(6.283f * U(seed, k, turn, 22), 0.22f * size * U(seed, k, turn, 23)) + Vector3.down * (0.14f * high), size * (2.45f + 0.49f * U(seed, k, turn, 24)), high, U(seed, k, turn, 25), age, Shown(age, 0.25f, 0.3f)));
        }
        for (int k = 0; k < 5; k++)
        {
            var (turn, age) = Lived(t, 1.2f, k / 5f);
            float high = size * (1.5f + 0.8f * U(seed, k, turn, 26));
            into.Add(new Card(Kind.Tongue, bed + Vector3.down * (0.25f + 0.12f * high) + Round(6.283f * U(seed, k, turn, 27), 0.3f * size * U(seed, k, turn, 28)), size * (0.75f + 0.35f * U(seed, k, turn, 29)), high, U(seed, k, turn, 30), age, Shown(age, 0.2f, 0.4f)));
        }
    }

    static float Burning(List<Card> cards)
    {
        float sum = 0f;
        foreach (var c in cards)
            if (c.kind is Kind.Body or Kind.Tongue) sum += c.wide * c.high * c.bright * (c.kind == Kind.Body ? 0.5f : 0.35f);
        return sum;
    }

    public const float Steady = 3.5f, Moves = 0.4f;

    public static float Glow(List<Card> cards, float size) => 1f + Moves * Mathf.Clamp(Burning(cards) / (Steady * size * size) - 1f, -0.6f, 0.6f);

    public static void Corners(Card c, Vector3 eye, out Vector3 side, out Vector3 up)
    {
        var to = eye - c.foot;
        if (c.kind is Kind.Body or Kind.Tongue) to.y *= 0.35f;
        to = to.sqrMagnitude > 1e-6f ? to.normalized : Vector3.forward;
        side = Vector3.Cross(Vector3.up, to);
        side = side.sqrMagnitude > 1e-6f ? side.normalized : Vector3.right;
        up = Vector3.Cross(to, side).normalized + side * c.lean;
    }
}
