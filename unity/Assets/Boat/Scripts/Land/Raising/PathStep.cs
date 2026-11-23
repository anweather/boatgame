using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public sealed class PathStep : RaisingStep
{
    public sealed class Made
    {
        public Vector3[] verts, normals;
        public Color[] colors;
        public int[] tris;
        public Mesh mesh;
    }

    public override int MakeOrder => 60;
    public override int RaiseOrder => 20;

    public override void Make(RaisedIsland island)
    {
        if (island.plan.path != null) Worn(island.plan, island, island.Of<Made>());
    }

    public override void Raise(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.verts == null) return;
        g.mesh = RaisedIsland.MakeMesh("Hill path", g.verts, g.normals, g.colors, g.tris);
        var worn = RaisedIsland.Part(island.root.transform, "Hill path", g.mesh, island.owner.material);
        worn.shadowCastingMode = ShadowCastingMode.Off;
        island.near.Add(worn);
    }

    public override void Drop(RaisedIsland island) => RaisedIsland.Destroy(island.Of<Made>().mesh);

    static void Worn(IslandPlan plan, RaisedIsland g, Made made)
    {
        var path = plan.path;
        var verts = new List<Vector3>();
        var normals = new List<Vector3>();
        var colors = new List<Color>();
        var tris = new List<int>();
        float Height(Vector2 local) => IslandRocks.GroundAt(g.heights, g.n, g.step, plan.half, local);
        Vector3 NormalAt(Vector2 local)
        {
            float d = g.step;
            float dx = (Height(local + new Vector2(d, 0f)) - Height(local - new Vector2(d, 0f))) / (2f * d);
            float dz = (Height(local + new Vector2(0f, d)) - Height(local - new Vector2(0f, d))) / (2f * d);
            return new Vector3(-dx, 1f, -dz).normalized;
        }
        float[] across = { -1f, -0.55f, 0f, 0.55f, 1f };
        float[] wear = { 0f, 0.85f, 1f, 0.85f, 0f };
        int rows = 0;
        for (int i = 0; i + 1 < path.points.Count; i++)
            for (int half = 0; half < 2; half++)
            {
                if (half == 1 && i + 2 < path.points.Count) continue;
                var a = path.points[i];
                var b = path.points[i + 1];
                var at = half == 0 ? a : b;
                var side = path.Side(half == 0 ? i : i + 1);
                float wide = HillPath.Worn * (0.8f + 0.45f * (IslandPlan.Noise(new Vector2(at.x, at.z) * 0.21f) + 0.5f));
                for (int j = 0; j < across.Length; j++)
                {
                    var local = new Vector2(at.x, at.z) + side * (across[j] * wide) - plan.centre;
                    verts.Add(new Vector3(local.x, Height(local) + HillPath.Tread, local.y));
                    normals.Add(NormalAt(local));
                    colors.Add(new Color(0f, 0f, wear[j], 1f));
                }
                rows++;
            }
        int w = across.Length;
        for (int r = 0; r + 1 < rows; r++)
            for (int j = 0; j + 1 < w; j++)
            {
                int q = r * w + j;
                tris.Add(q); tris.Add(q + 1); tris.Add(q + w);
                tris.Add(q + 1); tris.Add(q + w + 1); tris.Add(q + w);
            }
        const int fan = 28;
        var middle = path.Top - plan.centre;
        int centre = verts.Count;
        verts.Add(new Vector3(middle.x, Height(middle) + HillPath.Tread, middle.y));
        normals.Add(NormalAt(middle));
        colors.Add(new Color(0f, 0f, 0.9f, 1f));
        for (int k = 0; k < fan; k++)
        {
            float a = k * Mathf.PI * 2f / fan;
            var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            for (int ring = 1; ring <= 2; ring++)
            {
                float r = HillPath.Pad * (ring == 1 ? 0.55f : 0.85f) * (0.85f + 0.3f * (IslandPlan.Noise(way * 2.3f + new Vector2(17f, 5f)) + 0.5f));
                var local = middle + way * r;
                verts.Add(new Vector3(local.x, Height(local) + HillPath.Tread, local.y));
                normals.Add(NormalAt(local));
                colors.Add(new Color(0f, 0f, ring == 1 ? 0.75f : 0f, 1f));
            }
        }
        for (int k = 0; k < fan; k++)
        {
            int inner = centre + 1 + k * 2, outer = inner + 1;
            int nextInner = centre + 1 + (k + 1) % fan * 2, nextOuter = nextInner + 1;
            tris.Add(centre); tris.Add(nextInner); tris.Add(inner);
            tris.Add(inner); tris.Add(nextInner); tris.Add(outer);
            tris.Add(outer); tris.Add(nextInner); tris.Add(nextOuter);
        }
        made.verts = verts.ToArray();
        made.normals = normals.ToArray();
        made.colors = colors.ToArray();
        made.tris = tris.ToArray();
    }
}
