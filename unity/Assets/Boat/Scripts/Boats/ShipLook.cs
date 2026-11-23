using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// The ship drawn from the building kit (B261): her parts (ShipParts, ShipMesh) made into a mesh a kit look, each drawn in that look's material from the scene's kit, in place of the plain hull and deck the boat draws for itself (whose shape, the sea's mask inside her and the sails' cloth stay). The furled sails along each yard show while that mast's sail is down.
[RequireComponent(typeof(Boat))]
public class ShipLook : MonoBehaviour
{
    public const string Named = "Ship's parts";
    public const float FurledBelow = 0.05f;

    readonly List<(int mast, Renderer drawn)> furled = new List<(int, Renderer)>();
    Boat boat;
    public int Triangles { get; private set; }
    public int Pieces { get; private set; }

    void Start()
    {
        boat = GetComponent<Boat>();
        Draw();
    }

    public void Draw()
    {
        var old = transform.Find(Named);
        if (old != null) Destroy(old.gameObject);
        var root = new GameObject(Named).transform;
        root.SetParent(transform, false);
        var fixedParts = new List<ShipParts.Part>();
        var sails = new Dictionary<int, List<ShipParts.Part>>();
        foreach (var p in ShipParts.All)
        {
            if (p.kind == ShipParts.Kind.FurledSail)
            {
                int m = MastOf(p.owner);
                if (!sails.TryGetValue(m, out var l)) sails[m] = l = new List<ShipParts.Part>();
                l.Add(p);
            }
            else fixedParts.Add(p);
        }
        Triangles = 0;
        Pieces = 0;
        foreach (var (look, piece) in ShipMesh.Build(fixedParts)) Make(root, look.ToString(), look, piece);
        furled.Clear();
        foreach (var (m, list) in sails)
            foreach (var (look, piece) in ShipMesh.Build(list)) furled.Add((m, Make(root, $"Furled sail {m}", look, piece)));
        HidePlainHull();
    }

    static int MastOf(string owner)
    {
        foreach (var m in ShipPlan.Masts) if (m.name == owner) return m.index;
        return 0;
    }

    Renderer Make(Transform root, string name, KitLook look, ShipMesh.Piece piece)
    {
        var go = new GameObject(name);
        go.transform.SetParent(root, false);
        var mesh = new Mesh { name = $"Ship {name}", indexFormat = piece.vertices.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
        mesh.SetVertices(piece.vertices);
        mesh.SetNormals(piece.normals);
        mesh.SetUVs(0, piece.uvs);
        mesh.SetTriangles(piece.triangles, 0);
        mesh.RecalculateBounds();
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var r = go.AddComponent<MeshRenderer>();
        r.sharedMaterial = BuildingKit.Of(look);
        Triangles += piece.Triangles;
        Pieces++;
        return r;
    }

    void HidePlainHull()
    {
        var look = transform.Find("Look");
        if (look == null) return;
        foreach (var name in new[] { "Hull", "Deck" })
        {
            var t = look.Find(name);
            if (t != null && t.TryGetComponent<Renderer>(out var r)) r.enabled = false;
        }
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("ShipLook.LateUpdate");
        if (boat == null) return;
        foreach (var (m, drawn) in furled)
            if (drawn != null && m < boat.MastCount) drawn.enabled = boat.SailOf(m).set < FurledBelow;
    }
}
