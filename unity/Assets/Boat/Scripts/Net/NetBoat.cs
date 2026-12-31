using Unity.Netcode;
using UnityEngine;

// A boat, shared (D1, D19 amended): the master of the domain she is in runs her (her hull in the water, her sail, her oars, her strikes on the ground and ice raised round that master's player; NetDomains hands her over), and every other machine has a copy that is only moved (a NetworkTransform, her runner's) and shown: the sail's trim and how much of it is set, the boom, how hard the wind pulls each sail (her sheets chafe by it on the host, #1579), the rudder, the oars, the water in her. What a crew member on another machine does to her goes to her runner: their steering, rowing and bailing with their own sailor (NetSailor), and the sheet and the halyard from here while they have them in hand. A crewless boat in no domain sleeps where she lies, the host's, run by no one.
[RequireComponent(typeof(Boat))]
public class NetBoat : NetworkBehaviour, ISharedBoat
{
    readonly NetworkVariable<Vector4> rig = new(default, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
    readonly NetworkVariable<Vector4> hull = new(default, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
    readonly NetworkVariable<bool> mastBroken = new(default, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
    readonly NetworkVariable<byte> splitMasts = new(default, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
    byte splitShown;
    readonly NetworkVariable<byte> mastStrain = new(default, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
    readonly NetworkVariable<int> cloth = new(default, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
    readonly NetworkVariable<bool> stowed = new(default, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
    readonly NetworkVariable<bool> spare = new(true, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
    readonly NetworkVariable<bool> pegged = new(default, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
    readonly NetworkVariable<byte> railPeg = new(default, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
    readonly NetworkVariable<bool> battened = new(default, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
    readonly NetworkVariable<int> orders = new(-1, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
    Unity.Collections.FixedString512Bytes storyShown;
    readonly ToldOnce storyTold = new();
    readonly NetworkVariable<Unity.Collections.FixedString512Bytes> story = new(default, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
    readonly NetworkVariable<Vector4> anchor = new(default, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
    readonly NetworkVariable<Vector4> cone = new(default, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
    readonly NetworkVariable<Vector3> rig2 = new(default, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner), rig3 = new(default, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
    readonly NetworkVariable<ulong> lashedTo = new(default, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
    readonly NetworkVariable<int> lashedBeams = new(default, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
    readonly NetworkVariable<ulong> ropedTo = new(default, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
    readonly NetworkVariable<Vector3> ropedAt = new(default, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
    readonly NetworkVariable<Vector2> moor = new(new Vector2(-1f, 0f), NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
    readonly NetworkVariable<Vector3> moorAt = new(default, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
    readonly NetworkVariable<Vector4> harpoon = new(default, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
    readonly NetworkVariable<Vector2> harpoonAim = new(default, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
    readonly NetworkVariable<NetKeepings> keepings = new(default, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
    readonly NetworkVariable<Vector3> haul = new(default, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
    readonly HaulsTold hauls = new();
    float motionKeptAt = -100f;
    public const float MotionKeptEvery = 0.5f;

    Boat boat;
    public static BoatKeepings.Pieces ForgetOnTakeOver;

    readonly BoatKnocks knocks = new();
    readonly float[] sentSheet = { float.NaN, float.NaN, float.NaN }, sentSet = { float.NaN, float.NaN, float.NaN };

    public Boat Boat => boat != null ? boat : boat = GetComponent<Boat>();

    public ulong Id => NetworkObjectId;

    public bool Asleep { get; private set; }

    readonly HandoverEase ease = new();
    Vector3 shownAt, rawAt;
    Quaternion shownTurn = Quaternion.identity;
    RigidbodyInterpolation? smoothedAgain;

    void Awake()
    {
        if (TryGetComponent(out Unity.Netcode.Components.NetworkTransform moved)) moved.AuthorityMode = Unity.Netcode.Components.NetworkTransform.AuthorityModes.Owner;
        if (TryGetComponent(out NetworkObject shared)) shared.DontDestroyWithOwner = true;
        if (TryGetComponent(out Unity.Netcode.Components.NetworkRigidbody held)) held.AutoUpdateKinematicState = false;
    }

    void HoldStillWhenRunElsewhere()
    {
        var b = Boat;
        if (b.Body == null || b.Stowed) return;
        if (b.LashedTo != null)
        {
            if (!b.Lashing.OnRootsBody) b.Body.isKinematic = true;
            return;
        }
        b.Body.isKinematic = b.remote || b.Afloat.Resting;
    }

    public override void OnNetworkSpawn()
    {
        HeardAll();
        storyTold.Joined();
        splitShown = SplitMasts.Of(Boat.Step?.Sails);
        Boat.remote = !IsOwner || Asleep;
        HoldStillWhenRunElsewhere();
    }

    protected override void OnOwnershipChanged(ulong previous, ulong current)
    {
        base.OnOwnershipChanged(previous, current);
        HeardAll();
        bool here = IsOwner && !Asleep;
        if (Boat.remote == !here) return;
        Boat.remote = !here;
        if (here && Boat.Body != null && !Boat.Stowed && Boat.LashedTo == null) TakeOver();
        if (here) ease.Stop();
        else if (Boat.Body != null && !Boat.Stowed && Boat.LashedTo == null) GiveUp();
        if (!here) Boat.OnSand.GivenAway();
        HoldStillWhenRunElsewhere();
        if (here && keepings.Value.written)
        {
            Boat.Keep(keepings.Value.kept.Without(ForgetOnTakeOver));
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "NET BOAT the {0} kept at the handover: holed {1:0.00}, peg {2:0} deg, going {3:0.0} m/s", Boat.design.name, keepings.Value.kept.holed, keepings.Value.kept.pegHeading, keepings.Value.kept.going.magnitude));
        }
        Debug.Log($"NET BOAT the {Boat.design.name} at ({transform.position.x:0}, {transform.position.z:0}) is run {(here ? "here now" : "by player " + current + " now")} (was player {previous}'s)");
    }

    Vector3 seenAt, seenGoing;
    float seenWhen = float.NaN;

    void Watch()
    {
        var at = transform.position;
        if (!float.IsNaN(seenWhen) && GameClock.Time > seenWhen + 1e-3f)
        {
            var going = (at - seenAt) / (GameClock.Time - seenWhen);
            seenGoing = going.sqrMagnitude < 400f ? Vector3.Lerp(seenGoing, going, 0.2f) : Vector3.zero;
        }
        seenAt = at;
        seenWhen = GameClock.Time;
    }

    void Kept(Boat b)
    {
        if (b.remote) return;
        var now = knocks.Into(b.Keepings);
        var was = keepings.Value;
        bool moment = !was.written || !now.SameButMotion(was.kept);
        if (!moment && (GameClock.Time - motionKeptAt < MotionKeptEvery || now.Equals(was.kept))) return;
        motionKeptAt = GameClock.Time;
        keepings.Value = new NetKeepings { kept = now, written = true };
    }

    void GiveUp()
    {
        ease.Begin(shownAt, Boat.Body.isKinematic ? seenGoing : Boat.Body.linearVelocity);
        rawAt = shownAt;
    }

    void FixedUpdate()
    {
        using var cost = Cost.Of("NetBoat.FixedUpdate");
        if (smoothedAgain == null || Boat.Body == null) return;
        Boat.Body.interpolation = smoothedAgain.Value;
        smoothedAgain = null;
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("NetBoat.LateUpdate");
        var now = transform.position;
        shownTurn = transform.rotation;
        if (!IsSpawned || !Boat.remote || !ease.Easing)
        {
            shownAt = now;
            return;
        }
        if (now != shownAt) rawAt = now;
        shownAt = ease.Step(rawAt, GameClock.Step);
        transform.position = shownAt;
    }

    void TakeOver()
    {
        var body = Boat.Body;
        bool seen = (shownAt - transform.position).magnitude < HandoverEase.Teleport;
        var going = keepings.Value.written ? keepings.Value.kept.going : seenGoing;
        var at = seen ? shownAt + going * GameClock.Step : transform.position;
        var turned = seen ? shownTurn : transform.rotation;
        if (body.interpolation != RigidbodyInterpolation.None)
        {
            smoothedAgain = body.interpolation;
            body.interpolation = RigidbodyInterpolation.None;
        }
        body.position = at;
        body.rotation = turned;
        transform.SetPositionAndRotation(at, turned);
        body.isKinematic = false;
        body.linearVelocity = going;
        body.angularVelocity = Vector3.zero;
    }

    public void Sleep(bool asleep)
    {
        if (Asleep == asleep) return;
        Asleep = asleep;
        Boat.remote = !IsOwner || asleep;
        if (Boat.Body != null && !Boat.Stowed && Boat.LashedTo == null)
        {
            if (asleep) Boat.Body.linearVelocity = Boat.Body.angularVelocity = Vector3.zero;
            Boat.Body.isKinematic = Boat.remote;
        }
        if (!asleep && IsOwner && keepings.Value.written) Boat.Keep(keepings.Value.kept.Without(ForgetOnTakeOver));
        Debug.Log($"NET BOAT the {Boat.design.name} at ({transform.position.x:0}, {transform.position.z:0}) {(asleep ? "sleeps where she lies: no player within reach" : "wakes: a player came within reach")}");
    }

    public override void OnNetworkDespawn()
    {
        if (boat != null) boat.remote = false;
    }

    void Update()
    {
        using var cost = Cost.Of("NetBoat.Update");
        if (!IsSpawned)
        {
            if (Boat.Body != null && Boat.Body.isKinematic && !Boat.Stowed && !Boat.Afloat.Resting) Boat.Body.isKinematic = false;
            return;
        }
        if (Boat.Sail == null) return;
        var b = Boat;
        if (b.LashedTo != null && b.Lashing.OnRootsBody == b.LashedTo.remote)
        {
            if (b.LashedTo.remote) b.Lashing.ShowOnly();
            else b.Lashing.RunLashed();
            Debug.Log($"NET LASH the {b.design.name} lashed to the {b.LashedTo.design.name} {(b.Lashing.OnRootsBody ? "rides on the craft's body here now" : "is shown on her own body, the craft run elsewhere")}");
        }
        if (IsOwner)
        {
            Kept(b);
            knocks.Ran(b.Afloat.StruckAt, b.Afloat.StruckBy, b.Afloat.Slam, GameClock.Time);
            Haul(b);
            var r = new Vector4(b.Sail.sheet, b.Sail.set, b.Sail.Boom, b.Rudder.angle);
            if ((r - rig.Value).sqrMagnitude > 1e-4f) rig.Value = r;
            for (int k = 1; k < Mathf.Min(3, b.MastCount); k++)
            {
                var own = b.SailOf(k);
                var o = new Vector3(own.sheet, own.set, own.Boom);
                var v = k == 1 ? rig2 : rig3;
                if ((o - v.Value).sqrMagnitude > 1e-4f) v.Value = o;
            }
            var h = new Vector4(b.Oars.port, b.Oars.starboard, b.Bilge.Water, b.Motor.throttle);
            if ((h - hull.Value).sqrMagnitude > 1e-5f) hull.Value = h;
            if (mastBroken.Value != b.Rig.MastBroken) mastBroken.Value = b.Rig.MastBroken;
            if (splitMasts.Value != SplitMasts.Of(b.Step?.Sails)) splitMasts.Value = SplitMasts.Of(b.Step?.Sails);
            if (mastStrain.Value != StrainSign.Sent(b.Rig.MastStrain)) mastStrain.Value = StrainSign.Sent(b.Rig.MastStrain);
            if (cloth.Value != (int)b.Rig.Cloth) cloth.Value = (int)b.Rig.Cloth;
            if (stowed.Value != b.Stowed) stowed.Value = b.Stowed;
            if (spare.Value != b.Gear.HasSpare) spare.Value = b.Gear.HasSpare;
            if (pegged.Value != b.Helm.Pegged) pegged.Value = b.Helm.Pegged;
            if (railPeg.Value != b.Gear.RailPeg.Told) railPeg.Value = b.Gear.RailPeg.Told;
            if (battened.Value != b.Bilge.Battened) battened.Value = b.Bilge.Battened;
            if (orders.Value != b.Helm.SailOrdered) orders.Value = b.Helm.SailOrdered;
            if (b.Sharing.StoryToSend(out string hers)) story.Value = hers;
            var a = new Vector4(b.Anchor.Stone.x, b.Anchor.Stone.y, b.Anchor.Stone.z, b.Anchor.OnBed ? b.Anchor.Out : -b.Anchor.Out);
            if (b.Anchor.Out <= 0f) a = Vector4.zero;
            if ((a - anchor.Value).sqrMagnitude > 1e-4f) anchor.Value = a;
            var c = b.Gear.ConeOnLine && b.SeaAnchor.Out > 0f ? new Vector4(b.SeaAnchor.Cone.x, b.SeaAnchor.Cone.y, b.SeaAnchor.Cone.z, b.SeaAnchor.Taut ? b.SeaAnchor.Out : -b.SeaAnchor.Out) : Vector4.zero;
            if ((c - cone.Value).sqrMagnitude > 1e-4f) cone.Value = c;
            var m = new Vector2(OwnRafts.PostNumber(b.Afloat.TiedTo), b.Afloat.TieLength);
            if ((m - moor.Value).sqrMagnitude > 1e-4f) moor.Value = m;
            var top = b.Afloat.TiedTo != null ? b.Afloat.TiedTo.Top : Vector3.zero;
            if ((top - moorAt.Value).sqrMagnitude > 1e-4f) moorAt.Value = top;
            ulong to = b.LashedTo != null && b.LashedTo.Sharing.Shared is { IsSpawned: true } root ? root.Id + 1 : 0;
            int beams = b.LashedTo != null ? b.LashedTo.Lashing.BeamsTo(b) : 0;
            if (lashedTo.Value != to) lashedTo.Value = to;
            if (lashedBeams.Value != beams) lashedBeams.Value = beams;
            var rope = BoatRope.Of(b);
            ulong roped = rope != null && rope.To != null && rope.To.Sharing.Shared is { IsSpawned: true } keeper ? keeper.Id + 1 : 0;
            if (ropedTo.Value != roped) ropedTo.Value = roped;
            if (roped != 0 && (ropedAt.Value - rope.Place).sqrMagnitude > 1e-6f) ropedAt.Value = rope.Place;
            if (b.Harpoon.Fitted)
            {
                var hp = b.Harpoon.Shared;
                if ((hp - harpoon.Value).sqrMagnitude > 1e-4f) harpoon.Value = hp;
                var aim = new Vector2(b.Harpoon.Yaw, b.Harpoon.Pitch);
                if ((aim - harpoonAim.Value).sqrMagnitude > 0.01f) harpoonAim.Value = aim;
            }
            return;
        }
        Hear();
        Watch();
        var mine = Sailor.Mine;
        for (int m = 0; m < Mathf.Min(3, b.MastCount); m++)
        {
            bool trimming = false;
            if (mine != null && mine.boat == b)
                foreach (var held in mine.Holding)
                    trimming |= held != null && held.side == m && (held.grip == Grip.Sheet || held.grip == Grip.Halyard);
            var own = b.SailOf(m);
            var shown = m == 0 ? new Vector3(rig.Value.x, rig.Value.y, rig.Value.z) : m == 1 ? rig2.Value : rig3.Value;
            if (trimming)
            {
                if (own.sheet != sentSheet[m] || own.set != sentSet[m])
                {
                    sentSheet[m] = own.sheet;
                    sentSet[m] = own.set;
                    TrimRpc(m, own.sheet, own.set);
                }
            }
            else
            {
                own.sheet = shown.x;
                own.set = shown.y;
            }
            own.Show(shown.z);
            own.HeardHaul = m == 0 ? haul.Value.x : m == 1 ? haul.Value.y : haul.Value.z;
        }
        b.Rudder.angle = rig.Value.w;
        b.Oars.port = hull.Value.x;
        b.Oars.starboard = hull.Value.y;
        b.Bilge.Show(hull.Value.z);
        b.Motor.throttle = hull.Value.w;
        if (stowed.Value != b.Stowed) b.Stow(stowed.Value);
        if (spare.Value != b.Gear.HasSpare) b.Gear.Spare(spare.Value);
        b.Sharing.ShowPeg(pegged.Value);
        b.Sharing.ShowRailPeg(railPeg.Value);
        b.Sharing.ShowBatten(battened.Value);
        b.Sharing.ShowOrder(orders.Value);
        if (story.Value.Length > 0 && storyTold.New(!story.Value.Equals(storyShown))) b.Sharing.ShowStory((storyShown = story.Value).ToString());
        if (b.Harpoon.Fitted) b.Harpoon.ShowShared(harpoon.Value, harpoonAim.Value);
        b.Anchor.Show(anchor.Value, Mathf.Abs(anchor.Value.w), anchor.Value.w > 0f);
        b.Sharing.ShowCone(cone.Value, Mathf.Abs(cone.Value.w), cone.Value.w > 0f);
        if (mastBroken.Value != b.Rig.MastBroken) b.Sharing.ShowMast(mastBroken.Value);
        if (splitMasts.Value != splitShown)
        {
            SplitMasts.Show(b.Step?.Sails, splitShown, splitMasts.Value);
            splitShown = splitMasts.Value;
        }
        b.Rig.ShowStrain(StrainSign.Heard(mastStrain.Value));
        if (cloth.Value != (int)b.Rig.Cloth) b.Rig.Fit((SailCloth)cloth.Value);
        b.Afloat.ShowTie(OwnRafts.PostNumbered(Mathf.RoundToInt(moor.Value.x), moorAt.Value), moor.Value.y);
        var lashedRoot = BoatOf(lashedTo.Value);
        if (b.LashedTo != lashedRoot || lashedRoot != null && lashedRoot.Lashing.BeamsTo(b) != lashedBeams.Value) b.Sharing.ShowLashed(lashedRoot, lashedBeams.Value);
        var ropedKeeper = BoatOf(ropedTo.Value);
        if (BoatRope.RopedTo(b) != ropedKeeper) BoatRope.Show(b, ropedKeeper, ropedAt.Value);
    }

    Boat BoatOf(ulong idPlusOne) =>
        idPlusOne > 0 && NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(idPlusOne - 1, out var o) && o.TryGetComponent(out Boat found) ? found : null;

    public void AskLash(ulong other, ulong spareOn) => LashRpc(other, spareOn);

    [Rpc(SendTo.Owner)]
    void LashRpc(ulong other, ulong spareOn, RpcParams from = default)
    {
        var mate = BoatOf(other + 1);
        var spare = BoatOf(spareOn + 1);
        if (mate == null || spare == null || !spare.Gear.HasSpare)
        {
            Debug.Log($"NET LASH refused: player {from.Receive.SenderClientId} asked to lash the {Boat.design.name} (the other boat {(mate != null ? mate.design.name : "not found")}, a spare {(spare != null && spare.Gear.HasSpare)})");
            return;
        }
        var (done, said) = BoatLashing.Lash(Boat, mate);
        if (done) SpareGone(spare);
        Debug.Log($"NET LASH player {from.Receive.SenderClientId} {(done ? "lashed" : "could not lash")} the {Boat.design.name} and the {mate.design.name}: {said}");
    }

    public void AskMoor(int post, float length, Vector3 top) => MoorRpc(post, length, top);

    [Rpc(SendTo.Owner)]
    void MoorRpc(int post, float length, Vector3 top)
    {
        var tied = OwnRafts.PostNumbered(post, top);
        Boat.Afloat.ShowTie(tied, length);
        Debug.Log(post >= 0 ? $"NET MOOR made fast to post {post} on {length:0.0} m, {(tied == null ? "NOT FOUND here" : tied.standIn ? "kept by its place" : "laid here")}" : "NET MOOR cast off");
    }

    public void Jump(Vector3 to, Quaternion turned)
    {
        if (!IsSpawned) return;
        ease.Stop();
        if (IsOwner)
        {
            if (TryGetComponent(out Unity.Netcode.Components.NetworkTransform moved)) moved.Teleport(to, turned, transform.localScale);
        }
        else JumpRpc(to, turned);
    }

    [Rpc(SendTo.Owner)]
    void JumpRpc(Vector3 to, Quaternion turned)
    {
        ease.Stop();
        var body = Boat.Body;
        if (body != null)
        {
            body.position = to;
            body.rotation = turned;
            body.linearVelocity = body.angularVelocity = Vector3.zero;
        }
        transform.SetPositionAndRotation(to, turned);
        if (TryGetComponent(out Unity.Netcode.Components.NetworkTransform moved)) moved.Teleport(to, turned, transform.localScale);
        Debug.Log($"NET BOAT the {Boat.design.name} jumped to ({to.x:0}, {to.z:0}) as another machine asked");
    }

    public void AskHarpoon(HarpoonAsk ask, Vector2 aim, float seconds) => HarpoonRpc(ask, aim, seconds);

    [Rpc(SendTo.Owner)]
    void HarpoonRpc(HarpoonAsk ask, Vector2 aim, float seconds)
    {
        if (Boat.Harpoon.Fitted) Boat.Harpoon.Asked(ask, aim, seconds);
    }

    public void AskPeg(bool on) => PegRpc(on);

    public void AskRailPeg(int cut) => RailPegRpc(cut);

    public void AskBatten(bool on) => BattenRpc(on);

    public void AskStep(ulong spareOn) => StepRpc(spareOn);

    [Rpc(SendTo.Owner)]
    void StepRpc(ulong spareOn, RpcParams from = default)
    {
        var spare = NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(spareOn, out var o) && o.TryGetComponent(out Boat b) ? b : null;
        if (!Boat.Rig.NeedsAMast || spare == null || !spare.Gear.HasSpare)
        {
            Debug.Log($"NET STEP refused: player {from.Receive.SenderClientId} asked to step a spar on the {Boat.design.name} (mast broken {Boat.Rig.NeedsAMast}, a spare {(spare != null && spare.Gear.HasSpare)})");
            return;
        }
        Boat.Rig.StepMast();
        SpareGone(spare);
        Debug.Log($"NET STEP player {from.Receive.SenderClientId} stepped the {spare.design.name}'s spare spar on the {Boat.design.name}");
    }

    static void SpareGone(Boat spare)
    {
        if (!spare.remote) spare.Gear.Spare(false);
        else if (spare.TryGetComponent(out NetBoat other) && other.IsSpawned) other.SpareGoneRpc();
    }

    [Rpc(SendTo.Owner)]
    void SpareGoneRpc() => Boat.Gear.Spare(false);

    public void AskStory(int deed) => StoryRpc(deed);

    [Rpc(SendTo.Owner)]
    void StoryRpc(int deed) => Boat.Sharing.Deed((StoryDeed)deed);

    public void AskBreakMast() => BreakMastRpc();

    [Rpc(SendTo.Owner)]
    void BreakMastRpc()
    {
        if (!Boat.Rig.MastBroken) Boat.Rig.BreakMast();
    }

    void Hear()
    {
        var k = keepings.Value.kept;
        var (struck, slammed) = knocks.Heard(k);
        if (struck) Boat.Afloat.HeardStruck(k.struckBy);
        if (slammed) Boat.Afloat.HeardSlam(k.slam);
        Boat.OnSand.Hear(k);
    }

    void HeardAll() => knocks.Begin(keepings.Value.kept, Boat.Afloat.StruckAt, GameClock.Time);

    void Haul(Boat b)
    {
        var now = new Vector3(b.SailOf(0).Force.magnitude, b.MastCount > 1 ? b.SailOf(1).Force.magnitude : 0f, b.MastCount > 2 ? b.SailOf(2).Force.magnitude : 0f);
        if (hauls.Due(haul.Value, now, GameClock.Time)) haul.Value = now;
    }

    public void TellIcebergStruck(Vector3 at, float closing) => IcebergStruckRpc(at, closing);

    [Rpc(SendTo.Server)]
    void IcebergStruckRpc(Vector3 at, float closing) => Icebergs.HeardStruck(Boat, at, closing);

    public void AskBlow(Vector3 force, Vector3 at) => BlowRpc(force, at);

    [Rpc(SendTo.Owner)]
    void BlowRpc(Vector3 force, Vector3 at)
    {
        if (Boat.Body != null && !Boat.remote) Boat.Body.AddForceAtPosition(force, at, ForceMode.Impulse);
    }

    [Rpc(SendTo.Owner)]
    void PegRpc(bool on) => Boat.Helm.Peg(on, on ? null : "worked again");

    [Rpc(SendTo.Owner)]
    void RailPegRpc(int cut) => Boat.Gear.RailPeg.Set(cut);

    [Rpc(SendTo.Owner)]
    void BattenRpc(bool on) => Boat.Gear.Batten(on);

    [Rpc(SendTo.Owner)]
    void TrimRpc(int mast, float sheet, float set)
    {
        var own = Boat.SailOf(mast);
        Boat.Helm.TrimmedByHand(mast);
        own.sheet = Mathf.Clamp(sheet, own.minBoom, own.maxBoom);
        own.set = Mathf.Clamp01(set);
    }
}
