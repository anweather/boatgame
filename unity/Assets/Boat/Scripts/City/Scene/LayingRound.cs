using System.Collections.Generic;
using UnityEngine;

// A great city's pieces laid round by round (#1818): each frame Step puts them in order again if the eye has moved or turned (LayingOrder), hands the next few to the workers, no more ahead than the memory allows, and lays what is made, the first in the order first, as long as the frame's budget lasts, one at least. What is not made yet is not waited for: the next that is made is laid instead.
public sealed class LayingRound
{
    public const int Ahead = 16, AheadAwaited = 64, HandedEvery = 4;
    public const double Awaited = 0.01;
    public const long MostAhead = 96L << 20;

    readonly System.Func<double> clock;
    readonly System.Action<System.Action> work;
    readonly List<LayingPiece> left = new();
    readonly HashSet<int> tiles = new(), standing = new();
    int making, groundLeft, rootsLeft;
    long held;
    readonly List<LayingPiece> working = new();
    Vector3 eye, forward;
    bool ordered;

    public int Count { get; private set; }
    public int LaidCount { get; private set; }
    public int Orders { get; private set; }
    public long MostHeld { get; private set; }
    public LayingPiece LongestWas { get; private set; }
    public double Longest { get; private set; }
    public System.Action<LayingPiece, double> Laid;

    public LayingRound(System.Func<double> clock, System.Action<System.Action> work) => (this.clock, this.work) = (clock, work);

    public static System.Threading.Tasks.Task Awaits(System.Action work) => LowWork.First(work);

    public bool Left => left.Count > 0;

    public bool SeenWhole => groundLeft == 0 && standing.Count == tiles.Count;

    public bool RootsStand => rootsLeft == 0;

    public bool Stands(int tile) => standing.Contains(tile);

    public void Add(LayingPiece p)
    {
        Count++;
        left.Add(p);
        ordered = false;
        p.ready = p.make == null || p.made;
        if (p.ready) held += p.bytes;
        else if (p.begun)
        {
            making++;
            working.Add(p);
        }
        if (p.kind is LayingKind.Ground or LayingKind.Quay) groundLeft++;
        if (p.kind == LayingKind.Root) rootsLeft++;
        if (p.Level && p.tile != LayingPiece.NoTile) tiles.Add(p.tile);
    }

    public void Order(Vector3 eye, Vector3 forward)
    {
        if (ordered && !LayingOrder.Again(this.eye, this.forward, eye, forward)) return;
        (this.eye, this.forward) = (eye, forward);
        ordered = true;
        Orders++;
        for (int i = 0; i < left.Count; i++) (left[i].key, left[i].was) = (LayingOrder.Key(left[i], eye, forward), i);
        left.Sort((a, b) => a.key != b.key ? a.key.CompareTo(b.key) : a.was.CompareTo(b.was));
    }

    void Hand(int ahead)
    {
        for (int i = working.Count - 1; i >= 0; i--)
            if (working[i].made)
            {
                held += working[i].bytes;
                MostHeld = System.Math.Max(MostHeld, held);
                making--;
                working[i].ready = true;
                working.RemoveAt(i);
            }
        for (int i = 0; i < left.Count && making < ahead && (held < MostAhead || making == 0 && !AnyMade()); i++)
        {
            var p = left[i];
            if (p.begun || p.make == null) continue;
            p.begun = true;
            making++;
            working.Add(p);
            work(p.Make);
        }
    }

    bool AnyMade()
    {
        foreach (var p in left)
            if (p.ready) return true;
        return false;
    }

    public int Step(Vector3 eye, Vector3 forward, double budget)
    {
        double from = clock();
        Order(eye, forward);
        int ahead = budget > Awaited ? AheadAwaited : Ahead;
        Hand(ahead);
        int did = 0, at = 0;
        while (at < left.Count && (did == 0 || clock() - from < budget))
        {
            var p = left[at];
            if (!p.ready)
            {
                at++;
                continue;
            }
            double began = clock();
            bool whole = p.failed != null || p.lay();
            double took = clock() - began;
            did++;
            Laid?.Invoke(p, took);
            if (took > Longest) (Longest, LongestWas) = (took, p);
            if (whole) Done(p, at);
            if (did % HandedEvery != 0) continue;
            Hand(ahead);
            at = 0;
        }
        return did;
    }

    void Done(LayingPiece p, int at)
    {
        left.RemoveAt(at);
        p.laid = true;
        LaidCount++;
        held -= p.bytes;
        p.packed = null;
        p.solid = null;
        p.make = null;
        p.lay = null;
        if (p.kind is LayingKind.Ground or LayingKind.Quay) groundLeft--;
        if (p.kind == LayingKind.Root) rootsLeft--;
        if (p.Level && p.tile != LayingPiece.NoTile) standing.Add(p.tile);
    }

    public void Clear()
    {
        left.Clear();
        working.Clear();
        making = 0;
        held = 0L;
    }
}
