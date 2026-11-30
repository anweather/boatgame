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
    Sea,
}

public interface IMadeGround
{
    float Shape(Vector2 local, out float coral, out float rock, out float ashore);

    Color Look(MadeLook look);

    Color LookAt(Vector2 local);

    MadeLook GroundAt(Vector2 local);

    Color Stone(IslandRocks.Kind kind);

    float Peak { get; }
}

public static class MadeLooks
{
    public const float FarShade = 0.9f;

    public static bool Water(MadeLook look) => look == MadeLook.Lake || look == MadeLook.River;

    public static Color Drawn(IMadeGround ground, Vector2 local, out bool water)
    {
        var look = ground.GroundAt(local);
        water = Water(look);
        var c = ground.Look(look).linear;
        c.a = look == MadeLook.Sea ? 0f : 1f;
        return c;
    }

    public static Color Far(IMadeGround ground, Vector2 local, float mottle = 1f)
    {
        var c = ground.Look(ground.GroundAt(local)).linear * (FarShade * mottle);
        c.a = 1f;
        return c;
    }
}
