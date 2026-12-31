// The smooth hands on a made gamepad (PadPilot, PadWay): a look turned without a jerk and hardly past where it was wanted, a way flown close to its points by looking ahead along it, a speed kept by the triggers.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class PadPilotTests
{
    const float Dt = 1f / 60f, Full = 140f;

    static Vector2 Felt(Vector2 raw) => raw.magnitude <= PadPilot.DeadZone ? Vector2.zero : raw.normalized * Mathf.InverseLerp(PadPilot.DeadZone, PadPilot.FullZone, raw.magnitude);

    [Test]
    public void ALookComesRoundGentlyAndStops()
    {
        var p = new PadPilot();
        float yaw = 170f, pitch = 0f, was = 0f, most = 0f;
        for (int f = 0; f < 480; f++)
        {
            var felt = Felt(p.Look(yaw, pitch, -100f, 10f, Full, 60f, Dt)) * Full;
            Assert.Less(Mathf.Abs(felt.x - was), 3f);
            was = felt.x;
            yaw += felt.x * Dt;
            pitch -= felt.y * Dt;
            most = Mathf.Max(most, yaw);
        }
        Assert.AreEqual(260f, yaw, 1f);
        Assert.AreEqual(10f, pitch, 1f);
        Assert.Less(most, 263f);
    }

    [Test]
    public void AWayIsFlownThroughItsPoints()
    {
        var points = new List<Vector3> { new(0f, 20f, 0f), new(0f, 25f, 300f), new(150f, 60f, 520f), new(400f, 80f, 520f), new(600f, 30f, 350f) };
        var way = new PadWay(points, new List<float> { 60f, 60f, 90f, 90f, 60f });
        var p = new PadPilot();
        var at = new Vector3(0f, 20f, -20f);
        float yaw = 0f, pitch = 0f, speed = 50f;
        var nearest = new float[points.Count];
        for (int k = 0; k < nearest.Length; k++) nearest[k] = 1e9f;
        for (int f = 0; f < 3000 && !way.Done; f++)
        {
            var to = way.Ahead(at, speed, out float wanted) - at;
            var felt = Felt(p.Look(yaw, pitch, Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg, -Mathf.Atan2(to.y, new Vector2(to.x, to.z).magnitude) * Mathf.Rad2Deg, Full, PadPilot.TurnsMost, Dt)) * Full;
            yaw += felt.x * Dt;
            pitch -= felt.y * Dt;
            speed += p.Trigger(speed, wanted, Dt) * 60f * Dt;
            at += Quaternion.Euler(pitch, yaw, 0f) * Vector3.forward * (speed * Dt);
            for (int k = 0; k < nearest.Length; k++) nearest[k] = Mathf.Min(nearest[k], (points[k] - at).magnitude);
        }
        Assert.IsTrue(way.Done);
        for (int k = 0; k < nearest.Length - 1; k++) Assert.Less(nearest[k], 25f, $"point {k}");
    }

    [Test]
    public void WhatIsLedFarFromHomeComesToItsVeryEnd()
    {
        for (int k = 0; k < 200; k++)
        {
            Vector2 from = new(812.37f + k * 7.31f, -431.9f + k * 3.7f), to = new(-41822.63f + k * 211.17f, 18230.41f - k * 97.9f);
            Assert.IsTrue(PadWay.Led(from, to, 5f, 1e5) == to, $"led from {from} to {to} it never comes there");
            Assert.AreEqual(5f * 100f, (PadWay.Led(from, to, 5f, 100.0) - from).magnitude, 0.1f);
        }
    }
}
