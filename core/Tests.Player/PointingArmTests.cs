using System;
using NUnit.Framework;
using UnityEngine;

// A held-out arm points where the player looks (B444, experiment #1161): from the bow, at a sign on the sea 100 m, 500 m or 2 km off, dead ahead, 30 degrees to starboard or abeam, the arm lies along the look, and the helm 5, 10 or 15 m astern finds the sign within 2 degrees of the arm's line.
public class PointingArmTests
{
    const float EyeOverSea = 3.12f, Glance = 2f;
    static readonly Vector3 ShoulderFromEyes = new(0.2f, -0.24f, -0.04f);

    static Vector3 Sign(float range, float bearing) => new(range * Mathf.Sin(bearing * Mathf.Deg2Rad), 0f, range * Mathf.Cos(bearing * Mathf.Deg2Rad));

    static double Between(Vector3 a, Vector3 b)
    {
        double dot = (a.x * (double)b.x + a.y * (double)b.y + a.z * (double)b.z) / (Math.Sqrt(a.x * (double)a.x + a.y * (double)a.y + a.z * (double)a.z) * Math.Sqrt(b.x * (double)b.x + b.y * (double)b.y + b.z * (double)b.z));
        return Math.Acos(Math.Max(-1.0, Math.Min(1.0, dot))) * 180.0 / Math.PI;
    }

    [Test]
    public void TheArmLiesAlongTheLookAndTheHelmFindsTheSignOnItsLine([Values(100f, 500f, 2000f)] float range, [Values(0f, 30f, 90f)] float bearing)
    {
        var eye = new Vector3(0f, EyeOverSea, 0f);
        var sign = Sign(range, bearing);
        var toSign = sign - eye;
        float yaw = Mathf.Atan2(toSign.x, toSign.z) * Mathf.Rad2Deg;
        float pitch = -Mathf.Atan2(toSign.y, new Vector2(toSign.x, toSign.z).magnitude) * Mathf.Rad2Deg;
        var body = Quaternion.Euler(0f, yaw, 0f);
        var look = Quaternion.Euler(pitch, yaw, 0f);
        for (int side = 0; side < 2; side++)
        {
            var shoulder = eye + body * new Vector3(side == 0 ? -ShoulderFromEyes.x : ShoulderFromEyes.x, ShoulderFromEyes.y, ShoulderFromEyes.z);
            var way = FreeHands.Hand(FreePose.Ahead, side, shoulder, body, look, FreeHands.Reach * 0.95f).Value - shoulder;
            Assert.Less(Between(way, sign - shoulder), 0.2, $"the arm off the sign at {range} m, {bearing} degrees, arm {side}");
            foreach (float astern in new[] { 5f, 10f, 15f })
            {
                var helm = new Vector3(0f, EyeOverSea, -astern);
                var fromHelm = (sign - helm).normalized;
                var normal = Vector3.Cross(shoulder - helm, way).normalized;
                double offLine = Math.Asin(Math.Min(1.0, Math.Abs(Vector3.Dot(normal, fromHelm)))) * 180.0 / Math.PI;
                Assert.Less(offLine, Glance, $"the sign off the arm's line from the helm {astern} m astern, at {range} m, {bearing} degrees, arm {side}");
            }
        }
    }
}
