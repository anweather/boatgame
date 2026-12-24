using UnityEngine;

// Where a game that opens away from home opens (the town in the caps' quay, -cap-town-start; any town's, -town-start; the bell over the city under the sea, -the-deep-start): who opens it there sets Eye before the scene loads and lets it go once the player stands there, and until then the islands are raised round it, not round the scene's own camera at home.
public static class StartPlace
{
    public const string Caps = "-cap-town", CapTownFlag = "-cap-town-start", Town = "-town", TownFlag = "-town-start", Deep = "-the-deep", DeepFlag = "-the-deep-start";
    public const string HillFlag = "-sleeping-hill", HillNear = "near", HillBeach = "beach", HillNearBeach = "near-beach";

    public static bool OnTheHillsBeach => CommandLine.After(HillFlag) is HillBeach or HillNearBeach;

    public static bool Away => CommandLine.Has(CapTownFlag) || CommandLine.Has(TownFlag) || CommandLine.Has(DarkPlaces.HollowFlag) || CommandLine.Has(DarkPlaces.WaysFlag) || OnTheHillsBeach;

    public static bool AnotherIsle => CommandLine.Has(Caps) || CommandLine.Has(Town);

    public static Vector2? Eye { get; set; }

    public static bool FairHeld { get; set; }
}
