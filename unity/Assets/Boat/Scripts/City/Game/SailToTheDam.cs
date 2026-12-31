using UnityEngine;

// The ship put to sea off the beach of the island with the dam (702): the Debug page's row "Sail to the dam and its lake", there only with -dam-isle; -dam-start opens the game so. The cleft lies ahead, the wall across it.
public sealed class SailToTheDam : SailToAnIsland
{
    public const int Rows = 175;

    protected override bool Starts => DamSwitch.Starts;
    protected override string Told => "SAIL TO THE DAM";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void PlaceRows()
    {
        if (DamSwitch.On) PlaceRow<SailToTheDam>(Rows, "Sail to the dam and its lake");
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (DamSwitch.On) Stand<SailToTheDam>("Sail to the dam");
    }

    protected override (Vector3 at, float bearing)? Lies(int worldSeed)
    {
        if (DamStandsIn.Of(IslandWorld.Current, worldSeed) is not { } centre) return null;
        return (DamStandsIn.BeachInWorld(centre), DamStandsIn.ToTheWall);
    }
}
