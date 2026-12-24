using UnityEngine;

// What the islands one starts among are made with when asked, set before the scene loads so that none is kept in another shape first: the starting cay made (CaySwitch), the home island planted (HomePlantedSwitch). HomeAhead calls it first thing, before it begins the home; IslandsAfterPlay puts a fresh islands' world back.
public static class IslandsAsked
{
    public static void Begin()
    {
        if (IslandWorld.Current.MakeTheCay(CaySwitch.On(CommandLine.Given))) Debug.Log("ISLANDS the starting cay made (" + CaySwitch.Flag + ")");
        if (IslandWorld.Current.PlantHome(HomePlantedSwitch.On)) Debug.Log("ISLANDS the home island planted (-home-planted)");
    }
}
