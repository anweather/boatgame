using System;
using NUnit.Framework;
using UnityEngine;

// What reaches each ear, by numbers (-ears): the lag and the shade of a head, ahead from astern, no click when a sound moves, and the room's echoes where they should be.
public class EarPathTests
{
    const int Rate = 48000, Block = 512;

    static float[] Tone(float hz, int n) { var x = new float[n]; for (int i = 0; i < n; i++) x[i] = 0.5f * Mathf.Sin(2f * Mathf.PI * hz * i / Rate); return x; }

    static float[] Hiss(int n)
    {
        var x = new float[n];
        var m = new Maker { state = 77u };
        for (int i = 0; i < n; i++) x[i] = 0.3f * m.White();
        return x;
    }

    static (float[] left, float[] right) Heard(float[] x, Func<int, EarWant> want, bool speakers = false)
    {
        var path = new EarPath(Rate, speakers);
        var mono = new float[Block];
        var both = new float[2 * Block];
        int blocks = x.Length / Block;
        float[] left = new float[blocks * Block], right = new float[blocks * Block];
        for (int b = 0; b < blocks; b++)
        {
            Array.Copy(x, b * Block, mono, 0, Block);
            Array.Clear(both, 0, both.Length);
            path.Add(mono, Block, both, 2, want(b));
            for (int i = 0; i < Block; i++) (left[b * Block + i], right[b * Block + i]) = (both[2 * i], both[2 * i + 1]);
        }
        return (left, right);
    }

    static float Db(float[] x)
    {
        double sum = 0;
        for (int i = x.Length / 2; i < x.Length; i++) sum += x[i] * (double)x[i];
        return 10f * (float)Math.Log10(sum / (x.Length / 2) + 1e-12);
    }

    static EarWant At(float degrees) => EarWant.From(new Vector2(Mathf.Sin(degrees * Mathf.Deg2Rad), Mathf.Cos(degrees * Mathf.Deg2Rad)), 1f, Farness.OpenHz, 0f, 0f);

    [Test]
    public void TheFarEarHearsItLater()
    {
        Assert.That(EarPath.Lag(Mathf.PI / 2f) * 1000f, Is.EqualTo(0.656f).Within(0.01f));
        var x = new float[Block * 8];
        x[Block * 4] = 1f;
        var (left, right) = Heard(x, _ => At(90f));
        int First(float[] y) { for (int i = 0; i < y.Length; i++) if (Mathf.Abs(y[i]) > 0.02f) return i; return -1; }
        Assert.That(First(left) - First(right), Is.EqualTo(31).Within(3));
        (left, right) = Heard(x, _ => At(90f), true);
        Assert.That(First(left) - First(right), Is.EqualTo(0).Within(2));
    }

    [Test]
    public void TheShadeGrowsWithThePitch()
    {
        float Shade(float hz)
        {
            var (left, right) = Heard(Tone(hz, Rate / 2), _ => At(90f));
            return Db(right) - Db(left);
        }
        float low = Shade(200f), middle = Shade(1000f), high = Shade(6000f);
        Assert.That(low, Is.InRange(2f, 7f));
        Assert.That(middle, Is.InRange(6f, 14f));
        Assert.That(high, Is.InRange(15f, 32f));
    }

    [Test]
    public void OnSpeakersALowSoundStillHasASide()
    {
        var (left, right) = Heard(Tone(150f, Rate / 2), _ => At(90f), true);
        Assert.That(Db(right) - Db(left), Is.GreaterThan(10f));
    }

    [Test]
    public void AsternIsDarkerThanAhead()
    {
        var (ahead, _) = Heard(Tone(6000f, Rate / 2), _ => At(0f));
        var (astern, _) = Heard(Tone(6000f, Rate / 2), _ => At(180f));
        Assert.That(Db(ahead) - Db(astern), Is.GreaterThan(4f));
        (ahead, _) = Heard(Tone(200f, Rate / 2), _ => At(0f));
        (astern, _) = Heard(Tone(200f, Rate / 2), _ => At(180f));
        Assert.That(Db(ahead) - Db(astern), Is.LessThan(1f));
    }

    [Test]
    public void ASoundGoingRoundNeverClicks()
    {
        var x = Tone(300f, Rate * 2);
        var (still, _) = Heard(x, _ => At(0f));
        var (left, right) = Heard(x, b => At(b * 6f));
        float Most(float[] y) { float m = 0f; for (int i = Block * 2; i < y.Length; i++) m = Mathf.Max(m, Mathf.Abs(y[i] - y[i - 1])); return m; }
        Assert.That(Mathf.Max(Most(left), Most(right)), Is.LessThan(2.2f * Most(still)));
    }

    [Test]
    public void WhatLiesAllRoundIsNotTheSameInBothEars()
    {
        var (left, right) = Heard(Hiss(Rate), _ => EarWant.Round(1f, Farness.OpenHz));
        double both = 0, l = 0, r = 0;
        for (int i = Block; i < left.Length; i++) { both += left[i] * right[i]; l += left[i] * left[i]; r += right[i] * right[i]; }
        Assert.That(Math.Abs(both) / Math.Sqrt(l * r), Is.LessThan(0.5));
        Assert.That(Db(left), Is.EqualTo(Db(right)).Within(0.5f));
    }

    [Test]
    public void OffIsSilentAndCostsNothingToHear()
    {
        var (left, right) = Heard(Hiss(Rate / 4), _ => EarWant.Off);
        Assert.That(left, Has.All.EqualTo(0f));
        Assert.That(right, Has.All.EqualTo(0f));
    }

    static RoomMade Stone()
    {
        var hits = new EarHit[EarRays.Count];
        for (int i = 0; i < hits.Length; i++) hits[i] = new EarHit(6f, Stuff.Stone, EarRays.Ways[i].y > 0.5f);
        return RoomMade.Of(hits);
    }

    [Test]
    public void TheRoomAnswersLateAndDiesAsItSays()
    {
        var made = Stone();
        var room = new RoomEcho(Rate);
        room.Now(made);
        var send = new float[Block];
        var into = new float[2 * Block];
        for (int b = 0; b < 20; b++) room.Run(send, Block, into, 2);
        int blocks = 3 * Rate / Block, first = -1;
        var heard = new float[blocks * Block];
        for (int b = 0; b < blocks; b++)
        {
            Array.Clear(send, 0, Block);
            Array.Clear(into, 0, into.Length);
            if (b == 0) send[0] = 1f;
            room.Run(send, Block, into, 2);
            for (int i = 0; i < Block; i++)
            {
                heard[b * Block + i] = into[2 * i];
                if (first < 0 && Mathf.Abs(into[2 * i]) > 1e-3f) first = b * Block + i;
            }
        }
        Assert.That(first / (float)Rate, Is.EqualTo(12f / 343f).Within(0.012f));
        float Level(float from) { double s = 0; int a = (int)(from * Rate); for (int i = a; i < a + Rate / 10; i++) s += heard[i] * (double)heard[i]; return 10f * (float)Math.Log10(s + 1e-15); }
        float falls = (Level(0.3f) - Level(0.9f)) / 0.6f;
        Assert.That(60f / falls, Is.InRange(0.35f * made.dies, 1.4f * made.dies));
        Assert.That(Mathf.Abs(heard[^1]), Is.LessThan(1e-3f));
    }

    [Test]
    public void ANewRoomFadesInWithNoClick()
    {
        var room = new RoomEcho(Rate);
        room.Now(Stone());
        var x = Tone(200f, Rate);
        var send = new float[Block];
        var into = new float[2 * Block];
        float last = 0f, most = 0f;
        for (int b = 0; b < Rate / Block; b++)
        {
            Array.Copy(x, b * Block, send, 0, Block);
            Array.Clear(into, 0, into.Length);
            if (b == 45) room.Now(new RoomMade());
            room.Run(send, Block, into, 2);
            for (int i = 0; i < Block; i++)
            {
                most = Mathf.Max(most, Mathf.Abs(into[2 * i] - last));
                last = into[2 * i];
            }
        }
        Assert.That(most, Is.LessThan(0.08f));
        Assert.That(Mathf.Abs(last), Is.LessThan(1e-4f));
    }
}
