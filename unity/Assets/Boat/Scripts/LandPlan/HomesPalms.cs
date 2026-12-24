// The grown home's palms, stood once for everybody who asks (#1708): its raising, its far shape, the coconuts under them and the great storm each asked for them at a new game's start, and each stood them again. Whoever asks while they are being stood waits for them; they are read from their file when it is there (WorkKept).
using System;
using System.Threading;

public sealed class HomesPalms
{
    readonly IslandPlan of;
    readonly int seed;
    readonly Lazy<PalmGroves.Palm[]> palms;

    HomesPalms(IslandPlan plan, int worldSeed)
    {
        of = plan;
        seed = worldSeed;
        palms = new Lazy<PalmGroves.Palm[]>(() => Stood(plan, worldSeed));
    }

    public static PalmGroves.Palm[] Of(IslandPlan plan, int worldSeed)
    {
        var home = Volatile.Read(ref plan.palmsStood);
        if (home == null || home.of != plan)
        {
            var mine = new HomesPalms(plan, worldSeed);
            var had = Interlocked.CompareExchange(ref plan.palmsStood, mine, home);
            home = had == home ? mine : had;
        }
        return home.seed == worldSeed ? home.palms.Value : Stood(plan, worldSeed);
    }

    static PalmGroves.Palm[] Stood(IslandPlan plan, int worldSeed)
    {
        if (!WorkKept.On) return PalmGroves.Stood(plan, worldSeed).ToArray();
        var print = WorkKept.Print("home's palms", plan);
        print.Add(worldSeed);
        string said = print.Said();
        PalmGroves.Palm[] all = null;
        if (WorkKept.Read(said, r => all = r.Take<PalmGroves.Palm>())) return all;
        all = PalmGroves.Stood(plan, worldSeed).ToArray();
        WorkKept.Write(said, w => w.Put(all));
        return all;
    }
}
