using UnityEngine;

// The meteor charm (D41, D7: what a hand holds decides what it does, no new button): a small glowing stone, a copy taken off a charm shelf into a hand (CharmHands, X22), each player her own. It stays in that hand while the hand is held; opening the hand lays it under the hand on a deck or the ground, where it can be taken again and fades after a while, or over the water lets it sink, gone (CharmShelfPlan). Holding it, the place where the look meets the sea or the ground shows as a ring of the burst's size (MeteorAim; past the reach, where it falls short); closing the other, empty hand casts the meteor there (Meteors.Cast), one at a time: the next only once the last has landed and half a second more. It has no collider and no body, so nothing in the world's physics moves for it. Not saved.
[DefaultExecutionOrder(1000)]
public class MeteorCharm : MonoBehaviour, ICharm
{
    public const float RingSteps = 48, RestSeconds = 0.5f;

    public static int Made { get; private set; }
    public static MeteorCharm Last { get; private set; }

    public string Kind => "meteor";
    public int Hand { get; private set; } = -1;
    public bool Lies { get; private set; }
    public bool Sinking { get; private set; }
    public bool Aiming { get; private set; }
    public Vector3 AimAt { get; private set; }
    public Vector3 CastAt { get; private set; }
    public int Casts { get; private set; }

    LineRenderer ring;
    Transform stone;
    Vector3 stoneSize;
    float readyAt, laidAt, sankAt;
    Vector3 sinkFrom;

    public static MeteorCharm InHand(int hand)
    {
        var charm = new GameObject("Meteor charm").AddComponent<MeteorCharm>();
        charm.TakeInto(hand);
        return charm;
    }

    void Awake()
    {
        Made++;
        Last = this;
        stone = CharmHands.Stone(Kind, "Stone").transform;
        stone.SetParent(transform, false);
        stoneSize = stone.localScale;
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
        CharmHands.Lying.Remove(this);
        CharmHands.Release(Hand, this);
        if (Last == this) Last = null;
    }

    public void TakeInto(int hand)
    {
        Hand = hand;
        Lies = false;
        CharmHands.Lying.Remove(this);
        CharmHands.Hold(hand, this);
        stone.localScale = stoneSize;
        transform.SetParent(null, true);
        Debug.Log($"METEOR CHARM in the {(hand == 0 ? "left" : "right")} hand");
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("MeteorCharm.LateUpdate");
        if (Sinking)
        {
            float t = GameClock.Time - sankAt;
            transform.position = sinkFrom + Vector3.down * CharmShelfPlan.Sunk(t);
            if (t >= CharmShelfPlan.SinksFor) Destroy(gameObject);
            return;
        }
        if (Lies)
        {
            float shown = CharmShelfPlan.Shown(GameClock.Time - laidAt);
            stone.localScale = stoneSize * shown;
            if (shown <= 0f) Destroy(gameObject);
            return;
        }
        var s = LandCrew.Mine;
        var view = Camera.main;
        if (s == null || view == null || Hand < 0) return;
        var eyes = view.transform;
        if (!s.Down(Hand))
        {
            LetGo(s);
            return;
        }
        transform.SetPositionAndRotation(eyes.position + eyes.rotation * new Vector3(Hand == 0 ? -0.22f : 0.22f, -0.28f, 0.5f), eyes.rotation);
        Aim(eyes);
        int other = 1 - Hand;
        if (Aiming && s.Closed(other) && CharmHands.HandFree(s, other) && !CharmHands.LookingAtOne && Ready) Cast(eyes.position);
    }

    public bool Ready => GameClock.Time >= readyAt;

    void Aim(Transform eyes)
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
        Debug.Log($"METEOR CHARM cast at {CastAt}");
    }

    void LetGo(ILandCrew s)
    {
        CharmHands.Release(Hand, this);
        Hand = -1;
        Aiming = false;
        ring.enabled = false;
        if (LayUnder(s, transform.position))
        {
            Lies = true;
            laidAt = GameClock.Time;
            CharmHands.Lying.Add(this);
            Debug.Log($"METEOR CHARM let go at {transform.position}{(transform.parent != null ? " on " + transform.parent.name : "")}");
            return;
        }
        var at = transform.position;
        sinkFrom = new Vector3(at.x, Meteors.SeaAt(at.x, at.z), at.z);
        sankAt = GameClock.Time;
        Sinking = true;
        Debug.Log($"METEOR CHARM let go over the water at {at}: it sinks");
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
        transform.SetPositionAndRotation(best.point + Vector3.up * CharmShelfPlan.StoneSize * 0.4f, Quaternion.identity);
        return true;
    }
}
