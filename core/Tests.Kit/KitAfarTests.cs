using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// A building painted onto its shape from afar (#1766): the table of tones gives back the colour asked of it, a box painted from a box throws back the box's own colour, a picture's margins and smaller sizes keep it, and faces look outward.
public class KitAfarTests
{
    const string Wall = CityLooks.HomeThatch;

    static KitMesh Box()
    {
        var r = KitRecipe.Thing("plain", "a box", 4f, 4f, 1);
        r.Box(Wall, new Vector3(0f, 0f, 0f), new Vector3(4f, 3f, 4f));
        return KitMesh.Of(r);
    }

    static AfarShape Shape()
    {
        var s = new AfarShape();
        var corners = new[] { new Vector3(0f, 0f, 4f), new Vector3(4f, 0f, 4f), new Vector3(4f, 0f, 0f), new Vector3(0f, 0f, 0f) };
        foreach (int i in new[] { 0, 1, 2, 3 }) s.Add(AfarShape.Hard, corners[i], corners[(i + 1) % 4], corners[(i + 1) % 4] + Vector3.up * 3f, corners[i] + Vector3.up * 3f);
        return s;
    }

    static Vector3 Light(Color c)
    {
        var l = c.linear;
        return new Vector3(l.r, l.g, l.b);
    }

    static Vector3 OnTheTable(Color32[] pixels, Vector2 uv)
    {
        float y = uv.y * Tones.High - 0.5f;
        int x = (int)(uv.x * Tones.Wide), low = Mathf.FloorToInt(y);
        return Vector3.Lerp(Light(pixels[low * Tones.Wide + x]), Light(pixels[(low + 1) * Tones.Wide + x]), y - low);
    }

    static void Near(Vector3 wanted, Vector3 given, float share, string what)
    {
        float most = Mathf.Max(wanted.x, Mathf.Max(wanted.y, wanted.z));
        Assert.That((given - wanted).magnitude / most, Is.LessThan(share), $"{what}: {given} for {wanted}");
    }

    [Test]
    public void TheTableGivesBackTheColourAskedOfIt()
    {
        var pixels = Tones.Pixels();
        foreach (string look in new[] { CityLooks.HomeThatch, CityLooks.HomeDark, CityLooks.Coral, CityLooks.Drift, CityLooks.LeafLight, CityLooks.DarkWood })
            Near(Light(KitMesh.ColourOf(look)), OnTheTable(pixels, Tones.At(Light(KitMesh.ColourOf(look)))), 0.04f, look);
    }

    [Test]
    public void ABoxPaintedFromABoxThrowsBackItsOwnColour()
    {
        var skin = KitAfar.Toned(new AfarWhole(Box()), Shape());
        var pixels = Tones.Pixels();
        Assert.That(skin.Triangles, Is.EqualTo(8));
        foreach (var uv in skin.uvs) Near(Light(KitMesh.ColourOf(Wall)), OnTheTable(pixels, uv), 0.06f, "a wall");
    }

    [Test]
    public void APictureKeepsTheColourToItsSmallestSizes()
    {
        var sheet = new AfarSheet();
        var skin = KitAfar.Pictured(new AfarWhole(Box()), Shape(), sheet);
        sheet.Pack();
        Assert.That(sheet.Mips[^1].Length, Is.EqualTo(1));
        Assert.That(sheet.High & (sheet.High - 1), Is.EqualTo(0));
        foreach (var uv in skin.uvs)
        {
            Assert.That(uv.x is > 0f and < 1f && uv.y is > 0f and < 1f);
            for (int level = 0; level < 2; level++)
            {
                int wide = sheet.Wide >> level, high = sheet.High >> level;
                Near(Light(KitMesh.ColourOf(Wall)), Light(sheet.Mips[level][(int)(uv.y * high) * wide + (int)(uv.x * wide)]), 0.06f, "a dot at size " + level);
            }
        }
    }

    static AfarSheet Crowded(int charts, out List<KitMesh.Skin> skins)
    {
        var sheet = new AfarSheet();
        skins = new List<KitMesh.Skin>();
        for (int k = 0; k < charts; k++)
        {
            int wide = 24 + k % 90, high = 24 + k % 70;
            var skin = new KitMesh.Skin(AfarSheet.Look);
            skin.uvs.Add(new Vector2(wide * 0.5f, high * 0.5f));
            sheet.Take(skin, 0, 1, wide, high, Enumerable.Repeat(ColourOf(k), wide * high).ToArray());
            skins.Add(skin);
        }
        sheet.Pack();
        return sheet;
    }

    static Color32 ColourOf(int k) => new((byte)(k % 251), (byte)(k / 251 % 251), 90, 255);

    [TestCase(40, 0)]
    [TestCase(3300, 0)]
    [TestCase(6600, 1)]
    [TestCase(30000, 2)]
    public void NoCityBringsMoreHousesThanACardTakes(int charts, int halvings)
    {
        var sheet = Crowded(charts, out var skins);
        Assert.That(sheet.Wide, Is.LessThanOrEqualTo(AfarSheet.Most));
        Assert.That(sheet.High, Is.LessThanOrEqualTo(AfarSheet.Most));
        Assert.That(sheet.Pixels.Length, Is.EqualTo(sheet.Wide * sheet.High));
        Assert.That(sheet.Halvings, Is.EqualTo(halvings));
        for (int k = 0; k < charts; k++)
        {
            var dot = sheet.Pixels[(int)(skins[k].uvs[0].y * sheet.High) * sheet.Wide + (int)(skins[k].uvs[0].x * sheet.Wide)];
            Assert.That(dot, Is.EqualTo(ColourOf(k)), $"chart {k}");
        }
    }

    [Test]
    public void ABandGoesRoundFacingOutward()
    {
        var s = new AfarShape();
        s.Post(Vector3.zero, Vector3.up * 2f, 1f, 6);
        Assert.That(s.Triangles, Is.EqualTo(12));
        foreach (var f in s.faces) Assert.That(Vector3.Dot(f.Way, f.at[0] + f.at[1] - Vector3.up * (f.at[0].y + f.at[1].y)), Is.GreaterThan(0f));
    }
}
