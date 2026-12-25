// The modules' own small scenes (R06, D22): each a list of the scene parts it holds and a view to stand at, laid by the same builder as the sailing test (SailingTestBuilder.Lay) into Scenes/Modules/; the sea and the sky alone, and the home island alone under the sky. Boat > Build Module Scenes lays them all. The city's own scene (C38): one great city with the game's own sky, sea, islands, boats and player, no village and no start (CityScene); in the build beside the sailing test. The city's workbench (T111): the building kit, its looks (the material library) and a lit pad alone, for one kind of a city's things at a time (WorkbenchPart); not in the build. The city's test ground (C143): the hand-shaped ground a quarter is made right on, its sky held (TestGroundPart); not in the build. The boat workbench (C179): the sea, the sky and every vessel on its own mooring with the workbench's eye (BoatWorkbenchPart, WorkbenchEyePart); not in the build yet.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class ModuleScenes
{
    public const string Folder = SceneKit.Folder + "/Scenes/Modules";
    public const string TestGroundScene = "CityTestGround", BoatWorkbenchScene = "BoatWorkbench";

    public sealed class Scene
    {
        public string name;
        public Type[] parts;
        public Func<StandPart> stand;

        public string Path => Folder + "/" + name + ".unity";

        public List<ScenePart> Parts()
        {
            var laid = parts.Select(t => (ScenePart)Activator.CreateInstance(t)).ToList();
            if (stand != null) laid.Add(stand());
            return laid.OrderBy(p => p.Order).ThenBy(p => p.GetType().Name, StringComparer.Ordinal).ToList();
        }
    }

    public static readonly Scene[] All =
    {
        new() { name = "SeaSky", parts = new[] { typeof(SkyPart), typeof(SeaPart), typeof(SeaSoundPart), typeof(UnderSeaPart), typeof(CloudsPart) }, stand = () => new StandPart(new Vector3(0f, 6f, -4000f), new Vector3(0f, 0f, 0f)) },
        new() { name = CityScene.SceneName, parts = new[] { typeof(SkyPart), typeof(SeaPart), typeof(SeaSoundPart), typeof(UnderSeaPart), typeof(CloudsPart), typeof(IslandsPart), typeof(MaterialLibraryPart), typeof(BuildingKitPart), typeof(BoatsPart), typeof(BoatPhysicsPart), typeof(OwnRaftsPart), typeof(CameraPart), typeof(SailorPart), typeof(HelmPart), typeof(SoundPart), typeof(RobotKitPart), typeof(NetPart), typeof(NetBoatsPart), typeof(CityPart) } },
        new() { name = "CityWorkbench", parts = new[] { typeof(MaterialLibraryPart), typeof(BuildingKitPart), typeof(WorkbenchPart) } },
        new() { name = "KitWorkbench", parts = new[] { typeof(MaterialLibraryPart), typeof(BuildingKitPart), typeof(WorkbenchPart) } },
        new() { name = BoatWorkbenchScene, parts = new[] { typeof(SkyPart), typeof(SeaPart), typeof(CloudsPart), typeof(MaterialLibraryPart), typeof(BuildingKitPart), typeof(BoatPhysicsPart), typeof(BoatWorkbenchPart), typeof(WorkbenchEyePart) } },
        new() { name = TestGroundScene, parts = new[] { typeof(MaterialLibraryPart), typeof(BuildingKitPart), typeof(TestGroundPart) } },
        new() { name = "Island", parts = new[] { typeof(SkyPart), typeof(IslandsPart), typeof(CloudsPart) }, stand = () => StandPart.Facing(IslandPlan.Home(Sky.DefaultSeed).centre, 450f, 60f) },
    };

    public static Scene Named(string name) => All.FirstOrDefault(s => s.name == name);

    [MenuItem("Boat/Build Module Scenes")]
    public static void BuildAll()
    {
        SceneKit.EnsureFolder(Folder);
        foreach (var s in All) SailingTestBuilder.Lay(s.Path, s.Parts());
        UnityEditor.SceneManagement.EditorSceneManager.OpenScene(SailingTestBuilder.ScenePath, UnityEditor.SceneManagement.OpenSceneMode.Single);
    }
}
