using NUnit.Framework;
using UnityEditor;
using UnityEngine;

// The wet sand's kernel is given every sea texture it reads (B113): with the island's bed just dropped, or not made yet, it runs without the "_SeaBed is not set" error and marks the whole square unknown.
public class WetSandBindingTests
{
    static readonly string[] SeaTextures = { "_SeaBed", "_SeaShoreWay", "_SeaStorms" };

    [Test]
    public void TheKernelRunsQuietlyWithTheIslandsBedDroppedAndMarksItUnknown()
    {
        if (!SystemInfo.supportsComputeShaders) Assert.Ignore("no compute shaders here");
        var asset = AssetDatabase.LoadAssetAtPath<ComputeShader>("Assets/Boat/Scripts/Sea/Shaders/WetSand.compute");
        Assert.IsNotNull(asset);
        var compute = Object.Instantiate(asset);
        var kept = new Texture[SeaTextures.Length];
        for (int i = 0; i < SeaTextures.Length; i++) kept[i] = Shader.GetGlobalTexture(SeaTextures[i]);
        var keptRect = Shader.GetGlobalVector("_SeaBedRect");
        var dropped = new Texture2D(4, 4, TextureFormat.RGBAFloat, false, true);
        var prev = Square();
        var next = Square();
        var cells = Square();
        var heard = new System.Collections.Generic.List<string>();
        void Hear(string message, string stack, LogType type) { if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) heard.Add(message); }
        Application.logMessageReceived += Hear;
        try
        {
            foreach (var name in SeaTextures) Shader.SetGlobalTexture(name, dropped);
            Object.DestroyImmediate(dropped);
            Shader.SetGlobalVector("_SeaBedRect", Vector4.zero);
            int step = compute.FindKernel("Step");
            compute.SetVector("_Window", new Vector4(0f, 0f, 0.3f, 8f));
            compute.SetVector("_Moved", new Vector4(8f, 8f, 0.1f, 1000f));
            compute.SetTexture(step, "_Prev", prev);
            compute.SetTexture(step, "_Next", next);
            compute.SetTexture(step, "_NextCells", cells);
            WetSand.BindSeaTextures(compute, step);
            compute.Dispatch(step, 1, 1, 1);
            Assert.IsEmpty(heard, "the kernel ran without a texture it reads");
            var read = new Texture2D(8, 8, TextureFormat.RGBAFloat, false, true);
            var was = RenderTexture.active;
            RenderTexture.active = next;
            read.ReadPixels(new Rect(0, 0, 8, 8), 0, 0, false);
            RenderTexture.active = was;
            Assert.AreEqual(-1f, read.GetPixel(3, 3).r, "no bed known: unknown");
            Object.DestroyImmediate(read);
        }
        finally
        {
            Application.logMessageReceived -= Hear;
            for (int i = 0; i < SeaTextures.Length; i++) Shader.SetGlobalTexture(SeaTextures[i], kept[i]);
            Shader.SetGlobalVector("_SeaBedRect", keptRect);
            prev.Release();
            next.Release();
            cells.Release();
            Object.DestroyImmediate(compute);
            Object.DestroyImmediate(prev);
            Object.DestroyImmediate(next);
            Object.DestroyImmediate(cells);
        }
    }

    static RenderTexture Square()
    {
        var t = new RenderTexture(8, 8, 0, RenderTextureFormat.RFloat, RenderTextureReadWrite.Linear) { enableRandomWrite = true };
        t.Create();
        return t;
    }
}
