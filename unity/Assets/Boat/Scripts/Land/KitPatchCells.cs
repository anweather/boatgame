using UnityEngine;

// The building kit's patch cells on the graphics card (X15): a thing's patches as a 3D render texture, a cell a patch (Cells, cleared there), and only the changed ones sent (Scatter), by PatchCells.compute, which the building kit carries; the material library's KitPatches shows them to the kit's shader.
public static class KitPatchCells
{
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
