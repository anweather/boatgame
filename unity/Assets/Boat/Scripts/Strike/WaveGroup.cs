using System;

// A wave group on a ring (D41, X23): crests one wave long by deep-water physics, the group moving at the group speed (half the crests' speed, the speed a wave's energy travels at) and its crests through it at the phase speed, sqrt(g L / 2 pi) for a length L. A meteor's ring runs out from where it landed on a full circle: it starts at the burst's edge, falls as one over the square root of how far it has gone (its energy spread round a wider ring) and fades by e every FadeSeconds. A rogue wave's runs in (Rogue, with its Focusing): it rises over RiseSeconds on an arc StartRadius beyond its focus on the side away from the caster, a sector of the circle round the focus tapered at its sides and narrowing to a waist of FocusRadius at the focus, runs in to the focus standing higher as its arc grows shorter, its crests set to meet there as the group's middle does (as a rogue wave gathers: every crest of it in step at that place and time) (the same square root, of StartRadius over the arc's radius, no nearer than FocusRadius), and runs out past it on the caster's side, fading from the focus on. Where two groups meet their heights add (the sea's sum, SeaHeightSources). It ends when its crest would be under the rules' endsBelow. HeightAt is whole-number sums (millimetres, micrometres, turns and shares in 2^30ths), so the same cast gives the same heights to the micrometre on every machine and thread; only the start is worked out in double, from + - * / and sqrt, which every machine rounds alike.
public sealed class WaveGroup
{
    public const double Gravity = 9.81;
    const int Q = 30;
    const long One = 1L << Q;
    const long HalfPiQ = 1686629713L;
    const long Ln2Q = 744261118L;

    public readonly struct Focusing
    {
        public readonly double WayX, WayZ, SectorDegrees, TaperDegrees, FocusRadius, RiseSeconds, BreaksOver;

        public Focusing(double wayX, double wayZ, double sectorDegrees, double taperDegrees, double focusRadius, double riseSeconds, double breaksOver)
        {
            double length = Math.Sqrt(wayX * wayX + wayZ * wayZ);
            WayX = length > 1e-9 ? wayX / length : 0.0;
            WayZ = length > 1e-9 ? wayZ / length : 1.0;
            SectorDegrees = sectorDegrees;
            TaperDegrees = Math.Min(taperDegrees, sectorDegrees);
            FocusRadius = focusRadius;
            RiseSeconds = riseSeconds;
            BreaksOver = breaksOver;
        }
    }

    public readonly double X, Z;
    public readonly long StartTick;
    public readonly int TicksPerSecond;
    public readonly double Height, Length, StartRadius, RingWidth, FadeSeconds;
    public readonly double PhaseSpeed, GroupSpeed, Period;
    public readonly long EndTick;
    public readonly bool RunsIn;
    public readonly Focusing Focus;

    readonly long heightUm, lengthUm, startMm, halfWidthMm, phaseNmPerMilliTick, groupNmPerMilliTick, fadeMilliTicks, reachMm;
    readonly long floorMm, fadeFromMilliTicks, riseMilliTicks, peakPhaseUm, wayXQ, wayZQ, tanQ, taperFromQ, waistMm, bendMm;

    public WaveGroup(double x, double z, long startTick, int ticksPerSecond, double height, double length, double startRadius, double ringLengths, double fadeSeconds, double endsBelow)
        : this(x, z, startTick, ticksPerSecond, height, length, startRadius, ringLengths, fadeSeconds, endsBelow, false, default)
    {
    }

    public static WaveGroup Rogue(double focusX, double focusZ, long startTick, int ticksPerSecond, double peak, double length, double startRadius, double ringLengths, double fadeSeconds, double endsBelow, Focusing focus)
    {
        double start = peak * Math.Sqrt(focus.FocusRadius / startRadius);
        return new WaveGroup(focusX, focusZ, startTick, ticksPerSecond, start, length, startRadius, ringLengths, fadeSeconds, endsBelow, true, focus);
    }

    WaveGroup(double x, double z, long startTick, int ticksPerSecond, double height, double length, double startRadius, double ringLengths, double fadeSeconds, double endsBelow, bool runsIn, Focusing focus)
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
        RunsIn = runsIn;
        Focus = focus;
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
        floorMm = startMm;
        if (runsIn)
        {
            floorMm = Math.Max(1L, (long)Math.Round(focus.FocusRadius * 1e3));
            fadeFromMilliTicks = startMm * 1_000_000 / Math.Max(1L, groupNmPerMilliTick);
            peakPhaseUm = Within(startMm * 1000 - phaseNmPerMilliTick * fadeFromMilliTicks / 1000);
            riseMilliTicks = (long)Math.Round(focus.RiseSeconds * ticksPerSecond * 1000.0);
            wayXQ = (long)Math.Round(focus.WayX * One);
            wayZQ = (long)Math.Round(focus.WayZ * One);
            tanQ = TanQ(focus.SectorDegrees);
            taperFromQ = (TanQ(focus.SectorDegrees - focus.TaperDegrees) << Q) / Math.Max(1L, tanQ);
            waistMm = Math.Max(1L, floorMm / 2);
            bendMm = floorMm;
        }
        long endsUm = Math.Max(1L, (long)Math.Round(endsBelow * 1e6));
        long ticks = riseMilliTicks / 1000;
        long cap = (long)ticksPerSecond * 3600;
        while (ticks < cap && Unrisen(ticks * 1000) >= endsUm) ticks++;
        EndTick = startTick + ticks;
        reachMm = (runsIn ? Math.Max(startMm, MiddleMm(ticks * 1000)) : MiddleMm(ticks * 1000)) + halfWidthMm;
    }

    public double FrontSpeed => GroupSpeed;

    public double PeakSeconds => RunsIn ? (double)fadeFromMilliTicks / 1000.0 / TicksPerSecond : 0.0;

    public double PeakTick => StartTick + fadeFromMilliTicks / 1000.0;

    public double ReachAt(long tick) => tick < StartTick ? 0.0 : (MiddleMm((tick - StartTick) * 1000) + halfWidthMm) / 1e3;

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

    public long HeightUmAt(double x, double z, double tick) => At(x, z, tick, out long amplitude, out long crest) ? amplitude * crest >> Q : 0;

    public double CrestHeightAt(double tick)
    {
        long t = (long)Math.Round((tick - StartTick) * 1000.0);
        return t < 0 ? 0.0 : CrestUm(t) / 1e6;
    }

    public double MiddleAt(double tick)
    {
        long t = Math.Max(0L, (long)Math.Round((tick - StartTick) * 1000.0));
        return (RunsIn ? startMm - AlongMm(t) : startMm + AlongMm(t)) / 1e3;
    }

    public double ShiftAt(double tick)
    {
        if (RunsIn) return Within(startMm * 1000 - phaseNmPerMilliTick * Math.Max(0L, (long)Math.Round((tick - StartTick) * 1000.0)) / 1000 - peakPhaseUm) / 1e6;
        double seconds = Math.Max(0.0, (tick - StartTick) / TicksPerSecond);
        double shift = (RunsIn ? StartRadius - PhaseSpeed * seconds : StartRadius + PhaseSpeed * seconds) % Length;
        return shift < 0.0 ? shift + Length : shift;
    }

    public double TanOfSector => tanQ / (double)One;

    public double SteepnessAt(double x, double z, double tick)
    {
        if (!At(x, z, tick, out long amplitude, out long crest) || crest <= 0) return 0.0;
        return (amplitude * crest >> Q) / 1e6 * 2.0 * Math.PI / Length;
    }

    public (double x, double z) WayAt(double x, double z)
    {
        double dx = x - X, dz = z - Z;
        double r = Math.Sqrt(dx * dx + dz * dz);
        if (!RunsIn) return r < 1e-9 ? (0.0, 0.0) : (dx / r, dz / r);
        double c = Focus.FocusRadius;
        double along = dx * Focus.WayX + dz * Focus.WayZ;
        double s = Math.Sqrt(along * along + c * c);
        double gx = r * c * c / (s * s * s) * Focus.WayX, gz = r * c * c / (s * s * s) * Focus.WayZ;
        if (r > 1e-9)
        {
            gx += along / s * dx / r;
            gz += along / s * dz / r;
        }
        double g = Math.Sqrt(gx * gx + gz * gz);
        return g < 1e-12 ? (-Focus.WayX, -Focus.WayZ) : (-gx / g, -gz / g);
    }

    bool At(double x, double z, double tick, out long amplitude, out long crest)
    {
        amplitude = crest = 0;
        long t = (long)Math.Round((tick - StartTick) * 1000.0);
        if (t < 0 || StartTick + t / 1000 >= EndTick) return false;
        long dx = (long)Math.Round((x - X) * 1e3), dz = (long)Math.Round((z - Z) * 1e3);
        if (Math.Abs(dx) > reachMm || Math.Abs(dz) > reachMm) return false;
        long r = Root(dx * dx + dz * dz);
        long a, sector = One;
        if (RunsIn)
        {
            long along = (dx * wayXQ + dz * wayZQ) >> Q;
            long across = Math.Abs(dx * wayZQ - dz * wayXQ) >> Q;
            sector = Sector(along, across);
            if (sector == 0) return false;
            long bent = Root(along * along + bendMm * bendMm);
            a = startMm - along * r / Math.Max(1L, bent);
        }
        else a = r - startMm;
        long off = a - AlongMm(t);
        if (off <= -halfWidthMm || off >= halfWidthMm) return false;
        long ring = (One + Cos((uint)((off << 31) / halfWidthMm))) >> 1;
        long within = Within(a * 1000 - phaseNmPerMilliTick * t / 1000 - peakPhaseUm);
        crest = Cos((uint)((within << 32) / lengthUm));
        amplitude = CrestUm(t) * ring >> Q;
        if (RunsIn) amplitude = amplitude * sector >> Q;
        return true;
    }

    long Within(long um)
    {
        long within = um % lengthUm;
        return within < 0 ? within + lengthUm : within;
    }

    long Sector(long along, long across)
    {
        long spread = Math.Abs(along) * tanQ >> Q;
        long width = Root(spread * spread + waistMm * waistMm);
        long share = (across << Q) / Math.Max(1L, width);
        if (share >= One) return 0;
        if (share <= taperFromQ) return One;
        long past = ((share - taperFromQ) << Q) / Math.Max(1L, One - taperFromQ);
        return (One + Cos((uint)(past << 1))) >> 1;
    }

    static long TanQ(double degrees)
    {
        uint turns = (uint)Math.Round(Math.Max(0.0, Math.Min(degrees, 89.0)) / 360.0 * 4294967296.0);
        long cos = Cos(turns), sin = Cos((1u << 30) - turns);
        return (sin << Q) / Math.Max(1L, cos);
    }

    long AlongMm(long milliTicks) => groupNmPerMilliTick * milliTicks / 1_000_000;

    long MiddleMm(long milliTicks) => RunsIn ? Math.Abs(startMm - AlongMm(milliTicks)) : startMm + AlongMm(milliTicks);

    long CrestUm(long milliTicks)
    {
        long c = Unrisen(milliTicks);
        if (milliTicks >= riseMilliTicks) return c;
        long risen = (One - Cos((uint)((milliTicks << 31) / riseMilliTicks))) >> 1;
        return c * risen >> Q;
    }

    long Unrisen(long milliTicks)
    {
        long spread = Spread(MiddleMm(milliTicks));
        long fade = ExpDown((Math.Max(0L, milliTicks - fadeFromMilliTicks) << Q) / fadeMilliTicks);
        return (heightUm * spread >> Q) * fade >> Q;
    }

    long Spread(long r)
    {
        if (startMm <= 0) return One;
        if (r <= floorMm) r = floorMm;
        if (r == startMm) return One;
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
