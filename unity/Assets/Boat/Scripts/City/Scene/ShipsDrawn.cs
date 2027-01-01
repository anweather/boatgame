using System.Collections.Generic;
using UnityEngine;

// A city of ships put into the scene (#1794): an object a body at its place and turn, its levels under it and its solid with it, made a few a frame with the rest of the city (CityJobs), nearest the eye first. The panes of her lanterns shine as the city's lamps burn (Burn) and are not drawn by day. Whoever moves a body moves its object (Bodies), and nothing else.
public sealed class ShipsDrawn
{
    readonly CityJobs jobs;
    readonly ShipsLaid laid;
    readonly Transform root;

    public readonly List<(ShipBody body, Transform at)> Bodies = new();

    readonly List<Renderer> lit = new();
    readonly Material shines;
    readonly Color shine;
    bool burning;

    public ShipsDrawn(CityJobs jobs, ShipsLaid laid, Transform root, Shader windows, CityNight night) : this(jobs, laid, root)
    {
        if (windows == null) return;
        shines = new Material(windows) { name = "The ships' lanterns", hideFlags = HideFlags.DontSave };
        shines.SetFloat(BrightId, 0f);
        shine = night.look.window * (PostFlame.PaneBright / PostFlame.Bright);
    }

    static readonly int BrightId = Shader.PropertyToID("_Bright");

    public void Burn(float bright)
    {
        if (shines == null) return;
        shines.SetFloat(BrightId, bright);
        if (bright > 0f == burning) return;
        burning = bright > 0f;
        foreach (var r in lit)
            if (r != null) r.enabled = burning;
    }

    public void LetGo()
    {
        if (shines != null) Object.Destroy(shines);
    }

    ShipsDrawn(CityJobs jobs, ShipsLaid laid, Transform root) => (this.jobs, this.laid, this.root) = (jobs, laid, CityHouses.Child(root, "Ships"));

    public void Queue(List<LayingPieces.Ship> ships)
    {
        foreach (var s in ships) Body(s);
    }

    void Body(LayingPieces.Ship s)
    {
        var l = s.body;
        Transform at = null;
        Renderer[] plain = null, whole = null, all = null;
        Transform At()
        {
            if (at != null) return at;
            at = CityHouses.Child(root, l.body.name);
            (at.localPosition, at.localRotation) = (l.body.at, l.body.turn);
            Bodies.Add((l.body, at));
            return at;
        }
        jobs.Add(s.plain, CityScene.LayBuildings, () =>
        {
            plain = Raised(At(), s.plain.packed);
            Levelled(at, l, all, whole, plain);
        });
        jobs.Add(s.whole, CityScene.LayBuildings, () =>
        {
            var under = KitDrawn.Root(At(), CityHouses.WholeLevel);
            var near = new List<Renderer>(Raised(under, s.whole.packed));
            if (Lit(at, l) is { } shining) near.Add(shining);
            whole = near.ToArray();
            near.AddRange(Raised(under, s.rooms));
            s.rooms = null;
            all = near.ToArray();
            Levelled(at, l, all, whole, plain);
            l.lit.LetGo();
        });
        if (s.solid != null) jobs.Add(s.solid, CityScene.LayBuildings, () => Solid(At(), l));
    }

    Renderer[] Raised(Transform under, List<PackedMesh> packed)
    {
        var raised = packed.ConvertAll(m => (Renderer)PackedDrawn.Raise(under, m)).ToArray();
        jobs.Fresh.AddRange(raised);
        return raised;
    }

    static void Levelled(Transform at, ShipsLaid.Levels l, Renderer[] rooms, Renderer[] whole, Renderer[] plain)
    {
        var lod = at.GetComponent<LODGroup>();
        if (lod == null) lod = at.gameObject.AddComponent<LODGroup>();
        KitLevels.Set(lod, new[] { rooms, whole, plain }, new[] { ShipsLaid.RoomsTo, l.WholeTo, l.PlainTo });
    }

    Renderer Lit(Transform at, ShipsLaid.Levels l)
    {
        if (shines == null || l.lit.triangles.Count == 0) return null;
        var mesh = new Mesh { name = l.body.name + ", lit", indexFormat = l.lit.vertices.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16 };
        mesh.SetVertices(l.lit.vertices);
        mesh.SetNormals(l.lit.normals);
        var colours = new Color[l.lit.vertices.Count];
        System.Array.Fill(colours, shine);
        mesh.SetColors(colours);
        mesh.SetTriangles(l.lit.triangles, 0);
        mesh.RecalculateBounds();
        var go = CityHouses.Child(at, "Lit").gameObject;
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var r = go.AddComponent<MeshRenderer>();
        r.sharedMaterial = shines;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.receiveShadows = false;
        r.enabled = burning;
        lit.Add(r);
        jobs.Fresh.Add(r);
        return r;
    }

    void Solid(Transform at, ShipsLaid.Levels l)
    {
        var mesh = new Mesh { name = l.body.name + ", solid", indexFormat = l.solid.Length > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16 };
        mesh.SetVertices(l.solid);
        mesh.SetTriangles(l.solidTriangles, 0);
        jobs.Bake(CityHouses.Child(at, "Solid").gameObject.AddComponent<MeshCollider>(), mesh);
        (l.solid, l.solidTriangles) = (null, null);
    }
}
