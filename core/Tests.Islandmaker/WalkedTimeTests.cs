// People keep their own pace whatever the sun does (#1518, WalkedTime): on the small town laid by hand, one day under the even sun and under the slow one, second by second of the world's clock. The same metres a second for the same walks, each walk set out on at its hour (but the last before midnight, begun in time to end by it), nobody at the next place later than their own walk takes, nobody jumping; and with the even sun the day is as it was planned. The slow sun is the world's own (SlowSun.Now), so nothing runs beside these.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[TestFixture, NonParallelizable]
public class WalkedTimeTests
{
    const int Day = 3;
    const float SecondsAnHour = (float)(GameDay.Seconds / 24.0);

    [TearDown]
    public void EvenAgain() => SlowSun.Use(SlowSun.None);

    static T Under<T>(float times, System.Func<T> what)
    {
        SlowSun.Use(times > 1f ? new SlowSun(times) : SlowSun.None);
        return what();
    }

    static List<(string who, float leaves, float arrives, float seconds, float metres)> Walks(float times) => Under(times, () =>
    {
        var folk = new Folk(CrowdTests.Little());
        return folk.people.SelectMany(p => folk.Day(p, Day).parts.Where(x => x.Walking && x.Metres > 5f)
            .Select(x => (p.name, x.from, x.to, (WalkedTime.Clock(x.to) - WalkedTime.Clock(x.from)) * SecondsAnHour, x.Metres))).ToList();
    });

    [Test]
    public void TheSameWalksAtTheSameMetresASecond()
    {
        var even = Walks(1f);
        var slow = Walks(3f);
        Assert.Greater(even.Count(w => w.leaves > 17f && w.leaves < 19f), 3, "somebody walks at dusk");
        Assert.AreEqual(even.Count, slow.Count);
        for (int i = 0; i < even.Count; i++)
        {
            Assert.AreEqual(even[i].metres, slow[i].metres, 1e-3f);
            Assert.AreEqual(even[i].seconds, slow[i].seconds, 0.05f, $"{even[i].who} at {even[i].leaves:0.00}");
        }
    }

    [Test]
    public void EverybodySetsOutByTheHourAndNobodyIsLaterThanTheirWalk()
    {
        var even = Walks(1f);
        var slow = Walks(3f);
        for (int i = 0; i < even.Count; i++)
        {
            float walk = even[i].arrives - even[i].leaves;
            Assert.That(slow[i].leaves, Is.InRange(even[i].leaves - (even[i].arrives > 23.5f ? walk : 0.01f), even[i].leaves + walk + 0.01f), $"{even[i].who} sets out at {even[i].leaves:0.00}");
            Assert.Less(slow[i].arrives, even[i].arrives + walk, $"{even[i].who} comes at {even[i].arrives:0.00}");
        }
        Assert.Greater(even.Zip(slow, (a, b) => Mathf.Abs(a.leaves - b.leaves) < 0.01f).Count(x => x), even.Count * 9 / 10);
    }

    [Test]
    public void SeenInTheStreetTheyStepAsFarASecondAsUnderTheEvenSun()
    {
        (float fastest, float middle) Steps(float times) => Under(times, () =>
        {
            var crowd = new CityCrowd(new Folk(CrowdTests.Little()));
            var paces = new List<float>();
            var was = new Dictionary<int, CrowdFigure>();
            for (float s = 16.5f * SecondsAnHour; s < 20f * SecondsAnHour; s += 0.5f)
                foreach (var f in crowd.Everyone(Day, WalkedTime.Sky(s / SecondsAnHour)))
                {
                    if (was.TryGetValue(f.who.index, out var w) && f.pace > 0f && w.pace > 0f && (f.at - w.at).magnitude > 0.05f) paces.Add((f.at - w.at).magnitude / 0.5f);
                    was[f.who.index] = f;
                }
            paces.Sort();
            return (paces[^1], paces[paces.Count / 2]);
        });
        var even = Steps(1f);
        var slow = Steps(3f);
        TestContext.Out.WriteLine($"metres a second at dusk: even sun {even.middle:0.00} (fastest {even.fastest:0.00}), slow sun {slow.middle:0.00} (fastest {slow.fastest:0.00})");
        Assert.AreEqual(even.middle, slow.middle, 0.1f);
        Assert.Less(slow.fastest, even.fastest + 0.15f);
    }

    [Test]
    public void ADayIsEndToEndAndWholeUnderEitherSun()
    {
        foreach (float times in new[] { 1f, 3f, 4f })
            Under(times, () =>
            {
                var folk = new Folk(CrowdTests.Little());
                foreach (var p in folk.people)
                {
                    var parts = folk.Day(p, Day).parts;
                    Assert.AreEqual(0f, parts[0].from, 1e-3f);
                    Assert.AreEqual(24f, parts[^1].to, 2e-3f);
                    for (int i = 1; i < parts.Count; i++) Assert.AreEqual(parts[i - 1].to, parts[i].from, 1e-3f);
                }
                return true;
            });
    }

    [Test]
    public void ACrowdMadeUnderOneSunIsMadeAgainUnderAnother()
    {
        var crowd = Under(1f, () => new CityCrowd(new Folk(CrowdTests.Little())));
        var even = crowd.Stays(crowd.folk.people[0], Day);
        var slow = Under(3f, () => crowd.Stays(crowd.folk.people[0], Day));
        var again = Under(1f, () => crowd.Stays(crowd.folk.people[0], Day));
        Assert.IsTrue(even.Zip(slow, (a, b) => Mathf.Abs(a.to - b.to) > 0.05f).Any(x => x));
        CollectionAssert.AreEqual(even.Select(s => s.to), again.Select(s => s.to));
    }
}
