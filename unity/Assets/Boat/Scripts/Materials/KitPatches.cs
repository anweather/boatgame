using UnityEngine;

// The one writer of the building kit's patch globals (X15, read by the material library's Kit.shader through KitPatches.hlsl, M02): the thing whose patches are shown gives its 3D texture, the matrix from the world into its texture's box, the flicker's time on the game clock and its cells' counts; hidden, the kit draws as Lit does. The cells themselves are made and changed on the graphics card by the land's KitPatchCells.
public static class KitPatches
{
    static readonly int TexId = Shader.PropertyToID("_PatchTex"), BoxId = Shader.PropertyToID("_PatchWorldToBox"), OnId = Shader.PropertyToID("_PatchOn"), FlickerId = Shader.PropertyToID("_PatchFlicker");

    public static void Show(Texture texture, Matrix4x4 worldToBox, float flicker)
    {
        Shader.SetGlobalTexture(TexId, texture);
        Shader.SetGlobalMatrix(BoxId, worldToBox);
        Shader.SetGlobalFloat(FlickerId, flicker);
        Shader.SetGlobalFloat(OnId, 1f);
    }

    public static void Hide() => Shader.SetGlobalFloat(OnId, 0f);

    static readonly int CountsId = Shader.PropertyToID("_PatchCells");

    public static void Holes(Vector3Int cells) => Shader.SetGlobalVector(CountsId, new Vector4(cells.x, cells.y, cells.z, 0f));
}
