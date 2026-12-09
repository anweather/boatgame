using UnityEngine;

// What stands and lies on the field's test ground (C143's overnight biomes): the hedges, shrubs of hawthorn and holly in a close row on each hedged field edge, each turned along its edge and along both banks of the lane, out to Beyond past the square, with a hedgerow oak, ash or birch standing out of them now and then; alders along the brook; a lone oak in a few pastures; clods on the ploughed fields, a few field stones; tussocks and thistles in the pastures and thick in the uncut margins, rushes in the wet by the brook. Each placed by a fixed hash of the place, never a seed.
public static class FieldGroundScatter
{
    public static readonly Vector2 GreenOak = new(9f, 13f);
    public const float Cell = 0.9f, HedgeCell = 1.5f, Beyond = 150f;

    public static TestGroundScatter Make(FieldGround g)
    {
        int n = Mathf.CeilToInt(TestGround.Size / Cell);
        var rows = new TestGroundScatter[n];
        System.Threading.Tasks.Parallel.For(0, n, j =>
        {
            var row = new TestGroundScatter();
            for (int i = 0; i < n; i++) Lie(g, row, i, j);
            rows[j] = row;
        });
        int m = Mathf.CeilToInt((TestGround.Size + 2f * Beyond) / HedgeCell);
        var stands = new TestGroundScatter[m];
        System.Threading.Tasks.Parallel.For(0, m, j =>
        {
            var row = new TestGroundScatter();
            for (int i = 0; i < m; i++) Stand(g, row, i, j);
            stands[j] = row;
        });
        var all = new TestGroundScatter();
        foreach (var row in rows)
        {
            all.stones.AddRange(row.stones);
            all.tufts.AddRange(row.tufts);
            all.trees.AddRange(row.trees);
        }
        foreach (var row in stands) all.trees.AddRange(row.trees);
        var oak = FieldGround.Green + GreenOak;
        all.trees.Add(new TestTree(new Vector3(oak.x, g.Height(oak.x, oak.y), oak.y), 19f, 8.5f, 0.55f, 0.03f, 40f, 0.7f, TestTreeKind.Broadleaf, TestSpecies.Oak, 0.18f));
        return all;
    }

    static float U(int i, int j, int salt) => TestGround.Hash(i, j, salt) * 0.5f + 0.5f;

    static void Stand(FieldGround g, TestGroundScatter into, int i, int j)
    {
        float rx = -Beyond + (i + 0.5f + 0.42f * TestGround.Hash(i, j, 1201)) * HedgeCell, rz = -Beyond + (j + 0.5f + 0.42f * TestGround.Hash(i, j, 1202)) * HedgeCell;
        float x = g.Folded(rx), z = g.Folded(rz);
        float h = g.Height(x, z);
        var shift = new Vector3(rx - x, 0f, rz - z);
        int before = into.trees.Count;
        Placed(g, into, i, j, x, z, h);
        for (int k = before; k < into.trees.Count; k++)
        {
            var t = into.trees[k];
            into.trees[k] = new TestTree(t.foot + shift, t.height, t.crown, t.girth, t.lean, t.turn, t.tone, t.kind, t.species, t.clear);
        }
    }

    static void Placed(FieldGround g, TestGroundScatter into, int i, int j, float x, float z, float h)
    {
        float b = g.FromBrook(x, z), l = g.FromLane(x, z);
        if (b > FieldGround.BrookHalf + 0.8f && b < FieldGround.BrookHalf + 4f && U(i, j, 1203) < 0.16f * (0.4f + TestGround.Patch(x, z, 30f, 1204)))
        {
            float tall = Mathf.Lerp(8f, 15f, U(i, j, 1205));
            into.trees.Add(new TestTree(new Vector3(x, h, z), tall, tall * Mathf.Lerp(0.22f, 0.3f, U(i, j, 1206)), tall * 0.012f, 0.06f * TestGround.Hash(i, j, 1207), U(i, j, 1208) * 360f, U(i, j, 1209), TestTreeKind.Broadleaf, TestSpecies.Alder, 0.25f));
            return;
        }
        if (b < FieldGround.BrookHalf + 3f || l < FieldGround.LaneHalf + 0.6f || g.OnTheGreen(x, z) || Vector2.Distance(new Vector2(x, z), FieldGround.Green + GreenOak) < 10f) return;
        var cell = g.Cell(x, z, out _, out float edge, out var use, out _);
        bool bank = Mathf.Abs(l - FieldGround.LaneHalf - 2.6f) < 0.9f && TestGround.Noise(x / 14f, z / 14f, 1210) > -0.7f;
        bool hedge = bank || (g.Hedged(x, z, cell, edge) && edge < FieldGround.HedgeHalf * 0.8f);
        if (hedge)
        {
            if (U(i, j, 1211) > 0.9f) return;
            float tone = U(i, j, 1212);
            if (U(i, j, 1213) < 0.035f)
            {
                float tall = Mathf.Lerp(11f, 20f, U(i, j, 1214));
                var species = U(i, j, 1215) < 0.6f ? TestSpecies.Oak : U(i, j, 1215) < 0.85f ? TestSpecies.Beech : TestSpecies.Birch;
                into.trees.Add(new TestTree(new Vector3(x, h, z), tall, tall * Mathf.Lerp(0.27f, 0.36f, U(i, j, 1216)), tall * Mathf.Lerp(0.014f, 0.022f, U(i, j, 1217)), 0.04f * TestGround.Hash(i, j, 1218), U(i, j, 1219) * 360f, tone, TestTreeKind.Broadleaf, species, 0.22f));
                return;
            }
            float high = Mathf.Lerp(1.5f, 2.5f, U(i, j, 1220)) * (0.75f + 0.5f * TestGround.Patch(x, z, 40f, 1221));
            var kind = U(i, j, 1222) < 0.2f ? TestSpecies.Holly : U(i, j, 1222) < 0.85f ? TestSpecies.Beech : TestSpecies.Alder;
            float wide = Mathf.Lerp(0.95f, 1.3f, U(i, j, 1223));
            into.trees.Add(new TestTree(new Vector3(x, h - 0.1f, z), high, wide, 0.06f, 0f, HedgeRuns(g, x, z, bank), tone, TestTreeKind.Hedge, kind, 0f));
            return;
        }
        if ((use == FieldGround.Use.Pasture || use == FieldGround.Use.Ridged) && edge > 18f && U(i, j, 1226) < 0.0016f)
        {
            float tall = Mathf.Lerp(13f, 21f, U(i, j, 1227));
            into.trees.Add(new TestTree(new Vector3(x, h, z), tall, tall * Mathf.Lerp(0.36f, 0.45f, U(i, j, 1228)), tall * 0.024f, 0.02f, U(i, j, 1229) * 360f, U(i, j, 1230), TestTreeKind.Broadleaf, TestSpecies.Oak, 0.2f));
        }
    }

    static float HedgeRuns(FieldGround g, float x, float z, bool bank)
    {
        const float d = 0.5f;
        float Across(float px, float pz)
        {
            if (bank) return g.FromLane(px, pz);
            g.Cell(px, pz, out _, out float e, out _, out _);
            return e;
        }
        float gx = Across(x + d, z) - Across(x - d, z), gz = Across(x, z + d) - Across(x, z - d);
        return Mathf.Atan2(gx, -gz) * Mathf.Rad2Deg;
    }

    static void Lie(FieldGround g, TestGroundScatter into, int i, int j)
    {
        float x = (i + 0.5f + 0.45f * TestGround.Hash(i, j, 1241)) * Cell, z = (j + 0.5f + 0.45f * TestGround.Hash(i, j, 1242)) * Cell;
        float h = g.Height(x, z);
        if (h < FieldGround.WaterLevel - 0.1f) return;
        float b = g.FromBrook(x, z), l = g.FromLane(x, z);
        var cell = g.Cell(x, z, out _, out float edge, out var use, out _);
        float roll = U(i, j, 1243), u = U(i, j, 1244);
        float turn = TestGround.Hash(i, j, 1245) * 180f, tone = U(i, j, 1246);
        int shape = Mathf.Abs((int)(TestGround.Hash(i, j, 1247) * 1000f)) % TestGroundScatter.Shapes;
        bool margin = edge < FieldGround.MarginTo && edge > FieldGround.HedgeHalf;
        if (l < FieldGround.LaneHalf)
        {
            if (roll < 0.05f) into.stones.Add(new TestStone(new Vector3(x, h, z), Mathf.Lerp(0.04f, 0.14f, u * u), 0.5f, turn, tone, shape));
            return;
        }
        if (b < FieldGround.BrookHalf + 2.5f)
        {
            if (roll < 0.25f) into.tufts.Add(new TestTuft(new Vector3(x, h, z), Mathf.Lerp(0.25f, 0.5f, u), Mathf.Lerp(0.55f, 1f, u), turn, tone, TestTuftKind.Rush));
            return;
        }
        if (margin || (l > FieldGround.LaneHalf + 1f && l < FieldGround.LaneHalf + 4.5f))
        {
            if (roll < 0.3f) into.tufts.Add(new TestTuft(new Vector3(x, h, z), Mathf.Lerp(0.3f, 0.7f, u), Mathf.Lerp(0.35f, 0.75f, u), turn, tone, roll < 0.05f ? TestTuftKind.Fern : TestTuftKind.Tussock));
            return;
        }
        if (edge <= FieldGround.HedgeHalf || g.OnTheGreen(x, z)) return;
        switch (use)
        {
            case FieldGround.Use.Plough:
                if (roll < 0.22f) into.stones.Add(new TestStone(new Vector3(x, h, z), Mathf.Lerp(0.05f, 0.16f, u * u), 0.55f, turn, 0.2f + 0.3f * tone, shape));
                else if (roll > 0.9985f) into.stones.Add(new TestStone(new Vector3(x, h, z), Mathf.Lerp(0.25f, 0.6f, u), 0.6f, turn, tone, shape));
                break;
            case FieldGround.Use.Pasture:
            case FieldGround.Use.Ridged:
                float wet = b < 30f ? 1f - b / 30f : 0f;
                float clump = Mathf.Clamp01(0.2f + 1.6f * TestGround.Noise(x / 7f, z / 7f, 1248));
                if (roll < (0.012f + 0.12f * wet) * clump) into.tufts.Add(new TestTuft(new Vector3(x, h, z), Mathf.Lerp(0.25f, 0.55f, u), Mathf.Lerp(0.4f, 0.8f, u), turn, tone, wet > 0.3f ? TestTuftKind.Rush : TestTuftKind.Tussock));
                else if (roll > 0.9992f) into.stones.Add(new TestStone(new Vector3(x, h, z), Mathf.Lerp(0.3f, 0.9f, u), 0.55f, turn, tone, shape));
                break;
            case FieldGround.Use.Meadow:
                if (roll < 0.04f) into.tufts.Add(new TestTuft(new Vector3(x, h, z), Mathf.Lerp(0.3f, 0.6f, u), Mathf.Lerp(0.5f, 0.9f, u), turn, tone, TestTuftKind.Tussock));
                break;
        }
    }
}
