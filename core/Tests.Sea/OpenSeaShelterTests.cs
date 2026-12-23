// The open sea's shelter (#1692): told of a shore, its waves stand as high as the shelter says at each place, the same whether asked one place at a time or many at once; a whole shelter changes no bit, and a sea that is told of none is the sea it was.
using NUnit.Framework;
using UnityEngine;

public class OpenSeaShelterTests
{
    static OpenSea Sea(System.Func<Vector2, float> shelter)
    {
        var waves = new SeaWaves();
        waves.Build(1, SeaWeather.OfWind(2f));
        waves.Advance(500.0);
        return new OpenSea(waves, 0.25f) { shelter = shelter };
    }

    static (Vector3[] at, float[] height, Vector3[] flow) Asked(OpenSea sea)
    {
        var at = new Vector3[200];
        for (int i = 0; i < at.Length; i++) at[i] = new Vector3(i * 3.7f - 300f, 0f, i * 1.9f - 40f);
        var height = new float[at.Length];
        var flow = new Vector3[at.Length];
        sea.SampleMany(at, at.Length, height, flow);
        return (at, height, flow);
    }

    [Test]
    public void AWholeShelterIsTheOpenSeaToTheBit()
    {
        var open = Asked(Sea(null));
        var told = Asked(Sea(_ => 1f));
        CollectionAssert.AreEqual(open.height, told.height);
        for (int i = 0; i < open.flow.Length; i++) Assert.IsTrue(open.flow[i].Equals(told.flow[i]), $"the flow at {open.at[i]}");
    }

    [Test]
    public void ManyPlacesAndOneAgreeUnderAShelter()
    {
        var sea = Sea(p => Mathf.Clamp01(0.5f + p.x * 0.002f));
        var (at, height, _) = Asked(sea);
        for (int i = 0; i < at.Length; i++) Assert.AreEqual(sea.HeightAt(at[i]), height[i], $"at {at[i]}");
    }

    [Test]
    public void WhereItIsShelteredTheSeaIsLow()
    {
        var (_, open, _) = Asked(Sea(null));
        var (_, low, flow) = Asked(Sea(_ => 0.1f));
        float most = 0f, lowest = 0f, fastest = 0f;
        for (int i = 0; i < open.Length; i++)
        {
            most = Mathf.Max(most, Mathf.Abs(open[i] - 0.25f));
            lowest = Mathf.Max(lowest, Mathf.Abs(low[i] - 0.25f));
            fastest = Mathf.Max(fastest, flow[i].magnitude);
        }
        Assert.Less(lowest, most * 0.15f);
        Assert.Less(fastest, 0.4f);
    }
}
