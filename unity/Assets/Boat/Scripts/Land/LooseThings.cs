using System.Collections.Generic;
using UnityEngine;

// The keeper of the loose things (GLOSSARY: loose thing): the raft's logs and mast while it is being built (Castaway registers them and lays them), and bundles of flax and rolled sails anywhere. It finds the one looked at, takes it in a hand (a part of the raft in both, a bundle or a rolled sail in one), carries it, and lets it go: a part falls, or is laid at the raft's frame; a bundle or a sail falls, or lies on the deck it is let go over and rides with that boat (Boat.Cargo, weighed where it lies); a bundle hangs on the village's rack; a sail let go at a mast is fitted to it (Boat.Fit), the sail it had left rolled on the deck; a torch stands in its place on the dock's head or the rack by the fire, or in the ground, or upright on a deck, and burns by Torches' rules (B83); a mould let go looking at a mound stamps a castle on it and lies beside it (B99, Sandcastles). In a session the host keeps every thing and the others follow it (Net/NetWorld: LooseShared), each machine drawing a held thing in front of its holder. Castaway ticks it each frame. With Rule filled (-between-two) who has a thing and where it flies is the one rule's (Between/), asked and told there, and this keeps only its places (LooseThingsByRule). Each thing fades to nothing at a line set by its size (F51, SmallLevels.LineOf, SmallStandIns), aboard a boat too, apart from the boat's own stand-ins.
public partial class LooseThings : MonoBehaviour
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public const int FirstBundle = 100;
    public const float TakeWithin = 0.4f, TossedTo = 1.2f, StaleHeldFor = 1.5f;
    public const float RolledSailLength = LooseSizes.SailLong, RolledSailThick = LooseSizes.SailThick, OldSailMass = 10f, WovenSailMass = 15f, FitWithin = 1.5f;

    public static LooseThings Instance { get; private set; }

    public static bool Keeper => global::Shared.Keeper;
    public static int Me => global::Shared.Me;

    public readonly List<Loose> All = new();
    readonly Loose[] mine = new Loose[2];
    int nextId = FirstBundle;
    bool pointed, timberPointed;
    Loose hauling;
    readonly HashSet<int> landed = new();
    readonly Dictionary<int, float> stillSince = new();
    static readonly RaycastHit[] hits = new RaycastHit[16];

    public Loose InHand(int hand) => mine[hand];
    public static Loose InMyHand(int hand) => Instance != null ? Instance.mine[hand] : null;
    public Loose HeldPart => mine[0] != null && mine[0].Part ? mine[0] : null;
    public Loose Hauling => hauling;
    public bool Landed(int id) => landed.Contains(id);

    [System.NonSerialized] public FindsLying finds;

    void Awake()
    {
        Instance = this;
        finds = gameObject.AddComponent<FindsLying>();
    }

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

    readonly HashSet<int> heldOff = new();
    readonly Dictionary<int, Vector3> landUnder = new();

    bool HeldOffGround(Loose x)
    {
        var islands = Islands.Instance;
        if (islands == null) return false;
        var p = x.transform.position;
        var xz = new Vector2(p.x, p.z);
        if (islands.SolidAt(xz))
        {
            if (!heldOff.Contains(x.Id)) return false;
            if (!LayOnGround(x, islands)) return true;
            heldOff.Remove(x.Id);
            return false;
        }
        float ground = LandUnder(x.Id, xz, islands.seed);
        if (float.IsNaN(ground)) return false;
        if (heldOff.Add(x.Id))
        {
            if (!x.Body.isKinematic) x.Body.linearVelocity = x.Body.angularVelocity = Vector3.zero;
            var at = new Vector3(p.x, ground + RestingRadius(x), p.z);
            x.transform.position = at;
            x.Body.position = at;
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "LOOSE {0} {1} held at {2}: its island has no ground here yet", x.Kind, x.Id, Said(at)));
        }
        return true;
    }

    float LandUnder(int id, Vector2 xz, int seed)
    {
        if (landUnder.TryGetValue(id, out var known) && (new Vector2(known.x, known.y) - xz).sqrMagnitude < 1f) return known.z;
        var plan = Strewn.On(seed, xz);
        float h = plan != null ? plan.Height(xz) : float.NaN;
        float ground = h > Haul.Ashore ? h : float.NaN;
        landUnder[id] = new Vector3(xz.x, xz.y, ground);
        return ground;
    }

    static float RestingRadius(Loose x) => x.TryGetComponent(out Flotsam f) ? f.radius : 0.1f;

    bool LayOnGround(Loose x, Islands islands)
    {
        var p = x.transform.position;
        var hits = Physics.RaycastAll(p + Vector3.up * 30f, Vector3.down, 80f, ~0, QueryTriggerInteraction.Ignore);
        float best = float.NegativeInfinity;
        foreach (var h in hits)
            if (islands.IsGround(h.collider) && h.point.y > best) best = h.point.y;
        if (float.IsNegativeInfinity(best)) return false;
        PlaceStill(x, new Vector3(p.x, best + RestingRadius(x), p.z), x.transform.rotation);
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "LOOSE {0} {1} laid on its island's ground at {2}", x.Kind, x.Id, Said(x.transform.position)));
        return true;
    }

    void Rests(Loose x)
    {
        var sea = theSea;
        bool still = x.Moved && !x.Body.isKinematic && x.Body.linearVelocity.sqrMagnitude < Haul.StillBelow * Haul.StillBelow && sea.Here && x.transform.position.y > sea.HeightAt(x.transform.position) + Haul.Ashore;
        if (!still)
        {
            stillSince.Remove(x.Id);
            return;
        }
        if (!stillSince.TryGetValue(x.Id, out float since))
        {
            stillSince[x.Id] = GameClock.Time;
            return;
        }
        if (GameClock.Time - since < Haul.StillFor) return;
        stillSince.Remove(x.Id);
        x.Moved = false;
        x.Body.isKinematic = true;
    }

    float Waiting(Loose x, Camera cam)
    {
        if (x.Slot < 0 || cam == null) return 1f;
        int other = x.Who == Me ? x.Slot : x.Who;
        if (!HolderAt(Me, cam, out var mine) || !HolderAt(other, cam, out var theirs)) return 1f;
        var ahead = Vector3.ProjectOnPlane(cam.transform.forward, Vector3.up);
        return Haul.Waits((mine - theirs).magnitude, Vector3.Dot(theirs - mine, ahead) < 0f);
    }

    void LandedTimber(Loose x)
    {
        if (landed.Contains(x.Id) || x.Body.isKinematic || x.Body.linearVelocity.sqrMagnitude > 0.04f) return;
        var village = Village.Instance;
        var sea = theSea;
        if (village == null || !sea.Here) return;
        var p = x.transform.position;
        if (!Haul.AtTheVillage(p, village.Hearth, sea.HeightAt(p))) return;
        landed.Add(x.Id);
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "TIMBER {0} landed at the village at {1}, {2:0} m from its fire, at {3:0.0} s of the world's clock", x.Id, Said(p), Vector3.Distance(p, village.Hearth), GameClock.World));
    }

    public void Remove(Loose x)
    {
        if (x == null) return;
        for (int h = 0; h < 2; h++) if (mine[h] == x) mine[h] = null;
        if (!LandFaces.Gone(x.On)) x.On.Cargo.Remove(x);
        All.Remove(x);
        Destroy(x.gameObject);
    }

    public void TakeBy(int id, int who, int hand)
    {
        var x = Find(id);
        if (x == null) return;
        bool free = x.State == LooseState.Free || (x.OneHanded && (x.State == LooseState.Aboard || x.State == LooseState.Hung || x.State == LooseState.Stood));
        if (!free || x.Pinned) return;
        LampFallsFrom(x);
        OffBoat(x);
        x.OnTheWall = null;
        x.State = LooseState.Held;
        x.Who = who;
        x.Hand = hand;
        x.Slot = -1;
        if (x.Solid != null && x.OneHanded) x.Solid.enabled = false;
    }

    public void DropAt(Loose x, Vector3 at, Quaternion turn, Vector3 going)
    {
        if (x == null || x.State == LooseState.Used) return;
        x.OnTheWall = null;
        heldOff.Remove(x.Id);
        OffBoat(x);
        if (x.IsTimber) Untow(x);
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

    public void PutAboard(Loose x, ILandBoat boat, Vector3 local, Quaternion turn)
    {
        if (x == null || LandFaces.Gone(boat) || x.State == LooseState.Used) return;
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
        if (!StandAt(island, stand, out var look, out var turn) || Flax.Left(island, stand) <= 0) return null;
        Flax.Pulls.Add(new FlaxPull { island = island, stand = stand, at = GameClock.World });
        var x = MakeBundle(nextId++, look, turn);
        x.State = LooseState.Held;
        x.Who = who;
        x.Hand = hand;
        if (x.Solid != null) x.Solid.enabled = false;
        x.Body.isKinematic = true;
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "FLAX pulled bundle {0} from stand {1} at {2:0.0} s of the world's clock by player {3}, {4} left", x.Id, stand, GameClock.World, who, Flax.Left(island, stand)));
        return x;
    }

    static bool StandAt(long island, int stand, out Vector3 look, out Quaternion turn)
    {
        foreach (var st in FlaxStand.All)
            if (st.Island == island && st.Index == stand)
            {
                look = st.Look;
                turn = st.transform.rotation;
                return true;
            }
        look = Vector3.zero;
        turn = Quaternion.identity;
        var islands = Islands.Instance;
        if (islands == null || stand < 0) return false;
        var centre = new Vector2((int)(island >> 32), (int)(island & 0xFFFFFFFFL));
        var near = new List<IslandPlan>();
        IslandPlan.Near(islands.seed, centre, 50f, near);
        foreach (var plan in near)
        {
            if (Flax.Island(plan) != island) continue;
            var stands = Flax.Stands(plan);
            if (stand >= stands.Count) return false;
            look = stands[stand] + Vector3.up * (0.9f * FlaxStand.Height(Flax.Left(island, stand)) - 0.05f);
            turn = Quaternion.Euler(0f, Seeded.Unit((int)island, stand) * 360f, 0f);
            return true;
        }
        return false;
    }

    public void PlaceStill(Loose x, Vector3 at, Quaternion turn)
    {
        x.State = LooseState.Free;
        x.Moved = false;
        x.transform.SetPositionAndRotation(at, turn);
        x.Body.isKinematic = true;
        x.Body.position = at;
        x.Body.rotation = turn;
    }

    public void LieStill(Loose x, Vector3 at, Quaternion turn)
    {
        if (x == null || x.State != LooseState.Free) return;
        x.Body.interpolation = RigidbodyInterpolation.None;
        PlaceStill(x, at, turn);
    }

    public void LaidByTheSea(Loose x, Vector3 at, float yaw)
    {
        var turn = Quaternion.Euler(0f, yaw, 0f);
        LieStill(x, at + Vector3.up * (Lies(x) + 0.03f), x.Kind == LooseKind.Log ? turn * Quaternion.Euler(90f, 0f, 0f) : turn);
    }

    public void LetGoOfAll()
    {
        mine[0] = mine[1] = null;
    }

    public const int TheNewMast = -1;

    public static System.Action<int, Vector3> CameAshore;
    public static System.Func<Vector3, bool> SpokenFor;

    public void WashAshore(int who, Vector3 cameTo)
    {
        CameAshore?.Invoke(who, cameTo);
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        var held = new List<Loose>();
        foreach (var x in All)
            if (x != null && x.State == LooseState.Held && x.IsTimber && (x.Who == who || x.Slot == who)) ReleaseTimberBy(x, who);
        if (who == Me) hauling = null;
        foreach (var x in All)
            if (x != null && x.State == LooseState.Held && x.Who == who && !x.IsTimber) held.Add(x);
        held.Sort((a, b) => a.Id.CompareTo(b.Id));
        var mast = VillageMast.Instance;
        bool mastHeld = mast != null && mast.State == 2 + who;
        if (who == Me)
        {
            LetGoOfAll();
            if (mastHeld) mast.Release();
        }
        var list = new List<Strewn.Held>();
        foreach (var x in held) list.Add(new Strewn.Held { id = x.Id, needed = x.Part || x.IsRaftStep });
        if (mastHeld) list.Add(new Strewn.Held { id = TheNewMast, needed = true });
        var xz = new Vector2(cameTo.x, cameTo.z);
        int seed = WashUp.Seed;
        var plan = Strewn.On(seed, xz);
        if (list.Count == 0 || plan == null)
        {
            foreach (var x in held) DropAt(x, cameTo + Vector3.up * 0.5f, x.transform.rotation, Vector3.zero);
            Debug.Log(string.Format(inv, "WASHUP player {0} held {1} things; none strewn{2}", who, list.Count, held.Count > 0 ? ", dropped where they came to" : ""));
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
        var sea = theSea;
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
                kept[i], kind, at.x, at.z, at.y, place.fromCameTo, at.y - (sea.Here ? sea.HeightAt(at) : 0f), place.onSand ? string.Format(inv, "on sand ({0:0.00})", place.sand) : "beside where come to (no sand near)"));
        }
    }

    static float Lies(Loose x) => x.Kind switch
    {
        LooseKind.Log => x.transform.lossyScale.x * 0.5f,
        LooseKind.Mast => 0.13f,
        LooseKind.Flax => Flax.BundleThick * 0.4f,
        LooseKind.Torch => Torches.HeadThick * 0.5f,
        LooseKind.LidLamp => LidLampShape.High * 0.5f,
        LooseKind.Mould => Moulds.Height * 0.5f,
        LooseKind.Resin => Haul.ResinSize * 0.375f,
        LooseKind.Fish => Haul.FishThick * 0.4f,
        LooseKind.Timber => Haul.TimberRadius,
        LooseKind.Coconut => CarriedParts.NutSize * 0.44f,
        LooseKind.Parcel => CarriedParts.ParcelHigh * 0.5f,
        LooseKind.RaftMat => CarriedParts.MatThick * 0.5f,
        LooseKind.RackPoles or LooseKind.ShelterRoll => CarriedParts.BundleThick * 0.4f,
        LooseKind.Cloth => CarriedParts.ClothThick * 0.5f,
        LooseKind.Lamp => FirstLamp.High * 0.4f,
        LooseKind.BlueKite => CarriedParts.ReelThick * 0.5f,
        LooseKind.SaltCake => CarriedParts.SaltHigh * 0.5f,
        >= LooseKind.Hat and <= LooseKind.IceTusk => HomeFinds.Lies(x.Kind),
        LooseKind.MarkPole => LeadingMarks.PoleThick * 0.5f,
        LooseKind.MarkStone => LeadingMarks.StoneHigh * 0.5f,
        LooseKind.Bucket or LooseKind.Basket or LooseKind.Egg => Pails.Lies(x.Kind),
        >= LooseKind.MarusSail and <= LooseKind.KnottedWay => FoundThings.Size(x.Kind).thick * 0.5f,
        _ => RolledSailThick * 0.5f,
    };

    void OffBoat(Loose x)
    {
        if (LandFaces.Gone(x.On)) return;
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

    public int Count(LooseKind kind, LooseState state, ILandBoat on = null)
    {
        int n = 0;
        foreach (var x in All)
            if (x != null && x.Kind == kind && x.State == state && (LandFaces.Gone(on) || x.On == on)) n++;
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
        x.OnTheWall = null;
        x.State = LooseState.Held;
        x.Who = Me;
        x.Hand = hand;
        x.Taken = GameClock.Time;
        x.LayAt = (x.transform.position, x.transform.rotation);
        if (hand < 0) mine[0] = mine[1] = x;
        else mine[hand] = x;
    }

    public void TakeInHand(Loose x, int hand)
    {
        if (Rule != null)
        {
            Rule.Take(x, hand);
            return;
        }
        if (Keeper) LampFallsFrom(x);
        OffBoat(x);
        if (x.Solid != null) x.Solid.enabled = false;
        x.Slot = -1;
        TakeLocally(x, hand);
        if (!Keeper) Shared.Send.Take(x.Id, hand);
    }

    public void Tick(bool building)
    {
        var s = LandCrew.Mine;
        var cam = Camera.main;
        bool keeper = Keeper;
        if (keeper) Flax.Prune();
        if (keeper) OutOfTheRisen();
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
            if (x.State == LooseState.Thrown || Rule != null && x.IsTimber && x.State == LooseState.Held) continue;
            if (x.IsTimber)
            {
                if (x.State == LooseState.Held) PoseTimber(x, keeper, cam);
                else
                {
                    bool lies = !keeper || (x.State == LooseState.Free && !x.Moved);
                    if (x.Body.isKinematic != lies) x.Body.isKinematic = lies;
                    if (keeper && x.State == LooseState.Free)
                    {
                        LandedTimber(x);
                        Rests(x);
                    }
                }
                continue;
            }
            if (x.State == LooseState.Free)
            {
                bool held = keeper && x.Moved && HeldOffGround(x);
                bool still = !keeper || !x.Moved || held;
                if (x.Body.isKinematic != still) x.Body.isKinematic = still;
                if (keeper && x.Moved && !held) Rests(x);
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
            IShared holder = null;
            foreach (var other in Crews.Shared)
                if (Crews.Alive(other) && !other.IsOwner && other.Who == x.Who) holder = other;
            if (holder != null) Carry(x, holder.Eyes, Quaternion.Euler(0f, holder.LookYaw + (x.OneHanded && holder.Deck != null ? Heading(holder.Deck) : 0f), 0f));
            else if (keeper && Rule == null) DropAt(x, x.transform.position, x.transform.rotation, Vector3.zero);
        }
        if (keeper) FireAndWater();
        if (s == null) return;
        if (Rule != null) HandsByRule(s, cam, keeper, building);
        else
        {
            if (building) PartHands(s, cam, keeper);
            TimberHands(s, cam, keeper);
            FlaxHands(s, cam, keeper);
        }
        Ladens(s, cam);
    }

    void Ladens(ILandCrew s, Camera cam)
    {
        for (int h = 0; h < 2; h++) s.Laden[h] = mine[h] != null && mine[h].OneHanded;
        if (cam != null) LidLamps.Hands(this, s, cam.transform);
    }

    void FireAndWater()
    {
        Burn();
        if (!theSea.Here) return;
        foreach (var x in All)
            if (x != null && x.IsParcel && !x.Wet) x.Wet = x.transform.position.y < theSea.HeightAt(x.transform.position);
    }

    static bool OnTheMove(Loose x) => x != null && (x.State is LooseState.Held or LooseState.Thrown);

    void Burn()
    {
        if (Torch.All.Count == 0) return;
        var village = Village.Instance;
        var sky = theSky;
        var sea = theSea;
        bool fireLit = village != null && village.Lit;
        var hearth = village != null ? village.Hearth : Vector3.zero;
        float hour = sky.Here ? sky.Hour : 12f;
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
            if (t.Flame > 0f && sea.Here && !SwumPlace.DryAt(head) && Torches.Drowned(head.y, sea.HeightAt(head)))
            {
                t.Flame = 0f;
                Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "TORCH {0} out in the water at {1:0.0} s of the world's clock ({2})", x.Id, GameClock.World, x.State));
                continue;
            }
            if (t.Flame > 0f && (x.OnTheWall == null || x.Slot != WallRests.Slot))
            {
                if (sky.Here && GameClock.Now >= t.RainNext)
                {
                    t.RainNext = GameClock.Now + Torches.RainLooks;
                    var l = sky.WeatherAt(new Vector2(head.x, head.z));
                    t.Rain = Mathf.Max(FallingWaterStep.WetAt(head), Mathf.Max(l.Rain, l.rainSheet));
                }
                t.Flame = Torches.Rained(t.Flame, t.Rain, GameClock.Step);
                if (t.Flame <= 0f) Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "TORCH {0} died in the rain ({1:0.00}) at {2:0.0} s of the world's clock", x.Id, t.Rain, GameClock.World));
            }
            if (t.Flame >= 1f) continue;
            bool lit = fireLit && Torches.Near(head, hearth, Torches.FireWithin);
            for (int k = 0; !lit && k < Torch.All.Count; k++)
            {
                var other = Torch.All[k];
                lit = other != t && other.Flame >= Torches.LightsFrom && (OnTheMove(x) || OnTheMove(other.Thing)) && Torches.Near(head, other.Head, Torches.TorchWithin);
            }
            if (!lit) continue;
            t.Flame = 1f;
            if (was <= 0f) Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "TORCH {0} lit at {1} at {2:0.0} s of the world's clock", x.Id, fireLit && Torches.Near(head, hearth, Torches.FireWithin) ? "the village's fire" : "another torch", GameClock.World));
        }
    }
}
