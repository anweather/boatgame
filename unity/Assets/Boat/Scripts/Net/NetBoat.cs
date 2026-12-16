using Unity.Netcode;
using UnityEngine;

// A boat, shared (D1): the host runs it (its hull in the water, its sail, its oars), and every other
// machine has a copy that is only moved (a NetworkTransform, the host's) and shown: the sail's trim
// and how much of it is set, the boom, the rudder, the oars, the water in it. What a crew member on
// another machine does to it goes to the host: their steering, rowing and bailing with their own
// sailor (NetSailor), and the sheet and the halyard from here while they have them in hand.
[RequireComponent(typeof(Boat))]
public class NetBoat : NetworkBehaviour, ISharedBoat
{
    readonly NetworkVariable<Vector4> rig = new();
    readonly NetworkVariable<Vector4> hull = new();
    readonly NetworkVariable<bool> mastBroken = new();
    readonly NetworkVariable<int> cloth = new();
    readonly NetworkVariable<bool> stowed = new();
    readonly NetworkVariable<bool> spare = new(true);
    readonly NetworkVariable<bool> pegged = new();
    readonly NetworkVariable<bool> battened = new();
    readonly NetworkVariable<int> orders = new(-1);
    readonly NetworkVariable<Vector4> anchor = new();
    readonly NetworkVariable<Vector4> cone = new();
    readonly NetworkVariable<Vector3> rig2 = new(), rig3 = new();
    readonly NetworkVariable<ulong> lashedTo = new();
    readonly NetworkVariable<int> lashedBeams = new();
    readonly NetworkVariable<Vector2> moor = new(new Vector2(-1f, 0f));
    readonly NetworkVariable<Vector3> moorAt = new();
    readonly NetworkVariable<Vector4> harpoon = new();
    readonly NetworkVariable<Vector2> harpoonAim = new();

    Boat boat;
    readonly float[] sentSheet = { float.NaN, float.NaN, float.NaN }, sentSet = { float.NaN, float.NaN, float.NaN };

    public Boat Boat => boat != null ? boat : boat = GetComponent<Boat>();

    public ulong Id => NetworkObjectId;

    public override void OnNetworkSpawn()
    {
        Boat.remote = !IsServer;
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
        if (IsServer)
        {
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
            if (cloth.Value != (int)b.Rig.Cloth) cloth.Value = (int)b.Rig.Cloth;
            if (stowed.Value != b.Stowed) stowed.Value = b.Stowed;
            if (spare.Value != b.Gear.HasSpare) spare.Value = b.Gear.HasSpare;
            if (pegged.Value != b.Helm.Pegged) pegged.Value = b.Helm.Pegged;
            if (battened.Value != b.Bilge.Battened) battened.Value = b.Bilge.Battened;
            int ordered = b.Helm.SailOrdered;
            if (orders.Value != ordered) orders.Value = ordered;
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
            if (b.Harpoon.Fitted)
            {
                var hp = b.Harpoon.Shared;
                if ((hp - harpoon.Value).sqrMagnitude > 1e-4f) harpoon.Value = hp;
                var aim = new Vector2(b.Harpoon.Yaw, b.Harpoon.Pitch);
                if ((aim - harpoonAim.Value).sqrMagnitude > 0.01f) harpoonAim.Value = aim;
            }
            return;
        }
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
        }
        b.Rudder.angle = rig.Value.w;
        b.Oars.port = hull.Value.x;
        b.Oars.starboard = hull.Value.y;
        b.Bilge.Show(hull.Value.z);
        b.Motor.throttle = hull.Value.w;
        if (stowed.Value != b.Stowed) b.Stow(stowed.Value);
        if (spare.Value != b.Gear.HasSpare) b.Gear.Spare(spare.Value);
        b.Sharing.ShowPeg(pegged.Value);
        b.Sharing.ShowBatten(battened.Value);
        b.Sharing.ShowOrder(orders.Value);
        if (b.Harpoon.Fitted) b.Harpoon.ShowShared(harpoon.Value, harpoonAim.Value);

        b.Anchor.Show(anchor.Value, Mathf.Abs(anchor.Value.w), anchor.Value.w > 0f);
        b.Sharing.ShowCone(cone.Value, Mathf.Abs(cone.Value.w), cone.Value.w > 0f);
        if (mastBroken.Value != b.Rig.MastBroken) b.Sharing.ShowMast(mastBroken.Value);
        if (cloth.Value != (int)b.Rig.Cloth) b.Rig.Fit((SailCloth)cloth.Value);
        b.Afloat.ShowTie(OwnRafts.PostNumbered(Mathf.RoundToInt(moor.Value.x), moorAt.Value), moor.Value.y);
        var lashedRoot = BoatOf(lashedTo.Value);
        if (b.LashedTo != lashedRoot || lashedRoot != null && lashedRoot.Lashing.BeamsTo(b) != lashedBeams.Value) b.Sharing.ShowLashed(lashedRoot, lashedBeams.Value);
    }

    Boat BoatOf(ulong idPlusOne) =>
        idPlusOne > 0 && NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(idPlusOne - 1, out var o) && o.TryGetComponent(out Boat found) ? found : null;

    public void AskLash(ulong other, ulong spareOn) => LashRpc(other, spareOn);

    [Rpc(SendTo.Server)]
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
        if (done) spare.Gear.Spare(false);
        Debug.Log($"NET LASH player {from.Receive.SenderClientId} {(done ? "lashed" : "could not lash")} the {Boat.design.name} and the {mate.design.name}: {said}");
    }

    public void AskMoor(int post, float length, Vector3 top) => MoorRpc(post, length, top);

    [Rpc(SendTo.Server)]
    void MoorRpc(int post, float length, Vector3 top)
    {
        var tied = OwnRafts.PostNumbered(post, top);
        Boat.Afloat.ShowTie(tied, length);
        Debug.Log(post >= 0 ? $"NET MOOR made fast to post {post} on {length:0.0} m, {(tied == null ? "NOT FOUND here" : tied.standIn ? "kept by its place" : "laid here")}" : "NET MOOR cast off");
    }

    public void Jump(Vector3 to, Quaternion turned)
    {
        if (IsSpawned && IsServer && TryGetComponent(out Unity.Netcode.Components.NetworkTransform moved)) moved.Teleport(to, turned, transform.localScale);
    }

    public void AskHarpoon(HarpoonAsk ask, Vector2 aim, float seconds) => HarpoonRpc(ask, aim, seconds);

    [Rpc(SendTo.Server)]
    void HarpoonRpc(HarpoonAsk ask, Vector2 aim, float seconds)
    {
        if (Boat.Harpoon.Fitted) Boat.Harpoon.Asked(ask, aim, seconds);
    }

    public void AskPeg(bool on) => PegRpc(on);

    public void AskBatten(bool on) => BattenRpc(on);

    public void AskStep(ulong spareOn) => StepRpc(spareOn);

    [Rpc(SendTo.Server)]
    void StepRpc(ulong spareOn, RpcParams from = default)
    {
        var spare = NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(spareOn, out var o) && o.TryGetComponent(out Boat b) ? b : null;
        if (!Boat.Rig.MastBroken || spare == null || !spare.Gear.HasSpare)
        {
            Debug.Log($"NET STEP refused: player {from.Receive.SenderClientId} asked to step a spar on the {Boat.design.name} (mast broken {Boat.Rig.MastBroken}, a spare {(spare != null && spare.Gear.HasSpare)})");
            return;
        }
        Boat.Rig.StepMast();
        spare.Gear.Spare(false);
        Debug.Log($"NET STEP player {from.Receive.SenderClientId} stepped the {spare.design.name}'s spare spar on the {Boat.design.name}");
    }

    [Rpc(SendTo.Server)]
    void PegRpc(bool on) => Boat.Helm.Peg(on, on ? null : "worked again");

    [Rpc(SendTo.Server)]
    void BattenRpc(bool on) => Boat.Gear.Batten(on);

    [Rpc(SendTo.Server)]
    void TrimRpc(int mast, float sheet, float set)
    {
        var own = Boat.SailOf(mast);
        Boat.Helm.TrimmedByHand(mast);
        own.sheet = Mathf.Clamp(sheet, own.minBoom, own.maxBoom);
        own.set = Mathf.Clamp01(set);
    }
}
