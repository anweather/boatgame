using System;

// A strike's ring wave (RingWave, D41) as water added to the sea on the world's clock: its height where a hull asks (the ring's own whole-number sums, the chemistry's tick being the world's seconds times its ticks a second), its water's motion (up and down as the surface moves, and outward with a crest as a deep-water wave's water moves, its speed 2 pi over the period times the height), and the few numbers the sea's shader draws it by, worked out in double from the ring's own speeds.
public sealed class RingRise
{
    public const double Moment = 0.05;

    public readonly RingWave Wave;
    readonly double frequency;

    public RingRise(RingWave wave)
    {
        Wave = wave;
        frequency = 2.0 * Math.PI / wave.Period;
    }

    public double TickAt(double world) => world * Wave.TicksPerSecond;

    public bool Over(double world) => Wave.Over((long)Math.Floor(TickAt(world)));

    public bool Started(double world) => TickAt(world) >= Wave.StartTick;

    public double HeightAt(double x, double z, double world) => Wave.HeightAt(x, z, TickAt(world));

    public (double x, double y, double z) FlowAt(double x, double z, double world)
    {
        double h = HeightAt(x, z, world);
        double up = (HeightAt(x, z, world + Moment) - HeightAt(x, z, world - Moment)) / (2.0 * Moment);
        double dx = x - Wave.X, dz = z - Wave.Z;
        double r = Math.Sqrt(dx * dx + dz * dz);
        if (r < 1e-6) return (0.0, up, 0.0);
        double outward = frequency * h;
        return (outward * dx / r, up, outward * dz / r);
    }

    public double SecondsIn(double world) => (TickAt(world) - Wave.StartTick) / Wave.TicksPerSecond;

    public double CrestHeightAt(double world)
    {
        double seconds = Math.Max(0.0, SecondsIn(world));
        double middle = Wave.StartRadius + Wave.GroupSpeed * seconds;
        double spread = middle > Wave.StartRadius && Wave.StartRadius > 0 ? Math.Sqrt(Wave.StartRadius / middle) : 1.0;
        return Wave.Height * spread * Math.Exp(-seconds / Wave.FadeSeconds);
    }

    public bool Drawn(double world, out (double x, double z, double middle, double halfWidth) place, out (double height, double perMetre, double shift) crests)
    {
        double seconds = SecondsIn(world);
        place = (Wave.X, Wave.Z, Wave.StartRadius + Wave.GroupSpeed * Math.Max(0.0, seconds), Wave.RingWidth / 2.0);
        double shift = (Wave.StartRadius + Wave.PhaseSpeed * Math.Max(0.0, seconds)) % Wave.Length;
        crests = (CrestHeightAt(world), 2.0 * Math.PI / Wave.Length, shift);
        return seconds >= 0.0 && !Over(world);
    }
}
