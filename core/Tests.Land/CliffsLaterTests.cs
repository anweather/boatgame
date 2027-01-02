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

        bool fell;

        int asking;
        bool aside;

        public readonly List<string> order = new();

        public System.Action Aside()
        {
            aside = true;
            order.Add("aside");
            return () =>
            {
                Assert.That(asking, Is.Zero, "given back while a first solid was still being made");
                aside = false;
                order.Add("given back");
            };
        }

        public void LookAgain()
        {
            order.Add(aside || asking > 0 ? "looks into what was set aside" : "looks");
            may.Wait();
            fell = true;
            Chunks.Add(new[] { high.Coarser, high, low });
        }

        public CliffPiece Piece(CliffKey key, out CliffSolid solid)
        {
            Interlocked.Increment(ref asking);
            Thread.Sleep(20);
            Interlocked.Decrement(ref asking);
            var high = fell ? Vector3.up : Vector3.zero;
            solid = new CliffSolid { key = key, at = new[] { high, high + Vector3.forward, high + Vector3.right }, tris = new[] { 0, 1, 2 }, stones = new List<CliffStone>() };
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
    public void TheLookBeginsOnlyWhenEveryFirstSolidIsMadeAndTheMemoryGivenBack()
    {
        var (rock, later) = Begun();
        rock.may.Set();
        later.Whole();
        Assert.That(rock.order, Is.EqualTo(new[] { "aside", "given back", "looks" }));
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
    public void OneStandsOnTheRockAsItIsWhileTheLookGoesOn()
    {
        var (rock, later) = Begun();
        var making = later.Begin();
        CliffSolid stands = null;
        Assert.That(SpinWait.SpinUntil(() => later.TakeFirst(out stands), 5000), "solid before the look is over");
        Assert.That((stands.key, stands.at[0].y, later.Settled), Is.EqualTo((low, 0f, false)));
        Assert.That(later.Take(out _), Is.False, "its own piece waits for the look");
        rock.may.Set();
        making.Wait();
        Assert.That(later.TakeFirst(out _), Is.False, "once only");
        Assert.That(later.Take(out var own) && own.key.Equals(low) && own.solid.at[0].y == 1f, "then its own piece, with the stone that fell");
        Assert.That(later.Left, Is.EqualTo(1), "what one stood on first is not counted");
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
