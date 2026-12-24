using System.Collections;
using UnityEngine;

// The scripted run's 14: the new mast fetched from the village to the raft at the dock and stepped, then the raft under sail in the starting wind, set by hand, for half a minute.
public sealed class NewMastStretch : OwnStretch
{
    const float SailedFor = 30f, FromTheDock = 200f;

    readonly Sky sky;
    readonly Sea sea;
    readonly Village village = Village.Instance;

    public NewMastStretch(Probe probe) : base(probe)
    {
        sky = probe.theSky.InScene;
        sea = probe.theSea.InScene;
    }

    protected override bool Ready => base.Ready && village != null && sky != null && sea != null;

    public override IEnumerator Play()
    {
        if (!Ready) yield break;
        probe.Begin("14 the new mast from the village", Vector3.zero);
        probe.Hurry(1f, 400f);
        bool broken = boat.Rig.MastBroken;
        string fetched = "";
        yield return new MastFetched(s, boat, said => fetched = said, () => !Mine).Fetch();
        if (!Mine) yield break;
        bool stepped = broken && !boat.Rig.MastBroken;
        s.TestLook(() => null);
        s.TestMove(Vector2.zero);
        var way = SetSail();
        yield return new WaitForSeconds(5f);
        var from = boat.transform.position;
        probe.SteerTo(village.DockHead);
        probe.ArriveWithin = 0f;
        yield return new WaitForSeconds(SailedFor);
        probe.ForgetMark();
        if (!Mine) yield break;
        float made = Vector3.Dot(boat.transform.position - from, way) / SailedFor;
        sky.driveSea = true;
        probe.Say(string.Format(Inv, "{0}; the mast {1}; then under sail in the starting wind (by hand, wind level {2:0.0}) {3:0.00} m/s its way over 30 s",
            fetched, stepped ? "stepped" : broken ? "still broken" : "was not broken", IslandPlan.BreezeStrength, made));
        s.TestTake(null, Vector2.zero);
        probe.Ends();
    }

    Vector3 SetSail()
    {
        s.Strand(s.transform.position, s.Yaw);
        s.Board(boat, boat.transform.position);
        boat.Afloat.MakeFast(null, 0f);
        sky.driveSea = false;
        var w = sea.weather;
        w.windStrength = IslandPlan.BreezeStrength;
        w.windToward = sky.breezeToward;
        w.gusts = 0.15f;
        sea.weather = w;
        var way = new Vector3(sky.breezeToward.x, 0f, sky.breezeToward.y).normalized;
        var start = village.DockHead - way * FromTheDock;
        start.y = sea.HeightAt(start) + 0.15f;
        c.Place(start, Quaternion.LookRotation(way, Vector3.up));
        boat.Sail.set = 1f;
        s.TestTake(Grip.Tiller, Vector2.zero);
        return way;
    }
}
