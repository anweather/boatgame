using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

// An island's broken cliffs at 2 m, drawn within some hundred metres and what is solid everywhere (#1708): not made with the island, which stands and is seen from afar in its 4 m rock first, but on the workers once it is raised (Begin), the nearest to the eye first (Sees), and taken up a chunk at a time, always the nearest that is made (Take); once the second look for hollows is over (Settled) the rock changes no more, and what is finer may be made beside them (#1827). Stopped, what is not begun is never made. Afterwards is done last (the rock kept in its file, RockKept).
public sealed class CliffsLater
{
    readonly IslandPlan plan;
    readonly IBrokenRock rock;
    readonly IReadOnlyList<CliffKey> keys;
    readonly BrokenCliffsStep.Handed[] made;
    readonly object gate = new();
    Task making;
    int taken;
    volatile bool stopped, settled;
    Vector3 eye;

    public CliffsLater(IslandPlan plan, IBrokenRock rock, IReadOnlyList<CliffKey> keys)
    {
        (this.plan, this.rock, this.keys) = (plan, rock, keys);
        made = new BrokenCliffsStep.Handed[keys.Count];
    }

    public int Left => keys.Count - taken;

    public bool Settled => settled;

    public void Sees(Vector3 from)
    {
        lock (gate) eye = from;
    }

    int[] NearestFirst()
    {
        Vector3 from;
        lock (gate) from = eye;
        var order = new int[keys.Count];
        var away = new float[keys.Count];
        for (int k = 0; k < order.Length; k++) (order[k], away[k]) = (k, rock.Chunks.Away(keys[k], from));
        System.Array.Sort(away, order);
        return order;
    }

    public Task Begin()
    {
        lock (gate) return making ??= LowWork.Run(All);
    }

    public System.Action Afterwards { private get; set; }

    void All()
    {
        string print = CliffsLaterKept.Print(plan, keys);
        var all = CliffsLaterKept.Read(print, keys);
        bool read = all != null;
        for (int k = 0; read && k < all.Length; k++) Volatile.Write(ref made[k], all[k]);
        var world = IslandWorld.Current;
        world.MakingBegins();
        try
        {
            (rock as ILooksAgain)?.LookAgain();
            settled = true;
            if (!read)
            {
                all = new BrokenCliffsStep.Handed[keys.Count];
                var order = NearestFirst();
                LowWork.For(0, keys.Count, k => Make(order[k], all));
            }
        }
        finally { world.MakingEnds(); }
        Afterwards?.Invoke();
        Afterwards = null;
        if (!read && !stopped) CliffsLaterKept.Keep(print, all);
    }

    void Make(int k, BrokenCliffsStep.Handed[] all)
    {
        if (!stopped) Volatile.Write(ref made[k], all[k] = BrokenCliffsStep.Work(plan, rock, keys[k]));
    }

    public bool Take(out BrokenCliffsStep.Handed one)
    {
        one = null;
        int nearest = -1;
        float least = float.MaxValue;
        for (int k = 0; k < made.Length; k++)
        {
            if (Volatile.Read(ref made[k]) == null) continue;
            float away = rock.Chunks.Away(keys[k], eye);
            if (away >= least) continue;
            (least, nearest) = (away, k);
        }
        if (nearest < 0) return false;
        one = made[nearest];
        made[nearest] = null;
        taken++;
        return true;
    }

    public bool Failed => making is { IsFaulted: true };

    public System.Exception Why => making?.Exception;

    public void Stop() => stopped = true;

    public IReadOnlyList<BrokenCliffsStep.Handed> Whole()
    {
        Begin().Wait();
        return made;
    }
}
