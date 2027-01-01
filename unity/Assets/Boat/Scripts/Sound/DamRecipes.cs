using UnityEngine;

// The horn on the dam's gatehouse from numbers (702), asked for by its name (DamIsle/Shown/DamHorn), so nothing is made of it until somebody turns the wheel: a bronze horn blown by water, two rough notes a fifth apart that swell, hold and sag as the pipe fills. Nobody has judged it by ear.
public static class DamRecipes
{
    public const string Mark = "Dam: ";
    const float Tau = Mathf.PI * 2f;

    public static readonly (string group, SoundRecipe recipe)[] All =
    {
        ("Bell", new SoundRecipe("Dam: horn", 4.2f, 70201u, (ref Maker m) =>
        {
            float t = m.t, swell = Mathf.Clamp01(t / 0.7f) * Mathf.Clamp01((4.2f - t) / 1.3f), sag = 1f + 0.012f * Mathf.Sin(Tau * 4.6f * t) * Mathf.Clamp01(t - 0.6f) - 0.05f * Mathf.Clamp01((t - 3f) / 1.2f);
            float turn = Tau * 98f * sag * t, sum = 0f;
            for (int k = 1; k <= 9; k++) sum += Mathf.Sin(turn * k) / k * Mathf.Exp(-0.13f * k * (1.6f - swell));
            for (int k = 1; k <= 5; k++) sum += 0.45f * Mathf.Sin(turn * 1.498f * k) / k;
            Noise.Low(ref m.a, m.White(), Noise.Pass(900f));
            return swell * (0.42f * sum + 0.5f * m.a * (0.4f + 0.6f * swell));
        })),
    };
}
