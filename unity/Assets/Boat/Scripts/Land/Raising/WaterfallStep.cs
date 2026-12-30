using System.Collections.Generic;
using UnityEngine;

// The forest island's waterfall and stream (B151): the sheet of water leaving the step's lip and falling into its pool, the pool's still water with the white water where the fall strikes it, the stream's water in its bed from the spring to the cove, and the spray and mist thrown up from the pool, in which a low sun behind the eye makes a rainbow; all laid from the island's plan (TallLand), drawn on the world's clock.
public sealed partial class WaterfallStep : RaisingStep
{
    public sealed partial class Made
    {
        public Mesh sheet, pool, stream, mist;

        public Mesh[] Every => new[] { sheet, pool, stream, mist, wall, wallFar, green, steps, bed };
    }

    static readonly int ClockId = Shader.PropertyToID("_FallsClock"), FootId = Shader.PropertyToID("_FallsFoot"), KindId = Shader.PropertyToID("_Kind");

    Material sheet, pool, stream, mist;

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

    public override void Raise(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.home != null) RaiseHome(g);
        if (g.shape == null) return;
        g.sheet = g.shape.sheet.ToMesh("Waterfall sheet");
        g.pool = g.shape.pool.ToMesh("Waterfall pool");
        g.stream = g.shape.stream.ToMesh("Stream");
        g.mist = g.shape.mist.ToMesh("Waterfall mist");
    }

    public override IEnumerable<Mesh> DrawnApart(RaisedIsland island) => island.Of<Made>().Every;

    public override void EveryFrame(Islands islands) => Shader.SetGlobalFloat(ClockId, (float)(GameClock.Now % 3600.0));

    public override void Draw(RaisedIsland island, Camera eye)
    {
        var g = island.Of<Made>();
        if (g.home != null && g.sheet != null && !Hidden && island.root != null) DrawHome(island, g, eye);
        if (g.shape == null || Hidden || !island.shown || g.sheet == null || sheet == null || island.root == null) return;
        var foot = g.shape.Foot(island.plan);
        var e = eye.transform.position;
        if (new Vector2(e.x - foot.x, e.z - foot.z).magnitude > DrawnWithin) return;
        Shader.SetGlobalVector(FootId, new Vector4(foot.x, foot.z, FallsShape.WhiteWater, foot.y));
        var m = island.root.transform.localToWorldMatrix;
        Graphics.DrawMesh(g.stream, m, stream, 0, eye, 0, null, false, false);
        Graphics.DrawMesh(g.pool, m, pool, 0, eye, 0, null, false, false);
        Graphics.DrawMesh(g.sheet, m, sheet, 0, eye, 0, null, false, false);
        if (mist != null) Graphics.DrawMesh(g.mist, m, mist, 0, eye, 0, null, false, false);
    }

    public override void Drop(RaisedIsland island)
    {
        var g = island.Of<Made>();
        foreach (var mesh in g.Every) RaisedIsland.Destroy(mesh);
        g.sheet = g.pool = g.stream = g.mist = g.wall = g.wallFar = g.green = g.steps = g.bed = null;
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
