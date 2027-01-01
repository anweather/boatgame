// Where a path that is there gets steps (704): only where it climbs more than a foot likes and no more than a stair can, in flights with a bare landing between, long enough that one flight's ground never lies over the next one's pit, none in a hairpin or where the ground is not free; and every flight's trodden earth covers what is dug out under it.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class PathFlightsTests
{
    static WornPath Up(int seed, float length = 80f) => WornPath.Along(Enumerable.Range(0, (int)length + 1).Select(k => new Vector2(2f * Mathf.Sin(k * 0.05f), k)), 0.8f, 1f, PathGround.Lawn, seed);

    static float Slope(Vector2 at) => 0.42f * at.y;

    static List<StepsLaid> Laid(List<PathFlight> flights, System.Func<Vector2, float> ground) => flights.ConvertAll(f => new StepsLaid(f.path, ground, StepStuff.Squared, 0.5f, 0.6f, PathFlights.Steep * 0.8f, PathFlights.LedIn));

    [Test]
    public void AGentlePathAndACliffHaveNone()
    {
        Assert.That(PathFlights.Of(Up(3), at => 0.1f * at.y, _ => true), Is.Empty);
        Assert.That(PathFlights.Of(Up(3), at => 2f * at.y, _ => true), Is.Empty);
        Assert.That(PathFlights.Of(Up(3), Slope, _ => false), Is.Empty);
    }

    [Test]
    public void FlightsHaveLandingsBetweenThatNoTwoPitsShare()
    {
        for (int seed = 0; seed < 20; seed++)
        {
            var flights = PathFlights.Of(Up(seed), Slope, _ => true);
            Assert.That(flights.Count, Is.GreaterThan(3));
            for (int k = 1; k < flights.Count; k++) Assert.That(flights[k].from - flights[k - 1].to, Is.GreaterThanOrEqualTo(2f * (StepsLaid.RunsIn + StepsShapes.Hem)));
            foreach (var f in flights) Assert.That(f.to - f.from, Is.LessThanOrEqualTo(PathFlights.LongestMost + 1f));
            foreach (var laid in Laid(flights, Slope))
                foreach (var s in laid.stretches)
                {
                    Assert.That(s.from, Is.GreaterThanOrEqualTo(StepsLaid.RunsIn + StepsShapes.Hem));
                    Assert.That(laid.length - s.to, Is.GreaterThanOrEqualTo(StepsLaid.RunsIn + StepsShapes.Hem - 0.01f));
                }
        }
    }

    [Test]
    public void AHairpinIsALanding()
    {
        var points = new List<Vector2>();
        for (int k = 0; k <= 12; k++) points.Add(new Vector2(0f, k));
        for (int k = 1; k <= 12; k++) points.Add(new Vector2(0.6f + 0.1f * k, 12f - k));
        foreach (var f in PathFlights.Of(WornPath.Along(points, 0.8f, 1f, PathGround.Lawn, 1), at => 0.4f * at.x + 0.35f * at.y, _ => true))
            Assert.That(f.from >= 12f || f.to <= 12f, $"{f.from} to {f.to}");
    }

    [TestCase(StepStuff.Squared)]
    [TestCase(StepStuff.Slabs)]
    [TestCase(StepStuff.Hewn)]
    public void WhatIsDugOutIsCoveredFromNearAndAfar(StepStuff stuff)
    {
        const float Cell = 0.5f;
        foreach (var f in PathFlights.Of(Up(5), Slope, _ => true))
        {
            var laid = new StepsLaid(f.path, Slope, stuff, 0.5f, 0.6f, PathFlights.Steep * 0.8f, PathFlights.LedIn);
            float Dug(Vector2 at)
            {
                var corner = new Vector2(Mathf.Floor(at.x / Cell), Mathf.Floor(at.y / Cell)) * Cell;
                float most = 0f;
                for (int k = 0; k < 4; k++) most = Mathf.Max(most, laid.Under(corner + new Vector2(k % 2, k / 2) * Cell));
                return most;
            }
            foreach (bool afar in new[] { false, true })
            {
                var earth = StepsShapes.Earth(laid, afar);
                var (lo, hi) = (Vector2.one * 1e9f, Vector2.one * -1e9f);
                f.path.Bounds(ref lo, ref hi, 2f);
                for (float x = lo.x; x < hi.x; x += 0.23f)
                    for (float z = lo.y; z < hi.y; z += 0.31f)
                        if (Dug(new Vector2(x, z)) > 0.02f) Assert.That(Covers(earth, x, z), $"{stuff} {(afar ? "afar" : "near")} at {x}, {z}");
            }
        }
    }

    static bool Covers(StepsShapes earth, float x, float z)
    {
        float Side(Vector3 a, Vector3 b) => (b.x - a.x) * (z - a.z) - (b.z - a.z) * (x - a.x);
        for (int k = 0; k < earth.tris.Count; k += 3)
        {
            Vector3 a = earth.verts[earth.tris[k]], b = earth.verts[earth.tris[k + 1]], c = earth.verts[earth.tris[k + 2]];
            float p = Side(a, b), q = Side(b, c), r = Side(c, a);
            if (p <= 1e-5f && q <= 1e-5f && r <= 1e-5f || p >= -1e-5f && q >= -1e-5f && r >= -1e-5f) return true;
        }
        return false;
    }
}
