// The material library's Unity half and its face (M02): the face is filled before any scene and read unfilled throws naming its filler; the library hands each look its painted material at home and dry, and a themed or wet one made once from it with KitPalette's colour; the missing part's checker (C109) made once from the stone's; a city's material (M04) made new from a look's painted one, averaging a colour (a light one over a dark painting too, B379) or in one; through the face a module gets the scene's own library's materials, the ones the scene part laid from each look's swatch.
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

public class MaterialLibraryTests
{
    [TearDown]
    public void TheGamesFaceAgain() => MaterialLibrary.Fill();

    [Test]
    public void TheFaceIsFilledBeforeAnySceneAndThrowsNamingItsFillerUnfilled()
    {
        Assert.True(MaterialFaces.Filled, "the materials' face unfilled in the Editor");
        var reset = typeof(MaterialFaces).GetMethod("Reset", BindingFlags.Static | BindingFlags.Public);
        Assert.AreEqual(RuntimeInitializeLoadType.SubsystemRegistration, reset.GetCustomAttribute<RuntimeInitializeOnLoadMethodAttribute>().loadType);
        var fill = typeof(MaterialLibrary).GetMethod("Fill", BindingFlags.Static | BindingFlags.Public);
        Assert.AreEqual(RuntimeInitializeLoadType.AfterAssembliesLoaded, fill.GetCustomAttribute<RuntimeInitializeOnLoadMethodAttribute>().loadType);
        Assert.NotNull(fill.GetCustomAttribute<UnityEditor.InitializeOnLoadMethodAttribute>(), "the library does not fill its face as the Editor loads");

        MaterialFaces.Reset();
        Assert.False(MaterialFaces.Filled);
        StringAssert.Contains("MaterialLibrary.Fill", Assert.Throws<System.InvalidOperationException>(() => MaterialFaces.Materials.For(KitLook.Log, KitTheme.Home, false)).Message);
        Assert.Throws<System.ArgumentNullException>(() => MaterialFaces.Fill(null));
        MaterialLibrary.Fill();
        Assert.True(MaterialFaces.Filled);
    }

    [Test]
    public void ALookIsItsPaintedMaterialAndAThemeOrWetIsMadeOnceFromIt()
    {
        var go = new GameObject("Material library test");
        var painted = new Material(Shader.Find("Boat/Kit")) { color = KitPalette.SwatchOf(KitLook.Log).colour };
        try
        {
            var library = go.AddComponent<MaterialLibrary>();
            library.looks = new Material[KitPalette.Looks];
            library.looks[(int)KitLook.Log] = painted;
            Assert.AreSame(painted, library.For(KitLook.Log));
            Assert.IsNull(library.For(KitLook.Stone, KitTheme.Forest, true), "a look the library has no painting of");
            var forest = library.For(KitLook.Log, KitTheme.Forest);
            var wet = library.For(KitLook.Log, KitTheme.Home, true);
            Assert.AreSame(forest, library.For(KitLook.Log, KitTheme.Forest), "a themed look made twice");
            Assert.AreSame(wet, library.For(KitLook.Log, KitTheme.Home, true), "a wet look made twice");
            Near(KitPalette.Of(painted.color, KitTheme.Forest, KitLook.Log, false), forest.color, "the forest's log");
            Near(KitPalette.Of(painted.color, KitTheme.Home, KitLook.Log, true), wet.color, "the wet log");
            CollectionAssert.AreEquivalent(new[] { painted, forest, wet }, library.Made);
            Object.DestroyImmediate(forest);
            Object.DestroyImmediate(wet);
        }
        finally
        {
            Object.DestroyImmediate(go);
            Object.DestroyImmediate(painted);
        }
    }

    static void Near(Color want, Color got, string what)
    {
        Assert.AreEqual(want.r, got.r, 1e-5f, what);
        Assert.AreEqual(want.g, got.g, 1e-5f, what);
        Assert.AreEqual(want.b, got.b, 1e-5f, what);
        Assert.AreEqual(want.a, got.a, 1e-5f, what);
    }

    [Test]
    public void ACitysMaterialIsMadeNewFromItsLooksPaintedOne()
    {
        var go = new GameObject("Material library test");
        var painted = new Material(Shader.Find("Boat/Kit")) { color = KitPalette.SwatchOf(KitLook.Stone).colour };
        Material averaging = null, coloured = null, door = null;
        try
        {
            var library = go.AddComponent<MaterialLibrary>();
            library.looks = new Material[KitPalette.Looks];
            library.looks[(int)KitLook.Stone] = painted;
            var wanted = new Color(0.62f, 0.6f, 0.56f);
            averaging = library.Averaging(KitLook.Stone, wanted, 32, "stone (kit.stone)");
            Assert.AreNotSame(painted, averaging);
            Assert.AreEqual("stone (kit.stone)", averaging.name);
            Near(StandInLooks.Under(wanted, StandInLooks.MeanOf(painted.GetTexture("_BaseMap"), 32)), averaging.GetColor("_BaseColor"), "the city's stone, averaging its own colour");
            coloured = library.Coloured(KitLook.Stone, wanted, true, "stone (city)");
            Near(wanted, coloured.GetColor("_BaseColor"), "the city's walls in its colour");
            Assert.AreEqual(0f, coloured.GetFloat("_Cull"), "drawn from both sides");
            door = library.Coloured(KitLook.Stone, null, false, "stone, as painted");
            Near(painted.color, door.GetColor("_BaseColor"), "no colour of the city's: the look as painted");
            Assert.IsNull(library.Averaging(KitLook.Log, wanted, 32, "log"), "a look the library has no painting of");
            CollectionAssert.AreEquivalent(new[] { painted }, library.Made, "a city's materials are its own to keep, not the library's");
        }
        finally
        {
            foreach (var m in new[] { averaging, coloured, door }) if (m != null) Object.DestroyImmediate(m);
            Object.DestroyImmediate(go);
            Object.DestroyImmediate(painted);
        }
    }

    [Test]
    public void ALightLookOverADarkPaintingAveragesItsOwnColour()
    {
        var go = new GameObject("Material library test");
        var bark = Paint.Bark();
        var painted = new Material(Shader.Find("Boat/Kit")) { color = KitPalette.SwatchOf(KitLook.Thatch).colour };
        painted.SetTexture("_BaseMap", bark);
        Material straw = null;
        try
        {
            var library = go.AddComponent<MaterialLibrary>();
            library.looks = new Material[KitPalette.Looks];
            library.looks[(int)KitLook.Thatch] = painted;
            var gold = new Color(0.8f, 0.68f, 0.34f);
            straw = library.Averaging(KitLook.Thatch, gold, 32, "straw (chalk.straw)");
            Assert.Greater(straw.GetColor("_BaseColor").r, 1f, "the bark's painting is darker than the gold");
            var afar = StandInLooks.Afar(straw, 32);
            Assert.AreEqual(gold.r, afar.r, 0.01f, "the straw's red from afar");
            Assert.AreEqual(gold.g, afar.g, 0.01f, "the straw's green from afar");
            Assert.AreEqual(gold.b, afar.b, 0.01f, "the straw's blue from afar");
        }
        finally
        {
            if (straw != null) Object.DestroyImmediate(straw);
            Object.DestroyImmediate(go);
            Object.DestroyImmediate(painted);
            Object.DestroyImmediate(bark);
        }
    }

    [Test]
    public void TheFaceHandsOutTheScenesOwnLibrarysLooks()
    {
        var library = Object.FindFirstObjectByType<MaterialLibrary>();
        if (library == null) Assert.Ignore("no material library in the open scene");
        for (int i = 0; i < KitPalette.Looks; i++)
        {
            var look = (KitLook)i;
            var m = MaterialFaces.Materials.For(look, KitTheme.Home, false);
            Assert.AreSame(library.looks[i], m, look + " through the face");
            Assert.NotNull(m, look + " has no material");
            if (look == KitLook.Sail) continue;
            Assert.AreEqual("Boat/Kit", m.shader.name, look + "'s shader");
            Near(KitPalette.SwatchOf(look).colour, m.GetColor("_BaseColor"), look + "'s colour");
            Assert.AreEqual(KitPalette.SwatchOf(look).gloss, m.GetFloat("_Smoothness"), 1e-5f, look + "'s gloss");
        }
    }

    [Test]
    public void AMissingPartIsOneSharedMagentaAndBlackCheckerMadeFromTheKitsStone()
    {
        var go = new GameObject("Material library test");
        var painted = new Material(Shader.Find("Boat/Kit")) { color = KitPalette.SwatchOf(KitLook.Stone).colour };
        try
        {
            var library = go.AddComponent<MaterialLibrary>();
            library.looks = new Material[KitPalette.Looks];
            library.looks[(int)KitLook.Stone] = painted;
            var missing = library.Missing;
            Assert.AreSame(missing, library.Missing, "the checker made twice");
            Assert.AreEqual("Boat/Kit", missing.shader.name);
            Near(new Color(1f, 0f, 1f), missing.GetColor("_BaseColor"), "magenta");
            var checks = (Texture2D)missing.GetTexture("_BaseMap");
            Assert.AreEqual(Color.white, checks.GetPixel(0, 0), "a mesh without UVs draws the magenta check");
            Assert.AreEqual(Color.black, checks.GetPixel(checks.width / 2, 0), "and its neighbour black");
            Assert.AreEqual(Color.white, checks.GetPixel(checks.width / 2, checks.height / 2));
            Assert.IsTrue(missing.IsKeywordEnabled("_EMISSION"), "it glows, so it is seen in shade");
            CollectionAssert.Contains(library.Made, missing);
            Object.DestroyImmediate(checks);
            Object.DestroyImmediate(missing);
        }
        finally
        {
            Object.DestroyImmediate(go);
            Object.DestroyImmediate(painted);
        }
    }
}
