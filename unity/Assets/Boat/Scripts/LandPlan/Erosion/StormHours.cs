using System;

// How high a stream ran in each minute of the world's clock (#1770), from the water RunOff says comes down it: a whole number from 0 to 16, so that everybody's storm is the same steps of StormGround. All of it follows from the clock and the weather's past; four bits a step are what a host would send to be sure of it.
public static class StormHours
{
    public const double Every = 60.0;
    public const int Highest = 16, Digs = 7;

    public static long SlotOf(double now) => (long)Math.Floor(now / Every);

    public static int Ran(Catchment of, Func<double, float> weather, long slot)
    {
        double now = (slot + 1) * Every;
        return High(RunOff.Flow(of, RainPast.At(now, weather), now), of.drains);
    }

    public static int High(double flow, double drains)
    {
        double full = drains * RunOff.PerMetre;
        return (int)Math.Max(0.0, Math.Min(Highest, Math.Floor(Highest * Math.Pow(Math.Max(0.0, flow / full), 0.6) + 0.5)));
    }

    public static bool Cuts(int high) => high >= Digs;

    public static int Flood(int high) => high * StormGround.Full / Highest;
}
