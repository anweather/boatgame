using System.Collections.Generic;
using UnityEngine;

public sealed class AskedSounds : Sounds.IAnswer
{
    readonly struct Made
    {
        public readonly string group;
        public readonly System.Func<AudioClip> make;

        public Made(string group, System.Func<AudioClip> make)
        {
            this.group = group;
            this.make = make;
        }
    }

    static readonly Dictionary<string, Made> recipes = Recipes();

    static Dictionary<string, Made> Recipes()
    {
        var all = new Dictionary<string, Made>
        {
            [ThunderSound.Rumble] = new Made("Thunder", () => Noise.Once(ThunderSound.Rumble, ThunderSound.RumbleSamples)),
            [ThunderSound.Crack] = new Made("Thunder", () => Noise.Once(ThunderSound.Crack, ThunderSound.CrackSamples)),
        };
        foreach (var roll in ThunderSound.Rolls) all[roll] = new Made("Thunder", () => Noise.Once(roll, () => ThunderSound.Samples(roll)));
        foreach (var (group, recipe) in AskedRecipes.Played) all[recipe.name] = new Made(group, () => Noise.Once(recipe));
        return all;
    }

    static readonly Dictionary<string, AudioClip> clips = new();

    public static IEnumerable<string> Names => recipes.Keys;

    public static AudioClip Clip(string name)
    {
        if (clips.TryGetValue(name, out var clip) && clip != null) return clip;
        if (!recipes.TryGetValue(name, out var made)) return null;
        clip = made.make();
        clips[name] = clip;
        return clip;
    }

    public static string GroupOf(string name) => recipes.TryGetValue(name, out var made) ? made.group : null;

    public void Once(string name, Vector3? at, float volume, float pitch, float near, float far)
    {
        var clip = Clip(name);
        if (clip == null)
        {
            Debug.LogWarning("SOUND asked for, but none is made by that name: " + name);
            return;
        }
        Voices.Play(GroupOf(name), clip, at, volume, pitch, near, far);
    }

    public void Lifted(float lift) => Voices.Lifted(lift);

    public void Ready(string name)
    {
        if (clips.TryGetValue(name, out var clip) && clip != null) return;
        if (recipes.TryGetValue(name, out var made)) Noise.Ahead(name, made.make);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Answer() => Sounds.AnsweredBy(new AskedSounds());

#if UNITY_EDITOR
    [UnityEditor.InitializeOnLoadMethod]
    static void AnswerInTheEditor() => Sounds.AnsweredBy(new AskedSounds());
#endif
}
