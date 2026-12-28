// The hall's own noon (the hollow, brief 373): the Light lasts forty true minutes, which in a day of twenty is half a minute, so round noon the hall's clock is drawn out to the seven minutes the chair needs (HollowChair.Minutes), the same on every machine from the world's hour; outside them it is the world's. And the one hole as its keepers leave it at the end: the round beam drawn small on to the last seat, then up the stone, and gone.
using UnityEngine;

public static class ChairHour
{
    public const float Whole = HollowChair.Before + HollowChair.Lasts + HollowChair.After, Noon = HollowChair.Before + HollowChair.Lasts * 0.5f;
    public const float OnTheSeat = 1.15f, AtTheTop = 0.42f, LooksAt = 1f, Under = 0.45f;

    public static float Seconds(float hour, float hourSeconds) => Noon + SlowSun.Now.ClockHoursBetween(12f, Mathf.Repeat(hour, 24f)) * hourSeconds;

    public static bool Within(float seconds) => seconds >= 0f && seconds <= Whole;

    public static float Hour(float hour, float hourSeconds)
    {
        float s = Seconds(hour, hourSeconds);
        return Within(s) ? 12f + HollowChair.Minutes(s) / 60f : s < 0f ? Mathf.Min(hour, 12f + HollowChair.EarlyFrom / 60f) : Mathf.Max(hour, 12f + HollowChair.LateTo / 60f);
    }

    public static float Open(float seconds) => Within(seconds) ? HollowChair.Open(HollowChair.Minutes(seconds)) : 0f;

    public static bool Closing(float seconds) => Within(seconds) && HollowChair.Minutes(seconds) > HollowChair.ClosesFrom && Open(seconds) > 0f;

    public static (Vector3 mouth, float radius) Hole(float minutes)
    {
        if (minutes <= HollowChair.ClosesFrom) return (HollowSun.Mouth, HollowSun.MouthRadius);
        float shut = HollowChair.Closed(minutes), up = Mathf.Max(LooksAt, HollowChair.Climbed(minutes) + Under), high = Mathf.Clamp01((up - LooksAt) / (HollowChair.WallHigh - LooksAt));
        float x = HollowChair.SeatX - Mathf.Sin(HollowChair.SeatFaces) * HollowChair.WallBehind * high, z = HollowChair.SeatZ - Mathf.Cos(HollowChair.SeatFaces) * HollowChair.WallBehind * high, y = HollowChair.Floor + up;
        var s = HollowSun.Toward(minutes);
        var to = new Vector3(x, y, z) + s * ((HollowSun.MouthHigh - y) / s.y);
        return (Vector3.Lerp(HollowSun.Mouth, to, shut), Mathf.Lerp(HollowSun.MouthRadius, Mathf.Lerp(OnTheSeat, AtTheTop, high), shut));
    }

    public static SunThrown Thrown(float seconds)
    {
        float minutes = HollowChair.Minutes(seconds);
        var (mouth, radius) = Hole(minutes);
        return new SunThrown { toSun = HollowSun.Toward(minutes), open = Open(seconds), mouth = mouth, radius = radius };
    }

    public static float Lit(Vector3 at, float minutes)
    {
        float open = HollowChair.Open(minutes);
        if (open <= 0f) return 0f;
        var (mouth, radius) = Hole(minutes);
        var s = HollowSun.Toward(minutes);
        float along = (HollowSun.MouthHigh - at.y) / s.y;
        return open * Mathf.Clamp01((radius + 0.25f - new Vector2(at.x + s.x * along - mouth.x, at.z + s.z * along - mouth.z).magnitude) / 0.5f);
    }
}
