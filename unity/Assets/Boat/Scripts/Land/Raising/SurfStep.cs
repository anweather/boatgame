using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public sealed class SurfStep : RaisingStep
{
    public sealed class Made
    {
        public Unity.Mathematics.float4[] shore, shoreWays;
        public Texture2D map, ways;
        public Vector4 mapRect;
        public SurfBed bed;
    }

    sealed class Hook
    {
        public System.Action<ScriptableRenderContext, Camera> drawn;
    }

    static readonly int BedId = Shader.PropertyToID("_SeaBed"), BedRectId = Shader.PropertyToID("_SeaBedRect"), ShoreWayId = Shader.PropertyToID("_SeaShoreWay");

    public override int MakeOrder => 5;
    public override int RaiseOrder => 60;

    public override void Begin(Islands islands)
    {
        if (Application.isPlaying) return;
        var hook = islands.Kept<Hook>();
        hook.drawn ??= (context, cam) => DrawnFor(islands, cam);
        RenderPipelineManager.beginCameraRendering += hook.drawn;
    }

    public override void End(Islands islands)
    {
        var hook = islands.Kept<Hook>();
        if (hook.drawn != null) RenderPipelineManager.beginCameraRendering -= hook.drawn;
        Shader.SetGlobalVector(BedRectId, Vector4.zero);
    }

    public override void Make(RaisedIsland island)
    {
        var g = island.Of<Made>();
        (g.shore, g.shoreWays) = ShoreField.Make(island.heights, island.n, island.step, island.plan.reefAt > 0f);
    }

    public override void Raise(RaisedIsland island)
    {
        var g = island.Of<Made>();
        var plan = island.plan;
        int n = island.n;
        g.map = RaisedIsland.Map("Sea bed", n, n, TextureFormat.RGBAFloat);
        g.map.SetPixelData(g.shore, 0);
        g.map.Apply(false, true);
        g.ways = RaisedIsland.Map("Sea shore's way", n, n, TextureFormat.RGBAFloat);
        g.ways.SetPixelData(g.shoreWays, 0);
        g.ways.Apply(false, true);
        float side = n * island.step;
        g.mapRect = new Vector4(plan.centre.x - side * 0.5f, plan.centre.y - side * 0.5f, 1f / side, 1f);
        g.bed = new SurfBed
        {
            cells = new NativeArray<Unity.Mathematics.float4>(g.shore, Allocator.Persistent), ways = new NativeArray<Unity.Mathematics.float4>(g.shoreWays, Allocator.Persistent), n = n, step = island.step,
            corner = new Unity.Mathematics.float2(g.mapRect.x, g.mapRect.y), present = true,
        };
        g.shore = g.shoreWays = null;
    }

    public override void Looked(Islands islands, Vector2 eye) => BedFor(islands, eye);

    public override void Drop(RaisedIsland island)
    {
        var g = island.Of<Made>();
        RaisedIsland.Destroy(g.map);
        RaisedIsland.Destroy(g.ways);
        if (g.bed.cells.IsCreated) g.bed.cells.Dispose();
        if (g.bed.ways.IsCreated) g.bed.ways.Dispose();
        g.bed = default;
    }

    static void BedFor(Islands islands, Vector2 at)
    {
        Made nearest = null;
        float nearestAt = float.MaxValue;
        foreach (var b in islands.Raised)
        {
            if (b.owner == null) continue;
            var g = b.Of<Made>();
            float away = (b.plan.centre - at).magnitude - b.plan.half;
            if (g.map != null && away < nearestAt)
            {
                nearestAt = away;
                nearest = g;
            }
        }
        if (nearest != null)
        {
            Shader.SetGlobalTexture(BedId, nearest.map);
            Shader.SetGlobalTexture(ShoreWayId, nearest.ways);
            Shader.SetGlobalVector(BedRectId, nearest.mapRect);
        }
        else Shader.SetGlobalVector(BedRectId, Vector4.zero);
    }

    static void DrawnFor(Islands islands, Camera cam)
    {
        if (Application.isPlaying || (cam.cameraType != CameraType.Game && cam.cameraType != CameraType.SceneView)) return;
        BedFor(islands, new Vector2(cam.transform.position.x, cam.transform.position.z));
    }

    public static SurfBed BedAt(Islands islands, Vector2 xz)
    {
        foreach (var b in islands.Raised)
        {
            if (b.owner == null) continue;
            var bed = b.Of<Made>().bed;
            if (!bed.present) continue;
            var d = xz - b.plan.centre;
            float side = bed.n * bed.step * 0.5f;
            if (Mathf.Abs(d.x) < side && Mathf.Abs(d.y) < side) return bed;
        }
        return default;
    }

    public static void BedsNear(Islands islands, Vector2 xz, float within, List<SurfBed> into)
    {
        into.Clear();
        foreach (var b in islands.Raised)
        {
            if (b.owner == null) continue;
            var bed = b.Of<Made>().bed;
            if (!bed.present) continue;
            var d = xz - b.plan.centre;
            float side = bed.n * bed.step * 0.5f;
            if (new Vector2(Mathf.Max(Mathf.Abs(d.x) - side, 0f), Mathf.Max(Mathf.Abs(d.y) - side, 0f)).magnitude <= within) into.Add(bed);
        }
    }
}

public partial class Islands
{
    public SurfBed BedAt(Vector2 xz) => SurfStep.BedAt(this, xz);

    public void BedsNear(Vector2 xz, float within, List<SurfBed> into) => SurfStep.BedsNear(this, xz, within, into);
}
