using UnityEngine;

// The crew's mark painted into the raft's own sail (#1656, behind -raft-made): its strokes (RaftSailMark.OnSail) drawn once into a picture as large as the sail, which the sail's shader soaks into its cloth (SailCloth.hlsl), so the paint bends, glows against the sun and is seen through just as the cloth is.
public static class RaftMark
{
    const int Texels = 1024, Fine = 6;

    static readonly int MarkId = Shader.PropertyToID("_SailMark"), MarkedId = Shader.PropertyToID("_SailMarked");
    static readonly Color Red = new(0.66f, 0.2f, 0.14f), Black = new(0.17f, 0.16f, 0.17f);

    static RenderTexture painted;
    static int paintedMark = -1;

    public static void Show(Renderer sail, int mark, bool shown)
    {
        if (sail == null) return;
        var block = new MaterialPropertyBlock();
        sail.GetPropertyBlock(block);
        block.SetFloat(MarkedId, shown ? 1f : 0f);
        if (shown) block.SetTexture(MarkId, Painted(mark));
        sail.SetPropertyBlock(block);
    }

    static RenderTexture Painted(int mark)
    {
        if (painted != null && painted.IsCreated() && paintedMark == mark) return painted;
        if (painted == null) painted = new RenderTexture(Texels, Texels, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { name = "The crew's mark", useMipMap = true, autoGenerateMips = false, anisoLevel = 4, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave };
        paintedMark = mark;
        var before = RenderTexture.active;
        RenderTexture.active = painted;
        GL.Clear(false, true, new Color(Red.r, Red.g, Red.b, 0f));
        var ink = new Material(Shader.Find("Hidden/Internal-Colored")) { hideFlags = HideFlags.DontSave };
        ink.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.One);
        ink.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.Zero);
        ink.SetInt("_Cull", (int)UnityEngine.Rendering.CullMode.Off);
        ink.SetInt("_ZWrite", 0);
        ink.SetInt("_ZTest", (int)UnityEngine.Rendering.CompareFunction.Always);
        ink.SetPass(0);
        GL.PushMatrix();
        GL.LoadOrtho();
        GL.Begin(GL.TRIANGLES);
        foreach (var (look, a, b, c, e) in RaftSailMark.OnSail(mark, Fine))
        {
            GL.Color(look == CityLooks.MarkRed ? Red : Black);
            foreach (var p in new[] { a, b, c, a, c, e }) GL.Vertex3(p.x, p.y, 0f);
        }
        GL.End();
        GL.PopMatrix();
        painted.GenerateMips();
        RenderTexture.active = before;
        Object.Destroy(ink);
        return painted;
    }
}
