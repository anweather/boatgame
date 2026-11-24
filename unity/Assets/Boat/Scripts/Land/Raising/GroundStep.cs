using UnityEngine;

public sealed class GroundStep : RaisingStep
{
    public sealed class Made
    {
        public int[] tris, farTris;
        public Vector3[] farVerts, farNormals;
        public Color[] farColors;
        public Vector4[] farLooks;
        public Mesh mesh, far;
        public Renderer farPart;
    }

    public override int MakeOrder => 0;
    public override int RaiseOrder => 0;

    public override void Make(RaisedIsland island)
    {
        var plan = island.plan;
        int n = Islands.GridPoints(plan, out float step);
        island.n = n;
        island.step = step;
        island.heights = new float[n * n];
        island.verts = new Vector3[n * n];
        island.normals = new Vector3[n * n];
        island.colors = new Color[n * n];
        var made = plan.made;
        island.looks = made != null ? new Vector4[n * n] : null;
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                var local = new Vector2(-plan.half + i * step, -plan.half + j * step);
                float h = plan.Shape(plan.centre + local, out float coral, out float rock, out _);
                island.heights[j * n + i] = h;
                island.verts[j * n + i] = new Vector3(local.x, h, local.y);
                island.colors[j * n + i] = new Color(coral, rock, 0f, 1f);
                if (made == null) continue;
                island.looks[j * n + i] = MadeLooks.Drawn(made, local, out bool water);
                if (water) island.colors[j * n + i].a = 0f;
            }
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
                island.normals[j * n + i] = GrassPlan.GroundNormal(island.heights, n, step, i, j);
        island.colorBytes = new Color32[n * n];
        for (int k = 0; k < n * n; k++) island.colorBytes[k] = island.colors[k];
        var g = island.Of<Made>();
        g.tris = Grid(n);
        island.layers = GroundLayers.Make(island.heights, n, step, plan.half, GroundLayers.WeatherFrom(island.worldSeed), plan.seed);
        int m = (n - 1) / 4 + 1;
        g.farVerts = new Vector3[m * m];
        g.farNormals = new Vector3[m * m];
        g.farColors = new Color[m * m];
        g.farLooks = made != null ? new Vector4[m * m] : null;
        for (int j = 0; j < m; j++)
            for (int i = 0; i < m; i++)
            {
                int from = j * 4 * n + i * 4;
                g.farVerts[j * m + i] = island.verts[from];
                g.farNormals[j * m + i] = island.normals[from];
                g.farColors[j * m + i] = island.colors[from];
                if (made != null) g.farLooks[j * m + i] = island.looks[from];
            }
        g.farTris = Grid(m);
    }

    public override void Raise(RaisedIsland island)
    {
        var g = island.Of<Made>();
        var material = island.owner.material;
        g.mesh = RaisedIsland.MakeMesh("Island", island.verts, island.normals, island.colors, g.tris, island.looks);
        var ground = RaisedIsland.Part(island.root.transform, "Ground", g.mesh, material);
        island.ground = ground;
        island.near.Add(ground);
        island.verts = island.normals = null;
        island.colors = null;
        island.looks = null;
        g.tris = null;
    }

    public static void RaiseFar(RaisedIsland island)
    {
        var g = island.Of<Made>();
        g.far = RaisedIsland.MakeMesh("Island, far", g.farVerts, g.farNormals, g.farColors, g.farTris, g.farLooks);
        var farGround = RaisedIsland.Part(island.root.transform, "Ground, far", g.far, island.owner.material);
        island.far.Add(farGround);
        g.farPart = farGround;
        g.farTris = null;
        g.farVerts = g.farNormals = null;
        g.farColors = null;
        g.farLooks = null;
    }

    public override Mesh Solid(RaisedIsland island) => island.Of<Made>().mesh;

    public override void Collide(RaisedIsland island)
    {
        island.collider = island.ground.gameObject.AddComponent<MeshCollider>();
        island.collider.sharedMesh = island.Of<Made>().mesh;
    }

    public override void Drop(RaisedIsland island)
    {
        var g = island.Of<Made>();
        RaisedIsland.Destroy(g.mesh);
        RaisedIsland.Destroy(g.far);
    }

    static int[] Grid(int n)
    {
        var tris = new int[(n - 1) * (n - 1) * 6];
        int t = 0;
        for (int j = 0; j + 1 < n; j++)
            for (int i = 0; i + 1 < n; i++)
            {
                int a = j * n + i, b = a + 1, c = a + n, d = c + 1;
                tris[t++] = a; tris[t++] = c; tris[t++] = b;
                tris[t++] = b; tris[t++] = c; tris[t++] = d;
            }
        return tris;
    }
}
