using System;
using System.Threading.Tasks;

// Steps that follow each other, shared out over the low work's threads (brief 561; an island's making, RaisingStep.MakeAll): what waits for nothing goes ahead of the rest (ahead), and a step no later one reads is made beside those after it (beside), so that whichever is done first leaves its thread to the other. Let go meanwhile it goes no further.
public sealed class StepsSharedOut
{
    public int many;
    public Func<int, bool> ahead, beside;
    public Action<int> make;
    public Func<double> clock;
    public Action<int, double> made;
    public Func<bool> letGo;
    Task<double>[] begun;

    public void All()
    {
        begun = new Task<double>[many];
        for (int k = 0; k < many; k++)
        {
            int one = k;
            if (ahead(k)) begun[k] = LowWork.Run(() => Made(one));
        }
        From(0);
    }

    double Made(int k)
    {
        double from = clock();
        make(k);
        return clock() - from;
    }

    void From(int first)
    {
        for (int k = first; k < many; k++)
        {
            if (letGo != null && letGo()) return;
            int next = k + 1;
            bool parts = beside(k);
            var others = parts ? LowWork.Run(() => From(next)) : null;
            made(k, begun[k] != null ? begun[k].Result : Made(k));
            if (!parts) continue;
            others.Wait();
            return;
        }
    }
}
