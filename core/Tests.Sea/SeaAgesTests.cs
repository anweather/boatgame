// The wind sea that ages (experiment #1327, SeaAges behind -sea-ages): off, the remembered sea is today's to the bit; a wind held over the sea's whole memory grows its main waves to a grown sea's length (1 in 40, at most 300 m), a rising wind leaves them young, and the sea a storm leaves behind is old.
using NUnit.Framework;
using UnityEngine;

public class SeaAgesTests
{
    static SeaWeather[] Pasts(System.Func<float, float> strengthAt)
    {
        var pasts = new SeaWeather[SeaWaves.Lags.Length];
        for (int j = 0; j < pasts.Length; j++) pasts[j] = SeaWeather.OfWind(strengthAt(SeaWaves.Lags[j]));
        return pasts;
    }

    static float[] Remembered(SeaWeather[] pasts, bool aged)
    {
        var waves = new SeaWaves();
        waves.Bank(1);
        var into = new float[SeaWaves.BankSize];
        var scratch = new float[SeaWaves.BankSize];
        bool was = SeaAges.On;
        SeaAges.On = aged;
        try
        {
            waves.Remembered(pasts, into, scratch);
        }
        finally
        {
            SeaAges.On = was;
        }
        return into;
    }

    static float PeakLength(float[] energy)
    {
        int most = 0;
        var byBand = new float[SeaWaves.Bands];
        for (int i = 0; i < energy.Length; i++) byBand[SeaWaves.Band(i)] += energy[i];
        for (int b = 0; b < SeaWaves.OpenBands; b++)
            if (byBand[b] > byBand[most]) most = b;
        return SeaWaves.BandLength(most);
    }

    [Test]
    public void OffIsTodaysSeaToTheBit()
    {
        Assert.IsFalse(SeaAges.On);
        var pasts = Pasts(_ => 5f);
        var waves = new SeaWaves();
        waves.Bank(1);
        var plain = new float[SeaWaves.BankSize];
        var zero = new float[SeaWaves.BankSize];
        waves.WindSea(pasts[0], plain);
        waves.WindSea(pasts[0], zero, 0f);
        CollectionAssert.AreEqual(plain, zero);
    }

    [Test]
    public void AHeldWindIsGrownARisingOneYoung()
    {
        var held = Pasts(_ => 5f);
        var rising = Pasts(lag => 5f - lag / 10f);
        var falling = Pasts(lag => Mathf.Min(5f, 3f + lag / 50f));
        Assert.AreEqual(1f, SeaAges.Age(held, SeaWaves.Lags, 0), 1e-6f);
        Assert.AreEqual(0f, SeaAges.Age(rising, SeaWaves.Lags, 0), 1e-6f);
        Assert.Greater(SeaAges.Age(falling, SeaWaves.Lags, 0), 0.9f);
        Assert.AreEqual(300f, SeaAges.Length(7.5f, 140f, 1f), 1e-3f);
        Assert.AreEqual(140f, SeaAges.Length(7.5f, 140f, 0f), 1e-3f);
        Assert.AreEqual(76f, SeaAges.Length(1.9f, 48f, 1f), 1e-3f);
    }

    [Test]
    public void TheGrownSeaIsLongerAtTheSameHeight()
    {
        var held = Pasts(_ => 5f);
        var today = Remembered(held, false);
        var aged = Remembered(held, true);
        float sumToday = 0f, sumAged = 0f;
        foreach (var e in today) sumToday += e;
        foreach (var e in aged) sumAged += e;
        Assert.AreEqual(Mathf.Sqrt(sumToday), Mathf.Sqrt(sumAged), Mathf.Sqrt(sumToday) * 0.01f, "the same height within 1%");
        Assert.Greater(PeakLength(aged), PeakLength(today) * 1.5f, "the main waves longer");
        var rising = Pasts(lag => 5f - lag / 10f);
        CollectionAssert.AreEqual(Remembered(rising, false), Remembered(rising, true), "a young sea as today's");
    }
}
