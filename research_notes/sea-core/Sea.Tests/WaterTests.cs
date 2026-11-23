using System;
using System.Collections.Generic;
using Sea;
using Sea.Runner;
using Xunit;

namespace Sea.Tests
{
    /// <summary>The sea itself: a pure function, the same everywhere (D3), bounded and flowing.</summary>
    public class WaterTests
    {
        static SeaRules Rules => Scenarios.SeaRules;

        [Fact]
        public void TheSeaIsAPureFunction()
        {
            var a = new SeaState(Rules, 3, 40);
            var b = new SeaState(Rules, 3, 40);
            for (int i = 0; i < 50; i++)
            {
                double x = i * 7.3 - 100, z = i * -3.1 + 20, t = i * 0.77;
                Assert.Equal(a.Height(x, z, t), b.Height(x, z, t));
                Assert.Equal(a.Sample(x, z, t, 1).Velocity.X, b.Sample(x, z, t, 1).Velocity.X);
            }
        }

        [Theory]
        [InlineData(0)]
        [InlineData(2)]
        [InlineData(4)]
        public void TheSeaStaysWithinItsWaves(int strength)
        {
            var sea = new SeaState(Rules, strength, 0);
            double max = sea.Waves.MaxHeight, lo = 0, hi = 0, sum = 0;
            int n = 0;
            for (int i = 0; i < 400; i++)
                for (int j = 0; j < 20; j++)
                {
                    double h = sea.Height(i * 1.7, j * 5.3, j * 0.9);
                    lo = Math.Min(lo, h);
                    hi = Math.Max(hi, h);
                    sum += h;
                    n++;
                }
            Assert.InRange(hi, 0, max + 1e-9);
            Assert.InRange(lo, -max - 1e-9, 0);
            // Gerstner crests are sharp and troughs broad, so the surface at a fixed point
            // averages a little below the still level, never above it.
            Assert.InRange(sum / n, -0.15 * max, 0.02 * max);
        }

        [Fact]
        public void StrongerWindMeansBiggerSeas()
        {
            double last = -1;
            for (int s = 0; s < Rules.strengths.Length; s++)
            {
                double h = new SeaState(Rules, s, 0).Waves.MaxHeight;
                Assert.True(h > last, $"strength {s} waves {h} not above {last}");
                last = h;
            }
        }

        [Fact]
        public void WaterRisesUnderACrestAndMovesWithTheWave()
        {
            // At a crest the water moves forward with the wave; in a trough, back.
            var sea = new SeaState(Rules, 4, 180); // wind from -X: waves run toward +X
            double bestH = double.MinValue, bestX = 0, lowH = double.MaxValue, lowX = 0;
            for (double x = 0; x < 140; x += 0.25)
            {
                double h = sea.Height(x, 0, 0);
                if (h > bestH) { bestH = h; bestX = x; }
                if (h < lowH) { lowH = h; lowX = x; }
            }
            Assert.True(sea.Sample(bestX, 0, 0, 0).Velocity.X > 0, "water at the crest moves with the waves");
            Assert.True(sea.Sample(lowX, 0, 0, 0).Velocity.X < 0, "water in the trough moves against them");
        }

        [Fact]
        public void WaterMovesLessDeepDown()
        {
            var sea = new SeaState(Rules, 3, 0);
            double top = sea.Sample(3, 4, 5, 0).Velocity.Length, deep = sea.Sample(3, 4, 5, 10).Velocity.Length;
            Assert.True(deep < top * 0.5, $"{deep} at 10 m vs {top} at the surface");
        }

        [Fact]
        public void HullMeshesAreClosedAndFaceOut()
        {
            foreach (var boat in Scenarios.BoatRules.boats)
                foreach (var piece in boat.pieces)
                {
                    var m = HullBuilder.Build(piece);
                    Assert.True(m.Volume() > 0, $"{boat.id}: faces point in");
                    var edges = new Dictionary<(int, int), int>();
                    for (int i = 0; i < m.Triangles.Count; i += 3)
                        for (int e = 0; e < 3; e++)
                        {
                            int a = m.Triangles[i + e], b = m.Triangles[i + (e + 1) % 3];
                            var key = (Math.Min(a, b), Math.Max(a, b));
                            edges[key] = edges.TryGetValue(key, out int c) ? c + 1 : 1;
                        }
                    // A closed mesh uses every edge twice (welded vertices only, so the box
                    // faces' own grids count; any edge used once is a hole).
                    int open = 0;
                    foreach (var kv in edges) if (kv.Value == 1) open++;
                    if (piece.kind != "box") Assert.Equal(0, open);
                }
        }

        [Fact]
        public void ABoxHasItsVolume()
        {
            Assert.Equal(2.0 * 3.0 * 0.5, HullBuilder.Box(2, 0.5, 3).Volume(), 6);
        }
    }
}
