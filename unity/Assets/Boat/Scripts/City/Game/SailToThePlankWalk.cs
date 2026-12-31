using UnityEngine;

// The ship put to sea before the cliff with a plank walk that lies nearest home (703): the Debug page's row "Sail to the plank walk", there only with -plank-walks and -old-land; -plank-walk-start puts one there as the game starts, in front of the foot of its stair, the thin line on the great wall ahead.
public sealed class SailToThePlankWalk : SailToAnIsland
{
    public const int Rows = 175;
    public const string StartFlag = "-plank-walk-start";

    static bool Has => PlankPlaces.On && IslandWorld.Current.OldLand;

    protected override bool Starts => CommandLine.Has(StartFlag);
    protected override string Told => "SAIL TO THE PLANK WALK";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void PlaceRows()
    {
        if (Has) PlaceRow<SailToThePlankWalk>(Rows, "Sail to the plank walk");
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (Has) Stand<SailToThePlankWalk>("Sail to the plank walk");
    }

    protected override (Vector3 at, float bearing)? Lies(int worldSeed) => PlankPlaces.Before(worldSeed) is { } lies ? (new Vector3(lies.at.x, 0f, lies.at.y), lies.bearing) : null;
}
