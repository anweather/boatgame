using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

// The clouds' own pass (phase 2 of docs/design/reports/Realistic sky and weather.md), on URP's Render Graph: for
// the game camera, trace the clouds at low resolution with a different start each frame, blend the
// result into a history kept from frame to frame (reprojected by the camera's turning, and by its moving
// against each cloud at the distance the trace saw it, F37: flying, near clouds move across the view; looked up by direction, so the clouds
// kept at one picture size are still good at the next, PictureDrawn, and only the half written next is made anew, #1647), and hand it to the skybox (Sky.shader), which looks it
// up by direction. Traced before anything solid is drawn, since it reads nothing of the picture: between the solid things and the sky it broke their pass in two, and an Apple card then stores and loads every sample of colour and depth (#1647). Shipped games do the same: Horizon traced 1 pixel in 16 and reprojected, Red Dead 2
// traced at half resolution with a clamped history. For other cameras (the sky's reflection probe, the
// Scene view) it only says "no clouds from the pass", and the skybox marches them itself, more cheaply.
//
// Added to the URP renderer by the scene builder (CloudsPart, R02).
public class CloudFeature : ScriptableRendererFeature
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    [Tooltip("The clouds' resolution on each axis, as a share of the screen's.")]
    [Range(0.25f, 1f)] public float scale = 0.5f;
    [Tooltip("How much of each new frame goes into the kept clouds; the rest is the history. Lower is smoother but slower to follow.")]
    [Range(0.02f, 1f)] public float blend = 0.15f;
    [Tooltip("The same for the rays at sunrise and sunset: they're smooth, so they're kept longer.")]
    [Range(0.02f, 1f)] public float raysBlend = 0.03f;
    [Tooltip("Trace only one pixel in four of the clouds' picture each frame (each is traced anew every fourth frame, and kept from the history between): a quarter of the tracing. Off: every pixel every frame.")]
    public bool quarter = true;
    public static bool FullDetail;
    public static bool Still;
    const int TracesInEditor = 32;
    const float MovedTooFar = 2000f, ReflectedStepScale = 0.35f;
    const int LinePass = 3, OverPassIndex = 4, RaysPass = 9, OpenPass = 11;
    public Shader shader, beforeLand;

    Material material, before;
    CloudsBeforePass land;
    CloudPass pass;
    readonly CloudsSpread spread = new();
    NoCloudsPass none;
    OverPass over;
    LandLitPass lit;
    System.Func<(RTHandle clouds, TextureHandle seen)> latest;

    public override void Create()
    {
        if (shader == null) shader = Shader.Find("Hidden/Boat/Cloud Pass");
        if (shader != null && material == null) material = CoreUtils.CreateEngineMaterial(shader);
        pass ??= new CloudPass { renderPassEvent = RenderPassEvent.BeforeRenderingPrePasses };
        none ??= new NoCloudsPass { renderPassEvent = RenderPassEvent.BeforeRenderingSkybox };
        over ??= new OverPass { renderPassEvent = RenderPassEvent.AfterRenderingTransparents };
    }

    public static bool DepthAlone(Camera camera) => camera.targetTexture is { } into && into.graphicsFormat == GraphicsFormat.None;

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        if (material == null || !theSky.Here || DepthAlone(renderingData.cameraData.camera)) return;
        if (theSky.InScene.eyeInTheWhite && renderingData.cameraData.cameraType == CameraType.Game)
        {
            renderer.EnqueuePass(none);
            return;
        }
        if (renderingData.cameraData.cameraType == CameraType.Game)
        {
            pass.material = material;
            pass.scale = scale;
            pass.theSky = theSky;
            pass.light = CloudsLight.On;
            float eye = renderingData.cameraData.camera.transform.position.y;
            bool round = theSky.InScene.RoundAMountain;
            pass.round = round;
            var sky = theSky.InScene;
            pass.aloft = sky != null && StormAloft.Seen(eye, theSky.CloudBase, sky.StormsStand, CloudSea.Strength);
            bool struck = pass.aloft && StormAloft.Lit(GameClock.World, sky.LastFlash);
            pass.untraced = CloudSea.Untraced(pass.light, CloudSea.SeenFrom(eye, theSky.CloudBase), struck);
            pass.blend = CloudSea.Blend(pass.light, CloudSea.SeenFrom(eye, theSky.CloudBase), CloudFluff.Blended(pass.light ? CloudsLight.Blend : blend), struck);
            pass.raysBlend = raysBlend;
            pass.traces = Application.isPlaying ? 1 : TracesInEditor;
            pass.quarter = quarter && !FullDetail;
            pass.side = pass.light ? CloudsLight.Sparse : !pass.quarter ? 1 : spread.Next(GameClock.FrameTookSeconds, pass.untraced > 0f || GameClock.FramesFixed || !Application.isPlaying);
            if (pass.side == CloudsSpread.Many) pass.untraced = -CloudsSpread.Between;
            pass.leavesOut = CloudsBehindLand.LeftOut(SystemInfo.graphicsDeviceType, pass.light, Application.isPlaying) && !(CloudSea.Strength > 0f && FromAbove(renderingData.cameraData.camera, theSky));
            pass.renderPassEvent = pass.leavesOut ? RenderPassEvent.BeforeRenderingSkybox : RenderPassEvent.BeforeRenderingPrePasses;
            pass.ConfigureInput(pass.leavesOut ? ScriptableRenderPassInput.Depth : ScriptableRenderPassInput.None);
            renderer.EnqueuePass(pass);
            LandLitPass.Put(ref lit, renderer, material, latest ??= () => (pass.Latest, pass.SeenNow), eye, theSky.CloudBase);
            if (round) BeforeLand(renderer, renderingData.cameraData.camera);
            if (CloudSea.Strength > 0f && FromAbove(renderingData.cameraData.camera, theSky))
            {
                over.material = material;
                over.clouds = pass;
                over.round = round;
                over.land = land;
                over.coast = theSky.InScene is { mountainStands: true } && !round;
                renderer.EnqueuePass(over);
            }
        }
        else renderer.EnqueuePass(none);
    }

    void BeforeLand(ScriptableRenderer renderer, Camera camera)
    {
        if (!CloudsBeforePass.Seen(camera, theSky.InScene.Mountain, theSky.CloudBase))
        {
            land?.Unseen();
            return;
        }
        if (beforeLand == null) beforeLand = Shader.Find(CloudsBeforeLand.Shader);
        if (beforeLand == null) return;
        if (before == null) before = CoreUtils.CreateEngineMaterial(beforeLand);
        land ??= new CloudsBeforePass();
        land.material = before;
        land.scale = scale;
        land.light = CloudsLight.On;
        renderer.EnqueuePass(land);
    }

    static bool FromAbove(Camera camera, ISky sky) => camera.transform.position.y > sky.CloudBase;

    static bool NoSkyIn(in View view, ISky sky)
    {
        if (CloudSea.Strength > 0f && view.at.y > sky.CloudBase) return false;
        return !SkyInPicture.Any(view.right, view.up, view.forward, view.tan, SkyInPicture.Lowest(WorldShapes.Now.HorizonDip(view.at.y - SkyFaces.SeaLevel)));
    }

    protected override void Dispose(bool disposing)
    {
        pass?.Release();
        land?.Release();
        CoreUtils.Destroy(before);
        before = null;
        CoreUtils.Destroy(material);
        material = null;
    }

    static readonly int CloudsId = Shader.PropertyToID("_CloudsTex"),
        TracedId = Shader.PropertyToID("_CloudTraced"), HistoryId = Shader.PropertyToID("_CloudHistory"),
        TexelId = Shader.PropertyToID("_CloudTexel"), BlendId = Shader.PropertyToID("_CloudBlend"),
        ValidId = Shader.PropertyToID("_CloudHistoryValid"), FrameId = Shader.PropertyToID("_CloudFrame"),
        RightId = Shader.PropertyToID("_CloudViewRight"), UpId = Shader.PropertyToID("_CloudViewUp"),
        ForwardId = Shader.PropertyToID("_CloudViewForward"), TanId = Shader.PropertyToID("_CloudViewTan"),
        PrevRightId = Shader.PropertyToID("_PrevViewRight"), PrevUpId = Shader.PropertyToID("_PrevViewUp"),
        PrevForwardId = Shader.PropertyToID("_PrevViewForward"), PrevTanId = Shader.PropertyToID("_PrevViewTan"),
        StepScaleId = Shader.PropertyToID("_CloudStepScale"), StepsMostId = Shader.PropertyToID("_CloudStepsMost"),
        RaysId = Shader.PropertyToID("_CloudRaysTex"), RaysTracedId = Shader.PropertyToID("_CloudRaysTraced"),
        HazeLineId = Shader.PropertyToID("_HazeLine"),
        RaysHistoryId = Shader.PropertyToID("_CloudRaysHistory"), RaysBlendId = Shader.PropertyToID("_CloudRaysBlend"), MovedId = Shader.PropertyToID("_CloudMoved"), FreshSoftId = Shader.PropertyToID("_CloudFreshSoft");

    static class Parts
    {
        static readonly GlobalKeyword Rays = GlobalKeyword.Create(SkyParts.Rays), Flash = GlobalKeyword.Create(SkyParts.Flash), Aloft = GlobalKeyword.Create(SkyParts.Aloft),
            Kept = GlobalKeyword.Create(SkyParts.Kept), KeptRays = GlobalKeyword.Create(SkyParts.KeptRays), KeptStars = GlobalKeyword.Create(SkyParts.KeptStars), KeptRaysStars = GlobalKeyword.Create(SkyParts.KeptRaysStars), StarsHeld = GlobalKeyword.Create(SkyParts.StarsHeld);
        static readonly Rect OnePixel = new(0f, 0f, 1f, 1f);

        public static void Draw(RasterCommandBuffer cmd, Material material, int pass, MaterialPropertyBlock own, bool rays, bool flash, bool everyMix, bool aloft = false)
        {
            if (everyMix)
            {
                cmd.EnableScissorRect(OnePixel);
                foreach (var mix in SkyParts.Mixes) Draw(cmd, material, pass, own, mix.rays, mix.flash, false);
                if (pass == 0)
                    foreach (bool flashing in new[] { true, false }) Draw(cmd, material, pass, own, false, flashing, false, true);
                cmd.DisableScissorRect();
            }
            cmd.SetKeyword(Aloft, aloft);
            cmd.SetKeyword(Rays, rays);
            cmd.SetKeyword(Flash, flash);
            cmd.DrawProcedural(Matrix4x4.identity, material, pass, MeshTopology.Triangles, 3, 1, own);
        }

        public static void Flashing(IBaseCommandBuffer cmd, bool flash) => cmd.SetKeyword(Flash, flash);

        public static void LowSunRays(RasterCommandBuffer cmd, Material material, bool unseen)
        {
            if (unseen) cmd.EnableScissorRect(OnePixel);
            cmd.DrawProcedural(Matrix4x4.identity, material, RaysPass, MeshTopology.Triangles, 3, 1);
            if (unseen) cmd.DisableScissorRect();
        }

        public static void Skybox(IBaseCommandBuffer cmd, bool fromPass, bool rays)
        {
            string drawn = SkyParts.Skybox(fromPass, rays, ManyStars.Switched, DarkNights.Switched);
            cmd.SetKeyword(Kept, drawn == SkyParts.Kept);
            cmd.SetKeyword(KeptRays, drawn == SkyParts.KeptRays);
            cmd.SetKeyword(KeptStars, drawn == SkyParts.KeptStars);
            cmd.SetKeyword(KeptRaysStars, drawn == SkyParts.KeptRaysStars);
            cmd.SetKeyword(StarsHeld, drawn == SkyParts.StarsHeld);
        }
    }

    struct View
    {
        public Vector3 right, up, forward, at;
        public Vector2 tan;

        public static View Of(Camera c)
        {
            var t = c.transform;
            float tanY = Mathf.Tan(c.fieldOfView * 0.5f * Mathf.Deg2Rad);
            return new View { right = t.right, up = t.up, forward = t.forward, at = t.position, tan = new Vector2(tanY * c.aspect, tanY) };
        }
    }

    class CloudPass : ScriptableRenderPass
    {
        static readonly string[] CloudsKept = { "Clouds kept 0", "Clouds kept 1" }, RaysKept = { "Rays kept 0", "Rays kept 1" };
        public Material material;
        public float scale, blend, raysBlend, untraced;
        public bool quarter, light, leavesOut, round, aloft;
        public int traces = 1, side = 1;
        public ISky theSky;
        static readonly Vector2[] Turns = { new(0f, 0f), new(1f, 1f), new(1f, 0f), new(0f, 1f) };
        static readonly int SparseId = Shader.PropertyToID("_CloudSparse");
        static readonly MaterialPropertyBlock ResolveInputs = new();

        readonly RTHandle[] history = new RTHandle[2], raysHistory = new RTHandle[2];
        int write;
        bool valid;
        View before;
        int width, height;
        float share = 1f;

        string mixesDrawnFor;
        bool mixesDrawnRound;
        int framesDrawn;

        CloudsComputed jobs;
        bool jobsAsked;

        class TraceData
        {
            public bool rays, flash, everyMix, aloft;
            public Material material;
            public View view, before;
            public float frame;
            public Vector4 sparse, texel;
            public float stepScale, stepsMost;
            public ComputeShader job;
            public (int across, int down) groups;
            public TextureHandle clouds, raysMarched, raysTraced;

            public void Look(IBaseCommandBuffer cmd)
            {
                cmd.SetGlobalVector(RightId, view.right);
                cmd.SetGlobalVector(UpId, view.up);
                cmd.SetGlobalVector(ForwardId, view.forward);
                cmd.SetGlobalVector(TanId, view.tan);
                cmd.SetGlobalVector(PrevRightId, before.right);
                cmd.SetGlobalVector(PrevUpId, before.up);
                cmd.SetGlobalVector(PrevForwardId, before.forward);
                cmd.SetGlobalVector(PrevTanId, before.tan);
                cmd.SetGlobalFloat(FrameId, frame);
                cmd.SetGlobalFloat(StepScaleId, stepScale);
                cmd.SetGlobalFloat(StepsMostId, stepsMost);
                cmd.SetGlobalVector(SparseId, sparse);
                cmd.SetGlobalVector(TexelId, texel);
            }
        }

        class ResolveData
        {
            public bool rays, skyboxRays, everyMix;
            public Material material;
            public TextureHandle traced, kept, raysTraced, raysKept;
            public Vector4 texel;
            public float blend, raysBlend, valid;
            public Vector3 moved;
        }

        public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
        {
            var cameraData = frameData.Get<UniversalCameraData>();
            var target = cameraData.cameraTargetDescriptor;
            float part = CloudsChoice.Share(scale, target.height);
            int w = Mathf.Max(16, Mathf.RoundToInt(target.width * part)), h = Mathf.Max(16, Mathf.RoundToInt(target.height * part));
            var desc = new RenderTextureDescriptor(w, h, GraphicsFormat.R16G16B16A16_SFloat, GraphicsFormat.None);
            var raysDesc = new RenderTextureDescriptor(w, h, CloudsAtOnce.On ? GraphicsFormat.R16G16_SFloat : GraphicsFormat.R16_SFloat, GraphicsFormat.None);
            var seenDesc = new RenderTextureDescriptor(w, h, GraphicsFormat.R16G16_SFloat, GraphicsFormat.None);
            bool stepped = share != PictureDrawn.Share && !Still;
            if ((w != width || h != height) && !stepped) valid = false;
            share = PictureDrawn.Share;
            width = w;
            height = h;
            if (!valid) Sized(1 - write, desc, raysDesc);
            bool everyMix = Application.isPlaying && (mixesDrawnFor != SkyLooks.Shown || mixesDrawnRound != round);
            if (everyMix)
            {
                mixesDrawnFor = SkyLooks.Shown;
                mixesDrawnRound = round;
                framesDrawn = 0;
            }
            bool skyboxRays = Application.isPlaying ? SkyParts.SkyboxRays(framesDrawn++, SkyParts.RaysNow) : SkyParts.RaysNow;
            HazeLine(renderGraph, everyMix);

            if (Still && valid)
            {
                Hold(renderGraph, skyboxRays);
                return;
            }
            var view = View.Of(cameraData.camera);
            if (Application.isPlaying && !everyMix && history[1 - write] != null && NoSkyIn(view, theSky))
            {
                Hold(renderGraph, skyboxRays);
                valid = false;
                return;
            }
            if (traces > 1) valid = false;
            if (valid && (view.at - before.at).sqrMagnitude > MovedTooFar * MovedTooFar) valid = false;
            if (!valid) before = view;
            int step = side;
            var tracedDesc = desc;
            tracedDesc.width = (w + step - 1) / step;
            tracedDesc.height = (h + step - 1) / step;
            var raysTracedDesc = seenDesc;
            raysTracedDesc.width = tracedDesc.width;
            raysTracedDesc.height = tracedDesc.height;
            if (!jobsAsked) jobs = CloudsComputed.Load();
            jobsAsked = true;
            bool computed = jobs != null && !round && !aloft && CloudsComputed.Holds(SkyLooks.Shown);
            tracedDesc.enableRandomWrite = raysTracedDesc.enableRandomWrite = computed;
            var open = Open(renderGraph, frameData.Get<UniversalResourceData>(), tracedDesc, w, h, step);
            for (int t = 0; t < traces; t++)
            {
                Sized(write, desc, raysDesc);
                var turn = quarter ? Turns[(GameClock.Frame + t) % 4] : Vector2.zero;
                if (light) (turn.x, turn.y) = CloudsLight.Turn(GameClock.Frame + t);
                else if (step == CloudsSpread.Many) (turn.x, turn.y) = CloudsSpread.Turn(GameClock.Frame + t);
                var sparse = new Vector4(turn.x, turn.y, step, untraced);
                var traced = UniversalRenderer.CreateRenderGraphTexture(renderGraph, tracedDesc, "Clouds traced", false, FilterMode.Bilinear);
                var kept = renderGraph.ImportTexture(history[1 - write]);
                var next = renderGraph.ImportTexture(history[write]);
                var raysTraced = UniversalRenderer.CreateRenderGraphTexture(renderGraph, raysTracedDesc, "Rays traced", false, FilterMode.Bilinear);
                SeenNow = raysTraced;
                var raysKept = renderGraph.ImportTexture(raysHistory[1 - write]);
                var raysNext = renderGraph.ImportTexture(raysHistory[write]);

                if (computed) Compute(renderGraph, traced, raysTraced, everyMix && t == 0, t, view, sparse, w, h);
                else
                {
                    using var builder = renderGraph.AddRasterRenderPass<TraceData>("Clouds: trace", out var data, file: nameof(CloudFeature));
                    Asked(data, everyMix && t == 0, t, view, sparse, w, h);
                    builder.SetRenderAttachment(traced, 0, AccessFlags.Write);
                    builder.SetRenderAttachment(raysTraced, 1, AccessFlags.Write);
                    if (open.IsValid()) builder.UseTexture(open, AccessFlags.Read);
                    builder.AllowGlobalStateModification(true);
                    builder.SetRenderFunc((TraceData d, RasterGraphContext ctx) =>
                    {
                        d.Look(ctx.cmd);
                        if (d.everyMix) Parts.LowSunRays(ctx.cmd, d.material, true);
                        Parts.Draw(ctx.cmd, d.material, 0, null, d.rays, d.flash, d.everyMix, d.aloft);
                        if (d.rays) Parts.LowSunRays(ctx.cmd, d.material, false);
                    });
                }

                using (var builder = renderGraph.AddRasterRenderPass<ResolveData>("Clouds: resolve", out var data, file: nameof(CloudFeature)))
                {
                    data.material = material;
                    data.rays = SkyParts.RaysNow;
                    data.skyboxRays = skyboxRays;
                    data.everyMix = everyMix && t == 0;
                    data.traced = traced;
                    data.kept = kept;
                    data.raysTraced = raysTraced;
                    data.raysKept = raysKept;
                    data.raysBlend = light ? CloudsLight.RaysBlend : quarter ? Mathf.Min(1f, raysBlend * 0.625f * step * step) : raysBlend;
                    data.texel = new Vector4(1f / w, 1f / h, w, h);
                    data.blend = blend;
                    data.valid = valid ? 1f : 0f;
                    data.moved = view.at - before.at;
                    builder.UseTexture(traced, AccessFlags.Read);
                    builder.UseTexture(kept, AccessFlags.Read);
                    builder.UseTexture(raysTraced, AccessFlags.Read);
                    builder.UseTexture(raysKept, AccessFlags.Read);
                    if (open.IsValid()) builder.UseTexture(open, AccessFlags.Read);
                    builder.SetRenderAttachment(next, 0, AccessFlags.Write);
                    builder.SetRenderAttachment(raysNext, 1, AccessFlags.Write);
                    builder.AllowGlobalStateModification(true);
                    builder.AllowPassCulling(false);
                    builder.SetGlobalTextureAfterPass(next, CloudsId);
                    builder.SetGlobalTextureAfterPass(raysNext, RaysId);
                    builder.SetRenderFunc((ResolveData d, RasterGraphContext ctx) =>
                    {
                        var own = ResolveInputs;
                        own.Clear();
                        own.SetTexture(TracedId, (Texture)(RTHandle)d.traced);
                        own.SetTexture(HistoryId, (Texture)(RTHandle)d.kept);
                        own.SetVector(TexelId, d.texel);
                        own.SetTexture(RaysTracedId, (Texture)(RTHandle)d.raysTraced);
                        own.SetTexture(RaysHistoryId, (Texture)(RTHandle)d.raysKept);
                        own.SetFloat(BlendId, d.blend);
                        own.SetFloat(RaysBlendId, d.raysBlend);
                        own.SetFloat(ValidId, d.valid);
                        own.SetVector(MovedId, d.moved);
                        own.SetFloat(FreshSoftId, CloudFluff.FreshSoft);
                        Parts.Draw(ctx.cmd, d.material, 1, own, d.rays, false, d.everyMix);
                        Parts.Skybox(ctx.cmd, true, d.skyboxRays);
                    });
                }

                before = view;
                write = 1 - write;
                valid = true;
            }
        }

        class OpenData
        {
            public Material material;
            public TextureHandle solid;
            public Vector4 size;
        }

        static readonly int OpenId = Shader.PropertyToID("_CloudOpen"), OpenAskedId = Shader.PropertyToID("_CloudOpenAsked"), SolidId = Shader.PropertyToID("_CloudSolid"), SolidSizeId = Shader.PropertyToID("_CloudSolidSize");
        static readonly MaterialPropertyBlock OpenInputs = new();

        TextureHandle Open(RenderGraph renderGraph, UniversalResourceData resources, RenderTextureDescriptor traced, int w, int h, int step)
        {
            bool asked = leavesOut && resources.cameraDepthTexture.IsValid();
            Shader.SetGlobalFloat(OpenAskedId, asked ? 1f : 0f);
            if (!asked) return TextureHandle.nullHandle;
            var solid = resources.cameraDepthTexture.GetDescriptor(renderGraph);
            var tiles = new RenderTextureDescriptor(CloudsBehindLand.Tiles(traced.width), CloudsBehindLand.Tiles(traced.height), GraphicsFormat.R8_UNorm, GraphicsFormat.None);
            var open = UniversalRenderer.CreateRenderGraphTexture(renderGraph, tiles, "Clouds: where the sky is open", false);
            using var builder = renderGraph.AddRasterRenderPass<OpenData>("Clouds: where the sky is open", out var data, file: nameof(CloudFeature));
            data.material = material;
            data.solid = resources.cameraDepthTexture;
            data.size = new Vector4(solid.width, solid.height, CloudsBehindLand.Tile * step * (float)solid.width / w, CloudsBehindLand.Tile * step * (float)solid.height / h);
            builder.UseTexture(data.solid, AccessFlags.Read);
            builder.SetRenderAttachment(open, 0, AccessFlags.Write);
            builder.SetGlobalTextureAfterPass(open, OpenId);
            builder.SetRenderFunc((OpenData d, RasterGraphContext ctx) =>
            {
                var own = OpenInputs;
                own.Clear();
                own.SetTexture(SolidId, (Texture)(RTHandle)d.solid);
                own.SetVector(SolidSizeId, d.size);
                ctx.cmd.DrawProcedural(Matrix4x4.identity, d.material, OpenPass, MeshTopology.Triangles, 3, 1, own);
            });
            return open;
        }

        void Asked(TraceData data, bool everyMix, int t, in View view, Vector4 sparse, int w, int h)
        {
            data.material = material;
            data.rays = SkyParts.RaysNow;
            data.flash = SkyParts.FlashNow;
            data.everyMix = everyMix;
            data.view = view;
            data.before = before;
            data.frame = (GameClock.Frame + t) % 1024;
            data.sparse = sparse;
            data.stepScale = light ? CloudsLight.StepScale : 1f;
            data.stepsMost = light ? CloudsLight.StepsMost : 0f;
            data.texel = new Vector4(1f / w, 1f / h, w, h);
        }

        static readonly int CloudsComputedId = Shader.PropertyToID("_CloudsComputed"), RaysComputedId = Shader.PropertyToID("_RaysComputed"),
            RaysMarchedId = Shader.PropertyToID("_RaysMarched"), RaysAskedId = Shader.PropertyToID("_RaysAsked");

        void Compute(RenderGraph renderGraph, TextureHandle clouds, TextureHandle raysTraced, bool everyMix, int t, in View view, Vector4 sparse, int w, int h)
        {
            var size = raysTraced.GetDescriptor(renderGraph);
            var groups = CloudsComputed.Groups(size.width, size.height);
            bool marches = SkyParts.RaysNow || everyMix;
            var marched = renderGraph.defaultResources.whiteTexture;
            if (marches)
            {
                size.format = GraphicsFormat.R16_SFloat;
                size.name = "Rays marched";
                marched = renderGraph.CreateTexture(size);
                using var builder = renderGraph.AddComputePass<TraceData>("Clouds: a low sun's rays, computed", out var data, file: nameof(CloudFeature));
                Asked(data, everyMix, t, view, sparse, w, h);
                data.job = jobs.rays;
                data.groups = data.rays ? groups : (1, 1);
                data.raysMarched = marched;
                builder.UseTexture(marched, AccessFlags.Write);
                builder.AllowGlobalStateModification(true);
                builder.SetRenderFunc((TraceData d, ComputeGraphContext ctx) =>
                {
                    d.Look(ctx.cmd);
                    ctx.cmd.SetComputeTextureParam(d.job, 0, RaysComputedId, d.raysMarched);
                    ctx.cmd.DispatchCompute(d.job, 0, d.groups.across, d.groups.down, 1);
                });
            }
            using (var builder = renderGraph.AddComputePass<TraceData>("Clouds: trace, computed", out var data, file: nameof(CloudFeature)))
            {
                Asked(data, everyMix, t, view, sparse, w, h);
                data.job = jobs.trace;
                data.groups = groups;
                data.clouds = clouds;
                data.raysTraced = raysTraced;
                data.raysMarched = marched;
                builder.UseTexture(marched, AccessFlags.Read);
                builder.UseTexture(clouds, AccessFlags.Write);
                builder.UseTexture(raysTraced, AccessFlags.Write);
                builder.AllowGlobalStateModification(true);
                builder.SetRenderFunc((TraceData d, ComputeGraphContext ctx) =>
                {
                    d.Look(ctx.cmd);
                    ctx.cmd.SetComputeTextureParam(d.job, 0, CloudsComputedId, d.clouds);
                    ctx.cmd.SetComputeTextureParam(d.job, 0, RaysComputedId, d.raysTraced);
                    ctx.cmd.SetComputeTextureParam(d.job, 0, RaysMarchedId, d.raysMarched);
                    ctx.cmd.SetComputeFloatParam(d.job, RaysAskedId, d.rays ? 1f : 0f);
                    if (d.everyMix)
                    {
                        Parts.Flashing(ctx.cmd, !d.flash);
                        ctx.cmd.DispatchCompute(d.job, 0, 1, 1, 1);
                    }
                    Parts.Flashing(ctx.cmd, d.flash);
                    ctx.cmd.DispatchCompute(d.job, 0, d.groups.across, d.groups.down, 1);
                });
            }
        }

        void Sized(int which, RenderTextureDescriptor clouds, RenderTextureDescriptor rays)
        {
            RenderingUtils.ReAllocateHandleIfNeeded(ref history[which], clouds, FilterMode.Bilinear, TextureWrapMode.Clamp, name: CloudsKept[which]);
            RenderingUtils.ReAllocateHandleIfNeeded(ref raysHistory[which], rays, FilterMode.Bilinear, TextureWrapMode.Clamp, name: RaysKept[which]);
        }

        class LineData
        {
            public Material material;
            public Vector4 line;
            public bool flash, everyMix;
        }

        class ReadData
        {
            public RTHandle line;
            public System.Action<AsyncGPUReadbackRequest> done;
        }

        RTHandle line;
        readonly Vector4[] lineRead = new Vector4[FarHaze.Ways * FarHaze.CloudLooks];
        System.Action<AsyncGPUReadbackRequest> readDone;

        void HazeLine(RenderGraph renderGraph, bool everyMix)
        {
            RenderingUtils.ReAllocateHandleIfNeeded(ref line, new RenderTextureDescriptor(FarHaze.Ways, FarHaze.CloudLooks, GraphicsFormat.R32G32B32A32_SFloat, GraphicsFormat.None), FilterMode.Point, TextureWrapMode.Repeat, name: "Far haze");
            var drawn = renderGraph.ImportTexture(line);
            using (var builder = renderGraph.AddRasterRenderPass<LineData>("Far haze: the sky over the line", out var data, file: nameof(CloudFeature)))
            {
                data.material = material;
                data.flash = SkyParts.FlashNow;
                data.everyMix = everyMix;
                data.line = new Vector4(FarHaze.Ways, FarHaze.OverTheLine, FarHaze.CloudLooks, 0f);
                builder.SetRenderAttachment(drawn, 0, AccessFlags.Write);
                builder.AllowGlobalStateModification(true);
                builder.AllowPassCulling(false);
                builder.SetRenderFunc((LineData d, RasterGraphContext ctx) =>
                {
                    ctx.cmd.SetGlobalFloat(StepScaleId, 1f);
                    ctx.cmd.SetGlobalFloat(StepsMostId, 0f);
                    ctx.cmd.SetGlobalVector(HazeLineId, d.line);
                    Parts.Draw(ctx.cmd, d.material, LinePass, null, false, d.flash, d.everyMix);
                });
            }
            using (var builder = renderGraph.AddUnsafePass<ReadData>("Far haze: read back", out var data, file: nameof(CloudFeature)))
            {
                data.line = line;
                builder.UseTexture(drawn, AccessFlags.Read);
                builder.AllowPassCulling(false);
                readDone ??= Read;
                data.done = readDone;
                builder.SetRenderFunc((ReadData d, UnsafeGraphContext ctx) => CommandBufferHelpers.GetNativeCommandBuffer(ctx.cmd).RequestAsyncReadback(d.line.rt, d.done));
            }
        }

        void Read(AsyncGPUReadbackRequest r)
        {
            if (r.hasError || !SkyInScene.Handed.Here) return;
            r.GetData<Vector4>().CopyTo(lineRead);
            SkyInScene.Handed.InScene.Far.DrawnSideBySide(lineRead);
        }

        class HeldData
        {
            public bool rays;
        }

        void Hold(RenderGraph renderGraph, bool raysSeen)
        {
            var clouds = renderGraph.ImportTexture(history[1 - write]);
            var rays = renderGraph.ImportTexture(raysHistory[1 - write]);
            SeenNow = TextureHandle.nullHandle;
            using var builder = renderGraph.AddUnsafePass<HeldData>("Clouds: held still", out var data, file: nameof(CloudFeature));
            data.rays = raysSeen;
            builder.UseTexture(clouds, AccessFlags.Read);
            builder.UseTexture(rays, AccessFlags.Read);
            builder.AllowGlobalStateModification(true);
            builder.AllowPassCulling(false);
            builder.SetGlobalTextureAfterPass(clouds, CloudsId);
            builder.SetGlobalTextureAfterPass(rays, RaysId);
            builder.SetRenderFunc((HeldData d, UnsafeGraphContext ctx) =>
            {
                Parts.Skybox(ctx.cmd, true, d.rays);
                ctx.cmd.SetGlobalFloat(StepScaleId, 1f);
            });
        }

        public RTHandle Latest => history[1 - write];

        public TextureHandle SeenNow { get; private set; }

        public void Release()
        {
            line?.Release();
            line = null;
            for (int i = 0; i < 2; i++)
            {
                history[i]?.Release();
                history[i] = null;
                raysHistory[i]?.Release();
                raysHistory[i] = null;
            }
            valid = false;
        }
    }

    class NoCloudsPass : ScriptableRenderPass
    {
        class Data { }

        public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
        {
            using var builder = renderGraph.AddUnsafePass<Data>("Clouds: none", out _, file: nameof(CloudFeature));
            builder.AllowGlobalStateModification(true);
            builder.AllowPassCulling(false);
            builder.SetRenderFunc((Data d, UnsafeGraphContext ctx) =>
            {
                Parts.Skybox(ctx.cmd, false, false);
                ctx.cmd.SetGlobalFloat(StepScaleId, ReflectedStepScale);
                ctx.cmd.SetGlobalFloat(StepsMostId, CloudsLight.ReflectedStepsMost(ReflectedStepScale));
            });
        }
    }

    class OverPass : ScriptableRenderPass
    {
        public Material material;
        public CloudPass clouds;
        public CloudsBeforePass land;
        public bool round, coast;
        static readonly int OverId = Shader.PropertyToID("_CloudsOver"), MetId = Shader.PropertyToID("_CloudsBeforeMet");
        static readonly GlobalKeyword Coast = GlobalKeyword.Create(SkyParts.Coast);
        static readonly MaterialPropertyBlock Inputs = new();

        class Data
        {
            public Material material;
            public TextureHandle clouds;
            public CloudsBeforePass land;
            public bool round, coast;
        }

        public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
        {
            var latest = clouds?.Latest;
            if (latest == null) return;
            var resources = frameData.Get<UniversalResourceData>();
            using var builder = renderGraph.AddRasterRenderPass<Data>("Clouds: over the sea", out var data, file: nameof(CloudFeature));
            data.material = material;
            data.clouds = renderGraph.ImportTexture(latest);
            data.land = land;
            data.round = round;
            data.coast = coast;
            builder.AllowGlobalStateModification(true);
            builder.UseTexture(data.clouds, AccessFlags.Read);
            builder.SetRenderAttachment(resources.activeColorTexture, 0, AccessFlags.ReadWrite);
            builder.SetRenderAttachmentDepth(resources.activeDepthTexture, AccessFlags.Read);
            builder.AllowPassCulling(false);
            builder.SetRenderFunc((Data d, RasterGraphContext ctx) =>
            {
                var own = Inputs;
                own.Clear();
                own.SetTexture(OverId, (Texture)(RTHandle)d.clouds);
                if (d.round) own.SetTexture(MetId, d.land?.Met is { } met ? met : Texture2D.blackTexture);
                ctx.cmd.SetKeyword(Coast, d.coast);
                ctx.cmd.DrawProcedural(Matrix4x4.identity, d.material, OverPassIndex, MeshTopology.Triangles, 3, 1, own);
            });
        }
    }
}
