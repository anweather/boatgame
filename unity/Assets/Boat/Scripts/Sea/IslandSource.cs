using System.Collections.Generic;
using UnityEngine;

// Where the islands come from when the island maker makes them (K02, D26, D33): a source of islands for a square of the map, and the ground an island takes from it, so the islands' plan answers every question with the made island's own heights, reef, rock and shore. With no source installed the plan's own squares are used, as before.
public interface IIslandSource
{
    void In(int worldSeed, int i, int j, List<IslandPlan> into);
}

public enum MadeLook
{
    Beach,
    Low,
    Mid,
    High,
    Cliff,
    Road,
    Lake,
    River,
    Field,
}

public interface IMadeGround
{
    float Shape(Vector2 local, out float coral, out float rock, out float ashore);

    Color Look(MadeLook look);

    Color LookAt(Vector2 local);

    float Peak { get; }
}
