using System;
using System.Collections.Generic;

// A great storm's rogue waves (B163; the user, X03): the sea is cut into squares Cell across and times Slot long, and the seed alone says which square and time holds one, where in it and when (D2); one comes only where the sea then is a great storm's, and is a wave group (WaveGroup.Rogue) that rises Start lengths upwind of its place, runs in down the wind, peaks there about twice the sea's significant height from trough to crest, and runs out, fading. How long and high it is follows the sea's significant height; its way is the wind's.
public static class StormRogues
{
    public const double Cell = 2000.0, Slot = 600.0, Share = 0.5;
    public const double GreatFrom = 4.9;
    public const double CleanShare = 0.45, CrossedShare = 1.0, CrossedFrom = 0.1, CrossedFull = 0.25;
    public const double HeightShare = 0.9, LengthPerHs = 16.0, LeastLength = 60.0, MostLength = 260.0;
    public const double Start = 3.5, FocusShare = 0.5, WaistShare = 3.2, BendShare = 0.1, FrontShare = 0.22;
    public const double SectorDegrees = 24.0, TaperDegrees = 6.0, RiseSeconds = 8.0, FadeSeconds = 90.0, EndsBelow = 0.05, BreaksOver = 0.45, RingLengths = 1.0;

    public readonly struct Rogue
    {
        public readonly long I, J, N;
        public readonly double X, Z, Time;

        public Rogue(long i, long j, long n, double x, double z, double time)
        {
            I = i;
            J = j;
            N = n;
            X = x;
            Z = z;
            Time = time;
        }

        public long Key => unchecked(I * 73856093L ^ J * 19349663L ^ N * 83492791L);
    }

    public static bool In(int seed, long i, long j, long n, out Rogue rogue) => Comes(seed, i, j, n, out rogue) < Share;

    public static double Comes(int seed, long i, long j, long n, out Rogue rogue)
    {
        ulong h = Mix((ulong)(uint)seed ^ Mix((ulong)i * 0x9E3779B97F4A7C15UL ^ Mix((ulong)j * 0xC2B2AE3D27D4EB4FUL ^ Mix((ulong)n + 0x165667B19E3779F9UL))));
        double comes = Unit(h), x = Unit(Mix(h + 1)), z = Unit(Mix(h + 2)), t = Unit(Mix(h + 3));
        rogue = new Rogue(i, j, n, (i + x) * Cell, (j + z) * Cell, (n + t) * Slot);
        return comes;
    }

    public static double ShareWhere(double crossed) => ShareWhere(crossed, CleanShare);

    public static double ShareWhere(double crossed, double clean) =>
        crossed <= CrossedFrom ? clean : crossed >= CrossedFull ? CrossedShare : clean + (CrossedShare - clean) * (crossed - CrossedFrom) / (CrossedFull - CrossedFrom);

    public static void NearCrossed(int seed, double x, double z, double reach, double from, double to, Func<Rogue, double> crossed, List<Rogue> into)
    {
        into.Clear();
        long i0 = (long)Math.Floor((x - reach) / Cell), i1 = (long)Math.Floor((x + reach) / Cell);
        long j0 = (long)Math.Floor((z - reach) / Cell), j1 = (long)Math.Floor((z + reach) / Cell);
        long n0 = (long)Math.Floor(from / Slot), n1 = (long)Math.Floor(to / Slot);
        for (long n = n0; n <= n1; n++)
            for (long j = j0; j <= j1; j++)
                for (long i = i0; i <= i1; i++)
                {
                    double comes = Comes(seed, i, j, n, out var r);
                    if (comes >= CrossedShare) continue;
                    if (r.Time < from || r.Time >= to) continue;
                    double dx = r.X - x, dz = r.Z - z;
                    if (dx * dx + dz * dz > reach * reach) continue;
                    if (comes < ShareWhere(crossed(r))) into.Add(r);
                }
    }

    public static void Near(int seed, double x, double z, double reach, double from, double to, List<Rogue> into)
    {
        into.Clear();
        long i0 = (long)Math.Floor((x - reach) / Cell), i1 = (long)Math.Floor((x + reach) / Cell);
        long j0 = (long)Math.Floor((z - reach) / Cell), j1 = (long)Math.Floor((z + reach) / Cell);
        long n0 = (long)Math.Floor(from / Slot), n1 = (long)Math.Floor(to / Slot);
        for (long n = n0; n <= n1; n++)
            for (long j = j0; j <= j1; j++)
                for (long i = i0; i <= i1; i++)
                {
                    if (!In(seed, i, j, n, out var r)) continue;
                    if (r.Time < from || r.Time >= to) continue;
                    double dx = r.X - x, dz = r.Z - z;
                    if (dx * dx + dz * dz > reach * reach) continue;
                    into.Add(r);
                }
    }

    public static double PerHour(double within) => Share * Math.PI * within * within / (Cell * Cell) * 3600.0 / Slot;

    public static double Length(double hs) => Math.Max(LeastLength, Math.Min(MostLength, LengthPerHs * hs));

    public static double Height(double hs) => HeightShare * hs;

    public static double SecondsToPeak(double hs) => Start * Length(hs) / (0.5 * Math.Sqrt(WaveGroup.Gravity * Length(hs) / (2.0 * Math.PI)));

    public static WaveGroup Of(Rogue r, double windX, double windZ, double hs, int ticksPerSecond) =>
        At(r.X, r.Z, RisesAt(r, ticksPerSecond), windX, windZ, hs, ticksPerSecond);

    public static long RisesAt(Rogue r, int ticksPerSecond) => (long)Math.Floor(r.Time * ticksPerSecond);

    public static WaveGroup At(double x, double z, long risesAt, double windX, double windZ, double hs, int ticksPerSecond)
    {
        double length = Length(hs);
        var focusing = new WaveGroup.Focusing(-windX, -windZ, SectorDegrees, TaperDegrees, FocusShare * length, RiseSeconds, BreaksOver, FrontShare, BendShare * length, WaistShare * length);
        return WaveGroup.Rogue(x, z, risesAt, ticksPerSecond, Height(hs), length, Start * length, RingLengths, FadeSeconds, EndsBelow, focusing);
    }

    static double Unit(ulong h) => (h >> 11) * (1.0 / (1UL << 53));

    static ulong Mix(ulong z)
    {
        unchecked
        {
            z += 0x9E3779B97F4A7C15UL;
            z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
            z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
            return z ^ (z >> 31);
        }
    }
}
