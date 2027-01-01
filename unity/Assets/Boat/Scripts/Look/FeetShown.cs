using UnityEngine;

// What stands in the ground near the eye handed to the shaders (676): FootMap's square as the one picture Shaders/StoneFeet.hlsl reads, one island's at a time; a rect of nought says there is none.
public static class FeetShown
{
    static readonly int MapId = Shader.PropertyToID("_StoneFeet"), RectId = Shader.PropertyToID("_StoneFeetRect");

    public static Texture2D Hand(Texture2D map, FootMap.Laid laid)
    {
        if (map == null) map = new Texture2D(FootMap.Wide, FootMap.Wide, TextureFormat.RGBA32, false, true) { name = "What stands in the ground near the eye", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontSave };
        map.SetPixelData(laid.rgba, 0);
        map.Apply(false, false);
        Shader.SetGlobalTexture(MapId, map);
        Shader.SetGlobalVector(RectId, laid.Rect);
        return map;
    }

    public static void None()
    {
        Shader.SetGlobalVector(RectId, Vector4.zero);
        Shader.SetGlobalTexture(MapId, Texture2D.blackTexture);
    }
}
