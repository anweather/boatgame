// The mouth, the ear, the blinks, the breath and the eyes held to the Python they come from (making/life.py), number for number over ten seconds and more, and to what they promise: shut in silence, never hanging open.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class PersonLifeTests
{
    const float Dt = 1f / 60f, Close = 0.004f;

    [Test]
    public void TheEarHoldsAVoiceAgainstItsOwnLoudest()
    {
        var ear = new VoiceEar();
        float t = 0f;
        var got = new List<float>();
        for (int i = 0; i < 600; i++)
        {
            t += Dt;
            float x = ear.Step(0.02f + 0.1f * PeopleFiles.LoudAt(t) * (t < 6.01f ? 1f : 0.2f), Dt);
            if (i % 10 == 0) got.Add(x);
        }
        int k = 0;
        foreach (var want in PeopleFiles.Lines("life.txt", "ear", 2)) Assert.AreEqual(want[0], got[k++], Close, $"the ear at step {(k - 1) * 10}");
        Assert.AreEqual(60, k);
    }

    [TestCase(1)]
    [TestCase(9)]
    public void TheMouthIsThePythonsNumberForNumber(int seed)
    {
        var m = new PersonMouth(seed);
        float t = 0f;
        var got = new List<float[]>();
        for (int i = 0; i < 900; i++)
        {
            t += Dt;
            m.Step(PeopleFiles.LoudAt(t), Dt);
            if (i % 9 == 0) got.Add(new[] { m[FaceShape.SayAh], m[FaceShape.SayEe], m[FaceShape.SayOh], m[FaceShape.SayOo], m[FaceShape.SayMm] });
        }
        int k = 0;
        foreach (var want in PeopleFiles.Lines("life.txt", "mouth", 1))
        {
            if ((int)want[0] != seed) continue;
            for (int j = 0; j < 5; j++) Assert.AreEqual(want[2 + j], got[k][j], Close, $"shape {j} at step {k * 9}");
            k++;
        }
        Assert.AreEqual(100, k);
    }

    [TestCase(1)]
    [TestCase(9)]
    public void WhatABodyDoesByItselfIsThePythonsNumberForNumber(int seed)
    {
        var life = new PersonLife(seed);
        float t = 0f;
        float[] felt = new float[PersonFace.InMoves], whole = new float[PersonFace.Count];
        var want = new List<float[]>();
        foreach (var v in PeopleFiles.Lines("life.txt", "life", 1))
            if ((int)v[0] == seed) want.Add(v);
        Assert.AreEqual(60, want.Count);
        for (int i = 0; i < 600; i++)
        {
            t += Dt;
            life.Step(Dt, PeopleFiles.WayAt(t), PeopleFiles.LoudAt(t));
            if (i % 10 != 0) continue;
            felt[(int)FaceShape.Smile] = 0.4f + 0.3f * Mathf.Sin(t);
            felt[(int)FaceShape.Afraid] = 0.5f;
            felt[(int)FaceShape.Laugh] = Mathf.Max(0f, Mathf.Sin(t * 0.7f));
            PersonFace.Together(felt, new Vector2(0.2f, 0f), life, whole);
            float[] got =
            {
                life.HeadLook, life.HeadNod, life.HeadTilt, life.Side, life.Twist, life.Bend, life.SwayAcross, life.SwayRoll, life.LeftArm, life.RightArm, life.Shut,
                whole[(int)FaceShape.LookLeft], whole[(int)FaceShape.LookRight], whole[(int)FaceShape.LookUp], whole[(int)FaceShape.LookDown], whole[(int)FaceShape.BrowUp], whole[(int)FaceShape.Smile], whole[(int)FaceShape.Afraid], whole[(int)FaceShape.Laugh], whole[(int)FaceShape.Blink],
                whole[(int)FaceShape.SayAh], whole[(int)FaceShape.SayEe], whole[(int)FaceShape.SayOh], whole[(int)FaceShape.SayOo], whole[(int)FaceShape.SayMm],
            };
            for (int j = 0; j < got.Length; j++) Assert.AreEqual(want[i / 10][2 + j], got[j], Close, $"number {j} at step {i}");
        }
    }

    [Test]
    public void SilenceShutsTheLipsAndAShoutNeverHangsOpen()
    {
        for (int seed = 0; seed < 40; seed++)
        {
            var ear = new VoiceEar();
            var m = new PersonMouth(seed);
            var hiss = new PersonPicks(seed, 3);
            float open = 0f, longest = 0f, silent = 0f, since = 0f;
            for (int i = 0; i < 60 * 20; i++)
            {
                float t = i * Dt;
                bool speaks = t % 4f < 2.4f;
                since = speaks ? 0f : since + Dt;
                float level = 0.0015f * hiss.Unit() + (speaks ? 0.12f * (seed % 2 == 0 ? 1f : 0.55f + 0.45f * Mathf.Sin(t * 30f)) : 0f);
                m.Step(ear.Step(level, Dt), Dt);
                open = m.Open > 0.4f ? open + Dt : 0f;
                longest = Mathf.Max(longest, open);
                if (since > 0.3f) silent = Mathf.Max(silent, m.Open);
            }
            Assert.Less(silent, 0.01f, $"seed {seed}: open in silence with a hissing microphone");
            Assert.Less(longest, 0.45f, $"seed {seed}: hung open through a flat shout of 2.4 s");
        }
    }

    [Test]
    public void AMurmursBeatsOpenTheMouthAndTheGapsShutIt()
    {
        var beats = new List<VoiceBeat> { new(0.1f, 0.2f, 0.5f), new(0.3f, 0.2f, 0.375f), new(1.6f, 0.2f, 0.5f) };
        Assert.AreEqual(0f, MurmurVoice.Loud(beats, 0.05f));
        Assert.AreEqual(0f, MurmurVoice.Loud(beats, 1f));
        var m = new PersonMouth(4);
        float first = 0f, gap = 0f, second = 0f;
        for (int i = 0; i < 120; i++)
        {
            float t = i * Dt;
            m.Step(MurmurVoice.Loud(beats, t), Dt);
            if (t < 0.6f) first = Mathf.Max(first, m.Open);
            else if (t > 0.9f && t < 1.6f) gap = Mathf.Max(gap, m.Open);
            else if (t > 1.6f) second = Mathf.Max(second, m.Open);
        }
        Assert.Greater(first, 0.3f);
        Assert.Greater(second, 0.3f);
        Assert.Less(gap, 0.01f);
    }

    [Test]
    public void TheEyesGoFirstAndTheNeckTurnsOnlyPartOfTheWay()
    {
        var life = new PersonLife(3, 0f);
        for (int i = 0; i < 30; i++) life.Step(Dt, Vector2.zero, 0f);
        for (int i = 0; i < 6; i++) life.Step(Dt, new Vector2(0.8f, 0f), 0f);
        Assert.Greater(life.Gaze.x, 0.4f, "the eyes are there within a tenth of a second");
        Assert.Less(life.HeadLook, 0.35f, "and the head is not");
        for (int i = 0; i < 90; i++) life.Step(Dt, new Vector2(0.8f, 0f), 0f);
        Assert.AreEqual(0.8f * PersonLife.HeadShare, life.HeadLook, 0.02f);
        for (int i = 0; i < 120; i++) life.Step(Dt, new Vector2(3f, 0f), 0f);
        Assert.LessOrEqual(life.HeadLook, PersonLife.MostWay * PersonLife.HeadShare + 1e-3f, "a neck turns no further than this");
    }
}
