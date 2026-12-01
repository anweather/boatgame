using System;

// The ring wave a meteor sends through the sea from where it lands (D41, the user: "Splash, steam and a wave"): a ring of crests one wave long by deep-water physics, its ring moving out at the group speed (half the crests' speed, the speed a wave's energy travels at) and its crests through it at the phase speed, sqrt(g L / 2 pi) for a length L. It starts at the burst's edge, falls as one over the square root of how far it has gone (its energy spread round a wider ring) and fades by e every FadeSeconds; it ends when its crest would be under the rules' endsBelow. HeightAt is whole-number sums (millimetres, micrometres, turns and shares in 2^30ths), so the same cast gives the same heights to the micrometre on every machine and thread; only the start is worked out in double, from + - * / and sqrt, which every machine rounds alike.
public sealed class RingWave
{
    public const double Gravity = 9.81;
    const int Q = 30;
    const long One = 1L << Q;
    const long HalfPiQ = 1686629713L;
    const long Ln2Q = 744261118L;

    public readonly double X, Z;
    public readonly long StartTick;
    public readonly int TicksPerSecond;
    public readonly double Height, Length, StartRadius, RingWidth, FadeSeconds;
    public readonly double PhaseSpeed, GroupSpeed, Period;
    public readonly long EndTick;

    readonly long heightUm, lengthUm, startMm, halfWidthMm, phaseNmPerMilliTick, groupNmPerMilliTick, fadeMilliTicks, reachMm;

    public RingWave(double x, double z, long startTick, int ticksPerSecond, double height, double length, double startRadius, double ringLengths, double fadeSeconds, double endsBelow)
    {
        X = x;
        Z = z;
        StartTick = startTick;
        TicksPerSecond = ticksPerSecond;
        Height = height;
        Length = length;
        StartRadius = startRadius;
        RingWidth = ringLengths * length;
        FadeSeconds = fadeSeconds;
        PhaseSpeed = Math.Sqrt(Gravity * length / (2.0 * Math.PI));
        GroupSpeed = PhaseSpeed / 2.0;
        Period = length / PhaseSpeed;
        heightUm = (long)Math.Round(height * 1e6);
        lengthUm = Math.Max(1L, (long)Math.Round(length * 1e6));
        startMm = (long)Math.Round(startRadius * 1e3);
        halfWidthMm = Math.Max(1L, (long)Math.Round(RingWidth * 1e3 / 2.0));
        phaseNmPerMilliTick = (long)Math.Round(PhaseSpeed * 1e6 / ticksPerSecond);
        groupNmPerMilliTick = (long)Math.Round(GroupSpeed * 1e6 / ticksPerSecond);
        fadeMilliTicks = Math.Max(1L, (long)Math.Round(fadeSeconds * ticksPerSecond * 1000.0));
        long endsUm = Math.Max(1L, (long)Math.Round(endsBelow * 1e6));
        long ticks = 0;
        long cap = (long)ticksPerSecond * 3600;
        while (ticks < cap && CrestUm(ticks * 1000) >= endsUm) ticks++;
        EndTick = startTick + ticks;
        reachMm = CentreMm(ticks * 1000) + halfWidthMm;
    }

    public double FrontSpeed => GroupSpeed;

    public double ReachAt(long tick) => tick < StartTick ? 0.0 : (CentreMm((tick - StartTick) * 1000) + halfWidthMm) / 1e3;

    public long ArrivesAt(double distance)
    {
        long mm = (long)Math.Round(distance * 1e3);
        long gap = mm - startMm - halfWidthMm;
        if (gap <= 0) return StartTick;
        long milliTicks = (gap * 1_000_000 + groupNmPerMilliTick - 1) / groupNmPerMilliTick;
        return StartTick + (milliTicks + 999) / 1000;
    }

    public bool Over(long tick) => tick >= EndTick;

    public double HeightAt(double x, double z, double tick) => HeightUmAt(x, z, tick) / 1e6;

    public long HeightUmAt(double x, double z, double tick)
    {
        long t = (long)Math.Round((tick - StartTick) * 1000.0);
        if (t < 0 || StartTick + t / 1000 >= EndTick) return 0;
        long dx = (long)Math.Round((x - X) * 1e3), dz = (long)Math.Round((z - Z) * 1e3);
        if (Math.Abs(dx) > reachMm || Math.Abs(dz) > reachMm) return 0;
        long r = Root(dx * dx + dz * dz);
        long off = r - CentreMm(t);
        if (off <= -halfWidthMm || off >= halfWidthMm) return 0;
        long ring = (One + Cos((uint)((off << 31) / halfWidthMm))) >> 1;
        long travelledUm = (r - startMm) * 1000 - phaseNmPerMilliTick * t / 1000;
        long within = travelledUm % lengthUm;
        if (within < 0) within += lengthUm;
        long crest = Cos((uint)((within << 32) / lengthUm));
        long a = CrestUm(t) * ring >> Q;
        return a * crest >> Q;
    }

    long CentreMm(long milliTicks) => startMm + groupNmPerMilliTick * milliTicks / 1_000_000;

    long CrestUm(long milliTicks)
    {
        long spread = Spread(CentreMm(milliTicks));
        long fade = ExpDown((milliTicks << Q) / fadeMilliTicks);
        return (heightUm * spread >> Q) * fade >> Q;
    }

    long Spread(long r)
    {
        if (r <= startMm || startMm <= 0) return One;
        return Root((startMm << 40) / r) << 10;
    }

    public static long Root(long v)
    {
        if (v <= 0) return 0;
        long s = (long)Math.Sqrt(v);
        while (s * s > v) s--;
        while ((s + 1) * (s + 1) <= v) s++;
        return s;
    }

    public static long Cos(uint turns)
    {
        uint quadrant = turns >> 30;
        long theta = (turns & 0x3FFFFFFFu) * HalfPiQ >> Q;
        long theta2 = theta * theta >> Q;
        long c = One, s = One;
        for (int n = 11; n >= 1; n -= 2) c = One - (theta2 * c >> Q) / (n * (n + 1));
        for (int n = 12; n >= 2; n -= 2) s = One - (theta2 * s >> Q) / (n * (n + 1));
        s = theta * s >> Q;
        return quadrant switch
        {
            0 => c,
            1 => -s,
            2 => -c,
            _ => s,
        };
    }

    public static long ExpDown(long x)
    {
        if (x <= 0) return One;
        long n = x / Ln2Q;
        if (n >= 62) return 0;
        long r = x - n * Ln2Q;
        long e = One;
        for (int k = 12; k >= 1; k--) e = One - (r * e >> Q) / k;
        return e >> (int)n;
    }
}
