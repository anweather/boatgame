using UnityEngine;

// The village's new mast (B39; GLOSSARY: new mast): a spar with a sail rolled round it, as the wreck's was, stood
// in the sand beside the dock's landward end, in every game, for a raft whose mast the first trip's gust took. Taken
// up by a hand that looks at it (afoot), carried in front while the hand stays closed, and let go looking at a broken
// mast's step (from the dock or wading beside the boat) it is that boat's new mast (Boat.StepMast), and gone; let go
// anywhere else it falls, to lie, roll or float there. It has no body in the physics until it is let go somewhere
// (standing, carried or used it touches nothing). In a session the host keeps where it is and who holds it
// (Net/NetWorld), and steps it.
public class VillageMast : MonoBehaviour
{
    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public static VillageMast Instance { get; private set; }

    public int State { get; private set; }
    public bool Used => State == 1;
    public bool HeldHere => mine;
    public bool Moved => moved;
    public Vector3 Stands { get; private set; }
    public Quaternion StandsTurned { get; private set; }

    public const float Length = 4f, Thick = 0.13f;

    Rigidbody body;
    bool moved, mine, pointed, hidden;
    float taken;

    static bool Keeper => Shared.Keeper;
    static int Me => Shared.Me;

    public static VillageMast Make(Vector3 foot, Vector3 lean)
    {
        var go = new GameObject("Village's new mast");
        var mast = go.AddComponent<VillageMast>();
        BuildingKit.Beam(go.transform, new Vector3(0f, 0f, -Length * 0.5f), new Vector3(0f, 0f, Length * 0.5f), 0.11f, name: "Spar");
        BuildingKit.Beam(go.transform, new Vector3(0f, 0f, 0.5f - 1.1f), new Vector3(0f, 0f, 0.5f + 1.1f), 0.26f, look: KitLook.Cloth, name: "Rolled sail");
        mast.StandsTurned = Quaternion.LookRotation(Vector3.up + lean * 0.12f, -lean);
        mast.Stands = foot + mast.StandsTurned * Vector3.forward * (Length * 0.5f - 0.05f);
        go.transform.SetPositionAndRotation(mast.Stands, mast.StandsTurned);
        return mast;
    }

    void OnEnable() => Instance = this;

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public bool HeldBy(int who) => who == Me ? mine : State == 2 + who;

    public Vector3 HandOn(Vector3 from) => LooseGrips.Hand(transform.position, transform.forward, Length, Thick, from);

    public void CarryMine(Vector3 eyes, float yaw)
    {
        if (mine) Carry(eyes, yaw);
    }

    public void CarryFor(int who, Vector3 eyes, float yaw)
    {
        if (who != Me && State == 2 + who) Carry(eyes, yaw);
    }

    public Vector4 Place { get { var p = transform.position; return new Vector4(p.x, p.y, p.z, State); } }
    public Quaternion Turn => transform.rotation;

    public void Show(Vector4 place, Quaternion turn)
    {
        int state = Mathf.RoundToInt(place.w);
        if (mine)
        {
            if (state == 2 + Me || GameClock.Time - taken < 1.5f) return;
            Release();
        }
        State = state;
        if (state != 0) return;
        var to = (Vector3)place;
        bool far = (to - transform.position).sqrMagnitude > 9f;
        float k = far ? 1f : 1f - Mathf.Exp(-GameClock.Step * 14f);
        transform.SetPositionAndRotation(Vector3.Lerp(transform.position, to, k), Quaternion.Slerp(transform.rotation, turn, k));
    }

    public void TakeBy(int who)
    {
        if (State == 0) State = 2 + who;
    }

    public void DropAt(Vector3 at, Quaternion turn)
    {
        if (State == 1) return;
        State = 0;
        moved = true;
        transform.SetPositionAndRotation(at, turn);
        Loosen();
        body.position = at;
        body.rotation = turn;
        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
    }

    public void LieAt(Vector3 at, Quaternion turn)
    {
        if (State == 1) return;
        stillFor = 0f;
        Release();
        State = 0;
        moved = true;
        if (body != null)
        {
            body.isKinematic = true;
            body.interpolation = RigidbodyInterpolation.None;
            body.position = at;
            body.rotation = turn;
        }
        Settle();
        transform.SetPositionAndRotation(at, turn);
    }

    void Loosen()
    {
        if (body != null) return;
        var solid = gameObject.AddComponent<CapsuleCollider>();
        solid.direction = 2;
        solid.radius = Thick;
        solid.height = Length;
        body = gameObject.AddComponent<Rigidbody>();
        body.mass = 30f;
        body.linearDamping = 0.4f;
        body.angularDamping = 3f;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.isKinematic = !Keeper;
        gameObject.AddComponent<Flotsam>().radius = Thick;
    }

    void Settle()
    {
        if (body == null) return;
        Destroy(GetComponent<Flotsam>());
        Destroy(body);
        Destroy(GetComponent<Collider>());
        body = null;
    }

    public bool StepBy(Vector3 near)
    {
        if (State == 1) return false;
        var boat = BrokenNear(near, 8f);
        if (LandFaces.Gone(boat))
        {
            DropAt(transform.position, transform.rotation);
            return false;
        }
        boat.StepMast();
        State = 1;
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "MAST the village's new mast stepped on the {0} at {1:0.00} s of the world's clock", boat.design.name, GameClock.World));
        return true;
    }

    public void Load(bool used, bool wasMoved, Vector3 at, Quaternion turn)
    {
        if (!Keeper) return;
        Release();
        if (used) { State = 1; return; }
        State = 0;
        if (wasMoved && Ashore(at)) LieAt(at, turn);
        else if (wasMoved) DropAt(at, turn);
        else
        {
            moved = false;
            Settle();
            transform.SetPositionAndRotation(Stands, StandsTurned);
        }
    }

    float stillFor;
    Vector3 landKnown = new(float.NaN, 0f, 0f);

    void Rests()
    {
        var islands = Islands.Instance;
        var sea = theSea;
        if (islands == null || !sea.Here) return;
        var p = transform.position;
        var xz = new Vector2(p.x, p.z);
        if (!islands.SolidAt(xz))
        {
            float ground = LandUnder(xz, islands.seed);
            if (float.IsNaN(ground)) return;
            LieAt(new Vector3(p.x, ground + Thick, p.z), transform.rotation);
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "MAST the village's new mast held at ({0:0.0}, {1:0.0}, {2:0.0}): its island has no ground here yet", p.x, ground + Thick, p.z));
            return;
        }
        bool still = body.linearVelocity.sqrMagnitude < Haul.StillBelow * Haul.StillBelow && p.y > sea.HeightAt(p) + Haul.Ashore;
        stillFor = still ? stillFor + GameClock.Step : 0f;
        if (stillFor >= Haul.StillFor) LieAt(p, transform.rotation);
    }

    float LandUnder(Vector2 xz, int seed)
    {
        if (!float.IsNaN(landKnown.x) && (new Vector2(landKnown.x, landKnown.y) - xz).sqrMagnitude < 1f) return landKnown.z;
        var plan = Strewn.On(seed, xz);
        float h = plan != null ? plan.Height(xz) : float.NaN;
        float ground = h > Haul.Ashore ? h : float.NaN;
        landKnown = new Vector3(xz.x, xz.y, ground);
        return ground;
    }

    static bool Ashore(Vector3 at)
    {
        var xz = new Vector2(at.x, at.z);
        var plan = Strewn.On(WashUp.Seed, xz);
        return plan != null && plan.Height(xz) >= Strewn.AboveSea;
    }

    static ILandBoat BrokenNear(Vector3 at, float within)
    {
        ILandBoat best = null;
        float d = within;
        foreach (var b in LandFaces.BoatsHere)
        {
            if (b.Stowed || !b.MastBroken) continue;
            float far = (b.MastFoot - at).magnitude;
            if (far < d) { d = far; best = b; }
        }
        return best;
    }

    public void Release()
    {
        if (!mine) return;
        mine = false;
        var s = LandCrew.Mine;
        if (s != null && s.Carrying == 2) s.Carrying = 0;
    }

    bool LookedAt(Transform eye, float reach, out Vector3 point)
    {
        var axis = transform.forward;
        var end = transform.position - axis * (Length * 0.5f);
        var w = eye.position - end;
        float b = Vector3.Dot(axis, eye.forward), d = Vector3.Dot(axis, w), e = Vector3.Dot(eye.forward, w);
        float under = 1f - b * b;
        float s = under > 1e-4f ? Mathf.Clamp((d - b * e) / under, 0f, Length) : 0f;
        point = end + axis * s;
        float t = Vector3.Dot(point - eye.position, eye.forward);
        if (t < 0f || t > reach) return false;
        return (eye.position + eye.forward * t - point).magnitude < Thick + 0.3f;
    }

    void Update()
    {
        using var cost = Cost.Of("VillageMast.Update");
        var s = LandCrew.Mine;
        bool keeper = Keeper;
        if (pointed && s != null) s.LooseAt = null;
        pointed = false;
        if ((State == 1) != hidden)
        {
            hidden = State == 1;
            foreach (var r in GetComponentsInChildren<Renderer>()) r.enabled = !hidden;
            if (hidden) Settle();
        }
        if (hidden)
        {
            Release();
            return;
        }
        if (mine && keeper && State != 2 + Me) Release();
        var cam = Camera.main;
        if (State == 0)
        {
            if (body != null && body.isKinematic == keeper) body.isKinematic = !keeper;
            if (keeper && body != null) Rests();
        }
        else if (!mine)
        {
            if (body != null) body.isKinematic = true;
            IShared holder = null;
            foreach (var other in Crews.Shared)
                if (Crews.Alive(other) && !other.IsOwner && other.Who == State - 2) holder = other;
            if (holder != null) Carry(holder.Eyes, holder.LookYaw);
            else if (keeper) DropAt(transform.position, transform.rotation);
        }
        if (s == null || cam == null) return;
        bool afoot = !s.Aboard && !s.Hanging && !s.Diving;
        if (mine)
        {
            if (body != null) body.isKinematic = true;
            Carry(cam.transform.position, cam.transform.eulerAngles.y);
            s.Carrying = 2;
            var boat = BrokenNear(cam.transform.position, s.ArmsReach + 4f);
            bool fits = !LandFaces.Gone(boat) && Vector3.Angle(cam.transform.forward, boat.MastFoot - cam.transform.position) < 30f;
            if (fits)
            {
                s.LooseAt = boat.MastFoot;
                pointed = true;
            }
            if (!afoot) Let(false);
            else if (!s.HandHeld) Let(fits);
            return;
        }
        if (State != 0 || !afoot || s.Carrying != 0 || !LookedAt(cam.transform, s.ArmsReach + 1.2f, out var at)) return;
        s.LooseAt = at;
        pointed = true;
        if (s.HandClosed) Take();
    }

    public void Take()
    {
        if (State != 0) return;
        mine = true;
        taken = GameClock.Time;
        State = 2 + Me;
        moved = true;
        if (!Keeper) Shared.Send.TakeMast();
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "MAST the village's new mast taken up at {0:0.00} s of the world's clock", GameClock.World));
    }

    void Let(bool step)
    {
        Release();
        var at = transform.position;
        if (step)
        {
            if (Keeper) StepBy(Camera.main.transform.position);
            else
            {
                State = 1;
                Shared.Send.StepMast(Camera.main.transform.position);
            }
            return;
        }
        if (Keeper) DropAt(at, transform.rotation);
        else
        {
            State = 0;
            Shared.Send.DropMast(at, transform.rotation);
        }
    }

    void Carry(Vector3 eyes, float yaw)
    {
        var flat = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
        var at = eyes + Quaternion.Euler(0f, yaw, 0f) * LooseThings.PartCarried;
        transform.SetPositionAndRotation(at, Quaternion.LookRotation(Vector3.Cross(Vector3.up, flat), Vector3.up));
    }
}
