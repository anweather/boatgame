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

    [Test]
    public void PlannedOffTheFrameBeforeALeapTheFogAskedAfterPlansNothingMore()
    {
        var pace = PaceSettings.Default;
        var places = new[] { new Vector2(-152300f, 44120f), new Vector2(-151900f, 44480f), new Vector2(-139000f, 51000f) };
        double world = 1612345.0, back = world - 520.0;
        int planned = System.Threading.Tasks.Task.Run(() => Fog.PlanAll(Seed, places, new[] { pace.Weather(world), pace.Weather(back) }, pace, 0f)).Result;
        Assert.That(planned, Is.GreaterThan(8), "the banks round three places never seen, planned on a worker thread");
        int before = Fog.PlansFoundOnThisThread;
        foreach (var place in places)
        {
            Fog.Eased(Seed, place, pace.Weather(world), pace);
            Fog.At(Seed, place, pace.Weather(back), pace);
        }
        Assert.That(Fog.PlansFoundOnThisThread, Is.EqualTo(before), "asked after on this thread, now and as far back as the sea remembers, nothing more is planned");
        foreach (var (i, j, g, plan) in Fog.PlansKnownAround(Seed, places[0], pace.Weather(world), pace))
            Assert.That(plan.start, Is.EqualTo(Fog.PlanAlone(Seed, i, j, g, pace).start));
    }

    [Test]
    public void FogWhosePlansAreKnownIsAskedTheSameHundredsOfTimesAFrameAndLeavesNoGarbage()
    {
        var pace = PaceSettings.Default;
        var other = pace;
        other[Fog.FogDays] = 2f;
        int thick = 0;
        for (int k = 0; k < 120; k++)
        {
            var at = World.HomeCentre + new Vector2(900f * (k % 11), -700f * (k % 7));
            double when = pace.DaySeconds * (1.0 + 0.07 * k);
            foreach (var asked in new[] { pace, other })
            {
                Fog.PlanAround(Seed, at, when, asked, 0f);
                var together = Fog.At(Seed, at, when, asked);
                var known = Fog.AtKnown(Seed, at, when, asked, 0f);
                Assert.AreEqual((together.fog, together.haze, together.ease, together.why, together.deep), (known.fog, known.haze, known.ease, known.why, known.deep));
                if (together.fog > 0f) thick++;
            }
        }
        Assert.Greater(thick, 0, "some of them stood in fog");
        var here = World.HomeCentre;
        double now = pace.DaySeconds * 2.0;
        void Ask()
        {
            Fog.Known(Seed, here, now, pace, 0f);
            Fog.AtKnown(Seed, here, now, pace, 0f);
            Fog.At(Seed, here, now, pace);
        }
        for (int k = 0; k < 40; k++) Ask();
        long made = System.GC.GetAllocatedBytesForCurrentThread();
        for (int k = 0; k < 100; k++) Ask();
        Assert.Less(System.GC.GetAllocatedBytesForCurrentThread() - made, 2000);
    }
}
