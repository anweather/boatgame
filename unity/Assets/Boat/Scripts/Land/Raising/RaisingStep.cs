using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract partial class RaisingStep
{
    string drawing;

    public string Drawing => drawing ??= GetType().Name + ".Draw";

    public virtual void Begin(Islands islands) { }
    public virtual void End(Islands islands) { }
    public virtual void Raise(RaisedIsland island) { }

    public virtual IEnumerable RaiseInParts(RaisedIsland island)
    {
        Raise(island);
        yield break;
    }
    public virtual IEnumerable Later(RaisedIsland island) { yield break; }
    public virtual IEnumerable<Mesh> Solids(RaisedIsland island) => System.Array.Empty<Mesh>();
    public virtual IEnumerable<Mesh> DrawnApart(RaisedIsland island) => System.Array.Empty<Mesh>();
    public virtual void Collide(RaisedIsland island) { }

    public virtual IEnumerable CollideInParts(RaisedIsland island)
    {
        Collide(island);
        yield break;
    }
    public virtual bool SolidAt(RaisedIsland island, Vector2 local) => true;
    public virtual void Looked(Islands islands, Vector2 eye) { }
    public virtual void EveryFrame(Islands islands) { }
    public virtual void Draw(RaisedIsland island, Camera eye) { }
    public virtual bool LeavesPainting(RaisedIsland island, float away) => false;
    public virtual bool InHand(RaisedIsland island) => false;
    public virtual void Drop(RaisedIsland island) { }
}
