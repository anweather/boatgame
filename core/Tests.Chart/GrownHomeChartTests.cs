// The grown home island on the chart (C154): drawn as wide as the island and as high as its ridge, its yardstick the island's true size, and walking its summit charts it whole; today's home is charted as it was.
using NUnit.Framework;
using UnityEngine;

public class GrownHomeChartTests
{
    [Test]
    public void TheChartDrawsTheIslandItsTrueSize()
    {
        var chart = new Chart(1);
        var p = IslandPlan.MakeGrownHome(1);
        var today = IslandPlan.MakeHome(1);
        float width = chart.WidthOf(p), top = chart.TopOf(p);
        TestContext.Out?.WriteLine($"CHART: the grown island {width:0} m wide and {top:0} m high on the chart (today's {chart.WidthOf(today):0} and {chart.TopOf(today):0})");
        Assert.That(width, Is.InRange(p.Extent.radius * 2f, p.Extent.radius * 2f * p.Extent.stretch), "between its width and its length");
        Assert.Greater(top, 300f, "as high as its ridge");
        Assert.AreEqual(2f * today.radius * Mathf.Sqrt(today.stretch), chart.WidthOf(today), 0f, "today's home as it was");
        Assert.AreEqual(Mathf.Max(today.peak, 0f) + (today.palms > 0f ? ChartSettings.Default.trees : 0f), chart.TopOf(today), 0f);
        Assert.AreEqual(chart.WidthOf(IslandPlan.Home(1)), chart.Yardstick, 0f, "the yardstick is home's width");
    }
}
