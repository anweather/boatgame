// A colony grown to a crowd (K43): with nobody asking for one no colony is changed; a crowd's extra birds keep near their ledges all day, some sitting and some up at every moment, never jump, and lie flat to the last bird when the hush comes.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable, NUnit.Framework.Property("Alone", "sets how large the birds' colonies are and the pace's day, which every bird reads")]
public class ColonyCrowdTests
{
    static List<Colony> Around(int crowd)
    {
        Colony.Forget();
        Colony.Crowds = crowd > 1 ? _ => crowd : null;
        var all = new List<Colony>();
        Colony.Near(1, Vector2.zero, 6000f, all, new List<IslandPlan>());
        return all.Where(c => !c.kind.pirate && !c.kind.hunter).Take(4).ToList();
    }

    static void Running(System.Action run)
    {
        bool held = Colony.hourStandsStill;
        try
        {
            Colony.hourStandsStill = false;
            run();
        }
        finally
        {
            Colony.hourStandsStill = held;
            Colony.Crowds = null;
            Colony.Forget();
        }
    }

    static float Hour(double clock) => Pace.Settings.HourAt(clock, 0f);

    [Test]
    public void OnlyWhereItIsAskedFor() => Running(() =>
    {
        var few = Around(1);
        var many = Around(9);
        for (int k = 0; k < few.Count; k++)
        {
            Assert.AreEqual(few[k].count * 9, many[k].count);
            Assert.AreEqual(1, few[k].crowd);
            Assert.IsFalse(few[k].StaysHome(few[k].count - 1));
            Assert.IsFalse(many[k].StaysHome(few[k].count - 1));
            Assert.IsTrue(many[k].StaysHome(few[k].count));
        }
    });

    [Test]
    public void TheyKeepByTheirLedgesNeverStillAndNeverJump() => Running(() =>
    {
        double noon = Enumerable.Range(0, 1200).Select(k => (double)k).First(t => Mathf.Abs(Hour(t) - 11f) < 0.05f);
        foreach (var c in Around(9))
        {
            var last = new Vector3[c.count];
            for (int s = 0; s < 240; s++)
            {
                double t = noon + s * 0.25;
                int sit = 0, up = 0;
                for (int i = c.count / 9; i < c.count; i++)
                {
                    var b = c.At(i, Hour(t), t, 0f, new ColonyNow { ground = c.Ground(t) });
                    if (b.perched) sit++;
                    else up++;
                    Assert.Less(new Vector2(b.at.x - c.roost.x, b.at.z - c.roost.z).magnitude, 150f);
                    if (s > 0) Assert.Less((b.at - last[i]).magnitude / 0.25f, c.kind.speed * 3.2f, "it flies there");
                    last[i] = b.at;
                }
                Assert.Greater(sit, 5);
                Assert.Greater(up, 5);
            }
        }
    });

    [Test]
    public void EveryOneOfThemLiesFlatInTheHush() => Running(() =>
    {
        double noon = Enumerable.Range(0, 1200).Select(k => (double)k).First(t => Mathf.Abs(Hour(t) - 11f) < 0.05f);
        var hush = new ColonyHush { silent = noon, flat = noon + 20.0, rises = noon + 110.0 };
        foreach (var c in Around(9))
            for (int i = c.count / 9; i < c.count; i++)
                foreach (double s in new[] { 20.5, 60.0, 109.0 })
                    Assert.AreEqual(BirdDoing.Flat, c.At(i, Hour(noon + s), noon + s, 0f, new ColonyNow { ground = c.Ground(noon + s), hush = hush }).doing);
    });
}
