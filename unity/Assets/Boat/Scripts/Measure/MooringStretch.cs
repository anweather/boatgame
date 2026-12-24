using System.Collections;
using UnityEngine;

// The scripted run's 13: rowed for the dock's head and made fast, a minute there with the sail up (how far the bow strays), then cast off and rowed out as a raft leaves the village (how far off 20 s later).
public sealed class MooringStretch : PostStretch
{
    const float SailUpFor = 60f, RowedOutFor = 20f;

    float line, worst;
    bool free;

    public MooringStretch(Probe probe) : base(probe) { }

    public override IEnumerator Play()
    {
        if (!Ready) yield break;
        c.SkipToVillage();
        boat.row = boat.steer = 0f;
        s.TestTake(Grip.Tiller, Vector2.zero);
        yield return new WaitForSeconds(1f);
        probe.Begin("13 tied at the dock", Vector3.zero);
        probe.Hurry(8f, 300f);
        for (var rowed = RowWithinReach(village.DockHead, 40f); rowed.MoveNext();) yield return rowed.Current;
        if (!Mine || OutOfReach()) yield break;
        for (var held = HoldThePainterToThePost(); held.MoveNext();) yield return held.Current;
        HandsOff();
        yield return new WaitForSeconds(1f);
        if (boat.Afloat.TiedTo == null)
        {
            probe.Ends(string.Format(Inv, "could not make fast ({0:0.0} m from the post)", Off(post)));
            yield break;
        }
        for (var tied = SailUp(); tied.MoveNext();) yield return tied.Current;
        for (var left = CastOffAndRowOut(); left.MoveNext();) yield return left.Current;
        probe.Say(string.Format(Inv, "made fast on {0:0.0} m of line: the bow at most {1:0.0} m from the post in 60 s, sail up; cast off{2} and rowed out: {3:0.0} m off 20 s later",
            line, worst, free ? "" : " (it would not!)", Off(post)));
        LookDown();
        s.TestTake(null, Vector2.zero);
        probe.Ends();
    }

    void LookDown() => s.TestLook(() => Camera.main.transform.position - Vector3.up * 10f);

    IEnumerator SailUp()
    {
        line = boat.Afloat.TieLength;
        boat.Sail.set = 1f;
        float from = probe.Elapsed;
        while (Mine && probe.Elapsed - from < SailUpFor)
        {
            worst = Mathf.Max(worst, Off(boat.Afloat.TiedTo));
            yield return null;
        }
    }

    IEnumerator CastOffAndRowOut()
    {
        LookDown();
        s.TestTake(Grip.Painter, Vector2.zero);
        yield return new WaitForSeconds(0.5f);
        free = boat.Afloat.TiedTo == null;
        boat.Sail.set = 0f;
        var home = IslandPlan.Home(village.seed);
        probe.SteerTo(village.DockHead + new Vector3(home.villageWay.x, 0f, home.villageWay.y) * 60f);
        probe.ArriveWithin = 0f;
        boat.row = 1f;
        float from = probe.Elapsed;
        while (Mine && probe.Elapsed - from < RowedOutFor) yield return null;
        StopRowing();
    }
}
