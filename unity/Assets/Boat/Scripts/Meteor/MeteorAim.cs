using System;

// Where a cast meteor is aimed (D41, D7: the look decides, no new button): the first point where the line of the look meets the sea's surface or the ground, whichever is nearer, walked out along the look in steps and found to a centimetre between the last step over the water and the first under it. A look that meets neither within Farthest aims at nothing; one past the strike's reach still aims, and falls short (MeteorStrike.Landing).
public static class MeteorAim
{
    public const double Step = 0.5, Farthest = 400.0, Closely = 0.01;

    public static bool Point((double x, double y, double z) eyes, (double x, double y, double z) look, Func<double, double, double> seaAt, double groundAlong, out (double x, double y, double z) point, out bool onGround)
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
        double before = 0.0;
        if (Over(0.0) > 0.0)
            for (double s = Step; s <= most + 1e-9; s += Step)
            {
                if (Over(s) <= 0.0)
                {
                    double over = before, under = s;
                    while (under - over > Closely)
                    {
                        double mid = (over + under) / 2.0;
                        if (Over(mid) > 0.0) over = mid;
                        else under = mid;
                    }
                    point = At(under);
                    return true;
                }
                before = s;
            }
        if (double.IsNaN(groundAlong) || groundAlong > Farthest) return false;
        point = At(groundAlong);
        onGround = true;
        return true;
    }
}
