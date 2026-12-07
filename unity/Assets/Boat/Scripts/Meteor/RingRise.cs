using System;

// A wave group on a ring (WaveGroup: a meteor's ring, D41, or a rogue wave, X23) as water added to the sea on the world's clock: its height where a hull asks (the group's own whole-number sums, the chemistry's tick being the world's seconds times its ticks a second), its water's motion (up and down as the surface moves, and along the way the crests run under a crest as a deep-water wave's water moves, its speed 2 pi over the period times the height: out from a meteor's ring, in toward a rogue's focus and on past it), how steep it stands, and the few numbers the sea's shader draws it by (a rogue's sector too), worked out from the group's own sums and speeds.
public sealed class RingRise
{
    public const double Moment = 0.05;

    public readonly WaveGroup Wave;
    readonly double frequency;

    public RingRise(WaveGroup wave)
    {
        Wave = wave;
        frequency = 2.0 * Math.PI / wave.Period;
    }

    public double TickAt(double world) => world * Wave.TicksPerSecond;

    public bool Over(double world) => Wave.Over((long)Math.Floor(TickAt(world)));

    public bool Started(double world) => TickAt(world) >= Wave.StartTick;

    public double HeightAt(double x, double z, double world) => Wave.HeightAt(x, z, TickAt(world));

    public double SteepnessAt(double x, double z, double world) => Wave.SteepnessAt(x, z, TickAt(world));

    public (double x, double y, double z) FlowAt(double x, double z, double world) => FlowAt(x, z, world, HeightAt(x, z, world));

    public (double x, double y, double z) FlowAt(double x, double z, double world, double h)
    {
        double up = (HeightAt(x, z, world + Moment) - HeightAt(x, z, world - Moment)) / (2.0 * Moment);
        var (wx, wz) = Wave.WayAt(x, z);
        double along = frequency * h;
        return (along * wx, up, along * wz);
    }

    public (double x, double z) CrestVelocity => Wave.RunsIn ? (-Wave.Focus.WayX * Wave.PhaseSpeed, -Wave.Focus.WayZ * Wave.PhaseSpeed) : (0.0, 0.0);

    public double SecondsIn(double world) => (TickAt(world) - Wave.StartTick) / Wave.TicksPerSecond;

    public double CrestHeightAt(double world) => Wave.CrestHeightAt(TickAt(world));

    public bool Drawn(double world, out (double x, double z, double middle, double halfWidth) place, out (double height, double perMetre, double shift) crests) =>
        Drawn(world, out place, out crests, out _);

    public bool Drawn(double world, out (double x, double z, double middle, double halfWidth) place, out (double height, double perMetre, double shift) crests, out (double x, double z, double tan, double waist) way)
    {
        double tick = TickAt(world);
        place = (Wave.X, Wave.Z, Wave.MiddleAt(tick), Wave.RingWidth / 2.0);
        crests = (CrestHeightAt(world), 2.0 * Math.PI / Wave.Length, Wave.ShiftAt(tick));
        way = Wave.RunsIn ? (Wave.Focus.WayX, Wave.Focus.WayZ, Wave.TanOfSector, Wave.Focus.WaistWidth / 2.0) : (0.0, 0.0, 0.0, 0.0);
        return SecondsIn(world) >= 0.0 && !Over(world);
    }
}
