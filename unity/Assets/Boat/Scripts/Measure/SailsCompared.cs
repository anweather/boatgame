using System.Collections;
using System.Globalization;
using UnityEngine;

// The scripted run's 16: the raft before the same wind on the open sea on her own sail, then on the woven one, and how much faster that is.
public sealed class SailsCompared
{
    const float SettlesFor = 15f, SailedFor = 60f;

    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    readonly TourRunner tour;
    readonly TourLegs with;

    public SailsCompared(TourRunner tour, TourLegs with)
    {
        this.tour = tour;
        this.with = with;
    }

    public IEnumerator Play()
    {
        var sky = tour.theSky.InScene;
        sky.driveSea = false;
        float own = 0f;
        foreach (var cloth in new[] { SailCloth.Own, SailCloth.Woven })
        {
            bool woven = cloth == SailCloth.Woven;
            var along = SetSail(cloth);
            with.p.Begin(woven ? "16 the open sea before the wind, the woven sail" : "16 the open sea before the wind, the raft's own sail", along);
            with.p.Hurry(1f, SailedFor);
            float settled = GameClock.Time + SettlesFor;
            while (GameClock.Time < settled && !with.p.Finished) yield return null;
            var from = with.raft.transform.position;
            float began = GameClock.Time;
            while (!with.p.Finished) yield return null;
            float speed = Vector3.Dot(with.raft.transform.position - from, along) / Mathf.Max(GameClock.Time - began, 1f);
            if (!woven) own = speed;
            tour.Line(with.p.Report() + string.Format(Inv, " | {0:0.0} m2 of sail, {1:0.00} m/s before the wind after the first 15 s{2}", with.raft.Sail.area, speed,
                woven ? string.Format(Inv, ", {0:+0;-0}% on the raft's own sail in the same wind", (speed / Mathf.Max(own, 0.01f) - 1f) * 100f) : ""));
            with.s.TestTake(null, Vector2.zero);
        }
        with.raft.Rig.Fit(SailCloth.Own);
        sky.driveSea = true;
    }

    Vector3 SetSail(SailCloth cloth)
    {
        with.c.SkipToSea();
        with.raft.Rig.Fit(cloth);
        with.raft.Sail.set = 1f;
        with.s.TestTake(Grip.Tiller, Vector2.zero);
        var toward = tour.theSea.Weather.windToward;
        return new Vector3(toward.x, 0f, toward.y).normalized;
    }
}
