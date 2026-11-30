using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// The ship drawn from the building kit (B261): her parts (ShipParts, ShipMesh) made into a mesh a kit look, each drawn in that look's material from the scene's kit, in place of the plain hull and deck the boat draws for itself (whose shape, the sea's mask inside her and the sails' cloth stay). The furled sails along each yard show while that mast's sail is down, and the boat's own cloth and yard for that mast only while it is set; the boat's own masts, plain hull and deck stay hidden after she is unstowed (B361: before, unstowing showed them again, the plain deck over her hatch's stair and a yard lying fore and aft through her). It hands the sea her hull's shape (B301: a table of her half-width by length and height, ShipMesh.HullHalves, and where she lies), so the sea is not drawn inside her. Her 24 oars are drawn out through her ports and posed each frame by the stroke her rowing station gives (ShipOars, B349), with an empty place beside each on her lower deck for a figure; moored alongside with nobody at her oars they lie shipped in a rack along her lower deck's sides (T116).
[RequireComponent(typeof(Boat))]
public class ShipLook : MonoBehaviour
{
    public const string Named = "Ship's parts";
    public const float FurledBelow = 0.05f;

    readonly List<(int mast, Renderer drawn)> furled = new List<(int, Renderer)>();
    Transform wheel;
    Transform[] oars = new Transform[0];
    Boat boat;
    Texture2D hullHalves;
    float hullMost;
    public int Triangles { get; private set; }
    public int Pieces { get; private set; }

    void Start()
    {
        boat = GetComponent<Boat>();
        boat.furledDrawn = FurledBelow;
        Draw();
        boat.HideWhileStowed();
        MakeHullHalves();
    }

    void MakeHullHalves()
    {
        var d = boat.design;
        var halves = ShipMesh.HullHalves(d, out hullMost);
        hullHalves = new Texture2D(ShipMesh.HullAlong, ShipMesh.HullUp, TextureFormat.RFloat, false, true) { name = "Ship hull halves", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Point };
        hullHalves.SetPixelData(halves, 0);
        hullHalves.Apply(false, true);
        SeaKeptOut.Shape(hullHalves, hullMost);
    }

    void OnDisable() => SeaKeptOut.Off();

    public void Draw()
    {
        var old = transform.Find(Named);
        if (old != null) Destroy(old.gameObject);
        var root = new GameObject(Named).transform;
        root.SetParent(transform, false);
        var fixedParts = new List<ShipParts.Part>();
        var sails = new Dictionary<int, List<ShipParts.Part>>();
        var turning = new List<ShipParts.Part>();
        foreach (var p in ShipParts.All)
        {
            if (p.kind is ShipParts.Kind.Wheel or ShipParts.Kind.Spoke) turning.Add(p);
            else if (p.kind == ShipParts.Kind.FurledSail)
            {
                int m = MastOf(p.owner);
                if (!sails.TryGetValue(m, out var l)) sails[m] = l = new List<ShipParts.Part>();
                l.Add(p);
            }
            else fixedParts.Add(p);
        }
        Triangles = 0;
        Pieces = 0;
        foreach (var (key, piece) in ShipMesh.Build(fixedParts)) Make(root, key.look + (key.wet ? " wet" : ""), key.look, key.wet, piece);
        furled.Clear();
        foreach (var (m, list) in sails)
            foreach (var (key, piece) in ShipMesh.Build(list)) furled.Add((m, Make(root, $"Furled sail {m}", key.look, key.wet, piece)));
        wheel = new GameObject("Wheel").transform;
        wheel.SetParent(root, false);
        wheel.localPosition = ShipPlan.WheelHub;
        var onAxle = new GameObject("On its axle").transform;
        onAxle.SetParent(wheel, false);
        onAxle.localPosition = -ShipPlan.WheelHub;
        foreach (var (key, piece) in ShipMesh.Build(turning)) Make(onAxle, "Wheel " + key.look, key.look, key.wet, piece);
        DrawOars(root);
        HidePlainHull();
    }

    void DrawOars(Transform root)
    {
        var pieces = ShipMesh.Build(ShipOars.Parts());
        oars = new Transform[ShipOars.Count];
        var places = new GameObject("Places at the oars").transform;
        places.SetParent(root, false);
        for (int i = 0; i < ShipOars.Count; i++)
        {
            var oar = new GameObject("Oar " + i).transform;
            oar.SetParent(root, false);
            oar.localPosition = ShipOars.Ports[i];
            oar.localRotation = ShipOars.Pose(i, 0f, 0f, false);
            foreach (var (key, piece) in pieces) Make(oar, "Oar " + key.look, key.look, key.wet, piece);
            oars[i] = oar;
            var place = new GameObject("Place at oar " + i).transform;
            place.SetParent(places, false);
            place.localPosition = ShipOars.FigureAt(i);
        }
    }

    void PoseOars()
    {
        var o = boat.Oars;
        if (o == null) return;
        bool rowed = Mathf.Abs(o.port) > 0.01f || Mathf.Abs(o.starboard) > 0.01f;
        bool shipped = ShipOars.Shipped(boat.Alongside, AtTheOars(), rowed);
        float stroke = boat.ShownStroke;
        for (int i = 0; i < oars.Length; i++)
        {
            if (oars[i] == null) continue;
            oars[i].localPosition = shipped ? ShipOars.ShippedAt(i) : ShipOars.Ports[i];
            oars[i].localRotation = shipped ? ShipOars.ShippedPose(i) : ShipOars.Pose(i, stroke, ShipOars.Starboard(i) ? o.starboard : o.port, rowed);
        }
    }

    bool AtTheOars()
    {
        foreach (var c in boat.Crew)
            if (c is ICrewMember m && m.AtTheOars) return true;
        return false;
    }

    static int MastOf(string owner)
    {
        foreach (var m in ShipPlan.Masts) if (m.name == owner) return m.index;
        return 0;
    }

    Renderer Make(Transform root, string name, KitLook look, bool wet, ShipMesh.Piece piece)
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
        r.sharedMaterial = BuildingKit.Of(look, KitTheme.Home, wet);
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
            if (t != null && t.TryGetComponent<Renderer>(out var r)) boat.KeepHidden(r);
        }
        for (int m = 0; m < boat.MastCount; m++)
        {
            var rig = boat.RigOf(m);
            if (rig == null) continue;
            foreach (var r in rig.GetComponentsInChildren<Renderer>(true)) if (r.name == "Mast") boat.KeepHidden(r);
        }
        foreach (var name in new[] { "Port oar", "Starboard oar" })
        {
            var t = look.Find(name);
            if (t == null) continue;
            foreach (var part in new[] { "Shaft", "Blade" })
            {
                var drawn = t.Find(part);
                if (drawn != null && drawn.TryGetComponent<Renderer>(out var r)) boat.KeepHidden(r);
            }
        }
    }

    List<Renderer>[] setSails;

    void ShowSetSails()
    {
        if (setSails == null || setSails.Length != boat.MastCount)
        {
            setSails = new List<Renderer>[boat.MastCount];
            for (int m = 0; m < setSails.Length; m++)
            {
                setSails[m] = new List<Renderer>();
                var rig = boat.RigOf(m);
                if (rig == null) continue;
                foreach (var r in rig.GetComponentsInChildren<Renderer>(true))
                    if (r.name != "Mast" && r.name != "Pennant") setSails[m].Add(r);
            }
        }
        for (int m = 0; m < setSails.Length; m++)
        {
            bool shown = !boat.Stowed && boat.SailOf(m).set >= FurledBelow;
            foreach (var r in setSails[m])
                if (r != null && r.enabled != shown) r.enabled = shown;
        }
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("ShipLook.LateUpdate");
        if (boat == null) return;
        var d = boat.design;
        if (boat.Stowed) SeaKeptOut.Off();
        else SeaKeptOut.Lies(transform.worldToLocalMatrix, d.length, ShipMesh.HullBottom(d), ShipMesh.HullTop(d));
        foreach (var (m, drawn) in furled)
            if (drawn != null && m < boat.MastCount) drawn.enabled = !boat.Stowed && boat.SailOf(m).set < FurledBelow;
        ShowSetSails();
        if (wheel != null) wheel.localRotation = Quaternion.Euler(0f, 0f, boat.WheelTurn);
        PoseOars();
    }
}
