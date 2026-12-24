using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// The scripted run's crossing of the world's seam (-tour-wrap, W02): the raft sailed east over it, the most she moved, rolled and pitched in a frame on the way and at the seam, and whether the sea, the wind and the islands a world's round apart are the same.
public sealed class SeamLeg
{
    const float From = 200f, WindStrength = 3f, SailedFor = 240f, IslandsWithin = 12000f, IslandsPast = 3000f, SeaEvery = 5f;
    const int SeaSteps = 20;

    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    struct Step { public float ride, roll, pitch, off; }

    readonly TourRunner tour;
    readonly TourLegs with;
    readonly Boat raft;
    readonly Vector3 east = Vector3.right;
    Sea sea;
    Step most, atSeam;
    float crossedAt = -1f;

    public SeamLeg(TourRunner tour, TourLegs with)
    {
        this.tour = tour;
        this.with = with;
        raft = with.raft;
    }

    public IEnumerator Play()
    {
        var sky = tour.theSky.InScene;
        sea = tour.theSea.InScene;
        with.c.SkipToSea();
        yield return MeasurerWait.Scaled(1f);
        sky.driveSea = false;
        var start = SetSail();
        yield return MeasurerWait.Scaled(5f);
        with.p.SteerTo(start + east * 5000f);
        with.p.Begin("W02 across the world's seam going east", east);
        with.p.Hurry(1f, SailedFor);
        for (var sailed = Watched(); sailed.MoveNext();) yield return sailed.Current;
        with.p.SteerTo(null);
        string seam = Said(raft.transform.position);
        tour.Line(with.p.Report() + seam);
        with.s.TestTake(null, Vector2.zero);
        sky.driveSea = true;
    }

    Vector3 SetSail()
    {
        var w = sea.weather;
        w.windStrength = WindStrength;
        w.windToward = Vector2.right;
        w.gusts = 0.15f;
        sea.weather = w;
        with.s.TestLook(() => null);
        with.s.TestMove(Vector2.zero);
        with.s.Strand(with.s.transform.position, with.s.Yaw);
        with.s.Board(raft, raft.transform.position);
        raft.Afloat.MakeFast(null, 0f);
        var start = new Vector3(World.East - From, 0f, World.HomeCentre.y);
        start.y = sea.HeightAt(start) + 0.15f;
        with.c.Place(start, Quaternion.LookRotation(east, Vector3.up));
        raft.Sail.set = 1f;
        with.s.TestTake(Grip.Tiller, Vector2.zero);
        return start;
    }

    IEnumerator Watched()
    {
        float lastRide = float.NaN, lastRoll = 0f, lastPitch = 0f, sinceBegun = 0f;
        var lastAt = raft.transform.position;
        while (!with.p.Finished)
        {
            yield return null;
            sinceBegun += GameClock.Step;
            var at = raft.transform.position;
            float ride = at.y - sea.HeightAt(at);
            float roll = Mathf.Atan2(raft.transform.right.y, raft.transform.up.y) * Mathf.Rad2Deg;
            float pitch = Mathf.Atan2(raft.transform.forward.y, raft.transform.up.y) * Mathf.Rad2Deg;
            if (!float.IsNaN(lastRide))
            {
                Took(new Step
                {
                    ride = Mathf.Abs(ride - lastRide),
                    roll = Mathf.Abs(Mathf.DeltaAngle(roll, lastRoll)),
                    pitch = Mathf.Abs(Mathf.DeltaAngle(pitch, lastPitch)),
                    off = Mathf.Abs((at - lastAt).magnitude - raft.Body.linearVelocity.magnitude * GameClock.Step),
                }, at.x, sinceBegun);
            }
            (lastRide, lastRoll, lastPitch, lastAt) = (ride, roll, pitch, at);
        }
    }

    void Took(Step now, float x, float sinceBegun)
    {
        most.ride = Mathf.Max(most.ride, now.ride);
        most.roll = Mathf.Max(most.roll, now.roll);
        most.pitch = Mathf.Max(most.pitch, now.pitch);
        most.off = Mathf.Max(most.off, now.off);
        if (crossedAt >= 0f || x < World.East) return;
        crossedAt = sinceBegun;
        atSeam = now;
    }

    string Said(Vector3 end)
    {
        float seaApart = 0f, windApart = 0f;
        for (int k = -SeaSteps; k <= SeaSteps; k++)
        {
            var here = new Vector3(World.East + k * SeaEvery, 0f, end.z);
            var there = here - east * World.Around;
            seaApart = Mathf.Max(seaApart, Mathf.Abs(sea.HeightAt(here) - sea.HeightAt(there)));
            windApart = Mathf.Max(windApart, (sea.WindAt(here) - sea.WindAt(there)).magnitude);
        }
        var (islands, same) = Islands(end.z);
        return string.Format(Inv,
            " | {0} the seam {1:0.0} s in, at {2:0.0} m east of it at the end | each frame at most: ride {3:0.000} m, roll {4:0.00} deg, pitch {5:0.00} deg, off its speed {6:0.000} m; at the seam {7:0.000} m, {8:0.00}, {9:0.00}, {10:0.000} m | the sea at x and x - {11:0} km apart by at most {12:0.000} m, the wind {13:0.000} m/s | islands within 12 km past the seam {14}, the same as their copies {15}",
            crossedAt >= 0f ? "crossed" : "never crossed", crossedAt, end.x - World.East, most.ride, most.roll, most.pitch, most.off,
            atSeam.ride, atSeam.roll, atSeam.pitch, atSeam.off, World.Around / 1000f, seaApart, windApart, islands, same);
    }

    static (int islands, int same) Islands(float z)
    {
        var near = new List<IslandPlan>();
        var copies = new List<IslandPlan>();
        IslandPlan.Near(1, new Vector2(World.East + IslandsPast, z), IslandsWithin, near);
        IslandPlan.Near(1, new Vector2(World.West + IslandsPast, z), IslandsWithin, copies);
        int same = 0;
        foreach (var a in near)
            if (copies.Exists(b => (a.centre - new Vector2(World.Around, 0f) - b.centre).magnitude < 0.01f && a.kind == b.kind)) same++;
        return (near.Count, same);
    }
}
