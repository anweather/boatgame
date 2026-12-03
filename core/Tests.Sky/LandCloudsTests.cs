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
}
