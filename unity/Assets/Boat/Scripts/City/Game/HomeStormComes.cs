using UnityEngine;

// Which storm the home village readies for (#1153), asked of the weather and never moved: an ordinary storm over home whose hour has begun or whose mending is not over (StormsAtHome, #1706); the great storm that ruins it once that is begun (RuiningStorm), all being shut before the first household sets out for the hill (HomeVillageRuin) and nothing put back after, for the ruin is what is left; else the next storm over the village (WeatherAhead.Storms), if its hour is begun or its mending not over. In seconds of a game day, as the people's day is. Looking ahead reads the weather many times over: ask it on a worker, once a game hour is enough.
public static class HomeStormComes
{
    public const double LooksAhead = 900.0, Step = 5.0;
    public const float SetsOutAfter = 15f;

    public static HomeStormDue Due(int seed, Vector2 village, double now, int day, PaceSettings pace, HomeVillageRuin ruin, bool boatOut, double behind = 0.0)
    {
        double begins = WeatherAhead.DayBegins(day, pace) - behind * pace.DaySeconds, clock = Storms.Clock(pace.Weather(now), pace);
        if (StormsAtHome.Nearest(seed, pace, clock, HomeStorm.Begins, HomeStorm.BackBy, out var front))
            return new HomeStormDue((float)(StormsAtHome.WorldOf(front.overheadAt, pace) - begins), front.Over, boatOut, false, true);
        if (RuiningStorm.Begun(pace) && now < RuiningStorm.PastAt(pace))
        {
            float first = 0f;
            foreach (var p in ruin.people)
                if (!p.late) first = Mathf.Min(first, p.leaves);
            double comes = RuiningStorm.OverheadAt(pace) + first - SetsOutAfter;
            return now < comes - HomeStorm.Begins ? null : new HomeStormDue((float)(comes - begins), (float)(RuiningStorm.PastAt(pace) - comes), false, true);
        }
        foreach (var s in WeatherAhead.Storms(seed, village, now - LooksAhead, LooksAhead * 2.0, pace, Step))
        {
            if (double.IsNaN(s.leaves) || now > s.leaves + HomeStorm.BackBy) continue;
            return now < s.arrives - HomeStorm.Begins ? null : new HomeStormDue((float)(s.arrives - begins), (float)(s.leaves - s.arrives), boatOut);
        }
        return null;
    }
}
