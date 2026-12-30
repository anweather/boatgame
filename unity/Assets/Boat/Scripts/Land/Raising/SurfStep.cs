using System.Collections;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;

// What the sea is told of an island's ground (B06, B53; ShoreField): its bed and its shore's way as two maps for the sea's shader and as numbers for what floats, and which island's are shown. By a stream with gravel (GravelFine.OverTheSea, -gravel-streams) the shader's map alone says the ground is over the sea and the sea ends (ShoreField.EndsAt, SeaNear.hlsl), so it gives way to the stream.
public sealed class SurfStep : RaisingStep
{
    public sealed class Made
    {
        public Unity.Mathematics.float4[] shore, shoreWays;
        public List<(int at, float high)> streams;
        public byte[] floor;
        public Texture2D map, mapToCome, ways, lies;
        public Vector4 mapRect;
        public SurfBed bed;
    }

    sealed class Hook
    {
        public System.Action<ScriptableRenderContext, Camera> drawn;
    }

    sealed class Drawn
    {
        public RaisedIsland island;
        public readonly SurfShown shown = new();
    }

    static readonly int BedId = Shader.PropertyToID("_SeaBed"), BedRectId = Shader.PropertyToID("_SeaBedRect"), ShoreWayId = Shader.PropertyToID("_SeaShoreWay");

    public override int MakeOrder => 5;
    public override bool MadeBeside => true;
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
        var drawn = islands.Kept<Drawn>();
        drawn.island = null;
        drawn.shown.Gone();
        Shader.SetGlobalVector(BedRectId, Vector4.zero);
        SurfDrawn.Shown(0f);
        SurfDrawn.Floor(null);
    }

    public override void Make(RaisedIsland island)
    {
        var g = island.Of<Made>();
        (g.shore, g.shoreWays) = ShoreKept.Of(island.Kept, BrokenCliffsStep.Shoals(island), island.n, island.step, island.plan.reefAt > 0f || island.plan.laid is { Reefed: true });
        g.streams = GravelFine.OverTheSea(island.plan.made, island.heights, island.n, island.step, island.plan.half);
        g.floor = SeaFloorLies.Of(island.plan.made as ILeftByWater, island.heights, island.n, island.step, island.plan.half);
        if (g.floor != null)
            for (int k = 0; k < g.shoreWays.Length; k++) g.shoreWays[k].w = SeaFloorLies.Near(g.floor, island.n, k) ? 1f : 0f;
    }

    public override IEnumerable RaiseInParts(RaisedIsland island)
    {
        var g = island.Of<Made>();
        var plan = island.plan;
        int n = island.n;
        var turn = InParts.Turn();
        g.mapToCome = RaisedIsland.Map("Sea bed", n, n, TextureFormat.RGBAFloat);
        foreach (var _ in InParts.Filled(g.mapToCome, Seen(g), turn)) yield return null;
        g.ways = RaisedIsland.Map("Sea shore's way", n, n, TextureFormat.RGBAFloat);
        foreach (var _ in InParts.Filled(g.ways, g.shoreWays, turn)) yield return null;
        if (g.floor != null)
        {
            g.lies = RaisedIsland.Map("What lies on the sea's floor", n, n, TextureFormat.RG16);
            foreach (var _ in InParts.Filled(g.lies, g.floor, turn)) yield return null;
            g.floor = null;
        }
        g.bed.cells = new NativeArray<Unity.Mathematics.float4>(g.shore.Length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
        foreach (var _ in InParts.Copied(g.bed.cells, g.shore, turn)) yield return null;
        g.bed.ways = new NativeArray<Unity.Mathematics.float4>(g.shoreWays.Length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
        foreach (var _ in InParts.Copied(g.bed.ways, g.shoreWays, turn)) yield return null;
        float side = n * island.step;
        g.mapRect = new Vector4(plan.centre.x - side * 0.5f, plan.centre.y - side * 0.5f, 1f / side, 1f);
        g.bed.n = n;
        g.bed.step = island.step;
        g.bed.corner = new Unity.Mathematics.float2(g.mapRect.x, g.mapRect.y);
        g.bed.present = true;
        g.map = g.mapToCome;
        g.shore = g.shoreWays = null;
        g.streams = null;
    }

    static Unity.Mathematics.float4[] Seen(Made g)
    {
        if (g.streams.Count == 0) return g.shore;
        var seen = (Unity.Mathematics.float4[])g.shore.Clone();
        foreach (var (at, high) in g.streams) ShoreField.EndsAt(seen, at, high);
        return seen;
    }

    public override void Looked(Islands islands, Vector2 eye)
    {
        if (Application.isPlaying) ShownFor(islands, eye, GameClock.StepAtMost(0.1f));
        else BedFor(islands, eye);
    }

    public override void Drop(RaisedIsland island)
    {
        var drawn = island.owner?.Kept<Drawn>();
        if (drawn != null && drawn.island == island)
        {
            drawn.island = null;
            drawn.shown.Gone();
            Shader.SetGlobalVector(BedRectId, Vector4.zero);
            SurfDrawn.Shown(0f);
            SurfDrawn.Floor(null);
        }
        var g = island.Of<Made>();
        RaisedIsland.Destroy(g.mapToCome);
        RaisedIsland.Destroy(g.ways);
        RaisedIsland.Destroy(g.lies);
        if (g.bed.cells.IsCreated) g.bed.cells.Dispose();
        if (g.bed.ways.IsCreated) g.bed.ways.Dispose();
        g.bed = default;
    }

    static float Away(RaisedIsland b, Vector2 at) => (b.plan.centre - at).magnitude - b.plan.half;

    static void ShownFor(Islands islands, Vector2 at, float seconds)
    {
        var drawn = islands.Kept<Drawn>();
        RaisedIsland nearest = null;
        float nearestAt = float.MaxValue;
        bool drawnHere = false;
        foreach (var b in islands.Raised)
        {
            if (b.owner == null || !b.Stands || b.Of<Made>().map == null) continue;
            drawnHere |= b == drawn.island;
            float away = Away(b, at);
            if (away < nearestAt)
            {
                nearestAt = away;
                nearest = b;
            }
        }
        if (!drawnHere && drawn.island != null)
        {
            drawn.island = null;
            drawn.shown.Gone();
        }
        var wanted = drawn.island != null && (nearest == null || !SurfShown.Takes(Away(drawn.island, at), nearestAt)) ? drawn.island : nearest;
        float share = drawn.island != null ? SurfShown.ByDistance(new IslandSeen(drawn.island.plan), Reach.Away(drawn.island.plan.centre, at, Islands.EyeHigh())) : 0f;
        if (drawn.shown.Step(wanted == drawn.island, share, seconds) && wanted != drawn.island) drawn.island = wanted;
        if (drawn.island == null)
        {
            Shader.SetGlobalVector(BedRectId, Vector4.zero);
            SurfDrawn.Shown(0f);
            SurfDrawn.Floor(null);
            return;
        }
        var g = drawn.island.Of<Made>();
        Shader.SetGlobalTexture(BedId, g.map);
        Shader.SetGlobalTexture(ShoreWayId, g.ways);
        Shader.SetGlobalVector(BedRectId, g.mapRect);
        SurfDrawn.Shown(drawn.shown.Share);
        SurfDrawn.Floor(g.lies);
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
            SurfDrawn.Shown(1f);
            SurfDrawn.Floor(nearest.lies);
        }
        else
        {
            Shader.SetGlobalVector(BedRectId, Vector4.zero);
            SurfDrawn.Shown(0f);
            SurfDrawn.Floor(null);
        }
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
