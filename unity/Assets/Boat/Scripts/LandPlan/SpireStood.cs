using System.Collections.Generic;
using UnityEngine;

// An island of spires as the islands' world is handed it (brief 406): its ground, its middle on the sea, how far its square and its land go, how fine its grid is, how high its highest spire stands.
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
}
