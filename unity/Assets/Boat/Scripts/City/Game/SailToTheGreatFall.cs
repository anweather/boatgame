using UnityEngine;

// The ship put to sea before the shore from which the path goes up to the great fall one can walk behind (634): the Debug page's row "Sail to the great fall", there only with -great-fall, -torn-falls and -river-to-follow; -great-fall-start opens the game so. A world that has no such fall says so in the log. The island's own shape from afar is worked out before the ship is put there (688), so what one first sees is that island and not the round hill any island is until somebody has made it.
public sealed class SailToTheGreatFall : SailToAnIsland
{
    public const int Rows = 174;
    public const float Least = 90f;
    public const string StartFlag = "-great-fall-start";

    static bool Has => IslandWorld.Current.GreatFalls && IslandWorld.Current.TornFalls && RiverSwitch.OnIn(CommandLine.Given);

    protected override bool Starts => CommandLine.Has(StartFlag);
    protected override string Told => "SAIL TO THE GREAT FALL";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void PlaceRows()
    {
        if (Has) PlaceRow<SailToTheGreatFall>(Rows, "Sail to the great fall");
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (Has) Stand<SailToTheGreatFall>("Sail to the great fall");
    }

    protected override (Vector3 at, float bearing)? Lies(int worldSeed)
    {
        if (IslandPlan.Source is not MadeIslands made || GreatFallSite.Before(made, worldSeed, Least) is not { } lies) return null;
        if (made.StandsAhead(worldSeed, GreatFallSite.KeyOf(made, worldSeed)) is { } plan) IslandFar.For(new IslandSeen(plan), worldSeed);
        return (new Vector3(lies.at.x, 0f, lies.at.y), lies.bearing);
    }

    protected override void SeenThere(int worldSeed)
    {
        if (IslandPlan.Source is MadeIslands made) made.ArrivedAt(worldSeed, GreatFallSite.KeyOf(made, worldSeed));
    }
}
