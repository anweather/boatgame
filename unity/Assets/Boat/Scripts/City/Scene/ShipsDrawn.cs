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

    public void Queue()
    {
        foreach (var l in laid.bodies) Body(l);
    }

    void Body(ShipsLaid.Levels l)
    {
        Transform at = null;
        Renderer[] plain = null;
        var whole = new List<Renderer>();
        jobs.Add(0, l.Middle, CityScene.LayBuildings, () =>
        {
            at = CityHouses.Child(root, l.body.name);
            (at.localPosition, at.localRotation) = (l.body.at, l.body.turn);
            Bodies.Add((l.body, at));
            plain = CityHouses.One(KitDrawn.Paletted(at, CityHouses.PlainLevel, l.plain));
            Levelled(at, l, null, null, plain);
            l.plain.LetGo();
        }, "a ship's plain shape");
        jobs.Add(1, l.Middle, CityScene.LayBuildings, () =>
        {
            var root = KitDrawn.Root(at, CityHouses.WholeLevel);
            foreach (var skins in KitTogether.Shared(l.whole.skins))
                if (EvenDrawn.Skins(root, CityHouses.WholeLevel, skins) is { } r) whole.Add(r);
            if (Lit(at, l) is { } shining) whole.Add(shining);
            var all = new List<Renderer>(whole);
            foreach (var skins in KitTogether.Shared(l.rooms.skins))
                if (EvenDrawn.Skins(root, "Rooms", skins) is { } r) all.Add(r);
            Levelled(at, l, all.ToArray(), whole.ToArray(), plain);
            l.whole.LetGo();
            l.rooms.LetGo();
            l.lit.LetGo();
        }, "a ship whole");
        if (l.solidTriangles.Length > 0) jobs.Add(2, l.Middle, CityScene.LayBuildings, () => Solid(at, l), "a ship's solid");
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
