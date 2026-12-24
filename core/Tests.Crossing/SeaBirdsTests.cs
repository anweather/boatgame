// The birds of a crossing (SeaBirds): from anywhere round a shore at dusk a line of birds is in sight nearly always, all of them going to that shore, a bird moves smoothly from one moment to the next, and the gulls over a shoal come down to it and up again.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class SeaBirdsTests
{
    [Test]
    public void WhereverABoatLiesALineGoesHomePastIt()
    {
        int seen = 0, looks = 0;
        var birds = new List<SeaBirds.One>();
        foreach (float km in new[] { 2f, 4f, 8f, 12f })
            for (int k = 0; k < 40; k++)
            {
                float a = k * 0.41f;
                var eye = new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * km * 1000f;
                birds.Clear();
                SeaBirds.Home(12345L + k, eye, 500f, 50000.0 + k * 311.0, birds);
                looks++;
                if (birds.Any(b => (new Vector2(b.at.x, b.at.z) - eye).magnitude < 450f)) seen++;
                foreach (var b in birds) Assert.Less(Vector2.Dot(new Vector2(b.going.x, b.going.z).normalized, new Vector2(b.at.x, b.at.z).normalized), -0.95f);
            }
        TestContext.Out.WriteLine($"{seen} of {looks} looks have a line within 450 m, {birds.Count} birds at the last");
        Assert.Greater(seen, looks * 0.8f);
    }

    [Test]
    public void ABirdOnItsWayHomeMovesAsABirdFlies()
    {
        List<SeaBirds.One> was = new(), now = new();
        var eye = new Vector2(3000f, 5000f);
        SeaBirds.Home(77L, eye, 400f, 1000.0, was);
        SeaBirds.Home(77L, eye, 400f, 1000.1, now);
        foreach (var b in now)
            if ((new Vector2(b.at.x, b.at.z) - eye).magnitude < SeaBirds.SeenTo * 0.9f) Assert.Less(was.Min(w => (w.at - b.at).magnitude), 2.5f);
    }

    [Test]
    public void TheGullsComeDownToTheShoalAndUpAgainWithNoLeap()
    {
        int down = 0;
        for (int b = 0; b < SeaBirds.Workers; b++)
            for (double t = 0.0; t < 40.0; t += 0.1)
            {
                Vector3 a = SeaBirds.Working(3, b, t).at, c = SeaBirds.Working(3, b, t + 0.1).at;
                Assert.Less((c - a).magnitude, 4.5f, $"bird {b} at {t}");
                Assert.Greater(a.y, 0f);
                if (a.y < 0.6f) down++;
            }
        Assert.Greater(down, 50);
    }

    [Test]
    public void TheSealsLookUpAndGoDownOneByOneAsABoatComes()
    {
        Assert.AreEqual(SealsAt.Count, SealsAt.OnTheRock(3, 300f, 100.0).Count);
        int At(float metres) => Enumerable.Range(0, SealsAt.Count).Count(k => SealsAt.Gone(3, k, metres) >= 1f);
        Assert.AreEqual(0, At(40f));
        Assert.AreEqual(SealsAt.Count, At(5f));
        Assert.That(At(20f), Is.InRange(1, SealsAt.Count - 1));
        for (int k = 0; k < SealsAt.Count; k++) Assert.Greater(SealsAt.Lifts(3, k, 60f, 100.0), 0.9f);
    }

    [Test]
    public void InTheLookTowardTheShoreThereAreBirdsBigEnoughToSee([Values(4f, 8f, 12f)] float km)
    {
        var birds = new List<SeaBirds.One>();
        int looks = 0, seen = 0, most = 0;
        for (int k = 0; k < 60; k++)
        {
            var eye = new Vector2(Mathf.Sin(k * 0.7f), Mathf.Cos(k * 0.7f)) * km * 1000f;
            birds.Clear();
            SeaBirds.Home(400L + k, eye, 600f, 7000.0 + k * 97.0, birds);
            int here = birds.Count(b =>
            {
                var to = new Vector2(b.at.x, b.at.z) - eye;
                float pixels = SeaBirds.Span * 1.7f * SeaBirds.Larger(to.magnitude) / to.magnitude * 540f / Mathf.Tan(30f * Mathf.Deg2Rad);
                return Vector2.Angle(to, -eye) < 45f && pixels > 3f;
            });
            looks++;
            most = Mathf.Max(most, here);
            if (here >= 3) seen++;
        }
        TestContext.Out.WriteLine($"{km} km: {seen} of {looks} looks toward the shore have three birds or more over 3 pixels wide, the most {most}");
        Assert.Greater(seen, looks * 0.75f);
    }
}
