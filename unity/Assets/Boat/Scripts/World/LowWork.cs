using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

// Work that may wait for the game (T83): its own threads, in play below the game's priority (Below), so the main thread, the physics step and the engine's workers are never queued behind it for a time slice; its loop (For) is shared by the calling thread and whichever of them are free, and waits only for the pieces already begun. It has three lanes: what a player waits for goes First, before all that is queued, a loop's helpers too, and what it asks for in turn (its own tasks, its loops' helpers) is First as well, also of work done AsFirst; what lies out of sight (OutOfSight) waits while a new game holds its player in the dark (InTheDark), and is work like any other once it does not. As the game quits it Ends: every thread is woken and goes, one resting inside its work (Rest) too, none left asleep for the runtime's own end to wait for; what was not begun stays unbegun, for whoever waits for it to do, and what is asked after is done at once by who asks.
public sealed class LowWork : TaskScheduler
{
    public static readonly LowWork Threads = new(System.Math.Max(3, System.Environment.ProcessorCount - 2));

    static readonly Lane first = new(Threads, 0), last = new(Threads, 2);

    public static Task First(System.Action work) => Task.Factory.StartNew(work, CancellationToken.None, TaskCreationOptions.DenyChildAttach, first);

    public static Task<T> First<T>(System.Func<T> work) => Task.Factory.StartNew(work, CancellationToken.None, TaskCreationOptions.DenyChildAttach, first);

    public static Task OutOfSight(System.Action work) => Task.Factory.StartNew(work, CancellationToken.None, TaskCreationOptions.DenyChildAttach, Unseen);

    public static Task<T> OutOfSight<T>(System.Func<T> work) => Task.Factory.StartNew(work, CancellationToken.None, TaskCreationOptions.DenyChildAttach, Unseen);

    static TaskScheduler Unseen => InTheDark ? last : Threads;

    public static bool InTheDark
    {
        get => Threads.dark;
        set => Threads.Darken(value);
    }

    [System.ThreadStatic] static bool onFirst;

    static TaskScheduler Usual => onFirst ? first : Threads;

    public static void AsFirst(System.Action work)
    {
        bool was = onFirst;
        onFirst = true;
        try { work(); }
        finally { onFirst = was; }
    }

    public static Task Run(System.Action work) => Task.Factory.StartNew(work, CancellationToken.None, TaskCreationOptions.DenyChildAttach, Usual);

    public static Task<T> Run<T>(System.Func<T> work) => Task.Factory.StartNew(work, CancellationToken.None, TaskCreationOptions.DenyChildAttach, Usual);

    public static void For(int from, int to, System.Action<int> body)
    {
        if (to <= from) return;
        var loop = new Loop(from, to, body);
        int helpers = System.Math.Min(Threads.Count, to - from - 1);
        for (int h = 0; h < helpers; h++) Task.Factory.StartNew(loop.Help, CancellationToken.None, TaskCreationOptions.DenyChildAttach, Usual);
        loop.Take();
        loop.Finished.Wait();
        if (loop.failed != null) throw new System.AggregateException(loop.failed);
    }

    const int Handfuls = 2048, MostInAHandful = 256;

    sealed class Loop
    {
        readonly int from, count, handful;
        readonly System.Action<int> body;
        int next, done;
        public System.Exception failed;
        public readonly ManualResetEventSlim Finished = new();

        public Loop(int from, int to, System.Action<int> body)
        {
            this.from = from;
            count = to - from;
            handful = System.Math.Clamp(count / Handfuls, 1, MostInAHandful);
            this.body = body;
        }

        public void Take() => Take(false);

        public void Help() => Take(true);

        void Take(bool helping)
        {
            while (true)
            {
                if (helping && !onFirst) Threads.DoFirst();
                int i = Interlocked.Add(ref next, handful) - handful;
                if (i >= count) return;
                int till = System.Math.Min(i + handful, count);
                for (int k = i; k < till; k++)
                {
                    try { body(from + k); }
                    catch (System.Exception e) { Interlocked.CompareExchange(ref failed, e, null); }
                }
                if (Interlocked.Add(ref done, till - i) == count) Finished.Set();
            }
        }
    }

    public static volatile bool Below;

    sealed class Lane : TaskScheduler
    {
        readonly LowWork of;
        readonly int at;

        public Lane(LowWork of, int at) => (this.of, this.at) = (of, at);

        public override int MaximumConcurrencyLevel => of.Count;

        public bool Do(Task task)
        {
            bool was = onFirst;
            onFirst = at == 0;
            try { return TryExecuteTask(task); }
            finally { onFirst = was; }
        }

        protected override void QueueTask(Task task) => of.Queue(at, this, task);

        protected override bool TryExecuteTaskInline(Task task, bool taskWasPreviouslyQueued) => Do(task);

        protected override IEnumerable<Task> GetScheduledTasks() => of.Queued(at);
    }

    readonly Queue<(Lane lane, Task task)>[] queued = { new(), new(), new() };
    volatile bool dark;
    volatile int firstWaiting;
    readonly ManualResetEventSlim over = new();
    readonly Thread[] threads;

    [System.ThreadStatic] static bool onOne;

    public LowWork(int count)
    {
        threads = new Thread[count];
        for (int i = 0; i < count; i++)
        {
            threads[i] = new Thread(Serve) { IsBackground = true, Name = "Low work " + i };
            threads[i].Start();
        }
    }

    public int Count => threads.Length;

    public const int EnoughForTwo = 6;

    public bool ForTwo => Count >= EnoughForTwo;

    public static bool OnOne => onOne;

    public override int MaximumConcurrencyLevel => threads.Length;

    void Serve()
    {
        onOne = true;
        while (Next(out var lane, out var task))
        {
            var wanted = Below ? ThreadPriority.BelowNormal : ThreadPriority.Normal;
            if (Thread.CurrentThread.Priority != wanted) Thread.CurrentThread.Priority = wanted;
            Do(lane, task);
        }
    }

    void Do(Lane lane, Task task)
    {
        if (lane != null) lane.Do(task);
        else Usually(task);
    }

    bool Usually(Task task)
    {
        bool was = onFirst;
        onFirst = false;
        try { return TryExecuteTask(task); }
        finally { onFirst = was; }
    }

    bool Next(out Lane lane, out Task task)
    {
        lock (queued)
        {
            int at = -1;
            while (!Ended && (at = System.Array.FindIndex(queued, 0, dark ? 2 : 3, q => q.Count > 0)) < 0) Monitor.Wait(queued);
            (lane, task) = at < 0 ? default : Taken(at);
            return at >= 0;
        }
    }

    public int End(double within, System.Func<double> seconds)
    {
        lock (queued)
        {
            over.Set();
            Monitor.PulseAll(queued);
        }
        double until = seconds() + within;
        return System.Array.FindAll(threads, t => !t.Join((int)(System.Math.Max(0.0, until - seconds()) * 1000.0))).Length;
    }

    public bool Ended => over.IsSet;

    public void Rest(int milliseconds) => over.Wait(milliseconds);

    public static bool DoneHere(Task notBegun) => Threads.TryExecuteTask(notBegun);

    (Lane, Task) Taken(int at)
    {
        var next = queued[at].Dequeue();
        firstWaiting = queued[0].Count;
        return next;
    }

    void DoFirst()
    {
        while (firstWaiting > 0 && !Ended)
        {
            (Lane lane, Task task) next;
            lock (queued)
            {
                if (queued[0].Count == 0) return;
                next = Taken(0);
            }
            Do(next.lane, next.task);
        }
    }

    void Queue(int at, Lane lane, Task task)
    {
        if (Ended) { Do(lane, task); return; }
        lock (queued)
        {
            queued[at].Enqueue((lane, task));
            firstWaiting = queued[0].Count;
            Monitor.Pulse(queued);
        }
    }

    void Darken(bool to)
    {
        lock (queued)
        {
            dark = to;
            Monitor.PulseAll(queued);
        }
    }

    Task[] Queued(int at)
    {
        lock (queued) return System.Array.ConvertAll(queued[at].ToArray(), q => q.task);
    }

    protected override void QueueTask(Task task) => Queue(1, null, task);

    protected override bool TryExecuteTaskInline(Task task, bool taskWasPreviouslyQueued) => onFirst ? TryExecuteTask(task) : Usually(task);

    protected override IEnumerable<Task> GetScheduledTasks() => Queued(1);
}
