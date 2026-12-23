// Independent runs of one test sailed side by side (T126, as T101 did in place): a thread to each run, their answers given back in the order asked, so a test prints and checks them as if they had run one after another. Each run makes its own boat and its own sea and prints nothing.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public static class SideBySide
{
    public static T[] Runs<T>(params Func<T>[] runs)
    {
        var tasks = runs.Select(r => Task.Factory.StartNew(r, TaskCreationOptions.LongRunning)).ToArray();
        return tasks.Select(t => t.GetAwaiter().GetResult()).ToArray();
    }

    public static T[] Each<A, T>(IEnumerable<A> of, Func<A, T> run) => Runs(of.Select(a => (Func<T>)(() => run(a))).ToArray());
}
