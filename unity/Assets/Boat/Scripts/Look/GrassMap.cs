using UnityEngine;
using UnityEngine.Rendering;

// What grows where on the patch of ground the grass stands on (brief 605), as a texture drawn from above by Grass.shader's second pass each time the patch is made again, some every six metres walked, and when what it is drawn from has changed: how tall, how much, how far from a worn path (GrassGround.hlsl).
public sealed class GrassMap
{
    const string Pass = "GrassGround";
    static readonly int MapId = Shader.PropertyToID("_GrassMap"), PlaceId = Shader.PropertyToID("_GrassMapRect");
    static readonly Color Bare = new(0f, 0f, 1f, 1f);

    RenderTexture map;
    CommandBuffer drawing;
    bool stale = true, underfoot;

    static readonly bool Off = CommandLine.Has("-no-grass-map");

    public static bool Can(Material material) => !Off && material.FindPass(Pass) >= 0;

    public void Changed() => stale = true;

    public void Drawn(Material material, Mesh mesh, Vector4 place, MaterialPropertyBlock look, MaterialPropertyBlock[][] layers)
    {
        if (map != null && map.IsCreated() && !stale && underfoot == LooksCompiled.UnderfootNow) return;
        if (map == null) map = new RenderTexture(GrassPlan.MapWide, GrassPlan.MapWide, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear) { name = "Grass map", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontSave };
        if (!map.IsCreated()) map.Create();
        stale = false;
        underfoot = LooksCompiled.UnderfootNow;
        foreach (var blocks in layers)
            foreach (var layer in blocks)
            {
                layer.SetTexture(MapId, map);
                layer.SetVector(PlaceId, place);
            }
        drawing ??= new CommandBuffer { name = "Grass map" };
        drawing.Clear();
        drawing.SetRenderTarget(map);
        drawing.ClearRenderTarget(false, true, Bare);
        drawing.DrawMesh(mesh, Matrix4x4.identity, material, 0, material.FindPass(Pass), look);
        Graphics.ExecuteCommandBuffer(drawing);
    }

    public void Release()
    {
        stale = true;
        drawing?.Release();
        drawing = null;
        if (map == null) return;
        map.Release();
        if (Application.isPlaying) Object.Destroy(map);
        else Object.DestroyImmediate(map);
        map = null;
    }
}
