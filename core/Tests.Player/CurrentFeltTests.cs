// A current felt by a swimmer (453, CurrentFelt): carried, the specks and the foam run past the way one is taken within two seconds, the view tips that way and the water is heard at the ear it comes from; in still water, and in a wave's to and fro, nothing does; and nobody is moved by it.
using NUnit.Framework;
using UnityEngine;

public class CurrentFeltTests
{
    static readonly Vector3 east = new(0.6f, 0f, 0f);

    [Test]
    public void InStillWaterNothingIsSaid()
    {
        Assert.AreEqual(Vector3.zero, CurrentFelt.Speck(Vector3.zero));
        Assert.AreEqual(0f, CurrentFelt.Tips(Vector3.zero, 40f));
        Assert.AreEqual(0f, CurrentFelt.Loud(Vector3.zero));
        Assert.AreEqual(0, CurrentFelt.Bits(new Vector3(0.05f, 0f, 0.05f)));
    }

    [Test]
    public void WithinTwoSecondsOfACurrentItIsRead()
    {
        var felt = Vector3.zero;
        for (float t = 0f; t < 2f; t += 1f / 60f) felt = CurrentFelt.Eased(felt, east, true, 1f / 60f);
        Assert.Greater(CurrentFelt.Share(felt), 0.6f);
        Assert.Greater((CurrentFelt.Speck(felt) - east).x, 0.7f, "a speck passes the swimmer by over half a metre a second, the way the water goes");
        Assert.Greater(CurrentFelt.Bits(felt), 20);
    }

    [Test]
    public void AWavesToAndFroIsNoCurrent()
    {
        var felt = Vector3.zero;
        float most = 0f;
        for (float t = 0f; t < 30f; t += 1f / 60f)
        {
            felt = CurrentFelt.Eased(felt, new Vector3(0.5f * Mathf.Sin(t * 2f * Mathf.PI / 5f), 0f, 0f), true, 1f / 60f);
            if (t > 5f) most = Mathf.Max(most, CurrentFelt.Share(felt));
        }
        TestContext.Out?.WriteLine($"half a metre a second each way every five seconds: {most:0.00} of a current at the most");
        Assert.Less(most, 0.35f);
    }

    [TestCase(0f, -1f)]
    [TestCase(180f, 1f)]
    [TestCase(90f, 0f)]
    public void TheViewTipsTowardWhereOneIsTaken(float yaw, float side)
    {
        float tips = CurrentFelt.Tips(east * 2f, yaw);
        Assert.AreEqual(side * CurrentFelt.TipsMost, tips, 0.01f);
        var up = Quaternion.Euler(0f, yaw, tips) * Vector3.up;
        if (side != 0f) Assert.Greater(up.x, 0.05f, "the top of the head goes the way the water goes");
    }

    [Test]
    public void TheWaterIsHeardWhereItComesFrom()
    {
        var ear = new Vector3(5f, 0f, 5f);
        Assert.Less(CurrentFelt.From(ear, east).x, ear.x - 1f);
        Assert.AreEqual(ear, CurrentFelt.From(ear, Vector3.zero));
    }

    [Test]
    public void OutOfTheWaterItIsForgottenAtOnce() => Assert.AreEqual(Vector3.zero, CurrentFelt.Eased(east, east, false, 0.02f));
}
