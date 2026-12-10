using System.Collections.Generic;
using UnityEngine;

// What lies on the test ground (C143's overnight rounds): its stones and its tufts, each placed by a fixed hash of the place in a cell a little under a metre and kept by how likely the ground there makes it, never a seed. Stones gather where water and slope put them (the gullies' floors, steep ground, the foot of the cut bank, the shingle bar's pebbles, the blocks fallen from the crags onto their talus, biggest nearest the face) with a few field stones in the grass, sizes many small and few large; tussocks of grass in the lush grass and hollows, rushes by the water and in wet hollows, none on bare earth, worn lines or under the water; a stone laid by hand (a wall's, a house's face, a step) marked laid, drawn weathered and lichened, and may lean along its length (tilt); a step's tread marked worn, its top walked pale and bare of lichen.
public enum TestTuftKind { Tussock, Rush, Fern, Nettle, Dock }

public readonly struct TestStone
{
    public readonly Vector3 at;
    public readonly float size, flat, turn, tone, deep, tilt;
    public readonly int shape;
    public readonly bool laid, dark, worn;

    public TestStone(Vector3 at, float size, float flat, float turn, float tone, int shape, float deep = 0f, float tilt = 0f, bool laid = false, bool dark = false, bool worn = false)
    {
        this.worn = worn;
        this.dark = dark;
        this.tilt = tilt;
        this.laid = laid;
        this.deep = deep;
        this.at = at;
        this.size = size;
        this.flat = flat;
        this.turn = turn;
        this.tone = tone;
        this.shape = shape;
    }
}

public readonly struct TestTuft
{
    public readonly Vector3 at;
    public readonly float wide, high, turn, tone;
    public readonly TestTuftKind kind;

    public TestTuft(Vector3 at, float wide, float high, float turn, float tone, TestTuftKind kind)
    {
        this.at = at;
        this.wide = wide;
        this.high = high;
        this.turn = turn;
        this.tone = tone;
        this.kind = kind;
    }
}

public sealed class TestGroundScatter
{
    public const float Cell = 0.7f;
    public const int Shapes = 6, Slabs = 4, Pebbles = 6;
    public readonly List<TestStone> stones = new();
    public readonly List<TestTuft> tufts = new();
    public readonly List<TestTree> trees = new();

    public static TestGroundScatter Make()
    {
        int n = Mathf.CeilToInt(TestGround.Size / Cell);
        var rows = new TestGroundScatter[n];
        System.Threading.Tasks.Parallel.For(0, n, j =>
        {
            var row = new TestGroundScatter();
            for (int i = 0; i < n; i++) row.Place(i, j);
            rows[j] = row;
        });
        var all = new TestGroundScatter();
        foreach (var row in rows)
        {
            all.stones.AddRange(row.stones);
            all.tufts.AddRange(row.tufts);
        }
        all.Crags();
        return all;
    }

    void Crags()
    {
        for (int c = 0; c < TestGround.Crags.Length; c++)
        {
            var (at, half, high, facing) = TestGround.Crags[c];
            float a = facing * Mathf.Deg2Rad;
            var down = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
            var side = new Vector2(down.y, -down.x);
            int count = Mathf.RoundToInt(half * high * 0.9f);
            for (int k = 0; k < count; k++)
            {
                float s = TestGround.Hash(c, k, 501) * half * 1.1f;
                float u = TestGround.Hash(c, k, 502) * 0.5f + 0.5f;
                var p = at + side * s + down * (u * u * 2.2f * high - 2f);
                float scree = TestGround.Scree01(p.x, p.y);
                if (scree < 0.15f || TestGround.Rock01(p.x, p.y) > 0.6f) continue;
                float big = (TestGround.Hash(c, k, 503) * 0.5f + 0.5f) * scree;
                float size = Mathf.Lerp(0.3f, 0.55f * high, big * big * big);
                stones.Add(new TestStone(new Vector3(p.x, TestGround.Height(p.x, p.y) - 0.25f * size, p.y), size, 0.5f + 0.35f * (TestGround.Hash(c, k, 504) * 0.5f + 0.5f),
                    TestGround.Hash(c, k, 505) * 180f, 0.3f + 0.4f * (TestGround.Hash(c, k, 506) * 0.5f + 0.5f), Mathf.Abs((int)(TestGround.Hash(c, k, 507) * 1000f)) % Shapes));
            }
        }
    }

    void Place(int i, int j)
    {
        float x = (i + 0.5f + 0.45f * TestGround.Hash(i, j, 401)) * Cell, z = (j + 0.5f + 0.45f * TestGround.Hash(i, j, 402)) * Cell;
        float h = TestGround.Height(x, z);
        if (h < TestGround.Water - 0.15f) return;
        float slope = TestGround.Slope(x, z), hollow = TestGround.Hollow(x, z);
        var look = TestGround.Look(x, z, h, slope, hollow);
        var river = TestGround.RiverAt(x, z);
        float roll = TestGround.Hash(i, j, 403) * 0.5f + 0.5f;
        float stone = StoneChance(x, z, slope, look, river);
        if (look.shingle > 0.3f)
            for (int k = 0; k < Pebbles; k++)
            {
                if (TestGround.Hash(i, j, 451 + k) * 0.5f + 0.5f > look.shingle) continue;
                float px = (i + 0.5f + 0.5f * TestGround.Hash(i, j, 461 + k)) * Cell, pz = (j + 0.5f + 0.5f * TestGround.Hash(i, j, 471 + k)) * Cell;
                float u = TestGround.Hash(i, j, 481 + k) * 0.5f + 0.5f, ph = TestGround.Height(px, pz);
                if (ph < TestGround.Water - 0.1f) continue;
                stones.Add(new TestStone(new Vector3(px, ph, pz), Mathf.Lerp(0.03f, 0.12f, u * u), 0.4f + 0.3f * u, u * 977f % 180f,
                    TestGround.Hash(i, j, 491 + k) * 0.5f + 0.5f, k % Shapes));
            }
        if (roll < stone)
        {
            bool pebble = look.shingle > 0.3f;
            float u = TestGround.Hash(i, j, 404) * 0.5f + 0.5f;
            float size = pebble ? Mathf.Lerp(0.05f, 0.22f, u * u) : Mathf.Lerp(0.08f, 0.95f, u * u * u * u);
            stones.Add(new TestStone(new Vector3(x, h, z), size, 0.45f + 0.35f * (TestGround.Hash(i, j, 405) * 0.5f + 0.5f), TestGround.Hash(i, j, 406) * 180f,
                TestGround.Hash(i, j, 407) * 0.5f + 0.5f, Mathf.Abs((int)(TestGround.Hash(i, j, 408) * 1000f)) % Shapes));
            return;
        }
        float tuft = TuftChance(x, z, h, hollow, look, river, out var kind);
        if (roll > 1f - tuft)
        {
            float u = TestGround.Hash(i, j, 409) * 0.5f + 0.5f;
            float wide = kind == TestTuftKind.Rush ? Mathf.Lerp(0.2f, 0.45f, u) : Mathf.Lerp(0.15f, 0.5f, u * u);
            float high = kind == TestTuftKind.Rush ? Mathf.Lerp(0.5f, 0.95f, u) : wide * Mathf.Lerp(0.8f, 1.4f, TestGround.Hash(i, j, 410) * 0.5f + 0.5f);
            tufts.Add(new TestTuft(new Vector3(x, h, z), wide, high, TestGround.Hash(i, j, 411) * 180f, TestGround.Hash(i, j, 412) * 0.5f + 0.5f, kind));
        }
    }

    public static float StoneChance(float x, float z, float slope, TestLook look, TestRiverPoint river)
    {
        float gully = Mathf.Clamp01((-TestGround.Gullied(x, z) - 0.5f) / 1.2f) * Mathf.Clamp01((slope - 0.1f) / 0.3f);
        float steep = Mathf.Clamp01((slope - 0.5f) / 0.35f);
        float cutFoot = river.from < TestGround.RiverReach && river.Outside > 0.3f && river.PastEdge < 2.5f ? 0.35f : 0f;
        float field = 0.006f * Mathf.Clamp01(TestGround.Noise(x / 23f, z / 23f, 421) * 2f + 0.3f) * (1f + 3f * Mathf.Clamp01(TestGround.Noise(x / 4f, z / 4f, 422) * 3f - 1.5f));
        float chance = 0.16f * gully + 0.22f * steep + cutFoot + field + 0.85f * look.shingle + 0.05f * look.mud;
        return Mathf.Clamp01(chance);
    }

    public static float TuftChance(float x, float z, float h, float hollow, TestLook look, TestRiverPoint river, out TestTuftKind kind)
    {
        float grass = look.Grass;
        float wet = river.from < TestGround.RiverReach + 10f ? Mathf.Clamp01(1f - (river.PastEdge - 0.5f) / 6f) : 0f;
        wet = Mathf.Max(wet, Mathf.Clamp01((hollow - 0.15f) / 0.3f));
        float clump = Mathf.Clamp01(0.15f + 1.9f * TestGround.Noise(x / 7f, z / 7f, 431) + 0.8f * TestGround.Noise(x / 2.2f, z / 2.2f, 432)) * (0.4f + 1.2f * TestGround.Patch(x, z, 22f, 434));
        float rushy = TestGround.Patch(x, z, 9f, 433);
        kind = wet > 0.35f && rushy > 0.4f ? TestTuftKind.Rush : TestTuftKind.Tussock;
        if (h < TestGround.Water + 0.05f || look.earth > 0.4f) return 0f;
        float tussock = 0.05f + 0.55f * look.lush * look.lush;
        float chance = (kind == TestTuftKind.Rush ? (0.1f + 0.45f * wet) * rushy : tussock * clump) * Mathf.Max(grass, 0.6f * wet);
        return Mathf.Clamp01(chance);
    }
}
