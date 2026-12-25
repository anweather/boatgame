// The open sea sampled at many places at once (OpenSea.SampleMany, T129) against the same places asked one at a time as before (SeaWaves.Sample): the same bits of height and velocity over 10,000 places and times in each of three seas; and the sure sine and cosine it takes (SureTrig) against Mathf's to the bit, over a million angles and every float within three steps of each quarter turn out to SureTrig.Farthest.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class SeaSampleManyTests
{
    const int Seed = 1, Times = 100, PlacesATime = 100;

    sealed class Sea
    {
        public readonly string name;
        public readonly OpenSea open;
        public readonly double originX, originZ, from;
        public int bentAt;

        public Sea(string name, OpenSea open, double originX, double originZ, double from)
        {
            this.name = name;
            this.open = open;
            this.originX = originX;
            this.originZ = originZ;
            this.from = from;
        }

        public void At(double time) => open.waves.Advance(from + time, originX, originZ);
    }

    static SeaWeather Weather(float strength, double world) =>
        SeaWaves.WithFarSwell(new SeaWeather { windStrength = strength, windToward = new Vector2(0.6f, 0.8f) }, Seed, world, 1f);

    static Sea Plain(string name, float strength, float level)
    {
        var waves = new SeaWaves();
        waves.Build(Seed, Weather(strength, 0.0));
        return new Sea(name, new OpenSea(waves, level), 1234.5, -987.25, 40000.0);
    }

    static Sea AtTheSeam()
    {
        var pace = PaceSettings.Default;
        double world = Storms.QuietSeconds(pace) + Storms.Period(pace) * 0.5 + 123.25;
        var weather = Weather(6f, pace.Weather(world));
        var near = new List<IslandPlan>();
        IslandPlan.Near(Seed, new Vector2(World.East, 0f), World.SeamBand + 60000f, near);
        foreach (var p in near)
        {
            var view = p.centre + new Vector2(1500f, -800f);
            if (view.x < World.West + World.Half) view.x += World.Around;
            if (Mathf.Abs(view.x - World.East) > World.SeamBand * 0.9f) continue;
            var bend = new SwellBend();
            bend.Find(Seed, view, weather.swellToward);
            if (bend.count == 0) continue;
            var storms = new StormSwell();
            storms.Find(Seed, pace.Weather(world), pace, view, false);
            var waves = new SeaWaves { bend = bend, storms = storms.count > 0 ? storms : null };
            waves.Bank(Seed);
            var energy = new float[SeaWaves.BankSize];
            waves.WindSea(weather, energy);
            waves.Set(energy, weather);
            return new Sea("a great storm at the seam, the swell bent round an island", new OpenSea(waves, -0.25f), view.x, view.y, world) { bentAt = bend.count };
        }
        Assert.Fail("no island near the seam bends the swell");
        return null;
    }

    static IEnumerable<Sea> Seas()
    {
        yield return Plain("a fresh breeze", 3f, 0f);
        yield return Plain("a gale with its sets", 4.6f, 0.5f);
        yield return AtTheSeam();
    }

    static float Unit(int n) => Seeded.Unit(Seed, 900000 + n);

    static void Old(OpenSea sea, Vector3[] places, int n, float[] height, Vector3[] velocity)
    {
        for (int i = 0; i < n; i++)
        {
            var (h, v) = sea.waves.Sample(new Vector2(places[i].x, places[i].z));
            height[i] = sea.level + h;
            velocity[i] = v;
        }
    }

    static int Bits(float f) => System.BitConverter.SingleToInt32Bits(f);

    [Test]
    public void ManyPlacesAtOnceAreTheSamePlacesOneAtATimeToTheBit()
    {
        var places = new Vector3[PlacesATime];
        float[] oldHeight = new float[PlacesATime], newHeight = new float[PlacesATime];
        Vector3[] oldFlow = new Vector3[PlacesATime], newFlow = new Vector3[PlacesATime];
        foreach (var sea in Seas())
        {
            int asked = 0, seamed = 0, shared = 0;
            float most = 0f;
            for (int t = 0; t < Times; t++)
            {
                sea.At(Unit(t * 1000) * 3600.0);
                float across = t % 3 == 0 ? 20f : t % 3 == 1 ? 400f : 25000f;
                for (int i = 0; i < PlacesATime; i++)
                {
                    int n = t * 1000 + i * 3 + 1;
                    places[i] = new Vector3((Unit(n) - 0.5f) * 2f * across, Unit(n + 1) * 5f - 2f, (Unit(n + 2) - 0.5f) * 2f * across);
                    float s = sea.open.waves.SeamShare(sea.originX + places[i].x);
                    if (s > 0f && s < 1f) seamed++;
                }
                Old(sea.open, places, PlacesATime, oldHeight, oldFlow);
                sea.open.SampleMany(places, PlacesATime, newHeight, newFlow);
                for (int i = 0; i < PlacesATime; i++)
                {
                    string at = $"{sea.name}: place {i} ({places[i].x}, {places[i].z}) at time {t}";
                    Assert.AreEqual(Bits(oldHeight[i]), Bits(newHeight[i]), $"{at}: height {oldHeight[i]:R} against {newHeight[i]:R}");
                    Assert.AreEqual(Bits(oldFlow[i].x), Bits(newFlow[i].x), $"{at}: velocity x");
                    Assert.AreEqual(Bits(oldFlow[i].y), Bits(newFlow[i].y), $"{at}: velocity y");
                    Assert.AreEqual(Bits(oldFlow[i].z), Bits(newFlow[i].z), $"{at}: velocity z");
                    most = Mathf.Max(most, Mathf.Abs(oldHeight[i] - sea.open.level));
                    asked++;
                }
            }
            if (sea.bentAt > 0) for (int i = 0; i < sea.open.waves.count && sea.open.waves.waves[i].tag > 0.5f; i++) shared++;
            TestContext.Out?.WriteLine($"{sea.name}: {asked} places the same to the bit, {sea.open.waves.count} waves floated on ({shared} shared out by place), the sea up to {most:0.00} m off its level, {seamed} places in the seam's fade");
            Assert.AreEqual(Times * PlacesATime, asked);
            Assert.Greater(most, 0.3f, "a sea with waves in it");
            if (sea.bentAt > 0)
            {
                Assert.Greater(shared, 0, "waves whose share changes with the place");
                Assert.Greater(seamed, Times * PlacesATime / 2, "most places in the seam's fade");
            }
        }
    }

    [Test]
    public void TheSureSineAndCosineAreMathfsToTheBit()
    {
        int asked = 0, unsure = 0;
        void Check(float x)
        {
            float cos = Mathf.Cos(x), sin = Mathf.Sin(x);
            var (s, c) = SureTrig.SinCos(x);
            if (Bits(cos) != Bits(SureTrig.Cos(x)) || Bits(sin) != Bits(SureTrig.Sin(x)) || Bits(cos) != Bits(c) || Bits(sin) != Bits(s))
                Assert.Fail($"at {x:R}: Mathf's sine {sin:R} and cosine {cos:R}, the sure ones {SureTrig.Sin(x):R} and {SureTrig.Cos(x):R}, the pair {s:R} and {c:R}");
            if (System.Math.Abs(x) <= SureTrig.Farthest && (!SureTrig.Sure(System.Math.Cos(x), out _) || !SureTrig.Sure(System.Math.Sin(x), out _))) unsure++;
            asked++;
        }
        foreach (float x in new[] { 0f, -0f, float.Epsilon, -float.Epsilon, 1e-30f, 1e-8f, SureTrig.Farthest, -SureTrig.Farthest, 1e6f, -3e7f, float.MaxValue, float.PositiveInfinity, float.NegativeInfinity, float.NaN }) Check(x);
        for (int i = 0; i < 1000000; i++)
        {
            float u = Unit(2000000 + i) * 2f - 1f;
            Check(i % 4 == 0 ? u * 4f : i % 4 == 1 ? u * 400f : i % 4 == 2 ? u * SureTrig.Farthest : u * 1.2f * SureTrig.Farthest);
        }
        for (int k = 1; k * System.Math.PI * 0.5 < SureTrig.Farthest; k++)
        {
            int near = System.BitConverter.SingleToInt32Bits((float)(k * System.Math.PI * 0.5));
            for (int b = -3; b <= 3; b++)
            {
                float x = System.BitConverter.Int32BitsToSingle(near + b);
                Check(x);
                Check(-x);
            }
        }
        TestContext.Out?.WriteLine($"{asked} angles, sine and cosine each the same to the bit, {unsure} of them within the doubt of a float rounding edge, where SureTrig asks Mathf");
        Assert.Greater(unsure, 0, "some angles took Mathf's own answer, so that path is proved too");
    }
}
