using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// The steps in an island's paths, raised (704): a flight's trodden earth as a mesh in the land's own material, its stone and wood in the steps' own (Resources "Path steps"), each in two forms and gone past SeenTo; only the near stone and wood throw a shadow. What a foot stands on is the form for afar, baked with the ground.
public sealed partial class PathStepsStep : RaisingStep
{
    public sealed class Shown
    {
        public LandLevels square;
        public Mesh[] earth, things;
        public MeshRenderer earthPart, thingsPart;
        public MeshFilter earthMesh, thingsMesh;
        public int level;
    }

    public sealed partial class Made
    {
        public readonly List<Shown> shown = new();
        public readonly List<Mesh> solids = new();
    }

    static Material things;

    internal static Material Things => things != null ? things : things = Resources.Load<Material>("Path steps");

    static Mesh EarthOf(Form f)
    {
        var mesh = RaisedIsland.MakeMesh("Path steps, earth", f.verts, f.normals, f.colors, f.tris, f.looks, f.overs);
        mesh.RecalculateBounds();
        return mesh;
    }

    internal static Mesh ThingsOf(Form f)
    {
        if (f.tris.Length == 0) return null;
        var mesh = new Mesh { name = "Path steps", hideFlags = HideFlags.DontSave, indexFormat = f.verts.Length > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
        mesh.SetVertices(f.verts);
        mesh.SetNormals(f.normals);
        mesh.SetUVs(0, f.tints);
        mesh.SetUVs(1, f.tells);
        mesh.SetUVs(2, f.grains);
        mesh.SetTriangles(f.tris, 0);
        return mesh;
    }

    static Mesh SolidOf(Piece piece)
    {
        var (earth, lying) = (piece.earth[1], piece.things[1]);
        var verts = new List<Vector3>(earth.verts);
        var tris = new List<int>(earth.tris);
        foreach (int t in lying.tris) tris.Add(t + verts.Count);
        verts.AddRange(lying.verts);
        var solid = new Mesh { name = "Path steps, solid", hideFlags = HideFlags.DontSave, indexFormat = IndexFormat.UInt32 };
        solid.SetVertices(verts);
        solid.SetTriangles(tris, 0);
        return solid;
    }

    public override IEnumerable RaiseInParts(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.pieces == null) yield break;
        var land = FaceShown.Land(island);
        var turn = InParts.Turn();
        foreach (var piece in g.pieces)
        {
            if (turn.Spent)
            {
                yield return null;
                turn.Again();
            }
            var s = new Shown { square = piece.square, earth = System.Array.ConvertAll(piece.earth, EarthOf), things = System.Array.ConvertAll(piece.things, ThingsOf) };
            s.earthPart = RaisedIsland.Part(island.root.transform, "Path steps, earth", s.earth[1], land);
            s.earthMesh = s.earthPart.GetComponent<MeshFilter>();
            s.earthPart.shadowCastingMode = ShadowCastingMode.Off;
            island.near.Add(s.earthPart);
            UnderfootStep.Ground(island, s.earthPart);
            if (s.things[0] != null)
            {
                s.thingsPart = RaisedIsland.Part(island.root.transform, "Path steps", s.things[1], Things);
                s.thingsMesh = s.thingsPart.GetComponent<MeshFilter>();
                s.thingsPart.shadowCastingMode = ShadowCastingMode.Off;
            }
            s.level = 1;
            g.shown.Add(s);
            g.solids.Add(SolidOf(piece));
        }
        g.pieces = null;
    }

    public override IEnumerable<Mesh> Solids(RaisedIsland island) => island.Of<Made>().solids;

    public override IEnumerable<Mesh> DrawnApart(RaisedIsland island)
    {
        foreach (var s in island.Of<Made>().shown)
        {
            foreach (var mesh in s.earth) yield return mesh;
            foreach (var mesh in s.things)
                if (mesh != null) yield return mesh;
        }
    }

    public override IEnumerable CollideInParts(RaisedIsland island)
    {
        var turn = InParts.Turn();
        foreach (var solid in island.Of<Made>().solids)
        {
            if (turn.Spent)
            {
                yield return null;
                turn.Again();
            }
            var on = island.root.AddComponent<MeshCollider>();
            on.sharedMesh = solid;
            island.colliders.Add(on);
        }
    }

    public override void Draw(RaisedIsland island, Camera eye)
    {
        var g = island.Of<Made>();
        if (eye == null || g.shown.Count == 0) return;
        var from = eye.transform.position - island.Centre;
        foreach (var s in g.shown)
        {
            float away = s.square.Away(from);
            bool seen = island.shown && away < SeenTo;
            int level = s.square.At(away, s.level);
            if (level != s.level)
            {
                s.level = level;
                s.earthMesh.sharedMesh = s.earth[level];
                if (s.thingsPart != null)
                {
                    s.thingsMesh.sharedMesh = s.things[level];
                    s.thingsPart.shadowCastingMode = level == 0 ? ShadowCastingMode.On : ShadowCastingMode.Off;
                }
            }
            s.earthPart.forceRenderingOff = !seen;
            if (s.thingsPart != null) s.thingsPart.forceRenderingOff = !seen || away > ThingsTo;
        }
    }

    public override void Drop(RaisedIsland island)
    {
        var g = island.Of<Made>();
        foreach (var s in g.shown)
        {
            foreach (var mesh in s.earth) RaisedIsland.Destroy(mesh);
            foreach (var mesh in s.things) RaisedIsland.Destroy(mesh);
        }
        foreach (var mesh in g.solids) RaisedIsland.Destroy(mesh);
        g.shown.Clear();
        g.solids.Clear();
        g.flights.Clear();
    }
}
