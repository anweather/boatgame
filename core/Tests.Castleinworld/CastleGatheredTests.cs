using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using NUnit.Framework;
using UnityEngine;

// The castle town's squares gathered into pieces (691): every square in one piece at each fineness it is shown at, a block changed from one set to the next without a hole or a thing drawn twice, a piece's packed mesh the very triangles of its squares, and far fewer pieces than squares.
public class CastleGatheredTests
{
    static readonly Lazy<CastlePieces> town = new(() =>
    {
        var plan = new CastlePlan(CastleRecipe.Kept("castle"));
        return new CastlePieces(new CastleTown(plan).Faces, plan);
    });

    static IEnumerable<List<CastlePieces.Square>> Blocks(IEnumerable<CastlePieces.Square> squares) => squares.GroupBy(s => (CastleGathered.Block(s.x), CastleGathered.Block(s.z))).Select(g => g.ToList());

    static List<CastlePieces.Square> Ground() => Enumerable.Range(-6, 12).SelectMany(x => Enumerable.Range(-6, 12).Where(z => (x * 7 + z * 3) % 11 != 0).Select(z => new CastlePieces.Square(x, z) { low = new Vector3(x * 40f, 0f, z * 40f), high = new Vector3(x * 40f + 40f, 5f + Seeded.Unit(x, z) * 60f, z * 40f + 40f) })).ToList();

    static List<(CastlePieces.Square, float)> From(List<CastlePieces.Square> block, Vector3 eye) => block.ConvertAll(s => (s, s.Away(eye)));

    static void Once(List<CastlePieces.Square> block, IReadOnlyList<CastleGathered.Piece> pieces, Func<CastlePieces.Square, int[]> at)
    {
        foreach (var s in block)
            for (int level = 0; level < CastlePieces.Levels; level++)
                Assert.That(pieces.Count(p => p.level == level && p.Holds(s.x, s.z)), Is.EqualTo(at(s).Contains(level) ? 1 : 0), $"square {s.x}:{s.z} at fineness {level}");
    }

    [Test]
    public void EverySquareIsInOnePieceAtEachFinenessItIsShownAt()
    {
        var squares = Ground();
        for (int k = 0; k < 400; k++)
        {
            var eye = new Vector3(Seeded.Unit(k, 1) * 3000f - 1500f, Seeded.Unit(k, 2) * 80f, Seeded.Unit(k, 3) * 700f - 350f);
            foreach (var block in Blocks(squares))
            {
                var pieces = new List<CastleGathered.Piece>();
                CastleGathered.Cover(From(block, eye), pieces);
                Once(block, pieces, s => CastlePieces.Shown(s.Away(eye)));
                Assert.That(pieces.All(p => p.wide <= CastleGathered.Widest[p.level]));
            }
        }
    }

    [TestCase(0.08f, 3)]
    [TestCase(2f, 40)]
    public void ABlockChangesWithNoHoleAndNothingTwiceHoweverSlowlyItsPiecesCome(float pace, int slow)
    {
        foreach (var block in Blocks(Ground()))
        {
            var turn = new CastleBlock();
            var made = new Dictionary<CastleGathered.Piece, int>();
            var atTurn = new Dictionary<CastlePieces.Square, int[]>();
            int turns = 0, most = 0;
            Vector3 asked = default;
            for (int f = 0; f < 1600; f++)
            {
                var eye = new Vector3(-600f + f * pace * 0.75f, 1.7f, 60f * Mathf.Sin(f * 0.004f));
                var was = turn.Next;
                turn.Asks(From(block, eye));
                if (!ReferenceEquals(was, turn.Next)) asked = eye;
                foreach (var p in turn.Next) made.TryAdd(p, f + slow);
                if (turn.Next.All(p => made[p] <= f) && turn.Turns())
                {
                    turns++;
                    foreach (var s in block) atTurn[s] = CastlePieces.Shown(s.Away(asked));
                }
                foreach (var p in made.Keys.Where(p => turn.LetsGo(p, block.Where(s => p.Holds(s.x, s.z)).Min(s => s.Away(eye)))).ToList()) made.Remove(p);
                if (turns == 0) continue;
                Assert.That(turn.Shown.All(made.ContainsKey), "a piece that is shown was let go");
                Once(block, turn.Shown, s => atTurn[s]);
                most = Mathf.Max(most, made.Keys.Where(p => !turn.Next.Contains(p)).SelectMany(p => block.Where(s => p.Holds(s.x, s.z)).Select(s => (p.level, s))).GroupBy(q => q).Select(g => g.Count()).DefaultIfEmpty(0).Max());
            }
            Assert.That(turns, Is.GreaterThan(0));
            Assert.That(most, Is.LessThanOrEqualTo(1), "a square is kept twice at one fineness");
        }
    }

    [Test]
    public void AFastFlightDoesNotKeepABlockWaiting()
    {
        var block = Blocks(Ground()).First(b => b.Count > 12);
        var turn = new CastleBlock();
        int turns = 0, since = 0, longest = 0;
        for (int f = 0; f < 900; f++)
        {
            turn.Asks(From(block, new Vector3(-900f + f * 2f, 20f, 0f)));
            since = ReferenceEquals(turn.Next, turn.Shown) ? 0 : since + 1;
            longest = Mathf.Max(longest, since);
            if (since < 30 || !turn.Turns()) continue;
            turns++;
            since = 0;
        }
        Assert.That(turns, Is.GreaterThan(4));
        Assert.That(longest, Is.LessThanOrEqualTo(30));
    }

    [Test]
    public void AStillEyeAsksForNothingMore()
    {
        var block = Blocks(Ground()).First();
        var turn = new CastleBlock();
        Assert.That(turn.Asks(From(block, Vector3.zero)));
        Assert.That(turn.Turns());
        Assert.That(turn.Asks(From(block, Vector3.zero)));
        Assert.That(turn.Turns(), Is.False);
    }

    static IEnumerable<string> Triangles(CastlePacked p) => p.parts.SelectMany(part => Enumerable.Range(0, part.count / 3).Select(t => $"{part.look} {part.tone} " + string.Join(" ", Enumerable.Range(0, 3).Select(k => p.corners[p.At(part.from + t * 3 + k)]).Select(c => $"{c.at.x:R},{c.at.y:R},{c.at.z:R};{c.way.x:R},{c.way.y:R},{c.way.z:R};{c.uv.x:R},{c.uv.y:R}"))));

    static IEnumerable<string> Triangles(IEnumerable<CastlePieces.Skin> skins) => skins.SelectMany(s => Enumerable.Range(0, s.tris.Count / 3).Select(t => $"{s.look} {(CastleLooks.AtEveryDistance(s.look) ? 0 : s.tone)} " + string.Join(" ", Enumerable.Range(0, 3).Select(k => s.tris[t * 3 + k]).Select(c => $"{s.at[c].x:R},{s.at[c].y:R},{s.at[c].z:R};{s.ways[c].x:R},{s.ways[c].y:R},{s.ways[c].z:R};{s.uvs[c].x:R},{s.uvs[c].y:R}"))));

    [Test]
    public void APackedPieceIsTheVeryTrianglesOfItsSquares()
    {
        var pieces = town.Value;
        foreach (var block in Blocks(pieces.squares).OrderByDescending(b => b.Sum(s => s.high.y - s.low.y)).Take(2))
            for (int level = 0; level < CastlePieces.Levels; level++)
            {
                var some = block.Take(level < 2 ? 2 : 16).ToList();
                var packed = CastlePacked.Of(pieces.Cut(some, level));
                Assert.That(Triangles(packed).OrderBy(t => t, StringComparer.Ordinal), Is.EqualTo(some.SelectMany(s => Triangles(pieces.Cut(s, level))).OrderBy(t => t, StringComparer.Ordinal)), $"at fineness {level}");
                Assert.That(packed.parts.Select(p => (p.look, p.tone)), Is.Unique);
            }
    }

    [Test]
    public void ItsPartsLieOneAfterAnotherAndAPaneLast()
    {
        var pieces = town.Value;
        int panes = 0, joined = 0;
        foreach (var s in pieces.squares)
        {
            var p = CastlePacked.Of(pieces.Cut(s, CastlePieces.Near));
            int at = 0;
            foreach (var part in p.parts)
            {
                Assert.That(part.from, Is.EqualTo(at));
                at += part.count;
            }
            Assert.That(at, Is.EqualTo(p.Indices));
            int pane = Array.FindIndex(p.parts, x => !CastlePacked.Shades(x.look));
            if (pane < 0) continue;
            panes++;
            Assert.That(p.parts.Skip(pane).All(x => !CastlePacked.Shades(x.look)));
            joined += pane;
        }
        Assert.That(panes, Is.GreaterThan(5));
        Assert.That(joined, Is.GreaterThan(panes * 5));
    }

    [Test]
    public void ACornerLiesAsUnityReadsIt()
    {
        Assert.That(Marshal.SizeOf<CastlePacked.Corner>(), Is.EqualTo(32));
        Assert.That(new[] { "at", "way", "uv" }.Select(n => Marshal.OffsetOf<CastlePacked.Corner>(n).ToInt32()), Is.EqualTo(new[] { 0, 12, 24 }));
    }

    [Test]
    public void FromTheBayTheTownIsAFourthOfThePieces()
    {
        var eye = new Vector3(700f, 3f, 118f);
        var pieces = new List<CastleGathered.Piece>();
        foreach (var block in Blocks(town.Value.squares)) CastleGathered.Cover(From(block, eye), pieces);
        TestContext.Out.WriteLine($"{pieces.Count} pieces for {town.Value.squares.Count} squares");
        Assert.That(pieces.Count, Is.LessThan(town.Value.squares.Count / 4));
    }
}
