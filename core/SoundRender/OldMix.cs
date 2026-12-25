using System.IO;
using UnityEngine;

// The same minute on the water as the game plays it without -ears, for comparing (SeaScenes): SeaSound's wind, wash, hull, creak and landings and DeedSound's flap and fill, by their own recipes and levels, either as today or with -sound-2 and -sound-3.
public sealed class OldMix
{
    public struct Felt
    {
        public float air, airAhead, gustAhead, hs, strength, through, slam, set, sailAir, mast, length;
        public bool luffing;
        public Vector3 mastAt, ear;
        public Quaternion facing;
    }

    const float Volume = 0.7f;
    static readonly object one = new();

    readonly bool second;
    readonly TwoEars two;
    readonly TwoEars.Voice[] voices = new TwoEars.Voice[5];
    readonly float[] loud = new float[5], pitch = { 1f, 1f, 1f, 1f, 1f }, landing, fill;
    float lastLanding = -10f;
    bool wasLuffing;

    public OldMix(float seconds, bool second, string banks)
    {
        this.second = second;
        two = new TwoEars(seconds);
        lock (one)
        {
            NewSounds.On = NewSounds.Recorded = second;
            float[] Loop(PartsPlan plan, SoundRecipe r) => second ? PartsMixer.Loop(plan, Track.ReadWav(Path.Combine(banks, plan.name + ".wav")), Noise.Rate) : r.Looped();
            var made = new[] { Loop(RecordedParts.Wind, SeaRecipes.WindPlayed), Loop(RecordedParts.Sea, SeaRecipes.SeaPlayed), SeaRecipes.HullPlayed.Looped(), SeaRecipes.CreakPlayed.Looped(), DeedRecipes.FlapPlayed.Looped() };
            for (int i = 0; i < 5; i++) voices[i] = new TwoEars.Voice { clip = made[i] };
            landing = SeaRecipes.Landing.Once();
            fill = DeedRecipes.Fill.Once();
        }
    }

    public void Hear(Felt f, float t, float dt)
    {
        float windLoud, windPitch, washLoud, washPitch;
        lock (one)
        {
            NewSounds.On = NewSounds.Recorded = second;
            float air = second ? f.airAhead : f.air, breaking = SeaRecipes.Breaking(f.strength);
            windLoud = SeaRecipes.WindLoud(air);
            windPitch = RecordedParts.Pitch(SeaRecipes.WindPitch(air));
            washLoud = SeaRecipes.WashLoud(f.hs, breaking, 1f) * SeaRecipes.GustShare(f.gustAhead);
            washPitch = RecordedParts.Pitch(SeaRecipes.WashPitch(breaking));
        }
        float strained = StrainSign.MastCreak(f.mast);
        Set(0, windLoud, windPitch, null, f, dt);
        Set(1, washLoud, washPitch, null, f, dt);
        Set(2, SeaRecipes.HullLoud(f.through), SeaRecipes.HullPitch(f.through), null, f, dt);
        Set(3, strained * 0.5f, 0.9f + 0.2f * strained, null, f, dt);
        Set(4, (f.luffing ? DeedRecipes.SailLevel * Mathf.Clamp01(f.sailAir / 8f) * f.set : 0f) / Volume, 0.8f + Mathf.Clamp01(f.sailAir / 12f) * 0.5f, f.mastAt, f, dt);
        if (wasLuffing && !f.luffing && f.set > 0.3f && f.sailAir > 2f)
        {
            var (l, r) = TwoEars.Panned(f.ear, f.facing, f.mastAt);
            float g = DeedRecipes.SailLevel * Mathf.Clamp01(f.sailAir / 7f) * TwoEars.Fall(2f, 80f, (f.mastAt - f.ear).magnitude);
            two.Once(fill, 0, fill.Length, t, 1f, l * g, r * g);
        }
        wasLuffing = f.luffing;
        if (f.slam > 0.8f && t - lastLanding > 0.35f)
        {
            lastLanding = t;
            float p = Mathf.Clamp(1.3f - f.slam * 0.08f, 0.7f, 1.3f) * Mathf.Clamp(1.4f - f.length / 14f, 0.5f, 1.2f), g = Mathf.Clamp01(f.slam / 4f) * Volume * 0.6f * 0.7071f;
            two.Once(landing, 0, landing.Length, t, p, g, g);
        }
    }

    void Set(int i, float want, float high, Vector3? at, Felt f, float dt)
    {
        float k = voices[i].turns.Count == 0 ? 1f : 1f - Mathf.Exp(-dt / 0.15f);
        loud[i] = Mathf.Lerp(loud[i], Mathf.Clamp01(want) * Volume, k);
        pitch[i] = Mathf.Lerp(pitch[i], high, k);
        var (l, r) = at.HasValue ? TwoEars.Panned(f.ear, f.facing, at.Value) : (0.7071f, 0.7071f);
        float g = loud[i] * (at.HasValue ? TwoEars.Fall(2f, 80f, (at.Value - f.ear).magnitude) : 1f);
        voices[i].turns.Add((l * g, r * g, pitch[i]));
    }

    public TwoEars Done()
    {
        foreach (var v in voices) two.Lay(v);
        return two;
    }
}
