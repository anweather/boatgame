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
        foreach (var recipe in WhaleRecipes.All) all[recipe.name] = new Made(WhalesGroup, () => Noise.Once(recipe));
        foreach (var recipe in CliffRecipes.All) all[recipe.name] = new Made("Cliff", () => Noise.Once(recipe));
        foreach (var recipe in PlankRecipes.All) all[recipe.name] = new Made("Cliff", () => Noise.Once(recipe));
        foreach (var (group, recipe) in AskedRecipes.Played)
        {
            var takes = AskedRecipes.TakesOf(recipe.name);
            if (takes == null) continue;
            for (int i = 1; i < takes.Length; i++)
            {
                var take = takes[i];
                all[TakeName(recipe.name, i)] = new Made(group, () => Noise.Once(take));
            }
        }
        return all;
    }

    const string WhalesGroup = "Whale";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void EveryoneAhead()
    {
        foreach (var (name, made) in recipes)
            if ((made.group != WhalesGroup || WhalesSwitch.On) && !name.StartsWith(CastleRecipes.Mark) && !name.StartsWith(DamRecipes.Mark)) Noise.Ahead(name, made.make);
    }

    static string TakeName(string name, int take) => take == 0 ? name : name + " #" + take;

    static readonly Dictionary<string, int> asked = new();

    static readonly List<TouchLaid> laid = new();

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

    public void Once(string name, Vector3? at, float volume, float pitch, float near, float far, float late, float degreesWide)
    {
        int count = asked.TryGetValue(name, out int n) ? n : 0;
        asked[name] = count + 1;
        if (BeastClips.Take(name, count) is { } voice)
        {
            Voices.Play(BeastTakes.Group, voice, at, volume, pitch, near, far, HeardHere.Matters(name), late, degreesWide);
            return;
        }
        if (BeastTakes.Find(name) != null && !recipes.ContainsKey(name)) return;
        if (NewSounds.Ears && TouchSounds.Ready)
        {
            laid.Clear();
            if (HandStuffs.Asked(name, laid, count))
            {
                TouchSounds.Play(GroupOf(name), laid, at, volume, pitch, near, far);
                return;
            }
        }
        if (NewSounds.Ears && Eared(name, count, at, volume, pitch, near, far, late, degreesWide)) return;
        if (AskedRecipes.TakesOf(name) != null)
        {
            volume *= AskedRecipes.LoudOf(name, count);
            pitch *= AskedRecipes.PitchOf(name, count);
        }
        var clip = Clip(AskedRecipes.TakesOf(name) != null ? TakeName(name, AskedRecipes.TakeOf(name, count)) : name);
        if (clip == null)
        {
            Debug.LogWarning("SOUND asked for, but none is made by that name: " + name);
            return;
        }
        Voices.Play(GroupOf(name), clip, at, volume, pitch, near, far, HeardHere.Matters(name), late, degreesWide);
    }

    static readonly Dictionary<string, System.Func<float[]>> sums = Sums();

    static Dictionary<string, System.Func<float[]>> Sums()
    {
        var all = new Dictionary<string, System.Func<float[]>> { [ThunderSound.Rumble] = ThunderSound.RumbleSamples, [ThunderSound.Crack] = ThunderSound.CrackSamples };
        foreach (var roll in ThunderSound.Rolls) all[roll] = () => ThunderSound.Samples(roll);
        foreach (var recipe in WhaleRecipes.All) all[recipe.name] = () => recipe.Once();
        foreach (var (_, recipe) in AskedRecipes.Played)
        {
            all[recipe.name] = () => recipe.Once();
            var takes = AskedRecipes.TakesOf(recipe.name);
            if (takes == null) continue;
            for (int i = 1; i < takes.Length; i++)
            {
                var take = takes[i];
                all[TakeName(recipe.name, i)] = () => take.Once();
            }
        }
        return all;
    }

    static bool Eared(string name, int count, Vector3? at, float volume, float pitch, float near, float far, float late, float degreesWide)
    {
        bool many = AskedRecipes.TakesOf(name) != null;
        string take = many ? TakeName(name, AskedRecipes.TakeOf(name, count)) : name;
        if (!sums.TryGetValue(take, out var make)) return false;
        OneShots.Play(GroupOf(name), take, make, at, volume * (many ? AskedRecipes.LoudOf(name, count) : 1f), pitch * (many ? AskedRecipes.PitchOf(name, count) : 1f), near, far, HeardHere.Matters(name), late, degreesWide);
        return true;
    }

    public void Lifted(float lift) => Voices.Lifted(lift);

    public void Ready(string name)
    {
        BeastClips.Ready(name);
        if (NewSounds.Ears)
        {
            if (sums.TryGetValue(name, out var make)) OneShots.Ahead(name, make);
            return;
        }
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
