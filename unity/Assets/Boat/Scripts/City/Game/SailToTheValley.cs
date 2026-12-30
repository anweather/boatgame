using UnityEngine;

// The ship put to sea before the mouth of the valley isle's river (#1756): the Debug page's row "Sail to the Valley Island", there only with -river-to-follow or -worn-valley; -valley-start opens the game so.
public sealed class SailToTheValley : SailToAnIsland
{
    public const int Rows = 172;
    public const float Least = 90f;
    public const string StartFlag = "-valley-start";

    static bool New => RiverSwitch.OnIn(CommandLine.Given) || WornValleySwitch.OnIn(CommandLine.Given);

    protected override bool Starts => CommandLine.Has(StartFlag);
    protected override string Told => "SAIL TO THE VALLEY";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void PlaceRows()
    {
        if (New) PlaceRow<SailToTheValley>(Rows, "Sail to the Valley Island");
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (New) Stand<SailToTheValley>("Sail to the Valley Island");
    }

    public static (Vector2 at, float bearing)? Before(IslandPlan valley) => valley == null ? null : OffAShore.Of(valley.Height, valley.centre + ValleyRiver.Mouth, Least);

    protected override (Vector3 at, float bearing)? Lies(int worldSeed) => Before(IslandPlan.Valley(worldSeed)) is { } lies ? (new Vector3(lies.at.x, 0f, lies.at.y), lies.bearing) : null;
}
