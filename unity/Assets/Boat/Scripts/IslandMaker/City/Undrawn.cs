// What stands for a piece a city's kit does not have yet (C109): the magenta-and-black mark in the Editor, in the core's tests and with -undrawn, so that what still needs designing is seen at a glance; in a player's build nothing, neither drawn nor solid, its people in the nearest people's looks the game does have, and a stair, which a street needs, in the city's own footing stone. Marked is the one place that decides it; KitBuildings and KitStair ask it.
public static class Undrawn
{
    public const string Flag = "-undrawn";

#if UNITY_5_3_OR_NEWER && !UNITY_EDITOR
    public const bool APlayersBuild = true;
#else
    public const bool APlayersBuild = false;
#endif

    public static readonly bool Marked = MarkedIn(APlayersBuild, CommandLine.Given);

    public static bool MarkedIn(bool playersBuild, string[] given) => !playersBuild || System.Array.IndexOf(given, Flag) >= 0;
}
