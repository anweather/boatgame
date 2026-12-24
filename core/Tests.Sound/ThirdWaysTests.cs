// How does one hum? (brief 390): the three ways there are, tried in plain C#. Looking: a hand closed on nothing hums as high as one looks. The hand's height: while it is closed the look moves the hand and the eyes stay. One's own throat: the microphone's voice, its height found by how it repeats. Strangers who know nothing close a hand now and then, let their eyes wander, and once they hear themselves go by the beat alone; the microphone is given a man's, a woman's and a child's hum, then a whisper beside somebody asleep, then nobody at all while the game itself comes out of the speakers.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ThirdWaysTests
{
    const float Dt = 1f / 60f;

    static float Unit(int a, int b) => Seeded.Unit(39001, a, b, 5);

    static float Stranger(int seed, int well, bool byHand, float most)
    {
        var kept = new ThirdKeeping(0.0, 1, false);
        var hum = new ThirdHum();
        var crew = new List<ThirdOne>();
        float level = 0f, raised = 0.45f, way = Unit(seed, 1) < 0.5f ? 1f : -1f, was = 99f, next = 0f, turn = 0f, wander = 0f;
        var at = kept.At(well) + new Vector3(1.3f, 0f, 1f);
        bool heardOneself = false;
        for (float t = 0f; t < most; t += Dt)
        {
            int second = (int)(t / 2.5f);
            float into = t % 2.5f, holds = 0.3f + 1.6f * Unit(seed, 100 + second);
            bool tries = Unit(seed, 200 + second) < 0.35f && into < holds, held = heardOneself ? hum.breath > 0.1f && (hum.Closed || hum.breath > 0.9f) : tries;
            var left = kept.Best(well);
            if (hum.Sounds && t > next && heardOneself)
            {
                float beat = left != null && left.gives > 0.05f ? left.beat : 99f;
                next = t + (beat > 90f ? 0.25f : Mathf.Clamp(1f / Mathf.Max(beat, 0.5f), 0.25f, 0.8f));
                if (beat < 90f && beat > was + 0.15f) way = -way;
                turn = beat > 90f ? 3f : beat < 0.7f ? 0f : Mathf.Clamp(beat * 0.14f, 0.1f, 2f);
                was = beat;
            }
            heardOneself |= hum.Sounds && t % 2.5f > 0.25f;
            wander += ((heardOneself ? 0f : 24f * (Unit(seed, 300 + second) - 0.5f)) - wander) * Dt * 2f;
            float goes = hum.Sounds ? way * turn * Dt * 2.5f : 0f, looks;
            if (byHand)
            {
                raised = Mathf.Clamp01(raised + goes / (ThirdNote.LooksHigh - ThirdNote.LooksLow));
                looks = ThirdNote.LooksLow + (ThirdNote.LooksHigh - ThirdNote.LooksLow) * raised;
                if (raised is <= 0f or >= 1f) way = -way;
            }
            else
            {
                level = Mathf.Clamp(level + goes, -41f, 41f);
                looks = Mathf.Clamp(level + wander, -41f, 41f);
                if (Mathf.Abs(level) >= 41f) way = -way;
            }
            hum.Step(Dt, t, held, 1, true, true, looks, r => kept.Drawn(0, r));
            crew.Clear();
            crew.Add(new ThirdOne { who = 0, at = at, ratio = hum.ratio, loud = hum.loud, since = hum.since, pace = 1f });
            kept.Step(Dt, t, 1, false, null, true, crew);
            if (kept.State(well) is ThirdState.Laughs or ThirdState.Filled) return t;
        }
        return most;
    }

    static float Middle(IEnumerable<float> all) => all.OrderBy(t => t).ElementAt(all.Count() / 2);

    [Test]
    public void StrangersFindItAloneByLookingAndByTheHand()
    {
        foreach (bool byHand in new[] { false, true })
        {
            var child = Enumerable.Range(0, 24).Select(s => Stranger(s, ThirdKeeping.Child, byHand, 120f)).ToArray();
            var door = Enumerable.Range(0, 24).Select(s => Stranger(s, ThirdKeeping.Alone, byHand, 120f)).ToArray();
            TestContext.Progress.WriteLine($"{(byHand ? "by the hand's height" : "by looking")}: the child after {Middle(child):0} s, {child.Max():0} at worst; the door after {Middle(door):0} s, {door.Max():0} at worst");
            Assert.That(Middle(child), Is.LessThan(25f));
            Assert.That(child.Max(), Is.LessThan(75f));
            Assert.That(Middle(door), Is.LessThan(45f));
        }
    }

    static (float hz, float sure) Pitch(float[] heard, int from, int wide)
    {
        float best = 0f, at = 0f;
        for (int lag = Noise.Rate / 420; lag <= Noise.Rate / 65; lag++)
        {
            double sum = 0, a = 0, b = 0;
            for (int i = from; i < from + wide; i++)
            {
                sum += heard[i] * heard[i + lag];
                a += heard[i] * heard[i];
                b += heard[i + lag] * heard[i + lag];
            }
            float same = (float)(sum / Math.Sqrt(a * b + 1e-12));
            if (same > best + 0.02f) (best, at) = (same, lag);
        }
        return (at > 0f ? Noise.Rate / at : 0f, best);
    }

    static float[] Room(float hz, float loud, float hiss, float game)
    {
        var made = new float[Noise.Rate];
        if (loud > 0f) ThirdTone.Sung(made, hz / ReefSpeaks.Ground, loud);
        if (game > 0f) ThirdTone.Sung(made, ReefSpeaks.Chord(ReefSpeaks.Lacking, 1), game);
        for (int i = 0; i < made.Length; i++) made[i] += hiss * (2f * Unit(i, 9) - 1f);
        return made;
    }

    static float Loud(float[] heard) => Mathf.Sqrt(heard.Sum(x => x * x) / heard.Length);

    [Test]
    public void OnesOwnThroatIsFoundAloudButTheMicrophoneHearsTheGameAsWell()
    {
        const int Wide = 1024;
        foreach (float hz in new[] { 98f, 206.25f, 262f })
        {
            var (found, sure) = Pitch(Room(hz, 0.1f, 0.004f, 0f), 4000, Wide);
            Assert.That(Mathf.Abs(ThirdNote.Cents(found, hz)), Is.LessThan(45f), $"{hz} found as {found}, {sure}");
            Assert.That(sure, Is.GreaterThan(0.8f));
        }
        var asleep = Room(206.25f, 0.0015f, 0.004f, 0f);
        var (_, whispered) = Pitch(asleep, 4000, Wide);
        var speakers = Room(0f, 0f, 0.001f, 0.03f);
        var (itself, sureOfIt) = Pitch(speakers, 4000, Wide);
        TestContext.Progress.WriteLine($"a whisper beside one asleep is sure to {whispered:0.00}; nobody hums, the speakers play: {itself:0} a second, sure to {sureOfIt:0.00}, {20f * Mathf.Log10(Loud(speakers) / Loud(asleep)):0} dB over the whisper");
        Assert.That(whispered, Is.LessThan(0.5f));
        Assert.That(sureOfIt, Is.GreaterThan(0.8f));
        Assert.That(Loud(speakers), Is.GreaterThan(Loud(asleep)));
    }

    [Test]
    public void ALookStraightAtTheChildIsNearlyRightAlready()
    {
        float off = Mathf.Abs(ThirdNote.LookFor(ReefSpeaks.Chord(ThirdKeeping.Family(ThirdKeeping.Child), 2)));
        Assert.That(off, Is.LessThan(3f));
        Assert.That(ThirdNote.Gives(ThirdNote.OfLook(0f), 1.5f), Is.GreaterThan(0.9f));
    }
}
