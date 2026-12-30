// The faces' lifecycle (R31): the game fills the sea's, the sky's, the far view's and the land's faces once its assemblies load, after each face's reset, so every scene and every play session begins filled; a face read unfilled throws naming its filler where emptiness would be a wrong world, and answers empty where empty is a real one; the faces and the handed sea and sky last through a scene reload; and two test worlds filled one after the other share nothing.
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FacesLifecycleTests
{
    sealed class MadeIslands : ISeaIslands, IFarIslands
    {
        public int seed;
        public bool Here => true;
        public int Seed => seed;
        public SurfBed BedAt(Vector2 at) => default;
        public bool ShowsNear(IslandSeen plan) => false;
    }

    sealed class MadeHull : ISeaHull
    {
        public bool isActiveAndEnabled => true;
        public Transform transform => null;
        public Mesh Shape => null;
        public float Slam => 0f;
        public bool IsBoat => true;
        public float Thrust => 0f;
    }

    sealed class MadeHulls : ISeaHulls
    {
        public List<ISeaHull> all = new();
        public IReadOnlyList<ISeaHull> All => all;
    }

    sealed class MadeCrew : ISeaCrew
    {
        public ISwimmer Mine => null;
        public IReadOnlyList<ISwimmer> All => new List<ISwimmer>();
        public bool DrawsFromBehind(Camera camera) => false;
    }

    sealed class MadeSeaLevel : ISkySea
    {
        public float level;
        public float Level => level;
    }

    sealed class MadeBoats : ILandBoats
    {
        public bool rings;
        public IReadOnlyList<ILandBoat> All => new List<ILandBoat>();
        public bool BellBrings(int player) => rings;
        public void DrawTheLamp(Transform lamp) { }
        public Vector3? LampHangsAt(ILandBoat boat) => null;
    }

    sealed class MadeWater : IEyeInWater
    {
        public bool Showing => true;
        public Color Level => Color.blue;
        public float Density => 1f;
    }

    static void ResetEvery()
    {
        SeaFaces.Reset();
        SkyFaces.Reset();
        FarFaces.Reset();
        IslandsSeen.Reset();
        LandFaces.Reset();
    }

    static void FillAsTheGame()
    {
        SeaFacesFilled.Fill();
        LandFacesFilled.Fill();
    }

    static void FillAsAWorld(int seed, float level, int hulls, bool bellRings)
    {
        var islands = new MadeIslands { seed = seed };
        var made = new MadeHulls();
        for (int i = 0; i < hulls; i++) made.all.Add(new MadeHull());
        SeaFaces.Fill(made, new MadeCrew(), islands);
        SkyFaces.Fill(new MadeSeaLevel { level = level });
        FarFaces.Fill(islands);
        LandFaces.Fill(new MadeBoats { rings = bellRings });
    }

    static RuntimeInitializeLoadType When(System.Type type, string method)
    {
        var found = type.GetMethod(method, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
        Assert.NotNull(found, $"{type.Name}.{method}");
        var at = found.GetCustomAttribute<RuntimeInitializeOnLoadMethodAttribute>();
        Assert.NotNull(at, $"{type.Name}.{method} is not run as the game loads");
        return at.loadType;
    }

    [TearDown]
    public void TheGamesFacesAgain() => FillAsTheGame();

    [Test]
    public void EveryFaceIsFilledBeforeItsFirstUse()
    {
        Assert.True(SeaFaces.Filled && SkyFaces.Filled && FarFaces.Filled && LandFaces.Filled && IslandsSeen.Filled && SkyFaces.PlanFilled, "a face unfilled in the Editor");
        Assert.AreEqual(RuntimeInitializeLoadType.AfterAssembliesLoaded, When(typeof(PlanFacesFilled), "Fill"), "PlanFacesFilled does not fill after the reset and before any scene");
        foreach (var face in new[] { typeof(SeaFaces), typeof(SkyFaces), typeof(FarFaces), typeof(IslandsSeen), typeof(LandFaces) })
            Assert.AreEqual(RuntimeInitializeLoadType.SubsystemRegistration, When(face, "Reset"), face.Name + " is not reset first in a play session");
        foreach (var filler in new[] { typeof(SeaFacesFilled), typeof(LandFacesFilled) })
        {
            Assert.AreEqual(RuntimeInitializeLoadType.AfterAssembliesLoaded, When(filler, "Fill"), filler.Name + " does not fill after the reset and before any scene");
            Assert.NotNull(filler.GetMethod("Fill").GetCustomAttribute<UnityEditor.InitializeOnLoadMethodAttribute>(), filler.Name + " does not fill as the Editor loads");
        }
    }

    [Test]
    public void AFaceReadUnfilledThrowsNamingItsFillerOrAnswersEmpty()
    {
        ResetEvery();
        Assert.False(SeaFaces.Filled || SkyFaces.Filled || FarFaces.Filled || LandFaces.Filled || IslandsSeen.Filled || SkyFaces.PlanFilled);
        StringAssert.Contains("PlanFacesFilled", Assert.Throws<System.InvalidOperationException>(() => _ = IslandsSeen.Plan).Message);
        StringAssert.Contains("PlanFacesFilled", Assert.Throws<System.InvalidOperationException>(() => _ = SkyFaces.Plan).Message);

        StringAssert.Contains("SeaFacesFilled", Assert.Throws<System.InvalidOperationException>(() => _ = SeaFaces.Islands).Message);
        StringAssert.Contains("SeaFacesFilled", Assert.Throws<System.InvalidOperationException>(() => _ = SkyFaces.SeaLevel).Message);
        StringAssert.Contains("SeaFacesFilled", Assert.Throws<System.InvalidOperationException>(() => _ = FarFaces.Islands).Message);
        StringAssert.Contains("LandFacesFilled", Assert.Throws<System.InvalidOperationException>(() => _ = LandFaces.BoatsHere).Message);
        StringAssert.Contains("LandFacesFilled", Assert.Throws<System.InvalidOperationException>(() => LandFaces.Boats.BellBrings(0)).Message);

        Assert.AreEqual(0, SeaFaces.HullsHere.Count);
        Assert.AreEqual(0, SeaFaces.SwimmersHere.Count);
        Assert.IsNull(SeaFaces.Mine);
        Assert.False(SeaFaces.DrawsFromBehind(null));
        Assert.IsNull(FarFaces.Water);

        Assert.Throws<System.ArgumentNullException>(() => SkyFaces.Fill(null));
        Assert.Throws<System.ArgumentNullException>(() => LandFaces.Fill(null));

        FillAsTheGame();
        Assert.True(SeaFaces.Filled && SkyFaces.Filled && FarFaces.Filled && LandFaces.Filled);
        Assert.NotNull(SeaFaces.Islands);
        Assert.AreSame(SeaFaces.Islands, FarFaces.Islands);
        Assert.NotNull(LandFaces.BoatsHere);
    }

    [Test]
    public void TheFacesAndTheHandedSeaAndSkyLastThroughASceneReload()
    {
        string scene = SceneManager.GetActiveScene().path;
        bool seaBefore = SeaInScene.Handed.Here, skyBefore = SkyInScene.Handed.Here;
        var sea = SeaInScene.Handed;
        var sky = SkyInScene.Handed;
        var islands = SeaFaces.Islands;
        var level = SkyFaces.Sea;
        var boats = LandFaces.Boats;
        try
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            Assert.True(SeaFaces.Filled && SkyFaces.Filled && FarFaces.Filled && LandFaces.Filled, "a face lost with the scene");
            Assert.AreSame(islands, SeaFaces.Islands);
            Assert.AreSame(islands, FarFaces.Islands);
            Assert.AreSame(level, SkyFaces.Sea);
            Assert.AreSame(boats, LandFaces.Boats);
            Assert.AreSame(sea, SeaInScene.Handed);
            Assert.AreSame(sky, SkyInScene.Handed);

            Assert.False(SeaInScene.Handed.Here, "a sea in an empty scene");
            Assert.False(SkyInScene.Handed.Here, "a sky in an empty scene");
            Assert.False(SeaFaces.Islands.Here, "islands in an empty scene");
            Assert.AreEqual(0f, SeaInScene.Handed.Level);
            Assert.AreEqual(0f, SkyFaces.SeaLevel);
            Assert.AreEqual(0f, SeaInScene.Handed.HeightAt(Vector3.zero));
            Assert.AreEqual(0, LandFaces.BoatsHere.Count);
            Assert.False(LandFaces.Boats.BellBrings(0));

            var places = new Vector3[1];
            StringAssert.Contains("no sea", Assert.Throws<System.InvalidOperationException>(() => SeaInScene.Handed.SampleMany(places, 1, new float[1], new Vector3[1])).Message);
            StringAssert.Contains("no sea", Assert.Throws<System.InvalidOperationException>(() => _ = SeaInScene.Handed.Breaks).Message);
            StringAssert.Contains("no sky", Assert.Throws<System.InvalidOperationException>(() => _ = SkyInScene.Handed.WeatherHere).Message);
            StringAssert.Contains("no sky", Assert.Throws<System.InvalidOperationException>(() => SkyInScene.Handed.HourAt(0)).Message);
        }
        finally
        {
            if (!string.IsNullOrEmpty(scene)) EditorSceneManager.OpenScene(scene, OpenSceneMode.Single);
        }
        Assert.AreEqual(seaBefore, SeaInScene.Handed.Here, "the sea not found again in the scene reopened");
        Assert.AreEqual(skyBefore, SkyInScene.Handed.Here, "the sky not found again in the scene reopened");
        Assert.AreSame(islands, SeaFaces.Islands);
    }

    [Test]
    public void TwoTestWorldsShareNoFaceState()
    {
        FillAsAWorld(seed: 7, level: 12f, hulls: 2, bellRings: true);
        FarFaces.Water = new MadeWater();
        Assert.AreEqual(7, SeaFaces.Islands.Seed);
        Assert.AreEqual(7, FarFaces.Islands.Seed);
        Assert.AreEqual(2, SeaFaces.HullsHere.Count);
        Assert.AreEqual(12f, SkyFaces.SeaLevel);
        Assert.True(LandFaces.Boats.BellBrings(0));
        Assert.NotNull(FarFaces.Water);

        ResetEvery();
        FillAsAWorld(seed: 9, level: 3f, hulls: 0, bellRings: false);

        Assert.AreEqual(9, SeaFaces.Islands.Seed);
        Assert.AreEqual(9, FarFaces.Islands.Seed);
        Assert.AreEqual(0, SeaFaces.HullsHere.Count);
        Assert.AreEqual(3f, SkyFaces.SeaLevel);
        Assert.False(LandFaces.Boats.BellBrings(0));
        Assert.IsNull(FarFaces.Water, "the first world's water over the eye kept");
    }
}
