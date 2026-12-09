using UnityEngine;

// The cloud builders' biome grounds behind the test grounds' one face (C143's overnight biomes): the tundra, the mountain and the coast, each its own core (TundraGround, MountainGround, CoastalGround) seen as an ITestGround: its heights, its water where it lies at its own level (a stream falling, a tarn, ponds, tide pools) or as the sea's plane, its cover put into the test ground's look (each biome's own colours in its palette's places: the tundra's moss in the wet place and its lichen in the sand's, the mountain's moss in the wet place and its gravel in the sand's), and what lies and stands on it as the test ground's stones, tufts and trees.
public static class BiomeGrounds
{
    public const float FoldBand = 60f, NoPlane = -1000f;

    public static float Fold(float v, float size) => v < 0f ? Mathf.PingPong(-v, FoldBand) : v > size ? size - Mathf.PingPong(v - size, FoldBand) : v;

    public static TestStone Stone(Vector3 at, float size, float flat, float turn, float tone, int shape) =>
        new(at, size, Mathf.Clamp(flat, 0.2f, 1f), turn, tone, Mathf.Abs(shape) % TestGroundScatter.Shapes);

    public static TestTree Shrub(Vector3 at, float wide, float high, float turn, float tone, TestSpecies species) =>
        new(at, Mathf.Max(0.15f, high), Mathf.Max(0.12f, wide * 0.5f), 0.02f, 0.05f, turn, tone, TestTreeKind.Shrub, species, 0f);
}

public sealed class TundraTestGround : ITestGround
{
    public const string Key = "tundra";

    public static readonly TestPalette Colours = new(new Color(0.3f, 0.33f, 0.14f), new Color(0.4f, 0.37f, 0.2f), new Color(0.56f, 0.52f, 0.38f),
        new Color(0.3f, 0.25f, 0.18f), new Color(0.27f, 0.26f, 0.13f), new Color(0.45f, 0.43f, 0.4f), new Color(0.2f, 0.19f, 0.15f),
        new Color(0.55f, 0.5f, 0.4f), new Color(0.88f, 0.9f, 0.93f), new Color(0.56f, 0.58f, 0.48f));

    string ITestGround.Key => Key;
    public float Size => TundraGround.Size;
    public float Water => BiomeGrounds.NoPlane;
    public float WaterAt(float x, float z) => TundraGround.Water(x, z);
    public TestPalette Palette => Colours;
    public float Height(float x, float z) => TundraGround.Height(x, z);
    public float Folded(float v) => BiomeGrounds.Fold(v, Size);

    public TestLook Look(float x, float z, float height, float slope, float hollow)
    {
        var l = TundraGround.Look(x, z, height, slope, hollow);
        return new TestLook(l.water, l.Moss, l.shingle, l.earth + l.mud, 0.85f, 0f, l.sand, l.snow, l.lichen);
    }

    public TestGroundScatter Scatter()
    {
        var made = TundraGroundScatter.Make();
        var s = new TestGroundScatter();
        foreach (var st in made.stones) s.stones.Add(BiomeGrounds.Stone(st.at, st.size, st.flat, st.turn, st.tone, st.shape));
        foreach (var p in made.plants)
            switch (p.kind)
            {
                case TundraPlantKind.Willow:
                    s.trees.Add(BiomeGrounds.Shrub(p.at, p.wide, p.high, p.turn, p.tone, TestSpecies.Birch));
                    break;
                case TundraPlantKind.Birch:
                    s.trees.Add(BiomeGrounds.Shrub(p.at, p.wide, p.high, p.turn, p.tone, TestSpecies.Beech));
                    break;
                default:
                    s.tufts.Add(new TestTuft(p.at, p.wide, p.high, p.turn, p.tone, p.kind == TundraPlantKind.Tussock ? TestTuftKind.Tussock : TestTuftKind.Rush));
                    break;
            }
        return s;
    }
}

public sealed class MountainTestGround : ITestGround
{
    public const string Key = "mountain";

    public static readonly TestPalette Colours = new(new Color(0.17f, 0.29f, 0.08f), new Color(0.36f, 0.37f, 0.18f), new Color(0.5f, 0.46f, 0.3f),
        new Color(0.3f, 0.24f, 0.17f), new Color(0.21f, 0.26f, 0.1f), new Color(0.43f, 0.42f, 0.4f), new Color(0.2f, 0.19f, 0.16f),
        new Color(0.38f, 0.37f, 0.36f), new Color(0.9f, 0.91f, 0.94f), new Color(0.47f, 0.45f, 0.41f));

    string ITestGround.Key => Key;
    public float Size => MountainGround.Size;
    public float Water => BiomeGrounds.NoPlane;
    public float WaterAt(float x, float z) => MountainGround.WaterAt(x, z);
    public TestPalette Palette => Colours;
    public const float ApronAcross = 700f, ApronAlongBelow = -1100f, ApronAlongAbove = 1800f;

    public float Height(float x, float z) => MountainGround.Height(Mathf.Clamp(x, Size * 0.5f - ApronAcross, Size * 0.5f + ApronAcross), Mathf.Clamp(z, ApronAlongBelow, ApronAlongAbove));
    public float Folded(float v) => BiomeGrounds.Fold(v, Size);

    public TestLook Look(float x, float z, float height, float slope, float hollow)
    {
        var l = MountainGround.Look(x, z, height, slope, hollow);
        return new TestLook(l.water, l.moss, l.scree, l.earth + l.mud, l.lush, 0f, l.rock, l.snow, l.shingle);
    }

    public TestGroundScatter Scatter()
    {
        var made = MountainGroundScatter.Make();
        var s = new TestGroundScatter();
        foreach (var st in made.stones) s.stones.Add(BiomeGrounds.Stone(st.at, st.size, st.flat, st.turn, st.tone, st.shape));
        foreach (var t in made.tufts)
            switch (t.kind)
            {
                case MountainTuftKind.Shrub:
                    s.trees.Add(BiomeGrounds.Shrub(t.at, t.wide, t.high, t.turn, t.tone, TestSpecies.Holly));
                    break;
                default:
                    s.tufts.Add(new TestTuft(t.at, t.wide, t.high, t.turn, t.tone, t.kind == MountainTuftKind.Sedge ? TestTuftKind.Rush : TestTuftKind.Tussock));
                    break;
            }
        int k = 0;
        foreach (var t in made.trees)
        {
            k++;
            float turn = TestGround.Hash(k, 3, 901) * 180f;
            if (t.kind == MountainTreeKind.Krummholz)
            {
                s.trees.Add(BiomeGrounds.Shrub(t.at, t.crown * 2f, t.high, turn, t.tone, TestSpecies.Spruce));
                continue;
            }
            var species = t.kind == MountainTreeKind.Pine ? TestSpecies.Pine : TestSpecies.Spruce;
            float clear = species == TestSpecies.Pine ? 0.55f : 0.1f + 0.2f * (TestGround.Hash(k, 4, 902) * 0.5f + 0.5f);
            s.trees.Add(new TestTree(t.at, t.high, t.crown, t.high * 0.011f, t.lean, turn, t.tone, TestTreeKind.Conifer, species, clear));
        }
        return s;
    }
}

public sealed class CoastalTestGround : ITestGround
{
    public const string Key = "coastal";

    public static readonly TestPalette Colours = new(new Color(0.2f, 0.31f, 0.09f), new Color(0.37f, 0.38f, 0.18f), new Color(0.46f, 0.48f, 0.34f),
        new Color(0.33f, 0.26f, 0.18f), new Color(0.2f, 0.19f, 0.15f), new Color(0.46f, 0.44f, 0.41f), new Color(0.42f, 0.38f, 0.3f),
        new Color(0.36f, 0.35f, 0.33f), new Color(0.88f, 0.9f, 0.93f), new Color(0.74f, 0.67f, 0.52f));

    string ITestGround.Key => Key;
    public float Size => CoastalGround.Size;
    public float Water => CoastalGround.Water;
    public TestPalette Palette => Colours;
    public float Height(float x, float z) => CoastalGround.Height(x, z);
    public float Folded(float v) => BiomeGrounds.Fold(v, Size);

    public float WaterAt(float x, float z)
    {
        float w = CoastalGround.At(x, z).water;
        return w > CoastalGround.Water + 0.02f ? w : float.NegativeInfinity;
    }

    public TestLook Look(float x, float z, float height, float slope, float hollow)
    {
        var l = CoastalGround.Look(x, z, CoastalGround.At(x, z), slope, hollow);
        float wetSand = l.sand * l.wet * 0.75f, wetStone = (l.rock + l.shingle) * l.wet * 0.35f;
        float weed = l.rock * l.weed;
        float duneSand = l.dune * 0.45f;
        return new TestLook(l.water + wetSand, l.mud + weed + wetStone, l.shingle + l.scree - wetStone * 0.5f, l.earth, Mathf.Clamp01(l.lush * (1f - l.dune)), Mathf.Clamp01(l.dune * 2f),
            l.rock - weed - wetStone * 0.5f, 0f, l.sand - wetSand + duneSand);
    }

    public TestGroundScatter Scatter()
    {
        var made = CoastalGroundScatter.Make();
        var s = new TestGroundScatter();
        foreach (var t in made.things)
            switch (t.kind)
            {
                case CoastalThingKind.Stone:
                case CoastalThingKind.Pebble:
                    s.stones.Add(BiomeGrounds.Stone(t.at, t.size, Mathf.Clamp01(t.high / Mathf.Max(0.01f, t.size)), t.turn, t.tone, t.shape));
                    break;
                case CoastalThingKind.Wrack:
                    s.stones.Add(BiomeGrounds.Stone(t.at, t.size, 0.2f, t.turn, 0.05f, t.shape));
                    break;
                case CoastalThingKind.Driftwood:
                    s.trees.Add(new TestTree(t.at, t.size, 0f, Mathf.Clamp(t.size * 0.04f, 0.05f, 0.2f), 0f, t.turn, t.tone, TestTreeKind.Log, TestSpecies.Oak, 0f));
                    break;
                case CoastalThingKind.Gorse:
                    s.trees.Add(BiomeGrounds.Shrub(t.at, t.size, t.high, t.turn, t.tone, TestSpecies.Holly));
                    break;
                case CoastalThingKind.Thorn:
                    s.trees.Add(new TestTree(t.at, t.high, Mathf.Max(0.6f, t.size * 0.5f), t.high * 0.03f, 0.12f, t.turn, t.tone, TestTreeKind.Broadleaf, TestSpecies.Oak, 0.3f));
                    break;
                default:
                    var kind = t.kind == CoastalThingKind.Marram || t.kind == CoastalThingKind.Rush ? TestTuftKind.Rush : TestTuftKind.Tussock;
                    s.tufts.Add(new TestTuft(t.at, t.size, t.high, t.turn, t.tone, kind));
                    break;
            }
        return s;
    }
}
