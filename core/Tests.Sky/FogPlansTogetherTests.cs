// The fog banks round a place never seen planned together, on every core at once (B504, #1288): each plan found so is the plan found alone, so the fog, its coming and the wind's ease read from them are the same as before on every machine, and the asking thread waits for the slowest plan, not for all of them in turn.
using NUnit.Framework;
using UnityEngine;

public class FogPlansTogetherTests
{
    const int Seed = 12881;
    static readonly Vector2[] Places = { new(12160f, 21115f), new(-48210f, 9930f), new(90500f, -61200f), new(3100f, 140800f) };
    static readonly double[] Times = { 731500.0, 902250.0, 1250040.0 };

    [Test]
    public void EachPlanFoundTogetherIsThePlanFoundAlone()
    {
        var pace = PaceSettings.Default;
        int compared = 0;
        foreach (var place in Places)
            foreach (double world in Times)
            {
                double weather = pace.Weather(world);
                int before = Fog.PlansFoundOnThisThread;
                float ease = Fog.Eased(Seed, place, weather, pace);
                Assert.That(Fog.PlansFoundOnThisThread - before, Is.GreaterThan(1), "a place and time never seen plans its banks together");
                foreach (var (i, j, g, plan) in Fog.PlansKnownAround(Seed, place, weather, pace))
                {
                    var alone = Fog.PlanAlone(Seed, i, j, g, pace);
                    Assert.That(plan.start, Is.EqualTo(alone.start), $"bank {i},{j} of generation {g}: its start");
                    Assert.That(plan.lasts, Is.EqualTo(alone.lasts));
                    Assert.That(plan.drift, Is.EqualTo(alone.drift));
                    Assert.That(plan.why, Is.EqualTo(alone.why));
                    compared++;
                }
                Assert.That(Fog.Eased(Seed, place, weather, pace), Is.EqualTo(ease), "asked again from the plans kept, the wind's ease is the same");
            }
        Assert.That(compared, Is.GreaterThan(Places.Length * Times.Length * 8));
    }
}
