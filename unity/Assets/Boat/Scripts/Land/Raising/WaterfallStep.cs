using System.Collections.Generic;
using UnityEngine;

// The forest island's waterfall and stream (B151): the sheet of water leaving the step's lip and falling into its pool, the pool's still water with the white water where the fall strikes it, the stream's water in its bed from the spring to the cove, and the spray and mist thrown up from the pool, in which a low sun behind the eye makes a rainbow; all laid from the island's plan (TallLand), drawn on the world's clock.
public sealed class WaterfallStep : RaisingStep
{
    public sealed class Made
    {
        public FallsShape shape;
        public Mesh sheet, pool, stream, mist;
        public Texture2D parting;
        public float partingLength;
    }

    public const float DrawnWithin = 4000f;

    public static bool Hidden = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-no-falls") >= 0;

    static readonly int ClockId = Shader.PropertyToID("_FallsClock"), FootId = Shader.PropertyToID("_FallsFoot"), KindId = Shader.PropertyToID("_Kind"), PartsId = Shader.PropertyToID("_StreamParts"), PartsMapId = Shader.PropertyToID("_StreamPartsMap"), PartsLengthId = Shader.PropertyToID("_StreamPartsLength");

    Material sheet, pool, stream, mist;

    public override int MakeOrder => 25;
    public override int RaiseOrder => 55;
    public override int DrawRound => 1;

    public override void Begin(Islands islands)
    {
        if (islands.fallsWater != null && sheet == null)
        {
            sheet = Kind(islands.fallsWater, 0f);
            pool = Kind(islands.fallsWater, 1f);
            stream = Kind(islands.fallsWater, 2f);
        }
        if (islands.fallsMist != null && mist == null) mist = new Material(islands.fallsMist) { hideFlags = HideFlags.DontSave };
    }

    static Material Kind(Material from, float kind)
    {
        var m = new Material(from) { hideFlags = HideFlags.DontSave };
        m.SetFloat(KindId, kind);
        return m;
    }

    public override void Make(RaisedIsland island)
    {
        if (island.plan.tall != null) island.Of<Made>().shape = FallsShape.Of(island.plan, (xz) => Drawn(island, xz));
        else if (island.plan.Grown != null) island.Of<Made>().shape = FallsShape.OfGrown(island.plan, (xz) => Drawn(island, xz));
    }

    public override void Raise(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.shape == null) return;
        g.sheet = g.shape.sheet.ToMesh("Waterfall sheet");
        g.pool = g.shape.pool.ToMesh("Waterfall pool");
        g.stream = g.shape.stream.ToMesh("Stream");
        g.mist = g.shape.mist.ToMesh("Waterfall mist");
        if (StreamParting.On && island.plan.tall != null) Parting(island, g);
    }

    static void Parting(RaisedIsland island, Made g)
    {
        var rocks = island.Of<RocksStep.Made>().rocks;
        if (rocks == null) return;
        var line = island.plan.tall.stream;
        float length = 0f;
        for (int k = 1; k < line.Count; k++) length += (line[k] - line[k - 1]).magnitude;
        var stones = new List<(Vector2, float)>();
        foreach (var r in rocks.rocks)
            if (r.kind == IslandRocks.Kind.Stone) stones.Add((new Vector2(r.at.x, r.at.z) + island.plan.centre, 0.25f * (r.size.x + r.size.z)));
        var on = StreamParting.OnTheRibbon(line, stones, FallsShape.StreamWide);
        g.parting = StreamParting.Map(on, length, FallsShape.StreamWide);
        g.partingLength = length;
        Debug.Log($"STREAM parting: {on.Count} stones on the ribbon, {length:F0} m, a map {g.parting.width} by {g.parting.height}");
    }

    public override void EveryFrame(Islands islands) => Shader.SetGlobalFloat(ClockId, (float)(GameClock.Now % 3600.0));

    public override void Draw(RaisedIsland island, Camera eye)
    {
        var g = island.Of<Made>();
        if (Hidden || !island.shown || g.sheet == null || sheet == null || island.root == null) return;
        var foot = g.shape.Foot(island.plan);
        var e = eye.transform.position;
        if (new Vector2(e.x - foot.x, e.z - foot.z).magnitude > DrawnWithin) return;
        Shader.SetGlobalVector(FootId, new Vector4(foot.x, foot.z, FallsShape.WhiteWater, foot.y));
        var m = island.root.transform.localToWorldMatrix;
        if (g.parting != null)
        {
            stream.SetFloat(PartsId, 1f);
            stream.SetTexture(PartsMapId, g.parting);
            stream.SetFloat(PartsLengthId, g.partingLength);
        }
        Graphics.DrawMesh(g.stream, m, stream, 0, eye, 0, null, false, false);
        Graphics.DrawMesh(g.pool, m, pool, 0, eye, 0, null, false, false);
        Graphics.DrawMesh(g.sheet, m, sheet, 0, eye, 0, null, false, false);
        if (mist != null) Graphics.DrawMesh(g.mist, m, mist, 0, eye, 0, null, false, false);
    }

    public override void Drop(RaisedIsland island)
    {
        var g = island.Of<Made>();
        foreach (var mesh in new[] { g.sheet, g.pool, g.stream, g.mist })
            RaisedIsland.Destroy(mesh);
        g.sheet = g.pool = g.stream = g.mist = null;
        if (g.parting != null) RaisedIsland.Destroy(g.parting);
        g.parting = null;
    }

    public static float Drawn(RaisedIsland island, Vector2 xz)
    {
        if (island.heights == null) return island.plan.Height(xz);
        var local = xz - island.plan.centre;
        float fx = (local.x + island.plan.half) / island.step, fy = (local.y + island.plan.half) / island.step;
        int n = island.n;
        int i = Mathf.Clamp((int)fx, 0, n - 2), j = Mathf.Clamp((int)fy, 0, n - 2);
        float u = Mathf.Clamp01(fx - i), v = Mathf.Clamp01(fy - j);
        float a = island.heights[j * n + i], b = island.heights[j * n + i + 1], c = island.heights[(j + 1) * n + i], d = island.heights[(j + 1) * n + i + 1];
        return IslandPlan.Between(a, b, c, d, u, v);
    }
}

public partial class Islands
{
    public Material fallsWater, fallsMist;
}

public static class FallsMeshes
{
    public static Mesh ToMesh(this FallsShape.Piece piece, string name)
    {
        var mesh = new Mesh { name = name, hideFlags = HideFlags.DontSave };
        mesh.SetVertices(piece.at);
        mesh.SetUVs(0, piece.uv);
        mesh.SetUVs(1, piece.more);
        mesh.SetColors(piece.tint);
        mesh.SetTriangles(piece.tris, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        var b = mesh.bounds;
        b.Expand(new Vector3(16f, 24f, 16f));
        mesh.bounds = b;
        return mesh;
    }
}
