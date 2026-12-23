using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// Sharks hunt (#1617), over experiment #1322's 167 islands of three worlds: every shark whose island has bait strikes at its own school and the jacks strike as before; waiting or striking it keeps off the island's real bed and in the water; how often it is up at the surface and the longest wait for it; and the same shark for whoever looks, from wherever.
public class SharkTests
{
    static List<(int world, IslandPlan plan)> islands;

    [OneTimeSetUp]
    public void FindTheIslands()
    {
        islands = new List<(int, IslandPlan)>();
        var had = new HashSet<(int, int)>();
        var found = new List<IslandPlan>();
        foreach (int world in new[] { 1, 2, 3 })
            for (int i = -3; i <= 3; i++)
                for (int j = -3; j <= 3; j++)
                {
                    IslandPlan.Near(world, new Vector2(i * 8000f, j * 8000f), 5700f, found);
                    foreach (var plan in found)
                        if (had.Add((world, plan.seed))) islands.Add((world, plan));
                }
    }

    static IEnumerable<(int world, IslandPlan plan, List<Shoal> all, Shoal shark)> Sharks()
    {
        foreach (var (world, plan) in islands)
        {
            var all = Shoal.Of(plan);
            var shark = all.Find(s => s.kind == FishKind.Shark);
            if (shark != null) yield return (world, plan, all, shark);
        }
    }

    static bool EverStrikes(int world, Shoal hunter)
    {
        var near = new List<Shoal>();
        Shoal.Near(world, new Vector2(hunter.home.x, hunter.home.z), 70f, near, new List<IslandPlan>());
        for (double t = 0; t < 240; t++)
            if (hunter.Striking(t, near, out _, out _)) return true;
        return false;
    }

    [Test]
    public void EverySharkWithBaitStrikesAndTheJacksStillDo()
    {
        int sharks = 0, strike = 0, packs = 0, packsStrike = 0;
        foreach (var (world, plan) in islands)
        {
            var all = Shoal.Of(plan);
            foreach (var s in all.Where(s => s.kind == FishKind.Jack))
            {
                packs++;
                if (EverStrikes(world, s)) packsStrike++;
            }
            var shark = all.Find(s => s.kind == FishKind.Shark);
            if (shark == null || !all.Exists(s => s.kind == FishKind.Bait)) continue;
            sharks++;
            if (EverStrikes(world, shark)) strike++;
            var off = shark.home - shark.bait.home;
            Assert.AreEqual(SharkPlace.Beside, new Vector2(off.x, off.z).magnitude, 0.1f);
            Assert.Contains(shark.bait, all);
        }
        TestContext.Out?.WriteLine($"{islands.Count} islands: {strike} of {sharks} sharks strike, {packsStrike} of {packs} packs of jacks");
        Assert.Greater(sharks, 50);
        Assert.AreEqual(sharks, strike);
        Assert.AreEqual(packs, packsStrike);
    }

    [Test]
    public void ASharkKeepsOffTheBedAndInTheWater()
    {
        float least = float.MaxValue;
        int whole = 0, sharks = 0;
        foreach (var (_, plan, all, shark) in Sharks())
        {
            sharks++;
            if (shark.runsTo >= 1f) whole++;
            Assert.Less(shark.bed, shark.home.y - SharkPlace.Clear, $"island {plan.seed}: deep enough where it waits");
            Assert.Greater(shark.runsTo, 0f, $"island {plan.seed}");
            for (double t = 0; t < 7200; t += 2.0)
            {
                var at = shark.PackMiddle(t, all);
                Assert.Less(at.y, -0.5f);
                least = Mathf.Min(least, at.y - plan.Height(new Vector2(at.x, at.z)));
            }
        }
        TestContext.Out?.WriteLine($"{sharks} sharks over two hours: {least:0.0} m over the bed at the least; {whole} run right through their bait, the others turn back before the shallows");
        Assert.Greater(least, 0.3f);
    }

    [Test]
    public void ASharkIsUpAboutAQuarterOfTheTime()
    {
        var shares = new List<float>();
        var shows = new List<float>();
        var waits = new List<int>();
        foreach (var (_, _, all, shark) in Sharks())
        {
            int up = 0, times = 0, wait = 0, longest = 0;
            bool was = false;
            for (int t = 0; t < 3600; t++)
            {
                bool now = shark.Up(t, all);
                if (now)
                {
                    up++;
                    wait = 0;
                    if (!was) times++;
                }
                else longest = Mathf.Max(longest, ++wait);
                if (shark.Striking(t, all, out float through, out _)) Assert.AreEqual(through < 0.5f, now, "up on the run in, down on the way back");
                was = now;
            }
            shares.Add(up / 3600f);
            shows.Add(times / 6f);
            waits.Add(longest);
        }
        shares.Sort();
        shows.Sort();
        waits.Sort();
        TestContext.Out?.WriteLine($"up {shares[shares.Count / 2]:P0} of the time ({shares[0]:P0} to {shares[^1]:P0}), {shows[shows.Count / 2]:0.0} times in ten minutes, the longest wait in an hour {waits[waits.Count / 2]} s (worst {waits[^1]} s)");
        Assert.That(shares[shares.Count / 2], Is.InRange(0.2f, 0.3f));
        Assert.That(shares[0], Is.GreaterThan(0.1f));
        Assert.That(shares[^1], Is.LessThan(0.45f));
        Assert.That(shows[shows.Count / 2], Is.InRange(6.5f, 8.5f));
        Assert.LessOrEqual(waits[^1], 155);
    }

    [Test]
    public void TheSameSharkForWhoeverLooksFromWherever()
    {
        var (world, _, all, shark) = Sharks().First();
        var again = Shoal.Of(IslandAgain(world, shark)).Find(s => s.kind == FishKind.Shark);
        Assert.AreEqual(shark.home, again.home);
        Assert.AreEqual(shark.runsTo, again.runsTo);
        var alone = new List<Shoal> { shark };
        for (double t = 0; t < 900; t += 3.0)
        {
            Assert.AreEqual(shark.PackMiddle(t, all), again.PackMiddle(t, alone), "it knows its bait though the school is out of the looker's reach");
            Assert.AreEqual(shark.Up(t, all), again.Up(t, alone));
        }
    }

    static IslandPlan IslandAgain(int world, Shoal shark)
    {
        var fresh = new List<IslandPlan>();
        var was = IslandWorld.Use(new IslandWorld(IslandWorld.Current.Options));
        try { IslandPlan.Near(world, new Vector2(shark.home.x, shark.home.z), 400f, fresh); }
        finally { IslandWorld.Use(was); }
        return fresh.Find(p => p.seed * 31 + 200 == shark.seed);
    }
}
