// The air on the way up (WayUpAir) and one's shadow on the cloud (CloudGhost): it rains at the harbour and not over the cloud; one sees less far the higher one climbs and a few steps inside; one comes out in one moment, the sun, the clear air and the wind together, the grey lighter half a minute before and one's shadow on the cloud ten seconds before; nowhere a leap; far out at sea it is the world's own weather; and the game's fog gives back the distance that was asked for.
using NUnit.Framework;
using UnityEngine;

public class WayUpAirTests
{
    const float Base = 1500f, Out = 2060f;
    static readonly float Pace = BasketRide.Brisk * Mathf.Sin(PeakPitch.All[2].Lean * Mathf.Deg2Rad);

    static float Before(float seconds) => Out - seconds * Pace;

    [Test]
    public void ItRainsAtTheFootDripsUnderTheCloudAndIsDryAbove()
    {
        Assert.AreEqual(WayUpAir.Rains, WayUpAir.Rain(2f, Base, 0f), 0.01f);
        Assert.That(WayUpAir.Rain(PeakSeats.HighHigh, Base, 0f), Is.InRange(0f, 0.25f));
        Assert.AreEqual(0f, WayUpAir.Rain(Base + 20f, Base, 0f));
        Assert.AreEqual(0f, WayUpAir.Rain(2f, Base, 6000f));
    }

    [Test]
    public void OneSeesLessTheHigherAndThenAllOfIt()
    {
        float was = float.MaxValue;
        for (float h = 0f; h < Base + 60f; h += 10f)
        {
            float now = WayUpAir.Sees(h, Base, 0f);
            Assert.LessOrEqual(now, was + 0.01f, $"{h}");
            was = now;
        }
        Assert.Less(WayUpAir.Sees(1750f, Base, 0f), 15f);
        float town = PeakHanging.BasketAt.y - PeakMountain.Sea;
        Assert.Greater(WayUpAir.Sees(town, Base, 0f), WayUpAir.Clear - 10f, "the town is in the clear");
        Assert.AreEqual((1f, 1f, 0f), (WayUpAir.Light(town, Base), WayUpAir.Wind(town, Base), WayUpAir.Ghost(town, Base)), "in the sun and the wind");
        Assert.Greater(WayUpAir.Sees(2f, Base, 8000f), WayUpAir.Clear - 10f);
    }

    [Test]
    public void TheSunTheClearAirAndTheWindComeTogether()
    {
        float Crossed(System.Func<float, float> of, float at)
        {
            for (float h = Before(20f); h < Out + 60f; h += 0.5f)
                if (of(h) > at) return h;
            return float.MaxValue;
        }
        float light = Crossed(h => WayUpAir.Light(h, Base), 0.6f), wind = Crossed(h => WayUpAir.Wind(h, Base), 0.65f), air = Crossed(h => WayUpAir.Sees(h, Base, 0f), 1000f);
        Assert.Less(Mathf.Max(light, Mathf.Max(wind, air)) - Mathf.Min(light, Mathf.Min(wind, air)), Pace * 1f, $"{light} {wind} {air}: within a second");
        Assert.Less(WayUpAir.Light(Before(5f), Base), 0.3f);
        Assert.Greater(WayUpAir.Light(Out + Pace * 2.5f, Base), 0.99f);
    }

    [Test]
    public void TheGreyGrowsLighterAndOnesShadowStandsThere()
    {
        Assert.AreEqual(0f, WayUpAir.Light(Before(32f), Base), 0.01f);
        Assert.Greater(WayUpAir.Light(Before(15f), Base), 0.08f);
        Assert.AreEqual(0f, WayUpAir.Ghost(Before(13f), Base), 0.01f);
        Assert.Greater(WayUpAir.Ghost(Before(7f), Base), 0.95f);
        Assert.AreEqual(0f, WayUpAir.Ghost(Out + 3f, Base), 0.01f);
    }

    [Test]
    public void NowhereALeapAtTheBasketsPace()
    {
        for (float h = 0f; h < 2300f; h += Pace * 0.1f)
        {
            float next = h + Pace * 0.1f;
            Assert.Less(Mathf.Abs(Mathf.Log(WayUpAir.Sees(next, Base, 0f) / WayUpAir.Sees(h, Base, 0f))), 0.4f, $"{h}");
            foreach (var of in new System.Func<float, float>[] { v => WayUpAir.Light(v, Base), v => WayUpAir.Wind(v, Base), v => WayUpAir.Ghost(v, Base) }) Assert.Less(Mathf.Abs(of(next) - of(h)), 0.06f, $"{h}");
        }
    }

    [Test]
    public void TheGamesFogGivesTheDistanceBack()
    {
        foreach (float sees in new[] { 14f, 45f, 300f, 2600f, 30000f })
        {
            var (fog, deep) = WayUpAir.AsFog(sees);
            Assert.AreEqual(sees, Fog.SeeFar(new Fog.Amounts { fog = fog, deep = deep }, global::Pace.Settings), sees * 0.02f);
        }
    }

    [Test]
    public void TheShadowIsInItsRingAndEndsBeforeItsEdge()
    {
        Assert.Greater(CloudGhost.At(0f, 0f).a, 0.35f, "the head");
        Assert.Greater(CloudGhost.At(0f, -0.45f).a, 0.35f, "the basket");
        Assert.Less(CloudGhost.At(0.5f, 0.1f).a, 0.01f);
        Assert.Greater(CloudGhost.At(0.56f, 0f).r, CloudGhost.At(0.56f, 0f).b, "red without");
        Assert.Greater(CloudGhost.At(0.44f, 0f).b, CloudGhost.At(0.44f, 0f).r, "blue within");
        for (float t = -1f; t <= 1f; t += 0.1f)
            foreach (var c in new[] { CloudGhost.At(t, 1f), CloudGhost.At(t, -1f), CloudGhost.At(1f, t), CloudGhost.At(-1f, t) }) Assert.Less(c.maxColorComponent + c.a, 0.002f);
        var toward = CloudGhost.Toward(new Vector3(0.2f, 0.8f, -0.55f));
        Assert.AreEqual(1f, toward.magnitude, 1e-4f);
        Assert.Greater(toward.z, 0f, "away from the sun");
        Assert.AreEqual(CloudGhost.LowestLook, Mathf.Asin(toward.y) * Mathf.Rad2Deg, 0.01f, "where somebody who stands in a basket sees it");
    }

    [Test]
    public void TheLampsBurnByTheGreyAndAreOutInTheSun()
    {
        Assert.AreEqual(1f, WayUpAir.Lamps(2f, Base), 0.01f, "in the rain at the harbour");
        Assert.AreEqual(TownHours.At(19f).lamps, WayUpAir.Lamps(1390f, Base), 0.01f, "as at night in the thick of it");
        Assert.AreEqual(0f, WayUpAir.Lamps(Out + 30f, Base), 0.01f);
        float harbour = WayUpAir.Soft(WayUpAir.Sees(2f, Base, 0f)), landing = WayUpAir.Soft(WayUpAir.Sees(1390f, Base, 0f));
        Assert.That(harbour, Is.InRange(0.1f, 0.4f));
        Assert.Greater(landing, 0.8f);
        Assert.AreEqual(0f, WayUpAir.Soft(WayUpAir.Clear));
    }

    [Test]
    public void EveryLampOutdoorsHasItsRoundAndNoWindow()
    {
        var lamps = new System.Collections.Generic.List<CanopyLamp> { new CanopyLamp(new Vector3(1f, 2f, 3f), 5f, new Vector3(2f, 1f, 0.5f)), new CanopyLamp(Vector3.zero, 5f, Vector3.one, 4, CanopyLampKind.Small), new CanopyLamp(Vector3.zero, 5f, Vector3.one, 4, CanopyLampKind.Window), new CanopyLamp(new Vector3(4f, 0f, 0f), 5f, Vector3.one) };
        var (vertices, corners, colours, triangles) = LampRounds.Of(lamps);
        Assert.AreEqual((8, 8, 8, 12), (vertices.Length, corners.Length, colours.Length, triangles.Length));
        Assert.AreEqual(new Vector3(1f, 2f, 3f), vertices[3]);
        Assert.AreEqual((1f, 0.5f), (colours[0].r, colours[0].g));
        Assert.AreEqual(7, System.Linq.Enumerable.Max(triangles));
    }
}
