using UnityEngine;

// A spell's charm (D41, X23, X24, X25; D7: what a hand holds decides what it does, no new button): the meteor's, the big wave's, the lightning's or the iceberg's, a small glowing stone (orange, blue, pale yellow or white), a copy taken off a charm shelf into a hand (CharmHands, X22), each player her own. It stays in that hand while the hand is held, seated in its palm under the fingers (ILandCrew.Palm: the body's own hand, so it moves as the hand does); opening the hand lays it under the hand on a deck or the ground, where it can be taken again and fades after a while, or over the water lets it sink, gone (CharmShelfPlan). Holding it, the place where the look meets the sea or the ground shows as a ring (MeteorAim; past the spell's reach, where it falls short): the meteor's the burst's size, where it will land; the wave's its focus, 24 m across, where it will stand up (grey over land, where no wave rises); the lightning's its striking distance, 60 m across, inside which the tallest thing takes the bolt; the iceberg's the berg's own waterline, 84 by 40 m, where it will rise, grey and refused where a boat or a swimmer is within 15 m of it or any of it is on land (Icebergs.Refusal). Closing the other, empty hand casts it there (Meteors.Cast, Meteors.CastWave, Lightnings.Cast, Icebergs.Cast), one at a time: the next meteor once the last has landed and half a second more, the next wave once the last has peaked, the next bolt once the last has struck, the next berg once the last has risen. It has no collider and no body, so nothing in the world's physics moves for it. Not saved.
[DefaultExecutionOrder(1000)]
public class SpellCharm : MonoBehaviour, ICharm
{
    public const float RingSteps = 48, RestSeconds = 0.5f, InPalm = CharmShelfPlan.StoneSize * 0.35f;

    public static int Made { get; private set; }
    public static SpellCharm Last { get; private set; }

    public string Kind { get; private set; } = "meteor";
    public bool Wave => Kind == "wave";
    public bool Bolt => Kind == "lightning";
    public bool Berg => Kind == "iceberg";
    public string Refused { get; private set; }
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

    public static SpellCharm InHand(int hand, string kind = "meteor")
    {
        var charm = new GameObject(kind == "wave" ? "Wave charm" : kind == "lightning" ? "Lightning charm" : kind == "iceberg" ? "Iceberg charm" : "Meteor charm").AddComponent<SpellCharm>();
        charm.Kind = kind;
        if (kind == "iceberg") Icebergs.Ready();
        charm.stone = CharmHands.Stone(kind, "Stone").transform;
        charm.stone.SetParent(charm.transform, false);
        charm.stoneSize = charm.stone.localScale;
        charm.ring.sharedMaterial = kind == "wave" ? MeteorLooks.WaveCharmMaterial : kind == "lightning" ? MeteorLooks.BoltCharmMaterial : kind == "iceberg" ? MeteorLooks.BergCharmMaterial : MeteorLooks.CharmMaterial;
        charm.ring.startColor = charm.ring.endColor = charm.Shown;
        charm.TakeInto(hand);
        return charm;
    }

    Color Shown => Wave ? new Color(0.25f, 0.6f, 1f, 0.9f) : Bolt ? new Color(1f, 0.95f, 0.55f, 0.9f) : Berg ? new Color(0.9f, 0.97f, 1f, 0.95f) : new Color(1f, 0.45f, 0.12f, 0.9f);

    string Says => Wave ? "WAVE CHARM" : Bolt ? "LIGHTNING CHARM" : Berg ? "ICEBERG CHARM" : "METEOR CHARM";

    public bool OnLand { get; private set; }

    void Awake()
    {
        Made++;
        Last = this;
        var drawn = new GameObject("Aim ring");
        drawn.transform.SetParent(transform, false);
        ring = drawn.AddComponent<LineRenderer>();
        ring.loop = true;
        ring.useWorldSpace = true;
        ring.positionCount = (int)RingSteps;
        ring.widthMultiplier = 0.25f;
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
        Debug.Log($"{Says} in the {(hand == 0 ? "left" : "right")} hand");
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("SpellCharm.LateUpdate");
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
        var palm = s.Palm(Hand, out var facing);
        transform.SetPositionAndRotation(palm + facing * InPalm, eyes.rotation);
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
        if (Berg)
        {
            AimBerg(from, new Vector3((float)p.x, 0f, (float)p.z));
            return;
        }
        var cast = new MeteorCast(from.x, from.z, p.x, p.z, 0);
        var (x, z, _) = Wave ? RogueWave.Focus(cast, meteors.Play.Rules) : Bolt ? LightningStrike.Aim(cast, meteors.Play.Rules) : MeteorStrike.Landing(cast, meteors.Play.Rules);
        AimAt = new Vector3((float)x, (float)Meteors.GroundYAt(x, z), (float)z);
        OnLand = Wave && !Meteors.RogueAllowedAt(x, z);
        ring.startColor = ring.endColor = OnLand ? new Color(0.55f, 0.55f, 0.55f, 0.8f) : Shown;
        ring.widthMultiplier = Mathf.Max(0.25f, Vector3.Distance(from, AimAt) * 0.004f);
        float radius = Wave ? (float)meteors.Play.Rules.RogueFocusRadius * 0.5f : Bolt ? (float)meteors.Play.Rules.LightningStrikingDistance : (float)MeteorStrike.BurstRadiusOf(meteors.Play.Spell, 1, meteors.Play.Rules);
        for (int i = 0; i < RingSteps; i++)
        {
            float a = i * Mathf.PI * 2f / RingSteps;
            float px = AimAt.x + Mathf.Cos(a) * radius, pz = AimAt.z + Mathf.Sin(a) * radius;
            ring.SetPosition(i, new Vector3(px, (float)Meteors.GroundYAt(px, pz) + 0.15f, pz));
        }
    }

    void AimBerg(Vector3 from, Vector3 aim)
    {
        var plan = Icebergs.Planned(from, aim);
        AimAt = new Vector3((float)plan.X, (float)Meteors.GroundYAt(plan.X, plan.Z), (float)plan.Z);
        Refused = Icebergs.Refusal(plan);
        ring.startColor = ring.endColor = Refused != null ? new Color(0.55f, 0.55f, 0.55f, 0.8f) : Shown;
        ring.widthMultiplier = Mathf.Max(0.3f, Vector3.Distance(from, AimAt) * 0.004f);
        int i = 0;
        foreach (var (x, z) in plan.Outline(plan.X, plan.Z, 0.0, (int)RingSteps)) ring.SetPosition(i++, new Vector3((float)x, (float)Meteors.GroundYAt(x, z) + 0.15f, (float)z));
    }

    void Cast(Vector3 from)
    {
        var meteors = Meteors.Here;
        CastAt = AimAt;
        if (Wave)
        {
            if (OnLand) return;
            meteors.CastWave(from, CastAt);
            readyAt = GameClock.Time + (float)meteors.Play.Rules.RogueStartRadius / (float)(System.Math.Sqrt(WaveGroup.Gravity * meteors.Play.Rules.RogueLength / (2.0 * System.Math.PI)) / 2.0) + RestSeconds;
        }
        else if (Berg)
        {
            if (Refused != null) return;
            Icebergs.Here.Cast(from, CastAt);
            readyAt = GameClock.Time + (float)meteors.Play.Rules.IcebergRiseSeconds + RestSeconds;
        }
        else if (Bolt)
        {
            var bolts = Lightnings.Here;
            bolts.Cast(from, CastAt);
            readyAt = GameClock.Time + bolts.GatherSeconds + RestSeconds;
        }
        else
        {
            meteors.Cast(from, CastAt);
            readyAt = GameClock.Time + meteors.Play.Spell.FallTicks / (float)meteors.Play.Spell.TicksPerSecond + RestSeconds;
        }
        Casts++;
        Debug.Log($"{Says} cast at {CastAt}");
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
            Debug.Log($"{Says} let go at {transform.position}{(transform.parent != null ? " on " + transform.parent.name : "")}");
            return;
        }
        var at = transform.position;
        sinkFrom = new Vector3(at.x, Meteors.SeaAt(at.x, at.z), at.z);
        sankAt = GameClock.Time;
        Sinking = true;
        Debug.Log($"{Says} let go over the water at {at}: it sinks");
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
