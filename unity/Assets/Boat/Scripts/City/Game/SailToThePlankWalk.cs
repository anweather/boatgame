using System.Collections;
using UnityEngine;

// The ship put to sea before the cliff with a plank walk that lies nearest home (703): the Debug page's row "Sail to the plank walk", there only with -plank-walks and -old-land; -plank-walk-start puts one there as the game starts and then ashore, on the landing at the foot of its stair as soon as the island stands, the ship lying off.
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

    const float StandsWithin = 120f;

    protected override IEnumerator There()
    {
        if (!Starts) yield break;
        float until = GameClock.RealFrameTime + StandsWithin;
        while (GameClock.RealFrameTime < until)
        {
            if (PlankWalkStep.Foot(out var at, out float facing))
            {
                LandCrew.Mine?.Strand(at, facing);
                yield break;
            }
            yield return null;
        }
        Debug.LogError($"{Told}: the island did not stand within {StandsWithin} s");
    }

    protected override (Vector3 at, float bearing)? Lies(int worldSeed) => PlankPlaces.Before(worldSeed) is { } lies ? (new Vector3(lies.at.x, 0f, lies.at.y), lies.bearing) : null;
}
