// The world's own switches (B254), the plan without the engine: the times of day the village's gong strikes through (dawn, noon, dusk, night), which comes next and how far on the day moves to it, and how soon a storm called at the hill's shrine arrives and a calm sent from the calm stone. WorldDeeds does them; SwitchTests (core) prove it.
using UnityEngine;

public static class SwitchPlan
{
    public static readonly (string name, float hour)[] Hours = { ("dawn", 6f), ("noon", 12f), ("dusk", 18.5f), ("night", 23f) };

    public const float StormSeconds = 600f, CalmSeconds = 60f, Past = 0.25f, HomeOpened = 1f;

    public static int Next(float hour)
    {
        hour = Mathf.Repeat(hour, 24f);
        for (int i = 0; i < Hours.Length; i++)
            if (Hours[i].hour > hour + Past) return i;
        return 0;
    }

    public static float Forward(float hour, float to) => Mathf.Repeat(to - hour, 24f);

    public const double MovesAfter = 0.5;

    public static double DayMovesAt(double now) => System.Math.Ceiling(now + MovesAfter);

    public static float Nearest(float hour, float to) => Mathf.DeltaAngle(hour * 15f, to * 15f) / 15f;
}
