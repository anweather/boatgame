using System.Collections;
using System.Globalization;
using UnityEngine;

// A stretch the measurer plays by itself (Probe): the player, the start and the raft it is played with, stopped as soon as another is begun. A step of it that is a method of its own is gone through by its caller (foreach is not for enumerators: while MoveNext, yield Current), so it takes the same frames as if it were written out.
public abstract class OwnStretch
{
    protected static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    protected readonly Probe probe;
    protected readonly Sailor s = Sailor.Mine;
    protected readonly Castaway c = Castaway.Instance;
    protected readonly Boat boat;
    readonly int mine;

    protected OwnStretch(Probe probe, bool stowedToo = false)
    {
        this.probe = probe;
        mine = probe.Run;
        boat = MeasuredRaft.Last(stowedToo);
    }

    protected bool Mine => probe.Run == mine;

    protected virtual bool Ready => s != null && c != null && boat != null;

    public abstract IEnumerator Play();

    protected void HandsOff()
    {
        s.TestTake(null, Vector2.zero);
        s.TestClose(false);
    }
}
