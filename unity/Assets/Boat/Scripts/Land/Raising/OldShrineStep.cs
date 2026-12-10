using UnityEngine;

// The forest island's old shrine on the ledge beside the waterfall (B154), raised from its plan (OldShrine): its dark weathered stones in the forest's stone, its five carved panels cut into the stone with the carving's grooves dark with old dirt, moss on its tops and roots over it; solid to walk into, lit by a torch like any kit stone.
public sealed class OldShrineStep : RaisingStep
{
    public sealed class Made
    {
        public OldShrine shrine;
        public Mesh stone, carving, moss, root;
        public GameObject part;
    }

    public const int PictureWide = 160, PictureHigh = 213;
    public const float Dark = 0.62f;

    public static bool Hidden = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-no-shrine") >= 0;

    static Material stone, carved, moss, root;

    public override int MakeOrder => 26;
    public override int RaiseOrder => 56;

    public override void Begin(Islands islands)
    {
        if (stone != null) return;
        var from = BuildingKit.Of(KitLook.Stone, KitTheme.Forest);
        if (from == null) return;
        stone = new Material(from) { name = "Old shrine stone", hideFlags = HideFlags.DontSave };
        stone.SetTexture("_BaseMap", Weathered());
        stone.SetTextureScale("_BaseMap", Vector2.one);
        stone.SetFloat("_Smoothness", 0.08f);
        carved = new Material(stone) { name = "Old shrine carving", hideFlags = HideFlags.DontSave };
        carved.SetTexture("_BaseMap", Carving());
        carved.SetTextureScale("_BaseMap", Vector2.one);
        moss = Overgrown.Moss(stone, Moss());
        var log = BuildingKit.Of(KitLook.Log, KitTheme.Forest);
        root = Overgrown.Roots(log != null ? log : from);
    }

    public static float Worn(float u, float v)
    {
        float grain = 0.84f + 0.16f * Mathf.PerlinNoise(u * 90f, v * 70f) + 0.08f * (Mathf.PerlinNoise(u * 400f, v * 300f) - 0.5f);
        float streak = Mathf.Clamp01((Mathf.PerlinNoise(u * 140f, v * 3f) - 0.45f) * 2.5f);
        return grain * (1f - 0.28f * streak);
    }

    static Color Lichen(Color c, float u, float v, float keep)
    {
        float lichen = Mathf.Clamp01((Mathf.PerlinNoise(u * 30f + 3f, v * 22f + 7f) - 0.6f) * 5f) * keep;
        float green = Mathf.Clamp01((Mathf.PerlinNoise(u * 12f + 11f, v * 9f + 2f) - 0.55f) * 4f) * keep;
        c = Color.Lerp(c, new Color(1.05f, 1.1f, 0.85f), lichen * 0.4f);
        return Color.Lerp(c, new Color(0.45f, 0.62f, 0.3f), green * 0.45f);
    }

    public static Color Carved(float u, float v)
    {
        int picture = Mathf.Min((int)(u * OldShrine.Pictures), OldShrine.Pictures - 1);
        float pu = u * OldShrine.Pictures - picture;
        float depth = OldShrine.Relief(picture, pu, v);
        float shade = Dark * Worn(u, v) * (1f - 0.6f * depth);
        return Lichen(new Color(shade, shade, shade), u, v, 1f - depth);
    }

    static Texture2D Weathered()
    {
        var t = Paint.Make("Old shrine stone", 256, 256, (u, v) =>
        {
            float shade = Dark * Worn(u, v);
            return Lichen(new Color(shade, shade, shade), u, v, 1f);
        });
        t.hideFlags = HideFlags.DontSave;
        return t;
    }

    static Texture2D Carving()
    {
        var t = Paint.Make("Old shrine carving", PictureWide * OldShrine.Pictures, PictureHigh, Carved);
        t.wrapMode = TextureWrapMode.Clamp;
        t.hideFlags = HideFlags.DontSave;
        return t;
    }

    static Texture2D Moss()
    {
        var t = Paint.Make("Old shrine moss", 128, 128, (u, v) =>
        {
            float a = 0.75f + 0.35f * Mathf.PerlinNoise(u * 24f, v * 24f) + 0.15f * (Mathf.PerlinNoise(u * 90f, v * 90f) - 0.5f);
            return new Color(a, a, a * 0.9f);
        });
        t.hideFlags = HideFlags.DontSave;
        return t;
    }

    public override void Make(RaisedIsland island)
    {
        if (island.plan.tall == null) return;
        island.Of<Made>().shrine = OldShrine.Of(island.plan, xz => WaterfallStep.Drawn(island, xz));
    }

    public override void Raise(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (Hidden || g.shrine == null || stone == null || island.root == null) return;
        var s = g.shrine;
        g.part = new GameObject("Old shrine") { hideFlags = HideFlags.DontSave | HideFlags.NotEditable };
        g.part.transform.SetParent(island.root.transform, false);
        g.stone = s.stone.ToMesh("Old shrine stones");
        g.carving = s.carving.ToMesh("Old shrine carving");
        g.moss = s.moss.ToMesh("Old shrine moss");
        g.root = s.root.ToMesh("Old shrine roots");
        island.near.Add(RaisedIsland.Part(g.part.transform, "Stones", g.stone, stone));
        island.near.Add(RaisedIsland.Part(g.part.transform, "Carving", g.carving, carved));
        var mossPart = RaisedIsland.Part(g.part.transform, "Moss", g.moss, moss);
        mossPart.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        island.near.Add(mossPart);
        island.near.Add(RaisedIsland.Part(g.part.transform, "Roots", g.root, root));
    }

    public override void Collide(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.part == null) return;
        foreach (var s in g.shrine.stones) Solid(g.part.transform, s);
        foreach (var p in g.shrine.panels) Solid(g.part.transform, p.stone);
    }

    static void Solid(Transform parent, OldShrine.Stone s)
    {
        var go = new GameObject("Shrine stone") { hideFlags = HideFlags.DontSave | HideFlags.NotEditable };
        go.transform.SetParent(parent, false);
        go.transform.SetLocalPositionAndRotation(s.at, s.turn);
        go.AddComponent<BoxCollider>().size = s.size;
    }

    public override void Drop(RaisedIsland island)
    {
        var g = island.Of<Made>();
        foreach (var mesh in new[] { g.stone, g.carving, g.moss, g.root }) RaisedIsland.Destroy(mesh);
        g.stone = g.carving = g.moss = g.root = null;
    }
}

public static class OldShrineMeshes
{
    public static Mesh ToMesh(this OldShrine.Piece piece, string name)
    {
        var mesh = new Mesh { name = name, hideFlags = HideFlags.DontSave, indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
        mesh.SetVertices(piece.at);
        mesh.SetNormals(piece.normal);
        mesh.SetUVs(0, piece.uv);
        mesh.SetTriangles(piece.tris, 0);
        mesh.RecalculateTangents();
        mesh.RecalculateBounds();
        return mesh;
    }
}
