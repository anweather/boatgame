using System;

// How the wind blows where one stands, from the shape of the place and nothing chosen by hand: whoever knows the shape hands over how far it is to anything solid from a point along a way (reach), and where the wind comes from; out come its speed at the ears as a share of the open wind's, how open it is to the wind, how much it is squeezed between two walls, and how much round one's feet is a drop. In the lee of a wall it is nearly still, on an open edge it comes up over the brink, between two pinnacles it runs. Plain sums, the same on every machine and on the walk page (tools/walk-code).
public struct WindStood
{
    public double speed, open, squeezed, over;
}

public static class WindByShape
{
    public const float Lee = 45f, Flank = 24f, Behind = 9f, Deep = 40f, Brink = 3f, Least = 0.07f, Runs = 0.75f, Lifts = 0.35f, Stops = 0.5f, LowSees = 0.62f, LowUp = 0.06f, HighUp = 0.5f;
    static readonly double[] fan = { -0.7, -0.35, 0.0, 0.35, 0.7 }, sides = { -0.3, 0.0, 0.3 };

    static double Eased(double v)
    {
        double c = Math.Max(0.0, Math.Min(1.0, v));
        return c * c * (3.0 - 2.0 * c);
    }

    static double[] Way(double[] from, double turned, double up)
    {
        double s = Math.Sin(turned), c = Math.Cos(turned), flat = Math.Cos(up);
        return new[] { (from[0] * c + from[2] * s) * flat, Math.Sin(up), (from[2] * c - from[0] * s) * flat };
    }

    static double Clear(double[] ear, double[] way, double most, Func<double[], double[], double, double> reach) => Math.Min(most, reach(ear, way, most)) / most;

    static double Walled(double[] ear, double[] from, double turned, Func<double[], double[], double, double> reach)
    {
        double sum = 0.0;
        foreach (double off in sides) sum += 1.0 - Clear(ear, Way(from, turned + off, 0.0), Flank, reach);
        return Eased(sum / sides.Length * 1.5);
    }

    static double Drop(double[] ear, double[] way, Func<double[], double[], double, double> reach)
    {
        if (reach(ear, way, Brink) < Brink) return 0.0;
        double[] beyond = { ear[0] + way[0] * Brink, ear[1] + way[1] * Brink, ear[2] + way[2] * Brink };
        return Eased(Clear(beyond, new[] { 0.0, -1.0, 0.0 }, Deep, reach));
    }

    public static WindStood At(double[] ear, double[] from, Func<double[], double[], double, double> reach)
    {
        double low = 0.0, high = 0.0, whole = 0.0;
        foreach (double turned in fan)
        {
            double counts = Math.Cos(turned);
            low += counts * Eased(Clear(ear, Way(from, turned, LowUp), Lee, reach));
            high += counts * Eased(Clear(ear, Way(from, turned, HighUp), Lee, reach));
            whole += counts;
        }
        double open = (low * LowSees + high * (1.0 - LowSees)) / whole, away = Clear(ear, Way(from, Math.PI, LowUp), Behind, reach);
        double squeezed = Math.Sqrt(Walled(ear, from, 0.5 * Math.PI, reach) * Walled(ear, from, -0.5 * Math.PI, reach)) * open * Eased(away);
        double before = Drop(ear, Way(from, 0.0, 0.0), reach), over = before;
        for (int k = 1; k < 4; k++) over += Drop(ear, Way(from, k * 0.5 * Math.PI, 0.0), reach);
        return new WindStood
        {
            open = open, squeezed = squeezed, over = over / 4.0,
            speed = (Least + (1.0 - Least) * open) * (1.0 + Runs * squeezed) * (1.0 + Lifts * before * open) * (1.0 - Stops * (1.0 - away) * open),
        };
    }
}
