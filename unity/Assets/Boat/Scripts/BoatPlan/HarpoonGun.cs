using UnityEngine;

// The ship's harpoon gun (B297, D24; GLOSSARY: harpoon gun): its harpoon fired along the aim and falling as a thrown thing does (Throwing), held in what it strikes, and its line a stiff damped spring between the bow and the harpoon that pulls both bodies, as the anchor's line pulls the bow; cut free, or wound and loaded again by a hand.
public sealed class HarpoonGun
{
    public const float HarpoonMass = 5f, Speed = 40f, LineLength = 60f, ReloadSeconds = 10f, Stiff = 6f, Damped = 3.5f;

    public enum State { Loaded, Flying, Holding, InTheWater, Empty }

    public delegate bool Strikes(Vector3 from, Vector3 to, out IBody body, out Vector3 at);

    public State Now { get; private set; } = State.Loaded;
    public Throwing.Thrown Harpoon { get; private set; }
    public IBody Held { get; private set; }
    public Vector3 HeldLocal { get; private set; }
    public float Pull { get; private set; }
    public float Wound { get; private set; }
    public float Out { get; private set; }

    float flying;

    public bool LineOut => Now == State.Flying || Now == State.Holding || Now == State.InTheWater;

    public Vector3 HarpoonAt => Now == State.Holding && Held != null ? Held.TransformPoint(HeldLocal) : Harpoon.at;

    public bool Fire(Vector3 muzzle, Vector3 aim, Vector3 shipGoing)
    {
        if (Now != State.Loaded || aim.sqrMagnitude < 1e-8f) return false;
        Harpoon = new Throwing.Thrown { at = muzzle, going = aim.normalized * Speed + shipGoing };
        flying = 0f;
        Now = State.Flying;
        return true;
    }

    public void Hold(IBody body, Vector3 at)
    {
        Held = body;
        HeldLocal = body.InverseTransformDirection(at - body.Position);
        Harpoon = new Throwing.Thrown { at = at };
        Now = State.Holding;
    }

    public bool HeldFast => Now == State.Holding && Held is Ground;

    public static IBody FastAt(Vector3 at) => new Ground(at);

    public void Keep(State now, Throwing.Thrown harpoon, float wound, IBody held, Vector3 heldLocal)
    {
        Pull = 0f;
        flying = 0f;
        Held = null;
        HeldLocal = Vector3.zero;
        Wound = now == State.Empty || now == State.InTheWater ? Mathf.Clamp(wound, 0f, ReloadSeconds) : 0f;
        Harpoon = now == State.Flying ? harpoon : new Throwing.Thrown { at = harpoon.at };
        Now = now;
        if (now == State.Holding)
        {
            if (held == null)
            {
                Out = 0f;
                Now = State.Empty;
                return;
            }
            Held = held;
            HeldLocal = heldLocal;
        }
        if (now == State.Loaded || now == State.Empty) Out = 0f;
    }

    public void Cut()
    {
        if (!LineOut) return;
        Held = null;
        Pull = 0f;
        Out = 0f;
        Wound = 0f;
        Now = State.Empty;
    }

    public void Wind(float dt)
    {
        if (Now != State.Empty && Now != State.InTheWater) return;
        Pull = 0f;
        Held = null;
        Wound += dt;
        if (Wound < ReloadSeconds) return;
        Wound = 0f;
        Out = 0f;
        Now = State.Loaded;
    }

    public void Step(IBody ship, Vector3 bowLocal, float sea, Strikes strikes, float dt)
    {
        var bow = ship.TransformPoint(bowLocal);
        if (Now == State.Flying) Fly(bow, sea, strikes, dt);
        Out = LineOut ? (HarpoonAt - bow).magnitude : 0f;
        Pull = Now == State.Holding && Held != null ? Tow(ship, bow) : 0f;
    }

    void Fly(Vector3 bow, float sea, Strikes strikes, float dt)
    {
        flying += dt;
        while (flying >= Throwing.Step && Now == State.Flying)
        {
            flying -= Throwing.Step;
            var was = Harpoon;
            var next = Tethered(Throwing.Once(was), bow);
            if (strikes != null && strikes(was.at, next.at, out var body, out var at))
            {
                if (body != null) Hold(body, at);
                else Fixed(at);
                return;
            }
            Harpoon = next;
            if (next.at.y <= sea && next.going.y < 0f) Now = State.InTheWater;
        }
    }

    static Throwing.Thrown Tethered(Throwing.Thrown t, Vector3 bow)
    {
        var d = t.at - bow;
        float far = d.magnitude;
        if (far <= LineLength) return t;
        var along = d / far;
        t.at = bow + along * LineLength;
        float outward = Vector3.Dot(t.going, along);
        if (outward > 0f) t.going -= along * outward;
        return t;
    }

    void Fixed(Vector3 at)
    {
        Held = new Ground(at);
        HeldLocal = Vector3.zero;
        Harpoon = new Throwing.Thrown { at = at };
        Now = State.Holding;
    }

    float Tow(IBody ship, Vector3 bow)
    {
        var tip = Held.TransformPoint(HeldLocal);
        var d = tip - bow;
        float far = d.magnitude;
        if (far <= LineLength || far < 1e-4f) return 0f;
        var along = d / far;
        float shared = SharedMass(ship.Mass, Held.Mass);
        float parting = Vector3.Dot(Held.GetPointVelocity(tip) - ship.GetPointVelocity(bow), along);
        float pull = Mathf.Max(0f, shared * (Stiff * (far - LineLength) + Damped * parting));
        ship.AddForceAtPosition(along * pull, bow);
        if (!(Held is Ground)) Held.AddForceAtPosition(-along * pull, tip);
        return pull;
    }

    public static float SharedMass(float a, float b) => float.IsPositiveInfinity(b) ? a : a * b / Mathf.Max(a + b, 1e-4f);

    sealed class Ground : IBody
    {
        readonly Vector3 at;
        public Ground(Vector3 at) => this.at = at;
        public float Mass => float.PositiveInfinity;
        public Vector3 Forward => Vector3.forward;
        public Vector3 Up => Vector3.up;
        public Vector3 Position => at;
        public Matrix4x4 LocalToWorld => Matrix4x4.TRS(at, Quaternion.identity, Vector3.one);
        public Vector3 WorldCenterOfMass => at;
        public Vector3 Velocity => Vector3.zero;
        public Vector3 Gravity => Vector3.zero;
        public Vector3 GetPointVelocity(Vector3 p) => Vector3.zero;
        public Vector3 TransformPoint(Vector3 local) => at + local;
        public Vector3 TransformDirection(Vector3 local) => local;
        public Vector3 InverseTransformDirection(Vector3 world) => world;
        public void AddForceAtPosition(Vector3 force, Vector3 p) { }
        public void AddForce(Vector3 force) { }
    }
}

public enum HarpoonAsk { Aim, Trigger, Wind }
