using System;
using System.Collections.Generic;
using UnityEngine;

// Every loop heard with -ears, each made once and kept packed (Unity's thin side): a voice is given its loop when it is ready, mixed from its bank (PartsMixer) or made from its recipe on a worker, evened, its loudness known (Truly), and read by each voice from other places (EndlessRun); a short one goes round as it is. Two voices of one loop share its samples; a loop nobody has heard for two minutes is let go, and made again when its voice is wanted.
public static class LoopsHeld
{
    static readonly Dictionary<string, HeldSamples> held = new();
    static readonly Dictionary<string, List<(Voice voice, int seed)>> asked = new();
    static readonly Dictionary<Voice, (string name, Action again)> users = new();

    public static void Into(Voice voice, PartsPlan plan, string folder, int seed, Func<float[], float[]> after = null)
    {
        users[voice] = (plan.name, () => Into(voice, plan, folder, seed, after));
        if (!Waits(voice, plan.name, seed)) return;
        BankReader.Ask(folder + plan.name, bank =>
        {
            if (bank == null) asked.Remove(plan.name);
            else BankReader.Made(() => LoopKept.Made(plan.name, after != null ? after(bank.Unpacked()) : PartsMixer.Loop(plan, bank.Unpacked(), Noise.Rate)), made => Ready(plan.name, made));
        });
    }

    public static void Into(Voice voice, SoundRecipe recipe, int seed) => Into(voice, recipe.name, recipe.Looped, seed);

    public static void Into(Voice voice, string name, Func<float[]> make, int seed)
    {
        users[voice] = (name, () => Into(voice, name, make, seed));
        if (Waits(voice, name, seed)) BankReader.Made(() => LoopKept.Made(name, make()), made => Ready(name, made));
    }

    static bool Waits(Voice voice, string name, int seed)
    {
        if (held.TryGetValue(name, out var had))
        {
            Give(voice, name, had, seed);
            return false;
        }
        bool first = !asked.TryGetValue(name, out var all);
        if (first) asked[name] = all = new();
        all.Add((voice, seed));
        return first;
    }

    public static void IntoKept(Voice voice, SoundRecipe recipe, int seed)
    {
        users[voice] = (recipe.name, () => IntoKept(voice, recipe, seed));
        if (Waits(voice, recipe.name, seed)) BankReader.Made(() => LoopKept.Of(recipe), made => Ready(recipe.name, made));
    }

    static void Ready(string name, (HeldSamples loop, float lufs) made)
    {
        if (!Used(name))
        {
            asked.Remove(name);
            return;
        }
        held[name] = made.loop;
        Truly.Heard(name, made.lufs);
        if (!asked.Remove(name, out var all)) return;
        foreach (var (voice, seed) in all) Give(voice, name, made.loop, seed);
    }

    static void Give(Voice voice, string name, HeldSamples loop, int seed)
    {
        if (loop.Seconds < NeverTwice.Worth) BankReader.Made(() => loop.Unpacked(), all => Gives(voice, name, () => Noise.Clip(name, all)));
        else BankReader.InTurn(() => Gives(voice, name, () => Noise.Endless(name, loop, seed)));
    }

    static void Gives(Voice voice, string name, Func<AudioClip> clip)
    {
        if (voice.source != null && users.TryGetValue(voice, out var was) && was.name == name) Voices.Given(voice, clip());
    }

    public static int GivenAgain()
    {
        int given = 0;
        foreach (var (voice, was) in new List<KeyValuePair<Voice, (string name, Action again)>>(users))
        {
            if (voice.source == null || voice.source.clip == null || !held.ContainsKey(was.name)) continue;
            Voices.LetsClipGo(voice);
            was.again();
            given++;
        }
        return given;
    }

    public static bool Gave(Voice voice) => users.ContainsKey(voice);

    static bool Used(string name)
    {
        foreach (var user in users.Values) if (user.name == name) return true;
        return false;
    }

    public static void Leaves(Voice voice)
    {
        if (!users.Remove(voice, out var was)) return;
        resting.Remove(voice);
        if (!Used(was.name)) held.Remove(was.name);
    }

    static readonly Dictionary<Voice, Action> resting = new();

    public static bool Rests(Voice voice) => resting.ContainsKey(voice);

    public static bool LetsGo(Voice voice)
    {
        if (!users.TryGetValue(voice, out var was) || resting.ContainsKey(voice)) return false;
        Leaves(voice);
        resting[voice] = was.again;
        return true;
    }

    public static void Wakes(Voice voice)
    {
        if (resting.Remove(voice, out var again)) again();
    }
}
