using UnityEngine;

// The grown home island turned on before the scene loads (C156; every run since C174 but one started with -home-today), so the home plan is never kept in today's shape first; HomeAhead calls it first thing, before it begins the home.
public static class HomeGrownInPlay
{
    public static void Begin()
    {
        bool on = HomeGrownSwitch.On(System.Environment.GetCommandLineArgs());
        IslandWorld.Current.GrowHome(on);
        Debug.Log(on ? "ISLANDS the home island grown" : "ISLANDS today's home island (-home-today)");
    }
}
