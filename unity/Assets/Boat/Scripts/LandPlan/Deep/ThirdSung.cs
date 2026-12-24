using UnityEngine;

// What each throat of the third note hums at a moment (brief 390): the two notes and the place left free, breathed the louder the nearer somebody comes to it; the chord when it is in; the two short calls and the pull at the net; nothing while the town hums. Out of what is kept (ThirdKeeping) and the world's clock alone, so that every machine has the same; ThirdVoices makes it sound, ThirdFolk moves the mouths.
public sealed class ThirdSung
{
    public readonly float[][] notes = { new float[3], new float[3], new float[3] };
    public readonly float[] rings = new float[ThirdKeeping.Three], lit = new float[ThirdKeeping.Three];
    public float townHums, skull, takes, haul, up;

    static readonly int[] skips = { 0, 2, 1, 2, 0, 1, 2, 2, 1, 0, 2, 1 };

    public static float Soft(float u)
    {
        u = Mathf.Clamp01(u);
        return u * u * (3f - 2f * u);
    }

    public static float Held(float t, float from, float seconds, float comes = 0.18f, float goes = 0.35f) => Soft((t - from) / comes) * (1f - Soft((t - from - seconds) / goes));

    static float Tau(float dt, float s) => 1f - Mathf.Exp(-dt / s);

    void Lights(int i, float to, float dt, float slow) => lit[i] += (to - lit[i]) * Tau(dt, to > lit[i] ? slow : 1.1f);

    public void Step(ThirdKeeping k, float dt, Vector3 ear)
    {
        for (int i = 0; i < ThirdKeeping.Three; i++)
        {
            System.Array.Clear(notes[i], 0, 3);
            rings[i] = 0f;
        }
        Child(k, dt);
        Net(k, dt);
        Alone(k, dt);
        if (k.town != null) for (int i = 0; i < ThirdKeeping.Three; i++) System.Array.Clear(notes[i], 0, 3);
        Town(k, dt);
        float to = k.town is { } t && k.townIn > 0.0 && k.clock >= k.townIn && t < ReefChord.GapFilled + 4f ? 1f : 0f;
        for (int i = 0; i < ThirdKeeping.Three; i++) to = Mathf.Max(to, rings[i] * Soft((9f - Vector3.Distance(ear, k.At(i))) / 4f));
        skull += (to - skull) * Tau(dt, 0.35f);
    }

    static float Breathed(ThirdNoteLeft l) => l == null ? 0f : l.gives * (1f - 0.7f * Soft(l.still / 0.6f));

    void Two(int i, ThirdNoteLeft l, float loud)
    {
        for (int n = 0; n < 3; n++) notes[i][n] = n == l.sought ? 0f : loud * (1f - (l.own > 0f ? 0.75f * ThirdNote.SameNote(l.own, ReefChord.Of(ThirdKeeping.Family(i), n)) : 0f));
    }

    static readonly ThirdNoteLeft nobody = new();

    static ThirdNoteLeft LeftOf(ThirdKeeping k, int i)
    {
        if (k.Best(i) is { } best) return best;
        nobody.Begins(ThirdKeeping.Family(i), k.Free(i), false);
        return nobody;
    }

    void Child(ThirdKeeping k, float dt)
    {
        const int I = ThirdKeeping.Child;
        float t = k.Since(I), light = 0f, slow = 0.5f;
        var l = LeftOf(k, I);
        if (k.State(I) == ThirdState.Asks && !k.ChildSwims)
        {
            Two(I, l, l.own > 0f ? 0.75f - 0.3f * l.gives : 0.8f * Held(Mathf.Repeat(t, 4.2f), 0.25f, 2.2f));
            notes[I][l.sought] = 0.95f * Breathed(l);
        }
        else if (k.State(I) == ThirdState.Laughs)
        {
            rings[I] = Held(t, 0f, 1.7f, 0.1f, 1.2f);
            (light, slow) = (1f, 0.18f);
            float skip = t - 1.5f;
            for (int n = 0; n < 3; n++)
                notes[I][n] = skip < 0f ? (n == l.sought ? 0.28f : 0.8f) * Held(t, 0f, 1.3f, 0.05f, 0.2f) : skips[Mathf.FloorToInt(skip / 0.13f) % 12] == n && t < 3.4f && Mathf.Repeat(skip, 0.13f) < 0.09f ? 0.85f : 0f;
        }
        else if (k.State(I) == ThirdState.Hushed) light = 0.35f * lit[ThirdKeeping.Alone];
        Lights(I, light, dt, slow);
    }

    void Net(ThirdKeeping k, float dt)
    {
        const int I = ThirdKeeping.Net;
        float t = k.Since(I), net = k.net;
        haul = 0f;
        if (k.State(I) == ThirdState.Full)
        {
            rings[I] = Held(t, 0f, 3f, 0.2f, 1.4f);
            for (int n = 0; n < 3; n++) notes[I][n] = (n == 2 ? 0.6f : 0.75f) * Held(t, 0f, 3.4f, 0.3f, 1.2f);
            Lights(I, t < 6f ? 1f : 0f, dt, 0.3f);
            net = Mathf.Max(0f, net - 0.6f * Mathf.Max(0f, t - ThirdKeeping.NetDown));
        }
        else if (k.State(I) == ThirdState.Hauls)
        {
            var (turn, at) = k.Pull;
            bool told = k.judged == turn;
            float pull = Held(at, ThirdNote.PullAt - 0.05f, 0.85f, 0.08f, 0.3f);
            haul = Held(at, ThirdNote.PullAt, 0.8f, 0.45f, 0.9f);
            notes[I][0] = 0.95f * Mathf.Max(Held(at, 0.42f, 0.26f, 0.04f, 0.1f), 0.7f * pull);
            notes[I][1] = 0.95f * Mathf.Max(0.9f * Held(at, 0f, 0.2f, 0.03f, 0.1f), 0.55f * pull);
            rings[I] = told && k.light > 0.55f ? 0.6f * pull : 0f;
            Lights(I, told ? k.light * (1f - Soft((at - 1.6f) / 1.4f)) : 0f, dt, 0.12f);
        }
        else Lights(I, 0f, dt, 1f);
        up += (net + 0.06f * haul - up) * Tau(dt, 0.28f);
    }

    void Alone(ThirdKeeping k, float dt)
    {
        const int I = ThirdKeeping.Alone;
        float t = k.Since(I);
        var l = LeftOf(k, I);
        var n = notes[I];
        if (k.State(I) == ThirdState.Asks || k.State(I) == ThirdState.Kept && l.own > 0f)
        {
            float u = Mathf.Repeat(t, 8.6f), still = 1f - 0.55f * Soft(l.beside / 9f);
            if (l.own > 0f) Two(I, l, 0.62f - 0.22f * l.gives);
            else (n[0], n[1]) = (0.72f * still * Held(u, 2.2f, 2.1f, 0.45f, 1f), 0.66f * still * Held(u, 0.2f, 1.6f, 0.45f, 0.7f));
            n[2] = 0.9f * Breathed(l);
            Lights(I, 0f, dt, 0.5f);
        }
        else if (k.State(I) == ThirdState.Filled)
        {
            float u = t < 13f ? t - 7f : Mathf.Repeat(t - 13f, 16f);
            rings[I] = Held(t, 0f, 4.2f, 0.4f, 2f);
            for (int i = 0; i < 3; i++) n[i] = t < 6f ? (i == 0 ? 0.62f : i == 1 ? 0.58f : 0.3f) * Held(t, 0f, 4.4f, 0.05f, 1.4f) : (i == 2 ? 0.62f : 0.5f) * Held(u, 0.4f * i, 3.6f, 0.6f, 1.5f);
            Lights(I, 0.4f + 0.6f * Held(t, 0f, 9f, 3f, 5f), dt, 1.8f);
        }
        else if (k.State(I) == ThirdState.Kept)
        {
            n[0] = t < 4f ? 0f : 0.5f * Held(Mathf.Repeat(t - 4f, 11f), 0f, 4.5f, 1.2f, 2f);
            Lights(I, 0.22f, dt, 3f);
        }
        else Lights(I, 0f, dt, 1f);
    }

    void Town(ThirdKeeping k, float dt)
    {
        takes += (k.TownTakes() - takes) * Tau(dt, k.town == null ? 0.6f : 0.45f);
        townHums = 0f;
        if (k.town is not { } t || t > ReefChord.GapFilled + 1f) return;
        townHums = k.townIn > 0.0 && k.clock >= k.townIn ? 0.8f : k.Best(ThirdKeeping.Three) is { } l ? Breathed(l) : 0f;
    }
}
