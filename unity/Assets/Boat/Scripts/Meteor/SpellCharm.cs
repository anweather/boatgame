using UnityEngine;

// A spell's charm (D41, X23, X24, X25; D7: what a hand holds decides what it does, no new button): the meteor's, the big wave's, the lightning's or the iceberg's, a small glowing stone (orange, blue, pale yellow or white), a copy taken off a charm shelf into a hand (CharmHands, X22), each player her own. Taken, it stays in that hand's palm (ILandCrew.Palm: the body's own hand, so it moves as the hand does) until it is dropped or thrown (X28; the user, 2026-12-06: "pick up, stay in hands, use hands to cast"), and the hand's icon shows its spell's symbol low on the screen. Its hand's own button, once let up after the take, drops it at a tap (CharmCasting.TapSeconds): under the hand on a deck or the ground, where it can be taken again and fades after a while, or over the water it sinks with a ring on the water, gone (CharmShelfPlan); held longer and let go it is thrown along the look, farther the longer the hold, and lies or sinks where it comes down. A handle or loose thing that hand takes, or a jolt or a knock-down opening the hands, drops it too. Holding it, the place where the look meets the sea or the ground shows as a ring (MeteorAim; past the spell's reach, where it falls short): the meteor's the burst's size, where it will land; the wave's its focus, 24 m across, where it will stand up (grey over land, where no wave rises); the lightning's its striking distance, 60 m across, inside which the tallest thing takes the bolt; the iceberg's the berg's own waterline, 84 by 40 m, where it will rise, grey and refused where a boat or a swimmer is within 15 m of it or any of it is on land (Icebergs.Refusal). Closing the other, empty hand starts the gather (X28, CharmGlow: a glow and light of the charm's colour growing in that hand, the charm itself swelling, a swell, a chime at half and at full, the pad rumbling at each stage, the ring widening), shown to every peer; letting that hand go once the gather is full casts it there (Meteors.Cast, Meteors.CastWave, Lightnings.Cast, Icebergs.Cast), and before it is full cancels it. One at a time: the next meteor once the last has landed and half a second more, the next wave once the last has peaked, the next bolt once the last has struck, the next berg once the last has risen. It has no collider and no body, so nothing in the world's physics moves for it. Not saved.
[DefaultExecutionOrder(1000)]
public class SpellCharm : MonoBehaviour, ICharm
{
    public const float RingSteps = 48, RestSeconds = 0.5f, InPalm = CharmShelfPlan.StoneSize * 0.35f;

    public static int Made { get; private set; }
    public static int IconsDrawn { get; private set; }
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
    public int Cancels { get; private set; }
    public int Drops { get; private set; }
    public int Throws { get; private set; }
    public bool Flying { get; private set; }
    public Vector3 ThrownFrom { get; private set; }
    public Vector3 CameDown { get; private set; }
    public CharmGlow Glow { get; private set; }
    public float Gathered => gatherFrom >= 0f ? GameClock.Time - gatherFrom : -1f;
    public CharmCasting.Stage Stage => CharmCasting.StageOf(Gathered);

    LineRenderer ring;
    Transform stone;
    Vector3 stoneSize;
    float readyAt, laidAt, sankAt, gatherFrom = -1f, pressedAt = -1f, ringWidth = 0.25f;
    bool armed;
    CharmCasting.Stage felt;
    Vector3 sinkFrom, going;
    Transform thrower;
    Texture2D icon;
    readonly Vector3[] ringAt = new Vector3[(int)RingSteps];

    public const int IconSize = 48;
    static readonly System.Collections.Generic.Dictionary<string, System.Threading.Tasks.Task<Color[]>> iconsAhead = new();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void IconsAhead()
    {
        foreach (var kind in CharmShelfPlan.Kinds)
            if (!iconsAhead.ContainsKey(kind)) iconsAhead[kind] = System.Threading.Tasks.Task.Run(() => CharmCasting.Icon(kind, IconSize));
    }

    static Color[] IconOf(string kind) =>
        iconsAhead.TryGetValue(kind, out var early) && early.IsCompleted && !early.IsFaulted ? early.Result : CharmCasting.Icon(kind, IconSize);

    void MakeIcon()
    {
        if (icon != null) return;
        icon = new Texture2D(IconSize, IconSize, TextureFormat.RGBA32, false) { hideFlags = HideFlags.DontSave, wrapMode = TextureWrapMode.Clamp };
        icon.SetPixels(IconOf(Kind));
        icon.Apply(false, true);
    }

    public static SpellCharm InHand(int hand, string kind = "meteor")
    {
        var charm = new GameObject(kind == "wave" ? "Wave charm" : kind == "lightning" ? "Lightning charm" : kind == "iceberg" ? "Iceberg charm" : "Meteor charm").AddComponent<SpellCharm>();
        charm.Kind = kind;
        if (kind == "iceberg") Icebergs.Ready();
        if (kind == "lightning") Lightnings.Ready();
        charm.stone = CharmHands.Stone(kind, "Stone").transform;
        charm.stone.SetParent(charm.transform, false);
        charm.stoneSize = charm.stone.localScale;
        charm.ring.sharedMaterial = kind == "wave" ? MeteorLooks.WaveCharmMaterial : kind == "lightning" ? MeteorLooks.BoltCharmMaterial : kind == "iceberg" ? MeteorLooks.BergCharmMaterial : MeteorLooks.CharmMaterial;
        charm.ring.startColor = charm.ring.endColor = charm.Shown;
        charm.Glow = CharmGlow.On(charm.transform, kind);
        charm.MakeIcon();
        charm.TakeInto(hand);
        return charm;
    }

    Color Shown => MeteorLooks.CharmColour(Kind);

    public CharmKind KindSent => Wave ? CharmKind.Wave : Bolt ? CharmKind.Lightning : Berg ? CharmKind.Iceberg : CharmKind.Meteor;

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
        if (icon != null) Destroy(icon);
        CharmHands.Lying.Remove(this);
        CharmHands.Release(Hand, this);
        if (Last == this) Last = null;
    }

    public void TakeInto(int hand)
    {
        Hand = hand;
        Lies = false;
        armed = false;
        pressedAt = -1f;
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
        if (Flying)
        {
            Fly();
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
        if (s.Shock.HandsOpen || s.Holds(Hand) || (LooseThings.Instance != null && LooseThings.Instance.InHand(Hand) != null))
        {
            LetGo(s);
            return;
        }
        var palm = s.Palm(Hand, out var facing);
        transform.SetPositionAndRotation(palm + facing * InPalm, eyes.rotation);
        Aim(eyes);
        Gather(s, eyes);
        HoldingHand(s, eyes);
    }

    void HoldingHand(ILandCrew s, Transform eyes)
    {
        bool down = s.Down(Hand);
        if (!armed)
        {
            armed = !down;
            return;
        }
        if (pressedAt < 0f)
        {
            if (s.Closed(Hand)) pressedAt = GameClock.Time;
            return;
        }
        if (down) return;
        float held = GameClock.Time - pressedAt;
        pressedAt = -1f;
        if (CharmCasting.Throws(held)) Throw(s, eyes, held);
        else
        {
            Drops++;
            LetGo(s);
        }
    }

    void Gather(ILandCrew s, Transform eyes)
    {
        int other = 1 - Hand;
        if (gatherFrom < 0f)
        {
            if (Aiming && s.Closed(other) && CharmHands.HandFree(s, other) && !CharmHands.LookingAtOne && Ready && Castable) BeginGather(s);
            return;
        }
        var palm = s.Palm(other, out var facing);
        Glow.transform.position = palm + facing * InPalm;
        var stage = Stage;
        if (stage != felt)
        {
            felt = stage;
            CharmHands.Rumble(stage);
        }
        float share = CharmCasting.Share(Gathered);
        float beat = stage == CharmCasting.Stage.Full ? 1f + 0.3f * Mathf.Sin(GameClock.Time * Mathf.PI * 2f * CharmGlow.BeatsPerSecond) : 1f;
        ring.widthMultiplier = ringWidth * Mathf.Lerp(1.5f, 3f, share) * beat;
        stone.localScale = stoneSize * (1f + 0.5f * share);
        if (s.Down(other) && CharmHands.HandFree(s, other)) return;
        if (CharmCasting.Casts(Gathered) && Aiming && Castable) Cast(eyes.position);
        else EndGather(false);
    }

    bool Castable => !(Wave && OnLand) && !(Berg && Refused != null);

    void BeginGather(ILandCrew s)
    {
        var palm = s.Palm(1 - Hand, out var facing);
        Glow.transform.position = palm + facing * InPalm;
        gatherFrom = GameClock.Time;
        felt = CharmCasting.Stage.Begun;
        Glow.Begin();
        CharmHands.Rumble(felt);
        Send(Meteors.GatherBegun);
        Debug.Log($"{Says} gathers in the {(Hand == 0 ? "left" : "right")} hand");
    }

    void EndGather(bool cast)
    {
        if (gatherFrom < 0f) return;
        float was = Gathered;
        gatherFrom = -1f;
        felt = CharmCasting.Stage.None;
        stone.localScale = stoneSize;
        Glow.End(cast);
        Send(cast ? Meteors.GatherCast : Meteors.GatherCancelled);
        if (cast) return;
        Cancels++;
        Debug.Log($"{Says} gather let go after {was:0.00} s: cancelled");
    }

    void Send(int what)
    {
        if (!Shared.Together) return;
        int who = -1;
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c.IsOwner) who = c.Who;
        Shared.Send.Charm((int)KindSent, Glow.transform.position, AimAt, 0, what, (ulong)Mathf.Max(who, 0));
    }

    public bool Ready => GameClock.Time >= readyAt;

    void Aim(Transform eyes)
    {
        var from = eyes.position;
        var look = eyes.forward;
        double groundAlong = Meteors.GroundAlong(from, look);
        Aiming = MeteorAim.Point((from.x, from.y, from.z), (look.x, look.y, look.z), Meteors.SeaHeight, Meteors.SeasAlong, groundAlong, out var p, out _);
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
        ringWidth = Mathf.Max(0.25f, Vector3.Distance(from, AimAt) * 0.004f);
        ring.widthMultiplier = ringWidth;
        float radius = Wave ? (float)meteors.Play.Rules.RogueFocusRadius * 0.5f : Bolt ? (float)meteors.Play.Rules.LightningStrikingDistance : (float)MeteorStrike.BurstRadiusOf(meteors.Play.Spell, 1, meteors.Play.Rules);
        for (int i = 0; i < RingSteps; i++)
        {
            float a = i * Mathf.PI * 2f / RingSteps;
            ringAt[i] = new Vector3(AimAt.x + Mathf.Cos(a) * radius, 0f, AimAt.z + Mathf.Sin(a) * radius);
        }
        LayRing();
    }

    void AimBerg(Vector3 from, Vector3 aim)
    {
        var plan = Icebergs.Planned(from, aim);
        AimAt = new Vector3((float)plan.X, (float)Meteors.GroundYAt(plan.X, plan.Z), (float)plan.Z);
        Refused = Icebergs.Refusal(plan);
        ring.startColor = ring.endColor = Refused != null ? new Color(0.55f, 0.55f, 0.55f, 0.8f) : Shown;
        ringWidth = Mathf.Max(0.3f, Vector3.Distance(from, AimAt) * 0.004f);
        ring.widthMultiplier = ringWidth;
        int i = 0;
        foreach (var (x, z) in plan.Outline(plan.X, plan.Z, 0.0, (int)RingSteps)) ringAt[i++] = new Vector3((float)x, 0f, (float)z);
        LayRing();
    }

    void LayRing()
    {
        Meteors.GroundYsAt(ringAt, ringAt.Length);
        for (int i = 0; i < ringAt.Length; i++) ringAt[i].y += 0.15f;
        ring.SetPositions(ringAt);
    }

    void Cast(Vector3 from)
    {
        EndGather(true);
        CharmHands.Rumble(CharmCasting.Stage.Full);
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

    void Free()
    {
        EndGather(false);
        CharmHands.Release(Hand, this);
        Hand = -1;
        Aiming = false;
        ring.enabled = false;
        pressedAt = -1f;
    }

    void LetGo(ILandCrew s)
    {
        Free();
        if (LayUnder(s, transform.position))
        {
            Laid();
            Debug.Log($"{Says} let go at {transform.position}{(transform.parent != null ? " on " + transform.parent.name : "")}");
            return;
        }
        SinkAt(transform.position);
        Debug.Log($"{Says} let go over the water at {transform.position}: it sinks");
    }

    void Laid()
    {
        Lies = true;
        laidAt = GameClock.Time;
        CharmHands.Lying.Add(this);
    }

    void SinkAt(Vector3 at)
    {
        sinkFrom = new Vector3(at.x, Meteors.SeaAt(at.x, at.z), at.z);
        transform.position = sinkFrom;
        Wake.Splash(sinkFrom, CharmShelfPlan.StoneSize * 2f, 0.08f);
        sankAt = GameClock.Time;
        Sinking = true;
    }

    void Throw(ILandCrew s, Transform eyes, float held)
    {
        Free();
        Throws++;
        thrower = s.transform;
        ThrownFrom = transform.position;
        going = CharmCasting.ThrowVelocity(eyes.forward, held);
        Flying = true;
        laidAt = GameClock.Time;
        transform.rotation = Quaternion.identity;
        Debug.Log($"{Says} thrown at {going.magnitude:0.0} m/s after a {held:0.00} s hold");
    }

    void Fly()
    {
        var from = transform.position;
        var (to, next) = CharmCasting.Fly(from, going, GameClock.Step);
        going = next;
        var step = to - from;
        RaycastHit best = default;
        bool found = false;
        if (step.sqrMagnitude > 1e-8f)
            foreach (var hit in Physics.RaycastAll(from, step.normalized, step.magnitude, ~0, QueryTriggerInteraction.Ignore))
            {
                if ((thrower != null && hit.transform.IsChildOf(thrower)) || (found && hit.distance >= best.distance)) continue;
                best = hit;
                found = true;
            }
        float sea = Meteors.SeaAt(to.x, to.z);
        if (found && best.point.y >= Meteors.SeaAt(best.point.x, best.point.z) - 0.05f)
        {
            Flying = false;
            var holder = best.rigidbody != null ? best.rigidbody.transform : best.transform;
            transform.SetParent(holder, true);
            transform.SetPositionAndRotation(best.point + best.normal * CharmShelfPlan.StoneSize * 0.4f, Quaternion.identity);
            CameDown = transform.position;
            Laid();
            Debug.Log($"{Says} came down {Across(ThrownFrom, CameDown):0.0} m off on {holder.name}");
            return;
        }
        if (to.y <= sea || GameClock.Time - laidAt > CharmCasting.FliesAtMost)
        {
            Flying = false;
            CameDown = new Vector3(to.x, sea, to.z);
            SinkAt(CameDown);
            Debug.Log($"{Says} came down {Across(ThrownFrom, CameDown):0.0} m off in the water: it sinks");
            return;
        }
        transform.position = to;
    }

    static float Across(Vector3 a, Vector3 b) => new Vector2(b.x - a.x, b.z - a.z).magnitude;

    void OnGUI()
    {
        using var cost = Cost.Of("SpellCharm.OnGUI");
        if (Hand < 0 || Event.current.type != EventType.Repaint) return;
        MakeIcon();
        float size = Mathf.Round(Screen.height * 0.06f);
        float share = gatherFrom >= 0f ? CharmCasting.Share(Gathered) : 0f;
        bool full = Stage == CharmCasting.Stage.Full;
        var at = new Vector2(Screen.width * (Hand == 0 ? 0.4f : 0.6f), Screen.height * 0.88f);
        var c = Shown;
        float back = size * (1.2f + 0.5f * share) * (full ? 1f + 0.08f * Mathf.Sin(GameClock.Time * Mathf.PI * 2f * CharmGlow.BeatsPerSecond) : 1f);
        GUI.color = new Color(c.r, c.g, c.b, 0.25f + 0.55f * share);
        GUI.DrawTexture(new Rect(at.x - back * 0.5f, at.y - back * 0.5f, back, back), CharmHands.Disc);
        GUI.color = new Color(1f, 1f, 1f, gatherFrom >= 0f ? 1f : 0.8f);
        GUI.DrawTexture(new Rect(at.x - size * 0.5f, at.y - size * 0.5f, size, size), icon);
        GUI.color = Color.white;
        IconsDrawn++;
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
