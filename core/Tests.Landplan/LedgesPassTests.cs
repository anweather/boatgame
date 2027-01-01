// The pass through broken ledges (699): some 40 m long and 4 to 8 m deep where it should be, its way clear for a body from end to end and climbed by steps, nobody held anywhere in it, its end not seen from its mouth, and the same from the same seed.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class LedgesPassTests
{
    static readonly LedgesPass pass = new(6991);

    [Test]
    public void ItsWayIsClearForABodyFromEndToEnd()
    {
        for (float s = -6f; s < 48f; s += 0.25f)
        {
            var at = pass.On(s);
            float g = pass.Steps.Height(at);
            for (float up = 0.45f; up < 1.9f; up += 0.2f) Assert.That(pass.In(new Vector3(at.x, g + up, at.y)), Is.GreaterThan(0.12f), $"{s} m in, {up} m up");
        }
    }

    [Test]
    public void ItIsDeepBetweenItsWallsAndClimbsByStepsToTheHighPlace()
    {
        foreach (float s in new[] { 4f, 10f, 16f, 22f })
        {
            var at = pass.On(s);
            var ahead = (pass.On(s + 0.5f) - pass.On(s - 0.5f)).normalized;
            foreach (int side in new[] { -1, 1 })
            {
                float top = Enumerable.Range(4, 20).Select(n => at + new Vector2(-ahead.y, ahead.x) * (side * n * 0.4f)).Max(p => Enumerable.Range(0, 60).Select(k => LedgesPass.Floor(s) + k * 0.2f).LastOrDefault(y => pass.In(new Vector3(p.x, y, p.y)) < 0f));
                Assert.That(top - LedgesPass.Floor(s), Is.InRange(3.6f, 9.5f), $"{s} m in, side {side}");
            }
        }
        Assert.That(LedgesPass.Floor(44f) - LedgesPass.Floor(0f), Is.GreaterThan(8f));
        Assert.That(pass.Steps.steps.Count, Is.InRange(35, 70));
    }

    [Test]
    public void OneDoesNotSeeItsEndFromItsMouth()
    {
        Vector2 from = pass.On(-2f), to = pass.On(40f);
        Vector3 eye = new(from.x, pass.Bare(from) + 1.65f, from.y), end = new(to.x, pass.Bare(to) + 1f, to.y);
        Assert.That(Enumerable.Range(1, 199).Any(k => pass.In(Vector3.Lerp(eye, end, k / 200f)) < 0f || Vector3.Lerp(eye, end, k / 200f).y < pass.Bare(new Vector2(Vector3.Lerp(eye, end, k / 200f).x, Vector3.Lerp(eye, end, k / 200f).z))));
    }

    [TestCase(6991)]
    [TestCase(11)]
    [TestCase(12)]
    public void NobodyIsHeldAnywhereInItOnTwoOfThreeGridsAFewCentimetresApart(int seed)
    {
        var here = seed == 6991 ? pass : new LedgesPass(seed);
        var grids = new[] { 0.06f, 0.09f, 0.133f }.Select(shifted => here.Walk(shifted).Held(here.Free)).ToList();
        var held = grids.SelectMany(one => one.Where(at => grids.Any(other => other != one && other.Any(p => (p - at).magnitude < 0.12f)))).ToList();
        Assert.That(held, Is.Empty, string.Join(" ", held.Take(12)));
    }

    [Test]
    public void TheSkinIsWholeAndTheSameFromTheSameSeed()
    {
        LedgesSkin Skin() => LedgesSkin.Of(pass.rock, new Vector3(-6f, -1f, 0f), new Vector3(6f, 10f, 12f), 0.3f, pass.Bare, _ => true).Lighted();
        LedgesSkin a = Skin(), b = Skin();
        Assert.That(a.verts, Is.EqualTo(b.verts));
        Assert.That(a.tris, Is.EqualTo(b.tris));
        Assert.That(a.tris.Count / 3, Is.GreaterThan(4000));
        Assert.That(a.verts.All(v => !float.IsNaN(v.x + v.y + v.z)) && a.told.All(c => c.a >= 0f && c.a <= 1f));
    }

    static readonly LedgesSpot whole = new() { at = new Vector2(140f, -60f), turn = 1.1f, level = 31f };

    static float Island(Vector2 at)
    {
        var p = whole.Local(at);
        float far = Mathf.Clamp01((new Vector2(p.x - 4f, p.y - 16f).magnitude - 60f) / 160f);
        return Mathf.Lerp(whole.level + pass.Bare(p), -20f, far * far * (3f - 2f * far)) + 0.6f * Mathf.Sin(at.x * 0.05f) * Mathf.Sin(at.y * 0.06f);
    }

    [Test]
    public void AHillThatClimbsAsItDoesIsFoundAndAFlatOneIsNot()
    {
        var spot = LedgesSpot.Of(pass, Island, 420f, _ => true);
        Assert.That(spot, Is.Not.Null);
        Assert.That((spot.at - whole.at).magnitude, Is.LessThan(20f));
        Assert.That(spot.off, Is.LessThan(LedgesSpot.MeanOff));
        Assert.That(LedgesSpot.Of(pass, Island, 420f, _ => true).at, Is.EqualTo(spot.at));
        Assert.That(LedgesSpot.Of(pass, _ => 20f, 300f, _ => true), Is.Null);
        Assert.That(LedgesSpot.Of(pass, Island, 420f, _ => false), Is.Null);
    }

    [Test]
    public void ItsGroundIsLedIntoTheIslandsWithNoStepAndLeavesTheRestAlone()
    {
        var there = whole.World(pass.On(10f));
        Assert.That((whole.Local(there) - pass.On(10f)).magnitude, Is.LessThan(1e-3f));
        Assert.That(whole.Meets(pass, there, -3f), Is.EqualTo(whole.level + pass.Ground(pass.On(10f))).Within(1e-3f));
        Assert.That(whole.Meets(pass, whole.at + new Vector2(120f, 40f), 7f), Is.EqualTo(7f));
        foreach (float s in new[] { -8f, 20f, 48f })
            for (float turn = 0f; turn < 6.28f; turn += 0.4f)
                for (float far = LedgesSpot.Within; far < LedgesSpot.Beyond + 3f; far += 0.5f)
                {
                    Vector2 p = pass.On(s) + new Vector2(Mathf.Cos(turn), Mathf.Sin(turn)) * far, q = p + new Vector2(0.1f, 0f);
                    Assert.That(Mathf.Abs(whole.Share(pass, whole.World(p)) - whole.Share(pass, whole.World(q))), Is.LessThan(0.02f));
                }
    }
}
