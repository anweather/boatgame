using System.Collections.Generic;

// The errands to the wreck of the crew's wall laid into the days after the great storm (-our-shelf, ShelfVisits.Goes, ShelfRules.Saves): once those days are laid (HomeStormLife), whoever is sent gets up from their work, goes the way that is left between what fell, takes the thing and lays it on the mat.
public static class ShelfAfterTheStorm
{
    public static void Through(HomeVillageAlive alive, HomeVillageAfter after, HomeStormDay hours)
    {
        HomeStormLife.Lay(alive, after, hours);
        Lay(alive, after, ShelfKept.Now.book?.Invoke());
    }

    public static void Lay(HomeVillageAlive alive, HomeVillageAfter after, ShelfBook book)
    {
        if (book == null || !book.down) return;
        var ways = new ShelfWays(p => HomeVillageAlive.Ground(alive.plan, p), after.Way);
        foreach (var errand in book.errands)
        {
            if (errand.day != alive.day || errand.job != ShelfJob.SavesIt) continue;
            var one = alive.life.people[errand.who];
            ShelfVisits.Goes(ways, one, errand, null);
            alive.life.Instead(one, new List<LiveStay>(one.stays));
        }
    }
}
