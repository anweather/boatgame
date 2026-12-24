using NUnit.Framework;
using UnityEngine;

// Whether all an eye sees lies within a distance (PictureEnds): held against looks walked along over an uneven ground, never saying yes where one goes farther, and saying yes looking down at a beach.
public class PictureEndsTests
{
    const int N = 81;
    const float Step = 3f, Half = 120f;

    static float Uneven(float x, float z) => 2f + 1.5f * Mathf.Sin(x * 0.11f) * Mathf.Cos(z * 0.07f) + 0.04f * x;

    static HillGround Ground(System.Func<float, float, float> high, System.Func<int, int, bool> hole = null)
    {
        var heights = new float[N * N];
        for (int k = 0; k < heights.Length; k++) heights[k] = high(k % N * Step - Half, k / N * Step - Half);
        return new HillGround(heights, N, Step, Half, hole);
    }

    static PictureEnds Looking(float yaw, float pitch, out Quaternion turn, out Vector2 tan)
    {
        turn = Quaternion.Euler(-pitch, yaw, 0f);
        float tall = Mathf.Tan(30f * Mathf.Deg2Rad);
        tan = new Vector2(tall * 16f / 9f, tall);
        var seen = new PictureEnds();
        seen.Look(turn * Vector3.right, turn * Vector3.up, turn * Vector3.forward, tan);
        return seen;
    }

    [Test]
    public void YesOnlyWhereEveryLookMeetsTheGroundBeforeIt()
    {
        var ground = Ground(Uneven);
        int yes = 0;
        for (int place = 0; place < 40; place++)
            for (int pitch = -90; pitch <= -20; pitch += 5)
            {
                float x = place * 37 % 81 - 40, z = place * 53 % 79 - 39;
                var eye = new Vector3(x, Uneven(x, z) + 1.65f, z);
                var seen = Looking(place * 47f, pitch, out var turn, out var tan);
                foreach (float reach in new[] { 10.4f, 21.8f })
                {
                    if (!seen.All(ground, eye, reach)) continue;
                    yes++;
                    for (int k = 0; k < 81; k++)
                    {
                        var way = (turn * new Vector3((k % 9 / 4f - 1f) * tan.x, (k / 9 / 4f - 1f) * tan.y, 1f)).normalized * reach;
                        Assert.That(eye.y + way.y, Is.LessThanOrEqualTo(Uneven(x + way.x, z + way.z)), $"at {x}, {z}, pitch {pitch}, within {reach}");
                    }
                }
            }
        Assert.That(yes, Is.GreaterThan(100));
    }

    [Test]
    public void LookingDownOnLevelSandTheFarRingsAreInNoDot()
    {
        var ground = Ground((_, _) => 1f);
        var eye = new Vector3(0f, 3.6f, 0f);
        Assert.That(Looking(60f, -45f, out _, out _).All(ground, eye, 21.8f), Is.True);
        Assert.That(Looking(60f, -45f, out _, out _).All(ground, eye, 10.4f), Is.False);
        Assert.That(Looking(60f, -70f, out _, out _).All(ground, eye, 10.4f), Is.True);
        Assert.That(Looking(60f, -10f, out _, out _).All(ground, eye, 21.8f), Is.False);
    }

    [Test]
    public void NoWhereTheGroundIsNotKnownOrStandsOverTheEye()
    {
        var down = Looking(0f, -60f, out _, out _);
        var eye = new Vector3(0f, 2.65f, 0f);
        Assert.That(down.All(Ground((_, _) => 1f), eye, 21.8f), Is.True);
        Assert.That(down.All(Ground((_, _) => 1f, (i, j) => i == N / 2 && j == N / 2 + 1), eye, 21.8f), Is.False);
        Assert.That(down.All(Ground((_, _) => 6f), eye, 21.8f), Is.False);
        Assert.That(down.All(Ground((_, _) => 1f), new Vector3(Half + 30f, 2.65f, 0f), 21.8f), Is.False);
    }
}
