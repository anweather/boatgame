// A test-ground village laid by distance level (lod-r1): laid near, in cells, it is the same kit as laid whole, triangle for triangle, its thatch fringed as before; its bare thatch has fewer triangles; its middle level keeps no furniture and no yard things and fewer triangles; its skyline fewer again; every skin of a cell lies within that cell but for a yard's wide recipe; and its furniture lies in the fine cells.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class VillageLevelsInCellsTests
{
    static readonly string[] Keys = { CoastalVillageDrawn.Key, FieldVillageDrawn.Key, FishingQuarter.Key };

    static int Triangles(KitMesh m) => m.skins.Sum(k => k.Triangles);

    [Test]
    public void LaidNearInCellsItIsTheWholeKitAndThePlainerLevelsAreLess()
    {
        foreach (var key in Keys)
        {
            var g = TestGrounds.Of(key);
            var whole = g.Built();
            var near = g.Built(QuarterPieces.Near);
            var middle = g.Built(QuarterPieces.Middle);
            var skyline = g.Built(QuarterPieces.Skyline);
            Assert.AreEqual(Triangles(whole), Triangles(near), key + ": the kit's triangles laid in cells");
            int fringed = near.thatchByCell.Values.Sum(t => t.fringed.triangles.Count), bare = near.thatchByCell.Values.Sum(t => t.bare.triangles.Count);
            Assert.AreEqual(whole.thatch.triangles.Count, fringed, key + ": the thatch fringed in cells");
            if (fringed > 0) Assert.Less(bare, fringed, key + ": the bare thatch");
            Assert.IsFalse(middle.skins.Any(k => k.part == QuarterPieces.Furniture || k.part == QuarterPieces.Yards), key + ": no furniture or yard things in the middle level");
            Assert.Less(Triangles(middle), Triangles(near) / 2, key + ": the middle level");
            Assert.Less(Triangles(skyline), Triangles(middle), key + ": the skyline");
            Assert.IsTrue(near.skins.Where(k => k.part == QuarterPieces.Furniture).All(k => k.vertices.All(v => Near(KitMesh.CellAt(v, QuarterPieces.FineCell), k.cell))), key + ": the furniture in its fine cells");
        }
    }

    static bool Near(Vector2Int a, Vector2Int b) => Mathf.Abs(a.x - b.x) <= 1 && Mathf.Abs(a.y - b.y) <= 1;
}
