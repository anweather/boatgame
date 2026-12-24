// The lift's water (brief 312): the nets give by the cloud and the wind and in the evening when the cloud rises, the town drinks before the lift does, and after three dry days the lift rests and one walks.
using NUnit.Framework;

public class CloudPeakNetsTests
{
    static float ForTwo => new CloudPeakLift().WaterFor(2);

    [Test]
    public void AfterThreeDryDaysItRests()
    {
        float days = CloudPeakNets.DryHoursTillRest(ForTwo, 6f) / 24f;
        Assert.AreEqual(3f, days, 0.4f);
    }

    [Test]
    public void OneThickEveningGivesMoreThanADaysRidesAndDrink()
    {
        var nets = new CloudPeakNets { cistern = CloudPeakNets.DrinkKept };
        for (int h = 0; h < 24; h++) nets.Hour(0.9f, 6f, h);
        Assert.GreaterOrEqual(nets.Rides(ForTwo), 6);
    }

    [Test]
    public void NoCloudGivesNothingAndWindGivesMore()
    {
        Assert.AreEqual(0f, CloudPeakNets.Gives(0f, 9f));
        Assert.Greater(CloudPeakNets.Gives(0.8f, 6f), CloudPeakNets.Gives(0.8f, 2f));
        Assert.Greater(CloudPeakNets.Gives(0.8f, 6f), CloudPeakNets.Gives(0.4f, 6f));
    }

    [Test]
    public void TheTownsDrinkIsNeverRiddenAway()
    {
        var nets = new CloudPeakNets();
        while (nets.Ride(ForTwo)) { }
        Assert.IsTrue(nets.Rests(ForTwo));
        Assert.GreaterOrEqual(nets.cistern, CloudPeakNets.DrinkKept);
        Assert.IsFalse(nets.Ride(ForTwo));
    }

    [Test]
    public void TheCisternIsNeitherOverFullNorUnderEmpty()
    {
        var nets = new CloudPeakNets();
        for (int h = 0; h < 200; h++) nets.Hour(1f, 12f, 18f);
        Assert.AreEqual(CloudPeakNets.Holds, nets.cistern);
        for (int h = 0; h < 2000; h++) nets.Hour(0f, 0f, 0f);
        Assert.AreEqual(0f, nets.cistern);
    }
}
