using UnityEngine;

// The slow sun (GLOSSARY; -slow-sun, one of the new parts everybody has, D66): the one place that says which hour the sky stands at for an hour of the world's even clock, and back. While the sun is within Band degrees of the horizon, over it or under it, as seen from home's latitude, the sky's hour goes at one share of its pace (Asked: a third), eased in and out over EasesHours of the clock; the rest of the day and the night go quicker by one share to make it up, so a day keeps its length and noon, midnight, sunrise and sunset keep their moments. It is the sky's local hour that is slowed, so a place to the east has its own slow dusk an hour sooner; with no latitude in it, everything at a place agrees. Now is the world's own (the pace sets it, PaceSettings.Settings), for what asks with no pace in hand; None is the even sun, and gives back what it is given to the bit.
public readonly struct SlowSun
{
    public const float Even = 1f, Asked = 3f, Slowest = 4f, Band = 7.5f, EasesHours = 0.5f;
    const double Quarter = 6.0, Half = 12.0;

    public static readonly double BandHours = System.Math.Asin(System.Math.Sin(Band * System.Math.PI / 180.0) / System.Math.Cos(Warmth.HomeLatitude * System.Math.PI / 180.0)) * 12.0 / System.Math.PI;
    public static readonly SlowSun None = new(Even);

    public static SlowSun Now { get; private set; } = None;

    public static void Use(SlowSun sun) => Now = sun;

    readonly double slow, quick, holds;

    public readonly double behind;

    public SlowSun(float times, double behindDays = 0.0)
    {
        behind = behindDays;
        slow = times > Even ? 1.0 / Mathf.Min(times, Slowest) : 1.0;
        holds = BandHours / slow;
        quick = (Quarter - BandHours - 0.5 * EasesHours * slow) / (Quarter - holds - 0.5 * EasesHours);
    }

    public bool On => slow > 0.0 && slow < 1.0;

    public double SkyDays(double clockDays) => On ? Moved(clockDays, false) : clockDays;

    public double ClockDays(double skyDays) => On ? Moved(skyDays, true) : skyDays;

    public float SkyHour(float clockHour) => On ? Mathf.Repeat((float)(SkyDays(clockHour / 24.0) * 24.0), 24f) : clockHour;

    public float ClockHour(float skyHour) => On ? Mathf.Repeat((float)(ClockDays(skyHour / 24.0) * 24.0), 24f) : skyHour;

    public float LocalHour(float homeHour, float hoursEast) => On ? Mathf.Repeat((float)(SkyDays((ClockDays(homeHour / 24.0) * 24.0 + hoursEast) / 24.0) * 24.0), 24f) : Mathf.Repeat(homeHour + hoursEast, 24f);

    public float ClockHoursBetween(float fromHour, float toHour) => On ? (float)((ClockDays(toHour / 24.0) - ClockDays(fromHour / 24.0)) * 24.0) : toHour - fromHour;

    public float Pace(float skyHour)
    {
        if (!On) return 1f;
        double off = System.Math.Abs(ClockDays(skyHour / 24.0) * 24.0 - Nearest(skyHour / 24.0));
        return (float)PaceAt(off);
    }

    static double Nearest(double days) => System.Math.Floor(days * 24.0 / Half) * Half + Quarter;

    double Moved(double days, bool toClock)
    {
        double line = Nearest(days), off = days * 24.0 - line, far = System.Math.Abs(off);
        double moved = toClock ? Clock(far) : Sky(far);
        return (line + (off < 0.0 ? -moved : moved)) / 24.0;
    }

    double PaceAt(double off)
    {
        double t = System.Math.Clamp((off - holds) / EasesHours, 0.0, 1.0);
        return slow + (quick - slow) * t * t * (3.0 - 2.0 * t);
    }

    double Sky(double off)
    {
        if (off <= holds) return off * slow;
        double t = System.Math.Min((off - holds) / EasesHours, 1.0);
        double eased = BandHours + EasesHours * (slow * t + (quick - slow) * t * t * t * (1.0 - 0.5 * t));
        return off <= holds + EasesHours ? eased : eased + (off - holds - EasesHours) * quick;
    }

    double Clock(double off)
    {
        if (off <= BandHours) return off / slow;
        double whole = Sky(holds + EasesHours);
        if (off >= whole) return holds + EasesHours + (off - whole) / quick;
        double at = holds + EasesHours * (off - BandHours) / (whole - BandHours);
        for (int k = 0; k < 40; k++)
        {
            double by = (Sky(at) - off) / PaceAt(at);
            at = System.Math.Clamp(at - by, holds, holds + EasesHours);
            if (System.Math.Abs(by) < 1e-13) break;
        }
        return at;
    }
}
