using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

// The clouds' trace as a compute job beside the same trace drawn (CloudsComputed, #1647): the sky of the open scene, looked at once each way, so that an Apple card and every other card show one sky; and
// the sun's disc through the clouds, 256 dots of its own, beside the sun's middle alone.
public class CloudsComputedTests
{
    const int Wide = 120, High = 68, Sparse = 8;
    const float Differs = 0.02f, MostThatDiffer = 0.01f, LeastCloud = 0.02f;

    static RenderTexture Target(RenderTextureFormat format, int wide = Wide, int high = High)
    {
        var t = new RenderTexture(wide, high, 0, format, RenderTextureReadWrite.Linear) { enableRandomWrite = SystemInfo.supportsComputeShaders };
        t.Create();
        return t;
    }

    static float[] Read(RenderTexture t)
    {
        var asked = AsyncGPUReadback.Request(t);
        asked.WaitForCompletion();
        Assert.That(asked.hasError, Is.False);
        return asked.GetData<float>().ToArray();
    }

    static CommandBuffer LookingUp(CloudsLight.Steps steps)
    {
        var look = new CommandBuffer();
        var turn = Quaternion.Euler(-14f, 30f, 0f);
        look.SetGlobalVector("_CloudViewRight", turn * Vector3.right);
        look.SetGlobalVector("_CloudViewUp", turn * Vector3.up);
        look.SetGlobalVector("_CloudViewForward", turn * Vector3.forward);
        look.SetGlobalVector("_CloudViewTan", new Vector2(1.2f, 0.7f));
        look.SetGlobalVector("_CloudTexel", new Vector4(1f / (Wide * Sparse), 1f / (High * Sparse), Wide * Sparse, High * Sparse));
        look.SetGlobalVector("_CloudSparse", new Vector4(1f, 1f, Sparse, 0f));
        look.SetGlobalFloat("_CloudFrame", 7f);
        look.SetGlobalFloat("_CloudStepScale", steps.scale);
        look.SetGlobalFloat("_CloudStepsMost", steps.most);
        look.SetGlobalVector("_CloudStepsGrow", new Vector4(steps.first, steps.grows, 0f, 0f));
        look.SetGlobalFloat("_CloudStartsEven", steps.even);
        look.SetGlobalVector("_WorldSpaceCameraPos", new Vector3(0f, 4f, 0f));
        return look;
    }

    [Test]
    public void TheComputedTraceIsTheDrawnOne([Values(false, true)] bool together)
    {
        var jobs = CloudsComputed.Load();
        if (jobs == null) Assert.Ignore("this card draws the trace");
        if (!SkyInScene.Handed.Here) Assert.Ignore("no sky in the open scene");
        Assert.That(CloudsComputed.Holds(SkyLooks.Shown), Is.True, $"the open scene's sky is drawn in a form the jobs do not hold: {SkyLooks.Shown}");
        if (together && SkyLooks.Shown != SkyLooks.All) Assert.Ignore("several places are asked at once only with every look drawn");
        bool later = ShaderUtil.allowAsyncCompilation;
        ShaderUtil.allowAsyncCompilation = false;
        var material = new Material(Shader.Find("Hidden/Boat/Cloud Pass"));
        RenderTexture drawn = Target(RenderTextureFormat.ARGBFloat), drawnSeen = Target(RenderTextureFormat.RGFloat), computed = Target(RenderTextureFormat.ARGBFloat), computedSeen = Target(RenderTextureFormat.RGFloat);
        using var look = LookingUp(CloudsLight.Taken(CloudsLight.Few.most, true, together));
        try
        {
            look.SetRenderTarget(new RenderTargetIdentifier[] { drawn, drawnSeen }, drawn.depthBuffer);
            look.DrawProcedural(Matrix4x4.identity, material, material.FindPass(together ? "Trace together" : "Trace"), MeshTopology.Triangles, 3);
            var job = together ? jobs.together : jobs.trace;
            look.SetComputeTextureParam(job, 0, "_CloudsComputed", computed);
            look.SetComputeTextureParam(job, 0, "_RaysComputed", computedSeen);
            look.SetComputeTextureParam(job, 0, "_RaysMarched", Texture2D.whiteTexture);
            look.SetComputeFloatParam(job, "_RaysAsked", 0f);
            var (across, down) = CloudsComputed.Groups(Wide, High);
            look.DispatchCompute(job, 0, across, down, 1);
            Graphics.ExecuteCommandBuffer(look);
            float[] a = Read(drawn), b = Read(computed);
            int differ = 0, cloudy = 0;
            for (int i = 0; i < a.Length; i++)
            {
                if (Mathf.Abs(a[i] - b[i]) > Differs) differ++;
                if (i % 4 == 3 && a[i] < 0.99f) cloudy++;
            }
            TestContext.Out?.WriteLine($"{differ} of {a.Length} numbers over {Differs} apart, cloud on {cloudy} of {Wide * High} dots");
            Assert.That(cloudy, Is.GreaterThan(Wide * High * LeastCloud), "nothing to compare: no cloud in the sky of the open scene");
            Assert.That(differ, Is.LessThan(a.Length * MostThatDiffer));
        }
        finally
        {
            ShaderUtil.allowAsyncCompilation = later;
            foreach (var t in new[] { drawn, drawnSeen, computed, computedSeen })
            {
                t.Release();
                Object.DestroyImmediate(t);
            }
            Object.DestroyImmediate(material);
        }
    }

    [Test]
    public void OnlyTheFormsAGameIsDrawnInAreComputed()
    {
        Assert.That(CloudsComputed.Holds(SkyLooks.All) && CloudsComputed.Holds(SkyLooks.Mixed), Is.True);
        foreach (var form in SkyLooks.NeedSingleLooks) Assert.That(CloudsComputed.Holds(form), Is.False, form);
        Assert.That(CloudsComputed.Holds(SkyLooks.None), Is.False);
    }

    [Test]
    public void EveryDotIsInAGroup()
    {
        Assert.That(CloudsComputed.Groups(240, 135), Is.EqualTo((30, 34)));
        Assert.That(CloudsComputed.Groups(1, 1), Is.EqualTo((1, 1)));
        Assert.That(CloudsComputed.Groups(8, 4), Is.EqualTo((1, 1)));
        Assert.That(CloudsComputed.Groups(9, 5), Is.EqualTo((2, 2)));
    }
}
