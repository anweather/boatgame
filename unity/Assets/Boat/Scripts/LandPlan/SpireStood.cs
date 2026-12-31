using System.Collections.Generic;
using UnityEngine;

// An island of spires as the islands' world is handed it (brief 406): its ground, its middle on the sea, how far its square and its land go, how fine its grid is, how high its highest spire stands. Whoever hands such islands in gives their circles too (middle and half width), from their places and sizes alone, so that a lane can keep off them with none of them made.
public sealed class SpireStood
{
    public int seed;
    public IMadeGround ground;
    public Vector2 centre;
    public float half, reach, step, peak, seenTo;
    public PlantedIsland planted;
    public KeptGround bare;
    public System.Func<List<KeptRound>> spared;
    public Vector3? lamp;
}

public interface ISpiresStood
{
    List<SpireStood> Stood(int worldSeed);

    IEnumerable<Vector3> Circles(int worldSeed);
}
