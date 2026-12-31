// Whether an island comes out the same to the last bit (brief 561, StandWait): `ashorelaid.dll stand-print <seed> <key,key,...> [--played] [switches]` makes each (with --played by the worker that runs in play, step after step) as the game does and says a sum over its plan and over all that each raising step made; the same lines from two builds are the same islands.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

public static partial class StandWait
{
    public static int Print(int seed, string[] keys, bool played)
    {
        AsTheGame();
        foreach (string key in keys)
        {
            IslandWorld.Use(new IslandWorld());
            var source = MadeIslands.Use();
            source.Only = int.Parse(key);
            var p = source.PlacedIn(seed).First(o => o.key == source.Only);
            var into = new List<IslandPlan>();
            if (!played) source.In(seed, p.i, p.j, into);
            else
            {
                MadeIslands.Stop();
                source = MadeIslands.Use(true);
                source.Only = int.Parse(key);
                IslandWorld.Current.Focus = p.centre;
                do
                {
                    System.Threading.Thread.Sleep(20);
                    into.Clear();
                    source.In(seed, p.i, p.j, into);
                } while (source.Failed == null && (into[0].outline || into[0].coarse));
            }
            Printed(key, new RaisedIsland(into[0], seed));
        }
        return 0;
    }

    static void Printed(string key, RaisedIsland island)
    {
        RaisingStep.MakeAll(island, () => 0.0);
        island.madeSteps.Clear();
        void Say(string name, object of)
        {
            var sum = new PrintSum(null);
            sum.Part(name, of);
            Console.WriteLine($"{key}\t{name}\t{sum.Said}");
        }
        Say("plan", island.plan);
        Say("planted", island.plan.planted);
        Say("laid", island.plan.laid);
        Say("trail", ViewTrails.On(island.plan));
        Say("find", TrailFinds.On(island.plan));
        Say("smoke", island.plan.smoke);
        Say("island", island);
        var state = (IDictionary)typeof(RaisedIsland).GetField("state", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(island);
        foreach (Type type in state.Keys.Cast<Type>().OrderBy(t => t.FullName, StringComparer.Ordinal)) Say(type.FullName, state[type]);
    }
}
