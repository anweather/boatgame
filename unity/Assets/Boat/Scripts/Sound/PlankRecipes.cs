using UnityEngine;

// The sounds of a plank walk from numbers (703), asked for by name (Sounds): an old board that gives under a foot, a dry creak in little catches that climb and fall; a pebble met by the sea far below; and the fog bell, a great cracked-green bell of a low hum and five tones over it that beat slowly against each other and ring long, made to carry.
public static class PlankRecipes
{
    public static readonly SoundRecipe Creak = new("Plank: creak", 0.55f, 7031u, (ref Maker m) =>
    {
        float t = m.t, swell = Mathf.Clamp01(t / 0.05f) * Mathf.Clamp01((0.5f - t) / 0.25f), catches = 38f + 55f * Mathf.Sin(Mathf.Clamp01(t / 0.5f) * Mathf.PI);
        m.a += catches / Noise.Rate;
        float each = Mathf.Repeat(m.a, 1f), sticks = Mathf.Exp(-each * 7f);
        return swell * sticks * (0.55f * Mathf.Sin(2f * Mathf.PI * 610f * t) + 0.35f * Mathf.Sin(2f * Mathf.PI * 1130f * t + 1f) + 0.2f * Mathf.Sin(2f * Mathf.PI * 1870f * t) + 0.12f * m.White());
    });

    public static readonly SoundRecipe Plop = new("Plank: plop", 0.5f, 7032u, (ref Maker m) =>
    {
        float t = m.t, rise = 420f + 900f * t;
        return 0.6f * Mathf.Sin(2f * Mathf.PI * rise * t) * Noise.Decay(t - 0.03f, 0.05f) + 0.5f * m.White() * Noise.Decay(t, 0.03f);
    });

    static readonly (float hz, float loud, float dies)[] Tones = { (98f, 0.42f, 2.6f), (98.6f, 0.2f, 2.4f), (196f, 0.5f, 1.7f), (233f, 0.34f, 1.2f), (294f, 0.24f, 0.8f), (393f, 0.3f, 0.75f), (394.4f, 0.16f, 0.7f), (589f, 0.14f, 0.35f), (786f, 0.1f, 0.22f), (1105f, 0.07f, 0.1f) };

    public static readonly SoundRecipe Bell = new("Fog bell: rung", 7f, 7033u, (ref Maker m) =>
    {
        float t = m.t, sum = 0.22f * m.White() * Noise.Decay(t, 0.006f), ends = Mathf.Clamp01((7f - t) / 0.8f);
        foreach (var (hz, loud, dies) in Tones) sum += loud * Mathf.Sin(2f * Mathf.PI * Mathf.Repeat(hz * t, 1f)) * Noise.Decay(t, dies);
        return 0.42f * sum * ends * Mathf.Clamp01(t / 0.002f);
    });

    public static readonly SoundRecipe[] All = { Creak, Plop, Bell };
}
