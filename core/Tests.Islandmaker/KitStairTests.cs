// A planned stair drawn as real stone flights (C137): each of the plan's flights as its drawn steps of KitStair.Rise, the steps' tops climbing to the flight's rise, a landing for each of the plan's; and the drawn ground cut under the flights (StairBed), so no tread lies under the ground as the grid draws it.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class KitStairTests
{
    const float Top = 23.5f, Foot = 12.3f, Grid = 3f;

    static CityStair Bank(out System.Func<Vector2, float> ground)
    {
        var street = new CityStreet { name = "Test Street", way = new Way { halfWidth = 3f } };
        street.way.points.Add(new Vector3(-20f, Top, 0f));
        street.way.points.Add(new Vector3(0f, Top, 0f));
        float slope = BoneKit.StairRiser / BoneKit.StairTread;
        ground = p => Mathf.Clamp(Top - (p.x - 0.5f) * slope * 0.9f + Mathf.Sin(p.y * 0.7f) * 0.3f, Foot, Top);
        return new CityStair { street = street, top = new Vector3(0f, Top, 0f), foot = new Vector3(22f, Foot, 0f) };
    }

    static List<float> Treads(KitRecipe r, KitStair stair) =>
        r.near.Where(s => r.parts[s.part] == KitPart.Stair && s.look == stair.tread && s.turn.Equals(Quaternion.identity)).Select(s => s.at.y + s.size.y * 0.5f).OrderBy(y => y).ToList();

    [Test]
    public void APlannedStairIsDrawnAsItsFlightsOfStepsAtTheirRiseWithItsLandings()
    {
        var t = Bank(out var ground);
        var w = TerraceFlights.Lay(t, ground);
        Assert.IsTrue(w.Fits, w.ToString());
        var stair = KitStair.Of("chalk");
        Assert.IsTrue(stair.cut, "chalk's stair is cut into the bank");
        Assert.Greater(w.flights.Count, 1, w.ToString());
        int drawn = 0;
        foreach (var f in w.flights)
        {
            var r = stair.Flight("chalk", f, 1, ground);
            var tops = Treads(r, stair);
            Assert.AreEqual(f.steps * KitStair.DrawnEachStep, tops.Count, "two drawn steps to each of the plan's");
            Assert.AreEqual(KitStair.Rise, tops[0], 1e-4f, "the first step a riser up");
            for (int k = 1; k < tops.Count; k++) Assert.AreEqual(KitStair.Rise, tops[k] - tops[k - 1], 1e-4f, "each step a riser over the one below");
            Assert.AreEqual(f.Rise, tops[tops.Count - 1], 1e-4f, "the top step at the flight's head");
            Assert.That(r.near.Where(s => r.parts[s.part] == KitPart.Wall).All(s => s.look == stair.body || s.look == stair.edge), "the cheeks of the kit's stone");
            drawn += tops.Count;
        }
        Assert.AreEqual(TerraceFlights.Steps(Top - Foot).Sum() * KitStair.DrawnEachStep, drawn);
        Assert.AreEqual(KitStair.Rise * 2f, BoneKit.StairRiser, 1e-6f);
        Assert.LessOrEqual(KitStair.Rise, 0.18f, "a walkable rise");
        foreach (var l in w.landings)
        {
            var r = stair.Landing("chalk", l, 1, ground);
            float floor = r.near.Where(s => r.parts[s.part] == KitPart.Floor).Max(s => s.at.y + s.size.y * 0.5f);
            Assert.AreEqual(BoneKit.LandingHigh, floor, 1e-4f, "its floor where the plan's landing is");
        }
        Assert.AreEqual(w.flights.Count, w.landings.Count, "a head landing and one between each two flights");
    }

    [Test]
    public void TheDrawnGroundIsCutUnderEveryTread()
    {
        var t = Bank(out var ground);
        var w = TerraceFlights.Lay(t, ground);
        var beds = new StreetBeds();
        foreach (var f in w.flights) beds.AddStair(StairBed.Of(f));
        foreach (var l in w.landings) beds.AddStair(StairBed.Of(l));
        float Drawn(int i, int j)
        {
            var p = new Vector2(i * Grid, j * Grid);
            return beds.Drawn(p, ground(p), Grid);
        }
        float Grided(Vector2 p)
        {
            float fx = p.x / Grid, fy = p.y / Grid;
            int i = Mathf.FloorToInt(fx), j = Mathf.FloorToInt(fy);
            return IslandPlan.Between(Drawn(i, j), Drawn(i + 1, j), Drawn(i, j + 1), Drawn(i + 1, j + 1), fx - i, fy - j);
        }
        int treads = 0, covered = 0;
        float worst = float.MinValue;
        foreach (var f in w.flights)
        {
            int n = f.steps * KitStair.DrawnEachStep;
            for (int k = 0; k < n; k++)
            {
                float top = f.y0 + (k + 1) * KitStair.Rise, z0 = (k - 0.5f) * KitStair.Going, z1 = (k + 0.5f) * KitStair.Going;
                bool under = false;
                for (float x = KitStair.Cheek; x <= KitStair.Wide - KitStair.Cheek + 1e-3f; x += 0.1f)
                    for (float z = z0; z <= z1 + 1e-3f; z += 0.05f)
                    {
                        var q = f.Corner + f.Turn * new Vector3(x, 0f, z);
                        float g = Grided(new Vector2(q.x, q.z));
                        worst = Mathf.Max(worst, g - top);
                        if (g > top + 1e-3f) under = true;
                    }
                treads++;
                if (under) covered++;
            }
        }
        Assert.AreEqual(0, covered, $"{covered} of {treads} treads under the drawn ground, the worst {worst:0.00} m");
        Assert.Less(worst, 0f, "every tread over the drawn ground");
    }

    [Test]
    public void AFlightsStepsLieCloseWithNoGapUnderfootAndACheekEitherSide()
    {
        var t = Bank(out var ground);
        var w = TerraceFlights.Lay(t, ground);
        var stair = KitStair.Of("chalk");
        foreach (var f in w.flights)
        {
            var r = stair.Flight("chalk", f, 1, ground);
            float Over(float x, float z)
            {
                float top = float.NegativeInfinity;
                foreach (var s in r.near)
                {
                    s.Bounds(out var lo, out var hi);
                    if (s.turn.Equals(Quaternion.identity) && x >= lo.x && x <= hi.x && z >= lo.z && z <= hi.z) top = Mathf.Max(top, hi.y);
                }
                return top;
            }
            float last = 0f;
            for (float z = 0f; z <= f.Run; z += 0.05f)
            {
                float foot = Over(KitStair.Wide * 0.5f, z);
                Assert.That(foot, Is.InRange(last - 1e-4f, last + KitStair.Rise + 1e-3f), $"a gap or a double step {z:0.00} m up the flight");
                Assert.That(foot, Is.EqualTo(z / f.Run * f.Rise).Within(KitStair.Rise * 1.6f), $"off its slope {z:0.00} m up");
                foreach (float side in new[] { 0.1f, KitStair.Wide - 0.1f }) Assert.That(Over(side, z), Is.GreaterThan(foot + 0.3f), $"no cheek {z:0.00} m up at {side:0.0}");
                last = foot;
            }
        }
    }

    [Test]
    public void AFlightEndingOverLowerGroundHasARampDownToItGentleEnoughToWalk()
    {
        var flight = new TerraceFlights.Flight { headAt = new Vector2(-5f, 0f), footAt = Vector2.zero, y0 = 10f, steps = 9, foot = true };
        foreach (float drop in new[] { 0.6f, 1.5f, 3f })
        {
            var ramp = KitStair.FootRamp(flight, _ => 10f - drop);
            Assert.That(ramp.HasValue, $"{drop} m left to jump");
            var (from, to) = ramp.Value;
            Assert.That(from.y, Is.EqualTo(-drop).Within(1e-3f), "down to the ground");
            Assert.That(to.y, Is.EqualTo(0f), "from the foot of the flight");
            Assert.That((to.y - from.y) / (to.z - from.z), Is.InRange(0f, KitStair.RampSlope + 0.35f), $"a ramp too steep for {drop} m");
        }
        Assert.That(KitStair.FootRamp(flight, _ => 10f).HasValue, Is.False, "none where it ends on the ground");
        flight.foot = false;
        Assert.That(KitStair.FootRamp(flight, _ => 8f).HasValue, Is.False, "only the last flight has one");
    }
}
