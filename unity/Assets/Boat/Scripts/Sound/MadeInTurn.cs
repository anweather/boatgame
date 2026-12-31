using System;
using System.Collections.Generic;
using System.Threading.Tasks;

// What workers have made, taken by the thread that draws one a picture, the first asked for first among those that are done (brief 638): a dozen sounds that are ready in the same picture, as a minute after a start, are a dozen pictures' work and not one's. What fails is told and passed over, and the next waits for the next picture.
public sealed class MadeInTurn
{
    readonly List<(Task made, Action then)> waiting = new();

    public int Waiting => waiting.Count;

    public void Add<T>(Task<T> made, Action<T> then) => waiting.Add((made, () => then(made.Result)));

    public void Add(Action then) => waiting.Add((Task.CompletedTask, then));

    public bool Step(Action<Exception> failed)
    {
        for (int i = 0; i < waiting.Count; i++)
        {
            var (made, then) = waiting[i];
            if (!made.IsCompleted) continue;
            waiting.RemoveAt(i);
            if (made.IsFaulted) failed(made.Exception);
            else then();
            return true;
        }
        return false;
    }
}
