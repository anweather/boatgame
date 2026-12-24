using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// What one finds on the islands of spires (brief 427, SpireFinds), in the sailing world, only with -spire-isles: laid on a low worker as the island is raised, on the ground as it is drawn, and drawn as any small place is (SmallPlaceShown); its ropes are climbed as a town's ladders are (TownWalk.Ladders); gone again with its island.
public sealed class SpireFindsInWorld : MonoBehaviour
{
    public const float LookEvery = 0.5f;
    public const int SightMost = 24000;

    sealed class Found
    {
        public Task<SmallPlace> making;
        public SmallPlaceShown shown;
        public Lazy<ClimbLine[]> ropes;
    }

    readonly Dictionary<RaisedIsland, Found> found = new();
    readonly List<RaisedIsland> gone = new();
    float nextLook;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (!SpireSwitch.On) return;
        var go = new GameObject("What one finds on the spires");
        DontDestroyOnLoad(go);
        go.AddComponent<SpireFindsInWorld>();
    }

    void OnEnable() => TownWalk.Ladders += RopesBy;

    void OnDisable() => TownWalk.Ladders -= RopesBy;

    IReadOnlyList<ClimbLine> RopesBy(Vector3 at)
    {
        foreach (var (isle, laid) in found)
            if (laid.shown != null && (new Vector2(at.x, at.z) - isle.plan.centre).sqrMagnitude < isle.plan.half * isle.plan.half) return laid.ropes.Value;
        return Array.Empty<ClimbLine>();
    }

    static ClimbLine[] Ropes(SpireIsle isle, Vector2 centre) => isle.climb == null ? Array.Empty<ClimbLine>() : isle.climb.Lines.Select(l => l.Moved(Quaternion.identity, new Vector3(centre.x, 0f, centre.y))).ToArray();

    void Update()
    {
        using var cost = Cost.Of("SpireFindsInWorld.Update");
        var raised = Islands.Instance;
        if (raised == null) return;
        foreach (var (isle, laid) in found)
        {
            Show(isle, laid);
            if (laid.shown != null) laid.shown.ShowAll(raised.ShowsNear(isle.plan));
        }
        if (!GameClock.Reached(nextLook)) return;
        nextLook = GameClock.Next(LookEvery);
        Look(raised);
    }

    void Look(Islands raised)
    {
        gone.Clear();
        foreach (var b in found.Keys)
            if (b.root == null || !raised.Raised.Contains(b)) gone.Add(b);
        foreach (var b in gone)
        {
            if (found[b].shown != null) Destroy(found[b].shown.gameObject);
            found.Remove(b);
        }
        foreach (var b in raised.Raised)
        {
            if (b.root == null || found.ContainsKey(b) || SpireIslesHanded.Current?.Under(b.plan.made) is not { } isle || isle.place.size == SpireSize.Great) continue;
            var ground = b.plan.made;
            float Height(Vector2 p) => ground.Shape(p, out _, out _, out _);
            var centre = b.plan.centre;
            found[b] = new Found { ropes = new Lazy<ClimbLine[]>(() => Ropes(isle.Shape, centre)), making = LowWork.OutOfSight(() => new SmallPlace("the spires' finds", isle.Finds(Height), (x, z) => Height(new Vector2(x, z)), SightMost)) };
        }
    }

    void Show(RaisedIsland isle, Found laid)
    {
        if (laid.making == null || !laid.making.IsCompleted) return;
        var done = laid.making;
        laid.making = null;
        if (done.IsFaulted)
        {
            Debug.LogException(done.Exception);
            return;
        }
        var go = new GameObject("The spires' finds");
        go.transform.SetParent(transform, false);
        var centre = isle.plan.centre;
        go.transform.position = new Vector3(centre.x, 0f, centre.y);
        laid.shown = go.AddComponent<SmallPlaceShown>();
        laid.shown.Begin(done.Result, () => SkyInScene.Handed is { Here: true } sky ? sky.HourAt(GameClock.World, centre) : 12f);
    }
}
