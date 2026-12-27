using System.Collections.Generic;
using UnityEngine;

// A great city's squares lived in handed to Unity (#1790, SquaresLaid): each square a job a skin, its things and its houses each whole near by, plain past that in one draw, the houses a block far off, all gone where they are a dot; its water drawn by the falls' own shader from the material kept in Resources, so that a build has it; and the boxes a body meets.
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
        jobs.First(CityScene.LayFurniture, () =>
        {
            all = CityHouses.Child(root, "Squares lived in");
            solid = CityHouses.Child(all, "Squares, solid");
            Water();
        }, "the squares' roots");
        foreach (var q in squares.squares)
        {
            Levels(q, "Houses", q.houses, q.housesPlain, q.housesBlock, StandIns.CityPlain);
            Levels(q, "Things", q.things, q.thingsPlain, null, SquaresLaid.ThingsTo);
            jobs.Add(2, q.Middle, CityScene.LayFurniture, () => Wet(q), "a square's water");
        }
        for (int from = 0; from < squares.solid.Count; from += BoxesAJob)
        {
            int at = from;
            jobs.Add(2, squares.solid[at].centre, CityScene.LayFurniture, () => CityHouses.Ramps(solid, squares.solid, at, BoxesAJob), BoxesAJob + " of the squares' boxes");
        }
    }

    void Levels(SquaresLaid.Square q, string name, KitMesh whole, KitMesh plain, KitMesh block, float plainTo)
    {
        if (whole.Triangles == 0) return;
        Transform tile = null;
        Renderer[] plainly = null, far = null;
        jobs.Add(1, q.Middle, CityScene.LayFurniture, () =>
        {
            tile = CityHouses.Child(all, name + " of " + q.laid.site.name);
            plainly = CityHouses.One(KitDrawn.Paletted(tile, CityHouses.PlainLevel, plain));
            far = block == null ? null : CityHouses.One(KitDrawn.Paletted(tile, CityHouses.BlockLevel, block));
            KitLevels.Set(tile.gameObject.AddComponent<LODGroup>(), new[] { null, plainly, far }, new[] { q.Whole, plainTo, StandIns.CityBlockTo });
        }, "a square's " + name + ", plain");
        var skins = KitTogether.Shared(whole.skins);
        var shown = new List<Renderer>();
        for (int s = 0; s < skins.Count; s++)
        {
            var one = skins[s];
            bool last = s == skins.Count - 1;
            jobs.Add(1, q.Middle, CityScene.LayFurniture, () =>
            {
                var r = EvenDrawn.Skins(tile, CityHouses.WholeLevel, one);
                if (r != null)
                {
                    r.enabled = false;
                    shown.Add(r);
                }
                if (!last) return;
                foreach (var n in shown) n.enabled = true;
                KitLevels.Set(tile.GetComponent<LODGroup>(), new[] { shown.ToArray(), plainly, far }, new[] { q.Whole, plainTo, StandIns.CityBlockTo });
            }, "a square's " + name + ", a whole skin");
        }
    }

    void Water()
    {
        var kept = Resources.Load<Material>(Kept);
        if (kept == null)
        {
            Debug.LogError("CITY no material " + Kept + " in Resources: the squares' fountains stay dry");
            return;
        }
        still = Kind(kept, 2f);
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
        }
        KitLevels.Set(here.gameObject.AddComponent<LODGroup>(), new[] { renderers.ToArray() }, new[] { SquaresLaid.ThingsTo });
    }
}
