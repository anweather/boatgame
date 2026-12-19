using UnityEngine;

// The one writer of the building kit's ground-stain globals (C145, read by Kit.shader through KitGround.hlsl): a test ground hands the kit its heights over a rectangle, so a built thing is stained toward damp earth and moss low over the ground; let go, the kit draws as before; on a shore (the home village, C149) as splashed sand and damp, its heights marking where none goes.
public static class KitGroundStain
{
    static readonly int ShoreId = Shader.PropertyToID("_KitGroundShore"), OnId = Shader.PropertyToID("_KitGroundOn"), HeightId = Shader.PropertyToID("_KitGroundHeight"), RectId = Shader.PropertyToID("_KitGroundRect");

    public static void Show(Texture heights, Vector2 from, Vector2 span, bool shore = false)
    {
        Shader.SetGlobalFloat(ShoreId, shore ? 1f : 0f);
        Shader.SetGlobalTexture(HeightId, heights);
        Shader.SetGlobalVector(RectId, new Vector4(from.x, from.y, 1f / span.x, 1f / span.y));
        Shader.SetGlobalFloat(OnId, 1f);
    }

    public static void Hide() => Shader.SetGlobalFloat(OnId, 0f);
}
