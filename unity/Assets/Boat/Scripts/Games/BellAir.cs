// The air in a diving bell that is open below, as plain sums: what is let in at the surface is pressed smaller the deeper it goes (Boyle: a third gone at 5 m, half at 10, two thirds at 20) and the water stands that much higher inside; those who breathe it foul it, and so does the lamp; air let in pushes the water down again and thins what is foul; what the bell cannot hold, or a tipped bell spills, goes out under the rim. Air is counted in cubic metres as it was at the surface.
using UnityEngine;

public sealed class BellAir
{
    public const float Holds = 2f, High = 1.9f, RimWide = 0.8f, TopWide = 0.5f, PressEvery = 10f;
    public const float FoulsEach = 0.0042f, LampFouls = 0.0042f, FlameFalls = 0.62f, SwoonsAt = 0.62f, SpillsByTip = 1.9f;

    public float held = Holds, foul, spilt;

    public static float Press(float depth) => 1f + Mathf.Max(0f, depth) / PressEvery;

    public static float Kept(float depth) => 1f / Press(depth);

    public float Foul => held <= 0.001f ? 1f : Mathf.Clamp01(foul / held);

    public float Flame => Mathf.Clamp01(1f - Foul / FlameFalls);

    public float Full(float tip) => Holds * Mathf.Clamp01(1f - SpillsByTip * Mathf.Abs(tip));

    public float Room(float rim) => Mathf.Min(Holds, held / Press(rim));

    public float WaterUp(float rim)
    {
        float room = Room(rim) / Holds, narrow = TopWide / RimWide, n3 = narrow * narrow * narrow;
        float wide = Mathf.Pow(n3 + room * (1f - n3), 1f / 3f);
        return High * Mathf.Clamp01((1f - wide) / (1f - narrow));
    }

    public void Fresh()
    {
        held = Holds;
        foul = 0f;
        spilt = 0f;
    }

    public void Let(float air) => held += air;

    public void Step(float dt, float rim, float tip, int breathing)
    {
        foul = Mathf.Min(held, foul + (FoulsEach * breathing + LampFouls * Flame) * dt);
        float most = Full(tip) * Press(rim), over = Mathf.Max(0f, held - most);
        spilt = over / Mathf.Max(dt, 0.0001f);
        if (over <= 0f) return;
        foul -= foul * over / held;
        held = most;
    }
}
