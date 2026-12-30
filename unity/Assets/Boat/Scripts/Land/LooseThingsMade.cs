using System.Collections.Generic;
using UnityEngine;

// The loose things made: flax bundles, timber, fish, poles, resin, coconuts, lengths of cloth, parcels, the raft's next steps rolled up (HandTo makes a thing straight into a player's hand: what is bought), torches, moulds and rolled sails, each with its shape, weight and line it fades at (LooseThings).
public partial class LooseThings
{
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
        x.GotAt = GameClock.World;
        x.Solid = t.GetComponent<Collider>();
        All.Add(x);
        FadeBySize(t.gameObject, kind);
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

    static void FadeBySize(GameObject thing, LooseKind kind)
    {
        var drawn = thing.GetComponentsInChildren<MeshRenderer>();
        if (drawn.Length == 0) return;
        float size = SizeOf(thing);
        SmallStandIns.Fade(thing, System.Array.ConvertAll<MeshRenderer, Renderer>(drawn, r => r), size, kind == LooseKind.MarkPole ? LeadingMarks.DrawnPole : kind == LooseKind.MarkStone ? LeadingMarks.DrawnStone : SmallLevels.LineOf(size));
    }

    static bool KitDrawn(Transform thing, System.Func<Transform, Transform> draw)
    {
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
        if (!KitDrawn(go.transform, look => PartsDrawn.Draw(look, "Bundle", CarriedParts.FlaxBundle(Flax.BundleThick, Flax.BundleThick * 0.8f, Flax.BundleLength), BuildingKit.Of(KitLook.Flax))))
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

    public Loose MakeThing(LooseKind kind, int id, Vector3 at, Quaternion turn) => kind == LooseKind.Flax ? MakeBundle(id, at, turn) : kind == LooseKind.Torch ? MakeTorch(id, at, turn) : kind == LooseKind.Lamp ? MakeLamp(id, at, turn) : kind == LooseKind.LidLamp ? MakeLidLamp(id, at, turn) : kind == LooseKind.Mould ? MakeMould(id, at, turn) : Pails.Is(kind) ? MakePail(kind, id, at, turn) : kind == LooseKind.Timber ? MakeTimber(id, at, turn) : kind == LooseKind.Resin ? MakeResin(id, at, turn) : kind == LooseKind.Fish ? MakeFish(id, at, turn) : kind is LooseKind.Hook or LooseKind.Oar ? MakePole(kind, id, at, turn) : kind == LooseKind.Cloth ? MakeCloth(id, at, turn) : kind == LooseKind.Coconut ? MakeCoconut(id, at, turn) : kind is LooseKind.RaftMat or LooseKind.RackPoles or LooseKind.ShelterRoll ? MakeRaftStep(kind, id, at, turn) : kind == LooseKind.GuestsBundle ? MakeGuestsBundle(id, at, turn) : kind == LooseKind.Parcel ? MakeParcel(id, at, turn) : kind is LooseKind.MarkPole or LooseKind.MarkStone ? MakeMark(kind, id, at, turn) : HomeFinds.Is(kind) ? MakeHomeFind(kind, id, at, turn) : kind is LooseKind.BlueKite or LooseKind.SaltCake ? MakeGiven(kind, id, at, turn) : FoundThings.Is(kind) ? MakeFound(kind, id, at, turn) : MakeSail(kind, id, at, turn);

    public static bool Made(int kind) => kind == (int)LooseKind.Flax || kind == (int)LooseKind.OldSail || kind == (int)LooseKind.WovenSail || kind == (int)LooseKind.Torch || kind == (int)LooseKind.Mould || kind == (int)LooseKind.Timber || kind == (int)LooseKind.Resin || kind == (int)LooseKind.Fish || kind == (int)LooseKind.Hook || kind == (int)LooseKind.Oar || kind >= (int)LooseKind.Coconut && kind <= (int)LooseKind.Lamp || kind is (int)LooseKind.BlueKite or (int)LooseKind.SaltCake or (int)LooseKind.MarkPole or (int)LooseKind.MarkStone || Pails.Is((LooseKind)kind) || HomeFinds.Is((LooseKind)kind);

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
        if (!KitDrawn(go.transform, look => PartsDrawn.Draw(look, "Hewn log", WreckParts.Log(Haul.TimberRadius * 2f, Haul.TimberLength), BuildingKit.Of(KitLook.Log))))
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

    public Loose MakeGuestsBundle(int id, Vector3 at, Quaternion turn)
    {
        var go = new GameObject("Guest's bundle");
        go.transform.SetPositionAndRotation(at, turn);
        go.AddComponent<BoxCollider>().size = new Vector3(GuestsBundle.Wide, GuestsBundle.High, GuestsBundle.Deep);
        PartsDrawn.Draw(go.transform, "Bundle", CarriedParts.GuestsBundle(GuestsBundle.Wide, GuestsBundle.High, GuestsBundle.Deep), BuildingKit.Of(KitLook.Cloth));
        var x = Add(go.transform, LooseKind.GuestsBundle, GuestsBundle.Mass, GuestsBundle.High * 0.5f, id);
        x.Body.isKinematic = true;
        nextId = Mathf.Max(nextId, FirstBundle);
        return x;
    }

    public Loose MakeParcel(int id, Vector3 at, Quaternion turn)
    {
        var go = new GameObject("Parcel");
        go.transform.SetPositionAndRotation(at, turn);
        go.AddComponent<BoxCollider>().size = new Vector3(CarriedParts.ParcelWide, CarriedParts.ParcelHigh, CarriedParts.ParcelDeep);
        PartsDrawn.Draw(go.transform, "Parcel", CarriedParts.Parcel(), BuildingKit.Of(KitLook.Mat));
        var x = Add(go.transform, LooseKind.Parcel, CarriedParts.ParcelMass, CarriedParts.ParcelHigh * 0.5f, id);
        x.Moved = true;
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
        if (!KitDrawn(go.transform, look => PartsDrawn.Draw(look, "Lump", CarriedParts.ResinLump(Haul.ResinSize), BuildingKit.Of(KitLook.Resin))))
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

    public Loose MakeCoconut(int id, Vector3 at, Quaternion turn)
    {
        var go = new GameObject("Coconut");
        go.transform.SetPositionAndRotation(at, turn);
        go.AddComponent<SphereCollider>().radius = CarriedParts.NutSize * 0.44f;
        PartsDrawn.Draw(go.transform, "Nut", CarriedParts.Coconut(CarriedParts.NutSize), BuildingKit.Of(KitLook.Log));
        var x = Add(go.transform, LooseKind.Coconut, Haul.NutMass, CarriedParts.NutSize * 0.44f, id);
        x.Moved = true;
        nextId = Mathf.Max(nextId, id + 1);
        return x;
    }

    public Loose MakeGiven(LooseKind kind, int id, Vector3 at, Quaternion turn)
    {
        bool kite = kind == LooseKind.BlueKite;
        var go = new GameObject(kite ? "Reel of the blue kite" : "Cake of salt");
        go.transform.SetPositionAndRotation(at, turn);
        go.AddComponent<BoxCollider>().size = kite ? new Vector3(CarriedParts.ReelWide, CarriedParts.ReelThick, CarriedParts.ReelThick) : new Vector3(CarriedParts.SaltWide, CarriedParts.SaltHigh, CarriedParts.SaltWide);
        PartsDrawn.Draw(go.transform, "Given", kite ? CarriedParts.KiteReel() : CarriedParts.SaltCake(), BuildingKit.Of(KitLook.Cloth));
        var x = Add(go.transform, kind, kite ? 0.6f : 3f, (kite ? CarriedParts.ReelThick : CarriedParts.SaltHigh) * 0.5f, id);
        x.Moved = true;
        nextId = Mathf.Max(nextId, id + 1);
        return x;
    }

    public Loose MakeRaftStep(LooseKind kind, int id, Vector3 at, Quaternion turn)
    {
        bool mat = kind == LooseKind.RaftMat;
        float length = mat ? CarriedParts.MatLong : CarriedParts.BundleLong, thick = mat ? CarriedParts.MatThick : CarriedParts.BundleThick * 0.8f;
        var go = new GameObject(mat ? "Woven mat, rolled" : kind == LooseKind.RackPoles ? "Cargo rack, in poles" : "Shelter, rolled");
        go.transform.SetPositionAndRotation(at, turn);
        var solid = go.AddComponent<CapsuleCollider>();
        solid.direction = 2;
        solid.radius = thick * 0.5f;
        solid.height = length;
        PartsDrawn.Draw(go.transform, "Bundle", mat ? CarriedParts.MatRoll(length) : kind == LooseKind.RackPoles ? CarriedParts.RackPoles(length) : CarriedParts.ShelterRoll(length), BuildingKit.Of(KitLook.Pole));
        var x = Add(go.transform, kind, mat ? 3f : 12f, thick * 0.5f, id);
        x.Moved = true;
        nextId = Mathf.Max(nextId, id + 1);
        return x;
    }

    public Loose MakeLamp(int id, Vector3 at, Quaternion turn)
    {
        var go = new GameObject("Lamp from the camp");
        go.transform.SetPositionAndRotation(at, turn);
        var solid = go.AddComponent<CapsuleCollider>();
        solid.radius = FirstLamp.Wide * 0.5f;
        solid.height = FirstLamp.High * 0.8f;
        LandFaces.Boats.DrawTheLamp(go.transform);
        var x = Add(go.transform, LooseKind.Lamp, FirstLamp.Mass, FirstLamp.Wide * 0.5f, id);
        x.Moved = true;
        nextId = Mathf.Max(nextId, Mathf.Max(FirstBundle, id + 1));
        return x;
    }

    public void MakeTheCampsLamp(IslandPlan cay)
    {
        if (!FirstLamp.On || cay.cay == null || Find(FirstLamp.Id) != null) return;
        var at = FirstLamp.PlaceOn(cay);
        PlaceStill(MakeLamp(FirstLamp.Id, at, Quaternion.identity), at, Quaternion.identity);
    }

    public Loose HandTo(int who, int hand, LooseKind kind, Vector3 at)
    {
        var x = MakeNew(kind, at, Quaternion.identity);
        x.State = LooseState.Held;
        x.Who = who;
        x.Hand = hand;
        x.Taken = GameClock.Time;
        if (x.Solid != null) x.Solid.enabled = false;
        x.Body.isKinematic = true;
        if (who == Me) mine[hand] = x;
        return x;
    }

    public Loose Gather(long island, int tree, Vector3 at, int who, int hand)
    {
        int stand = Haul.ResinStand(tree);
        if (Flax.Left(island, stand) <= 0 || FoundThings.Kept(stand) && !FoundThings.Known(stand) && !HomeFinds.Takes(stand)) return null;
        Flax.Pulls.Add(new FlaxPull { island = island, stand = stand, at = GameClock.World });
        if (HomeFinds.TakesAStone(stand)) return TakeStone(stand - HomeFinds.StoneTaken, at, who, hand);
        if (HomeFinds.TakesAFar(stand)) return Taken(MakeNew(HomeFinds.KindOf((FarFind)(stand - HomeFinds.FarTaken)), at, Quaternion.identity), who, hand);
        if (FoundThings.IsFind(stand)) return TakeFind(island, FoundThings.FindAt(stand), at, who, hand);
        bool nut = Haul.IsNut(stand);
        var x = nut ? MakeCoconut(nextId++, at, Quaternion.identity) : MakeResin(nextId++, at, Quaternion.identity);
        x.State = LooseState.Held;
        x.Who = who;
        x.Hand = hand;
        if (x.Solid != null) x.Solid.enabled = false;
        x.Body.isKinematic = true;
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, nut ? "NUT gathered coconut {0}, lying place {1}, at {2:0.0} s of the world's clock by player {3}, {4} left" : "RESIN gathered lump {0} from resin tree {1} at {2:0.0} s of the world's clock by player {3}, {4} left", x.Id, nut ? stand - Haul.NutFirst : tree, GameClock.World, who, Flax.Left(island, stand)));
        return x;
    }

    Loose TakeFind(long island, Find find, Vector3 at, int who, int hand)
    {
        var x = MakeNew(FoundThings.KindOf(find), at, Quaternion.identity);
        x.State = LooseState.Held;
        x.Who = who;
        x.Hand = hand;
        x.Moved = true;
        if (x.Solid != null) x.Solid.enabled = false;
        x.Body.isKinematic = true;
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "FOUND {0}, thing {1}, at {2:0.0} s of the world's clock by player {3}", Finds.Of(find).what, x.Id, GameClock.World, who));
        if (finds != null) finds.took?.Invoke(island, find, at);
        return x;
    }

    public Loose MakeFound(LooseKind kind, int id, Vector3 at, Quaternion turn)
    {
        var (length, thick, mass) = FoundThings.Size(kind);
        var go = new GameObject("Found thing: " + kind);
        go.transform.SetPositionAndRotation(at, turn);
        var solid = go.AddComponent<CapsuleCollider>();
        solid.direction = 2;
        solid.radius = thick * 0.5f;
        solid.height = length;
        if (finds != null) finds.draws?.Invoke(go.transform, FoundThings.FindOf(kind));
        OwnMeshes.Keep(go.transform);
        var x = Add(go.transform, kind, mass, thick * 0.5f, id);
        x.Moved = true;
        nextId = Mathf.Max(nextId, id + 1);
        return x;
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
        FadeBySize(go, LooseKind.Torch);
        x.Body.isKinematic = true;
        nextId = Mathf.Max(nextId, id + 1);
        return x;
    }

    public Loose MakeLidLamp(int id, Vector3 at, Quaternion turn)
    {
        var go = new GameObject("Lidded lamp");
        go.transform.SetPositionAndRotation(at, turn);
        var solid = go.AddComponent<CapsuleCollider>();
        solid.radius = LidLampShape.Wide * 0.5f;
        solid.height = LidLampShape.High;
        LidLamp.Make(go, null);
        var x = Add(go.transform, LooseKind.LidLamp, LidLampShape.Mass, LidLampShape.Wide * 0.5f, id);
        go.GetComponent<LidLamp>().Wears(x);
        x.Body.isKinematic = true;
        nextId = Mathf.Max(nextId, id + 1);
        return x;
    }

    public void MakeLidLamps()
    {
        for (int i = 0; i < LidLamps.Places; i++)
        {
            int id = LidLamps.FirstId + i;
            if (!LidLamps.Placed(i) || Find(id) != null) continue;
            var x = MakeLidLamp(id, LidLamps.PlaceAt(i), Quaternion.identity);
            PlaceStill(x, LidLamps.PlaceAt(i), Quaternion.identity);
        }
        nextId = Mathf.Max(nextId, FirstBundle);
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

    public Loose MakePail(LooseKind kind, int id, Vector3 at, Quaternion turn)
    {
        var go = new GameObject(kind.ToString());
        go.transform.SetPositionAndRotation(at, turn);
        if (kind == LooseKind.Egg)
        {
            var solid = go.AddComponent<CapsuleCollider>();
            (solid.direction, solid.radius, solid.height) = (2, Pails.EggWide * 0.5f, Pails.EggLong);
        }
        else go.AddComponent<BoxCollider>().size = new Vector3(Pails.Length(kind) * 0.86f, Pails.Lies(kind) * 2f, Pails.Length(kind) * 0.86f);
        if (kind == LooseKind.Bucket) BuildingKit.Tub(go.transform, at, Pails.Wide, Pails.High, turn);
        else PartsDrawn.Draw(go.transform, "Look", kind == LooseKind.Egg ? CarriedParts.Egg(Pails.EggLong, Pails.EggWide) : CarriedParts.Basket(Pails.BasketWide, Pails.BasketHigh), BuildingKit.Of(kind == LooseKind.Egg ? KitLook.Shell : KitLook.Mat));
        var x = Add(go.transform, kind, kind == LooseKind.Bucket ? Pails.Kilos : kind == LooseKind.Basket ? Pails.BasketKilos : Pails.EggKilos, Pails.Lies(kind), id);
        x.Moved = true;
        nextId = Mathf.Max(nextId, Mathf.Max(FirstBundle, id + 1));
        return x;
    }

    public void MakePails(Vector3 stand, Vector2 way, System.Func<Vector2, float> ground, bool morning)
    {
        int eggs = 0;
        bool none = true;
        foreach (var x in All)
        {
            if (x == null || !x.IsPail) continue;
            none = false;
            if (x.Kind == LooseKind.Egg) eggs++;
        }
        if (!none && !morning) return;
        for (int i = 0; i < Pails.Places; i++)
        {
            int id = Pails.FirstId + i;
            var kind = Pails.KindAt(i);
            if (Find(id) != null || !none && (kind != LooseKind.Egg || eggs++ >= Pails.Eggs)) continue;
            var p = Pails.PlaceAt(i, new Vector2(stand.x, stand.z), way);
            var at = new Vector3(p.x, ground(p) + Pails.Lies(kind) + 0.01f, p.y);
            PlaceStill(MakePail(kind, id, at, Quaternion.Euler(0f, i * 53f, 0f)), at, Quaternion.Euler(0f, i * 53f, 0f));
        }
    }

    public void Stand(Loose x, int slot, Vector3 at, Quaternion turn)
    {
        if (x == null || x.State == LooseState.Used) return;
        if (WallRests.Laid(slot) && x.OneHanded)
        {
            LaidJust(x, slot, at, turn);
            return;
        }
        if (!x.StandsUp) return;
        if (!x.IsTorch || slot >= Torches.Places || (slot >= 0 && TorchStandsIn(slot, x))) slot = -1;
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

    public Loose MakeCloth(int id, Vector3 at, Quaternion turn)
    {
        var go = new GameObject("Length of cloth, rolled");
        go.transform.SetPositionAndRotation(at, turn);
        var solid = go.AddComponent<CapsuleCollider>();
        solid.direction = 2;
        solid.radius = CarriedParts.ClothThick * 0.5f;
        solid.height = CarriedParts.ClothLong;
        PartsDrawn.Draw(go.transform, "Roll", CarriedParts.SailRoll(CarriedParts.ClothThick, CarriedParts.ClothLong), BuildingKit.Of(KitLook.Cloth));
        var x = Add(go.transform, LooseKind.Cloth, WovenSailMass / CarriedParts.ClothsASail, CarriedParts.ClothThick * 0.5f, id);
        x.Moved = true;
        nextId = Mathf.Max(nextId, id + 1);
        return x;
    }

    public Loose MakeSail(LooseKind kind, int id, Vector3 at, Quaternion turn)
    {
        var go = new GameObject(kind == LooseKind.WovenSail ? "Woven sail, rolled" : "Old sail, rolled");
        go.transform.SetPositionAndRotation(at, turn);
        var solid = go.AddComponent<CapsuleCollider>();
        solid.direction = 2;
        solid.radius = RolledSailThick * 0.5f;
        solid.height = RolledSailLength;
        if (!KitDrawn(go.transform, look => PartsDrawn.Draw(look, "Roll", CarriedParts.SailRoll(RolledSailThick, RolledSailLength), BuildingKit.Of(KitLook.Cloth))))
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
        bool burnt = boat.SailBurnt;
        boat.Fit(x.Cloth);
        Remove(x);
        if (burnt)
        {
            Debug.Log($"SAIL a new one bent on the {boat.design.name} in place of the burnt one");
            return;
        }
        var old = MakeSail(Loose.RolledSail(was), nextId++, boat.transform.position, boat.transform.rotation);
        PutAboard(old, boat, Inside(boat.design, new Vector3(HullShape.HalfWidth(boat.design, 0f) * 0.45f, boat.Floor + RolledSailThick * 0.45f, boat.design.mastForward - 0.9f)), Quaternion.identity);
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "SAIL the {0} fitted to the {1} ({2:0.0} m2) at {3:0.0} s of the world's clock; the {4} rolled on its deck, thing {5}", boat.Cloth == SailCloth.Woven ? "woven sail" : "old sail", boat.design.name, boat.SailArea, GameClock.World, was == SailCloth.Woven ? "woven sail" : "old sail", old.Id));
    }

    public static bool Fits(ILandBoat boat, SailCloth cloth) => !LandFaces.Gone(boat) && !boat.Stowed && !boat.MastBroken && boat.design.sailArea > 0f && boat.design.squareSail && (boat.Cloth != cloth || boat.SailBurnt);
}
