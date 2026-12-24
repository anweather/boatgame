using UnityEngine;

// Dry sand that runs at the ankles when it blows (#1731, -running-sand, off), as plain sums of the wind, the game's own gusts and the shared clock, nothing kept, so that every player sees the same: from what wind it runs and how much of it, how far each of the pattern's layers has been carried (their phases, wrapped so that they never grow), when the land's shader has it compiled in (never on a calm beach or at low detail), how much sooner a footprint is blown over, and how loud its hiss is. The shader's half is RunningSand.hlsl, on the same numbers; what stands in its way is SandShelter.
public static class RunningSand
{
    public const string Flag = "-running-sand", Keyword = "SAND_RUNS";

    public static bool On { get; } = CommandLine.Has(Flag);

    public const float From = 7f, Whole = 15f, Settles = 0.5f;
    public const float Reach = 70f, FadesFrom = 45f, HighestAbove = 6f;
    public const float SlowPace = 2.6f, Pace = 5.2f, GrainPace = 7.8f, Wraps = 512f;
    public const float BlowsOver = 9f;
    public const float HissMost = 0.5f, HissesAbove = 0.6f;

    public static float Share(float wind) => Mathf.Clamp01((wind - From) / (Whole - From));

    public static float Running(float wind)
    {
        float s = Share(wind);
        return s * (2f - s);
    }

    public static float Hardest(float wind, float gusts) => wind * WindGusts.Peak(gusts);

    public static bool Compiled(bool was, bool on, bool few, float hardest) => on && !few && hardest > (was ? From - Settles : From);

    public static Vector4 Carried(double now) => new(Wrapped(now * SlowPace), Wrapped(now * Pace), Wrapped(now * GrainPace), 0f);

    static float Wrapped(double metres) => (float)(metres - System.Math.Floor(metres / Wraps) * Wraps);

    public static float Ages(float wind) => 1f + BlowsOver * Running(wind);

    public static float Hiss(float wind, float drySand) => HissMost * Mathf.Pow(Running(wind), 1.3f) * Mathf.Clamp01(drySand);
}
