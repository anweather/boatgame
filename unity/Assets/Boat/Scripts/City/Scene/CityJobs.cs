using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// A great city's laying in Unity (C68, #1818): its pieces laid by LayingRound within a frame's budget, each one's cost counted to its part (Part to PartDone) and the longest kept to be said, what each kind took said at the end (Kinds); the colliders baked on workers and given to their objects as they are done (GiveColliders); and what each piece drew handed on once (Fresh), so that nobody looks through the whole city for it.
public sealed class CityJobs
{
    readonly List<(MeshCollider collider, Mesh mesh, System.Threading.Tasks.Task baked)> baking = new();

    const MeshColliderCookingOptions Cooking = MeshColliderCookingOptions.CookForFasterSimulation | MeshColliderCookingOptions.EnableMeshCleaning | MeshColliderCookingOptions.WeldColocatedVertices | MeshColliderCookingOptions.UseFastMidphase;
    int given;

    public LayingRound Round { get; private set; }
    public readonly List<Renderer> Fresh = new();

    public int Count => Round?.Count ?? 0;
    public int Colliders => baking.Count;
    public bool Left => Round != null && Round.Left;
    public bool Baking => given < baking.Count;
    public float LongestJob => (float)(Round?.Longest ?? 0.0);
    public string LongestJobWas => Round?.LongestWas?.part ?? "";

    public void Begin()
    {
        Clear();
        longest.Clear();
        kinds.Clear();
        Round = new LayingRound(() => GameClock.WorkerSeconds, work => LayingRound.Awaits(work)) { Laid = Weigh };
    }

    public void Clear()
    {
        baking.Clear();
        given = 0;
    }

    public void Add(LayingPiece p, string part, System.Func<bool> lay)
    {
        p.part = part;
        p.lay = () =>
        {
            Part(part);
            try { return lay(); }
            finally { PartDone(); }
        };
        Round.Add(p);
    }

    public void Add(LayingPiece p, string part, System.Action lay) => Add(p, part, () =>
    {
        lay();
        return true;
    });

    public void Bake(MeshCollider collider, Mesh mesh)
    {
        int id = mesh.GetInstanceID();
        baking.Add((collider, mesh, LayingRound.Awaits(() => Physics.BakeMesh(id, false, Cooking))));
    }

    public void GiveColliders(float budget, int most)
    {
        double from = GameClock.WorkerSeconds;
        int now = 0;
        while (Baking && baking[given].baked.IsCompleted && GameClock.WorkerSeconds - from < budget && now++ < most)
        {
            var (collider, mesh, _) = baking[given];
            baking[given++] = default;
            if (collider == null) continue;
            collider.cookingOptions = Cooking;
            collider.sharedMesh = mesh;
        }
    }

    Cost.Scope step;
    bool stepping;

    public void Part(string part)
    {
        PartDone();
        step = Cost.Of(part);
        stepping = true;
    }

    public void PartDone()
    {
        if (stepping) step.Dispose();
        stepping = false;
    }

    const int LongestKept = 5;
    readonly List<(double took, string was)> longest = new();
    readonly SortedDictionary<string, (int count, double took)> kinds = new(System.StringComparer.Ordinal);

    void Weigh(LayingPiece p, double took)
    {
        if (p.failed != null) Debug.LogException(p.failed);
        kinds.TryGetValue(p.what, out var k);
        kinds[p.what] = (k.count + 1, k.took + took);
        if (longest.Count == LongestKept && took <= longest[LongestKept - 1].took) return;
        longest.Add((took, p.what));
        longest.Sort((a, b) => b.took.CompareTo(a.took));
        if (longest.Count > LongestKept) longest.RemoveAt(LongestKept);
    }

    public string LongestJobs() => string.Join("; ", longest.ConvertAll(l => string.Format(CultureInfo.InvariantCulture, "{0:0.0} ms {1}", l.took * 1000.0, l.was)));

    public string Kinds()
    {
        var said = new List<string>();
        foreach (var (what, (count, took)) in kinds) said.Add(string.Format(CultureInfo.InvariantCulture, "{0} {1} in {2:0} ms", count, what, took * 1000.0));
        return string.Join("; ", said);
    }
}
