using System.Collections.Generic;
using UnityEngine;

// A boat from its design (BoatDesign): its hull in the water (Hull), the water in it (Bilge), its
// oars, rudder and sail, and what its crew asks of them. The crew are sailors aboard (Sailor), each
// with two hands on its handles (Handle, D7): the tiller, an oar a side, the sheet, the halyard, a
// bucket. The test's helm keys (Helm) can drive it too. The boat turns all of it into forces every
// physics step. Online the host will run this (D1) and each player sends what their hands do.
[RequireComponent(typeof(Rigidbody), typeof(Hull))]
public class Boat : MonoBehaviour
{
    public BoatDesign design = BoatDesign.Canoe;
    public Material hullMaterial, sailMaterial, trimMaterial, waterMaterial, maskMaterial;

    [Header("At the helm")]
    [Tooltip("Rowing: -1 back water .. 1 full ahead.")]
    [Range(-1f, 1f)] public float row;
    [Tooltip("Steering: -1 to port .. 1 to starboard (the rudder, and the oars when rowing).")]
    [Range(-1f, 1f)] public float steer;
    [Tooltip("How many of the crew are bailing.")]
    public int bailing;

    public Sail Sail { get; private set; }
    public Oars Oars { get; private set; }
    public Rudder Rudder { get; private set; }
    public Bilge Bilge { get; private set; }
    public Hull Hull { get; private set; }
    public Rigidbody Body { get; private set; }

    /// <summary>The sailors aboard.</summary>
    public readonly List<Sailor> Crew = new();

    /// <summary>What hands can take hold of.</summary>
    public readonly List<Handle> Handles = new();

    Transform sailVisual, boomVisual, pennant, bilgeVisual, tillerVisual;
    readonly Transform[] oarVisual = new Transform[2];
    LineRenderer sheetLine;
    Handle sheetHandle;
    float waterlineLocal;

    void Awake()
    {
        Body = GetComponent<Rigidbody>();
        Hull = GetComponent<Hull>();
        Build();
        // Put in the water a little high, so it settles down onto its waterline rather than up to it.
        transform.position += Vector3.up * design.depth * 0.4f;
    }

    /// <summary>Everything from the design again: hull, weight, oars, rudder, sail and their look.</summary>
    public void Build()
    {
        var shape = HullShape.Build(design);
        Hull.SetShape(shape);
        Hull.waterlineLength = design.length * (design.endSharpness > 0f ? 0.9f : 1f);

        Body.mass = design.mass;
        Body.linearDamping = 0.01f;
        Body.angularDamping = 0.05f;
        Body.interpolation = RigidbodyInterpolation.Interpolate;
        Body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        if (!TryGetComponent(out MeshCollider collider)) collider = gameObject.AddComponent<MeshCollider>();
        collider.sharedMesh = HullShape.Collider(design);
        collider.convex = true;
        // Inertia from the hull's shape, then the centre of mass where the design puts it.
        Body.ResetInertiaTensor();
        Body.centerOfMass = new Vector3(0f, -design.depth + design.centreOfMassHeight, 0f);
        waterlineLocal = -design.depth * 0.5f;
        Bilge = new Bilge(design, Hull, Body);

        Sail = new Sail(design);
        Oars = new Oars(design);
        Rudder = new Rudder(design);
        BuildLook(shape);
    }

    void FixedUpdate()
    {
        var sea = Sea.Instance;
        if (sea == null) return;
        float dt = Time.fixedDeltaTime;

        // Steering: the rudder follows the helm (a tiller swings back to the middle when let go), and
        // when rowing, one side pulls harder than the other.
        // The crew's hands: whoever holds the tiller steers; each hand on an oar is one rower of that
        // side's; each bucket is a bailer.
        float tiller = 0f, portHands = 0f, starboardHands = 0f;
        int buckets = 0;
        foreach (var s in Crew)
        {
            if (s.HasTiller) tiller = s.Steer;
            portHands += s.OarPort;
            starboardHands += s.OarStarboard;
            if (s.Bailing) buckets++;
        }
        float perSide = Mathf.Max(1f, design.rowers * 0.5f);

        Rudder.angle = Mathf.MoveTowards(Rudder.angle, Mathf.Clamp(steer + tiller, -1f, 1f) * 35f, 90f * dt);
        Oars.port = Mathf.Clamp(row + steer * 0.6f + portHands / perSide, -1f, 1f);
        Oars.starboard = Mathf.Clamp(row - steer * 0.6f + starboardHands / perSide, -1f, 1f);
        if (Mathf.Abs(row) < 0.01f && Mathf.Abs(steer) > 0.01f && Body.linearVelocity.magnitude < 0.6f)
        {
            // Dead in the water: turn by paddling one side forward and the other back.
            Oars.port = steer * 0.7f;
            Oars.starboard = -steer * 0.7f;
        }

        Bilge.bailers = bailing + buckets;
        Bilge.Step(Body, transform, Hull, dt);
        Oars.Apply(Body, transform, waterlineLocal, dt);
        Rudder.Apply(Body, transform, Hull.WaterVelocity);
        Sail.Apply(Body, transform, sea.weather.Wind);
    }

    void LateUpdate()
    {
        ShowBilge();
        ShowHandles();
        if (sailVisual == null) return;
        // The boom swings on its sheet; a luffing sail shivers (a steady flutter, not a random one).
        float flutter = Sail.Luffing ? Mathf.Sin(Time.time * 23f) * 6f + Mathf.Sin(Time.time * 37f) * 3f : 0f;
        boomVisual.localRotation = Quaternion.Euler(0f, -(Sail.Boom + flutter), 0f);
        float set = Mathf.Max(Sail.set, 0.02f);
        sailVisual.localScale = new Vector3(sailVisual.localScale.x, SailHeight * set, sailVisual.localScale.z);
        sailVisual.localPosition = new Vector3(0f, SailFoot + SailHeight * set * 0.5f, -SailWidth * 0.5f);
        // The pennant at the masthead streams with the apparent wind.
        var w = Sail.ApparentWind;
        if (w.sqrMagnitude > 0.01f) pennant.localRotation = Quaternion.LookRotation(new Vector3(w.x, 0f, w.z), Vector3.up);
    }

    // The water in the hull: a level surface as high as it's filled, run to the low side. A crew can
    // see how much they've shipped (D2: the sign before the boat swamps).
    void ShowBilge()
    {
        if (bilgeVisual == null || Bilge == null) return;
        bool show = Bilge.Water > 0.002f;
        if (bilgeVisual.gameObject.activeSelf != show) bilgeVisual.gameObject.SetActive(show);
        if (!show) return;
        var (height, width, length) = Bilge.Surface;
        var c = Bilge.Centre;
        bilgeVisual.position = transform.TransformPoint(new Vector3(c.x * 0.5f, height, c.z * 0.5f));
        var ahead = Vector3.ProjectOnPlane(transform.forward, Vector3.up);
        bilgeVisual.rotation = Quaternion.LookRotation(ahead.sqrMagnitude > 1e-4f ? ahead : Vector3.forward, Vector3.up) * Quaternion.Euler(90f, 0f, 0f);
        float level = Mathf.Abs(Vector3.Dot(transform.up, Vector3.up)); // a level sheet in a heeled hull spans less of it
        bilgeVisual.localScale = new Vector3(width * level * 0.9f, length * 0.9f, 1f);
    }

    // The tiller swings with the rudder; an oar sweeps with the stroke while it's pulled; the sheet runs
    // from its hand to the boom's end.
    void ShowHandles()
    {
        if (tillerVisual != null) tillerVisual.localRotation = Quaternion.Euler(0f, -Rudder.angle, 0f);
        for (int i = 0; i < 2; i++)
        {
            if (oarVisual[i] == null) continue;
            float effort = i == 0 ? Oars.port : Oars.starboard;
            float sweep = Mathf.Abs(effort) > 0.01f ? Mathf.Sin(Oars.Stroke * 2f * Mathf.PI) * 30f * Mathf.Sign(effort) : 0f;
            oarVisual[i].localRotation = Quaternion.Euler(0f, (i == 0 ? 1f : -1f) * sweep, 0f);
        }
        if (sheetLine != null && boomVisual != null)
        {
            sheetLine.SetPosition(0, sheetHandle.transform.position);
            sheetLine.SetPosition(1, boomVisual.TransformPoint(new Vector3(0f, SailFoot, -SailWidth)));
        }
    }

    float SailHeight => Mathf.Sqrt(design.sailArea) * (design.squareSail ? 1f : 1.25f);
    float SailWidth => design.sailArea / Mathf.Max(SailHeight, 0.01f);
    float SailFoot => Mathf.Max(0.4f, design.sailHeight - SailHeight * 0.5f);

    // The look: the hull faceted, a mast, a boom that swings with its sail, and a pennant at the top.
    void BuildLook(Mesh shape)
    {
        var old = transform.Find("Look");
        if (old != null) Destroy(old.gameObject);
        var look = new GameObject("Look").transform;
        look.SetParent(transform, false);

        var hull = new GameObject("Hull").transform;
        hull.SetParent(look, false);
        hull.gameObject.AddComponent<MeshFilter>().sharedMesh = HullShape.Look(design);
        hull.gameObject.AddComponent<MeshRenderer>().sharedMaterial = hullMaterial;

        if (!design.awash)
        {
            var lid = new GameObject("Lid (keeps the sea out of the look)");
            lid.transform.SetParent(look, false);
            lid.AddComponent<MeshFilter>().sharedMesh = HullShape.Lid(design);
            var lidRenderer = lid.AddComponent<MeshRenderer>();
            lidRenderer.sharedMaterial = maskMaterial;
            lidRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            lid.SetActive(maskMaterial != null);

            var water = GameObject.CreatePrimitive(PrimitiveType.Quad);
            water.name = "Bilge water";
            Destroy(water.GetComponent<Collider>());
            water.GetComponent<MeshRenderer>().sharedMaterial = waterMaterial != null ? waterMaterial : hullMaterial;
            water.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            bilgeVisual = water.transform;
            bilgeVisual.SetParent(look, true);
            water.SetActive(false);
        }

        BuildHandles(look);

        if (design.sailArea <= 0f) return;
        float mastHeight = SailFoot + SailHeight + 0.4f;
        Part(look, "Mast", trimMaterial, new Vector3(0f, mastHeight * 0.5f - design.depth * 0.5f, design.mastForward),
            new Vector3(0.08f, mastHeight + design.depth * 0.5f, 0.08f) * Mathf.Max(1f, design.beam * 0.4f));
        var pivot = new GameObject("Boom").transform;
        pivot.SetParent(look, false);
        pivot.localPosition = new Vector3(0f, 0f, design.mastForward);
        boomVisual = pivot;
        sailVisual = Part(pivot, "Sail", sailMaterial, Vector3.zero, new Vector3(0.03f, SailHeight, SailWidth));
        sailVisual.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.TwoSided;
        var p = new GameObject("Pennant").transform;
        p.SetParent(look, false);
        p.localPosition = new Vector3(0f, mastHeight, design.mastForward);
        pennant = p;
        Part(p, "Cloth", sailMaterial, new Vector3(0f, 0f, 0.35f), new Vector3(0.02f, 0.12f, 0.7f));
    }

    // What the crew's hands take hold of, each with a look: a tiller over the stern, an oar each side
    // amidships, the sheet's end aft, the halyard at the mast's foot, a bucket in the bottom.
    void BuildHandles(Transform look)
    {
        Handles.Clear();
        float half = design.length * 0.5f, floor = design.awash ? 0.05f : -design.depth * 0.6f;
        float beamHalf = HullShape.HalfWidth(design, 0f);
        float size = Mathf.Clamp(design.length / 6f, 0.7f, 1.6f);

        // The tiller: a bar forward from the sternpost, turning with the rudder; held at its end.
        var pivot = new GameObject("Tiller").transform;
        pivot.SetParent(look, false);
        pivot.localPosition = new Vector3(0f, design.sheer + 0.05f, -half + 0.05f);
        tillerVisual = pivot;
        Part(pivot, "Bar", trimMaterial, new Vector3(0f, 0f, 0.45f * size), new Vector3(0.05f, 0.05f, 0.9f * size));
        AddHandle(pivot, Grip.Tiller, 0, new Vector3(0f, 0f, 0.85f * size));

        // The oars: one each side, over the gunwale amidships, the blade out and down in the water.
        for (int i = 0; i < 2; i++)
        {
            int side = i == 0 ? -1 : 1;
            var oar = new GameObject(side < 0 ? "Port oar" : "Starboard oar").transform;
            oar.SetParent(look, false);
            oar.localPosition = new Vector3(side * beamHalf, 0.05f, 0f);
            oarVisual[i] = oar;
            float length = Mathf.Clamp(design.beam * 1.4f, 2f, 4.2f);
            var shaft = Part(oar, "Shaft", trimMaterial, new Vector3(side * length * 0.3f, -0.25f, 0f), new Vector3(length, 0.05f, 0.05f));
            shaft.localRotation = Quaternion.Euler(0f, 0f, side * -18f);
            Part(oar, "Blade", trimMaterial, new Vector3(side * length * 0.78f, -0.42f - length * 0.12f, 0f), new Vector3(0.5f, 0.04f, 0.16f));
            AddHandle(oar, Grip.Oar, side, new Vector3(-side * 0.35f, 0.12f, 0f));
        }

        if (design.sailArea > 0f)
        {
            sheetHandle = AddHandle(look, Grip.Sheet, 0, new Vector3(beamHalf * 0.5f, 0.05f, -half + Mathf.Min(1.4f, design.length * 0.25f)));
            Part(sheetHandle.transform, "Cleat", trimMaterial, Vector3.zero, new Vector3(0.12f, 0.05f, 0.05f));
            sheetLine = sheetHandle.gameObject.AddComponent<LineRenderer>();
            sheetLine.sharedMaterial = trimMaterial;
            sheetLine.widthMultiplier = 0.02f;
            sheetLine.positionCount = 2;
            sheetLine.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            var halyard = AddHandle(look, Grip.Halyard, 0, new Vector3(0.12f, floor + 0.7f, design.mastForward));
            Part(halyard.transform, "Line", trimMaterial, Vector3.zero, new Vector3(0.03f, 0.25f, 0.03f));
        }

        if (!design.awash)
        {
            var bucket = AddHandle(look, Grip.Bucket, 0, new Vector3(-beamHalf * 0.3f, floor + 0.1f, -0.6f));
            bucket.carried = true;
            Part(bucket.transform, "Pail", trimMaterial, Vector3.zero, new Vector3(0.2f, 0.22f, 0.2f));
        }
    }

    Handle AddHandle(Transform parent, Grip grip, int side, Vector3 at)
    {
        var go = new GameObject(grip == Grip.Oar ? (side < 0 ? "Port oar grip" : "Starboard oar grip") : grip.ToString());
        go.transform.SetParent(parent, false);
        go.transform.localPosition = at;
        var h = go.AddComponent<Handle>();
        h.grip = grip;
        h.side = side;
        h.Rest = at;
        Handles.Add(h);
        return h;
    }

    static Transform Part(Transform parent, string name, Material m, Vector3 at, Vector3 size)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        Destroy(go.GetComponent<Collider>());
        go.transform.SetParent(parent, false);
        go.transform.localPosition = at;
        go.transform.localScale = size;
        go.GetComponent<MeshRenderer>().sharedMaterial = m;
        return go.transform;
    }
}
