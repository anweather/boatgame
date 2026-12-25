// A great city's people keep the hours of the sky over the city, not the home island's (#1400): the plan's centre is in its island's frame.
using NUnit.Framework;
using UnityEngine;

public sealed class CityHoursTests
{
    static CityPlan PlanAt(Vector2 centre) => new CityPlan { centre = centre, radius = 300f };

    [Test]
    public void ACityLaidSixtyKilometresEastKeepsTheSkysHourThereNotHomes()
    {
        var plan = PlanAt(new Vector2(300f, -200f));
        var island = new Vector2(60000f, 4000f);
        var talk = new TalkSettings();
        for (double now = 0; now < talk.daySeconds; now += talk.daySeconds / 7.0)
        {
            float sky = Warmth.LocalHour(talk.HourAt(now), island.x + plan.centre.x);
            float people = talk.HourAt(now, plan.Laid(island));
            Assert.That(Mathf.DeltaAngle(sky * 15f, people * 15f), Is.EqualTo(0f).Within(0.01f), "at " + now);
            float home = talk.HourAt(now, plan.centre);
            Assert.That(Mathf.Abs(Mathf.DeltaAngle(home * 15f, people * 15f)), Is.GreaterThan(80f), "60 km east is 6 hours on from home");
        }
    }

    [Test]
    public void AtHomeTheLaidCentreIsThePlansOwn() => Assert.That(PlanAt(new Vector2(12f, 5f)).Laid(Vector2.zero), Is.EqualTo(new Vector2(12f, 5f)));
}
