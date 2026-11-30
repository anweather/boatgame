using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

[ExecuteAlways]
public partial class Islands : MonoBehaviour
{
    public Material material;
    public Material grass;
    [Tooltip("The palms' trunk and fronds, and the flax's leaves.")]
    public Material palmTrunk, palmLeaf, palmFrond;
    [Tooltip("The world's seed: it fixes which islands there are and each one's shape (D2).")]
    public int seed = 1;

    /// <summary>The islands in the scene, if there are any.</summary>
    public static Islands Instance { get; private set; }

    public static System.Func<IslandPlan, bool> Unlaid;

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
        foreach (var b in built.Values) Drop(b);
        built.Clear();
    }

    void OnEnable()
    {
        Instance = this;
        foreach (var s in RaisingStep.ByRaise) s.Begin(this);
        Look(true);
    }

    void OnDisable()
    {
        foreach (var s in RaisingStep.ByRaise) s.End(this);
        if (Instance == this)
        {
            Instance = null;
            IslandPlan.FocusSeed = IslandPlan.AnySeed;
        }
        foreach (var b in built.Values) Drop(b);
        built.Clear();
    }

    void OnValidate()
    {
        if (isActiveAndEnabled) rebuild = true;
    }

    bool rebuild, outlineNear;

    void Update()
    {
        using var cost = Cost.Of("Islands.Update");
        Instance = this;
        if (rebuild)
        {
            rebuild = false;
            askedAt.Clear();
            nearBy.Clear();
            outlineAsked.Clear();
            foreach (var b in built.Values) Drop(b);
            built.Clear();
        }
        Look(!Application.isPlaying || GameClock.Scripted);
        GoOnRaising();
        Later();
        ShowNearOrFar();
        LodsFollowTheView();
        foreach (var s in RaisingStep.ByRaise) s.EveryFrame(this);
        Draw();
    }

    void Draw()
    {
        var eye = Camera.main;
        foreach (int round in RaisingStep.DrawRounds)
            foreach (var b in built.Values)
            {
                if (b.root == null || b.raising != null) continue;
                foreach (var s in RaisingStep.ByRaise)
                    if (s.DrawRound == round) s.Draw(b, eye);
            }
    }

    void Later()
    {
        foreach (var b in built.Values)
            if (b.later != null && b.root != null && !b.later.MoveNext()) b.later = null;
    }

    void ShowNearOrFar()
    {
        foreach (var b in built.Values)
        {
            if (b.root == null || b.parts == null) continue;
            bool show = ShouldShow(b);
            if (show == b.shown) continue;
            b.shown = show;
            foreach (var part in b.parts)
                if (part != null) part.forceRenderingOff = !show;
        }
    }

    bool ShouldShow(RaisedIsland b)
    {
        if (eyes.Count == 0) return b.shown;
        float away = (b.plan.centre - eyes[0]).magnitude;
        foreach (var s in RaisingStep.ByRaise)
            if (s.HidesNear(b, away)) return false;
        return true;
    }

    public bool ShowsNear(IslandPlan plan) => built.TryGetValue(Key(plan), out var b) && b.root != null && b.parts != null && b.shown;

    void LodsFollowTheView()
    {
        var cam = Camera.main;
        if (cam == null || Mathf.Abs(cam.fieldOfView - lodsFor) < LodsFollowWithin) return;
        lodsFor = cam.fieldOfView;
        foreach (var b in built.Values)
            foreach (var l in b.lods)
                if (l.group != null) l.Set(lodsFor);
    }

    /// <summary>The ground's height (world y) at a point, of whichever island's ground it is on; the deep sea elsewhere.</summary>
    public float HeightAt(Vector2 xz)
    {
        foreach (var b in built.Values)
        {
            var d = xz - b.plan.centre;
            if (Mathf.Abs(d.x) < b.plan.half && Mathf.Abs(d.y) < b.plan.half) return b.plan.Height(xz);
        }
        return -100f;
    }

    public Renderer GroundPartAt(Vector2 xz)
    {
        foreach (var b in built.Values)
        {
            var d = xz - b.plan.centre;
            if (Mathf.Abs(d.x) < b.plan.half && Mathf.Abs(d.y) < b.plan.half && b.ground != null) return b.ground;
        }
        return null;
    }

    public bool SolidAt(Vector2 xz)
    {
        foreach (var b in built.Values)
        {
            var d = xz - b.plan.centre;
            if (Mathf.Abs(d.x) < b.plan.half && Mathf.Abs(d.y) < b.plan.half) return b.root != null && b.solid && b.collider != null;
        }
        return false;
    }

    public IslandPlan PlanAt(Vector2 xz)
    {
        foreach (var b in built.Values)
        {
            var d = xz - b.plan.centre;
            if (Mathf.Abs(d.x) < b.plan.half && Mathf.Abs(d.y) < b.plan.half) return b.plan;
        }
        return null;
    }

    public bool IsGround(Collider c)
    {
        if (c == null) return false;
        foreach (var b in built.Values)
            if (b.collider == c) return true;
        return false;
    }

    /// <summary>The plans of the islands built or being built now.</summary>
    public IEnumerable<IslandPlan> Plans
    {
        get
        {
            foreach (var b in built.Values) yield return b.plan;
        }
    }

    /// <summary>Whether every island near the view is built, collider and all.</summary>
    public bool Ready
    {
        get
        {
            if (outlineNear) return false;
            foreach (var b in built.Values)
                if (b.root == null || b.raising != null || !b.solid || b.later != null || b.shown != ShouldShow(b) || b.shown && Unlaid != null && Unlaid(b.plan)) return false;
            return true;
        }
    }

    RaisedIsland Begun(RaisedIsland b)
    {
        b.making = Task.Run(() => Make(b));
        return b;
    }

    // Which islands should be here, and the next step of each one's building. `atOnce`: wait for the
    // work (out of Play mode, where nothing ticks to pick it up later).
    void Look(bool atOnce)
    {
        Eyes(eyes);
        IslandPlan.Focus = eyes[0];
        IslandPlan.FocusSeed = seed;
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
                built[key] = Begun(new RaisedIsland(plan, seed));
            }
        }
        gone.Clear();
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
                if (atOnce) b.making.Wait();
                if (b.making.IsFaulted) Debug.LogException(b.making.Exception);
                if (b.making.IsCompleted && !b.making.IsFaulted) Raise(b, atOnce);
            }
            else if (!b.solid && b.baking != null && b.baking.IsCompleted) CollideNext(b);
        }
        foreach (long key in gone)
        {
            Drop(built[key]);
            built.Remove(key);
        }
        foreach (var s in RaisingStep.ByRaise) s.Looked(this, eyes[0]);
    }

    readonly List<Vector2> eyes = new();

    public static void Eyes(List<Vector2> into)
    {
        into.Clear();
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

    static void Make(RaisedIsland b)
    {
        IslandPlan.MakingBegins();
        b.makingFrom = GameClock.WorkerSeconds;
        try
        {
            foreach (var s in RaisingStep.ByMake) s.Make(b);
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
        var plan = b.plan;
        b.root = new GameObject($"Island ({plan.kind})") { hideFlags = HideFlags.DontSave | HideFlags.NotEditable };
        b.root.transform.SetParent(transform, false);
        b.root.transform.position = new Vector3(plan.centre.x, 0f, plan.centre.y);
        var steps = RaiseSteps(b);
        b.raising = steps;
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
            using var cost = Cost.Of(s.Raising);
            s.Raise(b);
        }
        b.raising = null;
    }

    void GoOnRaising()
    {
        foreach (var b in built.Values)
        {
            if (b.root == null || b.raising == null) continue;
            b.raising.MoveNext();
            if (b.raising == null) RaisingDone(b, false);
            return;
        }
    }

    void RaisingDone(RaisedIsland b, bool atOnce)
    {
        b.raising = null;
        b.parts = b.root.GetComponentsInChildren<Renderer>();
        b.later = Later(b);
        if (atOnce)
        {
            while (b.later.MoveNext()) { }
            b.later = null;
        }

        if (atOnce) Collide(b);
        else
        {
            var ids = new List<EntityId>();
            foreach (var s in RaisingStep.ByRaise)
                if (s.Solid(b) is { } mesh) ids.Add(mesh.GetEntityId());
            b.baking = Task.Run(() =>
            {
                foreach (var id in ids) Physics.BakeMesh(id, false);
            });
        }
    }

    static void CollideNext(RaisedIsland b)
    {
        var steps = RaisingStep.ByRaise;
        if (b.collided < steps.Length)
        {
            var s = steps[b.collided++];
            using var cost = Cost.Of(s.Colliding);
            s.Collide(b);
        }
        if (b.collided >= steps.Length) b.solid = true;
    }

    static void Collide(RaisedIsland b)
    {
        foreach (var s in RaisingStep.ByRaise)
        {
            using var cost = Cost.Of(s.Colliding);
            s.Collide(b);
        }
        b.solid = true;
    }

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
    }

    public void Keep(RaisedIsland b, IslandLods l)
    {
        b.lods.Add(l);
        l.Set(lodsFor);
    }

    static void Drop(RaisedIsland b)
    {
        RaisedIsland.Destroy(b.root);
        b.raising = null;
        if (b.owner != null)
            foreach (var s in RaisingStep.ByRaise) s.Drop(b);
        b.root = null;
        b.later = null;
    }
}
