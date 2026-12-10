// The land and sea breeze round the grown home island (C154): it is measured from the island's real shore, so off its west end, its flanks and its village point the shore is where the ground meets the sea, the summit is deep inland, and today's home keeps its disc.
using NUnit.Framework;
using UnityEngine;

public class GrownHomeBreezeTests
{
    [Test]
    public void TheBreezeBlowsFromTheRealShore()
    {
        foreach (int seed in new[] { 1, 6 })
        {
            var p = IslandPlan.MakeGrownHome(seed);
            var e = p.Extent;
            for (int k = 0; k < 16; k++)
            {
                float a = k * Mathf.PI / 8f;
                var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                float shore = 0f;
                for (float r = 0f; r < 2000f; r += 4f)
                    if (p.Height(e.centre + way * r) > 0f) shore = r;
                var off = e.centre + way * (shore + 400f);
                float from = LandAndSeaBreeze.FromShore(p, off);
                TestContext.Out?.WriteLine($"BREEZE seed {seed} toward {a * Mathf.Rad2Deg:0}: the shore {shore:0} m out, 400 m beyond it the breeze counts {from:0} m from shore");
                Assert.That(from, Is.InRange(150f, 650f), $"seed {seed}: 400 m off the real shore toward {a * Mathf.Rad2Deg:0}");
            }
            Assert.Less(LandAndSeaBreeze.FromShore(p, p.Grown.HighestAt), -300f, $"seed {seed}: the summit deep inland");
            Assert.That(LandAndSeaBreeze.FromShore(p, p.DockHead), Is.InRange(-200f, 200f), $"seed {seed}: the dock by the shore");
            var today = IslandPlan.MakeHome(seed);
            Assert.AreEqual(today.radius, LandAndSeaBreeze.ShoreRadius(today), 0f, "today's home as it was");
            Assert.AreEqual((today.DockHead - today.centre).magnitude - today.radius, LandAndSeaBreeze.FromShore(today, today.DockHead), 1e-3f, "today's home a disc");
        }
    }
}
