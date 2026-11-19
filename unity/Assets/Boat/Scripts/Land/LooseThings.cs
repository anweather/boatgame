using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

// The keeper of the loose things (GLOSSARY: loose thing): the raft's logs and mast while it is being built (Castaway registers them and lays them), and bundles of flax and rolled sails anywhere. It finds the one looked at, takes it in a hand (a part of the raft in both, a bundle or a rolled sail in one), carries it, and lets it go: a part falls, or is laid at the raft's frame; a bundle or a sail falls, or lies on the deck it is let go over and rides with that boat (Boat.Cargo, weighed where it lies); a bundle hangs on the village's rack; a sail let go at a mast is fitted to it (Boat.Fit), the sail it had left rolled on the deck; a torch stands in its place on the dock's head or the rack by the fire, or in the ground, or upright on a deck, and burns by Torches' rules (B83); a mould let go looking at a mound stamps a castle on it and lies beside it (B99, Sandcastles). In a session the host keeps every thing and the others follow it (Net/NetWorld: LooseShared), each machine drawing a held thing in front of its holder. Castaway ticks it each frame.
public struct LooseShared : INetworkSerializeByMemcpy, System.IEquatable<LooseShared>
{
    public int id, kind, state, who, hand, slot;
    public ulong on;
    public Vector3 at;
    public Quaternion turn;
    public float flame;

    public bool Equals(LooseShared o) => id == o.id && kind == o.kind && state == o.state && who == o.who && hand == o.hand && slot == o.slot && on == o.on && at == o.at && turn == o.turn && flame == o.flame;
}

[System.Serializable]
public class LooseSaved
{
    public int kind, state, slot = -1;
    public bool moved = true;
    public Vector3 at;
    public Quaternion turn;
    public float flame;
}

public class LooseThings : MonoBehaviour
{
    public const int FirstBundle = 100;
    public const float TakeWithin = 0.4f, TossedTo = 1.2f;
    public const float RolledSailLength = 1.6f, RolledSailThick = 0.24f, OldSailMass = 10f, WovenSailMass = 15f, FitWithin = 1.5f;

    public static LooseThings Instance { get; private set; }

    public static bool Keeper => NetWorld.Instance == null || !NetWorld.Instance.IsSpawned || NetWorld.Instance.IsServer;
    public static int Me => NetWorld.Instance != null && NetWorld.Instance.IsSpawned ? (int)NetWorld.Instance.NetworkManager.LocalClientId : 0;

    public readonly List<Loose> All = new();
    readonly Loose[] mine = new Loose[2];
    int nextId = FirstBundle;
    bool pointed;
    static readonly RaycastHit[] hits = new RaycastHit[16];

    public Loose InHand(int hand) => mine[hand];
    public Loose HeldPart => mine[0] != null && mine[0].Part ? mine[0] : null;

    void Awake() => Instance = this;

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public Loose Find(int id)
    {
        foreach (var x in All)
            if (x != null && x.Id == id) return x;
        return null;
    }

    public Loose Add(Transform t, LooseKind kind, float mass, float radius, int id)
    {
        var body = t.gameObject.AddComponent<Rigidbody>();
        body.mass = mass;
        body.linearDamping = 0.4f;
        body.angularDamping = 3f;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        t.gameObject.AddComponent<Flotsam>().radius = radius;
        var x = t.gameObject.AddComponent<Loose>();
        x.Kind = kind;
        x.Id = id;
        x.Body = body;
        x.Mass = mass;
        x.Solid = t.GetComponent<Collider>();
        All.Add(x);
        return x;
    }

    public Loose MakeBundle(int id, Vector3 at, Quaternion turn)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = "Bundle of flax";
        go.transform.SetPositionAndRotation(at, turn);
        go.transform.localScale = new Vector3(Flax.BundleThick, Flax.BundleThick * 0.8f, Flax.BundleLength);
        var leaf = Islands.Instance != null ? Islands.Instance.palmLeaf : null;
        if (leaf != null) go.GetComponent<MeshRenderer>().sharedMaterial = leaf;
        var x = Add(go.transform, LooseKind.Flax, Flax.BundleMass, Flax.BundleThick * 0.5f, id);
        x.Moved = true;
        nextId = Mathf.Max(nextId, id + 1);
        return x;
    }

    public Loose MakeThing(LooseKind kind, int id, Vector3 at, Quaternion turn) => kind == LooseKind.Flax ? MakeBundle(id, at, turn) : kind == LooseKind.Torch ? MakeTorch(id, at, turn) : kind == LooseKind.Mould ? MakeMould(id, at, turn) : MakeSail(kind, id, at, turn);

    public static bool Made(int kind) => kind == (int)LooseKind.Flax || kind == (int)LooseKind.OldSail || kind == (int)LooseKind.WovenSail || kind == (int)LooseKind.Torch || kind == (int)LooseKind.Mould;

    public Loose MakeTorch(int id, Vector3 at, Quaternion turn)
    {
        var go = new GameObject("Torch");
        go.transform.SetPositionAndRotation(at, turn);
        var solid = go.AddComponent<CapsuleCollider>();
        solid.direction = 2;
        solid.radius = Torches.HeadThick * 0.5f;
        solid.height = Torches.Length;
        var village = Village.Instance;
        var cast = Castaway.Instance;
        var x = Add(go.transform, LooseKind.Torch, Torches.Mass, Torches.Thick, id);
        Torch.Make(x, village != null ? village.FlameMaterial : null, cast != null && cast.bark != null ? cast.bark : village != null ? village.bark : null, village != null ? village.thatch : null, (uint)(id * 7919 + 17));
        x.Body.isKinematic = true;
        nextId = Mathf.Max(nextId, id + 1);
        return x;
    }

    public void MakeTorches()
    {
        if (!Torches.Placed) return;
        for (int i = 0; i < Torches.Places; i++)
        {
            int id = Torches.FirstId + i;
            if (Find(id) != null) continue;
            var x = MakeTorch(id, Torches.PlaceAt(i), Torches.PlaceTurn(i));
            Stand(x, i, Torches.PlaceAt(i), Torches.PlaceTurn(i));
            x.Moved = false;
        }
        nextId = Mathf.Max(nextId, FirstBundle);
    }

    public Loose MakeMould(int id, Vector3 at, Quaternion turn)
    {
        var go = new GameObject("Sandcastle mould");
        go.transform.SetPositionAndRotation(at, turn);
        var solid = go.AddComponent<BoxCollider>();
        solid.size = new Vector3(Moulds.Width, Moulds.Height, Moulds.Width);
        var tub = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        tub.name = "Tub";
        DestroyImmediate(tub.GetComponent<Collider>());
        tub.transform.SetParent(go.transform, false);
        tub.transform.localScale = new Vector3(Moulds.Width, Moulds.Height * 0.5f, Moulds.Width);
        var village = Village.Instance;
        var cast = Castaway.Instance;
        var wood = village != null && village.bark != null ? village.bark : cast != null ? cast.bark : null;
        if (wood != null) tub.GetComponent<MeshRenderer>().sharedMaterial = wood;
        var x = Add(go.transform, LooseKind.Mould, Moulds.Mass, Moulds.Width * 0.5f, id);
        x.Body.isKinematic = true;
        nextId = Mathf.Max(nextId, id + 1);
        return x;
    }

    public void MakeMoulds()
    {
        for (int i = 0; i < Moulds.Places; i++)
        {
            int id = Moulds.FirstId + i;
            if (!Moulds.Placed(i) || Find(id) != null) continue;
            var x = MakeMould(id, Moulds.PlaceAt(i), Quaternion.Euler(0f, i * 37f, 0f));
            PlaceStill(x, Moulds.PlaceAt(i), x.transform.rotation);
        }
        nextId = Mathf.Max(nextId, FirstBundle);
    }

    public void Stand(Loose x, int slot, Vector3 at, Quaternion turn)
    {
        if (x == null || !x.IsTorch || x.State == LooseState.Used) return;
        if (slot >= Torches.Places || (slot >= 0 && TorchStandsIn(slot, x))) slot = -1;
        if (slot >= 0)
        {
            at = Torches.PlaceAt(slot);
            turn = Torches.PlaceTurn(slot);
        }
        OffBoat(x);
        x.State = LooseState.Stood;
        x.Moved = true;
        x.Slot = slot;
        Settle(x);
        x.transform.SetPositionAndRotation(at, turn);
    }

    bool TorchStandsIn(int slot, Loose but)
    {
        foreach (var x in All)
            if (x != null && x != but && x.IsTorch && x.State == LooseState.Stood && x.Slot == slot) return true;
        return false;
    }

    public Loose MakeSail(LooseKind kind, int id, Vector3 at, Quaternion turn)
    {
        var go = new GameObject(kind == LooseKind.WovenSail ? "Woven sail, rolled" : "Old sail, rolled");
        go.transform.SetPositionAndRotation(at, turn);
        var solid = go.AddComponent<CapsuleCollider>();
        solid.direction = 2;
        solid.radius = RolledSailThick * 0.5f;
        solid.height = RolledSailLength;
        var roll = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        roll.name = "Roll";
        DestroyImmediate(roll.GetComponent<Collider>());
        roll.transform.SetParent(go.transform, false);
        roll.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        roll.transform.localScale = new Vector3(RolledSailThick, RolledSailLength * 0.5f, RolledSailThick);
        var cloth = Castaway.Instance != null ? Castaway.Instance.cloth : null;
        if (cloth != null) roll.GetComponent<MeshRenderer>().sharedMaterial = cloth;
        var x = Add(go.transform, kind, kind == LooseKind.WovenSail ? WovenSailMass : OldSailMass, RolledSailThick * 0.5f, id);
        nextId = Mathf.Max(nextId, id + 1);
        return x;
    }

    public Loose MakeRolledSail(SailCloth cloth, Vector3 at, Quaternion turn)
    {
        var x = MakeSail(Loose.RolledSail(cloth), nextId++, at, turn);
        x.Body.isKinematic = true;
        return x;
    }

    public void Fit(Loose x, Boat boat)
    {
        if (x == null || !x.IsSail || x.State == LooseState.Used) return;
        if (!Fits(boat, x.Cloth))
        {
            DropAt(x, x.transform.position, x.transform.rotation, Vector3.zero);
            return;
        }
        var was = boat.Cloth;
        boat.Fit(x.Cloth);
        Remove(x);
        var old = MakeSail(Loose.RolledSail(was), nextId++, boat.transform.position, boat.transform.rotation);
        PutAboard(old, boat, Inside(boat.design, new Vector3(HullShape.HalfWidth(boat.design, 0f) * 0.45f, Sailor.Floor(boat.design) + RolledSailThick * 0.45f, boat.design.mastForward - 0.9f)), Quaternion.identity);
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "SAIL the {0} fitted to the {1} ({2:0.0} m2) at {3:0.0} s of the world's clock; the {4} rolled on its deck, thing {5}", boat.Cloth == SailCloth.Woven ? "woven sail" : "old sail", boat.design.name, boat.Sail.area, GameClock.World, was == SailCloth.Woven ? "woven sail" : "old sail", old.Id));
    }

    public static bool Fits(Boat boat, SailCloth cloth) => boat != null && !boat.Stowed && !boat.MastBroken && boat.design.sailArea > 0f && boat.design.squareSail && boat.Cloth != cloth;

    public void Remove(Loose x)
    {
        if (x == null) return;
        for (int h = 0; h < 2; h++) if (mine[h] == x) mine[h] = null;
        if (x.On != null) x.On.Cargo.Remove(x);
        All.Remove(x);
        Destroy(x.gameObject);
    }

    public void TakeBy(int id, int who, int hand)
    {
        var x = Find(id);
        if (x == null) return;
        bool free = x.State == LooseState.Free || (x.OneHanded && (x.State == LooseState.Aboard || x.State == LooseState.Hung || x.State == LooseState.Stood));
        if (!free) return;
        OffBoat(x);
        x.State = LooseState.Held;
        x.Who = who;
        x.Hand = hand;
        x.Slot = -1;
        if (x.Solid != null && x.OneHanded) x.Solid.enabled = false;
    }

    public void DropAt(Loose x, Vector3 at, Quaternion turn, Vector3 going)
    {
        if (x == null || x.State == LooseState.Used) return;
        OffBoat(x);
        x.State = LooseState.Free;
        x.Moved = true;
        x.Slot = -1;
        x.transform.SetPositionAndRotation(at, turn);
        if (x.Solid != null) x.Solid.enabled = true;
        x.Body.interpolation = RigidbodyInterpolation.Interpolate;
        x.Body.isKinematic = false;
        x.Body.position = at;
        x.Body.rotation = turn;
        x.Body.linearVelocity = going;
        x.Body.angularVelocity = Vector3.zero;
    }

    public void PutAboard(Loose x, Boat boat, Vector3 local, Quaternion turn)
    {
        if (x == null || boat == null || x.State == LooseState.Used) return;
        if (x.On != boat) OffBoat(x);
        x.State = LooseState.Aboard;
        x.Moved = true;
        x.Slot = -1;
        Settle(x);
        x.transform.SetParent(boat.transform, false);
        x.transform.localPosition = local;
        x.transform.localRotation = turn;
        x.On = boat;
        if (!boat.Cargo.Contains(x)) boat.Cargo.Add(x);
    }

    public void Hang(Loose x, int slot = -1)
    {
        var rack = FlaxRack.Instance;
        if (x == null || rack == null || x.State == LooseState.Used) return;
        if (slot < 0 || SlotTaken(slot, x)) slot = FreeSlot();
        if (slot < 0)
        {
            DropAt(x, x.transform.position, x.transform.rotation, Vector3.zero);
            return;
        }
        OffBoat(x);
        x.State = LooseState.Hung;
        x.Moved = true;
        x.Slot = slot;
        Settle(x);
        x.transform.SetPositionAndRotation(rack.SlotAt(slot), rack.SlotTurn(slot));
    }

    public Loose Pull(long island, int stand, int who, int hand)
    {
        FlaxStand at = null;
        foreach (var st in FlaxStand.All)
            if (st.Island == island && st.Index == stand) at = st;
        if (at == null || Flax.Left(island, stand) <= 0) return null;
        Flax.Pulls.Add(new FlaxPull { island = island, stand = stand, at = GameClock.World });
        var x = MakeBundle(nextId++, at.Look, at.transform.rotation);
        x.State = LooseState.Held;
        x.Who = who;
        x.Hand = hand;
        if (x.Solid != null) x.Solid.enabled = false;
        x.Body.isKinematic = true;
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "FLAX pulled bundle {0} from stand {1} at {2:0.0} s of the world's clock by player {3}, {4} left", x.Id, stand, GameClock.World, who, Flax.Left(island, stand)));
        return x;
    }

    void PlaceStill(Loose x, Vector3 at, Quaternion turn)
    {
        x.State = LooseState.Free;
        x.Moved = false;
        x.transform.SetPositionAndRotation(at, turn);
        x.Body.isKinematic = true;
        x.Body.position = at;
        x.Body.rotation = turn;
    }

    public void LetGoOfAll()
    {
        mine[0] = mine[1] = null;
    }

    public const int TheNewMast = -1;

    public void WashAshore(int who, Vector3 cameTo)
    {
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        var held = new List<Loose>();
        foreach (var x in All)
            if (x != null && x.State == LooseState.Held && x.Who == who) held.Add(x);
        held.Sort((a, b) => a.Id.CompareTo(b.Id));
        var mast = VillageMast.Instance;
        bool mastHeld = mast != null && mast.State == 2 + who;
        if (who == Me)
        {
            LetGoOfAll();
            if (mastHeld) mast.Release();
        }
        var list = new List<Strewn.Held>();
        foreach (var x in held) list.Add(new Strewn.Held { id = x.Id, needed = x.Part });
        if (mastHeld) list.Add(new Strewn.Held { id = TheNewMast, needed = true });
        var xz = new Vector2(cameTo.x, cameTo.z);
        int seed = WashUp.Seed;
        var plan = Strewn.On(seed, xz);
        if (list.Count == 0 || plan == null)
        {
            Debug.Log(string.Format(inv, "WASHUP player {0} held {1} things; none strewn", who, list.Count));
            return;
        }
        var lost = Strewn.Lost(seed, xz, list);
        var kept = new List<int>();
        foreach (var h in list) if (!lost.Contains(h.id)) kept.Add(h.id);
        var lying = new List<Vector2>();
        foreach (var x in All)
            if (x != null && x.State != LooseState.Held && x.State != LooseState.Used && !kept.Contains(x.Id) && (x.transform.position - cameTo).sqrMagnitude < 60f * 60f) lying.Add(new Vector2(x.transform.position.x, x.transform.position.z));
        if (mast != null && !mastHeld && mast.State == 0 && (mast.transform.position - cameTo).sqrMagnitude < 60f * 60f) lying.Add(new Vector2(mast.transform.position.x, mast.transform.position.z));
        var places = Strewn.Places(plan, xz, seed, kept.Count, lying);
        var sea = Sea.Instance;
        Debug.Log(string.Format(inv, "WASHUP player {0} held {1} things, {2} lost, {3} strewn", who, list.Count, lost.Count, kept.Count));
        foreach (int id in lost)
        {
            var x = Find(id);
            Debug.Log(string.Format(inv, "WASHUP lost thing {0} ({1})", id, x != null ? x.Kind.ToString() : "?"));
            Remove(x);
        }
        for (int i = 0; i < kept.Count; i++)
        {
            var place = places[i];
            var yaw = Quaternion.Euler(0f, place.yaw, 0f);
            string kind;
            Vector3 at;
            if (kept[i] == TheNewMast)
            {
                kind = "the new mast";
                at = place.at + Vector3.up * (VillageMast.Thick + 0.03f);
                mast.LieAt(at, yaw);
            }
            else
            {
                var x = Find(kept[i]);
                kind = x.Kind.ToString();
                at = place.at + Vector3.up * (Lies(x) + 0.03f);
                OffBoat(x);
                if (x.Solid != null) x.Solid.enabled = true;
                x.Body.interpolation = RigidbodyInterpolation.None;
                PlaceStill(x, at, x.Kind == LooseKind.Log ? yaw * Quaternion.Euler(90f, 0f, 0f) : yaw);
                x.Slot = -1;
            }
            Debug.Log(string.Format(inv, "WASHUP strewn thing {0} ({1}) at ({2:0.0}, {3:0.0}, {4:0.00}), {5:0.0} m from where come to, {6:0.00} m above the sea, {7}",
                kept[i], kind, at.x, at.z, at.y, place.fromCameTo, at.y - (sea != null ? sea.HeightAt(at) : 0f), place.onSand ? string.Format(inv, "on sand ({0:0.00})", place.sand) : "beside where come to (no sand near)"));
        }
    }

    static float Lies(Loose x) => x.Kind switch
    {
        LooseKind.Log => x.transform.lossyScale.x * 0.5f,
        LooseKind.Mast => 0.13f,
        LooseKind.Flax => Flax.BundleThick * 0.4f,
        LooseKind.Torch => Torches.HeadThick * 0.5f,
        LooseKind.Mould => Moulds.Height * 0.5f,
        _ => RolledSailThick * 0.5f,
    };

    void OffBoat(Loose x)
    {
        if (x.On == null) return;
        x.On.Cargo.Remove(x);
        x.On = null;
        x.transform.SetParent(null, true);
    }

    static void Settle(Loose x)
    {
        if (x.Solid != null) x.Solid.enabled = false;
        x.Body.interpolation = RigidbodyInterpolation.None;
        x.Body.isKinematic = true;
    }

    bool SlotTaken(int slot, Loose but)
    {
        foreach (var x in All)
            if (x != null && x != but && x.State == LooseState.Hung && x.Slot == slot) return true;
        return false;
    }

    public int FreeSlot()
    {
        for (int slot = 0; slot < FlaxRack.Slots; slot++)
            if (!SlotTaken(slot, null)) return slot;
        return -1;
    }

    public int Count(LooseKind kind, LooseState state, Boat on = null)
    {
        int n = 0;
        foreach (var x in All)
            if (x != null && x.Kind == kind && x.State == state && (on == null || x.On == on)) n++;
        return n;
    }

    public void Forget(Loose x)
    {
        for (int h = 0; h < 2; h++) if (mine[h] == x) mine[h] = null;
    }

    public void ForgetParts()
    {
        for (int h = 0; h < 2; h++) if (mine[h] != null && mine[h].Part) mine[h] = null;
    }

    public void TakeLocally(Loose x, int hand)
    {
        x.State = LooseState.Held;
        x.Who = Me;
        x.Hand = hand;
        x.Taken = GameClock.Time;
        if (hand < 0) mine[0] = mine[1] = x;
        else mine[hand] = x;
    }

    public void TakeInHand(Loose x, int hand)
    {
        OffBoat(x);
        if (x.Solid != null) x.Solid.enabled = false;
        x.Slot = -1;
        TakeLocally(x, hand);
        if (!Keeper) NetWorld.Instance.TakeRpc(x.Id, hand);
    }

    static void Carry(Loose x, Vector3 eyes, Quaternion look)
    {
        var flat = Quaternion.Euler(0f, look.eulerAngles.y, 0f) * Vector3.forward;
        if (x.Part)
        {
            var at = eyes + flat * 1.0f - Vector3.up * 0.85f;
            var across = Quaternion.LookRotation(Vector3.Cross(Vector3.up, flat), Vector3.up);
            x.transform.SetPositionAndRotation(at, x.Kind == LooseKind.Log ? across * Quaternion.Euler(90f, 0f, 0f) : across);
            return;
        }
        float side = x.Hand == 0 ? -1f : 1f;
        if (x.IsTorch)
        {
            var upright = Quaternion.Euler(0f, look.eulerAngles.y, 0f);
            x.transform.SetPositionAndRotation(eyes + upright * new Vector3(side * 0.45f, -0.68f, 0.5f), upright * Quaternion.Euler(-55f, side * 12f, 0f));
            return;
        }
        x.transform.SetPositionAndRotation(eyes + look * new Vector3(side * 0.24f, -0.42f, 0.55f), look * Quaternion.Euler(-35f, side * 10f, 0f));
    }

    static float Heading(Boat b)
    {
        var fwd = Vector3.ProjectOnPlane(b.transform.forward, Vector3.up);
        return fwd.sqrMagnitude > 1e-4f ? Mathf.Atan2(fwd.x, fwd.z) * Mathf.Rad2Deg : 0f;
    }

    public void Tick(bool building)
    {
        var s = Sailor.Mine;
        var cam = Camera.main;
        bool keeper = Keeper;
        if (keeper) Flax.Prune();
        for (int i = 0; i < All.Count; i++)
        {
            var x = All[i];
            if (x == null) continue;
            if (x.Part)
            {
                if (!building) continue;
                x.gameObject.SetActive(x.State != LooseState.Used);
                if (x.State == LooseState.Used) continue;
            }
            if (x.State == LooseState.Free)
            {
                bool still = !keeper || !x.Moved;
                if (x.Body.isKinematic != still) x.Body.isKinematic = still;
                continue;
            }
            if (x.State != LooseState.Held) continue;
            x.Moved = true;
            x.Body.isKinematic = true;
            if (x == mine[0] || x == mine[1])
            {
                if (cam != null) Carry(x, cam.transform.position, cam.transform.rotation);
                continue;
            }
            NetSailor holder = null;
            foreach (var other in NetSailor.All)
                if (other != null && !other.IsOwner && (int)other.OwnerClientId == x.Who) holder = other;
            if (holder != null) Carry(x, holder.Eyes, Quaternion.Euler(0f, holder.LookYaw + (x.OneHanded && holder.OnBoat != null ? Heading(holder.OnBoat) : 0f), 0f));
            else if (keeper) DropAt(x, x.transform.position, x.transform.rotation, Vector3.zero);
        }
        if (keeper) Burn();
        if (s == null) return;
        if (building) PartHands(s, cam, keeper);
        FlaxHands(s, cam, keeper);
        for (int h = 0; h < 2; h++) s.Laden[h] = mine[h] != null && mine[h].OneHanded;
    }

    void Burn()
    {
        if (Torch.All.Count == 0) return;
        var village = Village.Instance;
        var sky = Sky.Instance;
        var sea = Sea.Instance;
        bool fireLit = village != null && village.Lit;
        var hearth = village != null ? village.Hearth : Vector3.zero;
        float hour = sky != null ? sky.hour : 12f;
        for (int i = 0; i < Torch.All.Count; i++)
        {
            var t = Torch.All[i];
            var x = t.Thing;
            if (x == null || x.State == LooseState.Used) continue;
            float was = t.Flame;
            if (x.State == LooseState.Stood && Torches.OnAPost(x.Slot))
            {
                t.Flame = Torches.LitByTheVillage(hour) ? 1f : 0f;
                continue;
            }
            var head = t.Head;
            if (t.Flame > 0f && sea != null && Torches.Drowned(head.y, sea.HeightAt(head)))
            {
                t.Flame = 0f;
                Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "TORCH {0} out in the water at {1:0.0} s of the world's clock ({2})", x.Id, GameClock.World, x.State));
                continue;
            }
            if (t.Flame > 0f)
            {
                if (sky != null && GameClock.Now >= t.RainNext)
                {
                    t.RainNext = GameClock.Now + Torches.RainLooks;
                    var l = sky.WeatherAt(new Vector2(head.x, head.z));
                    t.Rain = Mathf.Max(l.Rain, l.rainSheet);
                }
                t.Flame = Torches.Rained(t.Flame, t.Rain, GameClock.Step);
                if (t.Flame <= 0f) Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "TORCH {0} died in the rain ({1:0.00}) at {2:0.0} s of the world's clock", x.Id, t.Rain, GameClock.World));
            }
            if (t.Flame >= 1f) continue;
            bool lit = fireLit && Torches.Near(head, hearth, Torches.FireWithin);
            for (int k = 0; !lit && k < Torch.All.Count; k++)
            {
                var other = Torch.All[k];
                lit = other != t && other.Flame >= Torches.LightsFrom && (x.State == LooseState.Held || (other.Thing != null && other.Thing.State == LooseState.Held)) && Torches.Near(head, other.Head, Torches.TorchWithin);
            }
            if (!lit) continue;
            t.Flame = 1f;
            if (was <= 0f) Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "TORCH {0} lit at {1} at {2:0.0} s of the world's clock", x.Id, fireLit && Torches.Near(head, hearth, Torches.FireWithin) ? "the village's fire" : "another torch", GameClock.World));
        }
    }

    void PartHands(Sailor s, Camera cam, bool keeper)
    {
        var cast = Castaway.Instance;
        bool afoot = !s.Aboard && s.HangingOn == null && !s.Diving;
        s.LooseAt = null;
        var part = HeldPart;
        if (part != null && (!afoot || cam == null || part.State == LooseState.Used))
        {
            ReleasePart(part, false, keeper);
            part = null;
        }
        if (afoot && cam != null && part == null && mine[0] == null && mine[1] == null)
        {
            int n = Physics.SphereCastNonAlloc(cam.transform.position, 0.3f, cam.transform.forward, hits, s.reach + 1.2f, ~0, QueryTriggerInteraction.Ignore);
            float nearest = float.MaxValue;
            Loose looked = null;
            for (int h = 0; h < n; h++)
            {
                if (hits[h].rigidbody == null || hits[h].distance >= nearest) continue;
                foreach (var x in All)
                    if (x != null && x.Part && x.Body == hits[h].rigidbody && x.State == LooseState.Free)
                    {
                        nearest = hits[h].distance;
                        looked = x;
                        s.LooseAt = hits[h].distance > 0f ? hits[h].point : x.transform.position;
                    }
            }
            if (looked != null && s.HandClosed)
            {
                TakeLocally(looked, -1);
                if (!keeper) NetWorld.Instance.TakeRpc(looked.Id, -1);
            }
        }
        else if (part != null)
        {
            var place = Vector3.zero;
            bool atRaft = cast != null && cast.LaysAt(s, cam.transform, part.Kind, out place);
            if (atRaft) s.LooseAt = place;
            if (!s.HandHeld) ReleasePart(part, atRaft, keeper);
        }
        s.Carrying = HeldPart != null ? (int)HeldPart.Kind : 0;
    }

    void ReleasePart(Loose part, bool lay, bool keeper)
    {
        ForgetParts();
        if (part.State == LooseState.Used) return;
        if (lay)
        {
            if (keeper) Castaway.Instance.LayPart(part);
            else
            {
                part.State = LooseState.Used;
                part.Taken = GameClock.Time;
                NetWorld.Instance.LayRpc(part.Id);
            }
            return;
        }
        if (keeper) DropAt(part, part.transform.position, part.transform.rotation, Vector3.zero);
        else
        {
            part.State = LooseState.Free;
            NetWorld.Instance.DropRpc(part.Id, part.transform.position, part.transform.rotation, Vector3.zero);
        }
    }

    enum Goes { Falls, Aboard, Hangs, Fits, Stands, Stamps }

    struct Put
    {
        public Goes goes;
        public Boat boat;
        public Vector3 local, at;
        public Quaternion turn;
        public int slot;
        public float yaw;
    }

    Put WhereItGoes(Sailor s, Transform eye, Loose x)
    {
        if (x.IsSail)
        {
            var mast = MastLooked(s, eye, x.Cloth);
            if (mast != null) return new Put { goes = Goes.Fits, boat = mast, at = mast.MastFoot };
        }
        if (x.IsMould && Sandcastles.Instance != null && Sandcastles.Instance.Looked(s, eye, out int heap, out var top, out var beside))
            return new Put { goes = Goes.Stamps, slot = heap, at = top, local = beside, yaw = eye.eulerAngles.y };
        if (x.IsTorch)
        {
            int place = TorchPlaceLooked(s, eye);
            if (place >= 0) return new Put { goes = Goes.Stands, slot = place, at = Torches.PlaceAt(place), turn = Torches.PlaceTurn(place) };
        }
        var rack = FlaxRack.Instance;
        if (rack != null && x.Kind == LooseKind.Flax)
        {
            var to = rack.Middle - eye.position;
            int slot = FreeSlot();
            if (slot >= 0 && to.magnitude < s.reach + 2.2f && Vector3.Angle(eye.forward, to) < 35f) return new Put { goes = Goes.Hangs, at = rack.SlotAt(slot) };
        }
        int n = Physics.RaycastNonAlloc(eye.position, eye.forward, hits, s.reach + 1.5f, ~0, QueryTriggerInteraction.Ignore);
        float nearest = float.MaxValue;
        Boat deck = null;
        var point = Vector3.zero;
        var normal = Vector3.zero;
        for (int i = 0; i < n; i++)
        {
            if (hits[i].distance >= nearest || hits[i].collider.GetComponent<Loose>() != null) continue;
            var b = hits[i].collider.GetComponentInParent<Boat>();
            nearest = hits[i].distance;
            deck = b != null && !b.Stowed ? b : null;
            point = hits[i].point;
            normal = hits[i].normal;
        }
        var flat = Quaternion.Euler(0f, eye.eulerAngles.y, 0f);
        var toss = eye.position + eye.forward * Mathf.Clamp(Mathf.Min(TossedTo, nearest - 0.15f), 0.3f, TossedTo);
        if (deck == null && s.boat != null && OnDeck(s.boat, toss))
        {
            deck = s.boat;
            point = toss;
        }
        if (deck != null)
        {
            var local = deck.transform.InverseTransformPoint(point);
            local.y = Sailor.Floor(deck.design) + (x.IsTorch ? Torches.Length * 0.5f - Torches.SunkIn : Flax.BundleThick * 0.45f);
            var turn = Quaternion.Inverse(deck.transform.rotation) * flat;
            float yaw = turn.eulerAngles.y;
            return new Put { goes = Goes.Aboard, boat = deck, local = Inside(deck.design, local), turn = x.IsTorch ? Torches.Upright(yaw) : Quaternion.Euler(0f, yaw, 0f), at = deck.transform.TransformPoint(local) };
        }
        if (x.IsTorch && nearest < float.MaxValue && normal.y > 0.6f && Sea.Instance != null && point.y > Sea.Instance.HeightAt(point) + 0.05f)
            return new Put { goes = Goes.Stands, slot = -1, at = point + Vector3.up * (Torches.Length * 0.5f - Torches.SunkIn), turn = Torches.Upright(eye.eulerAngles.y) };
        return new Put { goes = Goes.Falls, at = toss };
    }

    int TorchPlaceLooked(Sailor s, Transform eye)
    {
        if (!Torches.Placed) return -1;
        int best = -1;
        float angle = 25f;
        for (int i = 0; i < Torches.Places; i++)
        {
            if (TorchStandsIn(i, null)) continue;
            var to = Torches.PlaceAt(i) - eye.position;
            float a = Vector3.Angle(eye.forward, to);
            if (to.magnitude < s.reach + 1.5f && a < angle)
            {
                angle = a;
                best = i;
            }
        }
        return best;
    }

    static Boat MastLooked(Sailor s, Transform eye, SailCloth cloth)
    {
        Boat best = null;
        float angle = 30f;
        foreach (var b in FindObjectsByType<Boat>(FindObjectsSortMode.None))
        {
            if (!Fits(b, cloth)) continue;
            var to = b.MastFoot - eye.position;
            float a = Vector3.Angle(eye.forward, to);
            if (to.magnitude < s.reach + FitWithin && a < angle)
            {
                angle = a;
                best = b;
            }
        }
        return best;
    }

    static bool OnDeck(Boat b, Vector3 world)
    {
        var local = b.transform.InverseTransformPoint(world);
        float half = HullShape.HalfWidth(b.design, Mathf.Clamp(local.z, -b.design.length * 0.42f, b.design.length * 0.42f)) * (b.design.awash ? 0.9f : 0.6f);
        return Mathf.Abs(local.z) < b.design.length * 0.42f && Mathf.Abs(local.x) < half;
    }

    static Vector3 Inside(BoatDesign d, Vector3 local)
    {
        local.z = Mathf.Clamp(local.z, -d.length * 0.4f, d.length * 0.4f);
        float half = HullShape.HalfWidth(d, local.z) * (d.awash ? 0.85f : 0.55f);
        local.x = Mathf.Clamp(local.x, -half, half);
        return local;
    }

    void FlaxHands(Sailor s, Camera cam, bool keeper)
    {
        if (pointed)
        {
            s.LooseAt = null;
            s.LoosePuts = false;
            s.Reaching = false;
        }
        pointed = false;
        if (cam == null) return;
        var eye = cam.transform;
        for (int h = 0; h < 2; h++)
        {
            var x = mine[h];
            if (x == null || x.Part) continue;
            if (x.State != LooseState.Held)
            {
                mine[h] = null;
                continue;
            }
            var put = WhereItGoes(s, eye, x);
            if (!s.Down(h)) LetGo(h, put, keeper);
            else if (put.goes != Goes.Falls && !pointed)
            {
                s.LooseAt = put.at;
                s.LoosePuts = true;
                pointed = true;
            }
        }
        if (HeldPart != null || s.Carrying != 0 || s.HangingOn != null || s.Diving) return;
        int free = -1;
        for (int h = 1; h >= 0; h--) if (mine[h] == null && s.Holding[h] == null) free = h;
        if (free < 0) return;
        var target = Looked(s, eye, out var stand, out var at);
        if (target == null && stand == null) return;
        if (s.LookingAt != null && Vector3.Angle(eye.forward, s.LookingAt.transform.position - eye.position) <= Vector3.Angle(eye.forward, at - eye.position)) return;
        s.Reaching = true;
        if (!pointed)
        {
            s.LooseAt = at;
            s.LoosePuts = false;
        }
        pointed = true;
        for (int h = 0; h < 2; h++)
        {
            if (!s.Closed(h) || mine[h] != null || s.Holding[h] != null) continue;
            if (target != null) TakeInHand(target, h);
            else if (keeper)
            {
                var x = Pull(stand.Island, stand.Index, Me, h);
                if (x != null)
                {
                    x.Taken = GameClock.Time;
                    mine[h] = x;
                }
            }
            else NetWorld.Instance.PullRpc(stand.Island, stand.Index, h);
            break;
        }
    }

    void LetGo(int h, Put put, bool keeper)
    {
        var x = mine[h];
        mine[h] = null;
        if (keeper)
        {
            if (put.goes == Goes.Hangs) Hang(x);
            else if (put.goes == Goes.Stamps) Stamp(x, put.slot, put.local, put.yaw);
            else if (put.goes == Goes.Stands) Stand(x, put.slot, put.at, put.turn);
            else if (put.goes == Goes.Fits) Fit(x, put.boat);
            else if (put.goes == Goes.Aboard) PutAboard(x, put.boat, put.local, put.turn);
            else DropAt(x, put.at, x.transform.rotation, Vector3.zero);
            return;
        }
        if (put.goes == Goes.Hangs)
        {
            x.State = LooseState.Hung;
            NetWorld.Instance.HangRpc(x.Id);
        }
        else if (put.goes == Goes.Stamps)
        {
            x.State = LooseState.Free;
            x.transform.position = put.local;
            NetWorld.Instance.StampRpc(x.Id, put.slot, put.local, put.yaw);
        }
        else if (put.goes == Goes.Stands)
        {
            Stand(x, put.slot, put.at, put.turn);
            NetWorld.Instance.StandRpc(x.Id, put.slot, put.at, put.turn);
        }
        else if (put.goes == Goes.Fits && put.boat.TryGetComponent(out NetBoat mastOn) && mastOn.IsSpawned)
        {
            x.State = LooseState.Used;
            x.Taken = GameClock.Time;
            NetWorld.Instance.FitRpc(x.Id, mastOn);
        }
        else if (put.goes == Goes.Aboard && put.boat.TryGetComponent(out NetBoat net) && net.IsSpawned)
        {
            PutAboard(x, put.boat, put.local, put.turn);
            NetWorld.Instance.PutAboardRpc(x.Id, net, put.local, put.turn);
        }
        else
        {
            x.State = LooseState.Free;
            x.transform.position = put.at;
            NetWorld.Instance.DropRpc(x.Id, put.at, x.transform.rotation, Vector3.zero);
        }
    }

    public void Stamp(Loose x, int heap, Vector3 beside, float yaw)
    {
        if (x == null || !x.IsMould || x.State == LooseState.Used) return;
        if (Sandcastles.Instance != null) Sandcastles.Instance.Stamp(heap, yaw);
        DropAt(x, beside, Quaternion.Euler(0f, yaw, 0f), Vector3.zero);
    }

    Loose Looked(Sailor s, Transform eye, out FlaxStand stand, out Vector3 at)
    {
        stand = null;
        at = Vector3.zero;
        Loose best = null;
        float bestOff = TakeWithin;
        foreach (var x in All)
        {
            if (x == null || !x.OneHanded || !(x.State == LooseState.Free || x.State == LooseState.Aboard || x.State == LooseState.Hung || x.State == LooseState.Stood)) continue;
            var half = x.transform.forward * (x.Length * 0.5f);
            if (Toward(eye, x.transform.position - half, x.transform.position + half, s.reach + 1f, out var point, out float off) && off < bestOff)
            {
                bestOff = off;
                best = x;
                at = point;
            }
        }
        if (best != null || Flax.Hidden) return best;
        float bestAngle = 25f;
        foreach (var st in FlaxStand.All)
        {
            if (st.Left <= 0) continue;
            var to = st.Look - eye.position;
            float angle = Vector3.Angle(eye.forward, to);
            if (to.magnitude < s.reach + 1.5f && angle < bestAngle)
            {
                bestAngle = angle;
                stand = st;
                at = st.Look;
            }
        }
        return null;
    }

    static bool Toward(Transform eye, Vector3 a, Vector3 b, float reach, out Vector3 point, out float off)
    {
        var axis = b - a;
        float length = axis.magnitude;
        axis = length > 1e-4f ? axis / length : Vector3.forward;
        var w = eye.position - a;
        float d = Vector3.Dot(axis, eye.forward), e = Vector3.Dot(axis, w), f = Vector3.Dot(eye.forward, w);
        float under = 1f - d * d;
        float u = under > 1e-4f ? Mathf.Clamp((e - d * f) / under, 0f, length) : 0f;
        point = a + axis * u;
        float t = Vector3.Dot(point - eye.position, eye.forward);
        off = (eye.position + eye.forward * Mathf.Max(t, 0f) - point).magnitude;
        return t > 0f && t < reach;
    }

    public LooseShared Shared(Loose x)
    {
        bool aboard = x.State == LooseState.Aboard && x.On != null;
        ulong on = 0;
        if (aboard && x.On.TryGetComponent(out NetBoat net) && net.IsSpawned) on = net.NetworkObjectId + 1;
        return new LooseShared
        {
            id = x.Id, kind = (int)x.Kind, state = (int)x.State, who = x.Who, hand = x.Hand, slot = x.Slot, on = on,
            at = aboard ? x.transform.localPosition : x.transform.position, turn = aboard ? x.transform.localRotation : x.transform.rotation,
            flame = x.TryGetComponent(out Torch t) ? t.Flame : 0f,
        };
    }

    public void Follow(LooseShared sh)
    {
        var x = Find(sh.id);
        if (x == null)
        {
            if (!Made(sh.kind)) return;
            x = MakeThing((LooseKind)sh.kind, sh.id, sh.at, sh.turn);
            x.Body.isKinematic = true;
        }
        if (x.IsTorch && x.TryGetComponent(out Torch torch)) torch.Flame = sh.flame;
        var state = (LooseState)sh.state;
        if (x.OneHanded && x.State == LooseState.Used && state != LooseState.Used && GameClock.Time - x.Taken < 1.5f) return;
        if (x == mine[0] || x == mine[1])
        {
            if (state == LooseState.Held && sh.who == Me || GameClock.Time - x.Taken < 1.5f) return;
            Forget(x);
        }
        else if (state == LooseState.Held && sh.who == Me && x.OneHanded && sh.hand >= 0 && mine[sh.hand] == null && x.State != LooseState.Held)
        {
            x.State = LooseState.Held;
            x.Who = sh.who;
            x.Hand = sh.hand;
            x.Taken = GameClock.Time;
            if (x.Solid != null) x.Solid.enabled = false;
            mine[sh.hand] = x;
            return;
        }
        x.State = state;
        x.Who = sh.who;
        x.Hand = sh.hand;
        x.Slot = sh.slot;
        if (state == LooseState.Aboard)
        {
            Boat boat = null;
            var spawned = NetWorld.Instance != null ? NetWorld.Instance.NetworkManager.SpawnManager.SpawnedObjects : null;
            if (sh.on > 0 && spawned != null && spawned.TryGetValue(sh.on - 1, out var obj)) boat = obj.GetComponent<Boat>();
            if (boat == null) return;
            if (x.On != boat)
            {
                OffBoat(x);
                Settle(x);
                x.transform.SetParent(boat.transform, false);
                x.On = boat;
            }
            x.transform.localPosition = sh.at;
            x.transform.localRotation = sh.turn;
            return;
        }
        OffBoat(x);
        if (state == LooseState.Hung)
        {
            var rack = FlaxRack.Instance;
            Settle(x);
            if (rack != null && sh.slot >= 0) x.transform.SetPositionAndRotation(rack.SlotAt(sh.slot), rack.SlotTurn(sh.slot));
            return;
        }
        if (state == LooseState.Stood)
        {
            Settle(x);
            x.transform.SetPositionAndRotation(sh.at, sh.turn);
            return;
        }
        if (x.OneHanded && x.Solid != null) x.Solid.enabled = state == LooseState.Free;
        if (state != LooseState.Free) return;
        bool far = (sh.at - x.transform.position).sqrMagnitude > 9f;
        float k = far ? 1f : 1f - Mathf.Exp(-GameClock.Step * 14f);
        x.transform.SetPositionAndRotation(Vector3.Lerp(x.transform.position, sh.at, k), Quaternion.Slerp(x.transform.rotation, sh.turn, k));
    }

    public void FollowGone(HashSet<int> listed)
    {
        for (int i = All.Count - 1; i >= 0; i--)
        {
            var x = All[i];
            if (x != null && x.OneHanded && !listed.Contains(x.Id)) Remove(x);
        }
    }

    public List<LooseSaved> Save(Boat raft)
    {
        var saved = new List<LooseSaved>();
        foreach (var x in All)
        {
            if (x == null || !x.OneHanded) continue;
            bool aboard = x.State == LooseState.Aboard && x.On != null && x.On == raft;
            var state = aboard ? LooseState.Aboard : x.State == LooseState.Hung || x.State == LooseState.Stood ? x.State : LooseState.Free;
            saved.Add(new LooseSaved
            {
                kind = (int)x.Kind, state = (int)state, slot = state == LooseState.Hung || state == LooseState.Stood ? x.Slot : -1, moved = x.Moved,
                at = aboard ? x.transform.localPosition : x.transform.position, turn = aboard ? x.transform.localRotation : x.transform.rotation,
                flame = x.TryGetComponent(out Torch t) ? t.Flame : 0f,
            });
        }
        return saved;
    }

    public void Load(List<LooseSaved> saved, List<FlaxPull> pulls, Boat raft, bool torchesSaved = true, bool mouldsSaved = true)
    {
        if (!Keeper) return;
        for (int i = All.Count - 1; i >= 0; i--)
            if (All[i] != null && All[i].OneHanded && (torchesSaved || !All[i].IsTorch) && (mouldsSaved || !All[i].IsMould)) Remove(All[i]);
        Flax.Pulls.Clear();
        if (pulls != null) Flax.Pulls.AddRange(pulls);
        if (saved == null) return;
        foreach (var s in saved)
        {
            var kind = (LooseKind)s.kind;
            if (!Made(s.kind) || (kind == LooseKind.Torch && !torchesSaved) || (kind == LooseKind.Mould && !mouldsSaved)) continue;
            var x = MakeThing(kind, nextId++, s.at, s.turn);
            if (x.TryGetComponent(out Torch torch)) torch.Flame = Mathf.Clamp01(s.flame);
            if (s.state == (int)LooseState.Aboard && raft != null) PutAboard(x, raft, s.at, s.turn);
            else if (s.state == (int)LooseState.Stood && x.IsTorch)
            {
                Stand(x, s.slot, s.at, s.turn);
                x.Moved = s.moved;
            }
            else if (s.state == (int)LooseState.Hung && kind == LooseKind.Flax) Hang(x, s.slot);
            else if (s.state == (int)LooseState.Free && !s.moved) PlaceStill(x, s.at, s.turn);
            else DropAt(x, s.at, s.turn, Vector3.zero);
        }
    }
}
