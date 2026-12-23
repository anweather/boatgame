using System.Collections.Generic;
using UnityEngine;

// The Evening Door handed to the islands' plan (#1625, D64), as the valley isle and the near isle are: its island file and its arch read from StreamingAssets/EveningDoor, its ground a made island's (MadeGround, so its sand, stone and greens are the island maker's looks), and what grows on it the island maker's growth. Nothing calls HandIn as the game loads until its arch can be drawn, for without it the way in would be a gap in the cliffs; its place, its fairway and its quiet water are kept clear only in a world it is handed to (IslandOptions.eveningDoor), so no other island moves until then. EndOf is the island the story ends on: this one, or in a game without its files the one the rule picks (NewHome).
public static class EveningDoorHanded
{
    public const string FolderName = "EveningDoor";

    public static EveningDoorIsle Read(string folder)
    {
        var file = IsleFileGround.Read(folder);
        return new EveningDoorIsle((x, z) => file.HeightAt(new Vector2(x, z)), (x, z) =>
        {
            file.Shape(new Vector2(x, z), out _, out _, out float ashore);
            return ashore;
        }, (x, z) => file.GroundAt(new Vector2(x, z)) == MadeLook.River, DoorArch.Read(folder));
    }

    public static MadeGround Ground(EveningDoorIsle isle)
    {
        var plan = new IslandPlan { half = EveningDoorPlace.Half };
        plan.GridPoints(out float step);
        return new MadeGround(isle.shape, EveningDoorPlace.Half, step);
    }

    public static MadeGround HandIn(IslandWorld world, EveningDoorIsle isle)
    {
        var ground = Ground(isle);
        world.EveningDoorGround = ground;
        world.Options = world.Options.WithEveningDoor(true);
        return ground;
    }

    public static NewHome EndOf(IslandWorld world, int worldSeed, EveningDoorIsle isle) => isle != null ? isle.Home(worldSeed) : NewHome.Of(worldSeed, world.HandMade(worldSeed));

    public static IslandGrowth Growth(EveningDoorIsle isle, int worldSeed, MadeGround ground = null) => IslandGrowth.For(isle.shape, null, worldSeed, WorldSites.WeatherFrom(worldSeed), ground ?? Ground(isle));
}
