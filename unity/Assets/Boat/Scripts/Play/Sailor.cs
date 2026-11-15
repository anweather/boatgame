using UnityEngine;
using UnityEngine.InputSystem;

// A player aboard a boat with two hands (D7): move, look, a left hand and a right hand. A hand takes
// hold of what you're looking at (Handle) while its button is down, and what it holds decides what the
// move keys do: the tiller steers, an oar rows, the sheet trims, the halyard raises the sail, a bucket
// bails. Holding the tiller, an oar, the sheet or the halyard keeps you at your place; a bucket you
// carry about.
//
// The sailor stands on the boat, so it moves in the boat's frame; the eyes keep the horizon level (as
// a person's do), so the deck rolls under you and the sea doesn't. What the sailor does to the boat
// (Steer, oars, Bailing) is read by Boat each physics step: online, these are what a player sends.
//
// Off the boat (boat is null) the sailor is on its own feet in the world, always in first person: it
// walks the ground, wades where the water is shallow, and swims where it is deep, its head above the
// water and riding the waves (steadied: the eye follows the surface a moment behind, never under it).
// No diving. Jump at a boat's edge steps over the side; taking hold of a boat you look at, within
// reach, climbs you aboard where you took hold (D7: move, look, jump and two hands; no new button).
//
// Keys: WASD walk (or work what you hold), mouse look, left / right mouse button left / right hand,
// Space jump (over the side). Gamepad: left stick, right stick, left / right trigger, the south button.
public class Sailor : MonoBehaviour
{
    public Boat boat;
    public Camera view;
    public Material handMaterial, sleeveMaterial;
    [Tooltip("Eyes above the floor (m): kneeling or sitting in a small boat.")]
    public float eyeHeight = 1.0f;
    public float walkSpeed = 1.5f;
    [Tooltip("How far a hand reaches (m).")]
    public float reach = 2.0f;
    public float mouseLook = 0.12f, padLook = 140f;

    /// <summary>What each hand holds (0 left, 1 right), or null.</summary>
    public readonly Handle[] Holding = new Handle[2];

    /// <summary>What you'd take hold of now.</summary>
    public Handle LookingAt { get; private set; }

    // What this sailor does to the boat now, read by Boat.
    public bool HasTiller { get; private set; }
    public float Steer { get; private set; }
    /// <summary>With a motor's tiller in hand: -1 astern .. 1 ahead.</summary>
    public float Throttle { get; private set; }
    public float OarPort { get; private set; }
    public float OarStarboard { get; private set; }
    public bool Bailing { get; private set; }

    /// <summary>What just happened from something this sailor did, and when (for the readout).</summary>
    public string Said { get; private set; }
    public float SaidAt { get; private set; } = -100f;

    [Tooltip("How much of the boat's heel and pitch the view takes (0 the horizon stays level, 1 the head is nailed to the boat).")]
    [Range(0f, 1f)] public float rideShare = 0.3f;
    [Tooltip("How far a landing knocks the view down, for each of the boat's weights it lands with (m/s).")]
    public float joltBy = 0.22f;
    [Tooltip("How much the view opens for each m/s over a walk (degrees).")]
    public float widenBy = 0.9f;

    [Header("Off the boat")]
    [Tooltip("Eyes above the feet standing on land (m).")]
    public float standHeight = 1.6f;
    [Tooltip("Walking on land, wading waist deep, and swimming (m/s).")]
    public float landSpeed = 3.2f, wadeSpeed = 1.2f, swimSpeed = 1.2f;
    [Tooltip("Deeper than this you swim (m).")]
    public float swimDepth = 1.25f;
    [Tooltip("Swimming, how far the eyes are above the water (m).")]
    public float headAbove = 0.16f;
    [Tooltip("How steady the swimmer's view is: 0 rides every wave as a cork does, 1 follows the sea's slow heave only.")]
    [Range(0f, 1f)] public float swimCalm = 0.5f;
    [Tooltip("How much the waves' own motion carries a swimmer along (0 none, 1 as the water goes).")]
    [Range(0f, 1f)] public float carried = 0.6f;

    /// <summary>On a boat (else on its own feet: ashore, wading or swimming).</summary>
    public bool Aboard => boat != null;
    /// <summary>Off the boat and out of its depth.</summary>
    public bool Swimming { get; private set; }
    /// <summary>Off the boat, the boat it could climb aboard now (looked at, within reach).</summary>
    public Boat CouldBoard { get; private set; }

    Vector3 at;          // off the boat: the feet, in the world
    float floatAt;       // swimming: the water's height as the body follows it
    float stroke;        // swimming and walking: how far through a stroke or a stride
    readonly bool[] held = new bool[2];
    static readonly RaycastHit[] hits = new RaycastHit[16];

    float dip, dipSpeed, joltedAt, restFov, struckSeen;
    Vector3 feet; // on the boat (local)
    float yaw, pitch; // yaw from the boat's heading
    Arms arms;

    void Start()
    {
        // The arms live in the world, not under the boat: they're posed in world space each frame.
        var go = new GameObject("Arms");
        go.SetActive(false);
        arms = go.AddComponent<Arms>();
        arms.skin = handMaterial;
        arms.sleeve = sleeveMaterial;
        go.SetActive(true);
        if (boat != null) Board(boat);
    }

    void OnEnable() => Cursor.lockState = CursorLockMode.Locked;

    void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
        for (int i = 0; i < 2; i++) LetGo(i);
        Clear();
        if (arms != null) arms.Show(false);
        if (view != null && restFov > 0f) view.fieldOfView = restFov;
    }

    /// <summary>Step aboard a boat, by its tiller.</summary>
    public void Board(Boat b)
    {
        for (int i = 0; i < 2; i++) LetGo(i);
        if (boat != null) boat.Crew.Remove(this);
        boat = b;
        boat.Crew.Add(this);
        transform.SetParent(boat.transform, false);
        var d = boat.design;
        feet = new Vector3(0f, Floor(d), -d.length * 0.5f + Mathf.Min(1.2f, d.length * 0.2f));
        yaw = 0f;
        pitch = 15f;
        Swimming = false;
        CouldBoard = null;
        if (arms != null) arms.Show(true);
    }

    /// <summary>Climb aboard a boat at a place on it (world), keeping the way you face.</summary>
    public void Board(Boat b, Vector3 where)
    {
        float facing = transform.eulerAngles.y, look = pitch;
        Board(b);
        feet = Within(b.design, b.transform.InverseTransformPoint(where));
        yaw = Mathf.DeltaAngle(Heading(b), facing);
        pitch = look;
    }

    /// <summary>Over the side, a step out from where you stand the way given (in the boat's frame).</summary>
    public void Leave(Vector3 way)
    {
        if (boat == null) return;
        for (int i = 0; i < 2; i++) LetGo(i);
        Clear();
        float facing = Heading(boat) + yaw;
        at = boat.transform.TransformPoint(feet + way.normalized * 0.9f);
        boat.Crew.Remove(this);
        boat = null;
        transform.SetParent(null, true);
        yaw = facing;
        var sea = Sea.Instance;
        floatAt = sea != null ? sea.HeightAt(at) : at.y;
        transform.SetPositionAndRotation(at, Quaternion.Euler(0f, yaw, 0f));
    }

    static float Heading(Boat b)
    {
        var fwd = Vector3.ProjectOnPlane(b.transform.forward, Vector3.up);
        return fwd.sqrMagnitude > 1e-4f ? Mathf.Atan2(fwd.x, fwd.z) * Mathf.Rad2Deg : 0f;
    }

    // A place on a boat's deck, kept inside its sides.
    static Vector3 Within(BoatDesign d, Vector3 local)
    {
        local.z = Mathf.Clamp(local.z, -d.length * 0.42f, d.length * 0.42f);
        float half = HullShape.HalfWidth(d, local.z) * (d.awash ? 0.9f : 0.6f);
        local.x = Mathf.Clamp(local.x, -half, half);
        local.y = Floor(d);
        return local;
    }

    // Where you stand or kneel: on the floorboards of an open hull, on top of a raft.
    static float Floor(BoatDesign d) => d.awash ? 0.02f : -d.depth * 0.7f;

    void Update()
    {
        using var cost = Cost.Of("Sailor.Update");
        if (view == null) return;
        var kb = Keyboard.current;
        var mouse = Mouse.current;
        var pad = Gamepad.current;

        Vector2 move = Vector2.zero, look = Vector2.zero;
        bool[] hand = new bool[2];
        bool jump = kb != null && kb.spaceKey.wasPressedThisFrame || pad != null && pad.buttonSouth.wasPressedThisFrame;
        if (kb != null)
        {
            move += new Vector2((kb.dKey.isPressed ? 1f : 0f) - (kb.aKey.isPressed ? 1f : 0f), (kb.wKey.isPressed ? 1f : 0f) - (kb.sKey.isPressed ? 1f : 0f));
            if (kb.escapeKey.wasPressedThisFrame) Cursor.lockState = CursorLockMode.None;
        }
        if (mouse != null)
        {
            if (Cursor.lockState == CursorLockMode.Locked) look += mouse.delta.ReadValue() * mouseLook;
            else if (mouse.leftButton.wasPressedThisFrame) Cursor.lockState = CursorLockMode.Locked;
            hand[0] |= mouse.leftButton.isPressed && Cursor.lockState == CursorLockMode.Locked;
            hand[1] |= mouse.rightButton.isPressed;
        }
        if (pad != null)
        {
            move += pad.leftStick.ReadValue();
            look += pad.rightStick.ReadValue() * padLook * Time.deltaTime * new Vector2(1f, 1f);
            hand[0] |= pad.leftTrigger.ReadValue() > 0.4f;
            hand[1] |= pad.rightTrigger.ReadValue() > 0.4f;
        }
        move = Vector2.ClampMagnitude(move, 1f);
        yaw += look.x;
        pitch = Mathf.Clamp(pitch - look.y, -80f, 85f);

        bool took = hand[0] && !held[0] || hand[1] && !held[1]; // a hand closed this frame
        held[0] = hand[0];
        held[1] = hand[1];
        if (boat == null)
        {
            Afoot(move, took);
            return;
        }

        FindLookingAt();
        for (int i = 0; i < 2; i++)
        {
            if (hand[i] && Holding[i] == null && LookingAt != null && LookingAt.HeldBy == null) Grab(i, LookingAt);
            else if (!hand[i] && Holding[i] != null) LetGo(i);
        }

        Work(move);
        transform.localPosition = feet;
        transform.localRotation = Quaternion.Euler(0f, yaw, 0f);

        // Jump at the edge: over the side, the way you are going (or looking). Not with a tiller, an
        // oar or a line in hand.
        if (jump && !HasTiller && System.Array.TrueForAll(Holding, h => h == null || h.carried))
        {
            var way = Quaternion.Euler(0f, yaw, 0f) * (move.sqrMagnitude > 0.01f ? new Vector3(move.x, 0f, move.y) : Vector3.forward);
            var probe = feet + way.normalized * 0.7f;
            if ((Within(boat.design, probe) - new Vector3(probe.x, Floor(boat.design), probe.z)).sqrMagnitude > 0.04f) Leave(way);
        }
    }

    // On its own feet: walking, wading, swimming; and climbing aboard a boat taken hold of.
    void Afoot(Vector2 move, bool took)
    {
        LookingAt = null;
        float dt = Mathf.Min(Time.deltaTime, 0.05f);
        var sea = Sea.Instance;
        float ground = Ground(at), water = -1000f;
        Vector3 flow = Vector3.zero;
        if (sea != null) (water, flow) = sea.Sample(at);
        float depth = water - ground;
        Swimming = depth > swimDepth;

        float speed = Swimming ? swimSpeed : Mathf.Lerp(landSpeed, wadeSpeed, Mathf.InverseLerp(0.15f, 1.1f, depth));
        var step = Quaternion.Euler(0f, yaw, 0f) * new Vector3(move.x, 0f, move.y) * (speed * dt);
        // (Not up a wall: a step that would climb steeper than it is long is not taken.)
        var next = at + step;
        float nextGround = Ground(next);
        if (Swimming || nextGround - ground < Mathf.Max(step.magnitude * 1.5f, 0.02f)) at = next;
        else nextGround = ground;
        stroke += step.magnitude * (Swimming ? 0.9f : 0.75f);

        if (Swimming)
        {
            // Carried a little by the waves' own motion, and floating: the body follows the surface a
            // moment behind (the steadier, the longer), but the head is never let under.
            at += new Vector3(flow.x, 0f, flow.z) * (carried * dt);
            floatAt = Mathf.Lerp(floatAt, water, 1f - Mathf.Exp(-dt / Mathf.Lerp(0.1f, 1.1f, swimCalm)));
            floatAt = Mathf.Max(floatAt, water - headAbove + 0.05f);
            at.y = floatAt + headAbove - standHeight;
        }
        else
        {
            // On the ground: down to it under your weight, up onto it at once.
            at.y = at.y > nextGround ? Mathf.MoveTowards(at.y, nextGround, 7f * dt) : nextGround;
            floatAt = water;
        }
        transform.SetPositionAndRotation(at, Quaternion.Euler(0f, yaw, 0f));

        // A boat looked at, within reach: take hold with either hand and you climb aboard there.
        CouldBoard = null;
        var eye = view.transform;
        int n = Physics.SphereCastNonAlloc(eye.position, 0.25f, eye.forward, hits, reach + 0.8f, ~0, QueryTriggerInteraction.Ignore);
        float nearest = float.MaxValue;
        Vector3 where = default;
        for (int i = 0; i < n; i++)
        {
            var b = hits[i].collider.GetComponentInParent<Boat>();
            if (b == null || hits[i].distance >= nearest) continue;
            nearest = hits[i].distance;
            CouldBoard = b;
            where = hits[i].distance > 0f ? hits[i].point : b.transform.position;
        }
        if (CouldBoard != null && took) Board(CouldBoard, where);
    }

    // The ground under a place (an island's, not a boat's): its height, or far below where there is none.
    static float Ground(Vector3 p)
    {
        int n = Physics.RaycastNonAlloc(new Vector3(p.x, p.y + 3f, p.z), Vector3.down, hits, 80f, ~0, QueryTriggerInteraction.Ignore);
        float best = -1000f;
        for (int i = 0; i < n; i++)
            if (hits[i].rigidbody == null && hits[i].point.y > best) best = hits[i].point.y;
        return best;
    }

    // What the held things do with the move keys; with nothing fixed in hand, walk.
    void Work(Vector2 move)
    {
        Clear();
        bool anchored = false, portOar = false, starboardOar = false;
        var sail = boat.Sail;
        foreach (var h in Holding)
        {
            if (h == null) continue;
            switch (h.grip)
            {
                case Grip.Tiller:
                    HasTiller = true;
                    Steer = move.x;
                    Throttle = h.motor ? move.y : 0f;
                    anchored = true;
                    break;
                case Grip.Oar:
                    if (h.side < 0) portOar = true; else starboardOar = true;
                    anchored = true;
                    break;
                case Grip.Sheet:
                    sail.sheet = Mathf.Clamp(sail.sheet + move.y * 30f * Time.deltaTime, sail.minBoom, sail.maxBoom);
                    anchored = true;
                    break;
                case Grip.Halyard:
                    sail.set = Mathf.Clamp01(sail.set + move.y * 0.35f * Time.deltaTime);
                    anchored = true;
                    break;
                case Grip.Bucket:
                    Bailing = Mathf.Abs(move.y) > 0.3f;
                    break;
            }
        }
        // Oars: forward rows ahead; with one in each hand, the turn keys pull one side harder.
        float turn = portOar && starboardOar ? move.x : 0f;
        if (portOar) OarPort = Mathf.Clamp(move.y + turn, -1f, 1f);
        if (starboardOar) OarStarboard = Mathf.Clamp(move.y - turn, -1f, 1f);

        if (anchored || Bailing) return;
        var d = boat.design;
        var step = Quaternion.Euler(0f, yaw, 0f) * new Vector3(move.x, 0f, move.y) * (walkSpeed * Time.deltaTime);
        feet += step;
        feet.z = Mathf.Clamp(feet.z, -d.length * 0.42f, d.length * 0.42f);
        float half = HullShape.HalfWidth(d, feet.z) * (d.awash ? 0.9f : 0.6f);
        feet.x = Mathf.Clamp(feet.x, -half, half);
        feet.y = Floor(d);
    }

    void Clear()
    {
        HasTiller = Bailing = false;
        Steer = Throttle = OarPort = OarStarboard = 0f;
    }

    void FindLookingAt()
    {
        LookingAt = null;
        float best = 14f;
        var eye = view.transform;
        foreach (var b in boat.Root.Craft)
        foreach (var h in b.Handles)
        {
            if (!h.isActiveAndEnabled) continue;
            if (h.HeldBy != null && h.HeldBy != this) continue;
            if (System.Array.IndexOf(Holding, h) >= 0) continue;
            var to = h.transform.position - eye.position;
            if (to.magnitude > reach) continue;
            float angle = Vector3.Angle(eye.forward, to);
            if (angle < best)
            {
                best = angle;
                LookingAt = h;
            }
        }
    }

    void Grab(int i, Handle h)
    {
        Holding[i] = h;
        h.HeldBy = this;
    }

    void LetGo(int i)
    {
        var h = Holding[i];
        if (h == null) return;
        Holding[i] = null;
        h.HeldBy = null;
        if (h.grip == Grip.Spar && boat != null && Place(h)) return;
        // A bucket or a spar is put down where you are.
        if (h.carried && boat != null)
        {
            h.Rest = feet + new Vector3(0.25f, 0.05f, 0.2f);
            h.transform.localPosition = h.Rest;
        }
    }

    // A spar let go where it's needed: on a broken mast's step it's a new mast; across to a boat
    // alongside (where you look) it's a beam lashing the two together. Used, it's gone from the bottom
    // of the boat. Anywhere else it's put down.
    bool Place(Handle spar)
    {
        var eye = view.transform;
        foreach (var b in boat.Root.Craft)
        {
            if (!b.MastBroken) continue;
            var foot = b.MastFoot;
            var to = foot - eye.position;
            if (to.magnitude < reach + 1.5f && Vector3.Angle(eye.forward, to) < 25f) // a spar reaches further than a hand
            {
                b.StepMast();
                Use(spar, "You step the spar: a new mast. Raise the sail on the halyard.");
                return true;
            }
        }
        // The first boat the eye meets past this one.
        var hits = Physics.RaycastAll(eye.position, eye.forward, 8f);
        System.Array.Sort(hits, (x, y) => x.distance.CompareTo(y.distance));
        foreach (var hit in hits)
        {
            var other = hit.collider.GetComponentInParent<Boat>();
            if (other == null || other == boat) continue;
            var (done, said) = Boat.Lash(boat, other);
            if (done) Use(spar, said);
            else Say(said);
            return done;
        }
        return false;
    }

    void Use(Handle spar, string said)
    {
        spar.GetComponentInParent<Boat>()?.Handles.Remove(spar);
        spar.gameObject.SetActive(false);
        Say(said);
    }

    void Say(string said)
    {
        Said = said;
        SaidAt = Time.time;
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("Sailor.LateUpdate");
        if (view == null) return;
        if (boat == null)
        {
            // On its own feet: the eyes over them, level; a little sway with each stride or stroke.
            float sway = Swimming ? 0.035f * Mathf.Sin(stroke * 2.2f) : 0.02f * Mathf.Abs(Mathf.Sin(stroke * 2.6f));
            var head = transform.position + Vector3.up * (standHeight + sway);
            var facing = Quaternion.Euler(pitch, yaw, Swimming ? 1.2f * Mathf.Sin(stroke * 1.1f) : 0f);
            view.transform.SetPositionAndRotation(head, facing);
            if (restFov > 0f) view.fieldOfView = Mathf.Lerp(view.fieldOfView, restFov, 1f - Mathf.Exp(-Time.deltaTime / 0.6f));
            // The hands: low and ready ashore; swimming, out in front, drawing back in turn.
            var hand = new Vector3[2];
            for (int i = 0; i < 2; i++)
            {
                float pull = Swimming ? 0.5f + 0.5f * Mathf.Sin(stroke * 2.2f + i * Mathf.PI) : 0f;
                hand[i] = head + facing * (Swimming
                    ? new Vector3((i == 0 ? -0.22f : 0.22f) * (1f + 0.4f * pull), -0.32f - 0.06f * pull, 0.55f - 0.25f * pull)
                    : new Vector3(i == 0 ? -0.24f : 0.24f, -0.3f, 0.45f));
            }
            if (arms != null) arms.Pose(head, Quaternion.Euler(0f, yaw, 0f), hand[0], hand[1], facing);
            return;
        }
        // The eyes: above the feet, the horizon level.
        var fwd = Vector3.ProjectOnPlane(boat.transform.forward, Vector3.up);
        float heading = fwd.sqrMagnitude > 1e-4f ? Mathf.Atan2(fwd.x, fwd.z) * Mathf.Rad2Deg : 0f;
        // A landing off a crest knocks you down a little: the knees give and come back.
        var root = boat.Root;
        if (root.Slam > 0.8f && Time.time - joltedAt > 0.3f)
        {
            joltedAt = Time.time;
            dipSpeed -= Mathf.Min(root.Slam, 6f) * joltBy;
        }
        if (root.StruckAt > struckSeen)
        {
            struckSeen = root.StruckAt;
            dipSpeed -= Mathf.Min(root.StruckBy, 8f) * joltBy;
        }
        float dt = Mathf.Min(Time.deltaTime, 0.05f);
        dipSpeed += (-dip * 180f - dipSpeed * 16f) * dt;
        dip += dipSpeed * dt;
        var eyes = transform.position + Vector3.up * (eyeHeight + Mathf.Clamp(dip, -0.35f, 0.1f));
        // The view takes a share of the boat's heel and pitch (all of it would turn the stomach; none
        // and the boat seems to roll under a head that floats), and opens a little with speed.
        var tilt = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(Vector3.up, boat.transform.up), rideShare);
        var turn = tilt * Quaternion.Euler(pitch, heading + yaw, 0f);
        view.transform.SetPositionAndRotation(eyes, turn);
        if (restFov <= 0f) restFov = view.fieldOfView;
        var going = root.Body.linearVelocity; going.y = 0f;
        view.fieldOfView = Mathf.Lerp(view.fieldOfView, restFov + Mathf.Clamp(going.magnitude - 3f, 0f, 9f) * widenBy, 1f - Mathf.Exp(-dt / 0.6f));

        // The hands: on what they hold, or resting in front; a carried thing goes low in front, dipping
        // into the bilge as you bail. The arms follow them.
        var at = new Vector3[2];
        for (int i = 0; i < 2; i++)
        {
            var h = Holding[i];
            if (h != null && h.carried)
            {
                float dip = Bailing ? Mathf.Abs(Mathf.Sin(Time.time * Mathf.PI / boat.Bilge.scoopPeriod)) * 0.4f : 0f;
                var carry = eyes + turn * new Vector3(i == 0 ? -0.15f : 0.15f, -0.55f - dip, 0.5f);
                h.transform.position = carry;
                at[i] = carry + Vector3.up * 0.12f;
            }
            else if (h != null) at[i] = h.transform.position;
            else at[i] = eyes + turn * new Vector3(i == 0 ? -0.24f : 0.24f, -0.24f, 0.5f); // low in view, ready
        }
        if (arms != null) arms.Pose(eyes, Quaternion.Euler(0f, heading + yaw, 0f), at[0], at[1], turn);
    }
}
