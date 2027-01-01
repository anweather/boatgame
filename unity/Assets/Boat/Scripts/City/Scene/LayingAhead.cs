using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// A great city worked out on the workers before its island is raised (#1818): its sums as soon as its island is made whole, 5 km off, and then of its pieces those one sees first from where one comes, as many as MostKept holds. Whoever raises the city takes it over as it is (Take), done or not.
public sealed class LayingAhead
{
    public const long MostKept = 48L << 20;

    public readonly int seed, key;
    public readonly CitySums sums;
    public readonly Task summing;
    readonly Vector3 eye;
    readonly System.Action<System.Action> work;
    readonly object turn = new();
    List<LayingPiece> next;
    int at;
    long kept;
    bool taken;

    public LayingAhead(int seed, int key, CitySums sums, Vector3 eye, System.Func<System.Action, Task> run)
    {
        (this.seed, this.key, this.sums, this.eye) = (seed, key, sums, eye);
        work = w => run(w);
        summing = run(sums.Sum);
        summing.ContinueWith(done => { if (!done.IsFaulted) Begin(); }, TaskContinuationOptions.ExecuteSynchronously);
    }

    public int Made { get; private set; }

    public void Begin() => work(Some);

    void Some()
    {
        LayingPiece p;
        lock (turn)
        {
            if (taken || kept >= MostKept) return;
            next ??= Ordered();
            if (at >= next.Count) return;
            p = next[at++];
            p.begun = true;
        }
        p.Make();
        lock (turn)
        {
            kept += p.bytes;
            Made++;
        }
        work(Some);
    }

    List<LayingPiece> Ordered()
    {
        var some = sums.pieces.all.FindAll(p => p.make != null && LayingOrder.StageOf(p, LayingOrder.Away(p, eye)) <= 2);
        var keys = some.ConvertAll(p => LayingOrder.Key(p, eye, -eye)).ToArray();
        var pieces = some.ToArray();
        System.Array.Sort(keys, pieces);
        return new List<LayingPiece>(pieces);
    }

    public (CitySums sums, Task summing) Take()
    {
        lock (turn) taken = true;
        return (sums, summing);
    }
}
