// LowWork on a page (the game's own is World/LowWork.cs): a worker in a browser has the one thread, so the work is done at once, in its order, by whoever asks for it.
using System;
using System.Threading.Tasks;

public static class LowWork
{
    public static volatile bool Below;

    public static bool OnOne => false;

    public static Task Run(Action work)
    {
        work();
        return Task.CompletedTask;
    }

    public static Task<T> Run<T>(Func<T> work) => Task.FromResult(work());

    public static void For(int from, int to, Action<int> body)
    {
        for (int k = from; k < to; k++) body(k);
    }
}
