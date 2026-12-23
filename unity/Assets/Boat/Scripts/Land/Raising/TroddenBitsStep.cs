using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What lies loose on a village's trodden ground, raised: a mesh a tile in the island's own material, its colour in the made look's coordinates and the trodden map kept off it (_PathStonesHere), drawn within TroddenShapes.SeenTo of the eye and no farther, casting no shadow; the rain's wetness handed to the ground each frame.
public sealed partial class TroddenBitsStep : RaisingStep
{
    public sealed partial class Made
    {
        public readonly List<(Mesh mesh, MeshRenderer drawn, Vector2 middle)> laid = new();
    }

    static readonly int StonesHereId = Shader.PropertyToID("_PathStonesHere"), MadeLookId = Shader.PropertyToID("_MadeLook");

    public override IEnumerable RaiseInParts(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.tiles == null) yield break;
        var look = new MaterialPropertyBlock();
        look.SetFloat(StonesHereId, 1f);
        look.SetFloat(MadeLookId, 1f);
        foreach (var t in g.tiles)
        {
            var colours = t.colours.Select(c => (Vector4)new Color(c.linear.r, c.linear.g, c.linear.b, 1f)).ToArray();
            var mesh = RaisedIsland.MakeMesh("Trodden bits", t.verts.ToArray(), t.normals.ToArray(), Enumerable.Repeat(new Color(0f, 0f, 0f, 1f), t.verts.Count).ToArray(), t.tris.ToArray(), colours);
            mesh.RecalculateBounds();
            var drawn = RaisedIsland.Part(island.root.transform, "Trodden bits", mesh, island.owner.material);
            drawn.SetPropertyBlock(look);
            drawn.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            drawn.enabled = false;
            g.laid.Add((mesh, drawn, t.middle));
            yield return null;
        }
        g.tiles = null;
    }

    static readonly int WetId = Shader.PropertyToID("_TroddenWet");
    static readonly UnityEngine.Rendering.GlobalKeyword Ground = UnityEngine.Rendering.GlobalKeyword.Create("TRODDEN_GROUND");

    static bool compiledIn;

    public override void EveryFrame(Islands islands)
    {
        if (compiledIn != TroddenLook.Shown) Shader.SetKeyword(Ground, compiledIn = TroddenLook.Shown);
        if (compiledIn) Shader.SetGlobalVector(WetId, new Vector4(TroddenLook.Wet.x, TroddenLook.Wet.y, TroddenLook.Wet.z, 1f));
    }

    public override void Draw(RaisedIsland island, Camera eye)
    {
        var laid = island.Of<Made>().laid;
        if (laid.Count == 0 || eye == null) return;
        var at = island.root.transform.InverseTransformPoint(eye.transform.position);
        var here = new Vector2(at.x, at.z);
        foreach (var (_, drawn, middle) in laid) drawn.enabled = island.shown && (middle - here).sqrMagnitude < TroddenShapes.SeenTo * TroddenShapes.SeenTo;
    }

    public override void Drop(RaisedIsland island)
    {
        var laid = island.Of<Made>().laid;
        foreach (var (mesh, _, _) in laid) RaisedIsland.Destroy(mesh);
        laid.Clear();
    }
}
