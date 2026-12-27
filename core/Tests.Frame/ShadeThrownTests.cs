// What can throw shade where a shadow is drawn (#1647): whatever a ray from a place in reach toward the light would strike is said to, at every hour, and a low thing far off under a high sun is not.
using NUnit.Framework;
using UnityEngine;

public class ShadeThrownTests
{
    static Vector3 Light(float up, float round) => Quaternion.Euler(0f, round, 0f) * new Vector3(0f, Mathf.Sin(up * Mathf.Deg2Rad), Mathf.Cos(up * Mathf.Deg2Rad));

    static bool Strikes(Vector3 from, Vector3 way, Vector3 lo, Vector3 hi)
    {
        float near = 0f, far = float.MaxValue;
        for (int k = 0; k < 3; k++)
        {
            if (Mathf.Abs(way[k]) < 1e-7f)
            {
                if (from[k] < lo[k] || from[k] > hi[k]) return false;
                continue;
            }
            float a = (lo[k] - from[k]) / way[k], b = (hi[k] - from[k]) / way[k];
            near = Mathf.Max(near, Mathf.Min(a, b));
            far = Mathf.Min(far, Mathf.Max(a, b));
        }
        return near <= far;
    }

    [Test]
    public void WhateverThrowsShadeInReachIsKept()
    {
        var eye = new Vector3(20f, 3f, -40f);
        int struck = 0;
        for (int k = 0; k < 40000; k++)
        {
            float R(int s, float from, float to) => Mathf.Lerp(from, to, Seeded.Unit(k, s));
            var light = Light(R(1, 0.2f, 60f) * R(9, 0.02f, 1f), R(2, 0f, 360f));
            var shade = new ShadeThrown(eye, light);
            var place = eye + new Vector3(R(3, -1f, 1f), 0f, R(4, -1f, 1f)).normalized * R(5, 0f, 78f);
            place.y = R(6, 0f, 8f);
            float off = R(7, 0f, 900f);
            var middle = place + light * off + new Vector3(0f, R(8, -20f, 10f), 0f);
            Vector3 lo = middle - new Vector3(30f, 0f, 30f), hi = middle + new Vector3(30f, 12f, 30f);
            if (!Strikes(place, light, lo, hi)) continue;
            struck++;
            Assert.IsTrue(shade.Falls(lo, hi), $"a thing {off} m off up a light {light}");
        }
        Assert.Greater(struck, 5000);
    }

    [Test]
    public void ALowThingFarOffThrowsNone()
    {
        var shade = new ShadeThrown(new Vector3(0f, 2f, 0f), Light(12f, 90f));
        Assert.IsFalse(shade.Falls(new Vector3(500f, 0f, -20f), new Vector3(560f, 40f, 20f)));
        Assert.IsTrue(shade.Falls(new Vector3(500f, 0f, -20f), new Vector3(560f, 200f, 20f)));
        Assert.IsTrue(new ShadeThrown(Vector3.zero, Light(0.5f, 90f)).Falls(new Vector3(500f, 0f, -20f), new Vector3(560f, 40f, 20f)), "a low sun throws it far");
    }

    [Test]
    public void ItIsAskedAgainWhenTheLightHasTurned()
    {
        var shade = new ShadeThrown(Vector3.zero, Light(20f, 0f));
        Assert.IsFalse(shade.Turned(Light(20.05f, 0f)));
        Assert.IsTrue(shade.Turned(Light(20.5f, 0f)));
    }
}
