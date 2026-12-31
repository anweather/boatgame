using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

// An island's broken cliffs at 2 m, drawn within some hundred metres and what is solid everywhere (#1708): not made with the island, which stands and is seen from afar in its 4 m rock first, but on the workers once it is raised (Begin), and taken up a chunk at a time in the order they are listed (Take). Stopped, what is not begun is never made. Afterwards is done last (the rock kept in its file, RockKept).
public sealed class CliffsLater
{
    readonly IslandPlan plan;
    readonly IBrokenRock rock;
    readonly IReadOnlyList<CliffKey> keys;
    readonly BrokenCliffsStep.Handed[] made;
    readonly object gate = new();
    Task making;
    int taken;
    volatile bool stopped;

    public CliffsLater(IslandPlan plan, IBrokenRock rock, IReadOnlyList<CliffKey> keys)
    {
        (this.plan, this.rock, this.keys) = (plan, rock, keys);
        made = new BrokenCliffsStep.Handed[keys.Count];
    }

    public int Left => keys.Count - taken;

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
            if (!read)
            {
                all = new BrokenCliffsStep.Handed[keys.Count];
                LowWork.For(0, keys.Count, k => Make(k, all));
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
        one = taken < made.Length ? Volatile.Read(ref made[taken]) : null;
        if (one == null) return false;
        made[taken++] = null;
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
