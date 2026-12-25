// The islands' own clouds as the view moves (F37, Sky.LandCloudsNearest): the four nearest within 24 km are drawn, each fading in over its last 6 km to the edge, and flown past a field of islands no island's cloud grows or shrinks by much in a step, as it did when one came into the four nearest within 16 km at once.
using NUnit.Framework;
using UnityEngine;

public class LandCloudsTests
{
    static float ShareOf(float[] apart, int island)
    {
        var nearest = new int[Sky.LandCloudsDrawn + 1];
        var share = new float[Sky.LandCloudsDrawn];
        int drawn = Sky.LandCloudsNearest(apart, apart.Length, nearest, share);
        for (int k = 0; k < drawn; k++)
            if (nearest[k] == island) return share[k];
        return 0f;
    }

    [Test]
    public void ALoneIslandsCloudFadesInOverTheLastSixKilometres()
    {
        Assert.That(ShareOf(new[] { 10000f }, 0), Is.EqualTo(1f));
        Assert.That(ShareOf(new[] { 18000f }, 0), Is.EqualTo(1f));
        Assert.That(ShareOf(new[] { 21000f }, 0), Is.EqualTo(0.5f).Within(1e-4f));
        Assert.That(ShareOf(new[] { 24000f }, 0), Is.EqualTo(0f));
        Assert.That(ShareOf(new[] { 30000f }, 0), Is.EqualTo(0f));
    }

    [Test]
    public void TheFourNearestAreDrawnAndTheFourthFadesAsTheFifthComesLevel()
    {
        var apart = new[] { 9000f, 3000f, 15000f, 5000f, 12000f, 14000f };
        var nearest = new int[Sky.LandCloudsDrawn + 1];
        var share = new float[Sky.LandCloudsDrawn];
        Assert.That(Sky.LandCloudsNearest(apart, apart.Length, nearest, share), Is.EqualTo(4));
        Assert.That(nearest[..4], Is.EqualTo(new[] { 1, 3, 0, 4 }));
        Assert.That(share[0], Is.EqualTo(1f));
        Assert.That(share[3], Is.EqualTo(Mathf.SmoothStep(0f, 1f, 2000f / Sky.LandCloudsFade)).Within(1e-5f));
        apart[5] = 12000f;
        Assert.That(ShareOf(apart, 4), Is.EqualTo(0f));
    }

    [Test]
    public void FlownPastAFieldOfIslandsNoCloudStepsInAFrame()
    {
        var islands = new Vector2[40];
        for (int i = 0; i < islands.Length; i++) islands[i] = new Vector2((i * 7919 % 97) * 1000f - 48000f, (i * 104729 % 89) * 1000f - 44000f);
        var apart = new float[islands.Length];
        var before = new float[islands.Length];
        float worst = 0f;
        for (int step = 0; step <= 20000; step++)
        {
            var eye = new Vector2(-60000f + step * 6f, step * 1.5f - 10000f);
            for (int i = 0; i < islands.Length; i++) apart[i] = (islands[i] - eye).magnitude;
            for (int i = 0; i < islands.Length; i++)
            {
                float now = ShareOf(apart, i);
                if (step > 0) worst = Mathf.Max(worst, Mathf.Abs(now - before[i]));
                before[i] = now;
            }
        }
        Assert.That(worst, Is.LessThan(0.01f), "the most an island's cloud changed in a 6 m step (a frame at 360 m/s)");
    }

    static LandCloud Over(int seed, float radius, float highest) => LandCloud.Of(seed, radius, highest, 0.75f, 1400f);

    [Test]
    public void ASmallFlatIslandHasNoCloudAndAGreatOneTheGreatest()
    {
        for (int seed = 1; seed < 40; seed++)
        {
            Assert.IsFalse(Over(seed, 60f, 4f).Any, "a tiny flat one");
            Assert.IsFalse(Over(seed, 200f, 12f).Any, "a cay");
            Assert.IsFalse(Over(seed, 30f, 32f).Any, "a rock the air goes round");
            LandCloud hill = Over(seed, 150f, 60f), great = Over(seed, 900f, 220f), warm = Over(seed, 600f, 12f);
            Assert.IsTrue(hill.Any && great.Any && warm.Any, "land high enough, or wide enough, has its sign");
            Assert.Less(hill.reach, 360f, "a small hill's cloud is a small one");
            Assert.Greater(great.reach, hill.reach * 1.9f);
            Assert.Greater(great.tops, hill.tops * 1.2f);
            foreach (var (cloud, radius) in new[] { (hill, 150f), (great, 900f), (warm, 600f), (Over(seed, 90f, 90f), 90f) })
            {
                if (cloud.Any) Assert.Less(cloud.reach * LandCloud.SeenWide, 2f * radius, "no wider than its island");
            }
            Assert.Less(hill.aside.magnitude, 150f, "it stands over its island");
        }
    }

    [Test]
    public void NoTwoOfTheIslandsCloudsAreAlike()
    {
        IslandPlan.Home(1);
        var all = new System.Collections.Generic.List<IslandSeen>();
        IslandsSeen.Near(1, Vector2.zero, 60000f, all);
        int islands = all.Count;
        var small = all.FindAll(i => i.radius < 200f && LandCloud.HighestOf(i) < 25f || i.radius < 60f);
        var clouds = new System.Collections.Generic.List<LandCloud>();
        var met = new System.Collections.Generic.HashSet<int>();
        all.RemoveAll(i => !met.Add(i.seed));
        LandCloud.Over(all, clouds, 0.75f, 1400f);
        TestContext.Out.WriteLine($"{islands} islands within 60 km, {small.Count} small and flat, {clouds.Count} with a cloud of their own");
        for (int i = 0; i < clouds.Count; i++) TestContext.Out.WriteLine($"{all[i].kind}, {LandCloud.RadiusOf(all[i]):0} m round, {LandCloud.HighestOf(all[i]):0} m high: a cloud {clouds[i].reach:0} m out, {clouds[i].tops:0.00} high");
        Assert.Greater(clouds.Count, 3, "land still has its sign");
        Assert.Less(clouds.Count, islands);
        foreach (var s in small) Assert.IsFalse(all.Exists(i => i.seed == s.seed));
        for (int i = 0; i < clouds.Count; i++)
            for (int j = 0; j < i; j++) Assert.Greater(Mathf.Abs(clouds[i].reach - clouds[j].reach) / 1400f + Mathf.Abs(clouds[i].tops - clouds[j].tops) + (clouds[i].aside - clouds[j].aside).magnitude / 300f, 0.005f);
    }
}
