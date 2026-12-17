// A boat swung slowly up toward the wind with the helm trimming her: where her windward tell-tale first lifts and stays lifted, where her luff first shivers, and where she made the most way to windward, each as degrees off the wind.
using System.Globalization;
using System.Linq;

public static class Luff
{
    public const float Window = 6f;

    public static float FirstHeld(TrialRun r, System.Func<Moment, bool> holds)
    {
        var m = r.trace;
        for (int i = 0; i < m.Count; i++)
        {
            int j = i;
            int held = 0, all = 0;
            while (j < m.Count && m[j].t - m[i].t < Window)
            {
                all++;
                if (holds(m[j])) held++;
                j++;
            }
            if (j < m.Count && held * 2 > all) return m[i].off;
        }
        return float.NaN;
    }

    public static (float off, float toWindward) BestToWindward(TrialRun r)
    {
        var m = r.trace;
        float bestOff = float.NaN, best = float.NegativeInfinity;
        for (int i = 0; i < m.Count; i++)
        {
            var near = m.Where(x => x.t >= m[i].t - Window * 0.5f && x.t < m[i].t + Window * 0.5f).ToList();
            if (near.Count == 0 || m[i].t < Window) continue;
            float mean = near.Average(x => x.toWindward);
            if (mean > best)
            {
                best = mean;
                bestOff = near.Average(x => x.off);
            }
        }
        return (bestOff, best);
    }

    public static string Said(TrialRun r)
    {
        float lifts = FirstHeld(r, x => x.reading == TellTales.Reading.WindwardLifts);
        float shivers = FirstHeld(r, x => x.luffing);
        var (bestOff, best) = BestToWindward(r);
        return string.Format(CultureInfo.InvariantCulture, "{0}: windward yarn lifts from {1:0.0} degrees off, luff shivers from {2:0.0}, best to windward {3:0.00} kn at {4:0.0}",
            Trials.Boats[r.boat], lifts, shivers, best, bestOff);
    }
}
