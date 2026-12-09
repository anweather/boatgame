using UnityEngine;

// What stands and lies on the forest's test ground (C143's overnight biomes): its trees, a cell of about 5 m each (and out to Beyond past the square, so the wood runs on), kept by how wooded the ground is and by gaps that wander, broadleaves low and conifers taking over up the slopes, shorter on the ridges and at the glade's edge, saplings where no tree stands; its boulders on the hills and its rock on the steep, cobbles at the brook's edge; ferns in the damp under the trees, tussocks in the glade, rushes along the brook. Each placed by a fixed hash of the place, never a seed.
public static class ForestGroundScatter
{
    public const float Cell = 0.9f, Beyond = 150f;

    public static TestGroundScatter Make(ForestGround g)
    {
        int n = Mathf.CeilToInt(TestGround.Size / Cell);
        var rows = new TestGroundScatter[n];
        System.Threading.Tasks.Parallel.For(0, n, j =>
        {
            var row = new TestGroundScatter();
            for (int i = 0; i < n; i++) Lie(g, row, i, j);
            rows[j] = row;
        });
        int m = Mathf.CeilToInt(TestGround.Size / ForestGround.TreeCell), past = Mathf.CeilToInt(Beyond / ForestGround.TreeCell);
        var stands = new TestGroundScatter[m + 2 * past];
        System.Threading.Tasks.Parallel.For(-past, m + past, j =>
        {
            var row = new TestGroundScatter();
            for (int i = -past; i < m + past; i++) Stand(g, row, i, j);
            stands[j + past] = row;
        });
        var all = new TestGroundScatter();
        foreach (var row in rows)
        {
            all.stones.AddRange(row.stones);
            all.tufts.AddRange(row.tufts);
            all.trees.AddRange(row.trees);
        }
        foreach (var row in stands) all.trees.AddRange(row.trees);
        return all;
    }

    static float U(int i, int j, int salt) => TestGround.Hash(i, j, salt) * 0.5f + 0.5f;

    static void Stand(ForestGround g, TestGroundScatter into, int i, int j)
    {
        float x = (i + 0.5f + 0.5f * TestGround.Hash(i, j, 701)) * ForestGround.TreeCell, z = (j + 0.5f + 0.5f * TestGround.Hash(i, j, 702)) * ForestGround.TreeCell;
        bool inside = x > -20f && x < TestGround.Size + 20f && z > -20f && z < TestGround.Size + 20f;
        if (inside) Under(g, into, i, j);
        float h = g.Height(x, z);
        if (h < ForestGround.WaterLevel + 0.25f || g.FromBrook(g.Folded(x), g.Folded(z)) < ForestGround.BrookHalf + 1.5f) return;
        float wooded = g.Wooded(x, z);
        float slope = TestGrounds.Slope(g, x, z);
        if (slope > 0.9f) return;
        float keep = wooded * (0.4f + 0.45f * TestGround.Patch(x, z, 30f, 703) + 0.3f * TestGround.Patch(x, z, 11f, 717));
        bool tree = U(i, j, 704) < keep;
        float ridge = Mathf.Clamp01((h - 16f) / 22f);
        float conifer = Mathf.Clamp01(0.15f + 0.95f * Mathf.Clamp01((h - 4f) / 18f) + 0.45f * TestGround.Noise(x / 60f, z / 60f, 705));
        var kind = U(i, j, 706) < conifer ? TestTreeKind.Conifer : TestTreeKind.Broadleaf;
        var species = SpeciesAt(g, x, z, h, wooded, kind, U(i, j, 741));
        float edge = Mathf.Clamp01(wooded * 1.6f);
        float tone = U(i, j, 707);
        float turn = U(i, j, 712) * 360f, lean = 0.03f * TestGround.Hash(i, j, 711);
        if (tree)
        {
            float tall = (kind == TestTreeKind.Conifer ? Mathf.Lerp(15f, 27f, U(i, j, 708)) : Mathf.Lerp(12f, 22f, U(i, j, 708))) * (1f - 0.3f * ridge) * Mathf.Lerp(0.55f, 1f, edge);
            float crown = kind == TestTreeKind.Conifer ? tall * Mathf.Lerp(0.11f, 0.16f, U(i, j, 709)) : tall * Mathf.Lerp(0.2f, 0.3f, U(i, j, 709));
            float girth = tall * Mathf.Lerp(0.008f, 0.013f, U(i, j, 710));
            float clear = species switch
            {
                TestSpecies.Pine => Mathf.Lerp(0.58f, 0.75f, U(i, j, 742)),
                TestSpecies.Spruce or TestSpecies.Larch => Mathf.Lerp(0.12f, 0.42f, U(i, j, 742)),
                _ => Mathf.Lerp(0.3f, 0.55f, U(i, j, 742)),
            } * Mathf.Lerp(0.35f, 1f, Mathf.Clamp01(wooded * 1.4f));
            float age = U(i, j, 743);
            if (age < 0.07f + 0.05f * conifer)
            {
                into.trees.Add(new TestTree(new Vector3(x, h, z), tall * Mathf.Lerp(0.3f, 0.85f, U(i, j, 744)), 0f, girth * 0.9f, lean * 2f, turn, tone, TestTreeKind.Snag, species, 1f));
                return;
            }
            if (age < 0.3f) { tall *= Mathf.Lerp(0.6f, 0.85f, U(i, j, 745)); girth *= 0.5f; crown *= 0.55f; clear = Mathf.Max(clear, 0.5f); }
            else if (age > 0.9f) { tall *= 1.12f; girth *= Mathf.Lerp(1.5f, 2.1f, U(i, j, 745)); crown *= 1.35f; clear *= 0.75f; }
            into.trees.Add(new TestTree(new Vector3(x, h, z), tall, crown, girth, lean, turn, tone, kind, species, clear));
            return;
        }
        if (U(i, j, 713) < 0.35f * wooded + 0.25f * (1f - Mathf.Abs(wooded - 0.5f) * 2f))
        {
            float tall = Mathf.Lerp(2.5f, 7f, U(i, j, 714));
            into.trees.Add(new TestTree(new Vector3(x, h, z), tall, tall * (kind == TestTreeKind.Conifer ? 0.18f : 0.28f), tall * 0.014f, 0.05f * TestGround.Hash(i, j, 715), U(i, j, 716) * 360f, tone, kind, species, kind == TestTreeKind.Conifer ? 0.08f : 0.35f));
        }
    }

    static TestSpecies SpeciesAt(ForestGround g, float x, float z, float h, float wooded, TestTreeKind kind, float roll)
    {
        float patch = TestGround.Noise(x / 45f, z / 45f, 746) + 0.5f * (roll - 0.5f);
        if (kind == TestTreeKind.Conifer)
        {
            float dry = Mathf.Clamp01((h - 18f) / 15f) + 0.6f * TestGround.Noise(x / 70f, z / 70f, 747);
            if (dry > 0.55f) return TestSpecies.Pine;
            return patch > 0.42f ? TestSpecies.Larch : TestSpecies.Spruce;
        }
        float brook = g.FromBrook(g.Folded(x), g.Folded(z));
        if (brook < 16f && roll < 0.7f) return TestSpecies.Alder;
        if (wooded < 0.55f && roll > 0.45f) return TestSpecies.Birch;
        if (patch > 0.3f) return TestSpecies.Birch;
        return patch < -0.1f ? TestSpecies.Beech : TestSpecies.Oak;
    }

    static void Under(ForestGround g, TestGroundScatter into, int i, int j)
    {
        float x = (i + U(i, j, 751)) * ForestGround.TreeCell, z = (j + U(i, j, 752)) * ForestGround.TreeCell;
        float h = g.Height(x, z);
        if (h < ForestGround.WaterLevel + 0.3f || g.FromBrook(x, z) < ForestGround.BrookHalf + 1.2f || TestGrounds.Slope(g, x, z) > 0.75f) return;
        float wooded = g.Wooded(x, z);
        float edge = 1f - Mathf.Abs(wooded - 0.45f) * 2.2f;
        if (U(i, j, 753) < 0.1f * wooded * (0.4f + TestGround.Patch(x, z, 24f, 754)))
        {
            float length = Mathf.Lerp(3f, 13f, U(i, j, 755));
            float turn = U(i, j, 756) * 360f;
            var along = Quaternion.Euler(0f, turn, 0f) * Vector3.forward;
            float ex = x + along.x * length, ez = z + along.z * length;
            if (g.Height(ex, ez) > ForestGround.WaterLevel + 0.3f && g.FromBrook(ex, ez) > ForestGround.BrookHalf + 1.2f)
                into.trees.Add(new TestTree(new Vector3(x, h, z), length, 0f, Mathf.Lerp(0.1f, 0.28f, U(i, j, 757)), 0f, turn, U(i, j, 758), TestTreeKind.Log, h > 8f ? TestSpecies.Spruce : TestSpecies.Oak, 0f));
        }
        float shrub = 0.5f * wooded * TestGround.Patch(x, z, 16f, 759) + 0.45f * Mathf.Clamp01(edge);
        if (U(i, j, 760) < shrub)
        {
            float tall = Mathf.Lerp(0.6f, 2.4f, U(i, j, 761) * U(i, j, 762));
            float roll = U(i, j, 763);
            var kind = roll < 0.3f && h > 4f ? TestTreeKind.Conifer : TestTreeKind.Shrub;
            var species = kind == TestTreeKind.Conifer ? TestSpecies.Spruce : roll < 0.6f ? TestSpecies.Holly : TestSpecies.Beech;
            float crown = kind == TestTreeKind.Conifer ? tall * 0.3f : tall * Mathf.Lerp(0.45f, 0.8f, U(i, j, 764));
            into.trees.Add(new TestTree(new Vector3(x, h, z), tall, crown, Mathf.Max(0.015f, tall * 0.012f), 0.08f * TestGround.Hash(i, j, 765), U(i, j, 766) * 360f, U(i, j, 767), kind, species, 0.05f));
        }
    }

    static void Lie(ForestGround g, TestGroundScatter into, int i, int j)
    {
        float x = (i + 0.5f + 0.45f * TestGround.Hash(i, j, 721)) * Cell, z = (j + 0.5f + 0.45f * TestGround.Hash(i, j, 722)) * Cell;
        float h = g.Height(x, z);
        if (h < ForestGround.WaterLevel - 0.12f) return;
        float slope = TestGrounds.Slope(g, x, z), hollow = TestGrounds.Hollow(g, x, z);
        var look = g.Look(x, z, h, slope, hollow);
        float d = g.FromBrook(x, z);
        float roll = U(i, j, 723);
        float boulders = 0.004f * Mathf.Clamp01(TestGround.Noise(x / 30f, z / 30f, 724) * 2f + 0.4f) + 0.12f * look.shingle + (d < ForestGround.BrookHalf + 0.9f ? 0.25f : 0f);
        if (roll < boulders)
        {
            float u = U(i, j, 725);
            bool cobble = d < ForestGround.BrookHalf + 0.9f;
            float size = cobble ? Mathf.Lerp(0.06f, 0.35f, u * u) : Mathf.Lerp(0.15f, 2.4f, u * u * u);
            into.stones.Add(new TestStone(new Vector3(x, h, z), size, 0.45f + 0.35f * U(i, j, 726), TestGround.Hash(i, j, 727) * 180f, U(i, j, 728), Mathf.Abs((int)(TestGround.Hash(i, j, 729) * 1000f)) % TestGroundScatter.Shapes));
            return;
        }
        if (look.bed > 0.3f) return;
        float under = g.Wooded(x, z) * (look.earth + look.mud);
        if (roll > 0.985f && U(i, j, 738) < under * 1.4f)
        {
            float length = Mathf.Lerp(0.5f, 2.6f, U(i, j, 739) * U(i, j, 740));
            into.trees.Add(new TestTree(new Vector3(x, h, z), length, 0f, Mathf.Lerp(0.015f, 0.05f, U(i, j, 741)), 0f, U(i, j, 742) * 360f, U(i, j, 743), TestTreeKind.Log, TestSpecies.Oak, 0f));
            return;
        }
        float wet = d < 10f ? 1f - d / 10f : 0f;
        float rushy = TestGround.Patch(x, z, 8f, 731);
        float clump = Mathf.Clamp01(0.1f + 1.8f * TestGround.Noise(x / 6f, z / 6f, 732) + 0.7f * TestGround.Noise(x / 2f, z / 2f, 733));
        float bracken = TestGround.Patch(x, z, 13f, 737);
        float fern = (look.earth + look.mud) * (0.04f + 0.4f * bracken * bracken + 0.3f * look.mud) * clump;
        float tussock = look.Grass * (0.03f + 0.3f * look.lush * look.lush) * clump + 0.14f * look.mud * clump;
        float rush = wet > 0.4f ? (0.08f + 0.35f * wet) * rushy : 0f;
        float u2 = U(i, j, 734);
        if (roll > 1f - rush)
            into.tufts.Add(new TestTuft(new Vector3(x, h, z), Mathf.Lerp(0.2f, 0.45f, u2), Mathf.Lerp(0.5f, 1f, u2), TestGround.Hash(i, j, 735) * 180f, U(i, j, 736), TestTuftKind.Rush));
        else if (roll > 1f - rush - fern)
            into.tufts.Add(new TestTuft(new Vector3(x, h, z), Mathf.Lerp(0.7f, 1.5f, u2), Mathf.Lerp(0.35f, 0.8f, u2), TestGround.Hash(i, j, 735) * 180f, U(i, j, 736), TestTuftKind.Fern));
        else if (roll > 1f - rush - fern - tussock)
            into.tufts.Add(new TestTuft(new Vector3(x, h, z), Mathf.Lerp(0.15f, 0.5f, u2 * u2), Mathf.Lerp(0.2f, 0.6f, u2), TestGround.Hash(i, j, 735) * 180f, U(i, j, 736), TestTuftKind.Tussock));
    }
}
