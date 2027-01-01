using UnityEngine;

// Where a game that opens away from home opens (the town in the caps' quay, -cap-town-start; any town's, -town-start; the bell over the city under the sea, -the-deep-start): who opens it there sets Eye before the scene loads and lets it go once the player stands there, and until then the islands are raised round it, not round the scene's own camera at home.
public static class StartPlace
{
    public const string Caps = "-cap-town", CapTownFlag = "-cap-town-start", Town = "-town", TownFlag = "-town-start", Deep = "-the-deep", DeepFlag = "-the-deep-start", PeakTown = "peak-hanging";

    public static bool OnTheHillsBeach => HillSwitch.OnTheBeach;

    public static bool Away => CommandLine.Has(CapTownFlag) || CommandLine.Has(TownFlag) || CommandLine.Has(CitySwitches.Hollow) || CommandLine.Has(CitySwitches.HollowWays) || OnTheHillsBeach;

    public static bool FarTowns => CommandLine.Has(CitySwitches.Hollow) || CommandLine.Has(Deep) || CommandLine.After(Town) == PeakTown;

    public static bool AnotherIsle => CommandLine.Has(Caps) || CommandLine.Has(Town);

    public static Vector2? Eye { get; set; }

    public static void Opens(Vector2? at) => Eye = at;

    public static bool FairHeld { get; set; }
}
