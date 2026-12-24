using System.Collections;
using UnityEngine;

// The scripted run's 11 and 12: put in the water off the raft under sail, or in the storm with the sail down; the swimmer swims at her, takes hold when the ring is on her and hauls up, until aboard or the time is out.
public sealed class OverboardStretch : OwnStretch
{
    public const float OffTheBeam = 3f;

    readonly bool storm, astern;
    readonly float metres;

    public OverboardStretch(Probe probe, bool storm, bool astern, float metres) : base(probe)
    {
        this.storm = storm;
        this.astern = astern;
        this.metres = metres;
    }

    string Name => (storm ? "12 overboard in the storm" : "11 overboard under sail")
        + (astern || metres != OffTheBeam ? string.Format(Inv, ", {0:0} m {1}", metres, astern ? "astern" : "off the beam") : "");

    public override IEnumerator Play()
    {
        if (!Ready) yield break;
        var up = Vector3.up;
        if (storm) c.SkipToStorm(); else c.SkipToSea();
        boat.row = boat.steer = 0f;
        s.TestTake(null, Vector2.zero);
        s.TestRun(false);
        yield return new WaitForSeconds(2f);
        boat.Sail.set = storm ? 0f : 1f;
        yield return new WaitForSeconds(storm ? 0f : 6f);
        var off = InTheWater() - up * 1.5f;
        var to = boat.transform.position - off;
        s.Strand(off, Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg);
        probe.Begin(Name, Vector3.zero);
        probe.SwimsFor(storm ? 90f : 60f);
        System.Func<Vector3?> at = () => boat.transform.position + up * 0.3f;
        s.TestLook(at);
        s.TestMove(new Vector2(0f, 1f));
        s.TestRun(true);
        while (!probe.Ended && Mine)
        {
            if (s.HangingOn == boat) s.TestHaul();
            else if (!s.Aboard && s.CouldBoard == boat) s.TestLookAndHold(at);
            else if (!s.Aboard) { s.TestLook(at); s.TestMove(new Vector2(0f, 1f)); }
            yield return null;
        }
        if (!Mine) yield break;
        s.TestRun(false);
        s.TestMove(Vector2.zero);
        s.TestLook(() => null);
    }

    Vector3 InTheWater() => astern
        ? boat.transform.position - boat.transform.forward * (boat.design.length * 0.5f + metres)
        : boat.transform.position + boat.transform.right * (HullShape.HalfWidth(boat.design, 0f) + metres);
}
