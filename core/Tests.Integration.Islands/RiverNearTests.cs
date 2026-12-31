// A river laid as somebody comes near (#1756, RiverNear): nothing of it is made with the island; what is near is made nearest first and wholly, what is far behind is let go, and a square is the same as when the whole river is made at once.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class RiverNearTests
{
    RiverLand land;
    RiverNear river;

    [OneTimeSetUp]
    public void Make()
    {
        const int Pines = 538116144;
        IslandWorld.Use(new IslandWorld());
        var source = MadeIslands.Use();
        source.Only = Pines;
        source.rivered = true;
        var placed = source.PlacedIn(1).First(p => p.key == Pines);
        var into = new List<IslandPlan>();
        source.In(1, placed.i, placed.j, into);
        land = (into[0].made as RiverGround)?.land;
    }

    [OneTimeTearDown]
    public void LetGo() => IslandWorld.Use(new IslandWorld());

    [SetUp]
    public void Begin() => river = new RiverNear(land, Color.black);

    List<RiverNear.Laid> Settled(Vector3 eye, List<RiverKey> gone = null)
    {
        var laid = new List<RiverNear.Laid>();
        for (int quiet = 0; quiet < 3;)
        {
            river.Look(eye);
            while (river.LetGo(out var key)) gone?.Add(key);
            int before = laid.Count;
            Assert.That(System.Threading.SpinWait.SpinUntil(() => river.Working == 0, 20000), Is.True);
            while (river.Take(out var one)) laid.Add(one);
            quiet = laid.Count == before ? quiet + 1 : 0;
        }
        Assert.That(river.Failed, Is.Null);
        return laid;
    }

    Vector3 At(int step) => new(land.courses[0].steps[step].at.x, 2f, land.courses[0].steps[step].at.y);

    [Test]
    public void NothingIsMadeUntilTheIslandStands()
    {
        river.Look(At(0));
        Assert.That(river.Made, Is.Null);
        Assert.That(river.Take(out _), Is.False);
    }

    [Test]
    public void ASquareThatCouldNotBeMadeSaysSoOnceAndIsMadeLater()
    {
        river.Begin().Wait();
        var eye = At(0);
        river.Look(new Vector3(1e6f, 0f, 1e6f));
        var lots = river.Made.lots;
        foreach (var lot in lots) lot.faces.Add((null, 0, 1));
        river.Look(eye);
        Assert.That(System.Threading.SpinWait.SpinUntil(() => river.Working == 0, 20000), Is.True);
        Assert.That(river.ToSay(0.0), Is.Not.Null);
        Assert.That(river.ToSay(5.0), Is.Null);
        foreach (var lot in lots) lot.faces.RemoveAt(lot.faces.Count - 1);
        int laid = 0;
        for (double t = 9.0; t < 12.0; t += 1.0)
        {
            Assert.That(river.ToSay(t), Is.Null);
            for (int k = 0; k < lots.Count; k++)
            {
                river.Look(eye);
                Assert.That(System.Threading.SpinWait.SpinUntil(() => river.Working == 0, 20000), Is.True);
                while (river.Take(out var one))
                    if (one.key.kind == RiverKey.Solid) laid++;
            }
        }
        var near = Enumerable.Range(0, lots.Count).Where(k => RiverThings.Away(lots[k].corner, eye) <= RiverThings.MiddleTo + RiverNear.Ahead).ToList();
        Assert.That(laid, Is.GreaterThanOrEqualTo(near.Count));
        Assert.That(near.All(k => river.Here(new RiverKey(RiverKey.Solid, k))), Is.True, "nothing one stands on is left out");
    }

    [Test]
    public void WhatIsNearIsLaidNearestFirstAndWhatIsFarBehindLetGo()
    {
        river.Begin().Wait();
        var course = land.courses[0];
        var eye = At(course.steps.Length - 60);
        var laid = Settled(eye);
        var made = river.Made;
        for (int lot = 0; lot < made.lots.Count; lot++)
        {
            int asked = RiverThings.LevelAt(made.lots[lot].corner, eye);
            Assert.That(river.Shown(lot, eye), Is.EqualTo(asked), $"square {lot} as near as it is");
            float away = RiverThings.Away(made.lots[lot].corner, eye);
            Assert.That(river.Here(new RiverKey(RiverKey.Solid, lot)), Is.EqualTo(away <= RiverThings.MiddleTo + RiverNear.Ahead), "stood on wherever one is near");
        }
        var solid = laid.Where(l => l.key.kind == RiverKey.Solid).Select(l => RiverThings.Away(made.lots[l.key.at].corner, eye)).ToList();
        for (int k = RiverNear.AtOnce; k < solid.Count; k++) Assert.That(solid[k], Is.GreaterThanOrEqualTo(solid[k - RiverNear.AtOnce] - 0.01f));
        Assert.That(laid[0].key.kind == RiverKey.Solid || laid[1].key.kind == RiverKey.Solid, Is.True, "what one stands on first");

        var gone = new List<RiverKey>();
        var up = At(20);
        Assert.That((up - eye).magnitude, Is.GreaterThan(RiverThings.MiddleTo + RiverNear.Ahead + RiverNear.Behind));
        Settled(up, gone);
        Assert.That(gone.Exists(k => k.kind == RiverKey.Solid), Is.True);
        Assert.That(gone.Exists(k => k.kind == 0), Is.True);
        Assert.That(gone.TrueForAll(k => !river.Here(k)), Is.True);
        for (int lot = 0; lot < made.lots.Count; lot++) Assert.That(river.Shown(lot, up), Is.EqualTo(RiverThings.LevelAt(made.lots[lot].corner, up)));
    }

    [Test]
    public void ASquareIsTheSameAsInTheWhole()
    {
        var made = river.Begin().Result;
        var whole = made.Whole();
        river.Look(At(0));
        for (int level = 0; level < RiverMade.Finenesses; level++)
        {
            int at = 0;
            for (int lot = 0; lot < made.lots.Count; lot++)
            {
                var piece = river.Work(new RiverKey(level, lot)).things;
                if (piece.tris.Count == 0) continue;
                Assert.That(piece.at, Is.EqualTo(whole.laid[level][at].at));
                Assert.That(piece.tris, Is.EqualTo(whole.laid[level][at++].tris));
            }
            Assert.That(at, Is.EqualTo(whole.laid[level].Count));
        }
        var water = Enumerable.Range(0, made.water.squares.Count).Select(k => river.Work(new RiverKey(RiverKey.Water, k)).water).Where(p => p.tris.Count > 0).ToList();
        Assert.That(water.Sum(p => p.tris.Count), Is.EqualTo(whole.water.Where(p => !p.falls).Sum(p => p.tris.Count)));
        Assert.That(water.Sum(p => p.tris.Count), Is.GreaterThan(3000));
    }

    [Test]
    public void AStoneInACutBankTouchesItsFace()
    {
        var things = new RiverThings(land, Color.black);
        var face = new RiverPieces.Piece();
        foreach (var f in things.banks.faces.Where(f => f.Count > 1)) RiverBankShape.Into(face, f, 0, f.Count - 1, 0, land.seed + RiverBanks.FaceSeed);
        Assert.That(things.banks.stones.Count, Is.GreaterThan(40));
        int loose = 0;
        foreach (var s in things.banks.stones)
        {
            float least = float.MaxValue;
            for (int k = 0; k < face.tris.Count; k += 3)
            {
                Vector3 a = face.at[face.tris[k]], b = face.at[face.tris[k + 1]], c = face.at[face.tris[k + 2]];
                if ((a - s.at).sqrMagnitude > 4f) continue;
                for (int o = 0; o < 28; o++)
                {
                    float u = o % 7 / 6f, v = o / 7 / 3f * (1f - u);
                    least = Mathf.Min(least, (a + (b - a) * u + (c - a) * v - s.at).magnitude);
                }
            }
            if (least > s.size.x * 0.5f + 0.03f) loose++;
        }
        TestContext.Out?.WriteLine($"{loose} of {things.banks.stones.Count} stones hang loose");
        Assert.That(loose, Is.LessThanOrEqualTo(things.banks.stones.Count / 50));
    }

    [Test]
    public void ThePondAtItsHeadSpillsAndDoesNotStandInTheAir()
    {
        var course = land.courses[0];
        var pieces = RiverWater.Whole(land, new RiverThings(land, Color.black).stones);
        foreach (var piece in pieces.Where(p => !p.falls))
            for (int k = 0; k < piece.at.Count; k++)
            {
                var p = new Vector2(piece.at[k].x, piece.at[k].z);
                if ((p - course.steps[0].at).magnitude > 14f || land.stills[0].Out(p) < 0f) continue;
                Assert.That(piece.more[k].x, Is.LessThan(1.3f), $"{piece.more[k].x:0.0} m of water over the ground at {p}");
            }
        for (int k = 4; k < 40; k++)
        {
            var s = course.steps[k];
            if (course.falls.Exists(f => Mathf.Abs(f.lip - k) < 10)) continue;
            Assert.That(pieces.Exists(p => p.at.Exists(v => new Vector2(v.x - s.at.x, v.z - s.at.y).magnitude < 0.75f)), Is.True, $"water {k * 0.5f} m down from its head");
        }
    }

    [Test]
    public void StoppedItHandsNothingOver()
    {
        river.Begin().Wait();
        river.Look(At(40));
        river.Stop();
        Assert.That(System.Threading.SpinWait.SpinUntil(() => river.Working == 0, 20000), Is.True);
        while (river.Take(out _)) { }
        river.Look(At(40));
        Assert.That(river.Working, Is.Zero);
    }

    [Test]
    public void AwayFromTheRiverItsLandIsKnownToBeDry()
    {
        int wet = 0, dry = 0;
        for (float y = land.low.y - 90f; y < land.high.y + 90f; y += 3.7f)
            for (float x = land.low.x - 90f; x < land.high.x + 90f; x += 3.7f)
            {
                var p = new Vector2(x, y);
                bool near = land.stills.Exists(s => (p - s.at).magnitude < Mathf.Max(s.half.x, s.half.y) + 22f);
                for (int c = 0; c < land.courses.Count && !near; c++) near = land.Beside(p, c, out _);
                if (near) Assert.That(land.Reached(p), Is.True, $"{p}");
                if (land.Reached(p)) wet++;
                else dry++;
            }
        Assert.That(wet, Is.GreaterThan(500));
        Assert.That(dry, Is.GreaterThan(500));
    }

    [Test]
    public void TheRockOfAFallStandsBehindItsWaterAndIsTheSameRockFromAfar()
    {
        foreach (var fall in land.EveryFall)
        {
            var wall = land.walls.Where(w => w.sprayTo > 0f && !w.crag).OrderBy(w => (w.sprayFrom - fall.at).sqrMagnitude).First();
            var near = new RiverPieces.Piece();
            var far = new RiverPieces.Piece();
            RiverWallShape.Into(near, wall, Color.black, 0);
            RiverWallShape.Into(far, wall, Color.black, 2);
            Assert.That(far.tris.Count, Is.LessThan(near.tris.Count));
            Assert.That(far.at.Max(p => p.y), Is.EqualTo(near.at.Max(p => p.y)).Within(0.3f));
            foreach (var p in near.at)
                {
                var off = new Vector2(p.x, p.z) - fall.at;
                if (Vector2.Dot(off, fall.way) is > 0.6f and < 3f && Mathf.Abs(off.x * fall.way.y - off.y * fall.way.x) < fall.half * 0.8f) Assert.That(p.y, Is.LessThan(fall.foot + 0.5f), $"rock before the water at {p}");
            }
        }
    }
}
