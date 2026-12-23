using UnityEngine;

// The grown home island turned on before the scene loads (C156; every run since C174 but one started with -home-today), so the home plan is never kept in today's shape first; and the starting cay made if asked (CaySwitch); HomeAhead calls it first thing, before it begins the home; leaving Play mode in the Editor puts a fresh islands' world back, as a script reload would, so the Editor's tests never see the home grown by a game played before them.
public static class HomeGrownInPlay
{
    public static void Begin()
    {
        bool on = HomeGrownSwitch.On(CommandLine.Given);
        IslandWorld.Current.GrowHome(on);
        if (IslandWorld.Current.MakeTheCay(CaySwitch.On(CommandLine.Given))) Debug.Log("ISLANDS the starting cay made (" + CaySwitch.Flag + ")");
        if (IslandWorld.Current.PlantHome(on && HomePlantedSwitch.On)) Debug.Log("ISLANDS the home island planted (-home-planted)");
        Debug.Log(on ? "ISLANDS the home island grown" : "ISLANDS today's home island (-home-today)");
    }

    public static void End() => IslandWorld.Use(new IslandWorld());

#if UNITY_EDITOR
    [UnityEditor.InitializeOnLoadMethod]
    static void EndWithPlay() => UnityEditor.EditorApplication.playModeStateChanged += AfterPlay;

    public static void AfterPlay(UnityEditor.PlayModeStateChange change)
    {
        if (change == UnityEditor.PlayModeStateChange.EnteredEditMode) End();
    }
#endif
}
