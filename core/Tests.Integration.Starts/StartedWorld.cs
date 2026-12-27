// One world as a game of it starts, made by the calls the game makes: the home island, its village with its people and their animals on a day under that world's own sky.
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public sealed class StartedWorld
{
    static readonly PeopleRows rows = new(Text("people.txt"), Text("parts.txt"));
    static readonly Dictionary<string, PersonFrame> frames = PersonFrame.Read(Text("bodies.txt"));

    public readonly int seed;
    public readonly IslandPlan home;
    public readonly HomeVillagePlan plan;

    public StartedWorld(int seed)
    {
        this.seed = seed;
        home = IslandPlan.Home(seed);
        plan = HomeVillageLaid.PlanOf(home);
    }

    static string Text(string file)
    {
        var d = new DirectoryInfo(System.AppContext.BaseDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People"))) d = d.Parent;
        return File.ReadAllText(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People", file));
    }

    public DaySky Sky(int day) => TalkTowns.SkyOf(seed, World.Of(plan.site.middle), day, TalkSettings.Default, Pace.Settings);

    public HomeVillageAlive Alive(int day, DaySky sky = null) => HomeVillageAlive.Of(home, rows, frames, day, sky ?? (VillageDay.On ? VillageDay.Dry(Sky(day)) : Sky(day)));
}
