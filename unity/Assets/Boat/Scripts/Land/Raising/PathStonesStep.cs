// The worn paths' stones (the path kit's PathStones, C172; first the hill path's, F63): one faceted mesh of small stones on the path's earth, drawn by the island's own material as rock with no path earth over it (_PathStonesHere, set by Shade once the ground's look is handed to every near part), near only, casting its shadow; stood on the ground's fine skin where it holds (FineGround.HeightAt), with the skin's cut banks set with stones and roots (FineGround.Bank).
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public sealed class PathStonesStep : RaisingStep
{
    public const int MostCornersAFrame = 120000;

    public sealed class Piece
    {
        public Vector3[] verts, normals;
        public Color[] colors;
        public int[] tris;
    }

    public sealed class Made
    {
        public List<Piece> pieces;
        public readonly List<Mesh> meshes = new();
        public readonly List<MeshRenderer> drawn = new();
    }

    public static void Shade(RaisedIsland island)
    {
        var block = new MaterialPropertyBlock();
        foreach (var drawn in island.Of<Made>().drawn)
        {
            drawn.GetPropertyBlock(block);
            block.SetFloat(StonesHereId, 1f);
            drawn.SetPropertyBlock(block);
        }
    }

    static readonly int StonesHereId = Shader.PropertyToID("_PathStonesHere");

    public override int MakeOrder => 60;
    public override int RaiseOrder => 20;

    public override void Make(RaisedIsland island)
    {
        var plan = island.plan;
        var fine = island.fine;
        System.Func<Vector2, float> groundAt = local => fine != null && fine.HeightAt(local, out float h) ? h : IslandRocks.GroundAt(island.heights, island.n, island.step, plan.half, local);
        var stones = PathStones.Of(plan.WornPaths(), groundAt, plan.centre);
        if (fine != null)
        {
            stones ??= new PathStones();
            fine.Bank(stones);
        }
        var g = island.Of<Made>();
        g.pieces = stones == null || stones.verts.Count == 0 ? null : Cut(stones, MostCornersAFrame);
    }

    public static List<Piece> Cut(PathStones stones, int most)
    {
        var pieces = new List<Piece>();
        if (stones.verts.Count <= most)
        {
            pieces.Add(new Piece { verts = stones.verts.ToArray(), normals = stones.normals.ToArray(), colors = stones.colors.ToArray(), tris = stones.tris.ToArray() });
            return pieces;
        }
        int count = stones.verts.Count;
        var at = new int[count];
        var stamp = new int[count];
        int round = 1;
        var verts = new List<Vector3>();
        var normals = new List<Vector3>();
        var colors = new List<Color>();
        var tris = new List<int>();
        void Close()
        {
            if (tris.Count == 0) return;
            pieces.Add(new Piece { verts = verts.ToArray(), normals = normals.ToArray(), colors = colors.ToArray(), tris = tris.ToArray() });
            verts.Clear();
            normals.Clear();
            colors.Clear();
            tris.Clear();
            round++;
        }
        for (int i = 0; i + 2 < stones.tris.Count; i += 3)
        {
            if (verts.Count + 3 > most) Close();
            for (int k = 0; k < 3; k++)
            {
                int from = stones.tris[i + k];
                if (stamp[from] != round)
                {
                    stamp[from] = round;
                    at[from] = verts.Count;
                    verts.Add(stones.verts[from]);
                    normals.Add(stones.normals[from]);
                    colors.Add(stones.colors[from]);
                }
                tris.Add(at[from]);
            }
        }
        Close();
        return pieces;
    }

    public override IEnumerable RaiseInParts(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.pieces == null) yield break;
        bool first = true;
        foreach (var piece in g.pieces)
        {
            if (!first) yield return null;
            first = false;
            var mesh = RaisedIsland.MakeMesh("Path stones", piece.verts, piece.normals, piece.colors, piece.tris);
            g.meshes.Add(mesh);
            var drawn = RaisedIsland.Part(island.root.transform, "Path stones", mesh, island.owner.material);
            g.drawn.Add(drawn);
            island.near.Add(drawn);
        }
        g.pieces = null;
    }

    public override void Drop(RaisedIsland island)
    {
        var g = island.Of<Made>();
        foreach (var mesh in g.meshes) RaisedIsland.Destroy(mesh);
        g.meshes.Clear();
        g.drawn.Clear();
    }
}
