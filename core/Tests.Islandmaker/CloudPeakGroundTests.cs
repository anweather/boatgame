// The mountain above the clouds as ground (brief 312): it keeps inside its square, its top stands over the town and the town over the cloud's top, the wall has its two ledges and the harbour its shelf, and the way up keeps to a walker's grade, touches the lift's landings, takes twenty-five minutes at most and never two without something to see.
using NUnit.Framework;
using UnityEngine;

public class CloudPeakGroundTests
{
    const float Pace = 3.2f, CloudTops = 2100f;

    static float Climb(float grade) => 1f - 0.05f * CloudPeakGround.Eased(0.06f, 0.6f, grade);

    [Test]
    public void ItKeepsInsideTheSquareEveryIslandKeepsTo()
    {
        Assert.LessOrEqual(CloudPeakGround.Farthest, IslandRecipe.MostLandReach);
        for (float b = 0f; b < 360f; b += 1f) Assert.Less(CloudPeakGround.Natural(CloudPeakGround.Compass(b) * CloudPeakGround.Farthest), 0f, $"at {b} degrees");
    }

    [Test]
    public void ItsTopIsTheOneTop()
    {
        float top = 0f;
        var at = Vector2.zero;
        for (float z = -2600f; z <= 2600f; z += 25f)
            for (float x = -2600f; x <= 2600f; x += 25f)
            {
                float h = CloudPeakGround.Natural(new Vector2(x, z));
                if (h <= top) continue;
                top = h;
                at = new Vector2(x, z);
            }
        Assert.AreEqual(CloudPeakGround.Summit, top, 60f);
        Assert.Less(at.magnitude, 120f);
        Assert.Greater(CloudPeakGround.Town, CloudTops);
    }

    [Test]
    public void TheWallHasALevelLedgeAtEachLandingOfTheLift()
    {
        var way = CloudPeakGround.Compass(CloudPeakGround.LiftBearing);
        foreach (float ledge in new[] { CloudPeakGround.FirstLedge, CloudPeakGround.SecondLedge })
        {
            float outer = CloudPeakGround.RadiusAt(CloudPeakGround.LiftBearing, ledge - 1.5f);
            for (float back = 4f; back <= 20f; back += 4f) Assert.AreEqual(ledge, CloudPeakGround.Natural(way * (outer - back)), 1.5f, $"{back} m in from the edge at {ledge}");
        }
        for (float r = CloudPeakGround.ShelfInner + 10f; r < CloudPeakGround.BayShore - 50f; r += 10f) Assert.AreEqual(CloudPeakGround.Harbour, CloudPeakGround.Natural(way * r), 1f, "the harbour's shelf");
        Assert.Less(CloudPeakGround.Natural(way * (CloudPeakGround.BayShore + 60f)), -5f, "water enough for a ship off the quay");
    }

    [Test]
    public void TheWayIsWalkedAtOneStepsGradeAndCutsTheGroundToIt()
    {
        var way = CloudPeakWay.Made;
        for (int i = 1; i < way.line.Count; i++)
        {
            var d = way.line[i] - way.line[i - 1];
            Assert.Greater(d.y, 0f);
            Assert.Less(d.y / new Vector2(d.x, d.z).magnitude, 0.75f, $"at {way.line[i].y} m");
            Assert.Less(new Vector2(d.x, d.z).magnitude, 30f, $"at {way.line[i].y} m");
        }
        foreach (float h in new[] { 200f, 900f, 1300f, 1700f, 2000f })
        {
            var p = way.At(h);
            Assert.AreEqual(p.y, way.Ground(new Vector2(p.x, p.z)), 0.5f);
        }
    }

    [Test]
    public void ItTouchesEveryLandingOfTheLift()
    {
        foreach (float ledge in new[] { CloudPeakGround.FirstLedge, CloudPeakGround.SecondLedge, CloudPeakGround.Town })
        {
            var p = CloudPeakWay.Made.At(ledge - 3f);
            float off = Mathf.Abs(Mathf.DeltaAngle(CloudPeakGround.Bearing(new Vector2(p.x, p.z)), CloudPeakGround.LiftBearing)) * Mathf.Deg2Rad * new Vector2(p.x, p.z).magnitude;
            Assert.Less(off, 90f, $"at {ledge} m");
        }
    }

    [Test]
    public void ItTakesNoMoreThanItMayAndNeverTwoMinutesWithNothingToSee()
    {
        var way = CloudPeakWay.Made;
        float whole = way.Seconds(0f, CloudPeakGround.Town + 1f, Pace, Climb), before = 0f;
        Assert.LessOrEqual(whole, (CloudPeakWay.MostMinutes + 0.2f) * 60f);
        Assert.Greater(whole, 15f * 60f);
        foreach (var s in CloudPeakWay.Sights)
        {
            float at = way.Seconds(0f, s.height, Pace, Climb);
            Assert.LessOrEqual(at - before, CloudPeakWay.SightsApart + 2f, s.what);
            before = at;
        }
    }

    [Test]
    public void TheStagesFollowOnFromTheSeaToTheTown()
    {
        float at = CloudPeakGround.Harbour;
        foreach (var p in CloudPeakWay.Parts)
        {
            Assert.AreEqual(at, p.from);
            at = p.to;
        }
        Assert.AreEqual(CloudPeakGround.Town, at);
    }
}
