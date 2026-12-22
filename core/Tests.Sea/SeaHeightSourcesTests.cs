// The water added to the sea for a while as plain sums (R47, SeaHeightSources, its plain part out of the drawn): the sources' heights add, a source that can break breaks the sum past its steepness, one that is over drops out by itself, and the rings drawn are those that break first and then the nearest fronts.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class SeaHeightSourcesTests
{
    sealed class Bump : ISeaHeightSource
    {
        public float height, steep, breaksOver;
        public double until = double.PositiveInfinity;
        public bool Over(double world) => world >= until;
        public float HeightAt(Vector3 at, double world) => height;
        public Vector3 FlowAt(Vector3 at, double world) => Vector3.up * height;
        public bool DrawnRing(double world, out Vector4 place, out Vector4 crest, out Vector4 way, out Vector4 more, out float white)
        {
            place = crest = way = more = Vector4.zero;
            white = 0f;
            return false;
        }
        public float SteepnessAt(Vector3 at, double world) => steep;
        public float BreaksOver => breaksOver;
        public Vector3 CrestVelocity => Vector3.forward;
        public DeckBreak Deck => new DeckBreak(1f, 2f, 3f, 4f);
        public void AddAt(Vector3 at, double world, ref SeaSourceSample sample)
        {
            sample.height += height;
            sample.flow += FlowAt(at, world);
        }
        public bool Misses(Vector3 least, Vector3 most, double world) => false;
    }

    [SetUp]
    public void Clear() => SeaHeightSources.Clear();

    [TearDown]
    public void Leave() => SeaHeightSources.Clear();

    [Test]
    public void HeightsAddAndABreakerBreaksTheSumPastItsSteepness()
    {
        var ring = new Bump { height = 0.5f, steep = 0.2f };
        var rogue = new Bump { height = 1f, steep = 0.3f, breaksOver = 0.4f };
        SeaHeightSources.Add(ring);
        Assert.That(SeaHeightSources.CanBreak, Is.False);
        Assert.That(SeaHeightSources.BreakingAt(Vector3.zero, 0.0), Is.EqualTo(0f));
        SeaHeightSources.Add(rogue);
        SeaHeightSources.Add(rogue);
        Assert.That(SeaHeightSources.Count, Is.EqualTo(2));
        Assert.That(SeaHeightSources.HeightAt(Vector3.zero, 0.0), Is.EqualTo(1.5f));
        Assert.That(SeaHeightSources.CanBreak, Is.True);
        Assert.That(SeaHeightSources.BreakingAt(Vector3.zero, 0.0), Is.EqualTo(1f).Within(1e-6f), "0.5 of steepness past 0.4 is past the band");
        Assert.That(SeaHeightSources.Deck.Spray, Is.EqualTo(4f));
        Assert.That(SeaHeightSources.CrestVelocity, Is.EqualTo(Vector3.forward));
        var height = new[] { 1f, 2f };
        var velocity = new Vector3[2];
        SeaHeightSources.AddTo(new[] { Vector3.zero, Vector3.one }, 2, 0.0, height, velocity);
        Assert.That(height, Is.EqualTo(new[] { 2.5f, 3.5f }));
        Assert.That(velocity[1], Is.EqualTo(Vector3.up * 1.5f));
    }

    [Test]
    public void ASourceThatIsOverDropsOut()
    {
        SeaHeightSources.Add(new Bump { height = 1f, until = 5.0 });
        SeaHeightSources.Add(new Bump { height = 2f });
        Assert.That(SeaHeightSources.DropOver(4.0), Is.EqualTo(0));
        Assert.That(SeaHeightSources.DropOver(5.0), Is.EqualTo(1));
        Assert.That(SeaHeightSources.HeightAt(Vector3.zero, 5.0), Is.EqualTo(2f));
    }

    [Test]
    public void TheRingsDrawnBreakFirstThenNearest()
    {
        var rings = new List<(bool breaks, Vector4 place)>
        {
            (false, new Vector4(0f, 0f, 100f, 1f)),
            (false, new Vector4(0f, 0f, 5f, 1f)),
            (true, new Vector4(0f, 0f, 500f, 1f)),
        };
        Assert.That(SeaHeightSources.RingsToDraw(rings, Vector2.zero, 2), Is.EqualTo(new[] { 2, 1 }));
    }
}
