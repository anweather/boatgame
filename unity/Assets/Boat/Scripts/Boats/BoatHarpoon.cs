using UnityEngine;

// The ship's harpoon gun on her fore deck (B297; GLOSSARY: harpoon gun): the swivel turned by its holder's look, its harpoon flown and its line pulled on the host (HarpoonGun), what it strikes found along each step of the flight, a joiner's aim, trigger and winding sent to the host, and the gun, the harpoon and the line drawn on every machine.
public sealed class BoatHarpoon
{
    public static readonly Vector3 Swivel = new Vector3(0f, ShipPlan.ForeDeck + 1.1f, 11.4f);
    public static readonly Vector3 Stock = new Vector3(0f, -0.05f, -0.9f);
    public const float Barrel = 1.3f, MostTurn = 110f, LeastPitch = -25f, MostPitch = 40f, AimSentEvery = 0.1f, WindSentEvery = 0.5f;

    readonly Boat boat;
    readonly RaycastHit[] hits = new RaycastHit[16];
    public readonly HarpoonGun Gun = new HarpoonGun();
    readonly HarpoonGun.Strikes strikes;

    Transform swivel, loaded, flown;
    LineRenderer line;
    Handle handle;
    float yaw, pitch, aimSent, wound;
    Vector2 aimShared;
    Vector3 shownAt, lastShown;
    HarpoonGun.State shownState;
    ulong heldBoat;

    public BoatHarpoon(Boat boat)
    {
        this.boat = boat;
        strikes = Strikes;
    }

    public bool Fitted => swivel != null;
    public float Yaw => yaw;
    public float Pitch => pitch;
    public Vector3 AimLocal => Quaternion.Euler(-pitch, yaw, 0f) * Vector3.forward;
    public Vector3 MuzzleLocal => Swivel + AimLocal * Barrel;
    public HarpoonGun.State Now => boat.remote ? shownState : Gun.Now;
    bool HeldHere => handle != null && handle.HeldBy != null;

    public Vector4 Shared => new Vector4(Gun.HarpoonAt.x, Gun.HarpoonAt.y, Gun.HarpoonAt.z, (int)Gun.Now);

    internal void Build(Transform look, Material wood, Material rope)
    {
        PartsOf(look, wood);
        handle = boat.Gear.AddHandle(swivel, Grip.HarpoonGun, 0, Stock);
        var lineObject = new GameObject("Harpoon line");
        lineObject.transform.SetParent(look, false);
        line = lineObject.AddComponent<LineRenderer>();
        line.sharedMaterial = rope;
        line.widthMultiplier = 0.03f;
        line.positionCount = 12;
        line.useWorldSpace = true;
        line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        line.enabled = false;
        flown = new GameObject("Flown harpoon").transform;
        flown.SetParent(look, false);
        HarpoonLook(flown, wood);
        flown.gameObject.SetActive(false);
    }

    void PartsOf(Transform look, Material wood)
    {
        BoatLook.Round(look, "Harpoon gun post", wood, Swivel - new Vector3(0f, 0.55f, 0f), 0.16f, 1.1f, Quaternion.identity);
        swivel = new GameObject("Harpoon gun").transform;
        swivel.SetParent(look, false);
        swivel.localPosition = Swivel;
        BoatLook.Part(swivel, "Stock", wood, new Vector3(0f, 0f, -0.1f), new Vector3(0.14f, 0.14f, 1.7f));
        BoatLook.Round(swivel, "Bow", wood, new Vector3(0f, 0f, 0.55f), 0.07f, 1.8f, Quaternion.Euler(0f, 0f, 90f));
        BoatLook.Part(swivel, "Lock", wood, new Vector3(0f, 0.08f, -0.45f), new Vector3(0.2f, 0.1f, 0.25f));
        loaded = new GameObject("Harpoon").transform;
        loaded.SetParent(swivel, false);
        loaded.localPosition = new Vector3(0f, 0.11f, 0.35f);
        HarpoonLook(loaded, wood);
    }

    static void HarpoonLook(Transform t, Material wood)
    {
        BoatLook.Round(t, "Shaft", wood, Vector3.zero, 0.05f, 1.6f, Quaternion.Euler(90f, 0f, 0f));
        BoatLook.Part(t, "Head", wood, new Vector3(0f, 0f, 0.85f), new Vector3(0.12f, 0.03f, 0.22f));
    }

    public void Aim(Vector3 lookWorld)
    {
        var l = boat.transform.InverseTransformDirection(lookWorld);
        if (l.sqrMagnitude < 1e-8f) return;
        l.Normalize();
        yaw = Mathf.Clamp(Mathf.Atan2(l.x, l.z) * Mathf.Rad2Deg, -MostTurn, MostTurn);
        pitch = Mathf.Clamp(Mathf.Asin(Mathf.Clamp(l.y, -1f, 1f)) * Mathf.Rad2Deg, LeastPitch, MostPitch);
        if (!boat.remote) return;
        aimSent += GameClock.Step;
        if (aimSent < AimSentEvery || Mathf.Abs(Mathf.DeltaAngle(yaw, aimShared.x)) + Mathf.Abs(pitch - aimShared.y) < 0.5f) return;
        aimSent = 0f;
        boat.Sharing.Shared?.AskHarpoon(HarpoonAsk.Aim, new Vector2(yaw, pitch), 0f);
    }

    public void Trigger()
    {
        if (boat.remote)
        {
            boat.Sharing.Shared?.AskHarpoon(HarpoonAsk.Trigger, new Vector2(yaw, pitch), 0f);
            return;
        }
        if (Gun.LineOut)
        {
            Gun.Cut();
            Debug.Log($"HARPOON {boat.name} line cut");
            return;
        }
        var muzzle = boat.transform.TransformPoint(MuzzleLocal);
        if (Gun.Fire(muzzle, boat.transform.TransformDirection(AimLocal), boat.Body.GetPointVelocity(muzzle)))
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "HARPOON {0} fired at {1:0} deg, {2:0} up", boat.name, yaw, pitch));
    }

    public void Wind(float dt)
    {
        if (Now != HarpoonGun.State.Empty && Now != HarpoonGun.State.InTheWater) return;
        if (!boat.remote)
        {
            Gun.Wind(dt);
            return;
        }
        wound += dt;
        if (wound < WindSentEvery) return;
        boat.Sharing.Shared?.AskHarpoon(HarpoonAsk.Wind, new Vector2(yaw, pitch), wound);
        wound = 0f;
    }

    public void Asked(HarpoonAsk ask, Vector2 aim, float seconds)
    {
        yaw = Mathf.Clamp(aim.x, -MostTurn, MostTurn);
        pitch = Mathf.Clamp(aim.y, LeastPitch, MostPitch);
        if (ask == HarpoonAsk.Trigger) Trigger();
        else if (ask == HarpoonAsk.Wind) Gun.Wind(Mathf.Clamp(seconds, 0f, 2f * WindSentEvery));
    }

    public void ShowShared(Vector4 harpoon, Vector2 aim)
    {
        shownAt = new Vector3(harpoon.x, harpoon.y, harpoon.z);
        shownState = (HarpoonGun.State)Mathf.RoundToInt(harpoon.w);
        aimShared = aim;
        if (HeldHere) return;
        yaw = aim.x;
        pitch = aim.y;
    }

    internal void Step(float dt, ISea sea)
    {
        if (!Fitted) return;
        float level = sea.HeightAt(Gun.Harpoon.at);
        Gun.Step(boat.forces, MuzzleLocal, level, strikes, dt);
        if (Gun.Pull > 0f && boat.Afloat.Resting) boat.Afloat.Stir();
    }

    bool Strikes(Vector3 from, Vector3 to, out IBody body, out Vector3 at)
    {
        body = null;
        at = to;
        var d = to - from;
        float far = d.magnitude;
        if (far < 1e-5f) return false;
        if (GreatBacks.Strikes(from, to)) return false;
        int n = Physics.RaycastNonAlloc(from, d / far, hits, far, ~0, QueryTriggerInteraction.Ignore);
        float nearest = float.MaxValue;
        Rigidbody struck = null;
        bool found = false;
        for (int i = 0; i < n; i++)
        {
            var h = hits[i];
            if (h.distance >= nearest || Own(h)) continue;
            nearest = h.distance;
            at = h.point;
            struck = h.rigidbody;
            found = true;
        }
        if (found && struck != null && struck.TryGetComponent(out Boat other) && other.Afloat.Resting) other.Afloat.Stir();
        if (found && struck != null && !struck.isKinematic) body = new UnityBody(struck, struck.transform);
        heldBoat = body != null && struck.TryGetComponent(out Boat held) && held.Sharing.Shared is { IsSpawned: true } shared ? shared.Id + 1 : 0;
        if (found) Debug.Log($"HARPOON {boat.name} struck {(struck != null ? struck.name : "fast ground")} {nearest:0.0} m along the step");
        return found;
    }

    internal void Into(ref BoatKeepings k)
    {
        k.gun = (byte)Gun.Now;
        k.gunAt = Gun.HarpoonAt;
        k.gunGoing = Gun.Harpoon.going;
        k.gunWound = Gun.Wound;
        if (Gun.Now != HarpoonGun.State.Holding) return;
        k.gunHeld = Gun.HeldFast ? BoatKeepings.HeldFast : heldBoat > 0 ? BoatKeepings.HeldBoat : BoatKeepings.HeldNothing;
        k.gunHeldBoat = k.gunHeld == BoatKeepings.HeldBoat ? heldBoat : 0;
        k.gunHeldLocal = Gun.HeldLocal;
    }

    internal void Keep(BoatKeepings k)
    {
        var now = (HarpoonGun.State)k.gun;
        IBody held = null;
        if (now == HarpoonGun.State.Holding)
            held = k.gunHeld == BoatKeepings.HeldFast ? HarpoonGun.FastAt(k.gunAt) : k.gunHeld == BoatKeepings.HeldBoat ? BodyOf(k.gunHeldBoat) : null;
        heldBoat = held != null && k.gunHeld == BoatKeepings.HeldBoat ? k.gunHeldBoat : 0;
        Gun.Keep(now, new Throwing.Thrown { at = k.gunAt, going = k.gunGoing }, k.gunWound, held, k.gunHeldLocal);
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "HARPOON {0} kept: {1}{2}, wound {3:0.0} s", boat.name, Gun.Now, now == HarpoonGun.State.Holding ? held != null ? Gun.HeldFast ? " fast in the ground" : " holding a boat" : " (what it held is gone: the line cut)" : "", Gun.Wound));
    }

    IBody BodyOf(ulong idPlusOne)
    {
        foreach (var b in Every<Boat>.All)
            if (b != null && b != boat && !b.Stowed && b.Body != null && b.Sharing.Shared is { IsSpawned: true } shared && shared.Id + 1 == idPlusOne)
                return new UnityBody(b.Body, b.Body.transform);
        return null;
    }

    bool Own(RaycastHit h)
    {
        var rb = h.rigidbody;
        if (rb != null && rb.TryGetComponent(out Boat other) && other.Root == boat.Root) return true;
        return h.collider.GetComponentInParent<Boat>() is { } b && b.Root == boat.Root || h.collider.GetComponentInParent<CharacterController>() != null;
    }

    internal void Show()
    {
        if (!Fitted) return;
        swivel.localRotation = Quaternion.Euler(-pitch, yaw, 0f);
        var state = Now;
        var at = boat.remote ? shownAt : Gun.HarpoonAt;
        loaded.gameObject.SetActive(state == HarpoonGun.State.Loaded);
        bool lineOut = state == HarpoonGun.State.Flying || state == HarpoonGun.State.Holding || state == HarpoonGun.State.InTheWater;
        flown.gameObject.SetActive(lineOut);
        line.enabled = lineOut;
        if (!lineOut)
        {
            lastShown = boat.transform.TransformPoint(MuzzleLocal);
            return;
        }
        var muzzle = boat.transform.TransformPoint(MuzzleLocal);
        var going = at - lastShown;
        if (going.sqrMagnitude < 1e-4f) going = at - muzzle;
        if (going.sqrMagnitude > 1e-6f) flown.SetPositionAndRotation(at, Quaternion.LookRotation(going.normalized));
        else flown.position = at;
        lastShown = at;
        float span = (at - muzzle).magnitude, sag = state == HarpoonGun.State.Holding && span >= HarpoonGun.LineLength ? 0f : Mathf.Sqrt(Mathf.Max(0f, HarpoonGun.LineLength * HarpoonGun.LineLength - span * span)) * 0.25f;
        sag = Mathf.Min(sag, Mathf.Max(0f, Mathf.Min(muzzle.y, at.y) - SeaAt(at)) + 0.5f + span * 0.05f);
        int count = line.positionCount;
        for (int i = 0; i < count; i++)
        {
            float s = i / (count - 1f);
            line.SetPosition(i, Vector3.Lerp(muzzle, at, s) + Vector3.down * (sag * 4f * s * (1f - s)));
        }
    }

    float SeaAt(Vector3 at) => boat.theSea.HeightAt(at);
}
