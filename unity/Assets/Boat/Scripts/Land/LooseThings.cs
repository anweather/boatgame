using System.Collections.Generic;
using UnityEngine;

// The keeper of the loose things (GLOSSARY: loose thing): the raft's logs and mast while it is being built (Castaway registers them and lays them), and bundles of flax and rolled sails anywhere. It finds the one looked at, takes it in a hand (a part of the raft in both, a bundle or a rolled sail in one), carries it, and lets it go: a part falls, or is laid at the raft's frame; a bundle or a sail falls, or lies on the deck it is let go over and rides with that boat (Boat.Cargo, weighed where it lies); a bundle hangs on the village's rack; a sail let go at a mast is fitted to it (Boat.Fit), the sail it had left rolled on the deck; a torch stands in its place on the dock's head or the rack by the fire, or in the ground, or upright on a deck, and burns by Torches' rules (B83); a mould let go looking at a mound stamps a castle on it and lies beside it (B99, Sandcastles). In a session the host keeps every thing and the others follow it (Net/NetWorld: LooseShared), each machine drawing a held thing in front of its holder. Castaway ticks it each frame. Each thing fades to nothing at a line set by its size (F51, SmallLevels.LineOf, SmallStandIns), aboard a boat too, apart from the boat's own stand-ins.
public struct LooseShared : System.IEquatable<LooseShared>
{
    public int id, kind, state, who, hand, slot;
    public ulong on;
    public Vector3 at;
    public Quaternion turn;
    public float flame;

    public bool Equals(LooseShared o) => id == o.id && kind == o.kind && state == o.state && who == o.who && hand == o.hand && slot == o.slot && on == o.on && at == o.at && turn == o.turn && flame == o.flame;
}

public class LooseThings : MonoBehaviour
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public const int FirstBundle = 100;
    public const float TakeWithin = 0.4f, TossedTo = 1.2f, StaleHeldFor = 1.5f;
    public const float RolledSailLength = 1.6f, RolledSailThick = 0.24f, OldSailMass = 10f, WovenSailMass = 15f, FitWithin = 1.5f;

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
    public Loose HeldPart => mine[0] != null && mine[0].Part ? mine[0] : null;
    public Loose Hauling => hauling;
    public bool Landed(int id) => landed.Contains(id);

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
        FadeBySize(t.gameObject);
        return x;
    }

    public static float SizeOf(GameObject thing)
    {
        var drawn = thing.GetComponentsInChildren<MeshRenderer>();
        if (drawn.Length == 0) return 0f;
        var b = drawn[0].bounds;
        foreach (var r in drawn) b.Encapsulate(r.bounds);
        return Mathf.Max(b.size.x, Mathf.Max(b.size.y, b.size.z));
    }

    static void FadeBySize(GameObject thing)
    {
        var drawn = thing.GetComponentsInChildren<MeshRenderer>();
        if (drawn.Length == 0) return;
        float size = SizeOf(thing);
        SmallStandIns.Fade(thing, System.Array.ConvertAll<MeshRenderer, Renderer>(drawn, r => r), size, SmallLevels.LineOf(size));
    }

    static bool KitDrawn(Transform thing, System.Func<Transform, Transform> draw)
    {
        if (!LandFaces.Filled) return false;
        var look = new GameObject("Look").transform;
        look.SetParent(thing, false);
        var s = thing.localScale;
        look.localScale = new Vector3(1f / s.x, 1f / s.y, 1f / s.z);
        if (draw(look) != null) return true;
        DestroyImmediate(look.gameObject);
        return false;
    }

    static MeshRenderer Bare(Transform thing, PrimitiveType shape, string name, Vector3 scale, Quaternion turn)
    {
        var go = GameObject.CreatePrimitive(shape);
        go.name = name;
        DestroyImmediate(go.GetComponent<Collider>());
        go.transform.SetParent(thing, false);
        go.transform.localRotation = turn;
        go.transform.localScale = scale;
        return go.GetComponent<MeshRenderer>();
    }

    public Loose MakeBundle(int id, Vector3 at, Quaternion turn)
    {
        var go = new GameObject("Bundle of flax");
        go.transform.SetPositionAndRotation(at, turn);
        go.transform.localScale = new Vector3(Flax.BundleThick, Flax.BundleThick * 0.8f, Flax.BundleLength);
        go.AddComponent<BoxCollider>();
        if (!KitDrawn(go.transform, look => LandFaces.Boats.FlaxBundle(look, Flax.BundleThick, Flax.BundleThick * 0.8f, Flax.BundleLength)))
        {
            var leaf = BuildingKit.Of(KitLook.Flax) ?? (Islands.Instance != null ? Islands.Instance.palmLeaf : null);
            var bundle = Bare(go.transform, PrimitiveType.Cube, "Bundle", Vector3.one, Quaternion.identity);
            if (leaf != null) bundle.sharedMaterial = leaf;
        }
        var x = Add(go.transform, LooseKind.Flax, Flax.BundleMass, Flax.BundleThick * 0.5f, id);
        x.Moved = true;
        nextId = Mathf.Max(nextId, id + 1);
        return x;
    }

    public Loose MakeNew(LooseKind kind, Vector3 at, Quaternion turn) => MakeThing(kind, nextId++, at, turn);

    public Loose MakeThing(LooseKind kind, int id, Vector3 at, Quaternion turn) => kind == LooseKind.Flax ? MakeBundle(id, at, turn) : kind == LooseKind.Torch ? MakeTorch(id, at, turn) : kind == LooseKind.Mould ? MakeMould(id, at, turn) : kind == LooseKind.Timber ? MakeTimber(id, at, turn) : kind == LooseKind.Resin ? MakeResin(id, at, turn) : kind == LooseKind.Fish ? MakeFish(id, at, turn) : kind is LooseKind.Hook or LooseKind.Oar ? MakePole(kind, id, at, turn) : MakeSail(kind, id, at, turn);

    public static bool Made(int kind) => kind == (int)LooseKind.Flax || kind == (int)LooseKind.OldSail || kind == (int)LooseKind.WovenSail || kind == (int)LooseKind.Torch || kind == (int)LooseKind.Mould || kind == (int)LooseKind.Timber || kind == (int)LooseKind.Resin || kind == (int)LooseKind.Fish || kind == (int)LooseKind.Hook || kind == (int)LooseKind.Oar;

    static Material Wood()
    {
        if (BuildingKit.Of(KitLook.Log) is { } log) return log;
        var cast = Castaway.Instance;
        var village = Village.Instance;
        return cast != null && cast.bark != null ? cast.bark : village != null ? village.bark : null;
    }

    public Loose MakeTimber(int id, Vector3 at, Quaternion turn)
    {
        var go = new GameObject("Timber log");
        go.transform.SetPositionAndRotation(at, turn);
        var solid = go.AddComponent<CapsuleCollider>();
        solid.direction = 2;
        solid.radius = Haul.TimberRadius;
        solid.height = Haul.TimberLength;
        if (!KitDrawn(go.transform, look => LandFaces.Boats.WreckLog(look, Haul.TimberRadius * 2f, Haul.TimberLength)))
        {
            var trunk = Bare(go.transform, PrimitiveType.Cylinder, "Trunk", new Vector3(Haul.TimberRadius * 2f, Haul.TimberLength * 0.5f, Haul.TimberRadius * 2f), Quaternion.Euler(90f, 0f, 0f));
            var wood = Wood();
            if (wood != null) trunk.sharedMaterial = wood;
        }
        var x = Add(go.transform, LooseKind.Timber, Haul.TimberMass, Haul.TimberRadius, id);
        x.Body.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
        x.Body.isKinematic = true;
        x.Slot = -1;
        nextId = Mathf.Max(nextId, id + 1);
        return x;
    }

    public void MakeTimbers(int seed)
    {
        var plan = IslandPlan.Forest(seed);
        var lying = Haul.Timber(plan, ForestTrees.Windfalls(plan));
        for (int i = 0; i < lying.Count; i++)
        {
            int id = Haul.FirstTimber + i;
            if (Find(id) != null) continue;
            var turn = Quaternion.LookRotation(lying[i].along, Vector3.up);
            var x = MakeTimber(id, lying[i].middle, turn);
            PlaceStill(x, lying[i].middle, turn);
        }
        nextId = Mathf.Max(nextId, FirstBundle);
    }

    static readonly Color Amber = new(0.78f, 0.45f, 0.08f);

    public Loose MakeFish(int id, Vector3 at, Quaternion turn)
    {
        var go = new GameObject("Fish");
        go.transform.SetPositionAndRotation(at, turn);
        go.AddComponent<CapsuleCollider>().direction = 2;
        var c = go.GetComponent<CapsuleCollider>();
        c.height = Haul.FishLength;
        c.radius = Haul.FishThick * 0.4f;
        var body = Bare(go.transform, PrimitiveType.Sphere, "Body", new Vector3(Haul.FishThick * 0.55f, Haul.FishThick, Haul.FishLength * 0.8f), Quaternion.identity);
        body.sharedMaterial = BuildingKit.Of(KitLook.Fish);
        var tail = Bare(go.transform, PrimitiveType.Cube, "Tail", new Vector3(0.01f, Haul.FishThick * 0.9f, Haul.FishThick * 0.6f), Quaternion.Euler(45f, 0f, 0f));
        tail.transform.localPosition = new Vector3(0f, 0f, -Haul.FishLength * 0.45f);
        tail.sharedMaterial = BuildingKit.Of(KitLook.Fish);
        var x = Add(go.transform, LooseKind.Fish, Haul.FishMass, Haul.FishThick * 0.5f, id);
        x.Moved = true;
        nextId = Mathf.Max(nextId, id + 1);
        return x;
    }

    public Loose MakePole(LooseKind kind, int id, Vector3 at, Quaternion turn)
    {
        var pole = Poles.Of(kind);
        var go = new GameObject(kind == LooseKind.Oar ? "Oar" : "Boat hook");
        go.transform.SetPositionAndRotation(at, turn);
        var solid = go.AddComponent<CapsuleCollider>();
        solid.direction = 2;
        solid.radius = Poles.Thick * 0.5f;
        solid.height = pole.length;
        var shaft = Bare(go.transform, PrimitiveType.Cylinder, "Shaft", new Vector3(Poles.Thick, pole.length * 0.5f, Poles.Thick), Quaternion.Euler(90f, 0f, 0f));
        shaft.sharedMaterial = BuildingKit.Of(KitLook.Pole);
        float tip = pole.length * 0.5f;
        if (kind == LooseKind.Oar)
        {
            var blade = Bare(go.transform, PrimitiveType.Cube, "Blade", new Vector3(0.16f, 0.025f, 0.7f), Quaternion.identity);
            blade.transform.localPosition = new Vector3(0f, 0f, tip - 0.35f);
            blade.sharedMaterial = BuildingKit.Of(KitLook.Pole);
        }
        else
        {
            var spike = Bare(go.transform, PrimitiveType.Cylinder, "Spike", new Vector3(0.025f, 0.09f, 0.025f), Quaternion.Euler(90f, 0f, 0f));
            spike.transform.localPosition = new Vector3(0f, 0f, tip + 0.06f);
            spike.sharedMaterial = BuildingKit.Of(KitLook.Opening);
            var hook = Bare(go.transform, PrimitiveType.Cylinder, "Hook", new Vector3(0.022f, 0.07f, 0.022f), Quaternion.Euler(-40f, 0f, 0f));
            hook.transform.localPosition = new Vector3(0f, 0.05f, tip - 0.02f);
            hook.sharedMaterial = BuildingKit.Of(KitLook.Opening);
        }
        var x = Add(go.transform, kind, pole.mass, Poles.Thick * 0.5f, id);
        nextId = Mathf.Max(nextId, id + 1);
        return x;
    }

    public void MakePoles()
    {
        if (!Poles.Placed) return;
        for (int i = 0; i < Poles.Places; i++)
        {
            int id = Poles.FirstId + i;
            if (Find(id) != null) continue;
            var x = MakeThing(Poles.KindAt(i), id, Poles.PlaceAt(i), Poles.PlaceTurn(i));
            x.Body.isKinematic = true;
            x.Moved = false;
        }
    }

    public Loose MakeResin(int id, Vector3 at, Quaternion turn)
    {
        var go = new GameObject("Lump of resin");
        go.transform.SetPositionAndRotation(at, turn);
        go.transform.localScale = new Vector3(Haul.ResinSize, Haul.ResinSize * 0.75f, Haul.ResinSize);
        go.AddComponent<BoxCollider>().size = Vector3.one * 0.8f;
        if (!KitDrawn(go.transform, look => LandFaces.Boats.ResinLump(look, Haul.ResinSize)))
        {
            var drawn = Bare(go.transform, PrimitiveType.Sphere, "Lump", Vector3.one, Quaternion.identity);
            var resin = BuildingKit.Of(KitLook.Resin);
            if (resin != null) drawn.sharedMaterial = resin;
            else
            {
                var wood = Wood();
                if (wood != null) drawn.sharedMaterial = wood;
                drawn.material.color = Amber;
            }
        }
        var x = Add(go.transform, LooseKind.Resin, Haul.ResinMass, Haul.ResinSize * 0.5f, id);
        x.Moved = true;
        nextId = Mathf.Max(nextId, id + 1);
        return x;
    }

    public Loose Gather(long island, int tree, Vector3 at, int who, int hand)
    {
        int stand = Haul.ResinStand(tree);
        if (Flax.Left(island, stand) <= 0) return null;
        Flax.Pulls.Add(new FlaxPull { island = island, stand = stand, at = GameClock.World });
        var x = MakeResin(nextId++, at, Quaternion.identity);
        x.State = LooseState.Held;
        x.Who = who;
        x.Hand = hand;
        if (x.Solid != null) x.Solid.enabled = false;
        x.Body.isKinematic = true;
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "RESIN gathered lump {0} from resin tree {1} at {2:0.0} s of the world's clock by player {3}, {4} left", x.Id, tree, GameClock.World, who, Flax.Left(island, stand)));
        return x;
    }

    static int NearEnd(Loose x, Vector3 from) => Vector3.Dot(from - x.transform.position, x.transform.forward) >= 0f ? 1 : 0;

    static Vector3 End(Loose x, int end) => x.transform.position + x.transform.forward * ((end == 1 ? 0.5f : -0.5f) * Haul.TimberLength);

    static string Said(Vector3 p) => string.Format(System.Globalization.CultureInfo.InvariantCulture, "({0:0.0}, {1:0.0}, {2:0.0})", p.x, p.y, p.z);

    public void TakeTimberBy(Loose x, int who, Vector3 from)
    {
        if (x == null || !x.IsTimber) return;
        if (x.State == LooseState.Held)
        {
            if (x.Who == who || x.Slot >= 0) return;
            x.Slot = who;
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "TIMBER {0} lifted at {1} by players {2} and {3} at {4:0.0} s of the world's clock", x.Id, Said(x.transform.position), x.Who, who, GameClock.World));
            return;
        }
        if (x.State != LooseState.Free && x.State != LooseState.Towed) return;
        bool wasTowed = x.State == LooseState.Towed;
        Untow(x);
        x.State = LooseState.Held;
        x.Who = who;
        x.Slot = -1;
        x.Hand = NearEnd(x, from);
        x.Moved = true;
        x.Taken = GameClock.Time;
        if (x.Solid != null) x.Solid.enabled = false;
        x.Body.isKinematic = true;
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "TIMBER {0} taken at {1} by player {2}{3} at {4:0.0} s of the world's clock", x.Id, Said(x.transform.position), who, wasTowed ? ", cast off the tow" : "", GameClock.World));
    }

    public void ReleaseTimberBy(Loose x, int who)
    {
        if (x == null || !x.IsTimber || x.State != LooseState.Held) return;
        if (x.Slot == who)
        {
            x.Slot = -1;
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "TIMBER {0} let go by player {1}; player {2} drags it", x.Id, who, x.Who));
            return;
        }
        if (x.Who != who) return;
        if (x.Slot >= 0)
        {
            x.Who = x.Slot;
            x.Slot = -1;
            x.Hand = 1 - x.Hand;
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "TIMBER {0} let go by player {1}; player {2} drags it", x.Id, who, x.Who));
            return;
        }
        float lift = 0f;
        for (int end = 0; end < 2; end++)
        {
            var e = End(x, end);
            lift = Mathf.Max(lift, Surface(e) - e.y);
        }
        DropAt(x, x.transform.position + Vector3.up * (lift + 0.05f), x.transform.rotation, Vector3.zero);
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "TIMBER {0} let go at {1} by player {2} at {3:0.0} s of the world's clock", x.Id, Said(x.transform.position), who, GameClock.World));
    }

    public void TowBy(Loose x, ILandBoat boat)
    {
        if (x == null || !x.IsTimber || LandFaces.Gone(boat) || x.State != LooseState.Free) return;
        x.State = LooseState.Towed;
        x.Moved = true;
        x.Slot = -1;
        if (x.Solid != null) x.Solid.enabled = true;
        x.Body.isKinematic = false;
        var tow = x.GetComponent<Tow>();
        if (tow == null) tow = x.gameObject.AddComponent<Tow>();
        tow.Tie(boat, NearEnd(x, boat.transform.TransformPoint(new Vector3(0f, 0f, -boat.design.length * 0.5f))));
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "TIMBER {0} tied astern of the {1} at {2} at {3:0.0} s of the world's clock", x.Id, boat.design.name, Said(x.transform.position), GameClock.World));
    }

    static void Untow(Loose x)
    {
        if (x.TryGetComponent(out Tow tow)) Destroy(tow);
    }

    static ILandBoat SpawnedBoat(ulong id)
    {
        foreach (var b in LandFaces.BoatsHere)
            if (!LandFaces.Gone(b) && b.Shared is { IsSpawned: true } s && s.Id == id) return b;
        return null;
    }

    public static ILandBoat TowedBy(Loose x) => x != null && x.State == LooseState.Towed && x.TryGetComponent(out Tow tow) ? tow.Boat : null;

    bool HolderAt(int who, Camera cam, out Vector3 hands)
    {
        hands = Vector3.zero;
        var s = LandCrew.Mine;
        if (who == Me && s != null && cam != null)
        {
            hands = Haul.Hands(cam.transform.position, cam.transform.eulerAngles.y, s.Swimming);
            return true;
        }
        foreach (var other in Crews.Shared)
            if (Crews.Alive(other) && !other.IsOwner && other.Who == who)
            {
                var eyes = other.Eyes;
                var sea = theSea;
                hands = Haul.Hands(eyes, other.LookYaw, sea.Here && sea.HeightAt(eyes) > eyes.y - 1f);
                return true;
            }
        return false;
    }

    static float Surface(Vector3 at)
    {
        float ground = float.NegativeInfinity;
        int n = Physics.RaycastNonAlloc(at + Vector3.up * 4f, Vector3.down, hits, 14f, ~0, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < n; i++)
            if (hits[i].collider.attachedRigidbody == null) ground = Mathf.Max(ground, hits[i].point.y);
        var sea = SeaInScene.Handed;
        float water = sea.Here ? sea.HeightAt(at) : float.NegativeInfinity;
        if (water > ground + Haul.TimberRadius) return water;
        return ground > float.NegativeInfinity ? ground + Haul.TimberRadius : at.y;
    }

    void PoseTimber(Loose x, bool keeper, Camera cam)
    {
        x.Moved = true;
        if (!x.Body.isKinematic) x.Body.isKinematic = true;
        if (x.Solid != null && x.Solid.enabled) x.Solid.enabled = false;
        bool a = HolderAt(x.Who, cam, out var ha);
        var hb = Vector3.zero;
        bool b = x.Slot >= 0 && HolderAt(x.Slot, cam, out hb);
        int held = x.Hand;
        if (!a && b)
        {
            ha = hb;
            a = true;
            b = false;
            held = 1 - x.Hand;
            if (keeper)
            {
                x.Who = x.Slot;
                x.Slot = -1;
                x.Hand = held;
            }
        }
        if (!a)
        {
            if (keeper) DropAt(x, x.transform.position, x.transform.rotation, Vector3.zero);
            return;
        }
        if (b && keeper && Haul.TooFar(ha, hb))
        {
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "TIMBER {0} slips from player {1}'s hands, {2:0.0} m from player {3}", x.Id, x.Slot, (ha - hb).magnitude, x.Who));
            x.Slot = -1;
            b = false;
        }
        Vector3 middle, along;
        if (b) Haul.Between(ha, hb, Haul.TimberLength, out middle, out along);
        else
        {
            var far = Haul.Trail(ha, End(x, 1 - held), Haul.TimberLength);
            far.y = Surface(far);
            far = Haul.Trail(ha, far, Haul.TimberLength);
            Haul.Between(ha, far, Haul.TimberLength, out middle, out along);
        }
        x.transform.SetPositionAndRotation(middle, Quaternion.LookRotation(held == 0 ? along : -along, Vector3.up));
    }

    Loose TimberLooked(Transform eye, float reach, out Vector3 point)
    {
        point = Vector3.zero;
        Loose best = null;
        float bestOff = Haul.TimberRadius + 0.35f;
        foreach (var x in All)
        {
            if (x == null || !x.IsTimber) continue;
            bool can = x.State == LooseState.Free || x.State == LooseState.Towed || (x.State == LooseState.Held && x.Who != Me && x.Slot < 0);
            if (!can) continue;
            var half = x.transform.forward * (Haul.TimberLength * 0.5f);
            if (Toward(eye, x.transform.position - half, x.transform.position + half, reach, out var p, out float off) && off < bestOff)
            {
                bestOff = off;
                best = x;
                point = p;
            }
        }
        return best;
    }

    void TakeTimber(ILandCrew s, Loose x, bool keeper)
    {
        hauling = x;
        x.Taken = GameClock.Time;
        if (keeper)
        {
            TakeTimberBy(x, Me, s.transform.position);
            if (!(x.State == LooseState.Held && (x.Who == Me || x.Slot == Me))) hauling = null;
            return;
        }
        if (x.State == LooseState.Held) x.Slot = Me;
        else
        {
            Untow(x);
            x.State = LooseState.Held;
            x.Who = Me;
            x.Slot = -1;
            x.Hand = NearEnd(x, s.transform.position);
        }
        if (x.Solid != null) x.Solid.enabled = false;
        Shared.Send.Haul(x.Id, true, s.transform.position);
    }

    void LetGoTimber(Loose x, bool keeper)
    {
        hauling = null;
        if (keeper)
        {
            ReleaseTimberBy(x, Me);
            return;
        }
        if (x.Slot == Me) x.Slot = -1;
        else if (x.Who == Me)
        {
            if (x.Slot >= 0)
            {
                x.Who = x.Slot;
                x.Slot = -1;
                x.Hand = 1 - x.Hand;
            }
            else x.State = LooseState.Free;
        }
        Shared.Send.Haul(x.Id, false, x.transform.position);
    }

    void Tie(Loose x, ILandBoat boat, bool keeper)
    {
        if (keeper)
        {
            TowBy(x, boat);
            return;
        }
        if (boat.Shared is not { IsSpawned: true } net) return;
        x.State = LooseState.Towed;
        Shared.Send.Tow(x.Id, net.Id);
    }

    void TimberHands(ILandCrew s, Camera cam, bool keeper)
    {
        if (timberPointed)
        {
            s.LooseAt = null;
            s.Reaching = false;
            timberPointed = false;
        }
        bool afoot = !s.Aboard && !s.Hanging && !s.Diving;
        var x = hauling;
        if (x != null)
        {
            bool still = x.State == LooseState.Held && (x.Who == Me || x.Slot == Me);
            if (!still && GameClock.Time - x.Taken > 1.5f) hauling = null;
            else if (!afoot || cam == null || !s.HandHeld) LetGoTimber(x, keeper);
        }
        else if (cam != null && mine[0] == null && mine[1] == null && HeldPart == null && !s.Holds(0) && !s.Holds(1) && (s.Carrying == 0 || s.Carrying == (int)LooseKind.Timber))
        {
            if (afoot)
            {
                var looked = TimberLooked(cam.transform, s.ArmsReach + Haul.TakeReach, out var point);
                if (looked != null)
                {
                    s.LooseAt = point;
                    s.Reaching = true;
                    timberPointed = true;
                    if (s.HandClosed) TakeTimber(s, looked, keeper);
                }
            }
            else if (s.Aboard && s.Deck is ILandBoat aboard && !LandFaces.Gone(aboard) && !aboard.Stowed)
            {
                var looked = TimberLooked(cam.transform, s.ArmsReach + Haul.TiesWithin, out var point);
                if (looked != null && looked.State == LooseState.Free)
                {
                    s.LooseAt = point;
                    s.Reaching = true;
                    timberPointed = true;
                    if (s.HandClosed) Tie(looked, aboard, keeper);
                }
            }
        }
        bool hauls = hauling != null;
        if (hauls) s.Carrying = (int)LooseKind.Timber;
        else if (s.Carrying == (int)LooseKind.Timber) s.Carrying = 0;
        s.Hauls = hauls ? Haul.Pace(hauling.Slot >= 0 ? 2 : 1, s.Swimming) * Waiting(hauling, cam) : 1f;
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

    public Loose MakeTorch(int id, Vector3 at, Quaternion turn)
    {
        var go = new GameObject("Torch");
        go.transform.SetPositionAndRotation(at, turn);
        var solid = go.AddComponent<CapsuleCollider>();
        solid.direction = 2;
        solid.radius = Torches.HeadThick * 0.5f;
        solid.height = Torches.Length;
        var village = Village.Instance;
        var x = Add(go.transform, LooseKind.Torch, Torches.Mass, Torches.Thick, id);
        Torch.Make(x, village != null ? village.FlameMaterial : null, (uint)(id * 7919 + 17));
        FadeBySize(go);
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
        BuildingKit.Tub(go.transform, at, Moulds.Width, Moulds.Height, turn);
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
        if (!KitDrawn(go.transform, look => LandFaces.Boats.SailRoll(look, RolledSailThick, RolledSailLength)))
        {
            var roll = Bare(go.transform, PrimitiveType.Cylinder, "Roll", new Vector3(RolledSailThick, RolledSailLength * 0.5f, RolledSailThick), Quaternion.Euler(90f, 0f, 0f));
            var cloth = BuildingKit.Of(KitLook.Cloth) ?? (Castaway.Instance != null ? Castaway.Instance.cloth : null);
            if (cloth != null) roll.sharedMaterial = cloth;
        }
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

    public void Fit(Loose x, ILandBoat boat)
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
        PutAboard(old, boat, Inside(boat.design, new Vector3(HullShape.HalfWidth(boat.design, 0f) * 0.45f, boat.Floor + RolledSailThick * 0.45f, boat.design.mastForward - 0.9f)), Quaternion.identity);
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "SAIL the {0} fitted to the {1} ({2:0.0} m2) at {3:0.0} s of the world's clock; the {4} rolled on its deck, thing {5}", boat.Cloth == SailCloth.Woven ? "woven sail" : "old sail", boat.design.name, boat.SailArea, GameClock.World, was == SailCloth.Woven ? "woven sail" : "old sail", old.Id));
    }

    public static bool Fits(ILandBoat boat, SailCloth cloth) => !LandFaces.Gone(boat) && !boat.Stowed && !boat.MastBroken && boat.design.sailArea > 0f && boat.design.squareSail && boat.Cloth != cloth;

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
        foreach (var x in held) list.Add(new Strewn.Held { id = x.Id, needed = x.Part });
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
        LooseKind.Mould => Moulds.Height * 0.5f,
        LooseKind.Resin => Haul.ResinSize * 0.375f,
        LooseKind.Fish => Haul.FishThick * 0.4f,
        LooseKind.Timber => Haul.TimberRadius,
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
        if (!Keeper) Shared.Send.Take(x.Id, hand);
    }

    public static readonly Vector3 PartCarried = new(0f, -0.5f, 0.12f), TorchCarried = new(0.28f, -0.62f, -0.05f), OneCarried = new(0.26f, -0.64f, -0.1f);

    static void Carry(Loose x, Vector3 eyes, Quaternion look)
    {
        var upright = Quaternion.Euler(0f, look.eulerAngles.y, 0f);
        var flat = upright * Vector3.forward;
        if (x.Part)
        {
            var at = eyes + upright * PartCarried;
            var across = Quaternion.LookRotation(Vector3.Cross(Vector3.up, flat), Vector3.up);
            x.transform.SetPositionAndRotation(at, x.Kind == LooseKind.Log ? across * Quaternion.Euler(90f, 0f, 0f) : across);
            return;
        }
        float side = x.Hand == 0 ? -1f : 1f;
        if (x.IsPole)
        {
            var along = Poles.Along(look);
            var grip = Poles.Grip(eyes, look, side);
            x.BackDrawn = x.Back;
            x.transform.SetPositionAndRotation(Poles.Middle(grip, along, x.Pole.length, x.BackDrawn), Quaternion.LookRotation(along, Vector3.up));
            return;
        }
        if (x.IsTorch)
        {
            x.transform.SetPositionAndRotation(eyes + upright * Vector3.Scale(TorchCarried, new Vector3(side, 1f, 1f)), upright * Quaternion.Euler(-35f, side * 8f, 0f));
            return;
        }
        x.transform.SetPositionAndRotation(eyes + upright * Vector3.Scale(OneCarried, new Vector3(side, 1f, 1f)), upright * Quaternion.Euler(x.IsMould ? 0f : -20f, side * 6f, 0f));
    }

    public void CarryMine(Vector3 eyes, Quaternion look)
    {
        var cam = Camera.main;
        foreach (var x in All)
            if (x != null && x.IsTimber && x.State == LooseState.Held && (x.Who == Me || x.Slot == Me)) PoseTimber(x, Keeper, cam);
        for (int h = 0; h < 2; h++)
        {
            var x = mine[h];
            if (x == null || x.IsTimber || x.State != LooseState.Held || (h == 1 && mine[0] == x)) continue;
            Carry(x, eyes, look);
        }
    }

    public void CarryFor(IShared holder)
    {
        int who = holder.Who;
        foreach (var x in All)
            if (x != null && x.IsTimber && x.State == LooseState.Held && (x.Who == who || x.Slot == who)) PoseTimber(x, Keeper, Camera.main);
            else if (x != null && x.State == LooseState.Held && x.Who == who && x != mine[0] && x != mine[1])
                Carry(x, holder.Eyes, Quaternion.Euler(0f, holder.LookYaw + (x.OneHanded && holder.Deck != null ? Heading(holder.Deck) : 0f), 0f));
        var mast = VillageMast.Instance;
        if (mast != null) mast.CarryFor(who, holder.Eyes, holder.LookYaw);
    }

    public bool HandOn(int who, int hand, Vector3 from, out Vector3 on)
    {
        on = from;
        Loose held = null;
        if (who == Me) held = mine[hand];
        if (held == null)
            foreach (var x in All)
            {
                if (x == null || x.State != LooseState.Held) continue;
                bool hers = x.IsTimber ? x.Who == who || x.Slot == who : x.Who == who && (x.Part || x.Hand == hand || x.Hand < 0);
                if (hers) { held = x; break; }
            }
        if (held != null)
        {
            on = held.IsTimber ? TimberHandOn(held, who, from) : held.HandOn(from);
            return true;
        }
        var mast = VillageMast.Instance;
        if (mast != null && mast.HeldBy(who))
        {
            on = mast.HandOn(from);
            return true;
        }
        return false;
    }

    static Vector3 TimberHandOn(Loose x, int who, Vector3 from)
    {
        int end = x.Who == who ? x.Hand : 1 - x.Hand;
        var e = End(x, end);
        var inward = x.transform.position - e;
        return LooseGrips.Hand(e + inward.normalized * 0.3f, inward, 0.6f, Haul.TimberRadius, from - Vector3.up * LooseGrips.ReachesFrom.y);
    }

    static float Heading(Transform b)
    {
        var fwd = Vector3.ProjectOnPlane(b.forward, Vector3.up);
        return fwd.sqrMagnitude > 1e-4f ? Mathf.Atan2(fwd.x, fwd.z) * Mathf.Rad2Deg : 0f;
    }

    public void Tick(bool building)
    {
        var s = LandCrew.Mine;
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
            else if (keeper) DropAt(x, x.transform.position, x.transform.rotation, Vector3.zero);
        }
        if (keeper) Burn();
        if (s == null) return;
        if (building) PartHands(s, cam, keeper);
        TimberHands(s, cam, keeper);
        FlaxHands(s, cam, keeper);
        for (int h = 0; h < 2; h++) s.Laden[h] = mine[h] != null && mine[h].OneHanded;
    }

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
            if (t.Flame > 0f && sea.Here && Torches.Drowned(head.y, sea.HeightAt(head)))
            {
                t.Flame = 0f;
                Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "TORCH {0} out in the water at {1:0.0} s of the world's clock ({2})", x.Id, GameClock.World, x.State));
                continue;
            }
            if (t.Flame > 0f)
            {
                if (sky.Here && GameClock.Now >= t.RainNext)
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

    void PartHands(ILandCrew s, Camera cam, bool keeper)
    {
        var cast = Castaway.Instance;
        bool afoot = !s.Aboard && !s.Hanging && !s.Diving;
        s.LooseAt = null;
        var part = HeldPart;
        if (part != null && (!afoot || cam == null || part.State == LooseState.Used))
        {
            ReleasePart(part, false, keeper);
            part = null;
        }
        if (afoot && cam != null && part == null && mine[0] == null && mine[1] == null)
        {
            int n = Physics.SphereCastNonAlloc(cam.transform.position, 0.3f, cam.transform.forward, hits, s.ArmsReach + 1.2f, ~0, QueryTriggerInteraction.Ignore);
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
                if (!keeper) Shared.Send.Take(looked.Id, -1);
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
                Shared.Send.Lay(part.Id);
            }
            return;
        }
        if (keeper) DropAt(part, part.transform.position, part.transform.rotation, Vector3.zero);
        else
        {
            part.State = LooseState.Free;
            Shared.Send.Drop(part.Id, part.transform.position, part.transform.rotation, Vector3.zero);
        }
    }

    enum Goes { Falls, Aboard, Hangs, Fits, Stands, Stamps, Shelves }

    struct Put
    {
        public Goes goes;
        public ILandBoat boat;
        public Vector3 local, at;
        public Quaternion turn;
        public int slot;
        public float yaw;
    }

    Put WhereItGoes(ILandCrew s, Transform eye, Loose x)
    {
        if (x.IsSail)
        {
            var mast = MastLooked(s, eye, x.Cloth);
            if (mast != null) return new Put { goes = Goes.Fits, boat = mast, at = mast.MastFoot };
        }
        if (x.IsMould && Sandcastles.Instance != null && Sandcastles.Instance.Looked(s, eye, out int heap, out var top, out var beside))
            return new Put { goes = Goes.Stamps, slot = heap, at = top, local = beside, yaw = eye.eulerAngles.y };
        if (x.IsMould)
        {
            int place = ShelfPlaceLooked(s, eye);
            if (place >= 0) return new Put { goes = Goes.Shelves, slot = place, at = Moulds.ShelfAt(place) };
        }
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
            if (slot >= 0 && to.magnitude < s.ArmsReach + 2.2f && Vector3.Angle(eye.forward, to) < 35f) return new Put { goes = Goes.Hangs, at = rack.SlotAt(slot) };
        }
        int n = Physics.RaycastNonAlloc(eye.position, eye.forward, hits, s.ArmsReach + 1.5f, ~0, QueryTriggerInteraction.Ignore);
        float nearest = float.MaxValue;
        ILandBoat deck = null;
        var point = Vector3.zero;
        var normal = Vector3.zero;
        for (int i = 0; i < n; i++)
        {
            if (hits[i].distance >= nearest || hits[i].collider.GetComponent<Loose>() != null) continue;
            var b = hits[i].collider.GetComponentInParent<ILandBoat>();
            nearest = hits[i].distance;
            deck = !LandFaces.Gone(b) && !b.Stowed ? b : null;
            point = hits[i].point;
            normal = hits[i].normal;
        }
        var flat = Quaternion.Euler(0f, eye.eulerAngles.y, 0f);
        var toss = eye.position + eye.forward * Mathf.Clamp(Mathf.Min(TossedTo, nearest - 0.15f), 0.3f, TossedTo);
        if (LandFaces.Gone(deck) && s.Deck is ILandBoat on && !LandFaces.Gone(on) && OnDeck(on, toss))
        {
            deck = on;
            point = toss;
        }
        if (!LandFaces.Gone(deck))
        {
            var local = deck.transform.InverseTransformPoint(point);
            local.y = deck.Floor + (x.IsTorch ? Torches.Length * 0.5f - Torches.SunkIn : Flax.BundleThick * 0.45f);
            var turn = Quaternion.Inverse(deck.transform.rotation) * flat;
            float yaw = turn.eulerAngles.y;
            return new Put { goes = Goes.Aboard, boat = deck, local = Inside(deck.design, local), turn = x.IsTorch ? Torches.Upright(yaw) : Quaternion.Euler(0f, yaw, 0f), at = deck.transform.TransformPoint(local) };
        }
        if (x.IsTorch && nearest < float.MaxValue && normal.y > 0.6f && theSea.Here && point.y > theSea.HeightAt(point) + 0.05f)
            return new Put { goes = Goes.Stands, slot = -1, at = point + Vector3.up * (Torches.Length * 0.5f - Torches.SunkIn), turn = Torches.Upright(eye.eulerAngles.y) };
        return new Put { goes = Goes.Falls, at = toss };
    }

    int ShelfPlaceLooked(ILandCrew s, Transform eye)
    {
        if (!Moulds.Shelved) return -1;
        int best = -1;
        float angle = 25f;
        for (int i = 0; i < Moulds.ShelfPlaces; i++)
        {
            if (ShelfTaken(i, null)) continue;
            var to = Moulds.ShelfAt(i) - eye.position;
            float a = Vector3.Angle(eye.forward, to);
            if (to.magnitude < s.ArmsReach + 1.5f && a < angle)
            {
                angle = a;
                best = i;
            }
        }
        return best;
    }

    bool ShelfTaken(int place, Loose but)
    {
        foreach (var x in All)
            if (x != null && x != but && x.IsMould && x.State == LooseState.Free && (x.transform.position - Moulds.ShelfAt(place)).sqrMagnitude < Moulds.ShelfSpacing * Moulds.ShelfSpacing * 0.25f) return true;
        return false;
    }

    public void Shelve(Loose x, int place)
    {
        if (x == null || !x.IsMould || x.State == LooseState.Used || place < 0 || place >= Moulds.ShelfPlaces || !Moulds.Shelved) return;
        if (ShelfTaken(place, x))
        {
            place = -1;
            for (int i = 0; i < Moulds.ShelfPlaces && place < 0; i++)
                if (!ShelfTaken(i, x)) place = i;
            if (place < 0) return;
        }
        OffBoat(x);
        Settle(x);
        var turn = Quaternion.Euler(0f, x.transform.eulerAngles.y, 0f);
        PlaceStill(x, Moulds.ShelfAt(place), turn);
        if (x.Solid != null) x.Solid.enabled = true;
    }

    int TorchPlaceLooked(ILandCrew s, Transform eye)
    {
        if (!Torches.Placed) return -1;
        int best = -1;
        float angle = 25f;
        for (int i = 0; i < Torches.Places; i++)
        {
            if (TorchStandsIn(i, null)) continue;
            var to = Torches.PlaceAt(i) - eye.position;
            float a = Vector3.Angle(eye.forward, to);
            if (to.magnitude < s.ArmsReach + 1.5f && a < angle)
            {
                angle = a;
                best = i;
            }
        }
        return best;
    }

    static ILandBoat MastLooked(ILandCrew s, Transform eye, SailCloth cloth)
    {
        ILandBoat best = null;
        float angle = 30f;
        foreach (var b in LandFaces.BoatsHere)
        {
            if (!Fits(b, cloth)) continue;
            var to = b.MastFoot - eye.position;
            float a = Vector3.Angle(eye.forward, to);
            if (to.magnitude < s.ArmsReach + FitWithin && a < angle)
            {
                angle = a;
                best = b;
            }
        }
        return best;
    }

    static bool OnDeck(ILandBoat b, Vector3 world)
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

    void FlaxHands(ILandCrew s, Camera cam, bool keeper)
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
        if (HeldPart != null || s.Carrying != 0 || s.Hanging || s.Diving) return;
        int free = -1;
        for (int h = 1; h >= 0; h--) if (mine[h] == null && !s.Holds(h)) free = h;
        if (free < 0) return;
        var target = Looked(s, eye, out var stand, out var tree, out var at);
        if (target == null && stand == null && tree == null) return;
        if (s.LookedAt != null && Vector3.Angle(eye.forward, s.LookedAt.position - eye.position) <= Vector3.Angle(eye.forward, at - eye.position)) return;
        s.Reaching = true;
        if (!pointed)
        {
            s.LooseAt = at;
            s.LoosePuts = false;
        }
        pointed = true;
        for (int h = 0; h < 2; h++)
        {
            if (!s.Closed(h) || mine[h] != null || s.Holds(h)) continue;
            if (target != null) TakeInHand(target, h);
            else if (tree != null)
            {
                if (keeper)
                {
                    var x = Gather(tree.Island, tree.Index, at, Me, h);
                    if (x != null)
                    {
                        x.Taken = GameClock.Time;
                        mine[h] = x;
                    }
                }
                else Shared.Send.Resin(tree.Island, tree.Index, h, at);
            }
            else if (keeper)
            {
                var x = Pull(stand.Island, stand.Index, Me, h);
                if (x != null)
                {
                    x.Taken = GameClock.Time;
                    mine[h] = x;
                }
            }
            else Shared.Send.Pull(stand.Island, stand.Index, h);
            break;
        }
    }

    void LetGo(int h, Put put, bool keeper)
    {
        var x = mine[h];
        mine[h] = null;
        x.LetGoAt = GameClock.Time;
        if (keeper)
        {
            if (put.goes == Goes.Hangs) Hang(x);
            else if (put.goes == Goes.Stamps) Stamp(x, put.slot, put.at, put.local, put.yaw);
            else if (put.goes == Goes.Stands) Stand(x, put.slot, put.at, put.turn);
            else if (put.goes == Goes.Shelves) Shelve(x, put.slot);
            else if (put.goes == Goes.Fits) Fit(x, put.boat);
            else if (put.goes == Goes.Aboard) PutAboard(x, put.boat, put.local, put.turn);
            else DropAt(x, put.at, x.transform.rotation, Vector3.zero);
            return;
        }
        if (put.goes == Goes.Hangs)
        {
            x.State = LooseState.Hung;
            Shared.Send.Hang(x.Id);
        }
        else if (put.goes == Goes.Stamps)
        {
            x.State = LooseState.Free;
            x.transform.position = put.local;
            Shared.Send.Stamp(x.Id, put.slot, put.at, put.local, put.yaw);
        }
        else if (put.goes == Goes.Shelves)
        {
            x.State = LooseState.Free;
            x.transform.position = put.at;
            Shared.Send.Shelve(x.Id, put.slot);
        }
        else if (put.goes == Goes.Stands)
        {
            Stand(x, put.slot, put.at, put.turn);
            Shared.Send.Stand(x.Id, put.slot, put.at, put.turn);
        }
        else if (put.goes == Goes.Fits && put.boat.Shared is { IsSpawned: true } mastOn)
        {
            x.State = LooseState.Used;
            x.Taken = GameClock.Time;
            Shared.Send.Fit(x.Id, mastOn.Id);
        }
        else if (put.goes == Goes.Aboard && put.boat.Shared is { IsSpawned: true } net)
        {
            PutAboard(x, put.boat, put.local, put.turn);
            Shared.Send.PutAboard(x.Id, net.Id, put.local, put.turn);
        }
        else
        {
            x.State = LooseState.Free;
            x.transform.position = put.at;
            Shared.Send.Drop(x.Id, put.at, x.transform.rotation, Vector3.zero);
        }
    }

    public void Stamp(Loose x, int heap, Vector3 top, Vector3 beside, float yaw)
    {
        if (x == null || !x.IsMould || x.State == LooseState.Used) return;
        if (Sandcastles.Instance != null) Sandcastles.Instance.StampAt(heap, top, yaw);
        DropAt(x, beside, Quaternion.Euler(0f, yaw, 0f), Vector3.zero);
    }

    Loose Looked(ILandCrew s, Transform eye, out FlaxStand stand, out ResinTree tree, out Vector3 at)
    {
        stand = null;
        tree = null;
        at = Vector3.zero;
        Loose best = null;
        float bestOff = TakeWithin;
        foreach (var x in All)
        {
            if (x == null || !x.OneHanded || !(x.State == LooseState.Free || x.State == LooseState.Aboard || x.State == LooseState.Hung || x.State == LooseState.Stood)) continue;
            var half = x.transform.forward * (x.Length * 0.5f);
            if (Toward(eye, x.transform.position - half, x.transform.position + half, s.ArmsReach + 1f, out var point, out float off) && off < bestOff)
            {
                bestOff = off;
                best = x;
                at = point;
            }
        }
        if (best != null) return best;
        float bestAngle = 25f;
        foreach (var r in ResinTree.All)
        {
            if (r.Left <= 0) continue;
            var look = r.Look(eye.position);
            var to = look - eye.position;
            float angle = Vector3.Angle(eye.forward, to);
            if (to.magnitude < s.ArmsReach + Haul.ResinReach && angle < bestAngle)
            {
                bestAngle = angle;
                tree = r;
                at = look;
            }
        }
        if (tree != null || Flax.Hidden) return null;
        foreach (var st in FlaxStand.All)
        {
            if (st.Left <= 0) continue;
            var to = st.Look - eye.position;
            float angle = Vector3.Angle(eye.forward, to);
            if (to.magnitude < s.ArmsReach + 1.5f && angle < bestAngle)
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

    public LooseShared ShareOf(Loose x)
    {
        bool aboard = x.State == LooseState.Aboard && !LandFaces.Gone(x.On);
        ulong on = 0;
        if (aboard && x.On.Shared is { IsSpawned: true } net) on = net.Id + 1;
        var towing = TowedBy(x);
        if (towing != null && towing.Shared is { IsSpawned: true } tn) on = tn.Id + 1;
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
        if (x.IsTimber)
        {
            FollowTimber(x, sh);
            return;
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
            if (GameClock.Time - x.LetGoAt < StaleHeldFor) Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "LOOSE {0} taken back into the hand {1:0.00} s after letting it go, from the host's word that it is held", x.name, GameClock.Time - x.LetGoAt));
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
            var boat = sh.on > 0 ? SpawnedBoat(sh.on - 1) : null;
            if (LandFaces.Gone(boat)) return;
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
            if (x != null && (x.OneHanded || x.IsTimber) && !listed.Contains(x.Id)) Remove(x);
        }
    }

    void FollowTimber(Loose x, LooseShared sh)
    {
        var state = (LooseState)sh.state;
        if (x == hauling && GameClock.Time - x.Taken < 1.5f) return;
        if (x == hauling && !(state == LooseState.Held && (sh.who == Me || sh.slot == Me))) hauling = null;
        x.State = state;
        x.Who = sh.who;
        x.Hand = sh.hand;
        x.Slot = sh.slot;
        if (x.Solid != null) x.Solid.enabled = state != LooseState.Held;
        if (state == LooseState.Towed)
        {
            var boat = sh.on > 0 ? SpawnedBoat(sh.on - 1) : null;
            var tow = x.GetComponent<Tow>();
            if (!LandFaces.Gone(boat) && (tow == null || tow.Boat != boat))
            {
                if (tow == null) tow = x.gameObject.AddComponent<Tow>();
                tow.Tie(boat, NearEnd(x, boat.transform.TransformPoint(new Vector3(0f, 0f, -boat.design.length * 0.5f))));
            }
        }
        else Untow(x);
        if (state == LooseState.Held) return;
        bool far = (sh.at - x.transform.position).sqrMagnitude > 9f;
        float k = far ? 1f : 1f - Mathf.Exp(-GameClock.Step * 14f);
        x.transform.SetPositionAndRotation(Vector3.Lerp(x.transform.position, sh.at, k), Quaternion.Slerp(x.transform.rotation, sh.turn, k));
    }

    public List<LooseSaved> Save(ILandBoat raft, System.Func<ILandBoat, string> keyOf = null)
    {
        var saved = new List<LooseSaved>();
        foreach (var x in All)
        {
            if (x == null || !(x.OneHanded || x.IsTimber)) continue;
            string boat = x.State == LooseState.Aboard && !LandFaces.Gone(x.On) && x.On != raft && keyOf != null ? keyOf(x.On) : null;
            bool aboard = x.State == LooseState.Aboard && !LandFaces.Gone(x.On) && (x.On == raft || !string.IsNullOrEmpty(boat));
            bool towed = !LandFaces.Gone(raft) && TowedBy(x) == raft;
            var state = aboard ? LooseState.Aboard : towed ? LooseState.Towed : x.State == LooseState.Hung || x.State == LooseState.Stood ? x.State : LooseState.Free;
            saved.Add(new LooseSaved
            {
                kind = (int)x.Kind, state = (int)state, slot = state == LooseState.Hung || state == LooseState.Stood ? x.Slot : -1, moved = x.Moved,
                at = aboard ? x.transform.localPosition : x.transform.position, turn = aboard ? x.transform.localRotation : x.transform.rotation,
                flame = x.TryGetComponent(out Torch t) ? t.Flame : 0f,
                boat = aboard ? boat ?? "" : "",
            });
        }
        return saved;
    }

    static ILandBoat AboardOf(LooseSaved s, ILandBoat raft, System.Func<string, ILandBoat> boatOf) => string.IsNullOrEmpty(s.boat) ? raft : boatOf?.Invoke(s.boat);

    public void Load(List<LooseSaved> saved, List<FlaxPull> pulls, ILandBoat raft, bool torchesSaved = true, bool mouldsSaved = true, bool timberSaved = true, System.Func<string, ILandBoat> boatOf = null)
    {
        if (!Keeper) return;
        hauling = null;
        for (int i = All.Count - 1; i >= 0; i--)
            if (All[i] != null && (All[i].OneHanded || (All[i].IsTimber && timberSaved)) && (torchesSaved || !All[i].IsTorch) && (mouldsSaved || !All[i].IsMould)) Remove(All[i]);
        if (timberSaved) landed.Clear();
        Flax.Pulls.Clear();
        if (pulls != null) Flax.Pulls.AddRange(pulls);
        if (saved == null) return;
        foreach (var s in saved)
        {
            var kind = (LooseKind)s.kind;
            if (!Made(s.kind) || (kind == LooseKind.Torch && !torchesSaved) || (kind == LooseKind.Mould && !mouldsSaved) || (kind == LooseKind.Timber && !timberSaved)) continue;
            var x = MakeThing(kind, nextId++, s.at, s.turn);
            if (x.TryGetComponent(out Torch torch)) torch.Flame = Mathf.Clamp01(s.flame);
            if (s.state == (int)LooseState.Towed && x.IsTimber)
            {
                DropAt(x, s.at, s.turn, Vector3.zero);
                if (!LandFaces.Gone(raft)) TowBy(x, raft);
            }
            else if (s.state == (int)LooseState.Aboard && AboardOf(s, raft, boatOf) is ILandBoat on) PutAboard(x, on, s.at, s.turn);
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
