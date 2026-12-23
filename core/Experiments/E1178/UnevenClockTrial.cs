using UnityEngine;

// The uneven clock (experiment #1178): the hour the sun stands at for an even hour of the day, the sun going at a share of its speed while it is between two heights at dawn and at dusk (2 degrees up to 12 down as the issue asks, or others), a little faster through the middle of the day and of the night so that noon, midnight and the day's length stay as they are; a pure function of the hour and the latitude.
public readonly struct UnevenClockTrial
{
    public readonly float speed, fast, slowFrom, slowTo, evenFrom, evenTo;

    public UnevenClockTrial(float speed, float latitude, float from = 2f, float to = -12f)
    {
        this.speed = speed;
        slowFrom = HourOf(from, latitude);
        slowTo = HourOf(to, latitude);
        float slow = 2f * (slowTo - slowFrom);
        fast = (24f - slow) / (24f - slow / speed);
        evenFrom = 12f + (slowFrom - 12f) / fast;
        evenTo = evenFrom + (slowTo - slowFrom) / speed;
    }

    public static float HourOf(float up, float latitude) => 12f + Mathf.Acos(Mathf.Clamp(Mathf.Sin(up * Mathf.Deg2Rad) / Mathf.Cos(latitude * Mathf.Deg2Rad), -1f, 1f)) * Mathf.Rad2Deg / 15f;

    public float SunHour(float even)
    {
        float h = Mathf.Repeat(even, 24f);
        if (h < 12f) return 24f - After(24f - h);
        return Mathf.Repeat(After(h), 24f);
    }

    float After(float h)
    {
        if (h <= evenFrom) return 12f + (h - 12f) * fast;
        if (h <= evenTo) return slowFrom + (h - evenFrom) * speed;
        return slowTo + (h - evenTo) * fast;
    }

    public float EvenHour(float sun)
    {
        float h = Mathf.Repeat(sun, 24f);
        if (h < 12f) return 24f - Before(24f - h);
        return Mathf.Repeat(Before(h), 24f);
    }

    float Before(float h)
    {
        if (h <= slowFrom) return 12f + (h - 12f) / fast;
        if (h <= slowTo) return evenFrom + (h - slowFrom) / speed;
        return evenTo + (h - slowTo) / fast;
    }
}
