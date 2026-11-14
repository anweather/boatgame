using NUnit.Framework;
using UnityEngine;

// The sea's one function (D3) and the hull's shape: the CPU's height under a point is the height the
// shader draws there; the same seed and time give the same sea; each hull is closed and faces out.
public class SeaAndHullTests
{
    static SeaWaves Gale(int seed = 7)
    {
        var w = new SeaWaves();
        w.Build(seed, new SeaWeather { windStrength = 4f, windToward = new Vector2(1f, 0.3f), swellHeight = 1.2f, swellLength = 120f, swellToward = new Vector2(0.2f, 1f) });
        w.Advance(1234.5);
        return w;
    }

    [Test]
    public void SampleFindsTheHeightTheShaderDraws()
    {
        var w = Gale();
        for (int i = 0; i < 50; i++)
        {
            // The shader moves the grid point x0 to x0 + D(x0); the CPU, asked about that point, must find D's height.
            var x0 = new Vector2(i * 7.3f - 180f, i * -3.1f + 40f);
            var d = w.Displacement(x0);
            var at = x0 + new Vector2(d.x, d.z);
            var (h, _) = w.Sample(at, iterations: 6);
            Assert.AreEqual(d.y, h, 0.05f, $"at {at}");
        }
    }

    [Test]
    public void SameSeedAndTimeSameSea()
    {
        var a = Gale(3);
        var b = Gale(3);
        var c = Gale(4);
        var p = new Vector2(12f, -40f);
        Assert.AreEqual(a.Sample(p).height, b.Sample(p).height, 1e-6f);
        Assert.AreNotEqual(a.Sample(p).height, c.Sample(p).height);
    }

    [Test]
    public void TheWavesNeverFold()
    {
        var w = Gale();
        float sum = 0f;
        for (int i = 0; i < w.count; i++) sum += w.waves[i].q * w.waves[i].a * w.waves[i].k;
        Assert.Less(sum, 1f);
    }

    [Test]
    public void HullsAreClosedAndFaceOut([Values(0, 1, 2)] int which)
    {
        var design = which == 0 ? BoatDesign.Raft : which == 1 ? BoatDesign.Canoe : BoatDesign.Longship;
        var mesh = HullShape.Build(design);
        var v = mesh.vertices;
        var t = mesh.triangles;
        // The divergence theorem: with outward faces (Hull's normal, cross(b - a, c - a)) the volume is positive,
        // and a closed shell's faces add to nothing.
        float volume = 0f;
        Vector3 areaSum = Vector3.zero;
        for (int i = 0; i < t.Length; i += 3)
        {
            Vector3 a = v[t[i]], b = v[t[i + 1]], c = v[t[i + 2]];
            var n = Vector3.Cross(b - a, c - a);
            volume += Vector3.Dot(a, n) / 6f;
            areaSum += n * 0.5f;
        }
        Assert.Greater(volume, 0f, "faces point inward");
        Assert.Less(areaSum.magnitude, 0.01f, "the shell isn't closed");
        // It floats: its whole volume could hold up more than it weighs.
        Assert.Greater(volume * 1025f, design.mass * 1.5f, $"{design.name}: {volume:0.00} m^3");
    }

    // Still water can't turn a boat: buoyancy is straight up, so a hull's faces, each pushed at its middle as Hull
    // does, must add up to no yaw. Big faces break this (the long keel once spun the longship in a flat calm).
    [Test]
    public void StillWaterDoesNotTurnTheHull([Values(0, 1, 2)] int which)
    {
        var design = which == 0 ? BoatDesign.Raft : which == 1 ? BoatDesign.Canoe : BoatDesign.Longship;
        var mesh = HullShape.Build(design);
        var v = mesh.vertices;
        var t = mesh.triangles;
        Vector3 force = Vector3.zero, torque = Vector3.zero;
        for (int i = 0; i < t.Length; i += 3)
        {
            Vector3 a = v[t[i]], b = v[t[i + 1]], c = v[t[i + 2]];
            var at = (a + b + c) / 3f;
            var f = -1025f * 9.81f * (2f - at.y) * Vector3.Cross(b - a, c - a) * 0.5f;
            force += f;
            torque += Vector3.Cross(at, f);
        }
        // Against a turn the size of the buoyancy acting 0.1% of the hull's length off the centreline (the old
        // keel's was four times that).
        float scale = force.y * design.length * 0.001f;
        Assert.Less(Mathf.Abs(torque.y), scale, $"{design.name}: yaw {torque.y:0} N m from still water");
    }

    // Faces turned in on both sides at once cancel in the test above; face by face they can't hide. Every face
    // that looks to one side must be on that side of the centreline.
    [Test]
    public void EachSideFacesOutward([Values(0, 1, 2)] int which)
    {
        var design = which == 0 ? BoatDesign.Raft : which == 1 ? BoatDesign.Canoe : BoatDesign.Longship;
        var mesh = HullShape.Build(design);
        var v = mesh.vertices;
        var t = mesh.triangles;
        for (int i = 0; i < t.Length; i += 3)
        {
            Vector3 a = v[t[i]], b = v[t[i + 1]], c = v[t[i + 2]];
            var n = Vector3.Cross(b - a, c - a);
            if (n.sqrMagnitude < 1e-10f) continue;
            n.Normalize();
            float x = (a.x + b.x + c.x) / 3f;
            if (Mathf.Abs(n.x) > 0.3f && Mathf.Abs(x) > 1e-3f)
                Assert.AreEqual(Mathf.Sign(x), Mathf.Sign(n.x), $"{design.name}: a face at x={x:0.000} faces {n}");
        }
    }
}
