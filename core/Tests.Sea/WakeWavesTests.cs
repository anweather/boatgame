// The wake's waves (#1605, WakeWaves) held to deep water's own: a wave runs at the square root of g over its wavenumber however the time is cut, a boat's arms stand at Kelvin's width and her waves across the track are as long as they should be, the wake runs on after she stops, nothing comes back over the edge, ten minutes stay bounded and come out the same twice, and a field moved by whole texels is the same field.
using System;
using NUnit.Framework;

public class WakeWavesTests
{
    const float Tick = 1f / 30f;

    static void Push(WakeWaves w, double x, double z, double much)
    {
        for (int j = 0; j < w.side; j++)
        {
            double dz = (j - w.side / 2) * w.texel - z;
            if (Math.Abs(dz) > 3) continue;
            for (int i = 0; i < w.side; i++)
            {
                double dx = (i - w.side / 2) * w.texel - x;
                if (Math.Abs(dx) < 9) w.height[j * w.side + i] += (float)(much * Math.Exp(-0.5 * (dx * dx / 2.25 + dz * dz / 0.16)));
            }
        }
    }

    static float Most(WakeWaves w)
    {
        float most = 0f;
        foreach (float h in w.height) most = Math.Max(most, Math.Abs(h));
        return most;
    }

    static double Envelope(WakeWaves w, double x, double z)
    {
        int i = (int)Math.Round(x / w.texel) + w.side / 2, j = (int)Math.Round(z / w.texel) + w.side / 2;
        double h = w.height[j * w.side + i], s = w.swing[j * w.side + i];
        return Math.Sqrt(h * h + s * s);
    }

    static WakeWaves Followed(double speed, double seconds)
    {
        var w = new WakeWaves(256);
        double ahead = 0;
        for (int s = 0; s < (int)Math.Round(seconds / Tick); s++)
        {
            ahead += speed * Tick;
            int texels = (int)Math.Round(ahead / w.texel);
            w.Moved(texels, 0);
            ahead -= texels * w.texel;
            Push(w, ahead, 0, Tick);
            w.Step(Tick);
        }
        return w;
    }

    static double Arms(WakeWaves w, double boat)
    {
        var angles = new System.Collections.Generic.List<double>();
        for (double behind = 8; behind <= 40; behind++)
        {
            double most = 0, edge = 0;
            for (double z = 0; z < 45; z += w.texel) most = Math.Max(most, Envelope(w, boat - behind, z));
            for (double z = 0; z < 45; z += w.texel)
                if (Envelope(w, boat - behind, z) > 0.25 * most) edge = z;
            angles.Add(Math.Atan2(edge, behind) * 180 / Math.PI);
        }
        angles.Sort();
        return angles[angles.Count / 2];
    }

    static double LengthAcross(WakeWaves w, double boat)
    {
        double re = 0, im = 0;
        int first = w.side / 2 + (int)((boat - 40) / w.texel), beside = (int)(40 / w.texel);
        (double h, double s) Whole(int i)
        {
            double h = 0, s = 0;
            for (int j = w.side / 2 - beside; j <= w.side / 2 + beside; j++)
            {
                h += w.height[j * w.side + i];
                s += w.swing[j * w.side + i];
            }
            return (h, s);
        }
        for (int n = 0; n < 32 / w.texel; n++)
        {
            var (a, b) = Whole(first + n);
            var (c, d) = Whole(first + n + 1);
            re += a * c + b * d;
            im += a * d - b * c;
        }
        return 2 * Math.PI * w.texel / Math.Abs(Math.Atan2(im, re));
    }

    [Test]
    public void AWaveRunsAtItsOwnSpeedHoweverTheTimeIsCut()
    {
        foreach (int waves in new[] { 4, 12, 40 })
        {
            const float Seconds = 2f;
            WakeWaves once = new(128, 128f, 20f, 0f), cut = new(128, 128f, 20f, 0f);
            double k = 2 * Math.PI * waves / 128, turned = Math.Sqrt(9.81 * k) * Seconds, left = Math.Exp(-Seconds / 20);
            for (int j = 0; j < 128; j++)
                for (int i = 0; i < 128; i++)
                {
                    once.height[j * 128 + i] = cut.height[j * 128 + i] = (float)Math.Cos(k * i);
                    once.swing[j * 128 + i] = cut.swing[j * 128 + i] = (float)Math.Sin(k * i);
                }
            once.Step(Seconds);
            for (int s = 0; s < 120; s++) cut.Step(Seconds / 120);
            for (int i = 0; i < 128; i++)
            {
                double should = left * Math.Cos(k * i - turned);
                Assert.AreEqual(should, once.height[i], 1e-3, $"{waves} waves, one step, at {i}");
                Assert.AreEqual(should, cut.height[i], 1e-3, $"{waves} waves, 120 steps, at {i}");
            }
        }
    }

    [TestCase(4.0, 23.0, 28.0)]
    [TestCase(7.0, 20.0, 25.0)]
    public void TheArmsStandAtKelvinsWidthWithWavesAcrossTheTrack(double speed, double least, double most)
    {
        var w = Followed(speed, 25);
        double arms = Arms(w, 0), length = LengthAcross(w, 0), should = 2 * Math.PI * speed * speed / WakeWaves.Gravity;
        TestContext.Out?.WriteLine($"{speed} m/s: arms {arms:0.0} degrees, across {length:0.0} m, water's own {should:0.0} m");
        Assert.That(arms, Is.InRange(least, most));
        Assert.That(length, Is.InRange(should * 0.85, should * 1.15));
    }

    [Test]
    public void TheWakeRunsOnAfterTheBoatStops()
    {
        var w = Followed(4, 15);
        double was = Ahead(w), whole = Most(w);
        for (int s = 0; s < 180; s++)
        {
            Push(w, 0, 0, Tick);
            w.Step(Tick);
        }
        TestContext.Out?.WriteLine($"past her bow {was:0.00000} as she stopped, {Ahead(w):0.00000} 6 s after; the highest wave was {whole:0.00000}");
        Assert.Greater(Ahead(w), 5 * was);
        Assert.Greater(Ahead(w), 0.1 * whole);
    }

    static double Ahead(WakeWaves w)
    {
        double most = 0;
        for (double x = 6; x < 20; x += w.texel) most = Math.Max(most, Envelope(w, x, 0));
        return most;
    }

    [Test]
    public void NothingComesBackOverTheEdge()
    {
        WakeWaves faded = new(128), round = new(128, 128f, WakeWaves.Life, 0f);
        foreach (var w in new[] { faded, round })
        {
            for (int j = 0; j < 128; j++)
                for (int i = 0; i < 128; i++)
                    w.height[j * 128 + i] = (float)Math.Exp(-((i - 36) * (i - 36) + (j - 64) * (j - 64)) / 18.0);
            for (int s = 0; s < 14 * 30; s++) w.Step(Tick);
        }
        double Far(WakeWaves w)
        {
            double most = 0;
            for (int j = 40; j < 88; j++)
                for (int i = 100; i < 128; i++) most = Math.Max(most, Math.Abs(w.height[j * 128 + i]));
            return most;
        }
        TestContext.Out?.WriteLine($"over the far side: {Far(faded):0.000000} with the fade, {Far(round):0.000000} without");
        Assert.Less(Far(faded), 0.35 * Far(round));
    }

    [Test]
    public void TenMinutesStayBoundedAndComeOutTheSameTwice()
    {
        const float Cut = 0.1f;
        var runs = new[] { new WakeWaves(128), new WakeWaves(128) };
        var late = new float[2];
        float early = 0f;
        for (int r = 0; r < 2; r++)
        {
            double x = 0, z = 0;
            for (int s = 0; s < 6000; s++)
            {
                double t = s * Cut, speed = 7 * Math.Clamp(0.5 + Math.Sin(t * 0.11), 0, 1), way = 1.6 * Math.Sin(t * 0.07);
                x += speed * Math.Cos(way) * Cut;
                z += speed * Math.Sin(way) * Cut;
                int mx = (int)Math.Round(x), mz = (int)Math.Round(z);
                runs[r].Moved(mx, mz);
                x -= mx;
                z -= mz;
                Push(runs[r], x, z, Cut);
                runs[r].Step(Cut);
                if (s < 1200) early = Math.Max(early, Most(runs[r]));
                if (s >= 4800) late[r] = Math.Max(late[r], Most(runs[r]));
            }
        }
        TestContext.Out?.WriteLine($"the highest wave in the first two minutes {early:0.0000}, in the last two {late[0]:0.0000}");
        Assert.Less(late[0], 1.2f * early);
        Assert.Greater(late[0], 0f);
        CollectionAssert.AreEqual(runs[0].height, runs[1].height);
        CollectionAssert.AreEqual(runs[0].swing, runs[1].swing);
    }

    [Test]
    public void MovedByWholeTexelsIsTheSameFieldAndNewSeaComesInStill()
    {
        var w = new WakeWaves(64);
        for (int i = 0; i < w.height.Length; i++) w.height[i] = w.swing[i] = i + 1;
        w.Moved(3, -2);
        for (int j = 0; j < 64; j++)
            for (int i = 0; i < 64; i++)
            {
                bool had = i + 3 < 64 && j - 2 >= 0;
                float should = had ? (j - 2) * 64 + i + 3 + 1 : 0f;
                Assert.AreEqual(should, w.height[j * 64 + i]);
                Assert.AreEqual(should, w.swing[j * 64 + i]);
            }
        w.Moved(200, 0);
        Assert.AreEqual(0f, Most(w));
    }

    [Test]
    public void TheFadeIsNothingInsideTheBandAndGrowsToTheEdge()
    {
        Assert.AreEqual(1f, WakeWaves.Kept(WakeWaves.FadeWide, Tick));
        Assert.AreEqual(1f, WakeWaves.Kept(40f, Tick));
        float last = 1f;
        for (float from = WakeWaves.FadeWide - 1f; from >= 0f; from -= 1f)
        {
            float kept = WakeWaves.Kept(from, Tick);
            Assert.Less(kept, last);
            last = kept;
        }
        Assert.AreEqual(WakeWaves.Kept(4f, 3 * Tick), Math.Pow(WakeWaves.Kept(4f, Tick), 3), 1e-5);
    }
}
