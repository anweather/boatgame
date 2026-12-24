using UnityEngine;

// Dry sand that runs at the ankles when it blows (#1731, -running-sand, one of the new parts everybody has, RunningSandStep), as plain sums of the wind, the game's own gusts and the shared clock, nothing kept, so that every player sees the same: from what wind it runs and how much of it, how far each of the pattern's layers has been carried (their phases, wrapped so that they never grow), when the land's shader has it compiled in (never on a calm beach or at low detail), which of the land's forms with it a build holds (EverDrawn: only those with GROUND_NEW, which a player's game has from its start to its end while the detail is not low; near the eye with what lies there and farther off without it), how soon a footprint is smoothed over (a minute of a strong wind), and how loud its hiss is. The shader's half is RunningSand.hlsl, on the same numbers; what stands in its way is SandShelter.
public static class RunningSand
{
    public const float From = 7f, Whole = 15f, Settles = 0.5f;
    public const float SlowPace = 2.6f, Pace = 5.2f, GrainPace = 7.8f, Wraps = 512f;
    public const float SmoothedIn = 60f, ShallowMost = 0.05f, HissMost = 0.5f;

    public static float Running(float wind)
    {
        float s = Mathf.Clamp01((wind - From) / (Whole - From));
        return s * (2f - s);
    }

    public static bool Compiled(bool was, bool few, float wind, float gusts) => !few && wind * WindGusts.Peak(gusts) > (was ? From - Settles : From);

    public static bool EverDrawn(bool runs, bool groundNew) => !runs || groundNew;

    public static Vector4 Carried(double now) => new(Wrapped(now * SlowPace), Wrapped(now * Pace), Wrapped(now * GrainPace), 0f);

    static float Wrapped(double metres) => (float)(metres - System.Math.Floor(metres / Wraps) * Wraps);

    public static float Smoothed(float blownSince) => Mathf.Clamp01(blownSince / SmoothedIn);

    public static float Kept(float wind, float dt) => Mathf.Exp(-3f * Running(wind) * dt / SmoothedIn);

    public static float Hiss(float wind, float drySand) => HissMost * Mathf.Pow(Running(wind), 1.3f) * Mathf.Clamp01(drySand);
}
