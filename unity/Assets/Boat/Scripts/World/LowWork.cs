using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

// Work that may wait for the game (T83): its own threads, in play below the game's priority (Below), so the main thread, the physics step and the engine's workers are never queued behind it for a time slice; its loop (For) is shared by the calling thread and whichever of them are free, and waits only for the pieces already begun.
public sealed class LowWork : TaskScheduler
{
    public static readonly LowWork Threads = new(System.Math.Max(3, System.Environment.ProcessorCount - 2));

    public static Task Run(System.Action work) => Task.Factory.StartNew(work, CancellationToken.None, TaskCreationOptions.DenyChildAttach, Threads);

    public static Task<T> Run<T>(System.Func<T> work) => Task.Factory.StartNew(work, CancellationToken.None, TaskCreationOptions.DenyChildAttach, Threads);

    public static void For(int from, int to, System.Action<int> body)
    {
        if (to <= from) return;
        var loop = new Loop(from, to, body);
        int helpers = System.Math.Min(Threads.Count, to - from - 1);
        for (int h = 0; h < helpers; h++) Task.Factory.StartNew(loop.Take, CancellationToken.None, TaskCreationOptions.DenyChildAttach, Threads);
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

        public void Take()
        {
            while (true)
            {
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

    readonly BlockingCollection<Task> queued = new();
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

    public static bool OnOne => onOne;

    public override int MaximumConcurrencyLevel => threads.Length;

    void Serve()
    {
        onOne = true;
        foreach (var task in queued.GetConsumingEnumerable())
        {
            var wanted = Below ? ThreadPriority.BelowNormal : ThreadPriority.Normal;
            if (Thread.CurrentThread.Priority != wanted) Thread.CurrentThread.Priority = wanted;
            TryExecuteTask(task);
        }
    }

    protected override void QueueTask(Task task) => queued.Add(task);

    protected override bool TryExecuteTaskInline(Task task, bool taskWasPreviouslyQueued) => TryExecuteTask(task);

    protected override IEnumerable<Task> GetScheduledTasks() => queued.ToArray();
}
