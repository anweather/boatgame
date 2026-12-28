using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The giant landing's giant alive, as numbers (docs/design/studies/city-from-ground/quarters/giant/alive.md): its breath (how far the back rises, how slowly, and how much of it each place feels: most on the chest under the girths, a little on the arm, none at the hand, the head or the floating quay), what that does to a rope, a house, a lamp and the gangway, the spout from the blowhole, its own nostril, and the signs before it (D2: the breath drawn deeper and held, the water sinking in the well, the garlands leaning in), and the eye that opens once a day at the giant's hour. All of it is a sum of the clock, the same every day: nothing is rolled. Seconds are the game's own.
public static class GiantBreath
{
    public const float In = 10f, Held = 2f, Out = 11f, Lull = 3f, Period = In + Held + Out + Lull, Rise = 0.8f;
    public const int SpoutEvery = 14;
    public const float SpoutAfter = In + 6f, SpoutLasts = 5f, DeepShare = 1.3f, WellSinks = 0.7f, SpoutHigh = 15f;
    public const float Day = 1200f, EyeAt = Day * 13.5f / 24f, EyeStirs = 8f, EyeOpensIn = 7f, EyeLooks = 13f, EyeShuts = 10f, EyeWide = 0.85f;
    const float Round = 2f * Mathf.PI, Falls = 9.8f;

    public static bool Spouts(float time) => Mathf.FloorToInt(time / Period) % SpoutEvery == SpoutEvery - 1;

    public static float SinceSpout(float time) => Spouts(time) ? Mathf.Repeat(time, Period) - SpoutAfter : float.NaN;

    public static float Level(float time)
    {
        float t = Mathf.Repeat(time, Period);
        if (Spouts(time)) return DeepShare * (t < SpoutAfter ? EasedShare.Smooth(t / In) : 1f - EasedShare.Smooth((t - SpoutAfter) / (SpoutLasts + 1.5f)));
        return t < In ? EasedShare.Smooth(t / In) : t < In + Held ? 1f : 1f - EasedShare.Smooth((t - In - Held) / Out);
    }

    public static float Share(float x, float z)
    {
        float high = GiantLandingGround.HeightAt(x, z);
        if (high <= 0.2f) return 0f;
        float chest = Mathf.Exp(-Mathf.Pow((x - 292f) / 82f, 2f)), arm = z < 244f ? EasedShare.Smooth((z - 152f) / 92f) : 1f, neck = EasedShare.Smooth((x - 176f) / 90f);
        return chest * arm * neck * EasedShare.Smooth(high / 9f);
    }

    public static float Lift(float x, float z, float time) => Rise * Share(x, z) * Level(time);

    public static float TiltAt(float x, float z, float across = 6f) => Mathf.Atan2(Rise * new Vector2(Share(x + across * 0.5f, z) - Share(x - across * 0.5f, z), Share(x, z + across * 0.5f) - Share(x, z - across * 0.5f)).magnitude, across) * Mathf.Rad2Deg;

    public static float Stretch(IReadOnlyList<Vector2> rope)
    {
        float rest = 0f, full = 0f;
        for (int i = 1; i < rope.Count; i++)
        {
            Vector2 a = rope[i - 1], b = rope[i];
            float flat = Vector2.Distance(a, b), up = GiantLandingGround.HeightAt(b.x, b.y) - GiantLandingGround.HeightAt(a.x, a.y);
            rest += Mathf.Sqrt(flat * flat + up * up);
            up += Rise * (Share(b.x, b.y) - Share(a.x, a.y));
            full += Mathf.Sqrt(flat * flat + up * up);
        }
        return full - rest;
    }

    public static Vector2 LampSways(float x, float z, float time, int number)
    {
        float tilt = TiltAt(x, z) * Mathf.Deg2Rad * Level(time), own = 0.035f * Mathf.Sin(Round * time / (3.1f + 0.4f * CapGrowth.U(number, 1, 9701)) + number);
        var down = new Vector2(Share(x - 2f, z) - Share(x + 2f, z), Share(x, z - 2f) - Share(x, z + 2f));
        return (down.sqrMagnitude > 1e-9f ? down.normalized : Vector2.zero) * tilt + new Vector2(own, 0.6f * own);
    }

    public static float WellDrop(float time)
    {
        float since = SinceSpout(time);
        return float.IsNaN(since) ? 0f : WellSinks * EasedShare.Smooth((since + 6f) / 5f) * (1f - EasedShare.Smooth((since - SpoutLasts) / 5f));
    }

    public static float Drawn(float time)
    {
        float since = SinceSpout(time);
        if (float.IsNaN(since)) return 0f;
        return since < 0f ? -EasedShare.Smooth((since + 5f) / 4f) : since < SpoutLasts ? 1.2f * EasedShare.Smooth(since / 0.5f) : 1.2f * (1f - EasedShare.Smooth((since - SpoutLasts) / 3f));
    }

    public static List<(Vector3 at, float size, bool mist)> Spout(float since)
    {
        var drops = new List<(Vector3, float, bool)>();
        if (float.IsNaN(since) || since < 0f) return drops;
        const int each = 300;
        for (int k = 0; k < each * SpoutLasts; k++)
        {
            float born = k / (float)each, age = since - born;
            if (age < 0f || age > 3.4f) continue;
            float U(int n) => CapGrowth.U(k, n, 9702);
            float strength = EasedShare.Smooth(born / 0.6f) * (1f - 0.6f * EasedShare.Smooth((born - SpoutLasts + 1.5f) / 1.5f)), up = Mathf.Sqrt(2f * Falls * SpoutHigh) * (0.62f + 0.38f * U(1)) * strength, a = Round * U(2), out_ = 0.12f + 2.1f * U(3) * U(3) * U(3);
            bool mist = k % 5 == 0;
            float drag = mist ? 0.55f : 1f, y = up * age * drag - 0.5f * Falls * age * age * (mist ? 0.24f : 1f);
            if (y < -0.6f) continue;
            drops.Add((new Vector3(Mathf.Cos(a) * out_ * age + (mist ? 0.9f * age : 0f), y, Mathf.Sin(a) * out_ * age), mist ? 0.12f + 0.3f * age : 0.05f + 0.1f * U(4), mist));
        }
        return drops;
    }

    public static float EyeOpen(float time)
    {
        float t = Mathf.Repeat(time, Day) - EyeAt;
        if (t < -EyeStirs || t > EyeOpensIn + EyeLooks + EyeShuts) return 0f;
        if (t < 0f) return 0.035f * Mathf.Pow(Mathf.Sin(Mathf.PI * (t + EyeStirs) / 2.6f), 2f);
        return EyeWide * (t < EyeOpensIn ? EasedShare.Smooth(t / EyeOpensIn) : t < EyeOpensIn + EyeLooks ? 1f : 1f - EasedShare.Smooth((t - EyeOpensIn - EyeLooks) / EyeShuts));
    }

    public static float EyeLooksAt(float time) => Mathf.Lerp(-0.42f, 0.4f, EasedShare.Smooth((Mathf.Repeat(time, Day) - EyeAt - EyeOpensIn + 1f) / (EyeLooks - 3f)));
}
