using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.RenderGraphModule.Util;
using UnityEngine.Rendering.Universal;

// What is laid over the finished picture and that nothing in the world can stand before (D50: the words of a talk, WordsShown): meshes in the eye's own space, drawn after the post-processing, for whom what is really behind them is first told in two small pictures, the brightest of each few dots and that of a wider round (_WordsBehindNear, _WordsBehindWide). A pass of its own on URP's Render Graph, put in only in a frame in which something is laid; otherwise nothing is copied, drawn or asked.
public static class OverPicture
{
    struct Thing
    {
        public Mesh mesh;
        public Material material;
        public MaterialPropertyBlock look;
        public int submesh, pass;
    }

    static readonly int NearId = Shader.PropertyToID("_WordsBehindNear"), WideId = Shader.PropertyToID("_WordsBehindWide"), PictureId = Shader.PropertyToID("_WordsPicture");
    static readonly List<Thing> things = new();
    static LaidPass pass;
    static Material brightest;
    static int brightestPass;
    static bool listens;

    public static void Lay(Mesh mesh, Material material, int submesh, int drawnBy, MaterialPropertyBlock look, int brightestBy)
    {
        if (!listens)
        {
            listens = true;
            RenderPipelineManager.beginCameraRendering += Begins;
            RenderPipelineManager.endContextRendering += Ends;
        }
        (brightest, brightestPass) = (material, brightestBy);
        things.Add(new Thing { mesh = mesh, material = material, look = look, submesh = submesh, pass = drawnBy });
    }

    static void Begins(ScriptableRenderContext context, Camera camera)
    {
        if (things.Count == 0 || camera != Camera.main) return;
        pass ??= new LaidPass { renderPassEvent = RenderPassEvent.AfterRenderingPostProcessing };
        camera.GetUniversalAdditionalCameraData().scriptableRenderer.EnqueuePass(pass);
    }

    static void Ends(ScriptableRenderContext context, List<Camera> cameras)
    {
        if (cameras.Contains(Camera.main)) things.Clear();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Forget()
    {
        things.Clear();
        if (!listens) return;
        listens = false;
        RenderPipelineManager.beginCameraRendering -= Begins;
        RenderPipelineManager.endContextRendering -= Ends;
    }

    sealed class LaidPass : ScriptableRenderPass
    {
        sealed class Data
        {
            public TextureHandle near, wide;
            public Matrix4x4 place;
            public Vector4 dot;
        }

        public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
        {
            var resources = frameData.Get<UniversalResourceData>();
            var eye = frameData.Get<UniversalCameraData>();
            if (things.Count == 0 || brightest == null || resources.isActiveTargetBackBuffer) return;
            var picture = resources.activeColorTexture;
            var size = eye.cameraTargetDescriptor;
            var desc = renderGraph.GetTextureDesc(picture);
            if (desc.sizeMode != TextureSizeMode.Explicit) (desc.width, desc.height) = (size.width, size.height);
            desc.sizeMode = TextureSizeMode.Explicit;
            int across = desc.width, down = desc.height;
            desc.clearBuffer = false;
            desc.msaaSamples = MSAASamples.None;
            desc.filterMode = FilterMode.Bilinear;
            desc.wrapMode = TextureWrapMode.Clamp;
            (desc.width, desc.height, desc.name) = (Mathf.Max(1, across / 4), Mathf.Max(1, down / 4), "Behind the words");
            var near = renderGraph.CreateTexture(desc);
            (desc.width, desc.height, desc.name) = (Mathf.Max(1, across / 16), Mathf.Max(1, down / 16), "Round behind the words");
            var wide = renderGraph.CreateTexture(desc);
            renderGraph.AddBlitPass(new RenderGraphUtils.BlitMaterialParameters(picture, near, brightest, brightestPass), "Behind the words", file: nameof(OverPicture));
            renderGraph.AddBlitPass(new RenderGraphUtils.BlitMaterialParameters(near, wide, brightest, brightestPass), "Round behind the words", file: nameof(OverPicture));
            using var builder = renderGraph.AddRasterRenderPass<Data>("Words over the picture", out var data, file: nameof(OverPicture));
            (data.near, data.wide, data.place, data.dot) = (near, wide, eye.camera.transform.localToWorldMatrix, new Vector4(1f / across, 1f / down));
            builder.UseTexture(near);
            builder.UseTexture(wide);
            builder.SetRenderAttachment(picture, 0);
            builder.AllowGlobalStateModification(true);
            builder.SetRenderFunc(static (Data d, RasterGraphContext c) =>
            {
                c.cmd.SetGlobalTexture(NearId, d.near);
                c.cmd.SetGlobalTexture(WideId, d.wide);
                c.cmd.SetGlobalVector(PictureId, d.dot);
                foreach (var t in things)
                    if (t.mesh != null && t.material != null) c.cmd.DrawMesh(t.mesh, d.place, t.material, t.submesh, t.pass, t.look);
            });
        }
    }
}
