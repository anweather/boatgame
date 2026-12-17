using UnityEngine;

// Sounds made from numbers as Unity's clips (B05): a loop or a one-shot from its recipe (Maker), a one-shot made ahead on another thread when asked to be ready, all at one rate and the same every time from their seed (D2).
public static partial class Noise
{
    public static AudioClip Loop(SoundRecipe r) => Loop(r.name, r.seconds, r.seed, r.make);

    public static AudioClip Loop(string name, float seconds, uint seed, Sample make) => Clip(name, Looped(seconds, seed, make));

    public static AudioClip Once(SoundRecipe r) => Once(r.name, r.seconds, r.seed, r.make);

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
