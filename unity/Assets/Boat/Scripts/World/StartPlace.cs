using UnityEngine;

// Where a game that opens away from home opens (the town in the caps' quay, -cap-town-start), and what then waits: who opens it there sets Eye before the scene loads and lets it go once the player stands there, and until then the islands are raised round it, not round the scene's own camera at home; Away says it opened so, for what every other start does for home before the scene loads (HomeAhead, ValleyIsleInPlay do it beside the loading); FairHeld that its sky is a fair one held, with no weather of the seed's to look ahead in.
public static class StartPlace
{
    public const string CapTownFlag = "-cap-town-start";

    public static bool Away => CommandLine.Has(CapTownFlag);

    public static Vector2? Eye { get; set; }

    public static bool FairHeld { get; set; }
}
