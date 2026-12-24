using UnityEngine;

// A plant drawn many at a time whose leaves are cut from a sheet (#1709): its trunk and stems with its stand's own material, then its leaves with their sheet's, both from the one buffer of places its property block holds; a plant with no cut leaves is drawn as ever.
public static class CutLeavesStood
{
    public static void Draw(RenderParams rp, Mesh mesh, ForestShapes.Shape shape, int count)
    {
        if (shape.CutFrom > 0) Graphics.RenderMeshPrimitives(rp, mesh, 0, count);
        if (!shape.Cut || CutLeavesDrawn.Stood(shape.cutSheet) is not { } leaves) return;
        rp.material = leaves;
        Graphics.RenderMeshPrimitives(rp, mesh, 1, count);
    }
}
