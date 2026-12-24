using System.Collections.Generic;
using UnityEngine;

// The Evening Door handed to the islands' plan (#1625, D64), as the valley isle and the near isle are: its island file and its arch read from StreamingAssets/EveningDoor, its ground a made island's (MadeGround, so its sand, stone and greens are the island maker's looks), and what grows on it the island maker's growth. Without its rock nothing calls HandIn as the game loads, for without the arch the way in would be a gap in the cliffs; its rock (DoorRock, -evening-door-rock) gives the ground its heights beside the rock and draws the arch, and EveningDoorInPlay hands both in when it is asked for; its place, its fairway and its quiet water are kept clear only in a world it is handed to (IslandOptions.eveningDoor), so no other island moves until then. EndOf is the island the story ends on: this one, or in a game without its files the one the rule picks (NewHome).
public static class EveningDoorHanded
{
    public const string FolderName = "EveningDoor";

    public static EveningDoorIsle Read(string folder, DoorRock rock = null)
    {
        var file = IsleFileGround.Read(folder);
        var isle = new EveningDoorIsle((x, z) =>
        {
            float whole = file.HeightAt(new Vector2(x, z));
            if (rock == null || !rock.Ground(new Vector2(x, z), out float laid, out bool rocky)) return whole;
            return rocky ? Mathf.Min(laid, whole) : laid;
        }, (x, z) =>
        {
            file.Shape(new Vector2(x, z), out _, out _, out float ashore);
            return ashore;
        }, (x, z) => file.GroundAt(new Vector2(x, z)) == MadeLook.River || rock != null && DoorFall.ToPool(new Vector2(x, z)) < 0f, DoorArch.Read(folder));
        if (rock != null) isle.shape.kept.bare = p => !DoorFall.Grows(p);
        return isle;
    }

    public static MadeGround Ground(EveningDoorIsle isle)
    {
        var plan = new IslandPlan { half = EveningDoorPlace.Half };
        plan.GridPoints(out float step);
        return new MadeGround(isle.shape, EveningDoorPlace.Half, step);
    }

    public static MadeGround HandIn(IslandWorld world, EveningDoorIsle isle, DoorRock rock = null)
    {
        var ground = Ground(isle);
        DoorRockHanded.HandIn(ground, rock);
        FallingHanded.HandIn(ground, rock == null ? null : DoorFallWater.Place());
        world.EveningDoorGround = ground;
        world.Options = world.Options.WithEveningDoor(true);
        return ground;
    }

    public static NewHome EndOf(IslandWorld world, int worldSeed, EveningDoorIsle isle) => isle != null ? isle.Home(worldSeed) : NewHome.Of(worldSeed, world.HandMade(worldSeed));

    public static IslandGrowth Growth(EveningDoorIsle isle, int worldSeed, MadeGround ground = null) => IslandGrowth.For(isle.shape, null, worldSeed, WorldSites.WeatherFrom(worldSeed), ground ?? Ground(isle));
}
