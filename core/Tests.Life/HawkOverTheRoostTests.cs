// The home island's hawk (#1589), on the grown home and on today's, seeds 1 to 20: it circles in sight of the roost it hunts and over the ground, its body, flown after its plan as Birds flies it, comes down on the roost at every stoop, and the roost goes up as it stoops and not otherwise.
using System.Collections.Generic;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

public class HawkOverTheRoostTests
{
    const int Seeds = 20, Stoops = 3;
    const float Noon = 12f, InSight = 200f, DownOnIt = 30f, OverTheGround = 20f, Settles = 23f, Frame = 1f / 60f;

    static readonly Dictionary<(int, bool), (Colony hawks, Colony roost)> known = new();

    static (Colony hawks, Colony roost) Home(int seed, bool grown)
    {
        lock (known)
            if (known.TryGetValue((seed, grown), out var kept)) return kept;
        var found = Found(seed, grown);
        lock (known) return known[(seed, grown)] = found;
    }

    static (Colony hawks, Colony roost) Found(int seed, bool grown)
    {
        var all = new List<Colony>();
        Colony.Of(grown ? IslandPlan.MakeGrownHome(seed) : IslandPlan.MakeHome(seed), all);
        var hawks = all.Find(c => c.kind.hunter);
        return (hawks, hawks.quarry);
    }

    static Vector2 Flat(Vector3 at) => new(at.x, at.z);

    static float SinceItsStoop(Colony hawks, int hawk, double clock) => (float)((clock + hawk * (double)hawks.Hunt / hawks.count) % hawks.Hunt);

    [Test]
    public void ItCirclesInSightOfTheRoostAndOverTheGround([Values(true, false)] bool grown)
    {
        float furthest = 0f, lowest = float.MaxValue;
        var gate = new object();
        Parallel.For(1, Seeds + 1, seed =>
        {
            var (hawks, roost) = Home(seed, grown);
            for (int hawk = 0; hawk < hawks.count; hawk++)
                for (double clock = 0.0; clock < 120.0; clock += 1.0)
                {
                    var at = hawks.At(hawk, Noon, clock, 0f).at;
                    float far = (at - roost.roost).magnitude, over = at.y - hawks.island.Height(Flat(at));
                    lock (gate)
                    {
                        furthest = Mathf.Max(furthest, far);
                        if (SinceItsStoop(hawks, hawk, clock) >= 9f) lowest = Mathf.Min(lowest, over);
                    }
                }
        });
        TestContext.Out?.WriteLine($"at most {furthest:0} m from the roost, circling at least {lowest:0} m over the ground");
        Assert.That(furthest, Is.LessThan(InSight));
        Assert.That(lowest, Is.GreaterThan(OverTheGround));
    }

    [Test]
    public void ItsBodyComesDownOnTheRoostAtEveryStoop([Values(true, false)] bool grown)
    {
        float worst = 0f, ground = float.MaxValue;
        var gate = new object();
        Parallel.For(1, Seeds + 1, seed =>
        {
            var (hawks, roost) = Home(seed, grown);
            for (int hawk = 0; hawk < hawks.count; hawk++)
                for (int q = 1; q <= Stoops; q++)
                {
                    double stoop = (q - hawk / (double)hawks.count) * hawks.Hunt;
                    var at = hawks.At(hawk, Noon, stoop - 20.0, 0f).at;
                    var speed = Vector3.zero;
                    float nearest = float.MaxValue, over = float.MaxValue;
                    for (double clock = stoop - 20.0; clock < stoop + Settles; clock += Frame)
                    {
                        var plan = hawks.At(hawk, Noon, clock, 0f);
                        float fastest = hawks.kind.speed * (plan.doing == BirdDoing.Stooping ? 2.6f : 1.5f);
                        speed += (Vector3.ClampMagnitude((plan.at - at) * 0.9f, fastest) - speed) * (2.4f * Frame);
                        at += speed * Frame;
                        nearest = Mathf.Min(nearest, (at - roost.roost).magnitude);
                        over = Mathf.Min(over, at.y - hawks.island.Height(Flat(at)));
                    }
                    lock (gate)
                    {
                        worst = Mathf.Max(worst, nearest);
                        ground = Mathf.Min(ground, over);
                    }
                }
        });
        TestContext.Out?.WriteLine($"at the worst stoop its body comes within {worst:0} m of the roost; never nearer the ground than {ground:0.0} m");
        Assert.That(worst, Is.LessThan(DownOnIt));
        if (grown) Assert.That(ground, Is.GreaterThan(0f));
    }

    [Test]
    public void TheRoostGoesUpAsItStoopsAndNotOtherwise([Values(true, false)] bool grown)
    {
        Parallel.For(1, Seeds + 1, seed =>
        {
            var (hawks, roost) = Home(seed, grown);
            for (double clock = 0.0; clock < hawks.Hunt; clock += 0.5)
            {
                float since = float.MaxValue;
                bool stooping = false;
                for (int hawk = 0; hawk < hawks.count; hawk++)
                {
                    since = Mathf.Min(since, SinceItsStoop(hawks, hawk, clock));
                    stooping |= hawks.At(hawk, Noon, clock, 0f).doing == BirdDoing.Stooping;
                }
                float alarm = roost.Now(Noon, clock, 0f).alarm;
                if (stooping) Assert.That(alarm, Is.GreaterThan(0f), $"seed {seed}, {since:0.0} s into a stoop");
                if (since > Settles) Assert.That(alarm, Is.Zero, $"seed {seed}, {since:0.0} s after a stoop");
            }
        });
    }
}
