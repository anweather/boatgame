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
    public void CrestsSharpenButAlmostNeverLoopOver()
    {
        var w = Gale();
        int sharp = 0, looped = 0, n = 0;
        for (int j = 0; j < 150; j++)
            for (int i = 0; i < 150; i++, n++)
            {
                var x0 = new Vector2(i * 1.7f - 120f, j * 1.3f - 90f);
                float jxx = 1f, jzz = 1f, jxz = 0f;
                for (int k = 0; k < w.drawn; k++)
                {
                    var wave = w.waves[k];
                    float s = Mathf.Sin(wave.k * Vector2.Dot(wave.dir, x0) - w.phase[k]) * wave.q * wave.a * wave.k;
                    jxx -= s * wave.dir.x * wave.dir.x;
                    jzz -= s * wave.dir.y * wave.dir.y;
                    jxz -= s * wave.dir.x * wave.dir.y;
                }
                float jacobian = jxx * jzz - jxz * jxz;
                if (jacobian < 0.62f) sharp++;
                if (jacobian < 0f) looped++;
            }
        Assert.Greater(sharp, n / 100, "a gale's crests aren't sharp");
        Assert.Less(looped, n / 1000, "crests loop over");
    }

    [Test]
    public void ASmallChangeOfWindIsASmallChangeOfSea()
    {
        float Change(float strength, Vector2 toward)
        {
            var a = new SeaWaves();
            var b = new SeaWaves();
            a.Build(7, new SeaWeather { windStrength = 2.5f, windToward = new Vector2(1f, 0.3f) });
            b.Build(7, new SeaWeather { windStrength = strength, windToward = toward });
            a.Advance(500.0);
            b.Advance(500.0);
            float most = 0f;
            for (int i = 0; i < 60; i++)
            {
                var p = new Vector2(i * 5.7f - 150f, i * -4.3f + 90f);
                most = Mathf.Max(most, Mathf.Abs(a.Sample(p).height - b.Sample(p).height));
            }
            return most;
        }
        Assert.Less(Change(2.502f, new Vector2(1f, 0.301f)), 0.01f, "a thousandth more wind moved the sea");
        Assert.Less(Change(2.52f, new Vector2(1f, 0.31f)), 0.08f, "a hundredth more wind moved the sea");
        Assert.Greater(Change(3.5f, new Vector2(0.3f, 1f)), 0.3f, "a different wind made the same sea");
    }

    [Test]
    public void TheSeaIsAsHighAsTheWindMakesIt()
    {
        float[] hs = { 0.08f, 0.35f, 0.9f, 1.9f, 3.6f, 7.5f, 13f };
        for (int strength = 0; strength <= 6; strength++)
        {
            var w = new SeaWaves();
            w.Build(7, new SeaWeather { windStrength = strength, windToward = new Vector2(-0.4f, 1f) });
            Assert.AreEqual(hs[strength], w.SignificantHeight, hs[strength] * 0.08f, $"strength {strength}");
        }
    }

    [Test]
    public void TheSeaIsTheSameFromAnyOrigin()
    {
        var a = Gale();
        var b = Gale();
        b.Advance(1234.5, 3000.0, -2000.0);
        for (int i = 0; i < 20; i++)
        {
            var p = new Vector2(3000f + i * 6.1f, -2000f - i * 3.3f);
            Assert.AreEqual(a.Sample(p).height, b.Sample(p - new Vector2(3000f, -2000f)).height, 0.01f);
        }
    }

    [Test]
    public void HullsAreClosedAndFaceOut([Values(0, 1, 2)] int which)
    {
        var design = which == 0 ? BoatDesign.Raft : which == 1 ? BoatDesign.Canoe : BoatDesign.Longship;
        var (v, t) = HullPlan.Shell(design);
        float volume = 0f;
        Vector3 areaSum = Vector3.zero;
        for (int i = 0; i < t.Count; i += 3)
        {
            Vector3 a = v[t[i]], b = v[t[i + 1]], c = v[t[i + 2]];
            var n = Vector3.Cross(b - a, c - a);
            volume += Vector3.Dot(a, n) / 6f;
            areaSum += n * 0.5f;
        }
        Assert.Greater(volume, 0f, "faces point inward");
        Assert.Less(areaSum.magnitude, 0.01f, "the shell isn't closed");
        Assert.Greater(volume * 1025f, design.mass * 1.5f, $"{design.name}: {volume:0.00} m^3");
    }

    [Test]
    public void StillWaterDoesNotTurnTheHull([Values(0, 1, 2)] int which)
    {
        var design = which == 0 ? BoatDesign.Raft : which == 1 ? BoatDesign.Canoe : BoatDesign.Longship;
        var (v, t) = HullPlan.Shell(design);
        Vector3 force = Vector3.zero, torque = Vector3.zero;
        for (int i = 0; i < t.Count; i += 3)
        {
            Vector3 a = v[t[i]], b = v[t[i + 1]], c = v[t[i + 2]];
            var at = (a + b + c) / 3f;
            var f = -1025f * 9.81f * (2f - at.y) * Vector3.Cross(b - a, c - a) * 0.5f;
            force += f;
            torque += Vector3.Cross(at, f);
        }
        float scale = force.y * design.length * 0.001f;
        Assert.Less(Mathf.Abs(torque.y), scale, $"{design.name}: yaw {torque.y:0} N m from still water");
    }

    [Test]
    public void EachSideFacesOutward([Values(0, 1, 2)] int which)
    {
        var design = which == 0 ? BoatDesign.Raft : which == 1 ? BoatDesign.Canoe : BoatDesign.Longship;
        var (v, t) = HullPlan.Shell(design);
        for (int i = 0; i < t.Count; i += 3)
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
