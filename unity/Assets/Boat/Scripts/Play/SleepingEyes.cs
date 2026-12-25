using UnityEngine;

// One's own eyes while lying in a bed (L16): a moment after lying down the lids sink, blink heavily once and close, the sound goes soft and dull with them, and what shows is the light through closed lids, so one sees the time run on: near black by night, red as the day comes. Getting up opens them at once. They open by themselves too, when time that ran on for those asleep has stopped (the morning's light, or a friend who got up).
public sealed class SleepingEyes
{
    public const float LiesFirst = 0.9f, ClosesIn = 2.6f, OpensIn = 0.7f, WakesIn = 1.8f, StoodFor = 0.6f, Quietest = 0.4f, DullestHz = 700f, OpenHz = 22000f;
    static readonly Color night = new(0.012f, 0.01f, 0.018f), day = new(0.5f, 0.17f, 0.09f);

    float lain, drowsy, stood;
    bool ranOn, woken;

    public float Shut { get; private set; }

    public float Loud => Mathf.Lerp(1f, Quietest, Shut);

    public float Hz => OpenHz * Mathf.Pow(DullestHz / OpenHz, Shut);

    public static bool RunsOn(double worldBy, float dt) => worldBy > dt * 1.5 && worldBy < 60.0;

    public static float Daylight(float hour) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(5f, 7f, hour)) * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(17f, 19f, hour)));

    public static Color Lids(float hour) => Color.Lerp(night, day, Daylight(hour));

    static float Sinks(float u) => u >= 1f ? 1f : u < 0.45f ? 0.75f * Mathf.SmoothStep(0f, 1f, u / 0.45f) : u < 0.6f ? Mathf.Lerp(0.75f, 0.45f, (u - 0.45f) / 0.15f) : Mathf.Lerp(0.45f, 1f, Mathf.SmoothStep(0f, 1f, (u - 0.6f) / 0.4f));

    public void Step(bool inBed, bool timeRunsOn, float dt)
    {
        if (!inBed)
        {
            (lain, drowsy, stood, ranOn, woken) = (0f, 0f, 0f, false, false);
            Shut = Mathf.Max(0f, Shut - dt / OpensIn);
            return;
        }
        stood = timeRunsOn ? 0f : stood + dt;
        woken |= ranOn && stood > StoodFor;
        ranOn |= timeRunsOn;
        if (woken)
        {
            Shut = Mathf.Max(0f, Shut - dt / WakesIn);
            return;
        }
        lain += dt;
        if (lain < LiesFirst) return;
        drowsy = Mathf.Min(1f, drowsy + dt / ClosesIn);
        Shut = Sinks(drowsy);
    }
}
