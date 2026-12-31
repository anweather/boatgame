using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

// The trees of the castle town's page (#1824): the game's own leafed trees (Look/ForestLeafed, IslandPlantShapes) at three finenesses and the two sheets their leaves are cut from (Kit/IslandSprayPaint), a step smaller. A corner is its place, its way, its colour, its place on the sheet and how loose it hangs.
static class WoodTold
{
    static ForestShapes.Shape Plant(IslandPlant k, int shape, IslandPlantShapes.Level level) => IslandPlantShapes.Leafed(k, shape, level, LeafSheet.Downs);

    static (ForestShapes.Shape[] levels, int sheet) Of(CastleWood kind)
    {
        ForestShapes.Shape[] Forest(ForestTrees.Kind k) => new[] { ForestLeafed.Of(k), ForestShapes.Of(k, true), ForestShapes.Of(k, false) };
        ForestShapes.Shape[] Downs(IslandPlant k, int shape) => new[] { Plant(k, shape, IslandPlantShapes.Level.Whole), Plant(k, shape, IslandPlantShapes.Level.Low), Plant(k, shape, IslandPlantShapes.Level.Far) };
        return kind switch
        {
            CastleWood.Spruce => (Forest(ForestTrees.Kind.Spruce), 0),
            CastleWood.Pine => (Forest(ForestTrees.Kind.Pine), 0),
            CastleWood.Young => (Forest(ForestTrees.Kind.Sapling), 0),
            CastleWood.Aspen => (Forest(ForestTrees.Kind.Aspen), 0),
            CastleWood.Snag => (new[] { ForestShapes.Snag(true), ForestShapes.Snag(true), ForestShapes.Snag(false) }, 0),
            CastleWood.Windfall => (Array.ConvertAll(Forest(ForestTrees.Kind.Windfall), Log), 0),
            CastleWood.Bush => (Forest(ForestTrees.Kind.Bush), 0),
            CastleWood.Fern => (Forest(ForestTrees.Kind.Fern), 0),
            CastleWood.Oak => (Downs(IslandPlant.Oak, 0), 1),
            _ => (Downs(IslandPlant.Hawthorn, 0), 1),
        };
    }

    static ForestShapes.Shape Log(ForestShapes.Shape s)
    {
        for (int k = 0; k < s.verts.Count; k++) s.verts[k] = new Vector3(s.verts[k].x * 0.34f, s.verts[k].y * 0.34f + 0.2f, s.verts[k].z * 7f);
        return s;
    }

    public static IEnumerable<(string, byte[], object)> Parts()
    {
        var corners = new MemoryStream();
        var w = new BinaryWriter(corners);
        var told = new List<object>();
        int count = 0;
        foreach (CastleWood kind in Enum.GetValues(typeof(CastleWood)))
        {
            var (levels, sheet) = Of(kind);
            var firsts = new List<int[]>();
            float high = levels[0].verts.Max(v => v.y);
            foreach (var s in levels)
            {
                firsts.Add(new[] { count, s.tris.Count });
                foreach (int v in s.tris)
                {
                    Vector3 p = s.verts[v], n = s.normals[v].normalized;
                    var c = s.colors[v];
                    var cut = s.Cut ? s.cut[v] : Vector2.zero;
                    float loose = Mathf.Floor(cut.y) / CutLeaves.Steps, leaf = cut == Vector2.zero ? -1f : cut.x - Mathf.Floor(cut.x);
                    foreach (float f in new[] { p.x, p.y, p.z, n.x, n.y, n.z, c.r, c.g, c.b, leaf, cut.y - Mathf.Floor(cut.y), loose }) w.Write((short)Mathf.RoundToInt(Mathf.Clamp(f, -60f, 60f) * 500f));
                    count++;
                }
            }
            told.Add(new { kind = (int)kind, name = kind.ToString(), high, sheet, levels = firsts });
            Console.WriteLine($"{kind}: {string.Join(", ", levels.Select(l => l.tris.Count / 3))} triangles, {high:F1} m");
        }
        yield return ("wood", corners.ToArray(), told);
        foreach (var (name, sheet) in new[] { ("sheetForest", LeafSheet.Forest), ("sheetDowns", LeafSheet.Downs) })
        {
            var mips = IslandSprayPaint.Sheet(sheet);
            var bytes = new MemoryStream();
            for (int m = 1; m < mips.Length; m++)
                foreach (var c in mips[m])
                    foreach (float f in new[] { Mathf.Sqrt(Mathf.Max(0f, c.r)), Mathf.Sqrt(Mathf.Max(0f, c.g)), Mathf.Sqrt(Mathf.Max(0f, c.b)), c.a }) bytes.WriteByte((byte)Mathf.Clamp(Mathf.RoundToInt(f * 255f), 0, 255));
            yield return (name, bytes.ToArray(), new { wide = IslandSprayPaint.Wide / 2, high = IslandSprayPaint.High / 2, mips = mips.Length - 1 });
        }
    }
}
