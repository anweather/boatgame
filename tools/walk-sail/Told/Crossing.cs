using System;
using System.IO;
using System.Text.Json;
using UnityEngine;

// The first trip as the game plans it, told in numbers: the cay and the home village in the world, the bay the raft lies in, the head of the dock, and the breeze and swell of the starting wind.
public static class Crossing
{
    public static int Tell(string to)
    {
        PlanFacesFilled.Fill();
        IslandPlan.FocusSeed = QuickRun.Seed;
        var world = new IslandWorld(new IslandOptions(homeGrown: true, cayMade: true));
        IslandWorld.Use(world);
        var wreck = world.Wreck(QuickRun.Seed);
        var home = world.Home(QuickRun.Seed);
        var w = QuickRun.FirstTripWind(QuickRun.TourClock, double.NaN);
        var start = wreck.dockFrom;
        var steering = WeatherCells.Steering(QuickRun.Seed);
        float yaw = Mathf.Atan2(wreck.villageWay.x, wreck.villageWay.y) * Mathf.Rad2Deg;
        File.WriteAllText(to, JsonSerializer.Serialize(new
        {
            told = new[] { QuickRun.Seed, w.windStrength, w.gusts, w.windToward.x, w.windToward.y, w.swellHeight, w.swellLength, w.swellToward.x, w.swellToward.y, (float)QuickRun.TourClock, start.x, start.y, yaw, steering.x, steering.y },
            cay = new { at = new[] { wreck.centre.x, wreck.centre.y }, ahead = new[] { wreck.cay.ahead.x, wreck.cay.ahead.y } },
            home = new { at = new[] { home.centre.x, home.centre.y }, half = home.half, dockHead = new[] { home.DockHead.x, home.DockHead.y }, dockFrom = new[] { home.dockFrom.x, home.dockFrom.y }, seaWay = new[] { home.villageWay.x, home.villageWay.y } },
            way = (home.DockHead - start).magnitude,
        }));
        Console.WriteLine(File.ReadAllText(to));
        return 0;
    }
}
