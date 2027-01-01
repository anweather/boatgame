// Whether an island comes out the same to the last bit (brief 561, StandWait): `ashorelaid.dll stand-print <seed> <key,key,...> [--played] [--kept] [switches]` makes each (with --played by the worker that runs in play, step after step; with --kept from the files a first making left) as the game does and says a sum over its plan and over all that each raising step made; the same lines from two builds are the same islands.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

public static partial class StandWait
{
    public static int Print(int seed, string[] keys, bool played, bool kept = false)
    {
        AsTheGame();
        foreach (string key in keys)
        {
            string at = kept ? KeptIn("stand-print") : null;
            if (kept) Settled(MadeOnce(seed, int.Parse(key)).island);
            IslandWorld.Use(new IslandWorld());
            var source = MadeIslands.Use();
            source.Warms = kept;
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
            if (kept) System.IO.Directory.Delete(at, true);
        }
        return 0;
    }

    static string SumOf(object of)
    {
        var one = new PrintSum(null);
        one.Part("one", of);
        return one.Said;
    }

    static void Printed(string key, RaisedIsland island)
    {
        RaisingStep.MakeAll(island, () => 0.0);
        island.madeSteps.Clear();
        var rock = island.Of<BrokenCliffsStep.Made>();
        rock.read = false;
        var near = rock.later?.Whole() ?? Array.Empty<BrokenCliffsStep.Handed>();
        string low = island.Of<IslandPlantsStep.Made>().planting == null ? "none" : SumOf(IslandPlantsStep.Whole(island));
        string stones = string.Concat((rock.kept ?? Array.Empty<BrokenCliffsStep.Handed>()).Concat(near).SelectMany(k => new object[] { k.key, k.rock.corners, k.rock.worn, k.rock.tris, k.core.corners, k.core.tris, k.turf, k.madeTurf, k.turfTris, k.lo, k.hi, k.solid?.at, k.solid?.tris }).Select(SumOf));
        string squares = island.Of<GroundStep.Made>().points is not { } points ? "none" : SumOf(Enumerable.Range(0, points.Squares).Select(points.SquareOf).Where(q => q != null).SelectMany(q => q.of.levels.SelectMany(l => new[] { l.corners, l.tris })).ToList());
        MadeWhole.Fill(island);
        (rock.kept, rock.cores) = (null, null);
        void Say(string name, object of)
        {
            var sum = new PrintSum(null);
            sum.Part(name, of);
            Console.WriteLine($"{key}\t{name}\t{sum.Said}");
        }
        Say("the rock's pieces", stones);
        Say("the low plants", low);
        Say("the ground's squares", squares);
        shore = ShoreKept.Of(island.Kept, BrokenCliffsStep.Shoals(island), island.n, island.step, island.plan.reefAt > 0f || island.plan.laid is { Reefed: true });
        Say("the surf's shore", shore.cells.Concat(shore.ways).SelectMany(v => new[] { v.x, v.y, v.z, v.w }).ToArray());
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
