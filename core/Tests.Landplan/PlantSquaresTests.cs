// A big island's plants a square at a time (PlantSquares, #1727), on a made-up jungle of 600 m: a square holds the same plants to the bit whichever was made before it, in whatever order and by whatever planting of the same seed; nothing stands in another's room, across the squares' edges too; as many of each kind as when the whole island is planted at once, and no more or fewer by the edges; all that has a trunk laid with the island.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class PlantSquaresTests
{
    const int N = 351;
    const float Half = 700f, Step = Half * 2f / (N - 1), Radius = 600f;

    sealed class Mound : IMadeGround
    {
        public static float High(Vector2 p)
        {
            float r = p.magnitude / Radius;
            return r < 1f ? 1f + 40f * (1f - r) + 2f * Mathf.Sin(p.x * 0.02f) * Mathf.Cos(p.y * 0.025f) * (1f - r) : 1f - (r - 1f) * 60f;
        }

        public float Shape(Vector2 local, out float coral, out float rock, out float ashore)
        {
            coral = rock = 0f;
            ashore = Radius - local.magnitude;
            return High(local);
        }

        public MadeLook UnderAt(Vector2 local, out float sand)
        {
            sand = 0f;
            return GroundAt(local);
        }

        public MadeLook GroundAt(Vector2 p) => High(p) < 0f ? MadeLook.Sea : p.magnitude > Radius - 20f ? MadeLook.Beach : p.magnitude > 250f ? MadeLook.Low : MadeLook.Mid;

        public Vector3 WayAt(Vector2 local) => Vector3.zero;
        public Color Look(MadeLook look) => Color.white;
        public Color Look(MadeLook look, Vector2 local) => Color.white;
        public Color LookAt(Vector2 local) => Color.white;
        public Color Stone(IslandRocks.Kind kind) => Color.white;
        public float Peak => 41f;
        public IReadOnlyList<WornPath> WornPaths(int seed) => Array.Empty<WornPath>();
    }

    static IslandPlanting Planted(bool bySquares, string biome = "jungle", int seed = 7)
    {
        var heights = new float[N * N];
        for (int k = 0; k < heights.Length; k++) heights[k] = Mound.High(new Vector2(-Half + k % N * Step, -Half + k / N * Step));
        var planted = new PlantedIsland { biome = biome, seed = seed, weatherFrom = new Vector2(0.8f, 0.6f), peak = 41f, view = Vector2.zero, bySquares = bySquares };
        planted.trodden.Add(new List<Vector2> { new(0f, -590f), new(0f, -300f), new(9f, -40f), Vector2.zero });
        for (int k = 1; k < 4; k++) planted.Add(planted.trodden[0][k - 1], planted.trodden[0][k], PlantedIsland.TroddenHalf);
        return IslandPlanting.Lay(planted, new Mound(), heights, N, Step, Half, new List<Vector3> { new(100f, 100f, 6f) });
    }

    static readonly Lazy<IslandPlanting> squares = new(() => Planted(true)), whole = new(() => Planted(false));

    static List<(int x, int z)> Every(IslandPlanting planting)
    {
        int half = planting.squares.Across / 2;
        return (from z in Enumerable.Range(-half, 2 * half) from x in Enumerable.Range(-half, 2 * half) select (x, z)).ToList();
    }

    static readonly Lazy<List<PlantedPiece>> all = new(() => squares.Value.pieces.Concat(Every(squares.Value).AsParallel().AsOrdered().SelectMany(s => squares.Value.squares.Low(s.x, s.z))).ToList());

    static string Said(PlantedPiece p) => FormattableString.Invariant($"{p.kind} {p.shape} {p.at.x:R} {p.at.y:R} {p.at.z:R} {p.size:R} {p.high:R} {p.turn:R} {p.stem:R} {p.up.x:R} {p.up.y:R} {p.up.z:R}");

    [Test]
    public void ASquareIsTheSameWhateverWasMadeBeforeIt()
    {
        var first = Planted(true);
        var second = GridRows.Serially(() => Planted(true));
        Assert.AreEqual(first.pieces.Select(Said), second.pieces.Select(Said));
        var asked = new[] { (0, 0), (1, 0), (-2, 3), (0, 1), (-1, -4) };
        var one = asked.ToDictionary(s => s, s => first.squares.Low(s.Item1, s.Item2).Select(Said).ToList());
        foreach (var s in asked.Reverse()) Assert.AreEqual(one[s], second.squares.Low(s.Item1, s.Item2).Select(Said).ToList(), s.ToString());
        Assert.Greater(one[(0, 1)].Count, 1000);
    }

    [Test]
    public void NothingStandsInAnothersRoom()
    {
        var rules = PlantRules.Of("jungle").GroupBy(r => r.kind).ToDictionary(g => g.Key, g => g.Min(r => r.room));
        var cells = new Dictionary<(int, int), List<PlantedPiece>>();
        (int, int) Of(PlantedPiece p) => (Mathf.FloorToInt(p.at.x / 8f), Mathf.FloorToInt(p.at.z / 8f));
        int close = 0;
        foreach (var p in all.Value)
        {
            if (!rules.TryGetValue(p.kind, out float room) || room <= 0f) continue;
            var (i, j) = Of(p);
            for (int y = j - 1; y <= j + 1; y++)
                for (int x = i - 1; x <= i + 1; x++)
                    if (cells.TryGetValue((x, y), out var near))
                        foreach (var o in near)
                            if ((o.Local - p.Local).magnitude < rules[p.kind] * p.size + rules[o.kind] * o.size - 1e-3f) close++;
            if (!cells.TryGetValue((i, j), out var mine)) cells[(i, j)] = mine = new List<PlantedPiece>();
            mine.Add(p);
        }
        Assert.AreEqual(0, close);
        Assert.IsTrue(all.Value.All(p => (p.Local - new Vector2(100f, 100f)).magnitude >= 6f), "nothing in the rock");
    }

    [Test]
    public void AsManyOfEachKindAsPlantedAllAtOnce()
    {
        var now = all.Value.GroupBy(p => p.kind).ToDictionary(g => g.Key, g => g.Count());
        foreach (var g in whole.Value.pieces.GroupBy(p => p.kind).Where(g => g.Count() > 400))
        {
            TestContext.Out?.WriteLine($"{g.Key}: {g.Count()} at once, {now[g.Key]} by squares");
            Assert.That(now[g.Key] / (float)g.Count(), Is.InRange(0.93f, 1.07f), g.Key.ToString());
        }
    }

    [Test]
    public void NoSeamShowsAtTheSquaresEdges()
    {
        const float strip = 3f;
        float Off(float at) => Mathf.Min(Mathf.Repeat(at, PlantSquares.Wide), PlantSquares.Wide - Mathf.Repeat(at, PlantSquares.Wide));
        var inland = all.Value.Where(p => p.at.x * p.at.x + p.at.z * p.at.z < 500f * 500f).ToList();
        float share = inland.Count(p => Off(p.at.x) < strip) / (float)inland.Count, wanted = 0f, across = 0f;
        for (float x = -500f; x < 500f; x += 0.25f)
        {
            float tall = Mathf.Sqrt(500f * 500f - x * x);
            across += tall;
            if (Off(x) < strip) wanted += tall;
        }
        TestContext.Out?.WriteLine($"{share:0.0000} of the plants stand by an edge, {wanted / across:0.0000} of the ground");
        Assert.AreEqual(1f, share / (wanted / across), 0.05f);
    }

    [Test]
    public void AllThatHasATrunkIsLaidWithTheIsland()
    {
        Assert.Greater(squares.Value.pieces.Count(p => p.stem > 0f), 1000);
        Assert.IsFalse(all.Value.Skip(squares.Value.pieces.Count).Any(p => p.stem > 0f || PlantSquares.SeenFar(p.kind)));
    }
}
