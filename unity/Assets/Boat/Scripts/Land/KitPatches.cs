using UnityEngine;

// The one writer of the building kit's patch globals (X15, read by Kit.shader through KitPatches.hlsl): the thing whose patches are shown gives its 3D texture, the matrix from the world into its texture's box, and the flicker's time on the game clock; hidden, the kit draws as Lit does. The cells live on the graphics card (Cells, a 3D render texture) and only the changed ones are sent (Scatter, PatchCells.compute, which the building kit carries).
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

    static readonly int CountsId = Shader.PropertyToID("_PatchCells"), HoleLookId = Shader.PropertyToID("_HoleLook");

    public static void Holes(Vector3Int cells, int look)
    {
        Shader.SetGlobalVector(CountsId, new Vector4(cells.x, cells.y, cells.z, 0f));
        Shader.SetGlobalFloat(HoleLookId, look);
    }

    static readonly int CellsId = Shader.PropertyToID("_Cells"), ChangesId = Shader.PropertyToID("_Changes"), CountId = Shader.PropertyToID("_Count"), SizeId = Shader.PropertyToID("_Size");

    static ComputeShader Compute => BuildingKit.Instance != null ? BuildingKit.Instance.patchCells : null;

    public static RenderTexture Cells(Vector3Int size, string name)
    {
        var rt = new RenderTexture(size.x, size.y, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear)
        {
            dimension = UnityEngine.Rendering.TextureDimension.Tex3D, volumeDepth = size.z, enableRandomWrite = true,
            filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, name = name, hideFlags = HideFlags.DontSave,
        };
        rt.Create();
        var cs = Compute;
        if (cs != null)
        {
            int k = cs.FindKernel("Clear");
            cs.SetTexture(k, CellsId, rt);
            cs.SetInts(SizeId, size.x, size.y, size.z);
            cs.Dispatch(k, (size.x + 3) / 4, (size.y + 3) / 4, (size.z + 3) / 4);
        }
        return rt;
    }

    public static void Scatter(RenderTexture cells, Vector3Int size, ComputeBuffer changes, int count)
    {
        var cs = Compute;
        if (cs == null || count <= 0) return;
        int k = cs.FindKernel("Scatter");
        cs.SetTexture(k, CellsId, cells);
        cs.SetBuffer(k, ChangesId, changes);
        cs.SetInt(CountId, count);
        cs.SetInts(SizeId, size.x, size.y, size.z);
        cs.Dispatch(k, (count + 63) / 64, 1, 1);
    }
}
