using UnityEngine;

// What every sum of the animals ashore is told of the moment (#246): the world's clock and the hour of its even clock (the slow sun's sky stands at another by a little, and only at dawn and dusk), how long an hour of the day is, the storm here and the storm coming, the wind, the hushes and any fish lying ashore. Alike on every machine, so the same animal stands on the same rock on all of them. A hush is a hunter moving: all at once nothing sings, it spreads from where the hunter is, and each voice comes back in its own time once it is over; nothing in play makes one yet, it waits for the hunters.
public struct AshoreNow
{
    public double clock;
    public float hour, hourSeconds, storm, coming;
    public bool held;
    public Vector2 wind;
    public AshoreHush[] hushes;
    public AshoreFood[] food;

    public float HourAt(double then) => held ? hour : Mathf.Repeat(hour + (float)((then - clock) / hourSeconds), 24f);
}

public struct AshoreFood
{
    public Vector2 at;
    public double since;
}

public struct AshoreHush
{
    public const float Spreads = 45f, Slowest = 14f;

    public double from, till;
    public Vector2 at;
    public float reach;

    public float Over(Vector2 p, float patience, double clock)
    {
        float away = (p - at).magnitude;
        if (away > reach) return 0f;
        float falls = Mathf.Clamp01((float)(clock - from - away / Spreads) / 0.5f), lifts = Mathf.Clamp01((float)(clock - till - 2.0 - patience * Slowest) / 2.5f);
        return falls * (1f - lifts);
    }

    public static float Over(AshoreHush[] hushes, Vector2 p, float patience, double clock)
    {
        float most = 0f;
        if (hushes != null)
            foreach (var h in hushes) most = Mathf.Max(most, h.Over(p, patience, clock));
        return most;
    }
}
