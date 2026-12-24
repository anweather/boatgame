using System.Collections.Generic;
using UnityEngine;

// The light of a town under great caps handed to the shaders (Shaders/CanopyLight.hlsl): its caps as lids over the sky, its lamps on their grid (CanopyLampGrid) as two small pictures, the rooms near the eye, and how strongly the lamps, the rooms' small lights and the daylight through the windows burn now. Nothing is shown until Show, and None puts it all out.
public static class CanopyLight
{
    public const int CanopiesMost = 72, RoomsMost = 16;
    public const float Under = 0.4f;

    static readonly int CanopiesId = Shader.PropertyToID("_Canopies"), ShadeId = Shader.PropertyToID("_CanopyShade"), PlaceId = Shader.PropertyToID("_CanopyPlace"), BurnsId = Shader.PropertyToID("_CanopyBurns"), DayId = Shader.PropertyToID("_CanopyDay"), GridId = Shader.PropertyToID("_CanopyGrid");
    static readonly int RoomAtId = Shader.PropertyToID("_CanopyRoomAt"), RoomSizeId = Shader.PropertyToID("_CanopyRoomSize"), CellsId = Shader.PropertyToID("_CanopyCells"), LampsId = Shader.PropertyToID("_CanopyLamps");

    static Texture2D cells, lamps;
    static Vector3 place;
    static int canopies, rooms;

    public static void Show(IReadOnlyList<Vector4> caps, IReadOnlyList<CanopyLamp> lit, CanopyLampGrid grid, Vector3 at, float least)
    {
        None();
        place = at;
        burning = lit;
        canopies = Mathf.Min(caps.Count, CanopiesMost);
        var lids = new Vector4[CanopiesMost];
        for (int i = 0; i < canopies; i++) lids[i] = caps[i];
        Shader.SetGlobalVectorArray(CanopiesId, lids);
        Shader.SetGlobalVector(ShadeId, new Vector4(canopies, least, Under, 1f / CanopyLampGrid.Cell));
        cells = Picture("The caps' lamps by cell", grid.across * CanopyLampGrid.PerCell, grid.along, TextureFormat.RFloat);
        cells.SetPixelData(grid.cells, 0);
        cells.Apply(false);
        lamps = Picture("The caps' lamps", Mathf.Max(1, lit.Count), 2, TextureFormat.RGBAFloat);
        var said = new Vector4[lamps.width * 2];
        for (int i = 0; i < lit.Count; i++)
        {
            said[i] = new Vector4(lit[i].at.x, lit[i].at.y, lit[i].at.z, lit[i].reach);
            said[lamps.width + i] = new Vector4(lit[i].colour.x, lit[i].colour.y, lit[i].colour.z, lit[i].Code);
        }
        lamps.SetPixelData(said, 0);
        lamps.Apply(false);
        Shader.SetGlobalTexture(CellsId, cells);
        Shader.SetGlobalTexture(LampsId, lamps);
        Shader.SetGlobalVector(GridId, new Vector4(grid.corner.x, grid.corner.y, grid.across, grid.along));
        Near(null, null);
    }

    static IReadOnlyList<CanopyLamp> burning;

    public static void Burning(List<LampShades.Lamp> into, Vector3 eye, float within)
    {
        if (cells == null || burning == null) return;
        for (int i = 0; i < burning.Count; i++)
        {
            var at = burning[i].at + place;
            if (burning[i].kind != CanopyLampKind.Window && (at - eye).sqrMagnitude < within * within) into.Add(new LampShades.Lamp(at, burning[i].reach, 1f));
        }
    }

    public static void Near(IReadOnlyList<Vector4> at, IReadOnlyList<Vector4> size)
    {
        rooms = at == null ? 0 : Mathf.Min(at.Count, RoomsMost);
        var a = new Vector4[RoomsMost];
        var b = new Vector4[RoomsMost];
        for (int i = 0; i < rooms; i++) (a[i], b[i]) = (at[i], size[i]);
        Shader.SetGlobalVectorArray(RoomAtId, a);
        Shader.SetGlobalVectorArray(RoomSizeId, b);
        Shader.SetGlobalVector(PlaceId, new Vector4(place.x, place.y, place.z, rooms));
    }

    public static void Burn(float outdoors, float small, Color daylight, float bounced)
    {
        Shader.SetGlobalVector(BurnsId, new Vector4(outdoors, small, 0f, cells != null ? CanopyLampGrid.PerCell : 0f));
        Shader.SetGlobalVector(DayId, new Vector4(daylight.r, daylight.g, daylight.b, bounced));
    }

    public static void None()
    {
        Shader.SetGlobalVector(ShadeId, Vector4.zero);
        Shader.SetGlobalVector(GridId, Vector4.zero);
        Shader.SetGlobalVector(PlaceId, Vector4.zero);
        Shader.SetGlobalVector(BurnsId, Vector4.zero);
        foreach (var t in new[] { cells, lamps })
            if (t != null) Object.DestroyImmediate(t);
        cells = null;
        lamps = null;
        burning = null;
    }

    static Texture2D Picture(string name, int wide, int high, TextureFormat format) => new(wide, high, format, false, true) { name = name, filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave };
}
