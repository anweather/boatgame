// Birds and trees as large as they are (#1745, TrueSize): no bird grows with distance, one too small for wings is a fainter dot, and a crew still finds a shore by its birds: from 4, 8 and 12 km off a line that can be made out passes toward it. The table it prints is each kind's size on the screen, drawn before and now.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class TrueSizeTests
{
    static readonly float Lens = TrueSize.Lens(1080f, 60f);

    [SetUp]
    public void Truly() => TrueSize.On = true;

    [TearDown]
    public void AsBefore() => TrueSize.On = false;

    [Test]
    public void NoBirdGrowsWithDistance()
    {
        foreach (float away in new[] { 100f, 300f, 1000f, 2000f, 5000f }) Assert.AreEqual(1f, SeaBirds.Larger(away));
        TrueSize.On = false;
        Assert.AreEqual(1f + 850f / 600f, SeaBirds.Larger(1000f), 1e-4f, "off is the game of before");
        Assert.AreEqual(SeaBirds.Workers, SeaBirds.WorkersNow);
        foreach (var (name, life, before, grows) in new[] { ("tern", 0.75f, 1.275f, false), ("booby", 1.5f, 2.55f, false), ("frigatebird", 2.2f, 3.74f, false), ("hawk", 1.5f, 2.55f, false), ("a line going home", 1.4f, 2.89f, true), ("a gull half way", 1.35f, 2.295f, true) })
            TestContext.Out.WriteLine($"{name}, {life} m: " + string.Join("; ", new[] { 100f, 300f, 1000f, 2000f, 5000f }.Select(d =>
            {
                float drawn = before * (grows ? SeaBirds.Larger(d) : 1f);
                return $"{d} m: was {drawn / life:0.0} times life, {TrueSize.Across(drawn, d, Lens):0.0} dots; now {TrueSize.Across(life, d, Lens):0.0} dots, share {(TrueSize.Share(life, d, Lens) is var s && s < TrueSize.Nothing ? 0f : s):0.00}";
            })));
    }

    [Test]
    public void ABirdGrowsFainterAndIsThenNotDrawn()
    {
        float was = 1f;
        for (float d = 400f; d < 3000f; d += 100f)
        {
            float now = TrueSize.Share(1.35f, d, Lens);
            Assert.LessOrEqual(now, was);
            was = now;
        }
        foreach (float span in new[] { 0.3f, 0.75f, 1.35f, 2.2f })
        {
            Assert.AreEqual(TrueSize.Nothing, TrueSize.Share(span, TrueSize.Past(span, Lens), Lens), 1e-3f);
            Assert.AreEqual(TrueSize.Reads, TrueSize.Share(span, TrueSize.ReadTo(span, Lens), Lens), 1e-3f);
            TestContext.Out.WriteLine($"{span} m: wings to {span * Lens / TrueSize.WingsFrom:0} m, one by itself made out to {TrueSize.ReadTo(span, Lens):0} m, nothing past {TrueSize.Past(span, Lens):0} m");
        }
    }

    [Test]
    public void ACrewStillFindsAShoreByItsBirds([Values(4f, 8f, 12f)] float km, [Values("every bird at sea flies here at dusk", "noddies at dusk", "puffins carrying fish")] string sign)
    {
        float span = SeaBirds.SpanOf(ShoreSigns.Of(sign));
        if (ShoreSigns.Of(sign).km < km) Assert.Ignore("nobody promises it from so far");
        var birds = new List<SeaBirds.One>();
        int looks = 0, seen = 0, most = 0;
        for (int k = 0; k < 60; k++)
        {
            var eye = new Vector2(Mathf.Sin(k * 0.7f), Mathf.Cos(k * 0.7f)) * km * 1000f;
            birds.Clear();
            SeaBirds.Home(400L + k, eye, 600f, 7000.0 + k * 97.0, birds, span);
                        int drawn = 0;
            int made = birds.Count(b =>
            {
                var to = new Vector2(b.at.x, b.at.z) - eye;
                if (TrueSize.Share(span, to.magnitude, Lens) >= TrueSize.Nothing) drawn++;
                return Vector2.Angle(to, -eye) < 45f && TrueSize.Share(span, to.magnitude, Lens) >= TrueSize.Reads;
            });
            looks++;
            most = Mathf.Max(most, drawn);
            if (made >= 3) seen++;
            foreach (var b in birds) Assert.Less(Vector2.Dot(new Vector2(b.going.x, b.going.z).normalized, new Vector2(b.at.x, b.at.z).normalized), -0.95f);
        }
        TestContext.Out.WriteLine($"{sign}, {km} km: {seen} of {looks} looks toward the shore have three birds or more one can make out; the most dots at once {most}");
        Assert.Greater(seen, looks * 0.75f);
    }

    [Test]
    public void TheGullsOverAShoalAreAGrainFromAsFarAsAFisherReadsThem()
    {
        float grain = SeaBirds.WorkersNow * TrueSize.Share(TrueSize.Gull, FishSigns.BirdsSeen, Lens);
        TestContext.Out.WriteLine($"{SeaBirds.WorkersNow} gulls at {FishSigns.BirdsSeen} m darken {grain:0.0} dots");
        Assert.Greater(grain, 4f);
    }
}
