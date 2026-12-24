// The worn paths' stones (the path kit's PathStones, C172; first the hill path's, F63): one faceted mesh of small stones on the path's earth, drawn by the island's own material as rock with no path earth over it (_PathStonesHere, set by Shade once the ground's look is handed to every near part), near only, casting its shadow; stood on the ground's fine skin where it holds (FineGround.HeightAt), with the skin's cut banks set with stones and roots (FineGround.Bank).
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public sealed partial class PathStonesStep : RaisingStep
{
    public sealed partial class Made
    {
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

    public const int SquaresAFrame = 12;

    public override IEnumerable RaiseInParts(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.pieces == null) yield break;
        var shown = island.Of<LandShownStep.Made>();
        foreach (var piece in g.pieces)
        {
            if (g.drawn.Count > 0 && g.drawn.Count % SquaresAFrame == 0) yield return null;
            var meshes = new Mesh[piece.levels.Count];
            for (int l = 0; l < meshes.Length; l++)
            {
                var level = piece.levels[l];
                if (level.tris.Length == 0) continue;
                meshes[l] = RaisedIsland.MakeMesh("Path stones", level.verts, level.normals, level.colors, level.tris);
                meshes[l].RecalculateBounds();
            }
            var drawn = RaisedIsland.Part(island.root.transform, "Path stones", meshes[0], island.owner.material);
            g.drawn.Add(drawn);
            island.near.Add(drawn);
            shown.Add(piece.square, drawn, meshes);
            piece.square.levels.Clear();
        }
        g.pieces = null;
    }

    public override void Drop(RaisedIsland island)
    {
        island.Of<Made>().drawn.Clear();
    }
}
