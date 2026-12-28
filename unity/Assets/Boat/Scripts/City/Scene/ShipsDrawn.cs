using System.Collections.Generic;
using UnityEngine;

// A city of ships put into the scene (#1794): an object a body at its place and turn, its levels under it and its solid with it, made a few a frame with the rest of the city (CityJobs), nearest the eye first. Whoever moves a body moves its object (Bodies), and nothing else.
public sealed class ShipsDrawn
{
    readonly CityJobs jobs;
    readonly ShipsLaid laid;
    readonly Transform root;

    public readonly List<(ShipBody body, Transform at)> Bodies = new();

    public ShipsDrawn(CityJobs jobs, ShipsLaid laid, Transform root) => (this.jobs, this.laid, this.root) = (jobs, laid, CityHouses.Child(root, "Ships"));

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
        }, "a ship's plain shape");
        jobs.Add(1, l.Middle, CityScene.LayBuildings, () =>
        {
            var root = KitDrawn.Root(at, CityHouses.WholeLevel);
            foreach (var skins in KitTogether.Shared(l.whole.skins))
                if (EvenDrawn.Skins(root, CityHouses.WholeLevel, skins) is { } r) whole.Add(r);
            var all = new List<Renderer>(whole);
            foreach (var skins in KitTogether.Shared(l.rooms.skins))
                if (EvenDrawn.Skins(root, "Rooms", skins) is { } r) all.Add(r);
            Levelled(at, l, all.ToArray(), whole.ToArray(), plain);
        }, "a ship whole");
        if (l.solidTriangles.Length > 0) jobs.Add(2, l.Middle, CityScene.LayBuildings, () => Solid(at, l), "a ship's solid");
    }

    static void Levelled(Transform at, ShipsLaid.Levels l, Renderer[] rooms, Renderer[] whole, Renderer[] plain)
    {
        var lod = at.GetComponent<LODGroup>();
        if (lod == null) lod = at.gameObject.AddComponent<LODGroup>();
        KitLevels.Set(lod, new[] { rooms, whole, plain }, new[] { ShipsLaid.RoomsTo, l.WholeTo, l.PlainTo });
    }

    void Solid(Transform at, ShipsLaid.Levels l)
    {
        var mesh = new Mesh { name = l.body.name + ", solid", indexFormat = l.solid.Length > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16 };
        mesh.SetVertices(l.solid);
        mesh.SetTriangles(l.solidTriangles, 0);
        jobs.Bake(CityHouses.Child(at, "Solid").gameObject.AddComponent<MeshCollider>(), mesh);
    }
}
