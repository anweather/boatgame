// A site ground (D56) carried into an island: its place and turn go there and back, its weight is whole inside its kept bounds, nothing past its blend and smooth between, and the blended ground is the site's own inside and the island's own past the blend, with no step anywhere.
using NUnit.Framework;
using UnityEngine;

public class SiteGroundTests
{
    static float Tilted(float x, float z) => 10f + 0.2f * x - 0.1f * z + 3f * Mathf.Sin(x / 17f) * Mathf.Cos(z / 23f);

    static SiteGround Made(float turn) => new(Tilted, new Vector2(100f, 50f), new Vector2(300f, 200f), 30f, 60f, new Vector2(-500f, 250f), turn);

    [Test]
    public void APlaceGoesToTheIslandAndBackAtAnyTurn()
    {
        foreach (float turn in new[] { 0f, 37f, -90f, 171.5f })
        {
            var site = Made(turn);
            for (float x = -200f; x <= 600f; x += 50f)
                for (float z = -200f; z <= 600f; z += 50f)
                {
                    var p = new Vector2(x, z);
                    Assert.That(Vector2.Distance(site.ToSite(site.ToIsland(p)), p), Is.LessThan(1e-3f), $"turn {turn} at {p}");
                    var way = new Vector2(Mathf.Cos(x), Mathf.Sin(z));
                    Assert.That(Vector2.Distance(site.SiteWay(site.IslandWay(way)), way), Is.LessThan(1e-5f));
                }
            Assert.That(Vector2.Distance(site.ToIsland(Vector2.zero), site.place), Is.LessThan(1e-4f), "the site's origin stands at its place");
        }
        var quarter = Made(90f);
        var east = quarter.ToIsland(new Vector2(10f, 0f)) - quarter.place;
        Assert.That(east.x, Is.EqualTo(0f).Within(1e-4f), "a turn of 90 degrees takes the site's east to the island's north");
        Assert.That(east.y, Is.EqualTo(10f).Within(1e-4f));
    }

    [Test]
    public void TheWeightIsWholeInsideNothingPastTheBlendAndSmoothBetween()
    {
        var site = Made(25f);
        Assert.That(site.Outside(new Vector2(200f, 120f)), Is.LessThan(0f));
        Assert.That(site.Outside(new Vector2(100f, 120f)), Is.EqualTo(0f).Within(1e-4f), "a straight edge");
        Assert.That(site.Outside(new Vector2(300f, 200f)), Is.EqualTo(30f * (Mathf.Sqrt(2f) - 1f)).Within(1e-3f), "a rounded corner");
        float last = 1f;
        for (float d = -20f; d <= 80f; d += 0.05f)
        {
            float w = SiteGround.WeightAt(d, site.blend);
            if (d <= 0f) Assert.That(w, Is.EqualTo(1f));
            if (d >= site.blend) Assert.That(w, Is.EqualTo(0f));
            Assert.That(w, Is.LessThanOrEqualTo(last), "falling outward");
            Assert.That(last - w, Is.LessThan(0.05f * 1.5f / site.blend + 1e-6f), "no jump: its slope at most one and a half over the blend");
            last = w;
        }
        Assert.That(SiteGround.WeightAt(1e-3f, site.blend), Is.EqualTo(1f).Within(1e-5f), "it leaves the kept ground level");
        Assert.That(SiteGround.WeightAt(site.blend - 1e-3f, site.blend), Is.EqualTo(0f).Within(1e-5f), "and meets the island's own level");
    }

    [Test]
    public void TheBlendedGroundIsTheSitesInsideTheIslandsPastTheBlendAndWithoutAStep()
    {
        var site = Made(-63f);
        float Own(Vector2 p) => -4f + 0.05f * p.x + 0.3f * Mathf.Sin(p.y / 40f);
        for (float x = -900f; x <= 400f; x += 3.7f)
            for (float z = -300f; z <= 900f; z += 3.7f)
            {
                var p = new Vector2(x, z);
                var s = site.ToSite(p);
                float h = site.Blended(p, Own);
                float d = site.Outside(s);
                if (d <= 0f) Assert.That(h, Is.EqualTo(Tilted(s.x, s.y)), $"exact inside at {p}");
                else if (d >= site.blend) Assert.That(h, Is.EqualTo(Own(p)), $"the island's own past the blend at {p}");
                else
                {
                    float a = Tilted(s.x, s.y), b = Own(p);
                    Assert.That(h, Is.InRange(Mathf.Min(a, b) - 1e-3f, Mathf.Max(a, b) + 1e-3f), $"between the two at {p}");
                }
                float step = Mathf.Abs(site.Blended(p + new Vector2(0.1f, 0f), Own) - h);
                Assert.That(step, Is.LessThan(1f), $"no step at {p}");
            }
    }

    [Test]
    public void ItsOutlineRunsRoundTheKeptBoundsAndTheBlendsOuterEdge()
    {
        var site = Made(12f);
        foreach (var p in site.Outline(2f)) Assert.That(site.Outside(site.ToSite(p)), Is.EqualTo(0f).Within(1e-2f));
        foreach (var p in site.Outline(2f, site.blend)) Assert.That(site.Outside(site.ToSite(p)), Is.EqualTo(site.blend).Within(1e-2f));
        Assert.That(site.Keeps(site.ToIsland(new Vector2(200f, 120f))), Is.True);
        Assert.That(site.Reaches(site.ToIsland(new Vector2(330f, 120f))), Is.True);
        Assert.That(site.Reaches(site.ToIsland(new Vector2(370f, 120f))), Is.False);
    }
}
