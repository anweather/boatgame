using System.IO;
using UnityEngine;

// The Evening Door handed to the islands' plan as the game loads (#1660), only when the game is started with -evening-door-rock: its island file and arch and its broken rock are read from StreamingAssets/EveningDoor before anything asks for an island (home is made ahead and the made islands put to sea in the step after, BeforeSceneLoad, with the world's options as they then stand) and set as the world's Evening Door, so it is raised, streamed and seen from far off as any island; with -new-home the island is told where the new village stands (NewHomeLaid); without the switch nothing is read and the Door stands in no world. How long it took is logged.
public static class EveningDoorInPlay
{
    public static string Folder => Path.Combine(Application.streamingAssetsPath, EveningDoorHanded.FolderName);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
    static void Begin()
    {
        if (!DoorRockSwitch.On(CommandLine.Given)) return;
        string folder = Folder;
        var world = IslandWorld.Current;
        world.ReadsTheEveningDoor(LowWork.First(() => HandIn(world, folder)));
    }

    static void HandIn(IslandWorld world, string folder)
    {
        double began = GameClock.WorkerSeconds;
        try
        {
            var rock = DoorRock.Read(folder);
            var seen = rock.FromAfar(() => DoorRock.Read(folder));
            var isle = EveningDoorHanded.Read(folder, seen);
            var ground = EveningDoorHanded.HandIn(world, isle, seen);
            if (NewHomeLaid.On) NewHomeLaid.HandIn(isle, ground);
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "EVENING DOOR handed in with its rock: {0} cubes, {1} loose stones, read in {2:0.00} s", rock.cubes.Count, rock.stones.Length, GameClock.WorkerSeconds - began));
        }
        catch (System.Exception e)
        {
            Debug.LogError("EVENING DOOR not handed in: " + e.Message);
        }
    }
}
