// Whether a moment on the world's clock was passed between one look and the next (K43, K45): once, never for one long gone when a crew sails in or a save is loaded, however long a frame took.
public static class LegendMoment
{
    public const double LateMost = 2.0;

    public static bool Passed(double was, double now, double moment) => was < moment && moment <= now && now - moment <= LateMost;
}
