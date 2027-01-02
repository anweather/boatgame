using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

[ExecuteAlways]
public partial class Islands : MonoBehaviour, IGroundHere
{
    public Material material;
    public Material grass;
    [Tooltip("The palms' trunk and fronds, and the flax's leaves.")]
    public Material palmTrunk, palmLeaf, palmFrond;
    [Tooltip("The world's seed: it fixes which islands there are and each one's shape (D2).")]
    public int seed = GroundHere.FirstSeed;

    public int Seed => seed;

    static Islands instance;

    public static Islands Instance
    {
        get => instance;
        private set => GroundHere.Now = instance = value;
    }

    public static System.Func<IslandPlan, bool> Unlaid, UnlaidIsle;

    public const float LodsFollowWithin = 1f;
    float lodsFor = 60f;

    readonly Dictionary<long, RaisedIsland> built = new();
    readonly List<List<IslandPlan>> nearBy = new();
    readonly List<Vector2> askedAt = new();
    readonly List<bool> outlineAsked = new();
    public const float AskAgainPast = 100f;
    readonly List<long> gone = new();
    readonly Dictionary<System.Type, object> kept = new();

    static long Key(IslandPlan p) => ((long)Mathf.RoundToInt(p.centre.x) << 32) ^ (uint)Mathf.RoundToInt(p.centre.y);

    public T Kept<T>() where T : class, new()
    {
        if (!kept.TryGetValue(typeof(T), out var o)) kept[typeof(T)] = o = new T();
        return (T)o;
    }

    public Dictionary<long, RaisedIsland>.ValueCollection Raised => built.Values;

    public int Built => built.Count;

    public void DropAll()
    {
        leaving.All();
        foreach (var b in built.Values) Drop(b);
        built.Clear();
    }

    readonly LeavesWhenDone<RaisedIsland> leaving = new(InHand, OutOfSight, Drop);

    static bool InHand(RaisedIsland b)
    {
        if (b.baking is { IsCompleted: false }) return true;
        foreach (var bake in b.bakes)
            if (!bake.IsCompleted) return true;
        foreach (var s in RaisingStep.ByRaise)
            if (s.InHand(b)) return true;
        return false;
    }

    static void OutOfSight(RaisedIsland b)
    {
        b.letGo = true;
        if (b.root != null) b.root.SetActive(false);
    }

    void OnEnable()
    {
        Instance = this;
        sourcesSeen = IslandPlan.Sources;
        foreach (var s in RaisingStep.ByRaise) s.Begin(this);
        Look(!HeldInTheDark);
    }

    static bool HeldInTheDark => Application.isPlaying && (LowWork.InTheDark || SavedStart.Now != null) && FindFirstObjectByType<Castaway>() != null;

    void OnDisable()
    {
        foreach (var s in RaisingStep.ByRaise) s.End(this);
        if (Instance == this)
        {
            Instance = null;
            IslandPlan.FocusSeed = IslandPlan.AnySeed;
        }
        DropAll();
    }

    void OnValidate()
    {
        if (isActiveAndEnabled) rebuild = true;
    }

    bool rebuild, outlineNear;
    int sourcesSeen;

    void Update()
    {
        using var cost = Cost.Of("Islands.Update");
        Instance = this;
        if (rebuild || sourcesSeen != IslandPlan.Sources)
        {
            rebuild = false;
            sourcesSeen = IslandPlan.Sources;
            askedAt.Clear();
            nearBy.Clear();
            outlineAsked.Clear();
            DropAll();
        }
        Look(!Application.isPlaying || GameClock.Scripted);
        GoOnRaising();
        Later();
        Dress();
        ShowNearOrFar();
        LodsFollowTheView();
        foreach (var s in RaisingStep.ByRaise) s.EveryFrame(this);
        Draw();
    }

    void Draw()
    {
        if (ShutIn.Now) return;
        var eye = Camera.main;
        foreach (int round in RaisingStep.DrawRounds)
            foreach (var b in built.Values)
            {
                if (b.root == null || !b.Stands) continue;
                foreach (var s in RaisingStep.ByRaise)
                {
                    if (s.DrawRound != round) continue;
                    if (!b.shown)
                    {
                        s.Draw(b, eye);
                        continue;
                    }
                    using var cost = Cost.Of(s.Drawing);
                    s.Draw(b, eye);
                }
            }
    }

    void Later()
    {
        nearestFirst.Clear();
        foreach (var b in built.Values)
            if (b.later != null && b.root != null) nearestFirst.Add(b);
        if (nearestFirst.Count == 0 || !FrameShare.Now.Begin("Islands.Later", GameClock.Frame, GameClock.WorkerSeconds, true)) return;
        if (nearestFirst.Count > 1) nearestFirst.Sort(nearer ??= (a, b) => Off(a).CompareTo(Off(b)));
        foreach (var b in nearestFirst)
        {
            LaterSome(b);
            if (!FrameShare.Now.Left(GameClock.WorkerSeconds)) break;
        }
        FrameShare.Now.End(GameClock.WorkerSeconds);
    }

    readonly List<RaisedIsland> nearestFirst = new();
    System.Comparison<RaisedIsland> nearer;

    float Off(RaisedIsland b) => (b.plan.centre - eyes[0]).magnitude - b.plan.half;

    static void LaterSome(RaisedIsland b)
    {
        double from = GameClock.WorkerSeconds;
        do
            if (!b.later.MoveNext()) b.later = null;
        while (b.later != null && FrameShare.Now.InTheDark && (GameClock.WorkerSeconds - from) * 1000.0 < FrameShare.DarkMs);
        if (!b.shown) Unseen(b);
    }

    void Dress()
    {
        foreach (var b in built.Values)
        {
            float away = eyes.Count > 0 ? Mathf.Max(0f, (b.plan.centre - eyes[0]).magnitude - b.plan.half) : 0f;
            bool painting = false, stood = b.coming.Stands;
            foreach (var s in RaisingStep.ByRaise) painting |= s.LeavesPainting(b, away);
            bool plain = b.coming.GivesUpOnLeaves(painting, GameClock.WorkerSeconds);
            if (plain) Debug.LogWarning($"ISLAND LEAVES not painted within {LandComing.LeavesWaited:0} s: {b.plan.kind} is seen in its plain shapes until they are");
            else if (!stood && b.coming.Stands && b.coming.Waited > 0.0) Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "ISLAND LEAVES waited for: {0} seen {1:0.00} s after it was solid", b.plan.kind, b.coming.Waited));
        }
    }

    void ShowNearOrFar()
    {
        float high = EyeHigh();
        foreach (var b in built.Values)
        {
            if (b.root == null || b.parts == null) continue;
            bool show = !ShutIn.Now && ShouldShow(b, high);
            if (!b.coming.Changes(show)) continue;
            if (b.later != null) b.parts = b.root.GetComponentsInChildren<Renderer>();
            foreach (var part in b.parts)
                if (part != null) part.forceRenderingOff = !b.shown;
        }
    }

    public static float EyeHigh()
    {
        var cam = Application.isPlaying && StartPlace.Eye != null ? null : Camera.main;
        return cam != null ? cam.transform.position.y : 0f;
    }

    bool ShouldShow(RaisedIsland b, float eyeHigh)
    {
        if (eyes.Count == 0) return b.shown;
        float away = Reach.Away(b.plan.centre, eyes[0], FarGrown.Over(eyeHigh, b.plan.peak));
        foreach (var s in RaisingStep.ByRaise)
            if (s.HidesNear(b, away)) return false;
        return true;
    }

    public bool ShowsNear(IslandPlan plan) => built.TryGetValue(Key(plan), out var b) && b.root != null && b.coming.ShownWhole;

    void LodsFollowTheView()
    {
        var cam = Camera.main;
        if (cam == null || Mathf.Abs(cam.fieldOfView - lodsFor) < LodsFollowWithin) return;
        lodsFor = cam.fieldOfView;
        foreach (var b in built.Values)
            foreach (var l in b.lods)
                if (l.group != null) l.Set(lodsFor);
    }

    RaisedIsland Under(Vector2 xz) => IslandPlan.GroundUnder(built.Values, b => b.plan, xz);

    public RaisedIsland At(Vector2 xz) => Under(xz) is { Stands: true } island ? island : null;

    public float HeightAt(Vector2 xz) => Under(xz)?.plan is { GroundMade: true } plan ? plan.Standing(xz) : GroundHere.NoGround;

    public Renderer GroundPartAt(Vector2 xz) => Under(xz)?.ground;

    public bool SolidAt(Vector2 xz)
    {
        var b = Under(xz);
        if (b == null || b.root == null || !b.solid || b.collider == null) return false;
        foreach (var s in RaisingStep.ByRaise)
            if (!s.SolidAt(b, xz - b.plan.centre)) return false;
        return true;
    }

    public bool CannotBeMadeAt(Vector2 xz) => Under(xz)?.making is { IsFaulted: true };

    public (int done, int all) Work
    {
        get
        {
            int done = 0;
            foreach (var b in built.Values) done += b.WorkDone;
            return (done, built.Count * RaisedIsland.WorkInAll);
        }
    }

    public IslandPlan PlanAt(Vector2 xz) => Under(xz)?.plan;

    public bool IsGround(Collider c)
    {
        if (c == null) return false;
        foreach (var b in built.Values)
            if (c is MeshCollider m && b.colliders.Contains(m)) return true;
        return false;
    }

    public IEnumerable<IslandPlan> Plans
    {
        get
        {
            foreach (var b in built.Values) yield return b.plan;
        }
    }

    public bool Ready
    {
        get
        {
            if (!Standing) return false;
            foreach (var b in built.Values)
                foreach (var s in RaisingStep.ByRaise)
                    if (s.Busy(b)) return false;
            return true;
        }
    }

    public bool Standing
    {
        get
        {
            if (outlineNear) return false;
            foreach (var b in built.Values)
                if (b.root == null || b.raising != null || !b.solid || b.later != null || b.shown != ShouldShow(b, EyeHigh()) || b.shown && (Unlaid != null && Unlaid(b.plan) || UnlaidIsle != null && UnlaidIsle(b.plan))) return false;
            return true;
        }
    }

    public (bool known, IslandPlan under) Planned(Vector2 xz)
    {
        if (nearBy.Count == 0) return default;
        foreach (var plan in nearBy[0])
            if (plan.Covers(xz) && (plan.outline || plan.coarse)) return default;
        return (true, IslandPlan.GroundUnder(nearBy[0], p => p, xz));
    }

    public bool LaidAt(Vector2 xz) => UnlaidIsle == null || Under(xz) is not { } b || !UnlaidIsle(b.plan);

    public bool SeenFrom(Vector2 xz, out bool farStandsIn, bool onLand = true)
    {
        farStandsIn = !outlineNear;
        bool all = !outlineNear;
        var under = Under(xz);
        if (onLand && (under == null || !under.solid || under.later != null)) return farStandsIn = false;
        foreach (var b in built.Values)
        {
            if (b == under || b.Stands) continue;
            all = false;
            farStandsIn &= FarShapes.Has(new IslandSeen(b.plan));
        }
        return all;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void MadeBelowTheGame()
    {
        LowWork.Below = true;
        if (!Application.isEditor) Application.quitting += EndTheLowWork;
    }

    const double LowWorkEndsWithin = 0.5;

    static void EndTheLowWork()
    {
        double began = GameClock.WorkerSeconds;
        int working = LowWork.Threads.End(LowWorkEndsWithin, () => GameClock.WorkerSeconds);
        Debug.Log($"QUIT the low work: {LowWork.Threads.Count - working} of {LowWork.Threads.Count} threads ended in {(int)((GameClock.WorkerSeconds - began) * 1000.0)} ms");
    }

    RaisedIsland Begun(RaisedIsland b)
    {
        b.making = LowWork.Run(() => Make(b));
        return b;
    }

    readonly List<RaisedIsland> unmade = new();
    readonly List<(float rank, bool begun)> turns = new();
    readonly EyeGoing going = new();

    void BeginInTurn(bool atOnce)
    {
        unmade.Clear();
        turns.Clear();
        foreach (var b in built.Values)
        {
            if (b.making is { IsCompleted: true }) continue;
            unmade.Add(b);
            turns.Add((WhoComesFirst.Rank(b.plan.centre - eyes[0], b.plan.half, going.Pace), b.making != null));
        }
        IslandWorld.Current.Unmade = MakingTurns.Nearest(turns);
        for (int k = 0; k < unmade.Count; k++)
        {
            var b = unmade[k];
            if (b.making != null) continue;
            if (!atOnce && !MakingTurns.Due(turns, k, IslandWorld.ForTwo)) continue;
            if (!atOnce && MakingTurns.Before(turns, k) == 0) b.making = LowWork.First(() => Make(b));
            else Begun(b);
        }
    }

    void Look(bool atOnce)
    {
        Eyes(eyes);
        IslandPlan.Focus = World.Of(eyes[0]);
        IslandPlan.FocusSeed = seed;
        IslandWorld.Current.Going = going.Look(eyes[0], GameClock.WorkerSeconds);
        if (Camera.main != null) IslandPlan.FocusHeight = Camera.main.transform.position.y;
        outlineNear = false;
        for (int e = 0; e < eyes.Count; e++)
        {
            var at = eyes[e];
            if (e >= nearBy.Count)
            {
                nearBy.Add(new List<IslandPlan>());
                askedAt.Add(new Vector2(float.MaxValue, float.MaxValue));
                outlineAsked.Add(true);
            }
            if (outlineAsked[e] || (askedAt[e] - at).sqrMagnitude > AskAgainPast * AskAgainPast)
            {
                IslandPlan.Near(seed, at, Reach.BuildWithin + AskAgainPast, nearBy[e]);
                askedAt[e] = at;
                outlineAsked[e] = false;
                foreach (var plan in nearBy[e]) outlineAsked[e] |= plan.outline || plan.coarse;
            }
            foreach (var plan in nearBy[e])
            {
                if ((plan.centre - at).magnitude - plan.half > Reach.BuildWithin) continue;
                if (plan.outline || plan.coarse)
                {
                    outlineNear = true;
                    continue;
                }
                long key = Key(plan);
                if (built.ContainsKey(key)) continue;
                leaving.AtOnce(key);
                built[key] = HomeAhead.Take(plan, seed) ?? new RaisedIsland(plan, seed);
            }
        }
        BeginInTurn(atOnce);
        gone.Clear();
        hardening.Clear();
        foreach (var pair in built)
        {
            var b = pair.Value;
            float away = float.MaxValue;
            foreach (var at in eyes) away = Mathf.Min(away, (b.plan.centre - at).magnitude - b.plan.half);
            if (away > Reach.DropBeyond)
            {
                gone.Add(pair.Key);
                continue;
            }
            if (b.root != null && b.raising != null) continue;
            if (b.root == null)
            {
                if (b.making == null) continue;
                if (atOnce) b.making.Wait();
                if (b.making.IsFaulted && !b.FaultSaid) Debug.LogException(b.making.Exception);
                b.FaultSaid = b.making.IsFaulted;
                if (b.making.IsCompleted && !b.making.IsFaulted) Raise(b, atOnce);
            }
            else if (!b.coming.Solid && b.baking != null && b.baking.IsCompleted) hardening.Add(b);
        }
        Harden();
        foreach (long key in gone)
        {
            var b = built[key];
            built.Remove(key);
            if (atOnce) Drop(b);
            else leaving.Go(key, b);
        }
        leaving.Look();
        foreach (var s in RaisingStep.ByRaise) s.Looked(this, eyes[0]);
    }

    readonly List<RaisedIsland> hardening = new();

    void Harden()
    {
        if (hardening.Count == 0 || !FrameShare.Now.Begin("Islands.Collide", GameClock.Frame, GameClock.WorkerSeconds, true)) return;
        if (hardening.Count > 1) hardening.Sort(nearer ??= (a, b) => Off(a).CompareTo(Off(b)));
        foreach (var b in hardening)
        {
            CollideSome(b);
            if (!FrameShare.Now.Left(GameClock.WorkerSeconds)) break;
        }
        FrameShare.Now.End(GameClock.WorkerSeconds);
    }

    readonly List<Vector2> eyes = new();

    public static void Eyes(List<Vector2> into)
    {
        into.Clear();
        if (Application.isPlaying && StartPlace.Eye is { } start) into.Add(start);
        if (into.Count > 0) return;
        var main = Camera.main;
        if (Application.isPlaying || main != null) into.Add(main != null ? new Vector2(main.transform.position.x, main.transform.position.z) : Vector2.zero);
#if UNITY_EDITOR
        var scene = UnityEditor.SceneView.lastActiveSceneView;
        if (!Application.isPlaying && scene != null && scene.camera != null) into.Add(new Vector2(scene.camera.transform.position.x, scene.camera.transform.position.z));
#endif
        if (into.Count == 0) into.Add(Vector2.zero);
    }

    public static int GridPoints(IslandPlan plan, out float step) => plan.GridPoints(out step);

    public static RaisedIsland Make(IslandPlan plan, int worldSeed)
    {
        var b = new RaisedIsland(plan, worldSeed);
        Make(b);
        return b;
    }

    internal static void Make(RaisedIsland b)
    {
        IslandPlan.MakingBegins();
        b.makingFrom = GameClock.WorkerSeconds;
        try
        {
            RaisingStep.MakeAll(b, () => GameClock.WorkerSeconds, () => b.letGo);
        }
        finally
        {
            b.makingTo = GameClock.WorkerSeconds;
            IslandPlan.MakingEnds();
        }
    }

    void Raise(RaisedIsland b, bool atOnce)
    {
        b.owner = this;
        b.raisingFrom = GameClock.WorkerSeconds;
        var plan = b.plan;
        b.root = new GameObject($"Island ({plan.kind})") { hideFlags = HideFlags.DontSave | HideFlags.NotEditable };
        b.root.transform.SetParent(transform, false);
        b.root.transform.position = new Vector3(plan.centre.x, 0f, plan.centre.y);
        var steps = RaiseSteps(b);
        b.raising = steps;
        b.coming.Begins(atOnce);
        if (!atOnce) return;
        while (steps.MoveNext()) { }
        RaisingDone(b, true);
    }

    static IEnumerator RaiseSteps(RaisedIsland b)
    {
        bool first = true;
        foreach (var s in RaisingStep.ByRaise)
        {
            if (!first) yield return null;
            first = false;
            var parts = s.RaiseInParts(b).GetEnumerator();
            while (true)
            {
                bool more;
                using (Cost.Of(s.Raising)) more = parts.MoveNext();
                if (!more) break;
                yield return null;
            }
            b.raisedSteps++;
            Bake(b, s);
        }
        b.raising = null;
    }

    void GoOnRaising()
    {
        while (NextToRaise() is { } b)
        {
            if (!FrameShare.Now.Begin("Islands.GoOnRaising", GameClock.Frame, GameClock.WorkerSeconds)) return;
            bool more;
            do
            {
                b.raising.MoveNext();
                more = FrameShare.Now.More(GameClock.WorkerSeconds);
            }
            while (more && b.raising != null);
            Unseen(b);
            if (b.raising == null) RaisingDone(b, false);
            FrameShare.Now.End(GameClock.WorkerSeconds);
            if (!more) return;
        }
    }

    static readonly List<Renderer> coming = new();

    static void Unseen(RaisedIsland b)
    {
        b.root.GetComponentsInChildren(coming);
        foreach (var part in coming) part.forceRenderingOff = true;
        coming.Clear();
    }

    RaisedIsland NextToRaise()
    {
        RaisedIsland next = null;
        float nearest = float.MaxValue;
        foreach (var b in built.Values)
        {
            if (b.root == null || b.raising == null) continue;
            float away = (b.plan.centre - eyes[0]).magnitude - b.plan.half;
            if (away >= nearest) continue;
            nearest = away;
            next = b;
        }
        return next;
    }

    void RaisingDone(RaisedIsland b, bool atOnce)
    {
        b.raising = null;
        b.parts = b.root.GetComponentsInChildren<Renderer>();
        b.coming.AllHandedOver();
        b.later = Later(b);
        if (atOnce)
        {
            while (b.later.MoveNext()) { }
            b.later = null;
        }

        if (atOnce) Collide(b);
        else
        {
            foreach (var s in RaisingStep.ByRaise) Bake(b, s);
            b.baking = Task.WhenAll(b.bakes);
        }
    }

    static void Bake(RaisedIsland b, RaisingStep s)
    {
        var ids = new List<EntityId>();
        foreach (var mesh in s.Solids(b) ?? System.Array.Empty<Mesh>())
            if (mesh != null && b.baked.Add(mesh.GetEntityId())) ids.Add(mesh.GetEntityId());
        if (ids.Count == 0) return;
        b.bakes.Add(LowWork.First(() =>
        {
            foreach (var id in ids)
            {
                if (b.letGo) return;
                Physics.BakeMesh(id, false);
            }
        }));
    }

    static void CollideSome(RaisedIsland b)
    {
        double from = GameClock.WorkerSeconds;
        do CollideNext(b);
        while (!b.coming.Solid && FrameShare.Now.InTheDark && (GameClock.WorkerSeconds - from) * 1000.0 < FrameShare.DarkMs);
    }

    static void CollideNext(RaisedIsland b)
    {
        var steps = RaisingStep.ByRaise;
        if (b.collided < steps.Length)
        {
            var s = steps[b.collided];
            b.colliding ??= s.CollideInParts(b).GetEnumerator();
            using var cost = Cost.Of(s.Colliding);
            if (b.colliding.MoveNext()) return;
            b.colliding = null;
            b.collided++;
        }
        if (b.collided >= steps.Length)
        {
            b.coming.AllSolid();
            Debug.Log(RaisedSaid(b));
        }
    }

    public static string RaisedSaid(RaisedIsland b)
    {
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        var steps = new System.Text.StringBuilder();
        foreach (var (step, seconds) in b.madeSteps) if (seconds >= 0.005) steps.Append(string.Format(inv, " {0} {1:0.00}", step, seconds));
        return string.Format(inv, "ISLAND RAISED {0}{1}: made in {2:0.00} s ({3} ), raised and solid {4:0.00} s after, {5:0.0} s from the game's start", b.plan.kind, b.plan.Grown != null ? " (grown home)" : "", b.makingTo - b.makingFrom, steps.ToString().TrimStart(), GameClock.WorkerSeconds - b.raisingFrom, GameClock.RealSeconds);
    }

    static void Collide(RaisedIsland b)
    {
        foreach (var s in RaisingStep.ByRaise)
        {
            using var cost = Cost.Of(s.Colliding);
            foreach (var _ in s.CollideInParts(b)) { }
            b.collided++;
        }
        b.coming.AllSolid();
        Debug.Log(RaisedSaid(b));
    }

    public const double LetGoMsAFrame = 1.0;

    IEnumerator Later(RaisedIsland b)
    {
        foreach (var s in RaisingStep.ByRaise)
        {
            var steps = s.Later(b).GetEnumerator();
            while (true)
            {
                bool more;
                using (Cost.Of(s.LaterName)) more = steps.MoveNext();
                if (!more) break;
                yield return null;
            }
        }

        b.parts = b.root.GetComponentsInChildren<Renderer>();
        foreach (var part in b.parts)
            if (part != null) part.forceRenderingOff = !b.shown;
        var solids = new HashSet<Mesh>();
        foreach (var s in RaisingStep.ByRaise)
            foreach (var mesh in s.Solids(b))
                if (mesh != null) solids.Add(mesh);
        var letting = new MeshCopies.Letting(b.root.transform, solids, DrawnApart(b));
        while (true)
        {
            letting.Step(LetGoMsAFrame);
            if (letting.Done) break;
            yield return null;
        }
    }

    static IEnumerable<Mesh> DrawnApart(RaisedIsland b)
    {
        foreach (var s in RaisingStep.ByRaise)
            foreach (var mesh in s.DrawnApart(b)) yield return mesh;
    }

    public void Keep(RaisedIsland b, IslandLods l)
    {
        b.lods.Add(l);
        l.Set(lodsFor);
    }

    static void Drop(RaisedIsland b)
    {
        b.letGo = true;
        foreach (var bake in b.bakes) bake.Wait();
        b.baking?.Wait();
        RaisedIsland.Destroy(b.root);
        b.raising = b.colliding = null;
        if (b.owner != null)
            foreach (var s in RaisingStep.ByRaise) s.Drop(b);
        else b.making?.ContinueWith(_ => RaisingStep.TakeAllBack(b), TaskScheduler.Default);
        b.root = null;
        b.later = null;
    }
}
