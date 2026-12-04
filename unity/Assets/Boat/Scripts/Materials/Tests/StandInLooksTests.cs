// What the stand-ins read of a material, from the material library (M03): a flat texture's measured mean is its colour, kept once measured; a material's colour from afar is its colour times its texture's mean; and a stand-in level's material is its look's with no maps, the palette for its texture and white for its colour.
using NUnit.Framework;
using UnityEngine;

public class StandInLooksTests
{
    static Texture2D Flat(Color c)
    {
        var tex = new Texture2D(8, 8, TextureFormat.RGBAFloat, false, true);
        var pixels = new Color[64];
        for (int i = 0; i < pixels.Length; i++) pixels[i] = c;
        tex.SetPixels(pixels);
        tex.Apply();
        return tex;
    }

    static void Near(Color expected, Color actual, string what)
    {
        Assert.AreEqual(expected.r, actual.r, 1e-4f, what + " red");
        Assert.AreEqual(expected.g, actual.g, 1e-4f, what + " green");
        Assert.AreEqual(expected.b, actual.b, 1e-4f, what + " blue");
    }

    [Test]
    public void AFlatTexturesMeanIsItsColourAndItsColourFromAfarItsTintOverIt()
    {
        var flat = new Color(0.25f, 0.5f, 0.75f, 1f);
        var tex = Flat(flat);
        var from = new Material(Shader.Find("Boat/Kit"));
        try
        {
            var mean = StandInLooks.MeanOf(tex, 4);
            Near(flat, mean, "the mean");
            Assert.AreEqual(mean, StandInLooks.MeanOf(tex, 4), "kept once measured");
            var tint = new Color(0.5f, 0.42f, 0.32f, 1f);
            from.SetColor("_BaseColor", tint);
            from.SetTexture("_BaseMap", tex);
            var t = tint.linear;
            Near(new Color(flat.r * t.r, flat.g * t.g, flat.b * t.b, 1f).gamma, StandInLooks.Afar(from, 4), "from afar");
        }
        finally
        {
            Object.DestroyImmediate(from);
            Object.DestroyImmediate(tex);
        }
    }

    [Test]
    public void AStandInsMaterialIsItsLooksWithNoMapsThePaletteAndWhite()
    {
        var from = new Material(Shader.Find("Boat/Kit"));
        var palette = new Texture2D(4, 1);
        Material made = null;
        try
        {
            from.SetColor("_BaseColor", KitPalette.SwatchOf(KitLook.Stone).colour);
            from.SetTexture("_BumpMap", palette);
            from.EnableKeyword("_NORMALMAP");
            made = StandInLooks.Paletted(from, palette, "A stand-in");
            Assert.AreEqual("A stand-in", made.name);
            Assert.AreSame(from.shader, made.shader);
            Assert.AreSame(palette, made.GetTexture("_BaseMap"));
            Assert.AreEqual(Color.white, made.GetColor("_BaseColor"));
            if (made.HasProperty("_BumpMap")) Assert.IsNull(made.GetTexture("_BumpMap"));
            Assert.IsFalse(made.IsKeywordEnabled("_NORMALMAP"));
        }
        finally
        {
            if (made != null) Object.DestroyImmediate(made);
            Object.DestroyImmediate(from);
            Object.DestroyImmediate(palette);
        }
    }
}
