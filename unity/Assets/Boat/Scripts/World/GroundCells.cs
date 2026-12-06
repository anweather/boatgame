using UnityEngine;

// The chemistry's cells on the ground as the drawing reads them (I26b, ValleyCells.hlsl): the one writer of the cells' texture and its place in the world (the west and north edges, then one over the width and minus one over the height in metres) into the drawing, for the whole game; Hide takes them away, so the ground and its grass draw as before.
public static class GroundCells
{
    static readonly int CellsId = Shader.PropertyToID("_ValleyCells"), RectId = Shader.PropertyToID("_ValleyCellsRect");

    public static void Show(Texture cells, float west, float north, float wide, float deep)
    {
        Shader.SetGlobalTexture(CellsId, cells);
        Shader.SetGlobalVector(RectId, new Vector4(west, north, 1f / wide, -1f / deep));
    }

    public static void Hide() => Shader.SetGlobalVector(RectId, Vector4.zero);
}
