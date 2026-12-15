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
        ["Hurry: sign"] = new Made("Hurry", () => Noise.Once("Hurry: sign", 1f, 463u, (ref Maker m) =>
            0.7f * Noise.Knock(m.t, 220f, 0.35f) + 0.6f * Noise.Knock(m.t - 0.3f, 165f, 0.45f) + 0.2f * m.White() * (Noise.Decay(m.t, 0.004f) + Noise.Decay(m.t - 0.3f, 0.004f)))),
        ["Hurry: light"] = new Made("Hurry", () => Noise.Once("Hurry: light", 1.4f, 467u, (ref Maker m) =>
            0.6f * Noise.Knock(m.t, 660f, 0.7f) + 0.35f * Noise.Knock(m.t, 990f * 1.01f, 0.4f) + 0.4f * Noise.Knock(m.t - 0.25f, 880f, 0.6f))),
        ["Hurry: wind"] = new Made("Hurry", () => Noise.Once("Hurry: wind", 1.2f, 469u, (ref Maker m) =>
        {
            m.a += (m.White() - m.a) * (0.03f + 0.05f * Mathf.Clamp01(m.t / 1.2f));
            float swell = Mathf.Sin(Mathf.Clamp01(m.t / 1.2f) * Mathf.PI);
            return swell * (0.8f * m.a + 0.12f * Mathf.Sin(m.t * Mathf.PI * 2f * (420f + 180f * m.t)));
        })),
        [Lightning.ThunderRumble] = new Made("Thunder", () => Noise.Once(Lightning.ThunderRumble, Lightning.RumbleSamples)),
        [Lightning.ThunderCrack] = new Made("Thunder", () => Noise.Once(Lightning.ThunderCrack, Lightning.CrackSamples)),
        ["Bell: flat"] =new Made("Bell", () => Noise.Once("Bell: flat", 0.35f, 433u, (ref Maker m) =>
            Noise.Knock(m.t, 260f, 0.05f) + 0.5f * Noise.Knock(m.t, 410f, 0.03f) + 0.3f * m.White() * Noise.Decay(m.t, 0.004f))),
        ["Gong"] = new Made("Switch", () => Noise.Once("Gong", 4f, 437u, (ref Maker m) =>
            Noise.Knock(m.t, 110f, 2.6f) + 0.7f * Noise.Knock(m.t, 167f, 1.9f) + 0.45f * Noise.Knock(m.t, 263f * 1.01f, 1.1f) + 0.25f * Noise.Knock(m.t, 410f, 0.5f) + 0.3f * m.White() * Noise.Decay(m.t, 0.006f))),
        ["Offering"] = new Made("Switch", () => Noise.Once("Offering", 1.2f, 439u, (ref Maker m) =>
            Noise.Knock(m.t, 196f, 0.4f) + 0.5f * Noise.Knock(m.t, 98f, 0.8f) + 0.4f * m.White() * Noise.Decay(m.t, 0.02f))),
        ["Calm stone"] = new Made("Switch", () => Noise.Once("Calm stone", 0.8f, 441u, (ref Maker m) =>
            Noise.Knock(m.t, 620f, 0.08f) + 0.6f * Noise.Knock(m.t, 930f, 0.05f) + 0.5f * m.White() * Noise.Decay(m.t, 0.003f))),
        ["Ice: crack"] = new Made("Ice", () => Noise.Once("Ice: crack", 2.4f, 487u, (ref Maker m) =>
        {
            m.a += (m.White() - m.a) * 0.02f;
            m.b += (m.White() - m.b) * 0.3f;
            return 0.9f * (m.White() - m.b) * Noise.Decay(m.t, 0.008f) + 0.45f * Noise.Knock(m.t, 92f, 0.35f) + 0.3f * Noise.Knock(m.t - 0.04f, 61f, 0.6f) + 2.4f * m.a * Noise.Decay(m.t - 0.05f, 0.8f) * Mathf.Clamp01(m.t * 30f);
        })),
        ["Ice: trickle"] = new Made("Ice", () => Noise.Once("Ice: trickle", 1.8f, 491u, (ref Maker m) =>
        {
            m.a += (m.White() - m.a) * 0.05f;
            float swell = Mathf.Sin(Mathf.Clamp01(m.t / 1.8f) * Mathf.PI);
            float rattle = Mathf.Max(0f, Mathf.Sin(m.t * 61f) * Mathf.Sin(m.t * 37f + 1.3f) * Mathf.Sin(m.t * 23f + 0.4f));
            return swell * (0.55f * (m.White() - m.a) * rattle + 0.9f * m.a);
        })),
        ["Ice: roar"] = new Made("Ice", () => Noise.Once("Ice: roar", 7f, 499u, (ref Maker m) =>
        {
            m.a += (m.White() - m.a) * 0.012f;
            m.b += (m.White() - m.b) * 0.08f;
            float rise = Mathf.Clamp01(m.t / 0.4f), fall = m.t < 1.5f ? 1f : Noise.Decay(m.t - 1.5f, 2.2f);
            return rise * fall * (3.2f * m.a + 0.35f * (m.b - m.a)) + 0.8f * Noise.Knock(m.t - 1.2f, 48f, 1.2f);
        })),
        ["Peg: knock"] = new Made("Peg", () => Noise.Once("Peg: knock", 0.3f, 443u, (ref Maker m) =>
            Noise.Knock(m.t, 520f, 0.04f) + 0.5f * Noise.Knock(m.t, 830f, 0.025f) + 0.4f * m.White() * Noise.Decay(m.t, 0.003f))),
        ["Pole: strike"] = new Made("Pole", () => Noise.Once("Pole: strike", 0.35f, 487u, (ref Maker m) =>
            Noise.Knock(m.t, 210f, 0.06f) + 0.7f * Noise.Knock(m.t, 340f * 1.02f, 0.04f) + 0.35f * Noise.Knock(m.t, 95f, 0.09f) + 0.6f * m.White() * Noise.Decay(m.t, 0.006f))),
        ["Pole: fend"] = new Made("Pole", () => Noise.Once("Pole: fend", 0.25f, 491u, (ref Maker m) =>
            0.8f * Noise.Knock(m.t, 140f, 0.07f) + 0.4f * Noise.Knock(m.t, 260f, 0.04f) + 0.25f * m.White() * Noise.Decay(m.t, 0.01f))),
        ["Charm: swell"] = new Made("Charm", () => Noise.Once("Charm: swell", 0.8f, 471u, (ref Maker m) =>
        {
            m.a += (m.White() - m.a) * 0.04f;
            float rise = Mathf.Clamp01(m.t / 0.8f);
            float swell = Mathf.Sin(rise * Mathf.PI) * (0.4f + 0.6f * rise);
            float f = 320f + 260f * rise * rise;
            return swell * (0.35f * Mathf.Sin(m.t * Mathf.PI * 2f * f) + 0.2f * Mathf.Sin(m.t * Mathf.PI * 2f * f * 1.5f) + 0.5f * m.a);
        })),
        ["Charm: chime"] = new Made("Charm", () => Noise.Once("Charm: chime", 0.9f, 473u, (ref Maker m) =>
            0.6f * Noise.Knock(m.t, 880f, 0.5f) + 0.4f * Noise.Knock(m.t, 1320f * 1.01f, 0.3f) + 0.25f * Noise.Knock(m.t, 1760f, 0.18f))),
        ["Charm: fizz"] = new Made("Charm", () => Noise.Once("Charm: fizz", 0.5f, 479u, (ref Maker m) =>
        {
            m.a += (m.White() - m.a) * 0.3f;
            return 0.5f * (m.White() - m.a) * Noise.Decay(m.t, 0.15f) + 0.3f * Noise.Knock(m.t, 210f, 0.08f);
        })),
        ["Door: baleen"] = new Made("Door", () => Noise.Once("Door: baleen", 0.7f, 451u, (ref Maker m) =>
        {
            m.a += (m.White() - m.a) * 0.05f;
            float creak = Mathf.Sin(m.t * Mathf.PI * 2f * (170f + 60f * m.t)) * (0.5f + 0.5f * Mathf.Sin(m.t * 63f));
            return (0.35f * creak + 0.4f * m.a) * Mathf.Sin(Mathf.Clamp01(m.t / 0.7f) * Mathf.PI) + 0.4f * Noise.Knock(m.t - 0.62f, 210f, 0.05f);
        })),
        ["Door: mat"] = new Made("Door", () => Noise.Once("Door: mat", 0.35f, 453u, (ref Maker m) =>
        {
            m.a += (m.White() - m.a) * 0.12f;
            return 0.6f * m.a * Noise.Decay(m.t, 0.07f) + 0.25f * Noise.Knock(m.t, 95f, 0.05f);
        })),
        ["Door: planks"] = new Made("Door", () => Noise.Once("Door: planks", 0.4f, 457u, (ref Maker m) =>
            Noise.Knock(m.t, 150f, 0.07f) + 0.5f * Noise.Knock(m.t, 340f, 0.04f) + 0.3f * m.White() * Noise.Decay(m.t, 0.004f))),
        ["Door: rattle"] = new Made("Door", () => Noise.Once("Door: rattle", 0.45f, 459u, (ref Maker m) =>
            Noise.Knock(m.t, 260f, 0.03f) + 0.8f * Noise.Knock(m.t - 0.09f, 240f, 0.03f) + 0.6f * Noise.Knock(m.t - 0.2f, 275f, 0.03f) + 0.35f * m.White() * (Noise.Decay(m.t, 0.004f) + Noise.Decay(m.t - 0.09f, 0.004f)))),
        ["Door: bar"] = new Made("Door", () => Noise.Once("Door: bar", 0.5f, 461u, (ref Maker m) =>
            Noise.Knock(m.t, 410f, 0.09f) + 0.5f * Noise.Knock(m.t, 690f * 1.02f, 0.05f) + 0.3f * m.White() * Noise.Decay(m.t, 0.003f))),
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
