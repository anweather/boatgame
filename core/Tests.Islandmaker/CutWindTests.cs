// The wind, the swell and the echo in the island cut in two (brief 421): it blows along the cut and harder where that is narrow, is still when it blows across but for gusts seen before they are felt, leaves the far mouth and dies out, and touches nothing further off; a crew reads it at the mouth, on the grass and by the birds; the swell dies at the bend; a raft sails through with it, is put out again against it and is not lost, and rows through a cut that is still; and one's own oars come back later and stronger toward the middle.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CutWindTests
{
    static readonly CutIsle isle = new(421, 66f);
    static readonly CutWind wind = new(isle);

    static Vector2 On(float v, float aside = 0f) => isle.At(isle.Mid(v) + aside, v);

    static Vector2 In(Vector2 at, Vector2 open, double now = 0.0) => wind.At(at, open, open, now);

    [Test]
    public void WithTheWindAlongItBlowsThroughAndHarderWhereItIsNarrow()
    {
        var open = isle.along * 2.5f;
        for (float v = -isle.longHalf + 10f; v < isle.longHalf; v += 20f)
        {
            var w = In(On(v), open);
            Assert.Greater(Vector2.Dot(w.normalized, wind.WayAt(v)), 0.99f, $"at {v} it blows into the wall");
            Assert.That(w.magnitude / open.magnitude, Is.InRange(0.99f, CutWind.MostSqueezed + 0.01f));
        }
        var places = Enumerable.Range(-20, 41).Select(k => k * isle.longHalf / 21f).OrderBy(wind.Wide).ToList();
        Assert.Greater(In(On(places.First()), open).magnitude, 1.15f * In(On(places.Last()), open).magnitude);
    }

    [Test]
    public void AWindFromTheOtherEndBlowsTheOtherWay() => Assert.Less(Vector2.Dot(In(On(50f), isle.along * -2f), In(On(50f), isle.along * 2f)), 0f);

    [Test]
    public void WithTheWindAcrossItIsStillButForGustsSeenBeforeTheyAreFelt()
    {
        var open = isle.across * 3f;
        int still = 0, felt = 0, asked = 0;
        for (int t = 0; t < 1800; t++)
        {
            var at = On(-300f + t % 13 * 50f);
            var (gust, dark) = wind.Fallen(at, open, t);
            Assert.GreaterOrEqual(dark + 1e-4f, gust, "a gust that is not seen");
            asked++;
            if (In(at, open, t).magnitude < 0.2f * open.magnitude) still++;
            if (gust > 0.5f) felt++;
        }
        Assert.Greater(still, asked * 9 / 10);
        Assert.Greater(felt, 5);
        for (double t = 0.0; t < 2000.0; t += 0.25)
            if (wind.Fallen(On(0f), open, t).gust > 0.1f) Assert.Greater(wind.Fallen(On(0f), open, t - 1.0).dark, 0.1f, "no warning");
        Assert.AreEqual(0f, Enumerable.Range(0, 1000).Max(t => wind.Fallen(On(0f), isle.across, t).gust), "gusts in a light air");
    }

    [Test]
    public void NothingChangesAwayFromTheCut()
    {
        var open = (isle.along + isle.across * 0.3f) * 2f;
        foreach (var at in new[] { isle.At(300f, 0f), isle.At(-400f, 200f), isle.At(0f, isle.longHalf + 700f), isle.At(0f, -isle.longHalf - 400f) }) Assert.AreEqual(open, In(at, open));
    }

    [Test]
    public void ItsSignsAreReadFromOutside()
    {
        var open = isle.along * 2.5f;
        var mouth = wind.MouthItLeavesBy(open);
        Assert.Greater(isle.In(mouth).v, isle.longHalf);
        Assert.IsTrue(wind.Paws(mouth, open, 0.0), "no paws where it comes out");
        Assert.IsFalse(wind.Paws(mouth, isle.across, 0.0), "paws in a still mouth");
        var rim = isle.At(isle.MidAt(100f, isle.high) + isle.HalfWide(isle.MidAt(100f, isle.high) + 1f, 100f, isle.high) + 3f, 100f);
        var slant = (isle.along + isle.across * 0.6f).normalized * 2f;
        Assert.Less(Vector2.Angle(wind.GrassLies(rim, slant), wind.WayAt(100f)), Vector2.Angle(slant, wind.WayAt(100f)));
        Assert.Greater(wind.BirdsHang(-0.8f * isle.longHalf, open), 0.8f);
        Assert.AreEqual(0f, wind.BirdsHang(-0.8f * isle.longHalf, open * 0.1f));
    }

    [Test]
    public void TheSwellGoesInWithTheWindAndDiesAtTheBend()
    {
        Assert.Greater(wind.Swell(On(-isle.longHalf + 15f), isle.along), 0.9f);
        Assert.Less(wind.Swell(On(0f), isle.along), 0.12f);
        Assert.Less(wind.Swell(On(200f), isle.along), 0.12f);
        Assert.Less(wind.Swell(On(-300f), isle.across), 0.12f);
        Assert.AreEqual(1f, wind.Swell(isle.At(900f, 0f), isle.along));
    }

    const float Sails = 1.35f, Drifts = 0.55f, Rows = 0.75f, Runs = 1800f;

    static (float v, float took) Goes(float from, Vector2 open, bool sail, float aims)
    {
        float v = from;
        for (float t = 0f; t < Runs; t += 0.5f)
        {
            var here = Vector2.Dot(In(On(v), open, t), wind.WayAt(Mathf.Clamp(v, -isle.longHalf, isle.longHalf)));
            v += 0.5f * (sail ? Sails * here : Drifts * here + aims * Rows);
            if (Mathf.Abs(v) > isle.longHalf + 40f) return (v, t);
        }
        return (v, Runs);
    }

    [Test]
    public void ARaftSailsThroughWithItIsPutOutAgainAgainstItAndRowsThroughWhenItIsStill()
    {
        float mouth = -isle.longHalf - 20f;
        var (with, sailed) = Goes(mouth, isle.along * 2.5f, true, 1f);
        Assert.Greater(with, isle.longHalf);
        Assert.Less(sailed, 600f);
        var (against, _) = Goes(-isle.longHalf + 60f, isle.along * -2.5f, false, 1f);
        Assert.Less(against, -isle.longHalf, "it is neither through nor out");
        var (across, rowed) = Goes(mouth, isle.across * 2.5f, false, 1f);
        Assert.Greater(across, isle.longHalf);
        TestContext.Out?.WriteLine($"through under sail in {sailed / 60f:0.0} minutes, under oars in {rowed / 60f:0.0}");
    }

    [Test]
    public void TheSeaIsToldTheWallsThatStandThere()
    {
        var walls = new CutWallsPacked(isle);
        string sums = System.IO.File.ReadAllText(System.IO.Path.Combine(IslandsKeptInTheCore.Root(), "unity/Assets/Boat/Scripts/Sea/Shaders/SeaWalls.hlsl"));
        foreach (string said in new[] { $"WallsStraight = {CutIsle.StraightAloft}", $"SEA_WALLS_MOST {CutWallsPacked.Most}", "defined(SEA_WALLS)", $"WallsBand = {StoneLayers.BandThick:0.0}", $"WallsFine = {StoneLayers.FineThick}" }) StringAssert.Contains(said, sums);
        for (float v = -0.95f * isle.longHalf; v < 0.95f * isle.longHalf; v += 9f)
        {
            if (Mathf.Abs(v - isle.beachAt) < CutIsle.BeachHalf + 14f) continue;
            float k = (v - walls.by.x) / walls.by.y, mid = isle.Mid(v);
            Vector4 a = walls.line[(int)k], b = walls.line[(int)k + 1];
            float t = k - (int)k;
            var at = new Vector3(Mathf.Lerp(a.x, b.x, t), Mathf.Lerp(a.y, b.y, t), Mathf.Lerp(a.z, b.z, t));
            Assert.AreEqual(mid, at.x, 0.3f);
            Assert.AreEqual(isle.HalfWide(mid + 1f, v, 0.5f), at.y, 5f);
            Assert.AreEqual(isle.HalfWide(mid - 1f, v, 0.5f), at.z, 5f);
        }
    }

    [Test]
    public void OnesOarsComeBackLaterAndStrongerTowardTheMiddle()
    {
        var heard = new CutHeard(isle);
        CutHeard.Back Best(float v) => new[] { heard.From(On(v), true), heard.From(On(v), false) }.OrderByDescending(b => b.gain).First();
        float end = 0.93f * isle.longHalf;
        Assert.Greater(Best(0f).gain, 1.5f * Mathf.Max(Best(end).gain, 0.01f));
        Assert.Greater(Best(0f).late, 0.3f);
        Assert.Greater(heard.Hangs(On(0f)), 1.5f * heard.Hangs(On(end)));
        Assert.AreEqual(0f, heard.From(isle.At(0f, isle.longHalf * 1.3f), true).gain);
        Assert.AreEqual(0f, heard.Hangs(isle.At(0f, isle.longHalf * 1.3f)));
    }
}
