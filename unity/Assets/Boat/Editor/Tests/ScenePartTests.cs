// The scene built from parts (R02): every part found by the builder in its order, and a part added only here (a marker object) laid in the scene without the builder being changed; the scene laid into a file of its own and removed after, the sailing test scene opened again.
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;

public class ScenePartTests
{
    public class MarkerPart : ScenePart
    {
        public static bool On;
        public const string Name = "Scene part marker (R02 test)";

        public override int Order => 950;

        public override bool Wanted => On;

        public override void Lay(SceneBuild scene) => new UnityEngine.GameObject(Name);
    }

    [Test]
    public void EveryPartIsFoundInItsOrder()
    {
        var parts = SailingTestBuilder.Parts();
        var names = parts.Select(p => p.GetType().Name).ToArray();
        Assert.That(names, Is.EqualTo(new[] { "BoatPhysicsPart", "SkyPart", "SeaPart", "SeaSoundPart", "StormRoguesPart", "IceCalvingsPart", "SoundPart", "UnderSeaPart", "LifePart", "LegendPart", "DinosaurPart", "SandPart", "IslandsPart", "MaterialLibraryPart", "BuildingKitPart", "VillagePart", "BoatsPart", "NetPart", "OwnRaftsPart", "NetBoatsPart", "RobotKitPart", "HelmPart", "CameraPart", "SailorPart", "CastawayPart", "CitiesPart", "CloudsPart", "VillagePeoplePart", "CrossingPart" }));
        Assert.That(parts.Select(p => p.Order), Is.Ordered);
    }

    [Test]
    public void EachModuleSceneHoldsItsOwnParts()
    {
        string Names(string scene) => string.Join(" ", ModuleScenes.Named(scene).Parts().Select(p => p.GetType().Name));
        Assert.That(Names("SeaSky"), Is.EqualTo("SkyPart SeaPart SeaSoundPart UnderSeaPart StandPart CloudsPart"));
        Assert.That(Names("Island"), Is.EqualTo("SkyPart IslandsPart StandPart CloudsPart"));
        Assert.That(SailingTestBuilder.Parts().Any(p => p is StandPart), Is.False, "the sailing test has its own camera");
    }

    [Test]
    public void EveryModuleSceneTheBuildCanShipIsLaidByTheRebuild()
    {
        var laid = SailingTestBuilder.Laid().ToList();
        var notLaid = ModuleScenes.All.Select(s => s.Path).Where(p => !laid.Contains(p)).ToList();
        Assert.That(notLaid, Is.Empty, "a module scene the build ships when it is on disk, never laid again by Boat > Build Sailing Test, goes stale");
        Assert.That(laid.First(), Is.EqualTo(SailingTestBuilder.ScenePath));
    }

    [Test, Category("Long")]
    public void APartAddedElsewhereIsLaidInTheScene()
    {
        const string path = "Assets/Boat/Scenes/ScenePartTest.unity";
        MarkerPart.On = true;
        try
        {
            SailingTestBuilder.Lay(path);
            var text = File.ReadAllText(Path.GetFullPath(path));
            Assert.That(text, Does.Contain("m_Name: " + MarkerPart.Name));
            Assert.That(text, Does.Contain("m_Name: Castaway"));
            Assert.That(EditorBuildSettings.scenes.Select(s => s.path), Is.EqualTo(new[] { SailingTestBuilder.ScenePath, ModuleScenes.Named(CityScene.SceneName).Path }));
        }
        finally
        {
            MarkerPart.On = false;
            EditorSceneManager.OpenScene(SailingTestBuilder.ScenePath, OpenSceneMode.Single);
            AssetDatabase.DeleteAsset(path);
        }
        Assert.That(SailingTestBuilder.Parts().Any(p => p is MarkerPart), Is.False);
    }
}
