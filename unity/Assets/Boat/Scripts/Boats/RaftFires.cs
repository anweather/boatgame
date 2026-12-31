using System.Collections.Generic;
using UnityEngine;

// Fire on the rafts in play (#1592). Until this only the ship was given patches here, so a torch held to a raft had nothing to light. Laid after the scene loads, one for all rafts: each raft's RaftFire and each dry loose thing lying on one (DryCargo) is kept by name with the ship's and the village's patches, so the save and the sharing are theirs (PatchThings, HostPatchShare). Twice a second it looks whether a flame is near a raft; while none is, nothing else is done. Near one, the machine that keeps the world steps her: the weather, the sea and its spray, every burning torch, the bolt that strikes her mast, what burns beside her, and what the crew throws, a bailer worked with W or an empty hand closed at the fire. Every machine shows the same from the shared patches: the cloth gone from her sail and its pull, the halyard burnt so that the sail comes down, the flames and the black. A new sail fitted makes her whole; tied up at the village she has new ropes.
public class RaftFires : MonoBehaviour
{
    public const int FireRows = 810;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void PlaceRows() => MenuRows.Place(FireRows, true, add =>
    {
        var fires = Instance;
        if (fires == null) return;
        add("Light the raft's sail", () => fires.Nearest()?.Ask(DeedLight, Vector3.zero));
        add("Put the raft's fire out", () => fires.Nearest()?.Ask(DeedDouse, Vector3.zero));
        add("Make the raft whole", () => fires.Nearest()?.Ask(DeedMend, Vector3.zero));
    });

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (Instance != null || !SeaInScene.Handed.Here) return;
        new GameObject("Raft fires in play").AddComponent<RaftFires>();
    }

    public const float LooksEvery = 0.5f, EmitsEvery = 0.1f, TorchWithin = 5f, FireWithin = 9f, FallsAt = 1.2f, HandsWithin = 22f, KeepsAwake = 3f;
    public const int DeedHands = 0, DeedLight = 1, DeedDouse = 2, DeedMend = 3, StepsAFrame = 8;

    public static RaftFires Instance { get; private set; }

    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;
    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public sealed class OnRaft
    {
        public Boat boat;
        public RaftFire fire;
        public string kept;
        public HostPatchShare share;
        public bool awake, asked, sheetTold, burnt, ropeTold;
        public float heardAt = -100f;
        public bool[] burned;
        public Mesh marks;
        public GameObject marksShown;
        public int marked, cut = -1;

        public void Ask(int deed, Vector3 local)
        {
            if (Shared.Crew && !Shared.Keeper) Shared.Send.ThingDeed(kept, deed, local);
            else Instance.Deed(this, deed, local);
        }
    }

    sealed class OnLoose
    {
        public Loose thing;
        public DryCargo fire;
        public string kept;
        public HostPatchShare share;
        public bool asked, stepped;
        public bool[] burned;
    }

    readonly List<OnRaft> rafts = new();
    readonly List<OnLoose> loose = new();
    readonly List<BurningThing> near = new();
    readonly List<Vector3> flamesAt = new();
    readonly Dictionary<ICrew, float> throwsNext = new();
    RaftFlames drawn;
    float nextLook, nextEmit, owed, handsNext;
    bool keeper, known, anyAwake, anyHalyard;

    public IReadOnlyList<OnRaft> Rafts => rafts;

    void Awake() => Instance = this;

    void OnDestroy()
    {
        foreach (var r in rafts) Forget(r.kept, r.fire.set);
        foreach (var l in loose) Forget(l.kept, l.fire.set);
        drawn?.Out();
        if (Instance == this) Instance = null;
    }

    static void Forget(string kept, Patches set)
    {
        if (PatchThings.Of(kept)?.set == set) PatchThings.Forget(kept);
    }

    public static bool IsRaft(Boat b) => b != null && b.design.awash && !b.design.carved && b.design.sailArea > 0f;

    public static string KeptAs(Boat b) => "the fire on " + b.name;

    public OnRaft Of(Boat b) => rafts.Find(r => r.boat == b);

    public OnRaft Nearest()
    {
        var cam = Camera.main;
        OnRaft best = null;
        float nearest = float.MaxValue;
        foreach (var r in rafts)
        {
            if (r.boat == null || r.boat.Stowed) continue;
            float d = cam != null ? (r.boat.transform.position - cam.transform.position).sqrMagnitude : 0f;
            if (d >= nearest) continue;
            nearest = d;
            best = r;
        }
        return best;
    }

    void Update()
    {
        using var cost = Cost.Of("RaftFires.Update");
        bool look = GameClock.Reached(nextLook);
        if (!look && !anyAwake && !anyHalyard) return;
        if (look)
        {
            nextLook = GameClock.Next(LooksEvery);
            Look();
        }
        if (anyHalyard) SailsDown();
        if (!anyAwake) return;
        if (keeper) Work();
        if (GameClock.Reached(nextEmit))
        {
            nextEmit = GameClock.Next(EmitsEvery);
            Emit();
        }
        WetHands();
    }

    void Look()
    {
        if (!known || keeper != Shared.Keeper)
        {
            known = true;
            keeper = Shared.Keeper;
            foreach (var r in rafts) (r.share, r.asked) = (new HostPatchShare(r.fire.set, keeper), false);
            foreach (var l in loose) (l.share, l.asked) = (new HostPatchShare(l.fire.set, keeper), false);
        }
        foreach (var b in Every<Boat>.All)
            if (IsRaft(b) && Of(b) == null) Join(b);
        for (int i = rafts.Count - 1; i >= 0; i--)
        {
            if (rafts[i].boat != null) continue;
            Forget(rafts[i].kept, rafts[i].fire.set);
            rafts.RemoveAt(i);
        }
        Cargo();
        bool awake = false;
        anyHalyard = false;
        foreach (var r in rafts)
        {
            if (r.boat.Stowed)
            {
                r.awake = false;
                continue;
            }
            if (!keeper && !r.asked && Shared.Crew)
            {
                r.asked = true;
                Shared.Send.ThingPatchesAsk(r.kept);
            }
            if (keeper && r.fire.Asleep) r.fire.Weather(LooksEvery, AirAt(r, false));
            r.fire.Laid(RaftMadeShown.HasMat(r.boat));
            if (keeper && r.fire.Black > 0) r.fire.WearOff(LooksEvery);
            if (keeper && Village.Instance != null && (r.fire.HalyardBurnt || r.fire.SheetBurnt) && ChafedLines.RenewsAt(r.boat.transform.position, Village.Instance.Hearth, r.boat.Afloat.TiedTo != null))
            {
                r.fire.Mend(false);
                r.boat.Tell("New ropes from the village: her sail can be raised again.");
            }
            bool flame = FlameNear(r);
            if (keeper && flame) r.fire.Wake();
            r.awake = keeper ? flame || !r.fire.Asleep : GameClock.Time - r.heardAt < KeepsAwake || r.fire.Hot;
            awake |= r.awake;
            Shows(r);
            anyHalyard |= r.fire.HalyardBurnt && !r.boat.remote;
        }
        foreach (var l in loose) awake |= l.fire.set.BurningCount > 0;
        if (anyAwake && !awake) drawn?.Out();
        anyAwake = awake;
    }

    void Join(Boat b)
    {
        var fire = new RaftFire();
        var r = new OnRaft { boat = b, fire = fire, kept = KeptAs(b), share = new HostPatchShare(fire.set, keeper), burned = new bool[fire.set.Count] };
        rafts.Add(r);
        PatchThings.Keep(r.kept, fire.set, message => Taken(r.share, message, () => r.heardAt = GameClock.Time, () => r.asked = false), () => Asked(r.share, r.kept), () =>
        {
            r.sheetTold = r.fire.SheetBurnt;
            r.fire.Loaded();
            Shows(r);
        }, (deed, local) => Deed(r, deed, local));
    }

    static void Taken(HostPatchShare share, byte[] message, System.Action heard, System.Action askAgain)
    {
        if (share.WorksThemOut) return;
        try
        {
            share.Take(message);
            heard();
        }
        catch (System.FormatException e)
        {
            Debug.LogWarning("PATCHES a raft's fire from the host would not read: " + e.Message);
            askAgain();
        }
    }

    static void Asked(HostPatchShare share, string kept)
    {
        if (!share.WorksThemOut) return;
        var whole = share.ForJoiner();
        if (whole != null && Shared.Together && Shared.Joined) Shared.Send.ThingPatches(kept, whole);
    }

    bool Known(Loose x)
    {
        foreach (var l in loose)
            if (l.thing == x) return true;
        return false;
    }

    void Joins(Loose x, PatchMaterial made)
    {
        var fire = new DryCargo(x.Id, made, x.Length);
        var l = new OnLoose { thing = x, fire = fire, kept = DryCargo.NameOf(x.Id), share = new HostPatchShare(fire.set, keeper), burned = new bool[fire.set.Count] };
        loose.Add(l);
        PatchThings.Keep(l.kept, fire.set, message => Taken(l.share, message, () => anyAwake = true, () => l.asked = false), () => Asked(l.share, l.kept));
    }

    void Cargo()
    {
        foreach (var r in rafts)
        {
            if (r.boat.Stowed) continue;
            foreach (var x in r.boat.Cargo)
            {
                if (x == null || DryCargo.Of(x.Kind) is not { } made || Known(x)) continue;
                Joins(x, made);
            }
        }
        for (int i = loose.Count - 1; i >= 0; i--)
        {
            var l = loose[i];
            bool stays = l.thing != null && (l.thing.State == LooseState.Aboard && l.thing.On is Boat on && IsRaft(on) || l.thing.State == LooseState.Held || l.fire.Hot);
            if (!stays)
            {
                Forget(l.kept, l.fire.set);
                loose.RemoveAt(i);
                continue;
            }
            if (keeper || l.asked || !Shared.Crew) continue;
            l.asked = true;
            Shared.Send.ThingPatchesAsk(l.kept);
        }
    }

    static bool Reaches(Torch t, Vector3 raft)
    {
        if (t == null || !t.Burning || (t.Head - raft).sqrMagnitude > TorchWithin * TorchWithin) return false;
        return t.Thing == null || t.Thing.State != LooseState.Stood || !Torches.OnAPost(t.Thing.Slot);
    }

    bool FlameNear(OnRaft r)
    {
        var at = r.boat.transform.position;
        foreach (var t in Torch.All)
            if (Reaches(t, at)) return true;
        foreach (var o in rafts)
            if (o != r && !o.boat.Stowed && o.fire.set.BurningCount > 0 && (o.boat.transform.position - at).sqrMagnitude < FireWithin * FireWithin) return true;
        foreach (var l in loose)
            if (l.fire.set.BurningCount > 0 && (l.thing.transform.position - at).sqrMagnitude < TorchWithin * TorchWithin) return true;
        if (PatchesShown.Instance is { Burning: > 0 } ship && (ship.transform.position - at).sqrMagnitude < 900f) return true;
        if (VillagePatches.Instance is { } village)
            foreach (var b in village.Buildings)
                if (b.set.BurningCount > 0 && (b.middle - at).magnitude < b.reach + FireWithin) return true;
        return false;
    }

    RaftAir AirAt(OnRaft r, bool waves = true)
    {
        var t = r.boat.transform;
        var at = t.position;
        float rain = 0f, sun = 0f;
        if (theSky.Here)
        {
            var l = theSky.WeatherAt(new Vector2(at.x, at.z));
            rain = Mathf.Max(l.Rain, l.rainSheet);
            sun = theSky.Hour > 6f && theSky.Hour < 18f ? Mathf.Clamp01(theSky.SunThroughHere) : 0f;
        }
        if (!theSea.Here) return new RaftAir(rain, sun, Vector3.zero, _ => float.NegativeInfinity);
        if (!waves) return new RaftAir(rain, sun, theSea.WindAt(at), _ => float.NegativeInfinity);
        var fore = t.forward;
        float half = r.boat.design.length * 0.5f;
        float bow = theSea.HeightAt(at + fore * half), middle = theSea.HeightAt(at), stern = theSea.HeightAt(at - fore * half);
        return new RaftAir(rain, sun, theSea.WindAt(at), p =>
        {
            float along = Mathf.Clamp(Vector3.Dot(p - at, fore) / half, -1f, 1f);
            return along >= 0f ? Mathf.Lerp(middle, bow, along) : Mathf.Lerp(middle, stern, -along);
        });
    }

    void PlaceAll()
    {
        foreach (var r in rafts)
        {
            if (!r.awake) continue;
            if (r.boat.Sail != null)
            {
                if (keeper && r.fire.Trim(r.boat.Sail.set, r.boat.Sail.Boom)) r.boat.Tell("The burning sail comes down over the side and hisses out.");
                else r.fire.Pose(r.boat.Sail.set, r.boat.Sail.Boom);
            }
            r.fire.Place(r.boat.transform.position, r.boat.transform.rotation);
        }
        foreach (var l in loose)
            if (l.thing != null) l.fire.Place(l.thing.transform.position, l.thing.transform.rotation);
    }

    void Work()
    {
        owed += GameClock.Step;
        float step = PatchRules.Default[PatchRule.StepSeconds];
        int most = StepsAFrame;
        while (owed >= step && most-- > 0)
        {
            owed -= step;
            StepAll();
        }
        if (owed > step * StepsAFrame) owed = 0f;
        for (int i = loose.Count - 1; i >= 0; i--)
        {
            var l = loose[i];
            Send(l.share, l.kept);
            if (!l.fire.Gone || l.thing == null || LooseThings.Instance == null) continue;
            LooseThings.Instance.Remove(l.thing);
            Forget(l.kept, l.fire.set);
            loose.RemoveAt(i);
        }
        foreach (var r in rafts)
        {
            if (!r.awake) continue;
            Send(r.share, r.kept);
        }
    }

    static void Send(HostPatchShare share, string kept)
    {
        if (!Shared.Together || !Shared.Joined) return;
        var due = share.Due();
        if (due != null) Shared.Send.ThingPatches(kept, due);
    }

    void StepAll()
    {
        using var cost = Cost.Of("RaftFires.Step");
        PlaceAll();
        foreach (var l in loose) l.stepped = false;
        foreach (var r in rafts)
        {
            if (!r.awake) continue;
            var air = AirAt(r);
            Aboard(r);
            foreach (var thing in near)
            {
                foreach (var t in Torch.All)
                    if (Reaches(t, r.boat.transform.position)) FireAcross.HoldTorch(thing, t.Head, air.wind);
                foreach (var other in near)
                    if (other != thing) Warm(other, thing, air.wind, FireAcross.Within);
                foreach (var o in rafts)
                    if (o != r && !o.boat.Stowed) Warm(o.fire, thing, air.wind, FireAcross.Alongside);
                if (PatchesShown.Instance is { Burning: > 0 } ship) Warm(ship, thing, air.wind);
                if (VillagePatches.Instance is { } village)
                    for (int k = 0; k < village.Buildings.Count; k++)
                        if (village.Buildings[k] is var b && b.set.BurningCount > 0 && (b.middle - thing.at).magnitude < b.reach + FireWithin) Warm(b, thing, air.wind);
            }
            Bailers(r);
            r.fire.Step(air);
            foreach (var l in loose)
            {
                if (l.stepped || !near.Contains(l.fire)) continue;
                l.stepped = true;
                l.fire.Step(air);
            }
        }
        foreach (var l in loose)
        {
            if (l.thing == null || l.stepped || !l.fire.Hot) continue;
            var at = l.thing.transform.position;
            float rain = theSky.Here ? theSky.WeatherAt(new Vector2(at.x, at.z)).Rain : 0f, sea = theSea.Here ? theSea.HeightAt(at) : float.NegativeInfinity;
            l.fire.Step(OnItsOwn(rain, sea, theSea.Here ? theSea.WindAt(at) : Vector3.zero));
        }
    }

    static RaftAir OnItsOwn(float rain, float sea, Vector3 wind) => new(rain, 0f, wind, _ => sea);

    void Aboard(OnRaft r)
    {
        near.Clear();
        near.Add(r.fire);
        foreach (var l in loose)
            if (l.thing != null && (ReferenceEquals(l.thing.On, r.boat) || l.thing.State == LooseState.Held && (l.thing.transform.position - r.boat.transform.position).sqrMagnitude < 9f)) near.Add(l.fire);
    }

    void Warm(PatchesShown ship, BurningThing to, Vector3 wind) => Warm(ship.Set, i => ship.transform.TransformPoint(ship.Set.PlaceOf(i)), to, wind, FireAcross.Alongside);

    void Warm(VillagePatches.Building b, BurningThing to, Vector3 wind) => Warm(b.set, i => b.World(b.set.PlaceOf(i)), to, wind, FireAcross.Alongside);

    void Warm(BurningThing from, BurningThing to, Vector3 wind, float reach)
    {
        if (from.set.BurningCount == 0) return;
        FireAcross.Flames(from, flamesAt, out float heat);
        FireAcross.Warm(flamesAt, heat, to, wind, reach);
    }

    void Warm(Patches from, System.Func<int, Vector3> at, BurningThing to, Vector3 wind, float reach)
    {
        if (from.BurningCount == 0) return;
        FireAcross.Flames(from, at, flamesAt, out float heat);
        FireAcross.Warm(flamesAt, heat, to, wind, reach);
    }

    void Bailers(OnRaft r)
    {
        foreach (var c in r.boat.Crew)
        {
            if (!c.Bailing || throwsNext.TryGetValue(c, out float at) && !GameClock.Reached(at) && at - GameClock.Time < RaftFire.BucketEvery) continue;
            if (!FireAcross.Aimed(near, r.boat.transform.TransformPoint(c.Place), Vector3.zero, RaftFire.BucketReach, out var on)) continue;
            throwsNext[c] = GameClock.Time + RaftFire.BucketEvery;
            FireAcross.Splash(near, on, RaftFire.BucketWide);
        }
        if (throwsNext.Count > 16) throwsNext.Clear();
    }

    void WetHands()
    {
        var me = Crews.Here;
        var cam = Camera.main;
        if (me == null || cam == null || !me.Aboard || !me.HandClosed || !me.HandsEmpty || !GameClock.Reached(handsNext)) return;
        foreach (var r in rafts)
        {
            if (!r.awake) continue;
            var local = r.boat.transform.InverseTransformPoint(me.transform.position);
            if (Mathf.Abs(local.x) > r.boat.design.beam * 0.6f || Mathf.Abs(local.z) > r.boat.design.length * 0.6f || Mathf.Abs(local.y) > 2.5f) continue;
            Aboard(r);
            if (!FireAcross.Aimed(near, r.boat.transform.TransformPoint(new Vector3(local.x, 0f, local.z)), cam.transform.forward, RaftFire.HandsReach, out var on)) return;
            handsNext = GameClock.Time + RaftFire.HandsEvery;
            r.Ask(DeedHands, r.boat.transform.InverseTransformPoint(on));
            return;
        }
    }

    void Deed(OnRaft r, int deed, Vector3 local)
    {
        if (!keeper || r.boat == null || r.boat.Stowed) return;
        r.fire.Wake();
        r.awake = anyAwake = true;
        if (r.boat.Sail != null) r.fire.Pose(r.boat.Sail.set, r.boat.Sail.Boom);
        r.fire.Place(r.boat.transform.position, r.boat.transform.rotation);
        Aboard(r);
        if (deed == DeedHands) FireAcross.Splash(near, r.boat.transform.TransformPoint(local), RaftFire.HandsWide);
        else if (deed == DeedLight) r.fire.LightTheFoot();
        else if (deed == DeedMend) r.fire.Whole();
        else if (deed == DeedDouse)
            foreach (var thing in near) thing.DouseAll();
    }

    public static void Struck(Boat boat)
    {
        if (Instance == null || !Instance.keeper || Instance.Of(boat) is not { } r) return;
        r.fire.Wake();
        r.awake = Instance.anyAwake = true;
        if (boat.Sail != null) r.fire.Pose(boat.Sail.set, boat.Sail.Boom);
        r.fire.Place(boat.transform.position, boat.transform.rotation);
        r.fire.Struck();
    }

    public static void NewSail(Boat boat)
    {
        if (Instance == null || Instance.Of(boat) is not { } r) return;
        r.fire.Mend(true);
        r.sheetTold = false;
        r.awake = Instance.anyAwake = true;
        Instance.Shows(r);
    }

    public static bool TakeBurntSheet(Boat boat)
    {
        if (Instance == null || !Instance.keeper || Instance.Of(boat) is not { } r) return false;
        bool burnt = r.fire.SheetBurnt, now = burnt && !r.sheetTold;
        r.sheetTold = burnt;
        return now;
    }

    void SailsDown()
    {
        foreach (var r in rafts)
        {
            if (r.boat == null || r.boat.Stowed || r.boat.remote || r.boat.Sail == null || !r.fire.HalyardBurnt) continue;
            r.boat.Sail.set = Mathf.Max(0f, r.boat.Sail.set - FallsAt * GameClock.Step);
        }
    }

    void Shows(OnRaft r)
    {
        var boat = r.boat;
        bool burning = r.fire.set.BurningCount > 0;
        if (burning && !r.burnt) boat.Tell("Fire! Throw water on it, let the halyard go, or jump.");
        r.burnt = burning;
        if (r.fire.HalyardBurnt && !r.ropeTold) boat.Tell("The halyard has burnt through. No sail until she has a new one: tie up at the village. The oars still work.");
        r.ropeTold = r.fire.HalyardBurnt;
        if (boat.Sail != null)
        {
            float share = r.fire.SailBurnt;
            if (share < boat.Sail.Burnt || share > 0f && boat.Rig.ClothIsNew) boat.Sail.NewCloth(boat.Rig.ClothArea, !boat.Rig.MastBroken);
            boat.Sail.Burn(share);
            int gone = r.fire.set.CountOf(r.fire.set.BurntThrough, r.fire.sail);
            if (gone != r.cut || boat.Rig.ClothIsNew && gone > 0)
            {
                r.cut = gone;
                boat.Rig.CutCloth(r.fire.GoneFromSail, gone == r.fire.sail.Count);
            }
        }
        int marked = RaftFireMarks.Signature(r.fire);
        if (marked == r.marked) return;
        r.marked = marked;
        Blacken(r);
    }

    static void Blacken(OnRaft r)
    {
        var verts = new List<Vector3>();
        var normals = new List<Vector3>();
        var uvs = new List<Vector2>();
        var tris = new List<int>();
        RaftFireMarks.Build(r.fire, verts, normals, uvs, tris);
        if (r.marksShown == null)
        {
            if (verts.Count == 0) return;
            r.marks = new Mesh { name = "What the fire blackened", hideFlags = HideFlags.DontSave };
            r.marksShown = new GameObject(r.marks.name);
            r.marksShown.transform.SetParent(r.boat.transform, false);
            r.marksShown.AddComponent<MeshFilter>().sharedMesh = r.marks;
            var shown = r.marksShown.AddComponent<MeshRenderer>();
            shown.sharedMaterial = BuildingKit.Of(KitLook.Tarred);
            shown.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }
        r.marksShown.SetActive(verts.Count > 0);
        r.marks.Clear();
        r.marks.SetVertices(verts);
        r.marks.SetNormals(normals);
        r.marks.SetUVs(0, uvs);
        r.marks.SetTriangles(tris, 0);
        r.marks.RecalculateBounds();
    }

    void Emit()
    {
        using var cost = Cost.Of("RaftFires.Emit");
        PlaceForTheEye();
        bool any = drawn != null;
        foreach (var r in rafts) any |= r.awake && r.fire.Hot;
        foreach (var l in loose) any |= l.fire.Hot;
        if (!any) return;
        drawn ??= new RaftFlames(transform);
        drawn.Begin();
        foreach (var r in rafts)
            if (r.awake) drawn.Draw(r.fire, r.burned, theSea.Here ? theSea.WindAt(r.boat.transform.position) : Vector3.zero);
        foreach (var l in loose)
            if (l.thing != null) drawn.Draw(l.fire, l.burned, theSea.Here ? theSea.WindAt(l.thing.transform.position) : Vector3.zero);
        drawn.End(EmitsEvery, theSky.Here ? Torches.Daylight(theSky.Hour) : 1f);
    }

    void PlaceForTheEye()
    {
        foreach (var r in rafts)
        {
            if (!r.awake) continue;
            if (!keeper && r.boat.Sail != null) r.fire.Pose(r.boat.Sail.set, r.boat.Sail.Boom);
            r.fire.Place(r.boat.transform.position, r.boat.transform.rotation);
        }
        foreach (var l in loose)
            if (l.thing != null) l.fire.Place(l.thing.transform.position, l.thing.transform.rotation);
    }
}
