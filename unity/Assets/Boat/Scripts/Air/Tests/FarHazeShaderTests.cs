using NUnit.Framework;
using UnityEditor;
using UnityEngine;

// The far haze the shaders read is the ring the C# fills (F02, Air.hlsl's FarHaze, FarHaze.At): a ring of colours filled on the CPU and handed to the shaders as the game hands it (_FarHaze) gives, at 256 bearings between its ways, the same colour from Air.hlsl as from the core.
public class FarHazeShaderTests
{
    const int Asked = 256;

    [Test]
    public void TheShadersReadTheRingAsTheCoreDoes()
    {
        if (!SystemInfo.supportsComputeShaders) Assert.Ignore("no compute shaders here");
        var asset = AssetDatabase.LoadAssetAtPath<ComputeShader>("Assets/Boat/Scripts/Air/Tests/FarHazeRead.compute");
        Assert.IsNotNull(asset);
        var compute = Object.Instantiate(asset);
        var haze = new FarHaze();
        for (int i = 0; i < FarHaze.Ways; i++)
        {
            float a = i * 2f * Mathf.PI / FarHaze.Ways;
            haze.ring[i] = new Vector4(0.5f + 0.4f * Mathf.Sin(a * 3f), 0.5f + 0.4f * Mathf.Cos(a * 5f), (i % 7) / 7f, 1f);
        }
        var kept = Shader.GetGlobalVectorArray("_FarHaze");
        var target = new RenderTexture(Asked, 1, 0, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear) { enableRandomWrite = true };
        target.Create();
        var read = new Texture2D(Asked, 1, TextureFormat.RGBAFloat, false, true);
        try
        {
            Shader.SetGlobalVectorArray("_FarHaze", haze.ring);
            int kernel = compute.FindKernel("Read");
            Assert.That(compute.IsSupported(kernel), Is.True, string.Join("; ", System.Linq.Enumerable.Select(ShaderUtil.GetComputeShaderMessages(asset), m => m.message)));
            compute.SetVectorArray("_FarHaze", haze.ring);
            compute.SetVector("_Asked", new Vector4(Asked, 0.37f, 0.2f, 0f));
            compute.SetTexture(kernel, "_Out", target);
            compute.Dispatch(kernel, Asked / 64, 1, 1);
            var was = RenderTexture.active;
            RenderTexture.active = target;
            read.ReadPixels(new Rect(0, 0, Asked, 1), 0, 0, false);
            RenderTexture.active = was;
            float worst = 0f;
            for (int x = 0; x < Asked; x++)
            {
                float a = (x + 0.37f) / Asked * 2f * Mathf.PI;
                var core = haze.At(new Vector3(Mathf.Cos(a), 0.2f, Mathf.Sin(a)));
                var shader = read.GetPixel(x, 0);
                worst = Mathf.Max(worst, Mathf.Max(Mathf.Abs(shader.r - core.x), Mathf.Max(Mathf.Abs(shader.g - core.y), Mathf.Abs(shader.b - core.z))));
            }
            TestContext.Out?.WriteLine($"the shaders' far haze and the core's at {Asked} bearings: at most {worst:0.000000} apart");
            Assert.That(worst, Is.LessThan(1f / 1024f));
        }
        finally
        {
            if (kept != null && kept.Length > 0) Shader.SetGlobalVectorArray("_FarHaze", kept);
            target.Release();
            Object.DestroyImmediate(target);
            Object.DestroyImmediate(read);
            Object.DestroyImmediate(compute);
        }
    }
}
