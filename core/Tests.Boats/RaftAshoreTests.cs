// A raft lost off an island (#1694, -left-safe): she comes back only when she is alone, afloat and far from everybody for a minute; and on every wild island of three worlds there is sand to find her on, dry, open and no steeper than she lies still on, on the side she went where that side has any.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class RaftAshoreTests
{
    [Test]
    public void SheComesBackOnlyWhenEverybodyIsAshoreAndSheIsFarOffForAMinute()
    {
        static float Took(bool alone, float from, float seconds, int broken = -1)
        {
            var r = new RaftAshore();
            for (int i = 0; i < seconds * 10f; i++)
                if (r.Step(alone && i != broken, from, 0.1f)) return i * 0.1f;
            return -1f;
        }
        Assert.AreEqual(RaftAshore.After, Took(true, 600f, 200f), 0.5f);
        Assert.AreEqual(-1f, Took(true, 400f, 200f), "in reach of a swim or in sight");
        Assert.AreEqual(-1f, Took(false, 600f, 200f), "held by her stone or a post, or the crew on another boat");
        Assert.AreEqual(40f + RaftAshore.After, Took(true, 600f, 200f, 400), 0.5f, "from when she was last alone");
    }

    [Test]
    public void EveryWildIslandHasSandToFindHerOn([Values(1, 2, 3)] int seed)
    {
        var plans = new List<IslandPlan>();
        IslandPlan.Near(seed, World.HomeCentre, 30000f, plans);
        plans = plans.Where(p => p.kind is IslandKind.High or IslandKind.Cay).ToList();
        Assert.Greater(plans.Count, 8);
        var none = new List<string>();
        int sameSide = 0, asked = 0;
        foreach (var plan in plans)
            for (int b = 0; b < 360; b += 90)
            {
                var went = IslandPlan.Compass(b);
                if (RaftAshore.Where(plan, plan.centre + went * 800f, BoatDesign.Raft.depth) is not { } lies)
                {
                    none.Add($"{plan.kind} at {plan.centre.x:0}, {plan.centre.y:0}");
                    break;
                }
                var at = new Vector2(lies.at.x, lies.at.z);
                Assert.That(plan.Height(at), Is.InRange(RaftAshore.High, 1.6f));
                Assert.Less(lies.slope, RaftAshore.SteepestBeach);
                Assert.AreEqual(1f, lies.inland.magnitude, 1e-3f);
                asked++;
                if (Vector2.Angle(at - plan.centre, went) < 91f) sameSide++;
                Assert.IsTrue(RaftAshore.Where(plan, plan.centre + went * 800f, BoatDesign.Raft.depth, p => (p - at).magnitude < RaftAshore.Clear) is not { } other || (new Vector2(other.at.x, other.at.z) - at).magnitude >= RaftAshore.Clear, "not on another boat");
            }
        TestContext.Out?.WriteLine($"seed {seed}: {plans.Count} islands, {sameSide} of {asked} on the side she went; none on {string.Join("; ", none)}");
        Assert.LessOrEqual(none.Count, plans.Count / 10);
        Assert.Greater(sameSide, asked / 2);
    }
}
