using System;
using UnityEngine;

// The fire of a supper out of doors by the hour (#595): lit a little before the first come, at its best while they eat, let die down once they have eaten and glowing under its ash till late; and in the rain, by when it began and ended and by nothing seen before: beaten down within half a minute, white with steam and hissing while the wood is still hot, then a thin smoke, and blown up again when it is over. Flames is how high it burns, Glow what light it gives, Smoke how thick, Hiss how loud, each from none to one.
public readonly struct SupperFire
{
    public const float SetOut = 16.6f, Lit = 16.9f, Best = 17.6f, Dies = 20.2f, Embers = 21.8f, Out = 23.6f;
    public const float BeatenIn = 26f, HissesFor = 75f, BlownUpIn = 50f, Beaten = 0.14f;

    public readonly float flames, glow, smoke, hiss;

    public SupperFire(float flames, float glow, float smoke, float hiss) => (this.flames, this.glow, this.smoke, this.hiss) = (flames, glow, smoke, hiss);

    public static bool Shown(float hour) => hour >= SetOut && hour < Out;

    public static bool Served(float hour) => hour >= Best;

    static float Burns(float hour)
    {
        if (hour < Lit || hour >= Out) return 0f;
        if (hour < Best) return Mathf.SmoothStep(0f, 1f, (hour - Lit) / (Best - Lit));
        return hour < Dies ? 1f : Mathf.SmoothStep(1f, 0f, (hour - Dies) / (Embers - Dies));
    }

    public static SupperFire At(float hour, double world, RainOver rain)
    {
        float burns = Burns(hour), embers = hour < Lit || hour >= Out ? 0f : Mathf.Clamp01((Out - hour) / 0.8f), wet = 0f, steam = 0f;
        if (rain.Any && world >= rain.from)
        {
            float into = (float)(Math.Min(world, rain.until) - rain.from), since = world > rain.until ? (float)(world - rain.until) : 0f;
            wet = Mathf.Clamp01(into / BeatenIn) * Mathf.Clamp01(1f - since / BlownUpIn);
            steam = Mathf.Clamp01(into / 4f) * Mathf.Clamp01(1f - (into - BeatenIn) / HissesFor) * Mathf.Clamp01(1f - since / 12f);
        }
        float left = Mathf.Lerp(1f, Beaten, wet), hot = Mathf.Max(burns, embers * 0.5f);
        return new SupperFire(burns * left, Mathf.Max(burns, 0.16f * embers) * Mathf.Lerp(1f, 0.3f, wet), hot * Mathf.Clamp01(0.22f + 0.35f * wet + 0.75f * steam), hot * steam);
    }
}
