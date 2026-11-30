using UnityEngine;

// The meteor charm (D41, D7: what a hand holds decides what it does, no new button): a small glowing stone laid by the player at the start, on the deck she starts on, a step from her and as far as it can be from the deck's handles, or on the ground before her. Look at it within reach and close a hand to take it; it stays in that hand while the hand is held, and opening the hand lays it under the hand (on a deck or the ground; over the water it goes back where it was). Holding it, the place where the look meets the sea or the ground shows as a ring of the burst's size (MeteorAim; past the reach, where it falls short); closing the other, empty hand casts the meteor there (Meteors.Cast), one at a time: the next only once the last has landed and half a second more. It has no collider and no body, so nothing in the world's physics moves for it. Not saved: every session lays one.
[DefaultExecutionOrder(1000)]
public class MeteorCharm : MonoBehaviour
{
    public const float Size = 0.14f, TakenWithin = 0.6f, LookedWithinDegrees = 12f, LaidAhead = 0.9f, RingSteps = 48, RestSeconds = 0.5f;

    public static MeteorCharm Instance { get; private set; }

    public int Hand { get; private set; } = -1;
    public bool Laid { get; private set; }
    public bool LookedAt { get; private set; }
    public bool Aiming { get; private set; }
    public Vector3 AimAt { get; private set; }
    public Vector3 CastAt { get; private set; }
    public int Casts { get; private set; }

    Transform homeParent;
    Vector3 homeLocal;
    LineRenderer ring;
    MeshRenderer stone;
    float readyAt;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (Instance != null || Sea.Instance == null) return;
        new GameObject("Meteor charm").AddComponent<MeteorCharm>();
    }

    void Awake()
    {
        Instance = this;
        var look = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        look.name = "Stone";
        Destroy(look.GetComponent<Collider>());
        look.transform.SetParent(transform, false);
        look.transform.localScale = new Vector3(Size, Size * 0.8f, Size);
        stone = look.GetComponent<MeshRenderer>();
        stone.sharedMaterial = MeteorLooks.CharmMaterial;
        stone.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        stone.enabled = false;
        var drawn = new GameObject("Aim ring");
        drawn.transform.SetParent(transform, false);
        ring = drawn.AddComponent<LineRenderer>();
        ring.sharedMaterial = MeteorLooks.CharmMaterial;
        ring.loop = true;
        ring.useWorldSpace = true;
        ring.positionCount = (int)RingSteps;
        ring.widthMultiplier = 0.25f;
        ring.startColor = ring.endColor = new Color(1f, 0.45f, 0.12f, 0.9f);
        ring.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        ring.enabled = false;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("MeteorCharm.LateUpdate");
        var s = LandCrew.Mine;
        var view = Camera.main;
        if (s == null || view == null) return;
        if (!Laid)
        {
            if (GameClock.Time < 1f) return;
            LayAtStart(s, view.transform);
            return;
        }
        var eyes = view.transform;
        if (Hand < 0)
        {
            ring.enabled = false;
            var to = transform.position - eyes.position;
            LookedAt = to.magnitude <= s.ArmsReach + TakenWithin && Vector3.Angle(eyes.forward, to) <= LookedWithinDegrees && s.LookedAt == null && !s.LooseAt.HasValue;
            for (int h = 0; h < 2 && LookedAt; h++)
                if (s.Closed(h) && !s.Holds(h) && !InLooseHand(h)) Take(h);
            return;
        }
        LookedAt = false;
        if (!s.Down(Hand))
        {
            LetGo(s);
            return;
        }
        transform.SetParent(null, true);
        transform.SetPositionAndRotation(eyes.position + eyes.rotation * new Vector3(Hand == 0 ? -0.22f : 0.22f, -0.28f, 0.5f), eyes.rotation);
        Aim(s, eyes);
        int other = 1 - Hand;
        if (Aiming && s.Closed(other) && !s.Holds(other) && !InLooseHand(other) && s.LookedAt == null && !s.LooseAt.HasValue && Ready) Cast(eyes.position);
    }

    public bool Ready => GameClock.Time >= readyAt;

    static bool InLooseHand(int h) => LooseThings.Instance != null && LooseThings.Instance.InHand(h) != null;

    void Aim(ILandCrew s, Transform eyes)
    {
        var from = eyes.position;
        var look = eyes.forward;
        double groundAlong = Meteors.GroundAlong(from, look);
        Aiming = MeteorAim.Point((from.x, from.y, from.z), (look.x, look.y, look.z), (x, z) => Meteors.SeaAt(x, z), groundAlong, out var p, out _);
        ring.enabled = Aiming;
        if (!Aiming) return;
        var meteors = Meteors.Here;
        var (x, z, _) = MeteorStrike.Landing(new MeteorCast(from.x, from.z, p.x, p.z, 0), meteors.Play.Rules);
        AimAt = new Vector3((float)x, (float)Meteors.GroundYAt(x, z), (float)z);
        float radius = (float)MeteorStrike.BurstRadiusOf(meteors.Play.Spell, 1, meteors.Play.Rules);
        for (int i = 0; i < RingSteps; i++)
        {
            float a = i * Mathf.PI * 2f / RingSteps;
            float px = AimAt.x + Mathf.Cos(a) * radius, pz = AimAt.z + Mathf.Sin(a) * radius;
            ring.SetPosition(i, new Vector3(px, (float)Meteors.GroundYAt(px, pz) + 0.15f, pz));
        }
    }

    void Cast(Vector3 from)
    {
        var meteors = Meteors.Here;
        CastAt = AimAt;
        meteors.Cast(from, CastAt);
        readyAt = GameClock.Time + meteors.Play.Spell.FallTicks / (float)meteors.Play.Spell.TicksPerSecond + RestSeconds;
        Casts++;
    }

    void Take(int h)
    {
        Hand = h;
        Debug.Log($"METEOR CHARM taken in the {(h == 0 ? "left" : "right")} hand");
    }

    void LetGo(ILandCrew s)
    {
        Hand = -1;
        Aiming = false;
        ring.enabled = false;
        if (!LayUnder(s, transform.position))
        {
            transform.SetParent(homeParent, false);
            transform.localPosition = homeLocal;
            transform.localRotation = Quaternion.identity;
        }
        Debug.Log($"METEOR CHARM let go at {transform.position}");
    }

    void LayAtStart(ILandCrew s, Transform eyes)
    {
        var ahead = Vector3.ProjectOnPlane(eyes.forward, Vector3.up).normalized;
        if (ahead.sqrMagnitude < 0.01f) ahead = Vector3.forward;
        var at = ClearOfHandles(s.Deck as Boat, eyes.position, ahead);
        if (!LayUnder(s, at))
        {
            transform.SetParent(s.Deck != null ? s.Deck.transform : null, true);
            transform.position = new Vector3(at.x, s.transform.position.y + Size / 2f, at.z);
        }
        homeParent = transform.parent;
        homeLocal = transform.localPosition;
        stone.enabled = true;
        Laid = true;
        Debug.Log($"METEOR CHARM laid at {transform.position}{(transform.parent != null ? " on " + transform.parent.name : "")}");
    }

    static Vector3 ClearOfHandles(Boat boat, Vector3 eyes, Vector3 ahead)
    {
        var best = eyes + ahead * LaidAhead;
        if (boat == null) return best;
        float clearest = -1f;
        for (int i = 0; i < 8; i++)
        {
            var at = eyes + Quaternion.Euler(0f, i * 45f, 0f) * ahead * LaidAhead;
            float clear = float.MaxValue;
            foreach (var h in boat.Handles)
                if (h != null) clear = Mathf.Min(clear, Vector3.ProjectOnPlane(h.transform.position - at, Vector3.up).magnitude);
            if (clear <= clearest) continue;
            clearest = clear;
            best = at;
        }
        return best;
    }

    bool LayUnder(ILandCrew s, Vector3 at)
    {
        RaycastHit best = default;
        bool found = false;
        foreach (var hit in Physics.RaycastAll(at + Vector3.up * 0.5f, Vector3.down, 4f, ~0, QueryTriggerInteraction.Ignore))
        {
            if (hit.transform.IsChildOf(s.transform) || (found && hit.distance >= best.distance)) continue;
            best = hit;
            found = true;
        }
        if (!found || best.point.y < Meteors.SeaAt(best.point.x, best.point.z) - 0.05f) return false;
        var holder = best.rigidbody != null ? best.rigidbody.transform : best.transform;
        transform.SetParent(holder, true);
        transform.SetPositionAndRotation(best.point + Vector3.up * Size * 0.4f, Quaternion.identity);
        return true;
    }
}
