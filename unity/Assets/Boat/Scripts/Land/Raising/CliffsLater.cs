using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

// An island's broken cliffs at 2 m, drawn within some hundred metres and what is solid everywhere (#1708): not made with the island, which stands and is seen from afar in its 4 m rock first, but on the workers once it is raised (Begin), and taken up a chunk at a time in the order they are listed (Take). Blocks of rock there are only since the second look laid stone higher than any had been (brief 716) are made last; till that look is over it is not Done, however much was taken, for nobody may ask which blocks there are while it adds to them. Stopped, what is not begun is never made. Afterwards is done last (the rock kept in its file, RockKept).
public sealed class CliffsLater
{
    readonly IslandPlan plan;
    readonly IBrokenRock rock;
    readonly IReadOnlyList<CliffKey> keys;
    readonly BrokenCliffsStep.Handed[] made;
    volatile BrokenCliffsStep.Handed[] since;
    readonly object gate = new();
    Task making;
    int taken;
    volatile bool stopped;

    public CliffsLater(IslandPlan plan, IBrokenRock rock, IReadOnlyList<CliffKey> keys)
    {
        (this.plan, this.rock, this.keys) = (plan, rock, keys);
        made = new BrokenCliffsStep.Handed[keys.Count];
    }

    public int Left => keys.Count + (since?.Length ?? 0) - taken;

    public bool Done => since != null && Left == 0;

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
            var before = new HashSet<CliffKey>(rock.Chunks.At(CliffKey.Feet));
            (rock as ILooksAgain)?.LookAgain();
            var more = new List<CliffKey>(rock.Chunks.At(CliffKey.Feet));
            more.RemoveAll(before.Contains);
            since = new BrokenCliffsStep.Handed[more.Count];
            if (!read)
            {
                all = new BrokenCliffsStep.Handed[keys.Count];
                LowWork.For(0, keys.Count, k => Make(keys[k], made, all, k));
            }
            LowWork.For(0, more.Count, k => Make(more[k], since, null, k));
        }
        finally { world.MakingEnds(); }
        Afterwards?.Invoke();
        Afterwards = null;
        if (!read && !stopped) CliffsLaterKept.Keep(print, all);
    }

    void Make(CliffKey key, BrokenCliffsStep.Handed[] into, BrokenCliffsStep.Handed[] all, int k)
    {
        if (stopped) return;
        var one = BrokenCliffsStep.Work(plan, rock, key);
        if (all != null) all[k] = one;
        Volatile.Write(ref into[k], one);
    }

    public bool Take(out BrokenCliffsStep.Handed one)
    {
        one = null;
        int at = taken < made.Length ? taken : taken - made.Length;
        var from = taken < made.Length ? made : since;
        if (from == null || at >= from.Length) return false;
        one = Volatile.Read(ref from[at]);
        if (one == null) return false;
        from[at] = null;
        taken++;
        return true;
    }

    public bool Failed => making is { IsFaulted: true };

    public System.Exception Why => making?.Exception;

    public void Stop() => stopped = true;

    public IReadOnlyList<BrokenCliffsStep.Handed> Whole()
    {
        Begin().Wait();
        return since.Length == 0 ? made : made.Concat(since).ToArray();
    }
}
