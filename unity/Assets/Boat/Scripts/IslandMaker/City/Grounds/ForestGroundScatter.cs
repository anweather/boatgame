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
        }
        foreach (var row in stands) all.trees.AddRange(row.trees);
        return all;
    }

    static float U(int i, int j, int salt) => TestGround.Hash(i, j, salt) * 0.5f + 0.5f;

    static void Stand(ForestGround g, TestGroundScatter into, int i, int j)
    {
        float x = (i + 0.5f + 0.5f * TestGround.Hash(i, j, 701)) * ForestGround.TreeCell, z = (j + 0.5f + 0.5f * TestGround.Hash(i, j, 702)) * ForestGround.TreeCell;
        float h = g.Height(x, z);
        if (h < ForestGround.WaterLevel + 0.25f || g.FromBrook(x, z) < ForestGround.BrookHalf + 1.5f) return;
        float wooded = g.Wooded(x, z);
        float slope = TestGrounds.Slope(g, x, z);
        if (slope > 0.9f) return;
        float keep = wooded * (0.4f + 0.45f * TestGround.Patch(x, z, 30f, 703) + 0.3f * TestGround.Patch(x, z, 11f, 717));
        bool tree = U(i, j, 704) < keep;
        float ridge = Mathf.Clamp01((h - 16f) / 22f);
        float conifer = Mathf.Clamp01(0.15f + 0.95f * Mathf.Clamp01((h - 4f) / 18f) + 0.45f * TestGround.Noise(x / 60f, z / 60f, 705));
        var kind = U(i, j, 706) < conifer ? TestTreeKind.Conifer : TestTreeKind.Broadleaf;
        float edge = Mathf.Clamp01(wooded * 1.6f);
        float tone = U(i, j, 707);
        if (tree)
        {
            float tall = (kind == TestTreeKind.Conifer ? Mathf.Lerp(15f, 27f, U(i, j, 708)) : Mathf.Lerp(12f, 22f, U(i, j, 708))) * (1f - 0.3f * ridge) * Mathf.Lerp(0.55f, 1f, edge);
            float crown = kind == TestTreeKind.Conifer ? tall * Mathf.Lerp(0.1f, 0.15f, U(i, j, 709)) : tall * Mathf.Lerp(0.2f, 0.3f, U(i, j, 709));
            float girth = tall * Mathf.Lerp(0.014f, 0.022f, U(i, j, 710));
            into.trees.Add(new TestTree(new Vector3(x, h, z), tall, crown, girth, 0.03f * TestGround.Hash(i, j, 711), U(i, j, 712) * 360f, tone, kind));
            return;
        }
        if (U(i, j, 713) < 0.35f * wooded + 0.25f * (1f - Mathf.Abs(wooded - 0.5f) * 2f))
        {
            float tall = Mathf.Lerp(2.5f, 7f, U(i, j, 714));
            into.trees.Add(new TestTree(new Vector3(x, h, z), tall, tall * (kind == TestTreeKind.Conifer ? 0.18f : 0.28f), tall * 0.02f, 0.05f * TestGround.Hash(i, j, 715), U(i, j, 716) * 360f, tone, kind));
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
        float wet = d < 10f ? 1f - d / 10f : 0f;
        float rushy = TestGround.Patch(x, z, 8f, 731);
        float clump = Mathf.Clamp01(0.1f + 1.8f * TestGround.Noise(x / 6f, z / 6f, 732) + 0.7f * TestGround.Noise(x / 2f, z / 2f, 733));
        float fern = (look.earth + look.mud) * Mathf.Clamp01(look.mud * 2.5f) * clump * 0.5f;
        float tussock = look.Grass * (0.03f + 0.3f * look.lush * look.lush) * clump;
        float rush = wet > 0.4f ? (0.08f + 0.35f * wet) * rushy : 0f;
        float u2 = U(i, j, 734);
        if (roll > 1f - rush)
            into.tufts.Add(new TestTuft(new Vector3(x, h, z), Mathf.Lerp(0.2f, 0.45f, u2), Mathf.Lerp(0.5f, 1f, u2), TestGround.Hash(i, j, 735) * 180f, U(i, j, 736), TestTuftKind.Rush));
        else if (roll > 1f - rush - fern)
            into.tufts.Add(new TestTuft(new Vector3(x, h, z), Mathf.Lerp(0.5f, 1.1f, u2), Mathf.Lerp(0.45f, 0.9f, u2), TestGround.Hash(i, j, 735) * 180f, U(i, j, 736), TestTuftKind.Tussock));
        else if (roll > 1f - rush - fern - tussock)
            into.tufts.Add(new TestTuft(new Vector3(x, h, z), Mathf.Lerp(0.15f, 0.5f, u2 * u2), Mathf.Lerp(0.2f, 0.6f, u2), TestGround.Hash(i, j, 735) * 180f, U(i, j, 736), TestTuftKind.Tussock));
    }
}
