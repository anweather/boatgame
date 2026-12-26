using UnityEngine;

// A fire somebody lights that takes its time (#1742, behind -fire-in-a-pot): from the seconds since somebody bent to it, how much it smokes, how it glows under each breath, how long its flame is, how whole it burns and how far its light goes. From the pot's embers the flame comes after twenty-five seconds; by two sticks (TwoSticks) the rubbing and the wait for a coal come first. Out of the dark it takes a minute and a half to the logs; nobody waits for it, and by day it is the same with the smoke seen first.
public enum FireStep { Nothing, Rubbing, Coal, Breath, Finger, SmallWood, Logs, Whole }

public readonly struct FireTold
{
    public readonly FireStep step;
    public readonly float smoke, glow, flame, burns;

    public FireTold(FireStep step, float smoke, float glow, float flame, float burns) => (this.step, this.smoke, this.glow, this.flame, this.burns) = (step, smoke, glow, flame, burns);

    public float Light => Mathf.Max(Mathf.Sqrt(burns), 0.09f * glow);
}

public static class FirstFire
{
    public const float FlareUp = 0.33f, FlareGone = 1.1f;
    public const float BreathEvery = 3f, FlameAt = 25f, SticksAt = 35f, LogsAt = 62f, WholeAt = 90f, Finger = 0.07f, Cone = 0.35f, Knee = 0.5f, High = 1.3f;
    public const float RubsFor = 16f, Waits = 9f, HandsFirst = RubsFor + Waits;

    public static float Before(bool embers) => embers ? 0f : HandsFirst;

    public static float WholeAfter(bool embers) => WholeAt + Before(embers);

    static float Up(float from, float to, float t) => Mathf.SmoothStep(0f, 1f, (t - from) / (to - from));

    public static FireTold At(float since, bool embers)
    {
        if (since < 0f) return default;
        float t = since - Before(embers);
        if (t < -Waits) return new FireTold(FireStep.Rubbing, 0.12f * Mathf.Clamp01((since - 5f) / 6f), 0f, 0f, 0f);
        if (t < 0f) return new FireTold(FireStep.Coal, 0.1f, 0.15f, 0f, 0f);
        if (t >= WholeAt) return new FireTold(FireStep.Whole, 0.25f, 1f, High, 1f);
        float on = Mathf.Clamp01(t / FlameAt), into = t % BreathEvery;
        float breath = t < FlameAt ? into < FlareUp ? into / FlareUp : Mathf.Clamp01(1f - (into - FlareUp) / FlareGone) : 1f;
        float flame = t < FlameAt ? 0f : t < SticksAt ? Mathf.Lerp(Finger, Cone, Up(FlameAt + 3f, SticksAt, t)) : t < LogsAt ? Mathf.Lerp(Cone, Knee, Up(SticksAt, LogsAt, t)) : Mathf.Lerp(Knee, High, Up(LogsAt, WholeAt, t));
        float smoke = t < FlameAt ? 0.15f + 0.85f * on * on : Mathf.Lerp(1f, 0.25f, Up(FlameAt, SticksAt, t));
        float burns = flame <= 0f ? 0f : Mathf.Pow(flame / High, 1.35f);
        return new FireTold(t < FlameAt ? FireStep.Breath : t < FlameAt + 5f ? FireStep.Finger : t < LogsAt ? FireStep.SmallWood : FireStep.Logs, smoke, 0.25f + 0.35f * on + 0.4f * breath, flame, burns);
    }
}
