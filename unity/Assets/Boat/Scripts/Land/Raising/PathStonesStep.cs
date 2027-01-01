// The worn paths' stones (the path kit's PathStones, C172; first the hill path's, F63): one faceted mesh of small stones on the path's earth, drawn by the island's own material as rock with no path earth over it (_PathStonesHere, set by Shade once the ground's look is handed to every near part), near only, casting its shadow; stood on the ground's fine skin where it holds (FineGround.HeightAt), with the skin's cut banks set with stones and roots (FineGround.Bank).
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public sealed partial class PathStonesStep : RaisingStep
{
    public sealed partial class Made
    {
        public readonly List<MeshRenderer> drawn = new();
        public readonly Dictionary<(int x, int z), Near> nearDrawn = new();
    }

    public sealed class Near
    {
        public LandLevels square;
        public MeshRenderer drawn;
        public MeshFilter filter;
        public Mesh[] meshes;
        public int level;
        public List<MeshRenderer> shade;

        public void Drop()
        {
            foreach (var mesh in meshes) RaisedIsland.Destroy(mesh);
            foreach (var one in shade)
            {
                if (one == null) continue;
                RaisedIsland.Destroy(one.GetComponent<MeshFilter>().sharedMesh);
                RaisedIsland.Destroy(one.gameObject);
            }
            if (drawn != null) RaisedIsland.Destroy(drawn.gameObject);
        }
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
        var shown = island.Of<LandShownStep.Made>();
        var turn = InParts.Turn();
        foreach (var piece in g.pieces)
        {
            if (turn.Spent)
            {
                yield return null;
                turn.Again();
            }
            var meshes = MeshesOf(piece);
            var drawn = RaisedIsland.Part(island.root.transform, "Path stones", meshes[0], island.owner.material);
            drawn.shadowCastingMode = ShadowCastingMode.Off;
            g.drawn.Add(drawn);
            island.near.Add(drawn);
            shown.Add(piece.square, drawn, meshes);
            foreach (var one in Thrown(island, piece))
            {
                island.near.Add(one);
                shown.Throws(one);
            }
            piece.square.levels.Clear();
        }
        g.pieces = null;
    }

    static List<MeshRenderer> Thrown(RaisedIsland island, Piece piece)
    {
        var thrown = piece.shade.ConvertAll(one =>
        {
            var mesh = RaisedIsland.MakeMesh("Path stones' shade", one.verts, one.normals, one.colors, one.tris);
            mesh.RecalculateBounds();
            mesh.UploadMeshData(true);
            var drawn = RaisedIsland.Part(island.root.transform, "Path stones' shade", mesh, island.owner.material);
            drawn.shadowCastingMode = ShadowCastingMode.ShadowsOnly;
            return drawn;
        });
        piece.shade.Clear();
        return thrown;
    }

    static Mesh[] MeshesOf(Piece piece)
    {
        var meshes = new Mesh[piece.levels.Count];
        for (int l = 0; l < meshes.Length; l++)
        {
            var level = piece.levels[l];
            if (level.tris.Length == 0) continue;
            meshes[l] = RaisedIsland.MakeMesh("Path stones", level.verts, level.normals, level.colors, level.tris);
            meshes[l].RecalculateBounds();
        }
        return meshes;
    }

    readonly List<Vector2> eyes = new();

    public override bool Busy(RaisedIsland island) => island.Of<Made>().near is { Waiting: true };

    public override void EveryFrame(Islands islands)
    {
        using var cost = Cost.Of("PathStonesStep.EveryFrame");
        Islands.Eyes(eyes);
        bool atOnce = !Application.isPlaying || GameClock.Scripted;
        foreach (var island in islands.Raised)
        {
            var g = island.Of<Made>();
            if (g.near == null || !island.Stands) continue;
            g.near.Look(eyes[0] - island.plan.centre, atOnce);
            while (g.near.Left(out var gone, out _))
                if (g.nearDrawn.Remove(gone, out var was)) was.Drop();
            if (!atOnce && (!g.near.Ready || !FrameShare.Now.Begin("PathStonesStep.Near", GameClock.Frame, GameClock.WorkerSeconds))) continue;
            while (g.near.Arrived(out var at, out var piece))
            {
                if (g.near.Why is { } why) Debug.LogException(why);
                if (piece == null) continue;
                g.nearDrawn[at] = Raised(island, piece);
                if (!atOnce) break;
            }
            if (!atOnce) FrameShare.Now.End(GameClock.WorkerSeconds);
        }
    }

    static Near Raised(RaisedIsland island, Piece piece)
    {
        var near = new Near { square = piece.square, meshes = MeshesOf(piece) };
        near.drawn = RaisedIsland.Part(island.root.transform, "Path stones", near.meshes[0], island.owner.material);
        near.drawn.shadowCastingMode = ShadowCastingMode.Off;
        near.shade = Thrown(island, piece);
        near.filter = near.drawn.GetComponent<MeshFilter>();
        var block = new MaterialPropertyBlock();
        near.drawn.SetPropertyBlock(island.Shading);
        near.drawn.GetPropertyBlock(block);
        block.SetFloat(StonesHereId, 1f);
        near.drawn.SetPropertyBlock(block);
        near.square.levels.Clear();
        piece.levels.Clear();
        return near;
    }

    public override void Draw(RaisedIsland island, Camera eye)
    {
        var g = island.Of<Made>();
        if (eye == null || g.nearDrawn.Count == 0) return;
        var from = eye.transform.position - island.Centre;
        foreach (var near in g.nearDrawn.Values)
        {
            int level = near.square.At(near.square.Away(from), near.level);
            if (level != near.level) near.filter.sharedMesh = near.meshes[near.level = level];
            if (near.drawn.forceRenderingOff != island.shown) continue;
            near.drawn.forceRenderingOff = !island.shown;
            foreach (var one in near.shade) one.forceRenderingOff = !island.shown;
        }
    }

    public override void Drop(RaisedIsland island)
    {
        var g = island.Of<Made>();
        g.drawn.Clear();
        foreach (var near in g.nearDrawn.Values) near.Drop();
        g.nearDrawn.Clear();
        g.near = null;
    }
}
