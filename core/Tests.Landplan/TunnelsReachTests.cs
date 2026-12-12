// The reef tunnels' quick test (C174): wherever a tunnel changes the ground, IslandPlan.TunnelsMayReach says it may, on today's home island, the grown one and a far island with a reef, so the reef's roofs can skip a patch no tunnel reaches.
using NUnit.Framework;
using UnityEngine;

public class TunnelsReachTests
{
    [Test]
    public void NoPlaceATunnelCutsIsMissed()
    {
        foreach (int seed in new[] { 1, 6, 13 })
            foreach (var plan in new[] { IslandPlan.MakeHome(seed), IslandPlan.MakeGrownHome(seed) })
            {
                var old = plan.Grown != null ? plan.Grown.old : plan;
                int cut = 0, reached = 0, places = 0;
                for (int b = 0; b < 720; b++)
                {
                    float a = b * Mathf.PI / 360f;
                    var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                    for (float r = old.reefAt * 0.6f; r < old.reefAt * 1.5f; r += 3f)
                    {
                        var xz = old.centre + way * r;
                        places++;
                        bool may = plan.TunnelsMayReach(xz);
                        if (may) reached++;
                        if (plan.Shape(xz, out _, out _, out _, true) == plan.Shape(xz, out _, out _, out _, false)) continue;
                        cut++;
                        Assert.IsTrue(may, $"seed {seed} {(plan.Grown != null ? "grown" : "today's")}: a tunnel cuts at {xz} and the quick test missed it");
                    }
                }
                TestContext.Out?.WriteLine($"TUNNELS seed {seed} {(plan.Grown != null ? "grown" : "today's")}: {cut} places cut, {reached} of {places} may be reached");
                Assert.Greater(cut, 0, $"seed {seed}: some tunnel was found");
                Assert.Less(reached, places / 4, $"seed {seed}: the quick test lets most places go");
            }
    }
}
