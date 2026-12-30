using System.Collections.Generic;
using System.Linq;

// A step of raising an island, the half the core holds: its order of making and raising, its round of drawing, its making from the plan off the main thread (Make), and every step found and put in order; what it does in Unity is RaisingStep.cs.
public abstract partial class RaisingStep
{
    public virtual int MakeOrder => 0;
    public virtual bool MadeFromThePlanAlone => false;
    public virtual bool MadeBeside(RaisedIsland island) => false;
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
}
