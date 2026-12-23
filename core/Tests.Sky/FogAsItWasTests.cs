// The fog as it was before its searches were made cheaper (B504, #1288): the wind's ease, the fog and the haze at twelve places and times, and the plans of eighteen banks, as found on 2026-12-18; a cheaper search must find exactly these, so two friends on machines of either build feel the same wind and see the same fog.
using NUnit.Framework;
using UnityEngine;

public class FogAsItWasTests
{
    const int Seed = 1288;

    static PaceSettings AsItWas
    {
        get
        {
            var pace = PaceSettings.Default;
            pace[Fog.FogDays] = 1f;
            pace[FairStart.Minutes] = 0f;
            return pace;
        }
    }

    static readonly (float x, float z, double world, float ease, float fog, float haze)[] Read =
    {
        (12160f, 21115f, 111500, 1f, 0f, 0f),
        (12160f, 21115f, 111830, 1f, 0f, 0f),
        (-48210f, 9930f, 731500, 0.5074756f, 0.820874f, 0.820874f),
        (90500f, -61200f, 902250, 0.39999998f, 1f, 1f),
        (3100f, 140800f, 1250040, 1f, 0f, 0f),
        (159f, 325f, 400, 1f, 0f, 0f),
        (159f, 325f, 46000, 1f, 0f, 0f),
        (-152300f, 44120f, 1612345, 0.913429499f, 0f, 0f),
        (64000f, -2000f, 300000, 0.39999998f, 1f, 1f),
        (-7000f, -7000f, 77777, 0.74102324f, 0f, 0f),
        (20500f, 98000f, 555555, 1f, 0f, 0f),
        (100f, 100f, 2400, 1f, 0f, 0f),
    };

    static readonly (long i, long j, long g, double start, float lasts, int why)[] Plans =
    {
        (-2, 3, 90, double.NaN, 0f, 0),
        (0, 3, 90, double.NaN, 0f, 0),
        (2, 3, 90, double.NaN, 0f, 0),
        (-2, 3, 91, 109997.01438426971, 802.71106f, 0),
        (0, 3, 91, double.NaN, 0f, 0),
        (2, 3, 91, double.NaN, 0f, 0),
        (-2, 3, 92, 110997.573864609, 1483.1052f, 2),
        (0, 3, 92, double.NaN, 0f, 0),
        (2, 3, 92, double.NaN, 0f, 0),
        (-2, 3, 93, 112719.95447492598, 1093.8291f, 1),
        (0, 3, 93, 112688.90971403652, 591.75977f, 1),
        (2, 3, 93, 112622.64071595667, 704.8928f, 1),
        (-2, 3, 94, 113944.45002591608, 892.0935f, 1),
        (0, 3, 94, 113889.13676302963, 708.39923f, 1),
        (2, 3, 94, 113825.81835281847, 637.10913f, 1),
        (-2, 3, 95, 115116.6121623516, 1111.135f, 1),
        (0, 3, 95, double.NaN, 0f, 0),
        (2, 3, 95, 115026.01508986948, 648.7094f, 1),
    };

    [Test]
    public void TheWindsEaseTheFogAndTheHazeAreAsTheyWere()
    {
        var pace = AsItWas;
        foreach (var r in Read)
        {
            double weather = pace.Weather(r.world);
            var at = new Vector2(r.x, r.z);
            var a = Fog.At(Seed, at, weather, pace);
            Assert.That(Fog.Eased(Seed, at, weather, pace), Is.EqualTo(r.ease), $"the wind's ease at {at} at {r.world} s");
            Assert.That(a.fog, Is.EqualTo(r.fog), $"the fog at {at} at {r.world} s");
            Assert.That(a.haze, Is.EqualTo(r.haze), $"the haze at {at} at {r.world} s");
        }
    }

    [Test]
    public void EachBanksPlanIsAsItWas()
    {
        var pace = AsItWas;
        foreach (var p in Plans)
        {
            var found = Fog.PlanAlone(Seed, p.i, p.j, p.g, pace);
            Assert.That(found.start, Is.EqualTo(p.start), $"bank {p.i},{p.j} of generation {p.g}: its start");
            Assert.That(found.lasts, Is.EqualTo(p.lasts));
            Assert.That(found.why, Is.EqualTo(p.why));
        }
    }
}
