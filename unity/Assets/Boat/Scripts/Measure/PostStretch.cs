using System.Collections;
using UnityEngine;

// What the two stretches at the village's dock share (MooringStretch, TyingUpStretch): the raft rowed until a post is within the painter's reach, the painter taken and the post looked at.
public abstract class PostStretch : OwnStretch
{
    protected readonly Village village = Village.Instance;
    protected Bollard post;

    protected PostStretch(Probe probe) : base(probe) { }

    protected override bool Ready => base.Ready && village != null;

    protected virtual Bollard PostNow() => Nearest();

    Vector3 Bow => boat.transform.TransformPoint(boat.Gear.PainterCleat);

    Bollard Nearest()
    {
        Bollard best = null;
        float d = float.MaxValue;
        var bow = Bow;
        foreach (var one in Bollard.All)
            if ((one.Top - bow).magnitude < d) { d = (one.Top - bow).magnitude; best = one; }
        return best;
    }

    protected float Off(Bollard one) => one == null ? -1f : (one.Top - Bow).magnitude;

    protected IEnumerator RowWithinReach(Vector3 toward, float atMost)
    {
        probe.ArriveWithin = 0f;
        probe.SteerTo(toward);
        boat.row = 1f;
        float from = probe.Elapsed;
        while (Mine && Off(PostNow()) > BoatAfloat.PainterReach - 1.5f && probe.Elapsed - from < atMost) yield return null;
        StopRowing();
        yield return new WaitForSeconds(1f);
        post = PostNow();
    }

    protected bool OutOfReach()
    {
        if (Off(post) <= BoatAfloat.PainterReach) return false;
        probe.Ends(string.Format(Inv, "never came within reach of a post ({0:0.0} m)", Off(post)));
        return true;
    }

    protected void StopRowing()
    {
        probe.ForgetMark();
        boat.row = 0f;
    }

    protected IEnumerator HoldThePainterToThePost()
    {
        HandsOff();
        yield return new WaitForSeconds(0.3f);
        s.TestTake(Grip.Painter, Vector2.zero);
        yield return new WaitForSeconds(0.5f);
        s.TestLookAndHold(() => post.Top);
        yield return new WaitForSeconds(0.5f);
    }
}
