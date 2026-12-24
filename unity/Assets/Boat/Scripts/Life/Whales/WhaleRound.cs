using UnityEngine;

// One round of a whale's breathing (#1502): four breaths about half a minute apart, a few metres under between them, and after the last the deep dive, her back arched, her tail lifted clear and slid under, a minute down, and up again. Worked out once, a tenth of a second apart, for a whale of 15 m at the roads' pace: how deep her middle is, which way it points, how far she is behind her even pace, how full her ribs are.
public static class WhaleRound
{
    public const float Seconds = 190f, Down = 5.4f, Up = 0.5f, Deep = 38f, TailUpAt = 100.5f, Steepest = 76f, Tick = 0.1f, Blows = 1.15f, Draws = 0.95f;
    public static readonly float[] Breaths = { 6f, 33f, 60f, 87f };
    const float Rises = 8f, Holds = 1.6f, Sinks = 8f, DivesFrom = 90.5f, DivesOver = 7.5f, HoldsTo = 109f, LevelBy = 121f, RisesFrom = 158f, RollsAt = 0.25f, RollsTo = 98.5f, SlidesAt = 2.7f;

    static readonly float[] height, pitch, behind, breath;

    static WhaleRound()
    {
        int n = Mathf.RoundToInt(Seconds / Tick);
        height = new float[n + 1];
        pitch = new float[n + 1];
        behind = new float[n + 1];
        breath = new float[n + 1];
        for (int i = 0; i <= n; i++) breath[i] = Full(i * Tick);
        int dives = Mathf.RoundToInt(DivesFrom / Tick), level = Mathf.RoundToInt(LevelBy / Tick), rises = Mathf.RoundToInt(RisesFrom / Tick);
        for (int i = 0; i <= dives + 1; i++) height[i] = Shallow(i * Tick);
        for (int i = 0; i <= dives; i++) pitch[i] = Mathf.Atan2(height[i + 1] - height[Mathf.Max(i - 1, 0)], WhaleRoads.Pace * Tick * (i > 0 ? 2f : 1f)) * Mathf.Rad2Deg;
        float from = pitch[dives];
        for (int i = dives + 1; i <= level; i++)
        {
            float t = i * Tick;
            pitch[i] = t < HoldsTo ? Mathf.Lerp(from, -Steepest, Mathf.SmoothStep(0f, 1f, (t - DivesFrom) / DivesOver)) : Mathf.Lerp(-Steepest, 0f, Mathf.SmoothStep(0f, 1f, (t - HoldsTo) / (LevelBy - HoldsTo)));
            float a = pitch[i] * Mathf.Deg2Rad;
            float slides = Mathf.Lerp(RollsAt, SlidesAt, Mathf.SmoothStep(0f, 1f, (t - RollsTo) / 5f)) * Mathf.Clamp01((LevelBy - t) / 6f);
            float runs = Mathf.Lerp(WhaleRoads.Pace, slides, Mathf.SmoothStep(0f, 1f, (t - DivesFrom) / 3f));
            height[i] = height[i - 1] + runs * Mathf.Sin(a) * Tick;
            behind[i] = behind[i - 1] + (WhaleRoads.Pace - Mathf.Min(runs, WhaleRoads.Pace) * Mathf.Cos(a)) * Tick;
        }
        for (int i = level + 1; i <= n; i++)
        {
            float t = i * Tick;
            float end = Shallow(t - Seconds);
            height[i] = t < RisesFrom ? Mathf.Lerp(height[level], -Deep, Mathf.SmoothStep(0f, 1f, (t - LevelBy) / 14f)) : Mathf.Lerp(-Deep, end, Mathf.SmoothStep(0f, 1f, (t - RisesFrom) / (Seconds - RisesFrom)));
            behind[i] = behind[level] * (1f - Mathf.SmoothStep(0f, 1f, (t - LevelBy) / (Seconds - LevelBy)));
        }
        for (int i = level + 1; i < n; i++) pitch[i] = Mathf.Atan2(height[i + 1] - height[i - 1], 2f * WhaleRoads.Pace * Tick) * Mathf.Rad2Deg;
        pitch[n] = pitch[0];
        height[n] = height[0];
    }

    static float Shallow(float t)
    {
        float most = 0f;
        foreach (float b in Breaths)
        {
            float d = t - b;
            float s = d < -Holds ? 1f - Mathf.SmoothStep(0f, 1f, (-Holds - d) / Rises) : d < Holds ? 1f : 1f - Mathf.SmoothStep(0f, 1f, (d - Holds) / Sinks);
            most = Mathf.Max(most, s);
        }
        return Mathf.Lerp(-Down, -Up, most);
    }

    static float Full(float t)
    {
        float full = 1f;
        foreach (float b in Breaths)
        {
            float d = t - b;
            if (d < 0f || d > Blows + Draws + 0.3f) continue;
            full = d < Blows ? 1f - Mathf.SmoothStep(0f, 1f, d / Blows) : Mathf.SmoothStep(0f, 1f, (d - Blows - 0.1f) / Draws);
        }
        return full;
    }

    static float Read(float[] from, float t)
    {
        t = Mathf.Repeat(t, Seconds) / Tick;
        int i = Mathf.Min((int)t, from.Length - 2);
        return Mathf.Lerp(from[i], from[i + 1], t - i);
    }

    public static float Height(float t) => Read(height, t);
    public static float Pitch(float t) => Read(pitch, t);
    public static float Behind(float t) => Read(behind, t);
    public static float Breath(float t) => Read(breath, t);
}
