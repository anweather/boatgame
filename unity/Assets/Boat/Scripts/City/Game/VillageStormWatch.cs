using UnityEngine;

// Which storm the home village readies for in play (-village-weather; HomeStormComes): asked now and then on a worker, with the ruin the great storm makes of it (the one shown, -storm-over-home, as soon as it is worked out, else one of its own), and whether a boat is out for whom somebody waits on the dock.
public static class VillageStormWatch
{
    public const float Out = 70f, OutMost = 6000f;

    public static HomeStormDue Due(int seed, int day, double now, PaceSettings pace, bool boatOut, HomeVillageRuin great)
    {
        if (StormOverHome.On && RuiningStorm.Begun(pace) && now >= RuiningStorm.BegunAt(pace) && great == null) return null;
        var plan = HomeVillageLaid.PlanOf(IslandPlan.Home(seed));
        var ruin = great ?? (RuiningStorm.Begun(pace) ? HomeVillageRuin.Of(plan, new HomeRuinStorm { way = RuiningStorm.Way(seed), wind = RuiningStorm.WindSpeed, shape = RuiningStorm.ShapeOf(pace) }) : null);
        return HomeStormComes.Due(seed, World.Of(plan.site.middle), now, day, pace, ruin, boatOut, SlowSun.Now.behind);
    }

    public static bool BoatOut(LiveVillage village)
    {
        if (village is not HomeVillageAlive home) return false;
        var head = home.plan.site.DockHead;
        foreach (var b in new Component[] { CityBoats.Raft, OwnRafts.TheShip })
            if (b != null && b is not Boat { Stowed: true } && new Vector2(b.transform.position.x - head.x, b.transform.position.z - head.y).magnitude is > Out and < OutMost) return true;
        return false;
    }
}
