using UnityEngine;

// The ship put to sea before the castle island's red sea gate (#1823): the Debug page's row "Sail to the castle island", there only with -castle-isle; -castle-start opens the game so. The gate stands ahead, on the line to the mountain's shrine.
public sealed class SailToTheCastle : SailToAnIsland
{
    public const int Rows = 170;

    protected override bool Starts => CastleIsleSwitch.Starts;
    protected override string Told => "SAIL TO THE CASTLE";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void PlaceRows()
    {
        if (CastleIsleSwitch.On) PlaceRow<SailToTheCastle>(Rows, "Sail to the castle island");
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (CastleIsleSwitch.On) Stand<SailToTheCastle>("Sail to the castle");
    }

    protected override (Vector3 at, float bearing)? Lies(int worldSeed)
    {
        if (CastleStandsIn.Of(IslandWorld.Current, worldSeed) is not { } place) return null;
        return (CastleStandsIn.GateInWorld(place), CastleStandsIn.ToTheGate);
    }
}
