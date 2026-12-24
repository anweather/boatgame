using System.Collections.Generic;
using UnityEngine;

// The pieces of work a great city's laying is made of (C68): each with its phase and how far it lies from the eye, made nearest first in a phase, as many a frame as a budget holds (MakeSome), its cost counted to its part (Part to PartDone) and the longest ones kept to be said; and the colliders baked on workers, given to their objects as they are done (GiveColliders).
public sealed class CityJobs
{
    public const int CollidersAFrame = 8;

    readonly struct Job
    {
        public readonly int phase, order;
        public readonly float far;
        public readonly string part, what;
        public readonly System.Action make;

        public Job(int phase, int order, float far, string part, System.Action make, string what)
        {
            this.phase = phase;
            this.order = order;
            this.far = far;
            this.part = part;
            this.make = make;
            this.what = what;
        }
    }

    readonly List<Job> jobs = new();
    readonly List<(MeshCollider collider, Mesh mesh, System.Threading.Tasks.Task baked)> baking = new();

    const MeshColliderCookingOptions Cooking = MeshColliderCookingOptions.CookForFasterSimulation | MeshColliderCookingOptions.EnableMeshCleaning | MeshColliderCookingOptions.WeldColocatedVertices | MeshColliderCookingOptions.UseFastMidphase;
    int next, given;
    Vector3 eye;

    public int Count => jobs.Count;
    public int Colliders => baking.Count;
    public bool Left => next < jobs.Count;
    public bool Baking => given < baking.Count;
    public float LongestJob { get; private set; }
    public string LongestJobWas { get; private set; } = "";

    public void Begin(Vector3 eye)
    {
        Clear();
        longest.Clear();
        this.eye = eye;
    }

    public void Clear()
    {
        jobs.Clear();
        baking.Clear();
        next = given = 0;
    }

    public void Sort() => jobs.Sort((a, b) => a.phase != b.phase ? a.phase.CompareTo(b.phase) : a.far != b.far ? a.far.CompareTo(b.far) : a.order.CompareTo(b.order));

    public void MakeSome(float budget)
    {
        float from = GameClock.RealSeconds;
        do
        {
            var j = jobs[next++];
            float took = GameClock.RealSeconds;
            Part(j.part);
            j.make();
            PartDone();
            took = GameClock.RealSeconds - took;
            Weigh(took, j);
            if (took > LongestJob)
            {
                LongestJob = took;
                LongestJobWas = j.part;
            }
        }
        while (Left && GameClock.RealSeconds - from < budget);
    }

    public void Bake(MeshCollider collider, Mesh mesh)
    {
        int id = mesh.GetInstanceID();
        baking.Add((collider, mesh, System.Threading.Tasks.Task.Run(() => Physics.BakeMesh(id, false, Cooking))));
    }

    public void GiveColliders(float budget, int most)
    {
        float from = GameClock.RealSeconds;
        int now = 0;
        while (Baking && baking[given].baked.IsCompleted && GameClock.RealSeconds - from < budget && now++ < most)
        {
            var (collider, mesh, _) = baking[given++];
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

    public void Add(int phase, Vector3 at, string part, System.Action make, string what = null) => jobs.Add(new Job(phase, jobs.Count, (at - eye).sqrMagnitude, part, make, what));

    public void First(string part, System.Action make, string what = null) => jobs.Add(new Job(-1, jobs.Count, 0f, part, make, what));

    const int LongestKept = 5;
    readonly List<(float took, string was)> longest = new();

    void Weigh(float took, Job j)
    {
        if (longest.Count == LongestKept && took <= longest[LongestKept - 1].took) return;
        longest.Add((took, j.what != null ? j.part + ": " + j.what : j.part));
        longest.Sort((a, b) => b.took.CompareTo(a.took));
        if (longest.Count > LongestKept) longest.RemoveAt(LongestKept);
    }

    public string LongestJobs()
    {
        var said = new System.Text.StringBuilder();
        foreach (var (took, was) in longest) said.Append(said.Length > 0 ? "; " : "").Append((took * 1000f).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)).Append(" ms ").Append(was);
        return said.ToString();
    }
}
