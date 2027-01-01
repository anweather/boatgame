// What an island's near rock is made of once it has looked again (CliffsLater, brief 716): a block of rock there is only since stone fell higher than any had been is made and handed over with the others, and till the second look is over it is not done, so that nobody asks for the blocks while it still adds to them.
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using NUnit.Framework;
using UnityEngine;

public class CliffsLaterTests
{
    static readonly CliffKey low = new(CliffKey.Feet, 0, -1, 0), high = new(CliffKey.Feet, 0, 0, 0);

    sealed class Listed : RockChunks
    {
        public Listed(params CliffKey[] keys)
        {
            for (int level = 0; level < CliffKey.Levels; level++) List(level, keys.Where(k => k.level == level));
        }

        public override int KeptTo => CliffKey.Feet;
        public override bool Solids => true;
        public override CliffKey Over(CliffKey key) => key.Coarser;
        public override float Away(CliffKey key, Vector3 eye) => key.Away(eye);
        public override float Within(CliffKey key) => 0f;
        public override float Till(CliffKey key) => 0f;
    }

    sealed class StoneFalls : IBrokenRock, ILooksAgain
    {
        public readonly ManualResetEventSlim may = new();
        public RockChunks Chunks { get; } = new Listed(low.Coarser, low);

        public void LookAgain()
        {
            may.Wait();
            Chunks.Add(new[] { high.Coarser, high, low });
        }

        public CliffPiece Piece(CliffKey key, out CliffSolid solid)
        {
            solid = new CliffSolid { key = key, at = new Vector3[0], tris = new int[0], stones = new List<CliffStone>() };
            var none = new CliffPiece.Part { corners = new CliffPiece.Corner[0], tris = new int[0] };
            return new CliffPiece { key = key, rock = none, ground = none };
        }

        public IReadOnlyList<(CliffKey key, CliffSolid solid)> Standing() => throw new System.NotSupportedException();
        public LooseStones Stones => null;
        public IReadOnlyList<FreshScar> Scars => null;
        public bool Hole(int i, int j) => true;
        public bool InHole(float x, float z) => true;
        public bool Changed(float x, float z) => true;
        public float Drawn(float x, float z) => 0f;
        public float TopAt(float x, float z, float from = float.MaxValue) => 0f;
        public float StandsAt(float x, float z) => 0f;
        public bool Seated(ref Vector3 at) => false;
    }

    static (StoneFalls rock, CliffsLater later) Begun()
    {
        var rock = new StoneFalls();
        return (rock, new CliffsLater(null, rock, rock.Chunks.At(CliffKey.Feet)));
    }

    [Test]
    public void ABlockOnlySinceStoneFellIsMadeToo()
    {
        var (rock, later) = Begun();
        rock.may.Set();
        later.Begin().Wait();
        var had = new List<CliffKey>();
        while (!later.Done)
        {
            Assert.That(later.Take(out var one));
            had.Add(one.key);
        }
        Assert.That(had, Is.EqualTo(new[] { low, high }));
        Assert.That(rock.Chunks.Listed(high) && rock.Chunks.Under(high.Coarser).Contains(high), "and the island knows it has it");
    }

    [Test]
    public void TillItHasLookedItIsNotDone()
    {
        var (rock, later) = Begun();
        var making = later.Begin();
        Assert.That(later.Done, Is.False);
        Assert.That(later.Left, Is.EqualTo(1), "what it knows of");
        rock.may.Set();
        making.Wait();
        Assert.That((later.Done, later.Left), Is.EqualTo((false, 2)));
        Assert.That(later.Whole().Select(h => h.key), Is.EqualTo(new[] { low, high }));
    }
}
