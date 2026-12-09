using UnityEngine;

// The cloud builders' biome grounds behind the test grounds' one face (C143's overnight biomes): the tundra, the mountain and the coast, each its own core (TundraGround, MountainGround, CoastalGround) seen as an ITestGround: its heights, its water where it lies at its own level (a stream falling, a tarn, ponds, tide pools) or as the sea's plane, its cover put into the test ground's look (each biome's own colours in its palette's places: the tundra's moss in the wet place and its lichen in the sand's, the mountain's moss in the wet place and its gravel in the sand's), and what lies and stands on it as the test ground's stones, tufts and trees; the fjord's and the mountain's steep rock stepped into cliff bands and ledges as it is drawn (Benched), so a wall is not one draped sheet: the beds dip a little, some bands stand out as cliffs and others barely show, and each block between joints (JointApart) steps at its own height, so the bands break along the wall.
public static class BiomeGrounds
{
    public const float FoldBand = 60f, NoPlane = -1000f;

    public static float Fold(float v, float size) => v < 0f ? Mathf.PingPong(-v, FoldBand) : v > size ? size - Mathf.PingPong(v - size, FoldBand) : v;

    public const float BenchBand = 16f, BenchShare = 0.38f, BenchFrom = 0.9f, BenchFull = 1.5f, JointApart = 9f, JointShift = 0.22f;

    public static float Benched(System.Func<float, float, float> height, float x, float z)
    {
        float y = height(x, z);
        float dx = height(x + 2f, z) - height(x - 2f, z), dz = height(x, z + 2f) - height(x, z - 2f);
        float steep = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((Mathf.Sqrt(dx * dx + dz * dz) / 4f - BenchFrom) / (BenchFull - BenchFrom)));
        steep *= Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(0.45f + 1.3f * TestGround.Noise(x / 110f, z / 110f, 2403)));
        if (steep <= 0f) return y;
        float warped = y + 16f * TestGround.Noise(x / 90f, z / 90f, 2401) + 4f * TestGround.Noise(x / 23f, z / 23f, 2402);
        float band = BenchBand * (1f + 0.45f * TestGround.Noise(x / 160f, z / 160f, 2404));
        warped += 0.14f * (x * 0.83f + z * 0.56f) * (1f + 0.5f * TestGround.Noise(x / 300f, z / 300f, 2406));
        float along = (x * 0.8f + z * 0.6f) / JointApart + 0.7f * TestGround.Noise(x / 37f, z / 37f, 2407);
        float across = (z * 0.8f - x * 0.6f) / (JointApart * 1.7f) + 0.5f * TestGround.Noise(x / 41f, z / 41f, 2408);
        int ja = Mathf.FloorToInt(along), jb = Mathf.FloorToInt(across);
        float sa = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((along - ja - 0.7f) / 0.3f)), sb = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((across - jb - 0.7f) / 0.3f));
        float shift = Mathf.Lerp(Mathf.Lerp(TestGround.Hash(ja, jb, 2409), TestGround.Hash(ja + 1, jb, 2409), sa), Mathf.Lerp(TestGround.Hash(ja, jb + 1, 2409), TestGround.Hash(ja + 1, jb + 1, 2409), sa), sb);
        float t = warped / band + JointShift * shift, below = Mathf.Floor(t);
        float stepped = (below + Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((t - below - 0.25f) / 0.25f))) * band;
        float strong = Mathf.Lerp(0.15f, 1.3f, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(TestGround.Hash((int)below, 0, 2410) * 2f + 0.1f)));
        return y + steep * BenchShare * strong * (stepped - t * band);
    }

    public static TestStone Stone(Vector3 at, float size, float flat, float turn, float tone, int shape) =>
        new(at, size, Mathf.Clamp(flat, 0.2f, 1f), turn, tone, Mathf.Abs(shape) % TestGroundScatter.Shapes);

    public const float Lee = 70f;

    public static TestTree Mat(Vector3 at, float crown, float high, float lee, float tone) =>
        new(at, Mathf.Clamp(high, 0.3f, 0.9f), Mathf.Max(0.3f, crown), 0.02f, 0f, lee, tone, TestTreeKind.Mat, TestSpecies.Spruce, 0f);

    public static TestTree Shrub(Vector3 at, float wide, float high, float turn, float tone, TestSpecies species) =>
        new(at, Mathf.Max(0.15f, high), Mathf.Max(0.12f, wide * 0.5f), 0.02f, 0.05f, turn, tone, TestTreeKind.Shrub, species, 0f);
}

public sealed class TundraTestGround : ITestGround
{
    public const string Key = "tundra";

    public static readonly TestPalette Colours = new(new Color(0.33f, 0.32f, 0.15f), new Color(0.42f, 0.36f, 0.2f), new Color(0.52f, 0.46f, 0.32f),
        new Color(0.27f, 0.22f, 0.16f), new Color(0.3f, 0.26f, 0.12f), new Color(0.42f, 0.41f, 0.38f), new Color(0.2f, 0.19f, 0.15f),
        new Color(0.43f, 0.42f, 0.39f), new Color(0.88f, 0.9f, 0.93f), new Color(0.45f, 0.44f, 0.36f));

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
        float lush = Mathf.Clamp01(0.2f + 0.4f * l.Moss + 0.1f * l.sedge);
        return new TestLook(l.water, l.Moss, l.shingle, l.earth + l.mud, lush, Mathf.Clamp01(0.3f + 0.6f * l.sedge), l.sand, l.snow, l.lichen * 0.7f);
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
                    s.trees.Add(BiomeGrounds.Shrub(p.at, p.wide * 0.8f, Mathf.Min(p.high, 0.6f) * 0.7f, p.turn, p.tone * 0.4f, TestSpecies.Alder));
                    break;
                case TundraPlantKind.Birch:
                    s.trees.Add(BiomeGrounds.Shrub(p.at, p.wide * 0.8f, Mathf.Min(p.high, 0.5f) * 0.7f, p.turn, p.tone * 0.4f, TestSpecies.Beech));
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

    public bool Granite => true;
    public float Ragged => 3f;
    string ITestGround.Key => Key;
    public float Size => MountainGround.Size;
    public float Water => BiomeGrounds.NoPlane;
    public float WaterAt(float x, float z) => MountainGround.WaterAt(x, z);
    public TestPalette Palette => Colours;
    public const float ApronAcross = 700f, ApronAlongBelow = -1100f, ApronAlongAbove = 1800f;

    public float Height(float x, float z) => BiomeGrounds.Benched(Held, Mathf.Clamp(x, Size * 0.5f - ApronAcross, Size * 0.5f + ApronAcross), Mathf.Clamp(z, ApronAlongBelow, ApronAlongAbove));

    static float Held(float x, float z) => MountainGround.Height(Mathf.Clamp(x, MountainGround.Size * 0.5f - ApronAcross, MountainGround.Size * 0.5f + ApronAcross), Mathf.Clamp(z, ApronAlongBelow, ApronAlongAbove));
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
                s.trees.Add(BiomeGrounds.Mat(t.at, t.crown * 1.3f, t.high * 0.5f, BiomeGrounds.Lee + 25f * TestGround.Hash(k, 5, 903), t.tone));
                continue;
            }
            var species = t.kind == MountainTreeKind.Pine ? TestSpecies.Pine : TestSpecies.Spruce;
            float clear = species == TestSpecies.Pine ? 0.55f : 0.1f + 0.2f * (TestGround.Hash(k, 4, 902) * 0.5f + 0.5f);
            s.trees.Add(new TestTree(t.at, t.high, t.crown, t.high * 0.011f, t.lean * Mathf.Deg2Rad, turn, t.tone, TestTreeKind.Conifer, species, clear));
        }
        return s;
    }
}

public sealed class CoastalTestGround : ITestGround
{
    public const string Key = "coastal";

    public static readonly TestPalette Colours = new(new Color(0.2f, 0.31f, 0.09f), new Color(0.37f, 0.38f, 0.18f), new Color(0.46f, 0.48f, 0.34f),
        new Color(0.33f, 0.26f, 0.18f), new Color(0.2f, 0.19f, 0.15f), new Color(0.46f, 0.44f, 0.41f), new Color(0.42f, 0.38f, 0.3f),
        new Color(0.36f, 0.35f, 0.33f), new Color(0.88f, 0.9f, 0.93f), new Color(0.64f, 0.58f, 0.45f));

    public bool Rippled => true;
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
        float wetSand = l.sand * Mathf.Clamp01(l.wet * 1.4f) * 0.6f, wetStone = (l.rock + l.shingle) * l.wet * 0.35f;
        float weed = l.rock * l.weed;
        float duneSand = l.dune * 0.45f;
        float turf = 0.75f + 0.25f * (TestGround.Patch(x, z, 26f, 1501) - 0.5f) * 2f;
        float wrack = l.sand * Wrack(x, z, height);
        return new TestLook(l.water + wetSand, l.mud + weed + wetStone + wrack, l.shingle + l.scree - wetStone * 0.5f, l.earth, Mathf.Clamp01(l.lush * turf * (1f - l.dune)), Mathf.Clamp01(l.dune * 2f + 0.25f * (1f - l.lush)),
            l.rock - weed - wetStone * 0.5f, 0f, Mathf.Max(0f, l.sand - wetSand + duneSand - wrack));
    }

    public const float WrackAt = 1.35f, WrackWide = 0.07f;

    public static float Wrack(float x, float z, float height)
    {
        float at = WrackAt + 0.25f * TestGround.Noise(x / 23f, z / 23f, 1511) + 0.08f * TestGround.Noise(x / 4f, z / 4f, 1512);
        float wide = WrackWide * (0.6f + 0.6f * (TestGround.Noise(x / 11f, z / 11f, 1513) * 0.5f + 0.5f));
        float band = Mathf.Clamp01(1f - Mathf.Abs(height - at) / wide);
        float clumps = Mathf.Clamp01((TestGround.Noise(x / 1.7f, z / 1.7f, 1514) + 0.5f * TestGround.Noise(x / 0.6f, z / 0.6f, 1515) + 0.35f) * 2.5f);
        return band * clumps * 0.9f;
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
                    s.trees.Add(BiomeGrounds.Shrub(t.at, t.size, t.high, t.turn, t.tone, TestSpecies.Gorse));
                    break;
                case CoastalThingKind.Thorn:
                    s.trees.Add(new TestTree(t.at, t.high, Mathf.Max(0.6f, t.size * 0.5f), t.high * 0.03f, 0.12f, t.turn, t.tone, TestTreeKind.Broadleaf, TestSpecies.Oak, 0.3f));
                    break;
                default:
                    var kind = t.kind == CoastalThingKind.Rush ? TestTuftKind.Rush : TestTuftKind.Tussock;
                    s.tufts.Add(new TestTuft(t.at, t.size, t.high, t.turn, t.tone, kind));
                    break;
            }
        return s;
    }
}

public sealed class FjordTestGround : ITestGround
{
    public const string Key = "fjord";
    public const float StreamWater = 0.75f;

    public static readonly TestPalette Colours = new(new Color(0.2f, 0.3f, 0.1f), new Color(0.38f, 0.38f, 0.2f), new Color(0.5f, 0.47f, 0.33f),
        new Color(0.26f, 0.19f, 0.17f), new Color(0.2f, 0.23f, 0.11f), new Color(0.34f, 0.335f, 0.32f), new Color(0.2f, 0.19f, 0.15f),
        new Color(0.36f, 0.36f, 0.35f), new Color(0.9f, 0.91f, 0.94f), new Color(0.6f, 0.55f, 0.43f));

    public bool Granite => true;
    public float Ragged => 3f;
    public bool Rippled => true;
    string ITestGround.Key => Key;
    public float Size => FjordGround.Size;
    public float Water => FjordGround.Water;
    public TestPalette Palette => Colours;
    public float Height(float x, float z) => FjordGround.Form(x, z) == FjordForm.Rock ? BiomeGrounds.Benched(FjordGround.Height, x, z) : FjordGround.Height(x, z);
    public float Folded(float v) => BiomeGrounds.Fold(v, Size);

    public float WaterAt(float x, float z)
    {
        float h = FjordGround.Height(x, z);
        if (h <= FjordGround.Water || FjordGround.Form(x, z) == FjordForm.Rock) return float.NegativeInfinity;
        var p = new Vector2(x, z);
        float stream = FjordGround.Distance(FjordGround.HangingStream, p, out _, out _);
        if (FjordGround.FanStream != null) stream = Mathf.Min(stream, FjordGround.Distance(FjordGround.FanStream, p, out _, out _));
        if (stream >= FjordGround.StreamHalf) return float.NegativeInfinity;
        return h + StreamWater * FjordGround.StreamDeep * (1f - stream / FjordGround.StreamHalf);
    }

    public const float FallNarrow = 2f, FallWidens = 8f, FallWet = 2.5f;

    public TestLook Look(float x, float z, float height, float slope, float hollow)
    {
        var cover = Cover(x, z, height, slope, hollow);
        if (height < FjordGround.Water + 1f) return cover;
        float d = FjordGround.Distance(FjordGround.FallLine, new Vector2(x, z), out float along, out float length);
        float wide = FallNarrow + FallWidens * Mathf.Clamp01(along / Mathf.Max(1f, length));
        if (d > wide * FallWet) return cover;
        float torn = 0.6f + 0.4f * TestGround.Noise(x / 1.5f, height / 4f, 2401) + 0.3f * TestGround.Noise(x / 0.6f, height / 9f, 2403);
        float foam = Mathf.Clamp01((1f - d / wide) * 2f) * Mathf.Clamp01(torn);
        float wet = (1f - foam) * Mathf.Clamp01(1f - (d - wide) / (wide * (FallWet - 1f)));
        float rest = 1f - foam - wet;
        return new TestLook(cover.bed * rest, cover.mud * rest + wet * 0.8f, cover.shingle * rest, cover.earth * rest, cover.lush, cover.seeding * rest, cover.rock * rest + wet * 0.2f, cover.snow * rest + foam, cover.sand * rest);
    }

    static TestLook Cover(float x, float z, float height, float slope, float hollow) => FjordGround.Look(x, z, height, slope, hollow, FjordGround.Form(x, z)) switch
    {
        FjordCover.Water => new TestLook(1f, 0f, 0f, 0f, 0.5f),
        FjordCover.Mud => new TestLook(0f, 0.7f, 0f, 0.3f, 0.5f),
        FjordCover.Sand => new TestLook(0f, 0f, 0f, 0f, 0.5f, 0f, 0f, 0f, 1f),
        FjordCover.Shingle => new TestLook(0f, 0f, 1f, 0f, 0.5f),
        FjordCover.Heather => new TestLook(0f, 0.15f, 0f, 0.85f, 0.4f),
        FjordCover.Moss => new TestLook(0f, 0.85f, 0f, 0f, 0.8f),
        FjordCover.Scree => new TestLook(0f, 0f, 0.6f, 0f, 0.3f, 0f, 0.4f),
        FjordCover.Rock => new TestLook(0f, 0f, 0f, 0f, 0.3f, 0f, 1f),
        FjordCover.Slab => new TestLook(0f, 0f, 0.3f, 0f, 0.3f, 0f, 0.7f),
        FjordCover.Snow => new TestLook(0f, 0f, 0f, 0f, 0.3f, 0f, 0f, 1f),
        _ => new TestLook(0f, 0f, 0f, 0f, 0.55f),
    };

    public TestGroundScatter Scatter()
    {
        var made = FjordGroundScatter.Make();
        var s = new TestGroundScatter();
        foreach (var t in made.stones) s.stones.Add(BiomeGrounds.Stone(t.at, t.size, t.flat, t.turn, t.tone, t.shape));
        foreach (var p in made.plants)
            switch (p.kind)
            {
                case FjordPlantKind.Juniper:
                    s.trees.Add(BiomeGrounds.Mat(p.at, p.wide * 0.6f, p.high * 0.6f, BiomeGrounds.Lee + 40f * TestGround.Hash((int)p.at.x, (int)p.at.z, 904), p.tone));
                    break;
                case FjordPlantKind.Fern:
                    s.tufts.Add(new TestTuft(p.at, p.wide, p.high, p.turn, p.tone, TestTuftKind.Fern));
                    break;
                case FjordPlantKind.Rush:
                    s.tufts.Add(new TestTuft(p.at, p.wide, p.high, p.turn, p.tone, TestTuftKind.Rush));
                    break;
                default:
                    s.tufts.Add(new TestTuft(p.at, p.wide, p.high, p.turn, p.kind == FjordPlantKind.Heather ? p.tone * 0.3f : p.tone, TestTuftKind.Tussock));
                    break;
            }
        foreach (var t in made.trees)
            for (int k = 0; k < t.stems; k++)
            {
                float a = (t.turn + k * 137f) * Mathf.Deg2Rad, off = k == 0 ? 0f : 0.35f;
                var foot = t.at + new Vector3(Mathf.Cos(a) * off, 0f, Mathf.Sin(a) * off);
                float high = t.high * (k == 0 ? 1f : 0.8f), lean = (t.lean + 6f * k) * Mathf.Deg2Rad;
                s.trees.Add(new TestTree(foot, high, t.crown * (k == 0 ? 1f : 0.7f), high * 0.012f, lean, t.turn + k * 137f, t.tone, TestTreeKind.Broadleaf, TestSpecies.Birch, 0.35f));
            }
        return s;
    }
}
