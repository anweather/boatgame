using System.Collections.Generic;
using UnityEngine;

// The worn paths' stones made off the main thread (C172), the half the core holds: the stones laid on the path's earth or the fine ground, cut into pieces of at most so many corners each; raising and shading them is PathStonesStep.cs.
public sealed partial class PathStonesStep : RaisingStep
{
    public const int MostCornersAFrame = 120000;

    public sealed class Piece
    {
        public Vector3[] verts, normals;
        public Color[] colors;
        public int[] tris;
    }

    public sealed partial class Made
    {
        public List<Piece> pieces;
    }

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
}
