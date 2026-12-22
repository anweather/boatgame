using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public abstract class RaisingStep
{
    public virtual int MakeOrder => 0;
    public virtual bool MadeFromThePlanAlone => false;
    public virtual int RaiseOrder => 0;
    public virtual int DrawRound => 0;
    public virtual bool Taken => true;

    string raising, later, collide;
    public string Raising => raising ??= GetType().Name + ".Raise";
    public string LaterName => later ??= GetType().Name + ".Later";
    public string Colliding => collide ??= GetType().Name + ".Collide";

    public virtual void Begin(Islands islands) { }
    public virtual void End(Islands islands) { }
    public virtual void Make(RaisedIsland island) { }
    public virtual void Raise(RaisedIsland island) { }

    public virtual IEnumerable RaiseInParts(RaisedIsland island)
    {
        Raise(island);
        yield break;
    }
    public virtual IEnumerable Later(RaisedIsland island) { yield break; }
    public virtual IEnumerable<Mesh> Solids(RaisedIsland island) => System.Array.Empty<Mesh>();
    public virtual void Collide(RaisedIsland island) { }
    public virtual void Looked(Islands islands, Vector2 eye) { }
    public virtual bool HidesNear(RaisedIsland island, float away) => false;
    public virtual bool Busy(RaisedIsland island) => false;
    public virtual void EveryFrame(Islands islands) { }
    public virtual void Draw(RaisedIsland island, Camera eye) { }
    public virtual void Drop(RaisedIsland island) { }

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
