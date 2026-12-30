using System.Collections.Generic;
using System.Linq;

// A step of raising an island, the half the core holds: its order of making and raising, its round of drawing, its making from the plan off the main thread (Make), every step found and put in order, all of them made (MakeAll) and, where an island is dropped before it was raised, what they told others of it taken back (TakeAllBack); what it does in Unity is RaisingStep.cs.
public abstract partial class RaisingStep
{
    public virtual int MakeOrder => 0;
    public virtual bool MadeFromThePlanAlone => false;
    public virtual bool MadeBeside => false;
    public virtual int RaiseOrder => 0;
    public virtual int DrawRound => 0;
    public virtual bool Taken => true;

    string raising, later, collide;
    public string Raising => raising ??= GetType().Name + ".Raise";
    public string LaterName => later ??= GetType().Name + ".Later";
    public string Colliding => collide ??= GetType().Name + ".Collide";

    public virtual void Make(RaisedIsland island) { }
    public virtual void TakeBack(RaisedIsland island) { }
    public virtual bool HidesNear(RaisedIsland island, float away) => false;
    public virtual bool Busy(RaisedIsland island) => false;

    static readonly RaisingStep[] all = typeof(RaisingStep).Assembly.GetTypes()
        .Where(t => t.IsSubclassOf(typeof(RaisingStep)) && !t.IsAbstract)
        .OrderBy(t => t.FullName, System.StringComparer.Ordinal)
        .Select(t => (RaisingStep)System.Activator.CreateInstance(t))
        .Where(s => s.Taken)
        .ToArray();

    public static readonly RaisingStep[] ByMake = all.OrderBy(s => s.MakeOrder).ToArray();
    public static readonly RaisingStep[] ByRaise = all.OrderBy(s => s.RaiseOrder).ToArray();
    public static readonly int[] DrawRounds = all.Select(s => s.DrawRound).Distinct().OrderBy(r => r).ToArray();

    public static IReadOnlyList<RaisingStep> All => all;

    public static void MakeAll(RaisedIsland island, System.Func<double> clock, System.Func<bool> letGo = null)
    {
        Shared(island, clock, letGo).All();
        island.Kept.LetGo();
    }

    static StepsSharedOut Shared(RaisedIsland island, System.Func<double> clock, System.Func<bool> letGo) => new()
    {
        many = ByMake.Length, ahead = k => ByMake[k].MadeFromThePlanAlone, beside = k => ByMake[k].MadeBeside, make = k => ByMake[k].Make(island), clock = clock, letGo = letGo,
        made = (k, seconds) => { lock (island.madeSteps) island.madeSteps.Add((ByMake[k].GetType().Name, seconds)); },
    };

    public static void TakeAllBack(RaisedIsland island)
    {
        foreach (var s in ByMake) s.TakeBack(island);
    }
}
