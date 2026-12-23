using UnityEngine;

// What wind in plants sounds like, as plain sums (#202), one loop for each of WoodVoices' voices: broad leaves a wide hiss made of thousands of small touches, needles a low sigh that rises and sinks in pitch, fronds a dry clatter over a soft rustle, dry grass a thin whisper that shivers. WorldSound turns each by what stands near and by the wind.
public static class WoodRecipes
{
    public const float Level = 0.5f, Seconds = 24f;

    public static readonly SoundRecipe Leaves = MakeLeaves(), Needles = MakeNeedles(), Fronds = MakeFronds(), Grass = MakeGrass();

    public static SoundRecipe Of(WoodVoices.Voice voice) => voice switch
    {
        WoodVoices.Voice.Leaves => Leaves,
        WoodVoices.Voice.Needles => Needles,
        WoodVoices.Voice.Fronds => Fronds,
        _ => Grass,
    };

    public static float Pitch(float wind) => 0.94f + 0.12f * Mathf.Clamp01(wind / WoodVoices.Full);

    static SoundRecipe MakeLeaves()
    {
        Vector2 swells = Noise.Slow(1.4f), stirs = Noise.Slow(0.22f), touches = Noise.Slow(0.012f);
        float under = Noise.Pass(1100f);
        return new("Wood: leaves", Seconds, 311u, (ref Maker m) =>
        {
            var s = m.Bank(6);
            float swell = Noise.Wander(ref s[0], m.White(), swells), stir = Noise.Wander(ref s[1], m.White(), stirs), touch = Noise.Wander(ref s[2], m.White(), touches);
            float top = Noise.Pass(Mathf.Clamp(4200f * Mathf.Exp(0.2f * swell), 2600f, 7000f)), n = m.White();
            float hiss = Noise.Low(ref s[4], Noise.Low(ref s[3], n, top), top) - Noise.Low(ref s[5], n, under);
            return hiss * Mathf.Exp(0.28f * swell + 0.2f * stir + 0.3f * touch);
        }, 0.12f);
    }

    static SoundRecipe MakeNeedles()
    {
        Vector2 swells = Noise.Slow(2.2f), drifts = Noise.Slow(0.7f);
        return new("Wood: needles", Seconds, 313u, (ref Maker m) =>
        {
            var s = m.Bank(7);
            float swell = Noise.Wander(ref s[0], m.White(), swells), drift = Noise.Wander(ref s[1], m.White(), drifts);
            float hz = Mathf.Clamp(620f * Mathf.Exp(0.22f * swell + 0.08f * drift), 320f, 1200f), top = Noise.Pass(hz * 1.5f), under = Noise.Pass(hz * 0.55f), n = m.White();
            float low = Noise.Low(ref s[4], Noise.Low(ref s[3], Noise.Low(ref s[2], n, top), top), top);
            float sigh = low - Noise.Low(ref s[5], low, under);
            return sigh * Mathf.Exp(0.35f * swell + 0.1f * drift);
        }, 0.12f);
    }

    static SoundRecipe MakeFronds()
    {
        Vector2 swells = Noise.Slow(1.1f), stirs = Noise.Slow(0.16f);
        float top = Noise.Pass(3000f), under = Noise.Pass(700f), rustleTop = Noise.Pass(2200f), fades = Mathf.Exp(-1f / (0.006f * Noise.Rate));
        return new("Wood: fronds", Seconds, 317u, (ref Maker m) =>
        {
            var s = m.Bank(8);
            float swell = Noise.Wander(ref s[0], m.White(), swells), stir = Noise.Wander(ref s[1], m.White(), stirs);
            float often = 55f * Mathf.Exp(0.6f * swell + 0.7f * stir);
            s[2] = s[2] * fades + (m.Unit() < often / Noise.Rate ? 0.4f + 0.6f * m.Unit() : 0f);
            float n = m.White(), tap = n * s[2];
            float clatter = Noise.Low(ref s[3], tap, top) - Noise.Low(ref s[4], tap, under);
            float rustle = Noise.Low(ref s[6], Noise.Low(ref s[5], n, rustleTop), rustleTop) - Noise.Low(ref s[7], n, under);
            return clatter * 2.2f + rustle * 0.35f * Mathf.Exp(0.3f * swell + 0.2f * stir);
        }, 0.1f);
    }

    static SoundRecipe MakeGrass()
    {
        Vector2 swells = Noise.Slow(0.9f), shivers = Noise.Slow(0.06f);
        float under = Noise.Pass(3200f), top = Noise.Pass(8000f);
        return new("Wood: grass", Seconds, 331u, (ref Maker m) =>
        {
            var s = m.Bank(4);
            float swell = Noise.Wander(ref s[0], m.White(), swells), shiver = Noise.Wander(ref s[1], m.White(), shivers), n = m.White();
            float whisper = Noise.Low(ref s[2], n, top) - Noise.Low(ref s[3], n, under);
            return whisper * Mathf.Exp(0.35f * swell + 0.28f * shiver);
        }, 0.07f);
    }
}
