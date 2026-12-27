using UnityEngine;
using UnityEngine.Rendering;

// The light of the nearest peak's cloud by direction from the eye, drawn anew each frame into a small picture (PeakCap.shader's second pass) and handed to all that stands in the cloud (PeakCloudShown), which so has the cloud's own colour.
public sealed class PeakLights
{
    public const int Texels = 768;
    public const string PassName = "By direction";

    static readonly int EyeId = Shader.PropertyToID("_PeakEye");

    RenderTexture picture;
    CommandBuffer drawing;

    public void Draw(Material cap, MaterialPropertyBlock block, Vector3 eye)
    {
        if (picture == null) picture = new RenderTexture(Texels, Texels, 0, RenderTextureFormat.ARGBHalf, RenderTextureReadWrite.Linear) { name = "The light of a peak's cloud", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontSave };
        drawing ??= new CommandBuffer { name = "The light of a peak's cloud" };
        drawing.Clear();
        block.SetVector(EyeId, eye);
        drawing.SetRenderTarget(picture);
        drawing.DrawProcedural(Matrix4x4.identity, cap, cap.FindPass(PassName), MeshTopology.Triangles, 3, 1, block);
        Graphics.ExecuteCommandBuffer(drawing);
        PeakCloudShown.Lights(picture);
    }

    public void Drop()
    {
        drawing?.Release();
        drawing = null;
        if (picture == null) return;
        picture.Release();
        if (Application.isPlaying) Object.Destroy(picture);
        else Object.DestroyImmediate(picture);
        picture = null;
    }
}
