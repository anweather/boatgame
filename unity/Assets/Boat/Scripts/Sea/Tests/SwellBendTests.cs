using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// Islands bend the swell (B114): a lee downswell as long as the island is wide, the bent swell crossing the open
// swell to either side, the open sea untouched beyond, and no swell at all when the dial is at nought.
public class SwellBendTests
{
    const int Seed = 1;
    static readonly string[] WayNames = { "downswell", "upswell", "left", "right" };

    static Vector2 Toward => SeaWaves.FarSwell(Seed, 0.0).toward;

    static Vector2 Way(int i)
    {
        var t = Toward;
        var across = new Vector2(-t.y, t.x);
        return i == 0 ? t : i == 1 ? -t : i == 2 ? across : -across;
    }

    static SwellBend.Island HomeOnly => SwellBend.Of(IslandsSeen.Home(Seed), Toward);

    [Test]
    public void LinesOutFromTheHomeIsland()
    {
        var home = IslandsSeen.Home(Seed);
        float open = SeaWaves.FarSwell(Seed, 0.0).height;
        var bend = new SwellBend();
        var own = HomeOnly;
        TestContext.Out?.WriteLine($"seed {Seed}: the swell runs toward ({Toward.x:0.00}, {Toward.y:0.00}), {open:0.00} m in the open; the home island {own.width:0} m wide each side of its middle across the swell, its lee {own.lee:0} m, felt to {own.reach:0} m");
        TestContext.Out?.WriteLine("from the middle (m) | " + string.Join(" | ", WayNames) + "   (each: the swell's height m / the crossing swell's m; all islands near)");
        var swell = new float[4, 17];
        var crossing = new float[4, 17];
        for (int n = 0; n <= 16; n++)
        {
            float r = n == 0 ? 250f : n * 500f;
            var row = new System.Text.StringBuilder($"{r,6:0} |");
            for (int w = 0; w < 4; w++)
            {
                var at = home.centre + Way(w) * r;
                bend.Find(Seed, at, Toward);
                var (s, c) = bend.Swell(open, at);
                swell[w, n] = s;
                crossing[w, n] = c;
                row.Append($" {s,5:0.00} / {c,4:0.00} |");
            }
            TestContext.Out?.WriteLine(row.ToString());
        }
        Assert.Less(swell[0, 2], 0.4f * open, "a kilometre downswell the swell is much lower");
        Assert.Less(swell[0, 4], 0.75f * open, "and still low at two");
        Assert.Greater(crossing[2, 1], 0.25f * open, "the bent swell beside the island");
        Assert.Greater(crossing[3, 1], 0.25f * open, "on both sides");
        for (int w = 0; w < 4; w++)
        {
            var at = home.centre + Way(w) * 8000f;
            Assert.AreEqual(1f, SwellBend.Lee(own, Toward, at), $"{WayNames[w]} at 8 km: the home island's lee gone");
            Assert.AreEqual(0f, SwellBend.Bent(own, Toward, at, 1f) + SwellBend.Bent(own, Toward, at, -1f), $"{WayNames[w]} at 8 km: its bent swell gone");
        }
        for (int n = 2; n <= 16; n++) Assert.AreEqual(1f, SwellBend.Lee(own, Toward, home.centre + Way(1) * n * 500f), 1e-6f, "no lee upswell");
    }

    [Test]
    public void TheLeeIsAsLongAsTheIslandIsWide()
    {
        var t = Vector2.right;
        TestContext.Out?.WriteLine("half-width across the swell (m) | the lee's length (m) | lowest | down to 90% of the open swell at (m) | half by (m)");
        float last = 0f;
        foreach (float w in new[] { 25f, 50f, 100f, 190f, 270f, 400f })
        {
            var island = new SwellBend.Island { centre = Vector2.zero, width = w, lee = SwellBend.LeeLength(w), reach = SwellBend.LeeLength(w) * SwellBend.ReachPerLee, seed = 7 };
            float lowest = 1f, back = 0f, half = 0f;
            for (float x = 0f; x <= 8000f; x += 10f)
            {
                float lee = SwellBend.Lee(island, t, new Vector2(x, 0f));
                lowest = Mathf.Min(lowest, lee);
                if (lee < 0.5f) half = x;
                if (lee < 0.9f) back = x;
            }
            TestContext.Out?.WriteLine($"{w,6:0} | {island.lee,6:0} | {lowest:0.00} | {back,6:0} | {half,6:0}");
            Assert.Less(lowest, 1f - SwellBend.LeeDepth + 0.05f, "much lower just behind");
            Assert.Greater(back, last, "a wider island, a longer lee");
            Assert.AreEqual(1f, SwellBend.Lee(island, t, new Vector2(island.lee + 1f, 0f)), "back to the open swell past its lee");
            last = back;
        }
    }

    [Test]
    public void TheOpenSeaIsUnchangedBeyond()
    {
        var toward = Toward;
        var bend = new SwellBend();
        var found = new List<IslandSeen>();
        int open = 0, near = 0, most = 0, dropped = 0;
        for (float z = -30000f; z <= 30000f; z += 750f)
            for (float x = -30000f; x <= 30000f; x += 750f)
            {
                var at = new Vector2(x, z);
                IslandsSeen.Near(Seed, at, SwellBend.LongestLee * SwellBend.ReachPerLee, found);
                bend.Find(Seed, at, toward);
                int reaching = 0;
                foreach (var p in found)
                {
                    var island = SwellBend.Of(p, toward);
                    if (SwellBend.Lee(island, toward, at) == 1f && SwellBend.Bent(island, toward, at, 1f) + SwellBend.Bent(island, toward, at, -1f) == 0f) continue;
                    reaching++;
                    bool handed = false;
                    for (int i = 0; i < bend.count; i++) handed |= bend.islands[i].centre == island.centre;
                    if (!handed) dropped++;
                }
                most = Mathf.Max(most, reaching);
                if (reaching == 0)
                {
                    open++;
                    Assert.AreEqual(1f, bend.Lee(at), $"the open swell at {at}");
                    Assert.AreEqual(0f, bend.Crossing(at), $"no crossing at {at}");
                }
                else near++;
            }
        TestContext.Out?.WriteLine($"seed {Seed}, 60 km square every 750 m: {open} places in the open sea (the swell as it was, to the bit), {near} felt an island; at most {most} islands felt at once, {dropped} felt but not among the {SwellBend.MostIslands} handed to the sea");
        Assert.Greater(open, near / 2, "much of the sea is open");
        Assert.AreEqual(0, dropped, "every island felt is among those handed to the sea");
    }

    [Test]
    public void TheDialAtNoughtGivesNoSwellNearAnIsland()
    {
        var home = IslandsSeen.Home(Seed);
        var bend = new SwellBend();
        for (double t = 0.0; t < 86400.0; t += 3600.0)
        {
            var far = SeaWaves.FarSwell(Seed, t, 0f);
            Assert.AreEqual(0f, far.height);
            for (int w = 0; w < 4; w++)
                for (float r = 250f; r <= 8000f; r += 250f)
                {
                    var at = home.centre + Way(w) * r;
                    bend.Find(Seed, at, far.toward);
                    var (s, c) = bend.Swell(far.height, at);
                    Assert.AreEqual(0f, s, "no swell");
                    Assert.AreEqual(0f, c, "no crossing swell");
                }
        }
        var half = SeaWaves.FarSwell(Seed, 0.0, 0.5f).height;
        bend.Find(Seed, home.centre + Toward * 1000f, Toward);
        var (lee, _) = bend.Swell(half, home.centre + Toward * 1000f);
        TestContext.Out?.WriteLine($"dial 0: no swell and no crossing anywhere round the home island; dial 0.5: the open swell {half:0.00} m, 1 km in its lee {lee:0.00} m");
    }

    [Test]
    public void TheSeaInTheLeeIsQuietAndBesideItLumpy()
    {
        var home = IslandsSeen.Home(Seed);
        var (toward, height, length) = SeaWaves.FarSwell(Seed, 0.0);
        var sea = new SeaWaves();
        sea.Build(Seed, new SeaWeather { windStrength = 0f, windToward = Vector2.right, swellHeight = height, swellLength = length, swellToward = toward });
        var bend = new SwellBend();
        var along = new Vector2(-toward.y, toward.x);
        float k = 2f * Mathf.PI / length, omega = Mathf.Sqrt(9.81f * k);
        TestContext.Out?.WriteLine("the swell's own surface over 10 minutes (its waves at the lee's share, and the bent waves), against the same place without the island: at the middle, its significant height (m) and that share; at 41 places along 400 m of crest, the share's mean and spread (the crossing pattern; 0 in the open)");
        float openShare = 0f, leeShare = 0f, openSpread = 0f, sideSpread = 0f, farSpread = 0f;
        var openAt = home.centre;
        for (float r = 2000f; r < 30000f; r += 500f)
        {
            openAt = home.centre - toward * r;
            bend.Find(Seed, openAt, toward);
            if (bend.Lee(openAt) == 1f && bend.Crossing(openAt) == 0f && bend.Crossing(openAt + along * 200f) == 0f && bend.Crossing(openAt - along * 200f) == 0f) break;
        }
        TestContext.Out?.WriteLine($"the open: {(openAt - home.centre).magnitude:0} m upswell of the home island");
        foreach (var (name, middle) in new[] { ("the open", openAt), ("the lee, 1 km", home.centre + toward * 1000f), ("beside, 500 m", home.centre + Way(2) * 500f), ("beside, 1.5 km", home.centre + Way(2) * 1500f) })
        {
            bend.Find(Seed, middle, toward);
            var shares = new List<float>();
            float middleHs = 0f, middleShare = 0f;
            for (int p = -20; p <= 20; p++)
            {
                var at = middle + along * (p * 10f);
                float lee = bend.Lee(at), with = 0f, bare = 0f;
                for (double t = 0.0; t < 600.0; t += 0.5)
                {
                    float h = 0f, open = 0f;
                    for (int i = 0; i < 3; i++)
                    {
                        var w = sea.waves[i];
                        float one = w.a * Mathf.Sin(w.k * Vector2.Dot(w.dir, at - home.centre) - (float)(w.omega * t + w.phase0));
                        open += one;
                        h += one * lee;
                    }
                    for (int i = 0; i < bend.count; i++)
                        for (int s = -1; s <= 1; s += 2)
                        {
                            float a = 0.5f * height * bend.Bent(i, s, at);
                            if (a <= 0f) continue;
                            var d = SwellBend.BentToward(bend.toward, s);
                            h += a * Mathf.Sin(k * Vector2.Dot(d, at - home.centre) - (float)(omega * t + SwellBend.BentPhase(bend.islands[i], s)));
                        }
                    with += h * h;
                    bare += open * open;
                }
                float share = Mathf.Sqrt(with / bare);
                shares.Add(share);
                if (p == 0) { middleHs = 4f * Mathf.Sqrt(with / 1200f); middleShare = share; }
            }
            float mean = 0f, spread = 0f;
            foreach (var c in shares) mean += c / shares.Count;
            foreach (var c in shares) spread += (c - mean) * (c - mean) / shares.Count;
            spread = Mathf.Sqrt(spread);
            TestContext.Out?.WriteLine($"{name,-15} | {middleHs:0.00} m, {middleShare:0.00} of the open | along the crest {mean:0.00}, spread {spread:0.000}");
            if (name == "the open") { openShare = middleShare; openSpread = spread; }
            else if (name.StartsWith("the lee")) leeShare = middleShare;
            else if (name == "beside, 500 m") sideSpread = spread;
            else farSpread = spread;
        }
        Assert.AreEqual(1f, openShare, 1e-6f, "the open swell as it was");
        Assert.AreEqual(0f, openSpread, 1e-6f, "and even along its crest");
        Assert.Less(leeShare, 0.5f, "the lee is quiet");
        Assert.Greater(sideSpread, 0.1f, "beside the island the crossing makes it lumpy");
        Assert.Less(farSpread, sideSpread, "less so further off");
    }

    [Test]
    public void TheSameSeedTheSameBend()
    {
        var a = new SwellBend();
        var b = new SwellBend();
        var at = IslandsSeen.Home(Seed).centre + Way(2) * 700f;
        a.Find(Seed, at, Toward);
        b.Find(Seed, at, Toward);
        Assert.AreEqual(a.count, b.count);
        Assert.AreEqual(a.Lee(at), b.Lee(at));
        Assert.AreEqual(a.Crossing(at), b.Crossing(at));
        var pa = new float[SwellBend.MostIslands * SwellBend.NumbersPerIsland * 4];
        var pb = new float[pa.Length];
        a.Pack(pa);
        b.Pack(pb);
        CollectionAssert.AreEqual(pa, pb);
        Assert.AreEqual(1f, pa[5], "the home island handed to the shader");
        Assert.AreEqual(1f, a.Share(SwellBend.OrdinaryWave, at), "the wind's waves untouched");
        Assert.AreEqual(a.Lee(at), a.Share(SwellBend.FarSwellWave, at), "the far swell's waves by the lee");
        for (int i = 0; i < a.count; i++)
        {
            Assert.AreEqual(a.Bent(i, 1f, at), a.Share(SwellBend.BentWave(i, 1f), at), $"island {i}'s left bent wave");
            Assert.AreEqual(a.Bent(i, -1f, at), a.Share(SwellBend.BentWave(i, -1f), at), $"island {i}'s right bent wave");
        }
        Assert.AreEqual(0f, a.Share(SwellBend.BentWave(SwellBend.MostIslands - 1, 1f), at + Way(0) * 30000f), "no bent wave far off");
    }

    [Test]
    public void ManyAsksAFrameAreCheap()
    {
        var bend = new SwellBend();
        var home = IslandsSeen.Home(Seed);
        var at = home.centre + Way(2) * 700f;
        bend.Find(Seed, at, Toward);
        float sum = 0f;
        var watch = System.Diagnostics.Stopwatch.StartNew();
        for (int i = 0; i < 100000; i++)
        {
            var p = at + new Vector2(i % 317, i % 211);
            sum += bend.Lee(p) + bend.Bent(0, 1f, p) + bend.Bent(0, -1f, p);
        }
        watch.Stop();
        var find = System.Diagnostics.Stopwatch.StartNew();
        bend.Find(Seed, at + Way(0) * 50f, Toward);
        find.Stop();
        TestContext.Out?.WriteLine($"{bend.count} islands handed over; 100000 places asked their lee and both bent swells in {watch.Elapsed.TotalMilliseconds:0.0} ms ({watch.Elapsed.TotalMilliseconds * 10.0:0} ns a place); finding the islands {find.Elapsed.TotalMilliseconds:0.00} ms (once when the view or the swell moves) ({sum:0})");
        Assert.Greater(sum, 0f);
    }
}
