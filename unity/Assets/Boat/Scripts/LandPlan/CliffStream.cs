// Which chunks of an island's broken cliffs are drawn and which are stood on, from where the eye is (#1660), as plain sums. The 4 m skin (drawn) and the 2 m skin (drawn and solid) are made with the island and kept; 1 m and 0.5 m are asked for near the eye, made on a worker, raised a step a frame and given back when the eye has gone. Every place is drawn by one chunk and solid in one chunk at any moment: a chunk gives way only once all the finer ones it holds stand, and comes back before they go. Next says the one piece of work the main thread does this frame (hand a chunk to the graphics card, hand its solid to the physics to be baked on a worker, take the baked solid up, change which are drawn or solid, give one back), so what a frame costs is counted here, not hoped for.
using System.Collections.Generic;
using UnityEngine;

public enum CliffWork { Nothing, Draw, Lay, Harden, Show, Stand, LetGo }

public readonly struct CliffJob
{
    public readonly CliffWork work;
    public readonly CliffKey key;

    public CliffJob(CliffWork work, CliffKey key)
    {
        this.work = work;
        this.key = key;
    }
}

public sealed class CliffStream
{
    public static readonly float[] DrawnWithin = { float.MaxValue, 420f, 130f, 34f };
    public static readonly float[] DrawnTill = { float.MaxValue, 470f, 155f, 44f };
    public const float SolidWithin = 40f, SolidTill = 58f, AskAhead = 8f;
    public const int MostMaking = 3, MostWaiting = 6, MostGone = 24;

    sealed class Chunk
    {
        public bool made, drawn, laid, baked, hard, shown, stood, wanted;
        public float away;
    }

    readonly Dictionary<CliffKey, Chunk> all = new();
    readonly HashSet<CliffKey>[] listed;
    readonly List<CliffKey> coarsest = new(), feet = new();
    readonly List<(float away, CliffKey key)> toMake = new();
    readonly List<CliffJob> jobs = new();
    readonly HashSet<CliffKey> parted = new();
    readonly List<CliffKey> gone = new();
    int making;

    public CliffStream(BrokenCliffs of)
    {
        listed = new HashSet<CliffKey>[CliffKey.Levels];
        for (int level = 0; level < CliffKey.Levels; level++)
        {
            listed[level] = new HashSet<CliffKey>();
            foreach (var (x, y, z) in BrokenSkin.Chunks(of, CliffKey.CellOf(level))) listed[level].Add(new CliffKey(level, x, y, z));
        }
        coarsest.AddRange(listed[CliffKey.Coarsest]);
        feet.AddRange(listed[CliffKey.Feet]);
        coarsest.Sort(Order);
        feet.Sort(Order);
    }

    static int Order(CliffKey a, CliffKey b) => (a.x, a.y, a.z).CompareTo((b.x, b.y, b.z));

    public IReadOnlyList<CliffKey> Coarsest => coarsest;

    public IReadOnlyList<CliffKey> Feet => feet;

    public bool Listed(CliffKey key) => listed[key.level].Contains(key);

    public static bool Kept(int level) => level <= CliffKey.Feet;

    Chunk Of(CliffKey key) => all.TryGetValue(key, out var c) ? c : null;

    public void Standing(CliffKey key)
    {
        all[key] = new Chunk { made = true, drawn = true, hard = key.level == CliffKey.Feet, shown = key.level == CliffKey.Coarsest, stood = key.level == CliffKey.Feet };
    }

    public bool Shown(CliffKey key) => Of(key) is { shown: true };

    public bool Stood(CliffKey key) => Of(key) is { stood: true };

    public bool IsMade(CliffKey key) => Of(key) is { made: true };

    public int Held => all.Count;

    public IEnumerable<CliffKey> Holding => all.Keys;

    public bool Busy { get; private set; }

    static bool Within(float away, float within, float till, bool already) => away < (already ? till : within);

    bool Splits(CliffKey key, float away, bool split)
    {
        int finer = key.level + 1;
        return finer < CliffKey.Levels && Within(away, DrawnWithin[finer], DrawnTill[finer], split);
    }

    public void Look(Vector3 eye)
    {
        jobs.Clear();
        toMake.Clear();
        Looked = 0;
        foreach (var c in all.Values) c.wanted = false;
        foreach (var key in coarsest)
        {
            Drawn(key, eye);
            if (key.Away(eye) >= SolidTill) continue;
            for (int k = 0; k < 8; k++)
                if (Listed(key.Finer(k))) Solid(key.Finer(k), eye);
        }
        foreach (var key in parted)
            if (key.Coarser.Away(eye) >= SolidTill) Solid(key, eye);
        gone.Clear();
        foreach (var (key, c) in all)
            if (!Kept(key.level) && !c.wanted && !c.shown && !c.stood && c.made && c.laid == c.baked) gone.Add(key);
        foreach (var key in gone) jobs.Add(new CliffJob(CliffWork.LetGo, key));
        toMake.Sort((a, b) => a.away.CompareTo(b.away));
    }

    public int Looked { get; private set; }

    bool Holds(CliffKey key) => Listed(First(key));

    CliffKey First(CliffKey key)
    {
        for (int k = 0; k < 7; k++)
            if (Listed(key.Finer(k))) return key.Finer(k);
        return key.Finer(7);
    }

    void Drawn(CliffKey key, Vector3 eye)
    {
        Looked++;
        var mine = Of(key);
        float away = key.Away(eye);
        if (mine is { shown: true })
        {
            if (!Splits(key, away, false) || !Holds(key)) return;
            bool all = true;
            for (int k = 0; k < 8; k++)
                if (Listed(key.Finer(k))) all &= Ready(key.Finer(k), eye);
            if (all) jobs.Add(new CliffJob(CliffWork.Show, First(key)));
            return;
        }
        if (Splits(key, away, true))
        {
            if (mine != null) mine.wanted = true;
            for (int k = 0; k < 8; k++)
                if (Listed(key.Finer(k))) Drawn(key.Finer(k), eye);
            return;
        }
        if (Ready(key, eye)) jobs.Add(new CliffJob(CliffWork.Show, key));
    }

    bool Ready(CliffKey key, Vector3 eye)
    {
        if (!Want(key, eye)) return false;
        var c = Of(key);
        if (!c.drawn) jobs.Add(new CliffJob(CliffWork.Draw, key));
        return c.drawn;
    }

    bool Want(CliffKey key, Vector3 eye)
    {
        var c = Of(key);
        float away = key.Away(eye);
        if (c == null)
        {
            if (!toMake.Contains((away, key))) toMake.Add((away, key));
            return false;
        }
        c.wanted = true;
        c.away = away;
        return c.made;
    }

    void Solid(CliffKey key, Vector3 eye)
    {
        Looked++;
        var mine = Of(key);
        mine.away = key.Away(eye);
        if (!Within(mine.away, SolidWithin, SolidTill, !mine.stood))
        {
            if (!mine.stood) jobs.Add(new CliffJob(CliffWork.Stand, key));
            return;
        }
        bool every = true;
        for (int k = 0; k < 8; k++)
        {
            var finer = key.Finer(k);
            if (!Listed(finer)) continue;
            if (!Want(finer, eye))
            {
                every = false;
                continue;
            }
            var c = Of(finer);
            if (c.hard) continue;
            if (!c.laid) jobs.Add(new CliffJob(CliffWork.Lay, finer));
            else if (c.baked) jobs.Add(new CliffJob(CliffWork.Harden, finer));
            every = false;
        }
        if (every && mine.stood && Holds(key)) jobs.Add(new CliffJob(CliffWork.Stand, First(key)));
    }

    public bool Asks(out CliffKey key)
    {
        key = default;
        if (making >= MostMaking || toMake.Count == 0) return false;
        int waiting = 0;
        foreach (var c in all.Values)
            if (c.made && !c.drawn && !c.laid) waiting++;
        if (waiting >= MostWaiting) return false;
        key = toMake[0].key;
        toMake.RemoveAt(0);
        all[key] = new Chunk { wanted = true };
        making++;
        return true;
    }

    public void Made(CliffKey key, bool empty)
    {
        making--;
        var c = Of(key);
        c.made = true;
        c.drawn = c.hard = empty;
    }

    public void Baked(CliffKey key)
    {
        if (Of(key) is { } c) c.baked = true;
    }

    static int Turn(CliffWork work) => work switch { CliffWork.Stand => 0, CliffWork.Harden => 1, CliffWork.Lay => 2, CliffWork.Show => 3, CliffWork.Draw => 4, CliffWork.LetGo => 5, _ => 6 };

    public CliffJob Next()
    {
        CliffJob best = default;
        float nearest = float.MaxValue;
        bool crowded = gone.Count > MostGone;
        Busy = jobs.Count > 0 || toMake.Count > 0 || making > 0;
        foreach (var job in jobs)
        {
            if (crowded && job.work != CliffWork.LetGo) continue;
            float away = Of(job.key)?.away ?? 0f;
            if (best.work != CliffWork.Nothing && (Turn(job.work) > Turn(best.work) || Turn(job.work) == Turn(best.work) && away >= nearest)) continue;
            best = job;
            nearest = away;
        }
        jobs.Clear();
        return best;
    }

    public void Did(CliffJob job, List<CliffKey> on, List<CliffKey> off)
    {
        on.Clear();
        off.Clear();
        var c = Of(job.key);
        switch (job.work)
        {
            case CliffWork.Draw: c.drawn = true; break;
            case CliffWork.Lay: c.laid = true; break;
            case CliffWork.Harden: c.hard = true; break;
            case CliffWork.LetGo: all.Remove(job.key); break;
            case CliffWork.Show: Shows(job.key, on, off); break;
            case CliffWork.Stand: Stands(job.key, on, off); break;
        }
    }

    void Shows(CliffKey key, List<CliffKey> on, List<CliffKey> off)
    {
        if (key.level > CliffKey.Coarsest && Of(key.Coarser) is { shown: true } over)
        {
            over.shown = false;
            off.Add(key.Coarser);
            for (int k = 0; k < 8; k++)
            {
                var beside = key.Coarser.Finer(k);
                if (!Listed(beside)) continue;
                Of(beside).shown = true;
                on.Add(beside);
            }
            return;
        }
        Of(key).shown = true;
        on.Add(key);
        Hides(key, off);
    }

    void Hides(CliffKey key, List<CliffKey> off)
    {
        if (key.level + 1 >= CliffKey.Levels) return;
        for (int k = 0; k < 8; k++)
        {
            var finer = key.Finer(k);
            if (!Listed(finer)) continue;
            if (Of(finer) is { shown: true } c)
            {
                c.shown = false;
                off.Add(finer);
            }
            else Hides(finer, off);
        }
    }

    void Stands(CliffKey key, List<CliffKey> on, List<CliffKey> off)
    {
        bool finer = key.level == CliffKey.Near;
        var over = finer ? key.Coarser : key;
        Of(over).stood = !finer;
        if (finer) parted.Add(over);
        else parted.Remove(over);
        (finer ? off : on).Add(over);
        for (int k = 0; k < 8; k++)
        {
            var o = over.Finer(k);
            if (!Listed(o) || Of(o) is not { } c || c.stood == finer) continue;
            c.stood = finer;
            (finer ? on : off).Add(o);
        }
    }
}
