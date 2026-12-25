using System.Globalization;
using UnityEngine;

// Whether somebody over the side got back (Probe, OverboardStretch): when they took hold of the raft and when they were aboard her.
public sealed class SwimmerWatched
{
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    readonly Boat raft;
    readonly float atMost;
    float heldAt = -1f, backAt = -1f;

    public SwimmerWatched(Boat raft, float atMost)
    {
        this.raft = raft;
        this.atMost = atMost;
    }

    public bool JustBack(Sailor s, float time)
    {
        if (s == null || raft == null) return false;
        if (heldAt < 0f && (s.HangingOn == raft || s.boat == raft)) heldAt = time;
        if (backAt >= 0f || s.boat != raft) return false;
        backAt = time;
        return true;
    }

    public string Said(float time)
    {
        if (backAt >= 0f) return string.Format(Inv, " | took hold in {0:0} s, aboard in {1:0} s", heldAt, backAt);
        if (heldAt >= 0f) return string.Format(Inv, " | took hold in {0:0} s, never aboard in {1:0} s", heldAt, atMost);
        var s = Sailor.Mine;
        float apart = s != null && raft != null ? Vector3.ProjectOnPlane(raft.transform.position - s.transform.position, Vector3.up).magnitude : -1f;
        return string.Format(Inv, " | never: the raft was {0:0} m off after {1:0} s", apart, time);
    }
}
