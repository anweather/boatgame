using NUnit.Framework;
using UnityEngine;

// A new game lets its player go once the cay is solid, with home still being made behind its far shape (#1708, StartHold): however straight a player swims or sails for home from the first second, home has had a minute and more before there is a bottom to stand on or run aground on.
public class HomeIsFarTests
{
    const float SwimmingHard = 2.5f, FasterThanAnyRaft = 8f, Depth = 3f, LongestMaking = 60f, Step = 4f;

    static float ToHomesBottom(IslandPlan home, Vector2 from)
    {
        float nearest = float.MaxValue;
        for (float x = -home.half; x <= home.half; x += Step)
            for (float z = -home.half; z <= home.half; z += Step)
            {
                var at = home.centre + new Vector2(x, z);
                float off = (at - from).magnitude;
                if (off < nearest && home.Height(at) > -Depth) nearest = off;
            }
        return nearest;
    }

    [Test]
    public void NobodyIsAtHomeBeforeItStands([Values(1, 2, 7)] int seed)
    {
        var world = new IslandWorld(new IslandOptions(cayMade: true));
        IslandPlan home = world.Home(seed), cay = world.Wreck(seed);
        float swims = ToHomesBottom(home, cay.village), sails = ToHomesBottom(home, cay.dockFrom);
        TestContext.Out?.WriteLine($"seed {seed}: {swims:0} m to swim, {sails:0} m to sail");
        Assert.Greater(swims / SwimmingHard, 2f * LongestMaking);
        Assert.Greater(sails / FasterThanAnyRaft, LongestMaking);
    }
}
