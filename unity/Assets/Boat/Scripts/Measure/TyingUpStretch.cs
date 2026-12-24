using System.Collections;
using UnityEngine;

// The scripted run's second 9: after the first crossing the raft is rowed to the village's dock (to the post -tour-post names, else the nearest) and made fast, and when the starting wind let go is said.
public sealed class TyingUpStretch : PostStretch
{
    const string PostFlag = "-tour-post";

    float tiedAt = -1f;
    double tiedWorld = double.NaN;

    public TyingUpStretch(Probe probe) : base(probe) { }

    static Bollard Wanted() => SwitchValue.Whole(PostFlag, out int n) ? Bollard.At(n) : null;

    protected override Bollard PostNow() => Wanted() ?? base.PostNow();

    public override IEnumerator Play()
    {
        if (!Ready) yield break;
        probe.Begin("9 tied up at the village after the first trip", Vector3.zero);
        probe.Hurry(1f, 240f);
        bool blew = c.Breezing;
        boat.Sail.set = 0f;
        var wanted = Wanted();
        for (var rowed = RowWithinReach(wanted != null ? wanted.Top : village.DockHead, 120f); rowed.MoveNext();) yield return rowed.Current;
        if (!Mine || OutOfReach()) yield break;
        for (var held = HoldThePainterToThePost(); held.MoveNext();) yield return held.Current;
        bool windBefore = c.Breezing;
        HandsOff();
        for (var tied = SeeItTied(); tied.MoveNext();) yield return tied.Current;
        if (!Mine) yield break;
        probe.Say(Said(blew && windBefore));
        s.TestLook(() => null);
        probe.Ends();
    }

    IEnumerator SeeItTied()
    {
        for (float waited = 0f; waited < 1f && Mine; waited += GameClock.Step)
        {
            if (tiedAt < 0f && boat.Afloat.TiedTo != null) { tiedAt = probe.Elapsed; tiedWorld = GameClock.World; }
            yield return null;
        }
    }

    string Said(bool blewUntilThen)
    {
        if (boat.Afloat.TiedTo == null) return string.Format(Inv, "could not make fast ({0:0.0} m from the post)", Off(post));
        string wind = c.Breezing ? "and still blowing (not let go!)" : double.IsNaN(tiedWorld) ? "let go"
            : string.Format(Inv, "let go {0:0.00} s after the line was on ({1})", c.BreezeUntil - tiedWorld, c.LandedBy);
        return string.Format(Inv, "made fast to post {0} in {1:0} s; the starting wind {2} until then, {3}", boat.Afloat.TiedTo.Index, tiedAt, blewUntilThen ? "blowing" : "not blowing", wind);
    }
}
