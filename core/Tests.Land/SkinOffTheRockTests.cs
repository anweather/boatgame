// Worked ground gives way to broken rock cut out from under it (SkinOffTheRock, brief 671), on a made-up island whose rock is cut six metres down in its eastern half: the skin's squares there go, but not one a street lies in or by, nor one the rock lies close under, nor a wide pad.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class SkinOffTheRockTests
{
    const float Step = 4f;

    public sealed class CutInTheEast : IBrokenRock
    {
        readonly float half, deep;

        public CutInTheEast(float half, float deep) => (this.half, this.deep) = (half, deep);

        public RockChunks Chunks => null;
        public CliffPiece Piece(CliffKey key, out CliffSolid solid) => throw new System.NotSupportedException();
        public IReadOnlyList<(CliffKey key, CliffSolid solid)> Standing() => throw new System.NotSupportedException();
        public LooseStones Stones => null;
        public IReadOnlyList<FreshScar> Scars => null;
        public bool Hole(int i, int j) => i * Step - half >= 0f;
        public bool InHole(float x, float z) => x >= 0f;
        public bool Changed(float x, float z) => x >= 0f;
        public float Drawn(float x, float z) => 0f;
        public float TopAt(float x, float z, float from = float.MaxValue) => -deep;
        public float StandsAt(float x, float z) => -deep;
        public bool Seated(ref Vector3 at) => false;
    }

    sealed class AStreetInTheNorth : IWorkedLand
    {
        public List<FineArea> Fine(Vector2 centre) => null;
        public bool StreetWithin(Vector2 local, float away) => local.y > 20f - away;
    }

    static readonly Vector2 centre = new(1000f, -500f);
    const float Half = 40f;

    static FineArea Square(int i, int j) => new(centre + new Vector2((i + 0.5f) * Step - Half, (j + 0.5f) * Step - Half), Step * 0.5f, Step * 0.5f, 0f, true);

    static List<FineArea> Left(float deep, params FineArea[] areas)
    {
        var some = areas.ToList();
        SkinOffTheRock.GivesWay(some, new AStreetInTheNorth(), _ => 0f, centre, Half, Step, new CutInTheEast(Half, deep));
        return some;
    }

    [Test]
    public void ASquareOverCutRockGivesWay()
    {
        FineArea west = Square(3, 5), east = Square(12, 5);
        Assert.That(Left(6f, west, east).Select(a => a.centre), Is.EqualTo(new[] { west.centre }));
    }

    [Test]
    public void OneWithAStreetInItOrByItStays() => Assert.That(Left(6f, Square(12, 14), Square(12, 16)).Count, Is.EqualTo(2));

    [Test]
    public void OneTheRockLiesCloseUnderStays() => Assert.That(Left(0.8f, Square(12, 5)).Count, Is.EqualTo(1));

    [Test]
    public void AWidePadStays() => Assert.That(Left(6f, new FineArea(centre + new Vector2(10f, -10f), 9f, 7f, 20f)).Count, Is.EqualTo(1));
}
