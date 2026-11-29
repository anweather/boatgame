using System.Threading;
using UnityEngine;

// The island maker's islands put to sea before the scene loads (I07), when MadeIslandsSwitch says so, before anything asks IslandPlan.Near; with it off the plan's own islands, as always. A crew member's machine takes the host's switch when it joins (Switch, C77). An island made on the main thread holds that frame: each is logged with what asked for it.
public static class MadeIslandsInPlay
{
    public static bool On { get; private set; }
    public static int MainMade { get; private set; }

    static int main;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Begin()
    {
        main = Thread.CurrentThread.ManagedThreadId;
        On = MadeIslandsSwitch.On(System.Environment.GetCommandLineArgs(), Settings.MadeIslandsKept);
        MadeIslands.Making = null;
        if (On)
        {
            MadeIslands.Use(true);
            MadeIslands.Clock = () => GameClock.WorkerSeconds;
            MadeIslands.Making = Making;
            Debug.Log("ISLANDS made by the island maker");
        }
        else if (IslandPlan.Source is MadeIslands) MadeIslands.Stop();
    }

    public static void Switch(bool on)
    {
        if (On == on) return;
        On = on;
        if (on)
        {
            MadeIslands.Use(true);
            MadeIslands.Clock = () => GameClock.WorkerSeconds;
            MadeIslands.Making = Making;
        }
        else
        {
            MadeIslands.Making = null;
            MadeIslands.Stop();
        }
        IslandPlan.Changed();
        Debug.Log("ISLANDS " + (on ? "made by the island maker" : "the plan's own") + ", as the host has them");
    }

    static void Making(int key)
    {
        if (Thread.CurrentThread.ManagedThreadId != main) return;
        MainMade++;
        Debug.Log($"ISLAND {key} made on the main thread, asked by {AskedBy()}; {MainMade} so");
    }

    static string AskedBy()
    {
        foreach (var f in new System.Diagnostics.StackTrace().GetFrames())
        {
            var t = f.GetMethod()?.DeclaringType;
            if (t == null || t == typeof(MadeIslandsInPlay) || t == typeof(MadeIslands) || t == typeof(IslandPlan) || t.Namespace != null || t.Name.StartsWith("<")) continue;
            return t.Name + "." + f.GetMethod().Name;
        }
        return "?";
    }
}
