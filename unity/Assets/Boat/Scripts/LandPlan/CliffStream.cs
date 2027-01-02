// Which chunks of an island's broken cliffs are drawn and which are stood on, from where the eye is (#1660), as plain sums. The 4 m skin (drawn) and the 2 m skin (drawn and solid) are made with the island, or soon after it stands, and kept (one not in yet gives way to nothing and is not asked for, #1827); 1 m and 0.5 m are asked for near the eye, made on a worker, raised a step a frame and given back when the eye has gone. Every place is drawn by one chunk and solid in one chunk at any moment: a chunk gives way only once all the finer ones it holds stand, and comes back before they go. Next says the one piece of work the main thread does this frame (hand a chunk to the graphics card, hand its solid to the physics to be baked on a worker, take the baked solid up, change which are drawn or solid, give one back; a change of what is drawn is handed to RockFade when it is told the time), so what a frame costs is counted here, not hoped for. A look that found nothing to do keeps how far the nearest chunk was from one of its lines, and none is looked at again until the eye has gone that far or something was done.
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
    public const float SolidWithin = 40f, SolidTill = 58f;
    public const int MostMaking = 3, MostWaiting = 6, MostGone = 24;

    sealed class Chunk
    {
        public bool made, drawn, laid, baked, hard, shown, stood, wanted;
        public float away;
    }

    readonly Dictionary<CliffKey, Chunk> all = new();
    readonly List<(float away, CliffKey key)> toMake = new();
    readonly List<CliffJob> jobs = new();
    readonly HashSet<CliffKey> parted = new();
    readonly List<CliffKey> gone = new();
    int making;
    bool changed = true, quiet;
    float room;
    Vector3 lookedFrom;

    public readonly RockChunks chunks;
    public readonly RockFade fade;

    public CliffStream(RockChunks chunks)
    {
        this.chunks = chunks;
        fade = new RockFade(chunks);
    }

    public CliffStream(BrokenCliffs of) : this(new CliffChunks(of)) { }

    public IReadOnlyList<CliffKey> Coarsest => chunks.At(CliffKey.Coarsest);

    public IReadOnlyList<CliffKey> Feet => chunks.At(CliffKey.Feet);

    public bool Listed(CliffKey key) => chunks.Listed(key);

    public bool Kept(int level) => chunks.Kept(level);

    Chunk Of(CliffKey key) => all.TryGetValue(key, out var c) ? c : null;

    public void Standing(CliffKey key)
    {
        changed = true;
        bool feet = chunks.Solids && key.level == CliffKey.Feet;
        all[key] = new Chunk { made = true, drawn = true, hard = feet, shown = key.level == CliffKey.Coarsest, stood = feet };
    }

    public bool Shown(CliffKey key) => Of(key) is { shown: true };

    public bool Stood(CliffKey key) => Of(key) is { stood: true };

    public bool IsMade(CliffKey key) => Of(key) is { made: true };

    public bool IsLaid(CliffKey key) => Of(key) is { laid: true } or { hard: true };

    CliffKey? waits;

    public void Waits(CliffKey? key)
    {
        changed |= !(key is { } now ? Waiting(now) : waits == null);
        waits = key;
    }

    bool Waiting(CliffKey key) => waits is { } waiting && waiting.Equals(key);

    public int Held => all.Count;

    public IEnumerable<CliffKey> Holding => all.Keys;

    public bool Busy { get; private set; }

    const float Surely = 0.01f;

    bool Under(float away, float line)
    {
        room = Mathf.Min(room, Mathf.Abs(away - line));
        return away < line;
    }

    bool Within(float away, float within, float till, bool already) => Under(away, already ? till : within);

    bool Splits(CliffKey key, float away, bool split)
    {
        var under = chunks.Under(key);
        return under.Length > 0 && Within(away, chunks.Within(under[0]), chunks.Till(under[0]), split);
    }

    public void Look(Vector3 eye)
    {
        jobs.Clear();
        toMake.Clear();
        Looked = 0;
        if (quiet && !changed && (eye - lookedFrom).magnitude + Surely < room) return;
        changed = false;
        lookedFrom = eye;
        room = float.MaxValue;
        foreach (var c in all.Values) c.wanted = false;
        foreach (var key in Coarsest)
        {
            Drawn(key, eye);
            if (!chunks.Solids || !Under(chunks.Away(key, eye), SolidTill)) continue;
            foreach (var under in chunks.Under(key)) Solid(under, eye);
        }
        foreach (var key in parted)
            if (!Under(chunks.Away(chunks.Over(key), eye), SolidTill)) Solid(key, eye);
        gone.Clear();
        foreach (var (key, c) in all)
            if (!Kept(key.level) && !c.wanted && !c.shown && !c.stood && c.made && c.laid == c.baked && !fade.Holds(key)) gone.Add(key);
        foreach (var key in gone)
        {
            Of(key).away = chunks.Away(key, eye);
            jobs.Add(new CliffJob(CliffWork.LetGo, key));
        }
        toMake.Sort((a, b) => a.away.CompareTo(b.away));
        quiet = jobs.Count == 0 && toMake.Count == 0 && making == 0 && fade.Count == 0;
    }

    public int Looked { get; private set; }

    void Drawn(CliffKey key, Vector3 eye)
    {
        Looked++;
        var mine = Of(key);
        float away = chunks.Away(key, eye);
        if (mine is { shown: true })
        {
            if (!Splits(key, away, false) || Waiting(key)) return;
            bool all = true;
            foreach (var under in chunks.Under(key)) all &= Ready(under, eye);
            if (all && !fade.Touches(key)) jobs.Add(new CliffJob(CliffWork.Show, chunks.Under(key)[0]));
            return;
        }
        if (Splits(key, away, true))
        {
            if (mine != null) mine.wanted = true;
            foreach (var under in chunks.Under(key)) Drawn(under, eye);
            return;
        }
        if (Ready(key, eye) && !fade.Touches(key)) jobs.Add(new CliffJob(CliffWork.Show, key));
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
        float away = chunks.Away(key, eye);
        if (c == null)
        {
            if (!Kept(key.level) && !toMake.Contains((away, key))) toMake.Add((away, key));
            return false;
        }
        c.wanted = true;
        c.away = away;
        return c.made;
    }

    void Solid(CliffKey key, Vector3 eye)
    {
        Looked++;
        if (Of(key) is not { } mine) return;
        mine.away = chunks.Away(key, eye);
        if (!Within(mine.away, SolidWithin, SolidTill, !mine.stood))
        {
            if (!mine.stood) jobs.Add(new CliffJob(CliffWork.Stand, key));
            return;
        }
        bool every = true;
        foreach (var finer in chunks.Under(key))
        {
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
        if (every && mine.stood && !Waiting(key) && chunks.Under(key).Length > 0) jobs.Add(new CliffJob(CliffWork.Stand, chunks.Under(key)[0]));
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
        changed = true;
        var c = Of(key);
        c.made = true;
        c.drawn = c.hard = empty;
    }

    public void Baked(CliffKey key)
    {
        changed = true;
        if (Of(key) is { } c) c.baked = true;
    }

    static int Turn(CliffWork work) => work switch { CliffWork.Stand => 0, CliffWork.Harden => 1, CliffWork.Lay => 2, CliffWork.Show => 3, CliffWork.Draw => 4, CliffWork.LetGo => 5, _ => 6 };

    public CliffJob Next()
    {
        CliffJob best = default;
        float nearest = float.MaxValue;
        bool crowded = gone.Count > MostGone;
        Busy = jobs.Count > 0 || toMake.Count > 0 || making > 0 || fade.Count > 0;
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

    public void Did(CliffJob job, List<CliffKey> on, List<CliffKey> off, double? now = null)
    {
        on.Clear();
        off.Clear();
        changed = true;
        var c = Of(job.key);
        switch (job.work)
        {
            case CliffWork.Draw: c.drawn = true; break;
            case CliffWork.Lay: c.laid = true; break;
            case CliffWork.Harden: c.hard = true; break;
            case CliffWork.LetGo: all.Remove(job.key); break;
            case CliffWork.Show:
                Shows(job.key, on, off);
                if (now is { } at) fade.Begin(off.Count > 0 && off[0].level < job.key.level ? off[0] : job.key, on, off, at);
                break;
            case CliffWork.Stand: Stands(job.key, on, off); break;
        }
    }

    void Shows(CliffKey key, List<CliffKey> on, List<CliffKey> off)
    {
        if (key.level > CliffKey.Coarsest && Of(chunks.Over(key)) is { shown: true } over)
        {
            over.shown = false;
            off.Add(chunks.Over(key));
            foreach (var beside in chunks.Under(chunks.Over(key)))
            {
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
        foreach (var finer in chunks.Under(key))
        {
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
        var over = finer ? chunks.Over(key) : key;
        Of(over).stood = !finer;
        if (finer) parted.Add(over);
        else parted.Remove(over);
        (finer ? off : on).Add(over);
        foreach (var o in chunks.Under(over))
        {
            if (Of(o) is not { } c || c.stood == finer) continue;
            c.stood = finer;
            (finer ? on : off).Add(o);
        }
    }
}
