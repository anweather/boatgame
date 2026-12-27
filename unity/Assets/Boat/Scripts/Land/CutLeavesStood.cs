using System.Collections.Generic;
using UnityEngine;

// A plant drawn many at a time whose leaves are cut from a sheet (#1709): its trunk and stems with its stand's own material, then its leaves with their sheet's, both from the one buffer of places its property block holds; a plant with no cut leaves is drawn as ever.
public static class CutLeavesStood
{
    public static void Draw(string kind, RenderParams rp, Mesh mesh, ForestShapes.Shape shape, int count)
    {
        Draw(kind, rp, mesh, shape, shape.Cut ? CutLeavesDrawn.Stood(shape.cutSheet) : null, count);
    }

    public static void Draw(string kind, RenderParams rp, Mesh mesh, ForestShapes.Shape shape, Material leaves, int count)
    {
        if (shape.CutFrom > 0) Part(kind, rp, mesh, 0, count);
        if (!shape.Cut || leaves == null) return;
        rp.material = leaves;
        Part(kind, rp, mesh, 1, count);
    }

    public static Bounds Box(List<Matrix4x4> places, Mesh mesh)
    {
        var of = mesh.bounds;
        var (low, high) = PlantBox.Round(places, of.center, of.extents);
        var box = new Bounds();
        box.SetMinMax(low, high);
        return box;
    }

    public static void Part(string kind, in RenderParams rp, Mesh mesh, int part, int count)
    {
        DrawsTold.Tell(kind, rp, mesh, part, count);
        Graphics.RenderMeshPrimitives(rp, mesh, part, count);
    }
}
