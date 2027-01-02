using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

// An island's broken cliffs at 2 m, drawn within some hundred metres and what is solid everywhere (#1708): not made with the island, which stands and is seen from afar in its 4 m rock first, but on the workers once it is raised (Begin), the nearest to the eye first (Sees), and taken up a chunk at a time, always the nearest that is made (Take). Blocks of rock there are only since the second look for hollows laid stone higher than any had been (brief 716) join the others before that look counts as over (Settled): from then on the rock changes no more, and what is finer may be made beside them (#1827). Till then it is not Done either, however much was taken, for nobody may ask which blocks there are while the look adds to them. The look takes minutes in a great city, so what is solid is made once before it, of the rock as it stands then (TakeFirst): one stands on that till the block's own piece takes its place. The rock remembers nothing of that first asking (Aside), or what had fallen before the stones were laid would stay fallen and the rock end otherwise. Stopped, what is not begun is never made. Afterwards is done last (the rock kept in its file, RockKept).
public sealed class CliffsLater
{
    readonly IslandPlan plan;
    readonly IBrokenRock rock;
    readonly NearestMade listed;
    readonly NearestMade first;
    readonly object gate = new();
    volatile NearestMade since;
    Task making;
    int taken;
    volatile bool stopped, settled;
    Vector3 eye;

    public CliffsLater(IslandPlan plan, IBrokenRock rock, IReadOnlyList<CliffKey> keys)
    {
        (this.plan, this.rock) = (plan, rock);
        listed = new(rock.Chunks, keys);
        first = new(rock.Chunks, keys);
    }

    public int Left => listed.keys.Count + (since?.keys.Count ?? 0) - taken;

    public bool Done => settled && Left == 0;

    public bool Settled => settled;

    public void Sees(Vector3 from)
    {
        lock (gate) eye = from;
    }

    (NearestMade of, int at)[] NearestFirst(params NearestMade[] some)
    {
        Vector3 from;
        lock (gate) from = eye;
        var order = some.SelectMany(of => Enumerable.Range(0, of.keys.Count).Select(at => (of, at))).ToArray();
        var away = new float[order.Length];
        for (int k = 0; k < order.Length; k++) away[k] = order[k].of.Away(order[k].at, from);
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
        string print = CliffsLaterKept.Print(plan, listed.keys);
        var all = CliffsLaterKept.Read(print, listed.keys);
        bool read = all != null;
        for (int k = 0; read && k < all.Length; k++) listed.Put(k, all[k]);
        var world = IslandWorld.Current;
        world.MakingBegins();
        try
        {
            if (!read && rock is ILooksAgain looks) Stand(looks.Aside());
            var before = new HashSet<CliffKey>(rock.Chunks.At(CliffKey.Feet));
            (rock as ILooksAgain)?.LookAgain();
            var fresh = new NearestMade(rock.Chunks, rock.Chunks.At(CliffKey.Feet).Where(key => !before.Contains(key)).ToArray());
            since = fresh;
            settled = true;
            all ??= new BrokenCliffsStep.Handed[listed.keys.Count];
            var order = read ? NearestFirst(fresh) : NearestFirst(listed, fresh);
            LowWork.For(0, order.Length, k => Make(order[k].of, order[k].at, all));
        }
        finally { world.MakingEnds(); }
        Afterwards?.Invoke();
        Afterwards = null;
        if (!read && !stopped) CliffsLaterKept.Keep(print, all);
    }

    void Stand(System.Action after)
    {
        var order = NearestFirst(first);
        LowWork.For(0, order.Length, k =>
        {
            if (stopped) return;
            rock.Piece(first.keys[order[k].at], out var solid);
            if (solid is { Empty: false }) first.Put(order[k].at, solid);
        });
        after();
    }

    public bool TakeFirst(out CliffSolid solid)
    {
        float least = float.MaxValue;
        int which = first.Nearest(eye, ref least);
        solid = which < 0 ? null : (CliffSolid)first.Taken(which);
        return which >= 0;
    }

    void Make(NearestMade of, int at, BrokenCliffsStep.Handed[] all)
    {
        if (stopped) return;
        var one = BrokenCliffsStep.Work(plan, rock, of.keys[at]);
        if (of == listed) all[at] = one;
        of.Put(at, one);
    }

    public bool Take(out BrokenCliffsStep.Handed one)
    {
        one = null;
        var nearest = listed;
        float least = float.MaxValue;
        int which = listed.Nearest(eye, ref least);
        if (since is { } fresh && fresh.Nearest(eye, ref least) is var nearer and >= 0) (nearest, which) = (fresh, nearer);
        if (which < 0) return false;
        one = (BrokenCliffsStep.Handed)nearest.Taken(which);
        taken++;
        return true;
    }

    public bool Failed => making is { IsFaulted: true };

    public System.Exception Why => making?.Exception;

    public void Stop() => stopped = true;

    public IReadOnlyList<BrokenCliffsStep.Handed> Whole()
    {
        Begin().Wait();
        return listed.All.Concat(since.All).Cast<BrokenCliffsStep.Handed>().ToArray();
    }
}
