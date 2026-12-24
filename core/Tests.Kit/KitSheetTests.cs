// A town's paintings on one sheet (KitSheet) and boxes laid with a painting by the metre (KitLaying): a face cut at its painting's top covers what it covered and lies on one band a triangle, every corner reads the colour it read on its own painting, a plain look its own colour; and boards run along a box's length without a break between two boxes laid end to end.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class KitSheetTests
{
    static KitMesh.Skin Wall(string look, float wide, float high)
    {
        var k = new KitMesh.Skin(look);
        foreach (var p in new[] { new Vector3(0f, 0f, 0f), new Vector3(wide, 0f, 0f), new Vector3(wide, high, 0f), new Vector3(0f, high, 0f) })
        {
            GrownSkin.Lay(k.uvs, k.vertices.Count, new Vector2(p.x * 0.31f + 0.2f, p.y * 0.47f - 0.6f));
            k.vertices.Add(p);
            k.normals.Add(Vector3.back);
        }
        k.triangles.AddRange(new[] { 0, 2, 1, 0, 3, 2 });
        return k;
    }

    static float Area(KitMesh.Skin k) => Enumerable.Range(0, k.Triangles).Sum(f => Vector3.Cross(k.vertices[k.triangles[3 * f + 1]] - k.vertices[k.triangles[3 * f]], k.vertices[k.triangles[3 * f + 2]] - k.vertices[k.triangles[3 * f]]).magnitude * 0.5f);

    [Test]
    public void AFaceCutAtItsPaintingsTopCoversTheSameAndLiesOnOneBandATriangle()
    {
        var whole = Wall(CityLooks.LappedRed, 7f, 9f);
        var cut = KitSheet.Cut(whole);
        Assert.AreEqual(Area(whole), Area(cut), 1e-3f);
        Assert.Greater(cut.Triangles, whole.Triangles);
        for (int f = 0; f < cut.triangles.Count; f += 3)
        {
            var up = Enumerable.Range(0, 3).Select(c => cut.UvOf(cut.triangles[f + c]).y).ToList();
            Assert.Greater(1.003f, up.Max() - Mathf.Floor(up.Average()), "over its band's top");
            Assert.Greater(up.Min() - Mathf.Floor(up.Average()), -0.003f, "under its band's foot");
        }
        Assert.IsTrue(Enumerable.Range(0, cut.vertices.Count).All(i => Mathf.Abs(cut.uvs[i].x - (cut.vertices[i].x * 0.31f + 0.2f)) < 1e-3f && Mathf.Abs(cut.uvs[i].y - (cut.vertices[i].y * 0.47f - 0.6f)) < 1e-3f), "a new corner reads the painting where it stands");
    }

    [Test]
    public void EveryLookOnTheSheetIsTheColourItWas()
    {
        var looks = new[] { CityLooks.CaskSkin, CityLooks.RopeSkin, CityLooks.Slate, CityLooks.Madder };
        var sheet = new KitSheet(looks);
        var pixels = sheet.Pixels();
        Assert.AreEqual(KitSheet.Width * sheet.height, pixels.Length);
        var off = new List<string>();
        foreach (string look in looks)
            for (int i = 0; i < 40; i++)
            {
                var painting = KitPaintings.Of(look) ?? KitGrain.Of(look);
                int x = i * 37 % (painting?.width ?? 1), y = i * 53 % (painting?.height ?? 1);
                var uv = painting == null ? Vector2.zero : new Vector2((x + 0.5f) / painting.width, (y + 0.5f) / painting.height);
                var at = sheet.At(look, uv, 0);
                var read = pixels[Mathf.FloorToInt(at.y * sheet.height) * KitSheet.Width + Mathf.FloorToInt(at.x * KitSheet.Width)];
                var said = painting?.At(uv.x, uv.y) ?? KitMesh.ColourOf(look);
                if (Mathf.Abs(read.r - said.r) + Mathf.Abs(read.g - said.g) + Mathf.Abs(read.b - said.b) > 0.01f) off.Add($"{look} at {uv}: {read} for {said}");
            }
        Assert.IsEmpty(off, string.Join("\n", off.Take(8)));
    }

    [Test]
    public void BoardsRunOnOverTwoBoxesEndToEndAndAcrossThem()
    {
        var r = new KitRecipe("stilt", "deck", BuildingRole.Street, true, 4f, 4f, 7);
        r.Add(SolidShape.Box, CityLooks.StiltBoards, new Vector3(1f, 0f, 1f), new Vector3(2f, 0.4f, 2f), Quaternion.identity);
        r.Add(SolidShape.Box, CityLooks.StiltBoards, new Vector3(3f, 0f, 1f), new Vector3(2f, 0.4f, 2f), Quaternion.identity);
        var k = KitMesh.Of(r).skins.Single(s => s.look == CityLooks.StiltBoards);
        var met = Enumerable.Range(0, k.vertices.Count).Where(i => k.normals[i].y > 0.9f && Mathf.Abs(k.vertices[i].x - 2f) < 1e-3f).GroupBy(i => Mathf.RoundToInt(k.vertices[i].z * 10f)).ToList();
        Assert.AreEqual(2, met.Count);
        foreach (var at in met) Assert.Less((k.UvOf(at.First()) - k.UvOf(at.Last())).magnitude, 1e-4f);
        Vector2 near = k.UvOf(met[0].First()), far = k.UvOf(met[1].First());
        Assert.AreEqual(2f / (TidePaint.Planks * TidePaint.Plank), Mathf.Abs(far.x - near.x), 1e-4f, "planks lie side by side along z");
        Assert.AreEqual(near.y, far.y, 1e-4f);
    }
}
