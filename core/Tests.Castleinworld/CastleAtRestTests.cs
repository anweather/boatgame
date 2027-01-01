using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// The castle town's squares left alone while nothing of them can change (#1824): over a walk through, round and far from it each square is hung and let go as when all were asked at every frame.
public class CastleAtRestTests
{
    sealed class Kept
    {
        public readonly bool[] on = new bool[CastlePieces.Levels], held = new bool[CastlePieces.Levels];

        public void Look(float away)
        {
            foreach (int level in CastlePieces.Shown(away)) held[level] = true;
            for (int level = 0; level < CastlePieces.Levels; level++)
            {
                on[level] = held[level] && System.Array.IndexOf(CastlePieces.Shown(away), level) >= 0;
                if (!on[level] && away > CastleAtRest.KeptTimes * CastleAtRest.Till(level)) held[level] = false;
            }
        }

        public bool Same(Kept o)
        {
            for (int level = 0; level < CastlePieces.Levels; level++)
                if (on[level] != o.on[level] || held[level] != o.held[level]) return false;
            return true;
        }
    }

    static List<CastlePieces.Square> Town()
    {
        var squares = new List<CastlePieces.Square>();
        for (int x = -6; x < 6; x++)
            for (int z = -6; z < 6; z++)
                squares.Add(new CastlePieces.Square(x, z) { low = new Vector3(x * 40f, 0f, z * 40f), high = new Vector3(x * 40f + 40f, 5f + Seeded.Unit(x, z) * 60f, z * 40f + 40f) });
        return squares;
    }

    static (int looks, int frames) Walk(System.Func<int, Vector3> at, int frames)
    {
        var squares = Town();
        List<Kept> always = squares.ConvertAll(_ => new Kept()), now = squares.ConvertAll(_ => new Kept());
        var rest = new CastleAtRest();
        int looks = 0;
        for (int f = 0; f < frames; f++)
        {
            var eye = at(f);
            for (int i = 0; i < squares.Count; i++) always[i].Look(squares[i].Away(eye));
            if (!rest.Rests(eye))
            {
                looks++;
                rest.Begin(eye);
                for (int i = 0; i < squares.Count; i++)
                {
                    now[i].Look(squares[i].Away(eye));
                    rest.Saw(squares[i].Away(eye), true);
                }
            }
            for (int i = 0; i < squares.Count; i++) Assert.That(now[i].Same(always[i]), Is.True, $"square {i} at frame {f}");
        }
        return (looks, frames);
    }

    [Test]
    public void AWalkThroughTheTownHangsAndLetsGoWhatItDid()
    {
        var (looks, frames) = Walk(f => new Vector3(-300f + f * 0.08f, 1.7f, 90f * Mathf.Sin(f * 0.0007f)), 8000);
        TestContext.Out.WriteLine($"walking: {looks} looks in {frames} frames");
        Assert.That(looks, Is.LessThan(frames));
    }

    [Test]
    public void SailingInFromFourKilometresHangsAndLetsGoWhatItDid()
    {
        var (looks, frames) = Walk(f => new Vector3(-4200f + f * 0.5f, 3f, 200f), 9000);
        TestContext.Out.WriteLine($"sailing in: {looks} looks in {frames} frames");
        Assert.That(looks, Is.LessThan(frames / 2));
    }

    [Test]
    public void ACrewThatStandsStillOrIsFarOffAsksNothing()
    {
        Assert.That(Walk(_ => new Vector3(12f, 1.7f, 33f), 600).looks, Is.EqualTo(1));
        Assert.That(Walk(f => new Vector3(4000f + Mathf.Sin(f * 0.01f) * 50f, 3f, 0f), 2000).looks, Is.LessThan(3));
    }

    [Test]
    public void ItDoesNotRestWhileASquareIsStillToBeHung()
    {
        var rest = new CastleAtRest();
        rest.Begin(Vector3.zero);
        rest.Saw(3000f, true);
        rest.Saw(3000f, false);
        rest.Saw(3000f, true);
        Assert.That(rest.Rests(Vector3.zero), Is.False);
    }

    static CastlePieces.Square At(float x, float z) => new(0, 0) { low = new Vector3(x - 10f, 0f, z - 10f), high = new Vector3(x + 10f, 8f, z + 10f) };

    [Test]
    public void WhatIsInViewHangsBeforeWhatIsBehindAndWhatIsRoundOneFirstOfAll()
    {
        var eye = new Vector3(0f, 1.6f, 0f);
        CastlePieces.Square under = At(0f, 0f), closeBehind = At(0f, -40f), ahead = At(0f, 120f), farAhead = At(60f, 300f), behind = At(0f, -80f), farBehind = At(-40f, -300f);
        var turns = new List<CastlePieces.Square> { farBehind, behind, farAhead, ahead, closeBehind, under };
        turns.Sort((a, b) => a.Turn(eye, Vector3.forward).CompareTo(b.Turn(eye, Vector3.forward)));
        Assert.That(turns, Is.EqualTo(new[] { under, closeBehind, ahead, farAhead, behind, farBehind }));
        Assert.That(behind.Turn(eye, Vector3.back), Is.EqualTo(behind.Away(eye)), "turned round, it is in view");
    }
}
