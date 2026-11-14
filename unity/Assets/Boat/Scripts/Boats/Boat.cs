using UnityEngine;

// A boat from its design (BoatDesign): its hull in the water (Hull), its oars, rudder and sail, and
// what its helm asks of them. Whoever is at the helm (Helm, for now the one local player) sets the
// inputs; the boat turns them into forces every physics step. Online the host will run this (D1) and
// the crew will each hold a job: steer, row, trim the sail.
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

    Transform sailVisual, boomVisual, pennant, bilgeVisual;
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
        Rudder.angle = Mathf.MoveTowards(Rudder.angle, steer * 35f, 90f * dt);
        Oars.port = Mathf.Clamp(row + steer * 0.6f, -1f, 1f);
        Oars.starboard = Mathf.Clamp(row - steer * 0.6f, -1f, 1f);
        if (Mathf.Abs(row) < 0.01f && Mathf.Abs(steer) > 0.01f && Body.linearVelocity.magnitude < 0.6f)
        {
            // Dead in the water: turn by paddling one side forward and the other back.
            Oars.port = steer * 0.7f;
            Oars.starboard = -steer * 0.7f;
        }

        Bilge.bailers = bailing;
        Bilge.Step(Body, transform, Hull, dt);
        Oars.Apply(Body, transform, waterlineLocal, dt);
        Rudder.Apply(Body, transform, Hull.WaterVelocity);
        Sail.Apply(Body, transform, sea.weather.Wind);
    }

    void LateUpdate()
    {
        ShowBilge();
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
