using UnityEngine;

// Under water the world goes quiet (B104): whether the head is under, from how deep the eyes are (Sailor.Under), with a margin each way and a moment held after each turn, so a wave at the eyes or a swimmer held near the surface by the shallows does not flick it in and out; the dulling that follows, quick going under and a little slower coming up; how much quieter and how muffled that makes all that reaches the ears; when one's own breath goes out in bubbles, on the game clock; and the filter that does the dulling to a run of samples, smoothly from one run to the next so it never clicks.
public sealed class Muffle
{
    public const float DownDb = -12f, OpenHz = 16000f, ShutHz = 450f, UnderAt = 0.25f, UpAt = 0.05f, Hold = 0.35f, GoingUnder = 0.06f, ComingUp = 0.12f;
    public const float FirstBreath = 1.4f;

    static readonly float[] Breaths = { 2.8f, 3.6f, 3.1f, 4.2f, 2.9f, 3.4f };

    public bool Under { get; private set; }
    public float Amount { get; private set; }
    public int Turns { get; private set; }

    float sinceTurn = Hold;

    public void Step(float under, float dt)
    {
        sinceTurn += Mathf.Max(dt, 0f);
        bool turn = sinceTurn >= Hold && (Under ? under < UpAt : under > UnderAt);
        if (turn)
        {
            Under = !Under;
            Turns++;
            sinceTurn = 0f;
        }
        float k = 1f - Mathf.Exp(-Mathf.Max(dt, 0f) / (Under ? GoingUnder : ComingUp));
        Amount = Mathf.Lerp(Amount, Under ? 1f : 0f, k);
        if (!Under && Amount < 1e-3f) Amount = 0f;
        if (Under && Amount > 0.999f) Amount = 1f;
    }

    public void Reset()
    {
        Under = false;
        Amount = 0f;
        Turns = 0;
        sinceTurn = Hold;
    }

    public static float Gain(float amount) => Mathf.Pow(10f, DownDb * Mathf.Clamp01(amount) / 20f);

    public static float Cutoff(float amount) => OpenHz * Mathf.Pow(ShutHz / OpenHz, Mathf.Clamp01(amount));

    public static float Pole(float hz, int rate) => 1f - Mathf.Exp(-2f * Mathf.PI * Mathf.Min(hz, rate * 0.45f) / rate);

    public static float BreathAfter(int breath) => Breaths[(breath % Breaths.Length + Breaths.Length) % Breaths.Length];
}

public sealed class Dulling
{
    public float Amount { get; private set; }
    float first, second;

    public void Run(float[] data, int start, int step, int count, float to, int rate)
    {
        if (count <= 0) return;
        to = Mathf.Clamp01(to);
        if (Amount <= 0f && to <= 0f)
        {
            first = second = data[start + (count - 1) * step];
            return;
        }
        float gainFrom = Muffle.Gain(Amount), gainTo = Muffle.Gain(to);
        float poleFrom = Muffle.Pole(Muffle.Cutoff(Amount), rate), poleTo = Muffle.Pole(Muffle.Cutoff(to), rate);
        for (int i = 0; i < count; i++)
        {
            float f = (i + 1) / (float)count;
            float pole = poleFrom + (poleTo - poleFrom) * f;
            int at = start + i * step;
            first += (data[at] - first) * pole;
            second += (first - second) * pole;
            data[at] = second * (gainFrom + (gainTo - gainFrom) * f);
        }
        Amount = to;
    }
}
