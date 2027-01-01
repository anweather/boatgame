using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

// An island's broken cliffs at 2 m, drawn within some hundred metres and what is solid everywhere (#1708): not made with the island, which stands and is seen from afar in its 4 m rock first, but on the workers once it is raised (Begin), the nearest to the eye first (Sees), and taken up a chunk at a time, always the nearest that is made (Take). Blocks of rock there are only since the second look for hollows laid stone higher than any had been (brief 716) join the others before that look counts as over (Settled): from then on the rock changes no more, and what is finer may be made beside them (#1827). Till then it is not Done either, however much was taken, for nobody may ask which blocks there are while the look adds to them. Stopped, what is not begun is never made. Afterwards is done last (the rock kept in its file, RockKept).
public sealed class CliffsLater
{
    sealed class Blocks
    {
        public readonly IReadOnlyList<CliffKey> keys;
        public readonly BrokenCliffsStep.Handed[] made;

        public Blocks(IReadOnlyList<CliffKey> keys)
        {
            this.keys = keys;
            made = new BrokenCliffsStep.Handed[keys.Count];
        }
    }

    readonly IslandPlan plan;
    readonly IBrokenRock rock;
    readonly Blocks listed;
    readonly object gate = new();
    volatile Blocks since;
    Task making;
    int taken;
    volatile bool stopped, settled;
    Vector3 eye;

    public CliffsLater(IslandPlan plan, IBrokenRock rock, IReadOnlyList<CliffKey> keys)
    {
        (this.plan, this.rock) = (plan, rock);
        listed = new Blocks(keys);
    }

    public int Left => listed.keys.Count + (since?.keys.Count ?? 0) - taken;

    public bool Done => settled && Left == 0;

    public bool Settled => settled;

    public void Sees(Vector3 from)
    {
        lock (gate) eye = from;
    }

    (Blocks of, int at)[] NearestFirst(params Blocks[] some)
    {
        Vector3 from;
        lock (gate) from = eye;
        var order = some.SelectMany(of => Enumerable.Range(0, of.keys.Count).Select(at => (of, at))).ToArray();
        var away = new float[order.Length];
        for (int k = 0; k < order.Length; k++) away[k] = rock.Chunks.Away(order[k].of.keys[order[k].at], from);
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
        for (int k = 0; read && k < all.Length; k++) Volatile.Write(ref listed.made[k], all[k]);
        var world = IslandWorld.Current;
        world.MakingBegins();
        try
        {
            var before = new HashSet<CliffKey>(rock.Chunks.At(CliffKey.Feet));
            (rock as ILooksAgain)?.LookAgain();
            var fresh = new Blocks(rock.Chunks.At(CliffKey.Feet).Where(key => !before.Contains(key)).ToArray());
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

    void Make(Blocks of, int at, BrokenCliffsStep.Handed[] all)
    {
        if (stopped) return;
        var one = BrokenCliffsStep.Work(plan, rock, of.keys[at]);
        if (of == listed) all[at] = one;
        Volatile.Write(ref of.made[at], one);
    }

    public bool Take(out BrokenCliffsStep.Handed one)
    {
        one = null;
        Blocks nearest = null;
        int which = -1;
        float least = float.MaxValue;
        Nearest(listed);
        if (since is { } fresh) Nearest(fresh);
        void Nearest(Blocks of)
        {
            for (int k = 0; k < of.made.Length; k++)
            {
                if (Volatile.Read(ref of.made[k]) == null) continue;
                float away = rock.Chunks.Away(of.keys[k], eye);
                if (away >= least) continue;
                (least, nearest, which) = (away, of, k);
            }
        }
        if (nearest == null) return false;
        one = nearest.made[which];
        nearest.made[which] = null;
        taken++;
        return true;
    }

    public bool Failed => making is { IsFaulted: true };

    public System.Exception Why => making?.Exception;

    public void Stop() => stopped = true;

    public IReadOnlyList<BrokenCliffsStep.Handed> Whole()
    {
        Begin().Wait();
        return since.keys.Count == 0 ? listed.made : listed.made.Concat(since.made).ToArray();
    }
}
