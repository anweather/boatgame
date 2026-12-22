// The worn paths' stones (the path kit's PathStones, C172; first the hill path's, F63): one faceted mesh of small stones on the path's earth, drawn by the island's own material as rock with no path earth over it (_PathStonesHere, set by Shade once the ground's look is handed to every near part), near only, casting its shadow; stood on the ground's fine skin where it holds (FineGround.HeightAt), with the skin's cut banks set with stones and roots (FineGround.Bank).
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public sealed partial class PathStonesStep : RaisingStep
{
    public sealed partial class Made
    {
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
