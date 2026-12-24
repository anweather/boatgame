// A boat's look (R28, out of Boat): the hull faceted or the raft's logs and cross beams, the lid that keeps the sea out, the deck, the water in her drawn, the rudder or steering oar drawn, and the round and square parts every piece is made of.
using System.Collections.Generic;
using UnityEngine;

public sealed class BoatLook
{
    readonly Boat boat;

    public BoatLook(Boat boat) { this.boat = boat; }

    BoatDesign Design => boat.design;
    Transform Here => boat.transform;

    Transform bilgeVisual;
    float crossBeamLog;
    const float DeckIn = 0.82f;

    public const float WetAbove = 0.04f, WetFrom = 0.2f;

    static void WetBelow(Mesh mesh, float level)
    {
        var v = mesh.vertices;
        var all = mesh.triangles;
        var dry = new List<int>();
        var wet = new List<int>();
        var inside = new List<int>();
        for (int i = 0; i < all.Length; i += 3)
        {
            Vector3 a = v[all[i]], b = v[all[i + 1]], c = v[all[i + 2]];
            var middle = (a + b + c) / 3f;
            var facing = Vector3.Cross(b - a, c - a);
            bool outside = Vector3.Dot(facing, new Vector3(middle.x, middle.y - WetFrom, 0f)) > 0f;
            (!outside ? inside : middle.y < level ? wet : dry).AddRange(new[] { all[i], all[i + 1], all[i + 2] });
        }
        mesh.subMeshCount = 3;
        mesh.SetTriangles(dry, 0);
        mesh.SetTriangles(wet, 1);
        mesh.SetTriangles(inside, 2);
    }

    internal void Build(Mesh shape)
    {
        var old = Here.Find("Look");
        if (old != null) BoatRig.Gone(old.gameObject);
        var look = new GameObject("Look").transform;
        look.SetParent(Here, false);

        if (Design.awash && !Design.carved) Logs(look);
        else if (Design.awash) PartsDrawn.Draw(look, "Hull", ShipMesh.Build(new[] { SmallBoatParts.FloatLog(Design) }), boat.hullMaterial);
        else Hull(look);
        if (!Design.awash)
        {
            Lid(look);
            BilgeWater(look);
        }
        if (Design.deckBelow > 0f) Deck(look);
        if (Design.carved && !Design.awash) RailsAndThwarts(look);
        boat.Gear.BuildHandles(look);
        RaftMadeShown.Draw(look, boat);
        boat.Rig.Build(look);
        RaftMadeShown.Rigged(look, boat);
    }

    void Hull(Transform look)
    {
        var hull = new GameObject("Hull").transform;
        hull.SetParent(look, false);
        var skin = HullShape.Look(Design);
        hull.gameObject.AddComponent<MeshFilter>().sharedMesh = skin;
        var drawn = hull.gameObject.AddComponent<MeshRenderer>();
        drawn.sharedMaterial = Design.carved && BuildingKit.Of(KitLook.Log) is { } hewn ? hewn : boat.hullMaterial;
        if (Design.carved && BuildingKit.Of(KitLook.Log, KitTheme.Home, true) is { } wet)
        {
            WetBelow(skin, HullPlan.RestLevel(Design) + WetAbove);
            drawn.sharedMaterials = new[] { drawn.sharedMaterial, wet, BuildingKit.Of(KitLook.Adzed) is { } adzed ? adzed : drawn.sharedMaterial };
        }
    }

    void Lid(Transform look)
    {
        var lid = new GameObject("Lid (keeps the sea out of the look)");
        lid.transform.SetParent(look, false);
        lid.AddComponent<MeshFilter>().sharedMesh = HullShape.Lid(Design);
        var lidRenderer = lid.AddComponent<MeshRenderer>();
        lidRenderer.sharedMaterial = boat.maskMaterial;
        lidRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        lid.SetActive(boat.maskMaterial != null);
    }

    void BilgeWater(Transform look)
    {
        var water = GameObject.CreatePrimitive(PrimitiveType.Quad);
        water.name = "Bilge water";
        BoatRig.Gone(water.GetComponent<Collider>());
        water.GetComponent<MeshRenderer>().sharedMaterial = Design.levels && boat.belowDeckWaterMaterial != null ? boat.belowDeckWaterMaterial : boat.waterMaterial != null ? boat.waterMaterial : boat.hullMaterial;
        water.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        bilgeVisual = water.transform;
        bilgeVisual.SetParent(look, true);
        water.SetActive(false);
    }

    void Deck(Transform look)
    {
        var deck = new GameObject("Deck");
        deck.transform.SetParent(look, false);
        deck.transform.localPosition = new Vector3(0f, -Design.deckBelow, 0f);
        deck.transform.localScale = new Vector3(DeckIn, 1f, DeckIn + (1f - DeckIn) * 0.5f);
        deck.AddComponent<MeshFilter>().sharedMesh = DeckUp(HullShape.Lid(Design));
        deck.AddComponent<MeshRenderer>().sharedMaterial = boat.hullMaterial;
    }

    void RailsAndThwarts(Transform look)
    {
        PartsDrawn.Draw(look, "Rails", ShipMesh.Build(SmallBoatParts.Rails(Design)), boat.trimMaterial);
        PartsDrawn.Draw(look, "Thwarts", ShipMesh.Build(SmallBoatParts.Thwarts(Design, new[] { -Design.length * 0.24f, Design.length * 0.24f })), boat.trimMaterial);
    }

    static Mesh DeckUp(Mesh lid)
    {
        lid.RecalculateNormals();
        var n = lid.normals;
        float up = 0f;
        foreach (var v in n) up += v.y;
        if (up < 0f)
        {
            var t = lid.triangles;
            for (int i = 0; i < t.Length; i += 3) (t[i + 1], t[i + 2]) = (t[i + 2], t[i + 1]);
            lid.triangles = t;
            lid.RecalculateNormals();
        }
        lid.uv = System.Array.ConvertAll(lid.vertices, v => new Vector2(v.x * 0.5f, v.z * 0.5f));
        return lid;
    }

    void Logs(Transform look)
    {
        var raft = new RaftParts.Raft(Design.length, Design.beam, Design.depth);
        if (!RaftMadeShown.Dresses(Design)) PartsDrawn.Draw(look, "Logs", ShipMesh.Build(RaftParts.Hull(raft)), boat.hullMaterial);
        crossBeamLog = raft.logs > 1 ? raft.Log : 0f;
    }

    public Vector3 OffCrossBeams(Vector3 world, float round, Vector3 ahead) => Here.TransformPoint(AwayFromCrossBeams(Here.InverseTransformPoint(world), round, Here.InverseTransformPoint(world + ahead).z));

    public Vector3 AwayFromCrossBeams(Vector3 local, float room, float toward = float.NaN) => AwayFromCrossBeams(local, room, room, toward);

    public Vector3 AwayFromCrossBeams(Vector3 local, float roomAft, float roomForward, float toward) => RaftCrossBeams.Away(local, roomAft, roomForward, toward, crossBeamLog, Design.beam, Design.length);

    public (float aft, float fore) EndsAt(float x) => crossBeamLog > 0f ? new RaftParts.Raft(Design.length, Design.beam, Design.depth).EndsAt(x) : (-Design.length * 0.5f, Design.length * 0.5f);

    public float CrossBeamTopOver(Vector3 world, float round = 0f)
    {
        if (crossBeamLog <= 0f) return float.NegativeInfinity;
        var p = Here.InverseTransformPoint(world);
        float top = RaftCrossBeams.TopOver(p, round, crossBeamLog, Design.beam, Design.length);
        return float.IsNegativeInfinity(top) ? top : Here.TransformPoint(new Vector3(p.x, top, p.z)).y;
    }

    internal void ShowBilge()
    {
        var bilge = boat.Bilge;
        if (bilgeVisual == null || bilge == null) return;
        bool show = bilge.Water > 0.002f;
        if (bilgeVisual.gameObject.activeSelf != show) bilgeVisual.gameObject.SetActive(show);
        if (!show) return;
        if (bilge.Floored)
        {
            if (boat.remote) bilge.Still(Here.InverseTransformDirection(Vector3.down));
            ShowWaterOnTheFloor();
            return;
        }
        var (height, width, length) = bilge.Surface;
        var c = bilge.Centre;
        bilgeVisual.position = Here.TransformPoint(new Vector3(c.x * 0.5f, height, c.z * 0.5f));
        var ahead = Vector3.ProjectOnPlane(Here.forward, Vector3.up);
        bilgeVisual.rotation = Quaternion.LookRotation(ahead.sqrMagnitude > 1e-4f ? ahead : Vector3.forward, Vector3.up) * Quaternion.Euler(90f, 0f, 0f);
        float level = Mathf.Abs(Vector3.Dot(Here.up, Vector3.up));
        bilgeVisual.localScale = new Vector3(width * level * 0.9f, length * 0.9f, 1f);
    }

    public float WaterSheet => bilgeVisual != null && bilgeVisual.gameObject.activeSelf ? Here.InverseTransformPoint(bilgeVisual.position).y : float.NaN;

    void ShowWaterOnTheFloor()
    {
        var b = boat.Bilge;
        var middle = Here.TransformPoint(new Vector3(0f, b.FloorY, b.FloorMiddleZ));
        middle.y = Here.TransformPoint(b.SurfacePoint).y;
        bilgeVisual.position = middle;
        var ahead = Vector3.ProjectOnPlane(Here.forward, Vector3.up);
        bilgeVisual.rotation = Quaternion.LookRotation(ahead.sqrMagnitude > 1e-4f ? ahead : Vector3.forward, Vector3.up) * Quaternion.Euler(90f, 0f, 0f);
        bilgeVisual.localScale = new Vector3(b.FloorWidth, b.FloorLength, 1f);
    }

    public Transform RudderBlade { get; private set; }
    public Transform RudderEdge { get; private set; }

    public float RudderBladeAngle
    {
        get
        {
            var tiller = boat.Gear.tillerVisual;
            if (RudderEdge == null || tiller == null) return 0f;
            var e = Here.InverseTransformPoint(RudderEdge.position) - Here.InverseTransformPoint(tiller.position);
            return Mathf.Atan2(e.x, -e.z) * Mathf.Rad2Deg;
        }
    }

    bool SteeringOar => Design.awash || Design.carved;

    internal void NoRudder() => RudderBlade = RudderEdge = null;

    internal void BuildRudder(Transform pivot)
    {
        var trim = boat.trimMaterial;
        float low = -Design.depth * 0.8f - pivot.localPosition.y;
        if (SteeringOar)
        {
            const float loom = 1.5f, bladeLength = 0.8f, bladeHeight = 0.42f;
            float slope = Mathf.Asin(0.27f / (loom - bladeLength * 0.5f)) * Mathf.Rad2Deg;
            var aft = Quaternion.Euler(slope, 180f, 0f);
            var along = aft * Vector3.forward;
            PartsDrawn.Draw(pivot, "Steering oar", ShipMesh.Build(RaftParts.SteeringOar(loom, slope)), trim);
            RudderBlade = new GameObject("Steering oar blade").transform;
            RudderBlade.SetParent(pivot, false);
            RudderBlade.localPosition = along * (loom - bladeLength * 0.5f);
            RudderBlade.localRotation = aft;
            RudderBlade.localScale = new Vector3(0.04f, bladeHeight, bladeLength);
        }
        else
        {
            float chord = Mathf.Clamp(Mathf.Sqrt(Design.rudderArea) * 0.8f, 0.2f, 0.7f);
            float under = Design.rudderArea / chord;
            float top = Mathf.Min(low + under + 0.3f, -0.08f);
            float thick = Mathf.Clamp(chord * 0.12f, 0.03f, 0.07f);
            Round(pivot, "Rudder stock", trim, new Vector3(0f, low * 0.5f, 0f), thick * 1.3f, -low + 0.08f, Quaternion.identity);
            const float hung = 0.14f;
            RudderBlade = Part(pivot, "Rudder blade", trim, new Vector3(0f, (low + top) * 0.5f, -hung - chord * 0.5f), new Vector3(thick, top - low, chord));
            Part(pivot, "Rudder head", trim, new Vector3(0f, top - 0.05f, -hung * 0.5f), new Vector3(thick, 0.08f, hung + 0.02f));
            Part(pivot, "Rudder heel", trim, new Vector3(0f, low + 0.05f, -hung * 0.5f), new Vector3(thick, 0.08f, hung + 0.02f));
        }
        RudderEdge = new GameObject("Rudder trailing edge").transform;
        RudderEdge.SetParent(RudderBlade, false);
        RudderEdge.localPosition = new Vector3(0f, 0f, SteeringOar ? 0.5f : -0.5f);
    }

    internal static Transform Round(Transform parent, string name, Material m, Vector3 at, float thickness, float length, Quaternion turn)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = name;
        BoatRig.Gone(go.GetComponent<Collider>());
        go.transform.SetParent(parent, false);
        go.transform.localPosition = at;
        go.transform.localRotation = turn;
        go.transform.localScale = new Vector3(thickness, length * 0.5f, thickness);
        go.GetComponent<MeshFilter>().sharedMesh = FittingMeshes.Of(FittingMeshes.ForRound(name));
        go.GetComponent<MeshRenderer>().sharedMaterial = m;
        return go.transform;
    }

    internal static Transform Part(Transform parent, string name, Material m, Vector3 at, Vector3 size)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        BoatRig.Gone(go.GetComponent<Collider>());
        go.transform.SetParent(parent, false);
        go.transform.localPosition = at;
        go.transform.localScale = size;
        go.GetComponent<MeshFilter>().sharedMesh = FittingMeshes.Of(FittingMeshes.ForPart(name));
        go.GetComponent<MeshRenderer>().sharedMaterial = m;
        return go.transform;
    }
}
