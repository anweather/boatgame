using UnityEngine;

// The grown home island turned on before the scene loads when the run was started with -home-grown (C156), so the home plan is never kept in today's shape first; HomeAhead calls it first thing, before it begins the home.
public static class HomeGrownInPlay
{
    public static void Begin()
    {
        bool on = HomeGrownSwitch.On(System.Environment.GetCommandLineArgs());
        IslandWorld.Current.GrowHome(on);
        if (on) Debug.Log("ISLANDS the home island grown (-home-grown)");
    }
}
