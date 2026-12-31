// One world as a game of it starts, made by the calls the game makes: the home island and the island one wakes on, the home village with its people and their animals on a day under that world's own sky, and the near village's people. Each stands in an islands' world of its own, so many are made at once; Friend is the same world made again in the one the process shares, as another machine has it.
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public sealed class StartedWorld
{
    public static readonly PeopleRows rows = new(Text("people.txt"), Text("parts.txt"));
    public static readonly Dictionary<string, PersonFrame> frames = PersonFrame.Read(Text("bodies.txt"));

    public readonly int seed;
    public readonly IslandPlan home, wreck;
    public readonly HomeVillagePlan plan;

    public StartedWorld(int seed) : this(seed, AsAPlayerStarts.Tell(new IslandWorld())) { }

    StartedWorld(int seed, IslandWorld world)
    {
        this.seed = seed;
        home = world.Home(seed);
        wreck = world.Wreck(seed);
        plan = HomeVillageLaid.PlanOf(home);
    }

    public StartedWorld Friend() => new(seed, IslandWorld.Current);

    static string Text(string file)
    {
        var d = new DirectoryInfo(System.AppContext.BaseDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People"))) d = d.Parent;
        return File.ReadAllText(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People", file));
    }

    public DaySky Sky(int day) => TalkTowns.SkyOf(seed, World.Of(plan.site.middle), day, TalkSettings.Default, Pace.Settings);

    public HomeVillageAlive Alive(int day, DaySky sky = null) => HomeVillageAlive.Of(home, rows, frames, day, sky ?? (VillageDay.On ? VillageDay.Dry(Sky(day)) : Sky(day)));

    HomeVillageAlive fairDay;

    public HomeVillageAlive FairDay => fairDay ??= Alive(EveryWorldStartsTests.Day, DaySky.Fair());

    public void Weathered(HomeVillageAlive alive, int day)
    {
        if (VillageDay.On) VillageDay.Lay(alive, VillageSky.Of(seed, World.Of(alive.middle), day, TalkSettings.Default, Pace.Settings), alive.WaysGround());
        alive.NightLaid();
    }

    public NearVillageAlive NearVillage(int day) => new(AsAPlayerStarts.Near.Plan, IslandPlan.NearIsleCentre, rows, frames, (float)(TalkSettings.Default.daySeconds / 24.0), day, DaySky.Fair(), seed);
}
