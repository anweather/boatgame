using System.Collections.Generic;
using UnityEngine;

// A great city's squares lived in handed to Unity (#1790, SquaresLaid): each square's things and its houses each whole near by and plain past that, all in the one table of the looks' colours and so a draw each (a city's own painted piece keeps its picture), the houses a block far off, all gone where they are a dot; its water drawn by the falls' own shader from the material kept in Resources, so that a build has it; and the boxes a body meets.
public sealed class CitySquaresDrawn
{
    public const string Kept = "Square water";
    const int BoxesAJob = 16;
    static readonly int KindId = Shader.PropertyToID("_Kind");

    readonly CityJobs jobs;
    readonly SquaresLaid squares;
    readonly Transform root;
    Transform all, solid;
    Material still, falling;
    SquareWaterKept water;

    public CitySquaresDrawn(CityJobs jobs, SquaresLaid squares, Transform root)
    {
        this.jobs = jobs;
        this.squares = squares;
        this.root = root;
    }

    public void Queue()
    {
        jobs.Add(new LayingPiece(LayingKind.Root, Vector3.zero, 0f, 0f, LayingPieces.Everywhere, "the squares' roots"), CityScene.LayFurniture, () =>
        {
            all = CityHouses.Child(root, "Squares lived in");
            solid = CityHouses.Child(all, "Squares, solid");
            Water();
        });
        foreach (var q in squares.squares)
        {
            Levels(q, "Houses", q.houses, q.housesPlain, q.housesBlock, StandIns.CityPlain);
            Levels(q, "Things", q.things, q.thingsPlain, null, SquaresLaid.ThingsTo);
            jobs.Add(new LayingPiece(LayingKind.Small, q.Middle, q.Whole * 0.25f, 0f, SquaresLaid.ThingsTo, "a square's water"), CityScene.LayFurniture, () => Wet(q));
        }
        for (int from = 0; from < squares.solid.Count; from += BoxesAJob)
        {
            int at = from;
            jobs.Add(new LayingPiece(LayingKind.Box, squares.solid[at].centre, 0f, 0f, LayingOrder.AtHand, "the squares' boxes"), CityScene.LayFurniture, () => CityHouses.Ramps(solid, squares.solid, at, BoxesAJob));
        }
    }

    void Levels(SquaresLaid.Square q, string name, KitMesh whole, KitMesh plain, KitMesh block, float plainTo)
    {
        if (whole.Triangles == 0) return;
        Transform tile = null;
        Renderer[] nearly = null, plainly = null, far = null;
        int id = SquaresFrom + squaresAsked++;
        void Set()
        {
            var lod = tile.GetComponent<LODGroup>();
            if (lod == null) lod = tile.gameObject.AddComponent<LODGroup>();
            KitLevels.Set(lod, new[] { nearly, plainly, far }, new[] { q.Whole, plainTo, StandIns.CityBlockTo });
        }
        void Root()
        {
            if (tile == null) tile = CityHouses.Child(all, name + " of " + q.laid.site.name);
        }
        LayingPiece Level(LayingKind kind, float from, float to, string what) => new(kind, q.Middle, q.Whole * 0.25f, from, to, "a square's " + name.ToLowerInvariant() + ", " + what) { tile = id };
        List<PackedMesh> blocks = null;
        var plains = Level(LayingKind.Plain, q.Whole, LayingPieces.Everywhere, "plain");
        plains.make = () =>
        {
            plains.packed = Packed(CityHouses.PlainLevel, plain);
            if (block != null) blocks = Packed(CityHouses.BlockLevel, block);
        };
        jobs.Add(plains, CityScene.LayFurniture, () =>
        {
            Root();
            plainly = Drawn(tile, CityHouses.PlainLevel, plains.packed);
            far = blocks == null ? null : Drawn(tile, CityHouses.BlockLevel, blocks);
            blocks = null;
            Set();
        });
        var wholes = Level(LayingKind.Whole, 0f, q.Whole, "whole");
        wholes.make = () => wholes.packed = Packed(CityHouses.WholeLevel, whole);
        jobs.Add(wholes, CityScene.LayFurniture, () =>
        {
            Root();
            nearly = Drawn(tile, CityHouses.WholeLevel, wholes.packed);
            Set();
        });
    }

    static List<PackedMesh> Packed(string level, KitMesh mesh) => KitPacked.Meshes(level, KitPacked.Paletted(mesh, true));

    const int SquaresFrom = 1 << 21;
    int squaresAsked;

    Renderer[] Drawn(Transform tile, string level, List<PackedMesh> packed)
    {
        var root = CityHouses.Child(tile, level);
        var drawn = packed.ConvertAll(m => (Renderer)PackedDrawn.Raise(root, m)).ToArray();
        jobs.Fresh.AddRange(drawn);
        return drawn;
    }

    void Water()
    {
        var kept = Resources.Load<Material>(Kept);
        if (kept == null)
        {
            Debug.LogError("CITY no material " + Kept + " in Resources: the squares' fountains stay dry");
            return;
        }
        still = Kind(kept, SquareWater.StillKind);
        falling = Kind(kept, 0f);
        water = all.gameObject.AddComponent<SquareWaterKept>();
        water.Keep(still, falling);
    }

    static Material Kind(Material from, float kind)
    {
        var m = new Material(from) { name = from.name + ", kind " + kind, hideFlags = HideFlags.DontSave };
        m.SetFloat(KindId, kind);
        return m;
    }

    void Wet(SquaresLaid.Square q)
    {
        if (still == null || !q.water.Any) return;
        var here = CityHouses.Child(all, "Water of " + q.laid.site.name);
        var renderers = new List<Renderer>();
        foreach (var (piece, material) in new[] { (q.water.still, still), (q.water.falling, falling) })
        {
            if (piece.tris.Count == 0) continue;
            var mesh = new Mesh { name = here.name, hideFlags = HideFlags.DontSave };
            mesh.SetVertices(piece.at);
            mesh.SetNormals(piece.normals);
            mesh.SetColors(piece.tint);
            mesh.SetUVs(0, piece.uv);
            mesh.SetUVs(1, piece.more);
            mesh.SetTriangles(piece.tris, 0);
            mesh.RecalculateBounds();
            water.Keep(mesh);
            var part = CityHouses.Child(here, material.name);
            part.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            var r = part.gameObject.AddComponent<MeshRenderer>();
            r.sharedMaterial = material;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderers.Add(r);
            jobs.Fresh.Add(r);
        }
        KitLevels.Set(here.gameObject.AddComponent<LODGroup>(), new[] { renderers.ToArray() }, new[] { SquaresLaid.ThingsTo });
    }
}
