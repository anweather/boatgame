using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

// The home island begun ahead (C158): as soon as the game's parts know one another, before Unity loads the scene, its plan and its making start on a worker for the seed every game opens on (GroundHere.FirstSeed), and with them the village's shapes and the sea lane to the nearest city, which the first look at the weather asks for; Islands takes it at its first look if it is the same plan, the same seed and made with the same options, and otherwise it is dropped and the home made again (a save on another seed, -no-rocks). The island the player wakes on is begun before it (CayAhead), and what lies out of sight waits until the player is let go (LowWork.InTheDark). Gone on from a save (SavedStart), the wake-up island is made only where one was on it, and home only where it is near enough to be raised.
public static class HomeAhead
{
    static readonly object gate = new();
    static Task making;
    static RaisedIsland ahead;
    static int seed;
    static IslandOptions madeWith;
    static readonly CayAhead cay = new();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)]
    static void BeforeTheScene()
    {
        IslandsAsked.Begin();
        IslandLeavesDrawn.KeepsWith((sheet, paint) => MadeKept.Leaves(sheet, typeof(IslandSprayPaint).Module, BlockPacked.Bytes(IslandSprayPaint.Wide, IslandSprayPaint.High, IslandSprayPaint.Mips, false), paint));
        if (StartPlace.Away)
        {
            LowWork.Run(() => IslandPlan.Home(GroundHere.FirstSeed));
            return;
        }
        bool home = true;
        if (SavedStart.Read() is { } saved)
        {
            home = saved.HomeBeside(World.HomeCentre, Reach.BuildWithin);
            if (home) cay.Begin(GroundHere.FirstSeed, plan => plan.Covers(saved.Flat));
            else LowWork.Run(() => IslandPlan.Wreck(GroundHere.FirstSeed));
        }
        else cay.Begin(GroundHere.FirstSeed);
        LowWork.InTheDark = home && Castaway.StartsWrecked;
        if (home) Begin(GroundHere.FirstSeed);
        VillageHomes.Laid?.Ahead(GroundHere.FirstSeed);
        if (StartPlace.AnotherIsle) return;
        LowWork.First(() => HomeLane.Of(GroundHere.FirstSeed));
        LowWork.First(() => HomeLane.LayTheRest(GroundHere.FirstSeed));
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void NobodyIsHeld()
    {
        if (Castaway.Instance != null && Castaway.Wanted) return;
        LowWork.InTheDark = false;
        SavedStart.Over();
    }

    public static Task Begin(int worldSeed)
    {
        lock (gate)
        {
            seed = worldSeed;
            madeWith = IslandWorld.Current.Options;
            ahead = null;
            making = LowWork.Run(() =>
            {
                var b = new RaisedIsland(IslandPlan.Home(worldSeed), worldSeed);
                Volatile.Write(ref ahead, b);
                Islands.Make(b);
            });
            return making;
        }
    }

    public static RaisedIsland Take(IslandPlan plan, int worldSeed)
    {
        lock (gate)
        {
            if (cay.Take(plan, worldSeed) is { } first) return first;
            if (making == null) return null;
            if (worldSeed != seed || !madeWith.Equals(IslandWorld.Current.Options))
            {
                Drop();
                return null;
            }
            var task = making;
            SpinWait.SpinUntil(() => Volatile.Read(ref ahead) != null || task.IsCompleted);
            var b = Volatile.Read(ref ahead);
            if (b == null)
            {
                Drop();
                return null;
            }
            if (!ReferenceEquals(b.plan, plan))
            {
                if (plan.seed == b.plan.seed && plan.centre == b.plan.centre) Drop();
                return null;
            }
            b.making = task;
            making = null;
            ahead = null;
            return b;
        }
    }

    public static void Drop()
    {
        lock (gate)
        {
            making = null;
            ahead = null;
            cay.Drop();
        }
    }
}
