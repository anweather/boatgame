using NUnit.Framework;
using UnityEngine;

// The long blue cloth on the mountain's Lip (ClothHung): in a calm it hangs down in folds, a wind leans it out its own way and it never stands still, one against the rock presses it back, it is as long as it is in any wind, and a torn hem is shorter and stays torn.
public class ClothHungTests
{
    const float Wide = 2.4f, Long = 15f;

    static Vector3[] At(Vector2 wind, float seconds, int tears = 0)
    {
        var p = new Vector3[ClothHung.Rows * ClothHung.Columns];
        ClothHung.Lay(p, Wide, Long, wind, 0.3f, seconds, tears);
        return p;
    }

    static Vector3 Hem(Vector3[] p, int i = 4) => p[ClothHung.Down * ClothHung.Columns + i];

    [Test]
    public void InACalmItHangsInFolds()
    {
        var p = At(Vector2.zero, 3f);
        Assert.Less(Hem(p).y, -14.5f);
        float least = 9f, most = -9f;
        for (int i = 0; i <= ClothHung.Across; i++) (least, most) = (Mathf.Min(least, Hem(p, i).z), Mathf.Max(most, Hem(p, i).z));
        Assert.Greater(most - least, 0.15f);
    }

    [Test]
    public void AWindLeansItOutAndItIsNeverStill()
    {
        float last = 0f;
        foreach (float speed in new[] { 4f, 8f, 14f, 22f })
        {
            float far = 0f, moved = 0f;
            for (int k = 0; k < 40; k++)
            {
                var p = At(new Vector2(0f, speed), k * 0.1f);
                far += Hem(p).z / 40f;
                moved = Mathf.Max(moved, (Hem(At(new Vector2(0f, speed), k * 0.1f + 0.1f)) - Hem(p)).magnitude);
            }
            Assert.Greater(far, last, $"{speed}");
            Assert.Greater(moved, 0.04f, $"{speed}");
            Assert.Less(moved, 4f, $"{speed}: a beat and not a jump");
            last = far;
        }
        Assert.Greater(last, 11f, "a gale stands it nearly flat out");
    }

    [Test]
    public void AgainstTheRockItIsPressedBackAndNotThroughIt()
    {
        for (float s = 0f; s < 6f; s += 0.3f)
            foreach (var p in At(new Vector2(0f, -20f), s)) Assert.Greater(p.z, -3.5f);
    }

    [Test]
    public void ItIsAsLongAsItIsInAnyWind()
    {
        foreach (float speed in new[] { 0f, 6f, 20f })
        {
            var p = At(new Vector2(speed * 0.6f, speed * 0.8f), 7f);
            float along = 0f;
            for (int j = 1; j <= ClothHung.Down; j++) along += (p[j * ClothHung.Columns + 4] - p[(j - 1) * ClothHung.Columns + 4]).magnitude;
            Assert.AreEqual(Long, along, 0.6f, $"{speed}");
        }
    }

    [Test]
    public void EachGaleTearsTheHemAndNoMoreThanThree()
    {
        float Whole(int tears)
        {
            float sum = 0f;
            for (int i = 0; i <= ClothHung.Across; i++) sum += ClothHung.Hem(i, tears);
            return sum;
        }
        Assert.AreEqual(ClothHung.Columns, Whole(0), 1e-4f);
        for (int t = 1; t <= ClothHung.MostTears; t++) Assert.Less(Whole(t), Whole(t - 1));
        for (int i = 0; i <= ClothHung.Across; i++) Assert.Greater(ClothHung.Hem(i, 3), 0.75f);
    }
}
