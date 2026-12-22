using UnityEngine;

// The chemistry's cells on the ground as the drawing reads them (I26b, ValleyCells.hlsl): the one writer of the cells' texture and its place in the world (the west and north edges, then one over the width and minus one over the height in metres) into the drawing, for the whole game, and the wind the burnt ground is streaked along (X33); Hide takes them away, so the ground and its grass draw as before.
public static class GroundCells
{
    static readonly int CellsId = Shader.PropertyToID("_ValleyCells"), RectId = Shader.PropertyToID("_ValleyCellsRect"), WindId = Shader.PropertyToID("_ValleyCellsWind");

    public static void Show(Texture cells, float west, float north, float wide, float deep)
    {
        Shader.SetGlobalTexture(CellsId, cells);
        Shader.SetGlobalVector(RectId, new Vector4(west, north, 1f / wide, -1f / deep));
    }

    public static void Wind(Vector2 toward) => Shader.SetGlobalVector(WindId, new Vector4(toward.x, toward.y, 0f, 0f));

    public static void Hide() => Shader.SetGlobalVector(RectId, Vector4.zero);
}
