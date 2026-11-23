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
        Assert.That(names, Is.EqualTo(new[] { "BoatPhysicsPart", "SkyPart", "SeaPart", "SoundPart", "UnderSeaPart", "LifePart", "SandPart", "IslandsPart", "VillagePart", "BoatsPart", "NetPart", "OwnRaftsPart", "NetBoatsPart", "RobotKitPart", "HelmPart", "CameraPart", "SailorPart", "CastawayPart", "CloudsPart" }));
        Assert.That(parts.Select(p => p.Order), Is.Ordered);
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
            Assert.That(EditorBuildSettings.scenes.Select(s => s.path), Is.EqualTo(new[] { SailingTestBuilder.ScenePath }));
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
