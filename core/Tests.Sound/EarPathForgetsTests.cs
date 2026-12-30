using System;
using NUnit.Framework;
using UnityEngine;

// A short sound's way to the ears used again for the next one (EarPathPlayed): once it has forgotten the last, every sample of the next is the same to the bit as by a new one.
public class EarPathForgetsTests
{
    static float[] Heard(EarPath path, int seed)
    {
        var all = new float[2 * 256 * 20];
        float[] mono = new float[256], into = new float[512], room = new float[256];
        for (int b = 0; b < 20; b++)
        {
            Array.Clear(into, 0, into.Length);
            for (int i = 0; i < mono.Length; i++) mono[i] = Mathf.Sin((b * 256 + i) * 0.05f * seed) * 0.4f;
            path.Add(mono, 256, into, 2, new EarWant { point = 0.7f, pointHz = 6000f, wide = 0.2f * seed, wideHz = 3000f, smear = 0.3f, room = 0.1f, toward = new Vector2(Mathf.Sin(b * 0.4f), Mathf.Cos(b * 0.4f)) }, room);
            into.CopyTo(all, b * 512);
        }
        return all;
    }

    [Test]
    public void TheNextSoundIsAsByANewWay([Values] bool speakers)
    {
        var used = new EarPath(48000, speakers);
        Heard(used, 3);
        used.Forget();
        CollectionAssert.AreEqual(Heard(new EarPath(48000, speakers), 1), Heard(used, 1));
        Assert.That(used.Fits(48000, speakers), Is.True);
        Assert.That(used.Fits(44100, speakers) || used.Fits(48000, !speakers), Is.False);
    }
}
