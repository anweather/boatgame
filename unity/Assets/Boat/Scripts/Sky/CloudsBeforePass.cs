using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

// The clouds in front of land, houses, people and boats (Shaders/CloudsBefore.shader): after everything solid and the sky are drawn and before anything see-through is, the clouds' march again for the half-size picture's places that hold something solid, stopped there, kept from frame to frame, and laid over them.
// CloudFeature adds it only on a frame when CloudsBeforeLand.Before says a mountain in the clouds is in the picture; with none its pictures are let go.
public class CloudsBeforePass : ScriptableRenderPass
{
    const int Trace = 0, Resolve = 1, Lay = 2, FramesKeptUnseen = 120;
    const float MovedTooFar = 2000f, Blend = 0.22f;
    static readonly int Sparse = 2;
    static readonly Vector2[] Turns = { new(0f, 0f), new(1f, 1f), new(1f, 0f), new(0f, 1f) };
    static readonly string[] CloudsKept = { "Clouds before kept 0", "Clouds before kept 1" }, MetKept = { "Clouds before met 0", "Clouds before met 1" };
    static readonly int TracedId = Shader.PropertyToID("_CloudTraced"), HistoryId = Shader.PropertyToID("_CloudHistory"), MetTracedId = Shader.PropertyToID("_CloudMetTraced"), MetHistoryId = Shader.PropertyToID("_CloudMetHistory"),
        BeforeId = Shader.PropertyToID("_CloudsBefore"), MetId = Shader.PropertyToID("_CloudsBeforeMet"), SolidSizeId = Shader.PropertyToID("_CloudSolidSize"), TexelId = Shader.PropertyToID("_CloudTexel"), SparseId = Shader.PropertyToID("_CloudSparse"),
        FrameId = Shader.PropertyToID("_CloudFrame"), BlendId = Shader.PropertyToID("_CloudBlend"), ValidId = Shader.PropertyToID("_CloudHistoryValid"), MovedId = Shader.PropertyToID("_CloudMoved"), StepScaleId = Shader.PropertyToID("_CloudStepScale"),
        StepsMostId = Shader.PropertyToID("_CloudStepsMost"), RightId = Shader.PropertyToID("_CloudViewRight"), UpId = Shader.PropertyToID("_CloudViewUp"), ForwardId = Shader.PropertyToID("_CloudViewForward"), TanId = Shader.PropertyToID("_CloudViewTan"),
        PrevRightId = Shader.PropertyToID("_PrevViewRight"), PrevUpId = Shader.PropertyToID("_PrevViewUp"), PrevForwardId = Shader.PropertyToID("_PrevViewForward"), PrevTanId = Shader.PropertyToID("_PrevViewTan"), DepthId = Shader.PropertyToID("_CameraDepthTexture");
    static readonly MaterialPropertyBlock Own = new();

    public Material material;
    public float scale;
    public bool light;

    readonly RTHandle[] clouds = new RTHandle[2], met = new RTHandle[2];
    int write, width, height, unseen;
    bool valid;
    Eye before;

    public CloudsBeforePass()
    {
        renderPassEvent = RenderPassEvent.BeforeRenderingTransparents;
        ConfigureInput(ScriptableRenderPassInput.Depth);
    }

    public RTHandle Met => valid && unseen == 0 ? met[1 - write] : null;

    struct Eye
    {
        public Vector3 right, up, forward, at;
        public Vector2 tan;

        public static Eye Of(Camera camera)
        {
            var t = camera.transform;
            float up = Mathf.Tan(camera.fieldOfView * 0.5f * Mathf.Deg2Rad);
            return new Eye { right = t.right, up = t.up, forward = t.forward, at = t.position, tan = new Vector2(up * camera.aspect, up) };
        }
    }

    public static bool Seen(Camera camera, MountainCloud mountain, float cloudBase)
    {
        if (mountain == null) return false;
        var eye = Eye.Of(camera);
        var at = World.Of(new Vector2(eye.at.x, eye.at.z));
        at += mountain.at - World.Near(mountain.at, at);
        return CloudsBeforeLand.Before(mountain, cloudBase, new Vector3(at.x, eye.at.y, at.y), eye.forward, eye.tan.x, eye.tan.y, WorldShapes.Now.Radius);
    }

    struct Sizes
    {
        public Vector4 texel, solid;
    }

    public void Unseen()
    {
        valid = false;
        if (unseen < FramesKeptUnseen && ++unseen == FramesKeptUnseen) Release();
    }

    class TraceData
    {
        public Material material;
        public TextureHandle depth;
        public Eye eye;
        public Sizes sizes;
        public Vector4 sparse;
        public float frame, steps, most;
    }

    class ResolveData
    {
        public Material material;
        public TextureHandle traced, tracedMet, kept, keptMet, depth;
        public Eye eye, before;
        public Sizes sizes;
        public Vector4 sparse;
        public float valid;
    }

    class LayData
    {
        public Material material;
        public TextureHandle clouds, met, depth;
        public Sizes sizes;
        public Eye eye;
    }

    static void Draw(RasterCommandBuffer cmd, Material material, int pass, Sizes sizes, Eye eye, TextureHandle depth)
    {
        Own.SetVector(RightId, eye.right);
        Own.SetVector(UpId, eye.up);
        Own.SetVector(ForwardId, eye.forward);
        Own.SetVector(TanId, eye.tan);
        Own.SetVector(TexelId, sizes.texel);
        Own.SetVector(SolidSizeId, sizes.solid);
        Own.SetTexture(DepthId, (Texture)(RTHandle)depth);
        cmd.DrawProcedural(Matrix4x4.identity, material, pass, MeshTopology.Triangles, 3, 1, Own);
    }

    public override void RecordRenderGraph(RenderGraph graph, ContextContainer frameData)
    {
        var camera = frameData.Get<UniversalCameraData>();
        var resources = frameData.Get<UniversalResourceData>();
        var target = camera.cameraTargetDescriptor;
        float part = CloudsChoice.Share(scale, target.height);
        int w = Mathf.Max(16, Mathf.RoundToInt(target.width * part)), h = Mathf.Max(16, Mathf.RoundToInt(target.height * part));
        if (w != width || h != height) valid = false;
        (width, height, unseen) = (w, h, 0);
        var eye = Eye.Of(camera.camera);
        if (!valid || (eye.at - before.at).sqrMagnitude > MovedTooFar * MovedTooFar) (valid, before) = (false, eye);
        var kept = new RenderTextureDescriptor(w, h, GraphicsFormat.R16G16B16A16_SFloat, GraphicsFormat.None);
        for (int k = 0; k < 2; k++)
        {
            RenderingUtils.ReAllocateHandleIfNeeded(ref clouds[k], kept, FilterMode.Bilinear, TextureWrapMode.Clamp, name: CloudsKept[k]);
            RenderingUtils.ReAllocateHandleIfNeeded(ref met[k], kept, FilterMode.Point, TextureWrapMode.Clamp, name: MetKept[k]);
        }
        var small = kept;
        (small.width, small.height) = ((w + Sparse - 1) / Sparse, (h + Sparse - 1) / Sparse);
        var sizes = new Sizes { texel = new Vector4(1f / w, 1f / h, w, h), solid = new Vector4(target.width, target.height, 1f / target.width, 1f / target.height) };
        var turn = Turns[GameClock.Frame % Turns.Length];
        var sparse = new Vector4(turn.x, turn.y, Sparse, 0f);
        var depth = resources.cameraDepthTexture;
        var traced = UniversalRenderer.CreateRenderGraphTexture(graph, small, "Clouds before traced", false, FilterMode.Point);
        var tracedMet = UniversalRenderer.CreateRenderGraphTexture(graph, small, "Clouds before traced met", false, FilterMode.Point);
        TextureHandle next = graph.ImportTexture(clouds[write]), nextMet = graph.ImportTexture(met[write]);
        Traced(graph, traced, tracedMet, depth, eye, sizes, sparse);
        Resolved(graph, traced, tracedMet, next, nextMet, depth, eye, sizes, sparse);
        Laid(graph, resources, next, nextMet, depth, eye, sizes);
        before = eye;
        write = 1 - write;
        valid = true;
    }

    void Traced(RenderGraph graph, TextureHandle traced, TextureHandle tracedMet, TextureHandle depth, Eye eye, Sizes sizes, Vector4 sparse)
    {
        using (var builder = graph.AddRasterRenderPass<TraceData>("Clouds before land: trace", out var data, file: nameof(CloudsBeforePass)))
        {
            data.material = material;
            data.depth = depth;
            data.eye = eye;
            data.sizes = sizes;
            data.sparse = sparse;
            data.frame = GameClock.Frame % 1024;
            data.steps = light ? CloudsLight.StepScale : 1f;
            data.most = light ? CloudsLight.StepsMost : 0f;
            builder.UseTexture(depth, AccessFlags.Read);
            builder.SetRenderAttachment(traced, 0, AccessFlags.Write);
            builder.SetRenderAttachment(tracedMet, 1, AccessFlags.Write);
            builder.SetRenderFunc((TraceData d, RasterGraphContext ctx) =>
            {
                Own.Clear();
                Own.SetFloat(StepScaleId, d.steps);
                Own.SetFloat(StepsMostId, d.most);
                Own.SetVector(SparseId, d.sparse);
                Own.SetFloat(FrameId, d.frame);
                Draw(ctx.cmd, d.material, Trace, d.sizes, d.eye, d.depth);
            });
        }
    }

    void Resolved(RenderGraph graph, TextureHandle traced, TextureHandle tracedMet, TextureHandle next, TextureHandle nextMet, TextureHandle depth, Eye eye, Sizes sizes, Vector4 sparse)
    {
        TextureHandle was = graph.ImportTexture(clouds[1 - write]), wasMet = graph.ImportTexture(met[1 - write]);
        using (var builder = graph.AddRasterRenderPass<ResolveData>("Clouds before land: resolve", out var data, file: nameof(CloudsBeforePass)))
        {
            data.material = material;
            data.traced = traced;
            data.tracedMet = tracedMet;
            data.kept = was;
            data.keptMet = wasMet;
            data.depth = depth;
            data.eye = eye;
            data.before = before;
            data.sizes = sizes;
            data.sparse = sparse;
            data.valid = valid ? 1f : 0f;
            builder.UseTexture(traced, AccessFlags.Read);
            builder.UseTexture(tracedMet, AccessFlags.Read);
            builder.UseTexture(was, AccessFlags.Read);
            builder.UseTexture(wasMet, AccessFlags.Read);
            builder.UseTexture(depth, AccessFlags.Read);
            builder.SetRenderAttachment(next, 0, AccessFlags.Write);
            builder.SetRenderAttachment(nextMet, 1, AccessFlags.Write);
            builder.AllowPassCulling(false);
            builder.SetRenderFunc((ResolveData d, RasterGraphContext ctx) =>
            {
                Own.Clear();
                Own.SetTexture(TracedId, (Texture)(RTHandle)d.traced);
                Own.SetTexture(MetTracedId, (Texture)(RTHandle)d.tracedMet);
                Own.SetTexture(HistoryId, (Texture)(RTHandle)d.kept);
                Own.SetTexture(MetHistoryId, (Texture)(RTHandle)d.keptMet);
                Own.SetVector(SparseId, d.sparse);
                Own.SetFloat(BlendId, Blend);
                Own.SetFloat(ValidId, d.valid);
                Own.SetVector(MovedId, d.eye.at - d.before.at);
                Own.SetVector(PrevRightId, d.before.right);
                Own.SetVector(PrevUpId, d.before.up);
                Own.SetVector(PrevForwardId, d.before.forward);
                Own.SetVector(PrevTanId, d.before.tan);
                Draw(ctx.cmd, d.material, Resolve, d.sizes, d.eye, d.depth);
            });
        }
    }

    void Laid(RenderGraph graph, UniversalResourceData resources, TextureHandle next, TextureHandle nextMet, TextureHandle depth, Eye eye, Sizes sizes)
    {
        using (var builder = graph.AddRasterRenderPass<LayData>("Clouds before land: laid", out var data, file: nameof(CloudsBeforePass)))
        {
            data.material = material;
            data.clouds = next;
            data.met = nextMet;
            data.depth = depth;
            data.sizes = sizes;
            data.eye = eye;
            builder.UseTexture(next, AccessFlags.Read);
            builder.UseTexture(nextMet, AccessFlags.Read);
            builder.UseTexture(depth, AccessFlags.Read);
            builder.SetRenderAttachment(resources.activeColorTexture, 0, AccessFlags.ReadWrite);
            builder.SetRenderAttachmentDepth(resources.activeDepthTexture, AccessFlags.Read);
            builder.AllowPassCulling(false);
            builder.SetRenderFunc((LayData d, RasterGraphContext ctx) =>
            {
                Own.Clear();
                Own.SetTexture(BeforeId, (Texture)(RTHandle)d.clouds);
                Own.SetTexture(MetId, (Texture)(RTHandle)d.met);
                Draw(ctx.cmd, d.material, Lay, d.sizes, d.eye, d.depth);
            });
        }
    }

    public void Release()
    {
        for (int k = 0; k < 2; k++)
        {
            clouds[k]?.Release();
            met[k]?.Release();
            clouds[k] = met[k] = null;
        }
        valid = false;
    }
}
