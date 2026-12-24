using UnityEngine;

// Sounds made from numbers as Unity's clips (B05): a loop or a one-shot from its recipe (Maker), a one-shot made ahead on another thread when asked to be ready, all at one rate and the same every time from their seed (D2).
public static partial class Noise
{
    public static AudioClip Loop(SoundRecipe r) => NewSounds.Ears && r.seconds >= NeverTwice.Worth ? Endless(r.name, r.Looped()) : Clip(r.name, r.Looped());

    static int endless;

    public static AudioClip Endless(string name, float[] loop)
    {
        loop = Truly.Evened(name, loop);
        Truly.Heard(name, loop);
        return Endless(name, HeldSamples.Of(loop), ++endless);
    }

    public static AudioClip Endless(string name, HeldSamples loop, int seed)
    {
        var run = new EndlessRun(loop, Rate, seed);
        var clip = AudioClip.Create(name, loop.Length, 1, Rate, true, run.Read);
        clip.hideFlags = HideFlags.DontSave;
        Voices.Endless(clip, loop);
        return clip;
    }

    public static AudioClip Loop(string name, float seconds, uint seed, Sample make) => Clip(name, Looped(seconds, seed, make));

    public static AudioClip Once(SoundRecipe r) => Once(r.name, () => r.Once());

    public static AudioClip Once(string name, float seconds, uint seed, Sample make)
    {
        if (readying)
        {
            readied = Make((int)(seconds * Rate), seed, make);
            return null;
        }
        if (ahead.TryGetValue(name, out var early))
        {
            ahead.Remove(name);
            if (early.IsCompleted && !early.IsFaulted && early.Result != null) return Clip(name, early.Result);
        }
        return Clip(name, Make((int)(seconds * Rate), seed, make));
    }

    public static AudioClip Once(string name, System.Func<float[]> samples)
    {
        if (readying)
        {
            readied = samples();
            return null;
        }
        if (ahead.TryGetValue(name, out var early))
        {
            ahead.Remove(name);
            if (early.IsCompleted && !early.IsFaulted && early.Result != null) return Clip(name, early.Result);
        }
        return Clip(name, samples());
    }

    static readonly System.Collections.Generic.Dictionary<string, System.Threading.Tasks.Task<float[]>> ahead = new();

    [System.ThreadStatic] static bool readying;
    [System.ThreadStatic] static float[] readied;

    public static bool MadeAhead(string name) => ahead.ContainsKey(name);

    public static void Ahead(string name, System.Func<AudioClip> once)
    {
        if (ahead.ContainsKey(name)) return;
        ahead[name] = System.Threading.Tasks.Task.Run(() =>
        {
            readying = true;
            readied = null;
            try
            {
                once();
                return readied;
            }
            finally
            {
                readying = false;
            }
        });
    }

    public static AudioClip Clip(string name, float[] data)
    {
        var clip = AudioClip.Create(name, data.Length, 1, Rate, false);
        clip.hideFlags = HideFlags.DontSave;
        clip.SetData(data, 0);
        return clip;
    }
}
