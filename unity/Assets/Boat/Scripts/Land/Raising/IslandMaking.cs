using System;
using System.Collections.Generic;
using System.Threading.Tasks;

// The making of one island off the main thread (T79, brief 561): every raising step's made half in its order; what is made from the plan alone goes ahead of the rest (MadeFromThePlanAlone), what no later step reads goes beside them (MadeBeside), and both are waited for at the end. An island let go meanwhile is made no further, and what its steps had told others of it (what is heard of its water) is taken back.
public static class IslandMaking
{
    public static void TakeBack(RaisedIsland island)
    {
        foreach (var s in RaisingStep.ByMake) s.TakeBack(island);
    }

    public static void All(RaisedIsland island, Func<double> clock, Func<bool> letGo = null)
    {
        var ahead = new Dictionary<RaisingStep, Task<double>>();
        Task<double> Aside(RaisingStep step) => LowWork.Run(() =>
        {
            double began = clock();
            step.Make(island);
            return clock() - began;
        });
        foreach (var s in RaisingStep.ByMake)
            if (s.MadeFromThePlanAlone) ahead[s] = Aside(s);
        var beside = new List<(int at, Task<double> made)>();
        try
        {
            foreach (var s in RaisingStep.ByMake)
            {
                if (letGo != null && letGo()) return;
                double from = clock();
                if (ahead.TryGetValue(s, out var made)) from = clock() - made.Result;
                else if (s.MadeBeside(island))
                {
                    beside.Add((island.madeSteps.Count, Aside(s)));
                    island.madeSteps.Add((s.GetType().Name, 0.0));
                    continue;
                }
                else s.Make(island);
                island.madeSteps.Add((s.GetType().Name, clock() - from));
            }
        }
        finally
        {
            foreach (var (at, made) in beside) island.madeSteps[at] = (island.madeSteps[at].step, made.Result);
        }
    }
}
