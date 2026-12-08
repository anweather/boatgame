using System;

// Where a cast meteor is aimed (D41, D7: the look decides, no new button): the first point where the line of the look meets the sea's surface or the ground, whichever is nearer, walked out along the look in steps and found to a centimetre between the last step over the water and the first under it. The steps' sea heights are asked many at once (SeaAlong, a batch a few dozen steps long, growing as the walk goes on: B387), the centimetre's search one at a time. A look that meets neither within Farthest aims at nothing; one past the strike's reach still aims, and falls short (MeteorStrike.Landing).
public static class MeteorAim
{
    public const double Step = 0.5, Farthest = 400.0, Closely = 0.01;
    public const int FirstBatch = 64, MostSteps = (int)(Farthest / Step) + 1;

    public delegate void SeaAlong(double[] x, double[] z, int n, double[] heights);

    [ThreadStatic] static double[] xs, zs, heights;

    public static bool Point((double x, double y, double z) eyes, (double x, double y, double z) look, Func<double, double, double> seaAt, double groundAlong, out (double x, double y, double z) point, out bool onGround) =>
        Point(eyes, look, seaAt, (x, z, n, into) =>
        {
            for (int i = 0; i < n; i++) into[i] = seaAt(x[i], z[i]);
        }, groundAlong, out point, out onGround);

    public static bool Point((double x, double y, double z) eyes, (double x, double y, double z) look, Func<double, double, double> seaAt, SeaAlong seaAlong, double groundAlong, out (double x, double y, double z) point, out bool onGround)
    {
        double length = Math.Sqrt(look.x * look.x + look.y * look.y + look.z * look.z);
        point = default;
        onGround = false;
        if (length < 1e-9) return false;
        var way = (x: look.x / length, y: look.y / length, z: look.z / length);
        (double x, double y, double z) At(double s) => (eyes.x + way.x * s, eyes.y + way.y * s, eyes.z + way.z * s);
        double Over(double s)
        {
            var p = At(s);
            return p.y - seaAt(p.x, p.z);
        }
        double most = Math.Min(Farthest, double.IsNaN(groundAlong) ? Farthest : groundAlong);
        int steps = (int)Math.Floor((most + 1e-9) / Step);
        if (Over(0.0) > 0.0 && steps > 0)
        {
            xs ??= new double[MostSteps];
            zs ??= new double[MostSteps];
            heights ??= new double[MostSteps];
            int from = 1, batch = FirstBatch;
            while (from <= steps)
            {
                int n = Math.Min(batch, steps - from + 1);
                for (int i = 0; i < n; i++)
                {
                    var p = At((from + i) * Step);
                    xs[i] = p.x;
                    zs[i] = p.z;
                }
                seaAlong(xs, zs, n, heights);
                for (int i = 0; i < n; i++)
                {
                    double s = (from + i) * Step;
                    if (At(s).y - heights[i] > 0.0) continue;
                    double over = s - Step, under = s;
                    while (under - over > Closely)
                    {
                        double mid = (over + under) / 2.0;
                        if (Over(mid) > 0.0) over = mid;
                        else under = mid;
                    }
                    point = At(under);
                    return true;
                }
                from += n;
                batch *= 2;
            }
        }
        if (double.IsNaN(groundAlong) || groundAlong > Farthest) return false;
        point = At(groundAlong);
        onGround = true;
        return true;
    }
}
