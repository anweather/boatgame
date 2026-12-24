using System.Collections;
using UnityEngine;

// The scripted run's 15: left in the open sea far from the raft until washed up, and where: how long until dark, on whose beach, how far from where lost.
public sealed class WashedUpStretch : OwnStretch
{
    readonly WashUp wash = WashUp.Instance;

    public WashedUpStretch(Probe probe) : base(probe) { }

    protected override bool Ready => base.Ready && wash != null;

    public override IEnumerator Play()
    {
        if (!Ready) yield break;
        c.SkipToSea();
        boat.row = boat.steer = 0f;
        s.TestTake(null, Vector2.zero);
        s.TestRun(false);
        yield return new WaitForSeconds(2f);
        var off = boat.transform.position + boat.transform.right * 300f - Vector3.up * 1.5f;
        s.Strand(off, s.Yaw);
        s.TestLook(() => null);
        s.TestMove(Vector2.zero);
        int times = wash.Times;
        probe.Begin("15 washed up", Vector3.zero);
        probe.Hurry(1f, 200f);
        float beganAt = GameClock.Time;
        while (Mine && !probe.Ended && (wash.Times == times || wash.Washing)) yield return null;
        if (!Mine) yield break;
        if (wash.Times == times)
        {
            probe.Say(string.Format(Inv, "never washed up: {0:0} s adrift, {1:0} m from the raft", wash.Adrift, Vector3.ProjectOnPlane(boat.transform.position - s.transform.position, Vector3.up).magnitude));
            yield break;
        }
        float dark = wash.LostAtTime - beganAt;
        yield return new WaitForSeconds(5f);
        if (!Mine) yield break;
        probe.Ends(Ashore(dark));
    }

    string Ashore(float dark)
    {
        var feet = s.transform.position;
        float sea = probe.theSea.HeightAt(feet);
        var lost = wash.LostAt - wash.CameTo;
        lost.y = 0f;
        return string.Format(Inv, "dark {0:0} s after going over; came to {1:0} m from where lost, on {2}'s beach, its nearest; 5 s later {3}, the feet {4:0.00} m above the sea; the hour {5}",
            dark, lost.magnitude, Island(), s.Aboard ? "aboard" : s.Swimming ? "swimming" : "standing", feet.y - sea, wash.HourMoved ? "moved on " + WashUp.HoursOn + " h" : "not moved");
    }

    string Island() => wash.CameOn == null ? "no island"
        : wash.CameOn == IslandPlan.Home(1) ? "the village's island"
        : wash.CameOn == IslandPlan.Wreck(1) ? "the wreck island"
        : "a " + wash.CameOn.kind + " island";
}
