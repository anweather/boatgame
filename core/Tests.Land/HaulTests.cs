using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// Timber and resin from the forest island (B152, Haul) in the core and the Editor: a timber log beside every windfall, on the ground and clear of every trunk, the same every run; one drags it slowly, two lift it, a swimmer swims with it; the dragged end trails behind at the log's length; the tow line pulls only when taut; a resin tree gives its own lumps on the flax's list; the village's shore.
public class HaulTests
{
    static readonly int[] Seeds = { 1, 2, 3, 4, 5 };

    [Test]
    public void ATimberLogLiesBesideEveryWindfallClearOfTheTrunks()
    {
        foreach (int seed in Seeds)
        {
            var plan = IslandPlan.Forest(seed);
            var windfalls = ForestTrees.Windfalls(plan);
            var lying = Haul.Timber(plan, windfalls);
            Assert.AreEqual(windfalls.Count, lying.Count, $"seed {seed}");
            Assert.GreaterOrEqual(lying.Count, ForestTrees.FewestLogs, $"seed {seed}");
            var trees = ForestTrees.Place(plan);
            int n = plan.GridPoints(out float step);
            var drawn = new Dictionary<int, float>();
            foreach (var l in lying)
            {
                var half = l.along * (Haul.TimberLength * 0.5f);
                float lowest = float.MaxValue;
                for (int k = 0; k <= Haul.Samples; k++)
                {
                    var p = l.middle - half + half * (k * 2f / Haul.Samples);
                    var xz = new Vector2(p.x, p.z);
                    float ground = plan.DrawnAt(xz, n, step, drawn);
                    float off = p.y - Haul.TimberRadius - ground;
                    lowest = Mathf.Min(lowest, off);
                    Assert.Greater(ground, 1f, $"seed {seed}: on land");
                    Assert.Greater(off, -0.05f, $"seed {seed}: not into the ground");
                    Assert.Less(off, 0.8f, $"seed {seed}: not far over it");
                    foreach (var t in trees)
                    {
                        var a = new Vector2(t.foot.x, t.foot.z) + plan.centre;
                        var b = t.kind == ForestTrees.Kind.Windfall ? new Vector2(t.tip.x, t.tip.z) + plan.centre : a;
                        float d = FromSegment(xz, a, b);
                        Assert.Greater(d, t.Across * 0.5f + Haul.TimberRadius, $"seed {seed}: clear of a {t.kind}");
                    }
                }
                Assert.Less(lowest, 0.05f, $"seed {seed}: resting on the ground");
                TestContext.Out?.WriteLine($"seed {seed}: timber at ({l.middle.x:0.0}, {l.middle.y:0.0}, {l.middle.z:0.0}), {Mathf.Asin(l.along.y) * Mathf.Rad2Deg:0} deg down the slope");
            }
            var again = Haul.Timber(plan, ForestTrees.Windfalls(plan));
            for (int i = 0; i < lying.Count; i++) Assert.AreEqual(lying[i].middle, again[i].middle, "the same every run");
        }
    }

    static float FromSegment(Vector2 p, Vector2 a, Vector2 b)
    {
        var ab = b - a;
        float t = ab.sqrMagnitude > 1e-6f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude) : 0f;
        return (p - (a + ab * t)).magnitude;
    }

    [Test]
    public void OneDragsItSlowlyTwoLiftItAndASwimmerSwimsWithIt()
    {
        Assert.AreEqual(1f, Haul.Pace(0, false));
        Assert.AreEqual(Haul.Dragged, Haul.Pace(1, false));
        Assert.AreEqual(Haul.Lifted, Haul.Pace(2, false));
        Assert.AreEqual(Haul.SwumWith, Haul.Pace(1, true));
        Assert.Less(Haul.Pace(1, false), Haul.Pace(2, false));
        Assert.Less(Haul.Pace(2, false), 1f);
    }

    [Test]
    public void TheDraggedEndTrailsAtTheLogsLength()
    {
        var hands = new Vector3(3f, 1f, 2f);
        var far = Haul.Trail(hands, new Vector3(3f, 0.3f, -10f), Haul.TimberLength);
        Assert.AreEqual(Haul.TimberLength, (far - hands).magnitude, 1e-4f);
        Assert.Less(far.z, hands.z);
        Haul.Between(hands, far, Haul.TimberLength, out var middle, out var along);
        Assert.AreEqual(0f, (middle - (hands + far) * 0.5f).magnitude, 1e-4f);
        Assert.Greater(Vector3.Dot(along, far - hands), 0f);
        Assert.IsFalse(Haul.TooFar(hands, hands + Vector3.forward * Haul.TimberLength));
        Assert.IsTrue(Haul.TooFar(hands, hands + Vector3.forward * (Haul.TimberLength + Haul.ApartMost + 0.1f)));
    }

    [Test]
    public void TheTowLinePullsOnlyWhenTaut()
    {
        Assert.AreEqual(0f, Haul.LinePull(Haul.TowLine - 0.5f, 3f));
        Assert.AreEqual(0f, Haul.LinePull(Haul.TowLine + 0.1f, -10f));
        Assert.Greater(Haul.LinePull(Haul.TowLine + 0.2f, 0f), 0f);
        Assert.Greater(Haul.LinePull(Haul.TowLine + 0.4f, 0f), Haul.LinePull(Haul.TowLine + 0.2f, 0f));
        Assert.Greater(Haul.LinePull(Haul.TowLine + 0.2f, 1f), Haul.LinePull(Haul.TowLine + 0.2f, 0f));
    }

    [Test]
    public void AResinTreeGivesItsOwnLumps()
    {
        const int bundles = 4, stands = 12;
        Assert.IsFalse(Haul.IsResin(stands));
        Assert.IsTrue(Haul.IsResin(Haul.ResinStand(0)));
        Assert.AreEqual(Haul.ResinLumps, Haul.Lumps(Haul.ResinStand(7), bundles));
        Assert.AreEqual(bundles, Haul.Lumps(3, bundles));
    }

    [Test]
    public void TheVillagesShore()
    {
        var hearth = new Vector3(100f, 2f, 50f);
        Assert.IsTrue(Haul.AtTheVillage(new Vector3(140f, 0.8f, 50f), hearth, 0f));
        Assert.IsFalse(Haul.AtTheVillage(new Vector3(140f, 0.1f, 50f), hearth, 0f), "afloat");
        Assert.IsFalse(Haul.AtTheVillage(new Vector3(100f + Haul.VillageShore + 1f, 1f, 50f), hearth, 0f), "too far");
    }

    [Test]
    public void TheOneAheadWaitsForTheOneBehind()
    {
        Assert.AreEqual(1f, Haul.Waits(Haul.TimberLength + 2f, false));
        Assert.AreEqual(1f, Haul.Waits(Haul.TimberLength - 1f, true));
        Assert.Less(Haul.Waits(Haul.TimberLength + 1.5f, true), 1f);
        Assert.AreEqual(0.2f, Haul.Waits(Haul.TimberLength + Haul.ApartMost, true), 1e-4f);
    }

    [Test]
    public void ATowLinePullsTheBoatOnTheMachineThatRunsHerAndTheLogOnItsKeeper()
    {
        Assert.AreEqual((true, true), Haul.TowPulls(keeper: true, runsBoat: true), "the host towing with its own boat");
        Assert.AreEqual((true, false), Haul.TowPulls(keeper: true, runsBoat: false), "the host's copy of a friend's boat: the log alone");
        Assert.AreEqual((false, true), Haul.TowPulls(keeper: false, runsBoat: true), "a friend running her own boat feels the drag");
        Assert.AreEqual((false, false), Haul.TowPulls(keeper: false, runsBoat: false));
    }
}
