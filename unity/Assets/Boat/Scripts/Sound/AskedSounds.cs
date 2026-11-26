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

    static readonly Dictionary<string, Made> recipes = new()
    {
        ["Bell: rung"] = new Made("Bell", () => Noise.Once("Bell: rung", 2.6f, 431u, (ref Maker m) =>
            Noise.Knock(m.t, 392f, 1.1f) + 0.6f * Noise.Knock(m.t, 784f * 1.01f, 0.7f) + 0.35f * Noise.Knock(m.t, 1176f * 1.03f, 0.35f) + 0.2f * Noise.Knock(m.t, 1650f, 0.15f) + 0.3f * m.White() * Noise.Decay(m.t, 0.004f))),
        ["Chart: inked"] = new Made("Chart", () => Noise.Once("Chart: inked", 0.9f, 449u, (ref Maker m) =>
        {
            m.a += (m.White() - m.a) * 0.08f;
            float swell = Mathf.Sin(Mathf.Clamp01(m.t / 0.9f) * Mathf.PI);
            return (m.White() - m.a) * 0.35f * swell * (0.7f + 0.3f * Mathf.Sin(m.t * 37f));
        })),
        ["Game: knock"] = new Made("Game", () => Noise.Once("Game: knock", 0.4f, 441u, (ref Maker m) =>
            Noise.Knock(m.t, 180f, 0.06f) + 0.6f * Noise.Knock(m.t, 410f, 0.03f) + 0.4f * m.White() * Noise.Decay(m.t, 0.003f))),
        ["Game: falling knock"] = new Made("Game", () => Noise.Once("Game: falling knock", 0.5f, 443u, (ref Maker m) =>
            Noise.Knock(m.t, 140f, 0.09f) + 0.5f * Noise.Knock(m.t, 300f, 0.05f) + 0.35f * m.White() * Noise.Decay(m.t, 0.004f))),
        ["Bell: flat"] = new Made("Bell", () => Noise.Once("Bell: flat", 0.35f, 433u, (ref Maker m) =>
            Noise.Knock(m.t, 260f, 0.05f) + 0.5f * Noise.Knock(m.t, 410f, 0.03f) + 0.3f * m.White() * Noise.Decay(m.t, 0.004f))),
        ["Gong"] = new Made("Switch", () => Noise.Once("Gong", 4f, 437u, (ref Maker m) =>
            Noise.Knock(m.t, 110f, 2.6f) + 0.7f * Noise.Knock(m.t, 167f, 1.9f) + 0.45f * Noise.Knock(m.t, 263f * 1.01f, 1.1f) + 0.25f * Noise.Knock(m.t, 410f, 0.5f) + 0.3f * m.White() * Noise.Decay(m.t, 0.006f))),
        ["Offering"] = new Made("Switch", () => Noise.Once("Offering", 1.2f, 439u, (ref Maker m) =>
            Noise.Knock(m.t, 196f, 0.4f) + 0.5f * Noise.Knock(m.t, 98f, 0.8f) + 0.4f * m.White() * Noise.Decay(m.t, 0.02f))),
        ["Calm stone"] = new Made("Switch", () => Noise.Once("Calm stone", 0.8f, 441u, (ref Maker m) =>
            Noise.Knock(m.t, 620f, 0.08f) + 0.6f * Noise.Knock(m.t, 930f, 0.05f) + 0.5f * m.White() * Noise.Decay(m.t, 0.003f))),
        ["Peg: knock"] = new Made("Peg", () => Noise.Once("Peg: knock", 0.3f, 443u, (ref Maker m) =>
            Noise.Knock(m.t, 520f, 0.04f) + 0.5f * Noise.Knock(m.t, 830f, 0.025f) + 0.4f * m.White() * Noise.Decay(m.t, 0.003f))),
    };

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

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Answer() => Sounds.AnsweredBy(new AskedSounds());

#if UNITY_EDITOR
    [UnityEditor.InitializeOnLoadMethod]
    static void AnswerInTheEditor() => Sounds.AnsweredBy(new AskedSounds());
#endif
}
