using System.Collections.Generic;
using UnityEngine;

// What lies on the fjord test ground (C143's biome grounds): its stones, plants and birches, each placed by a fixed hash of the place and kept by how likely the ground there makes it, never a seed. Blocks fallen down the couloirs lie on the scree cones sorted by size, the largest rolled to the toe and past it; shingle and pebbles on the shores, the river's banks and the waterfall's stream; a few blocks on the ledges and the plain. Heather on the dry slopes, ledges and the upland, tussocks in the grass, rushes in the wet, ferns under the birches, juniper on the rocky lower slopes; birches in clumps where the slope eases low down, never on the scree, the rock, the wet or the water.
public enum FjordPlantKind { Heather, Tussock, Rush, Fern, Juniper }

public enum FjordTreeKind { Birch }

public readonly struct FjordStone
{
    public readonly Vector3 at;
    public readonly float size, flat, turn, tone;
    public readonly int shape;

    public FjordStone(Vector3 at, float size, float flat, float turn, float tone, int shape)
    {
        this.at = at;
        this.size = size;
        this.flat = flat;
        this.turn = turn;
        this.tone = tone;
        this.shape = shape;
    }
}

public readonly struct FjordPlant
{
    public readonly Vector3 at;
    public readonly float wide, high, turn, tone;
    public readonly FjordPlantKind kind;

    public FjordPlant(Vector3 at, float wide, float high, float turn, float tone, FjordPlantKind kind)
    {
        this.at = at;
        this.wide = wide;
        this.high = high;
        this.turn = turn;
        this.tone = tone;
        this.kind = kind;
    }
}

public readonly struct FjordTree
{
    public readonly Vector3 at;
    public readonly float high, crown, lean, turn, tone;
    public readonly int stems;
    public readonly FjordTreeKind kind;

    public FjordTree(Vector3 at, float high, float crown, float lean, float turn, float tone, int stems, FjordTreeKind kind)
    {
        this.at = at;
        this.high = high;
        this.crown = crown;
        this.lean = lean;
        this.turn = turn;
        this.tone = tone;
        this.stems = stems;
        this.kind = kind;
    }
}

public sealed class FjordGroundScatter
{
    public const float Cell = 0.9f, TreeCell = 3.2f, LeastTreeApart = 2.2f;
    public const int Shapes = 6;
    public readonly List<FjordStone> stones = new();
    public readonly List<FjordPlant> plants = new();
    public readonly List<FjordTree> trees = new();

    public static FjordGroundScatter Make()
    {
        int n = Mathf.CeilToInt(FjordGround.Size / Cell);
        var rows = new FjordGroundScatter[n];
        System.Threading.Tasks.Parallel.For(0, n, j =>
        {
            var row = new FjordGroundScatter();
            for (int i = 0; i < n; i++) row.Place(i, j);
            rows[j] = row;
        });
        int m = Mathf.CeilToInt(FjordGround.Size / TreeCell);
        var treeRows = new FjordGroundScatter[m];
        System.Threading.Tasks.Parallel.For(0, m, j =>
        {
            var row = new FjordGroundScatter();
            for (int i = 0; i < m; i++) row.Tree(i, j);
            treeRows[j] = row;
        });
        var all = new FjordGroundScatter();
        foreach (var row in rows)
        {
            all.stones.AddRange(row.stones);
            all.plants.AddRange(row.plants);
        }
        foreach (var row in treeRows) all.trees.AddRange(row.trees);
        return all;
    }

    static float U(int i, int j, int salt) => FjordGround.Hash(i, j, salt) * 0.5f + 0.5f;

    void Place(int i, int j)
    {
        float x = (i + 0.5f + 0.45f * FjordGround.Hash(i, j, 801)) * Cell, z = (j + 0.5f + 0.45f * FjordGround.Hash(i, j, 802)) * Cell;
        float h = FjordGround.Height(x, z);
        if (h < FjordGround.Water - 0.1f) return;
        float slope = FjordGround.Slope(x, z);
        var form = FjordGround.Form(x, z);
        var cover = FjordGround.Look(x, z, h, slope, FjordGround.Hollow(x, z), form);
        if (cover == FjordCover.Water) return;
        float roll = U(i, j, 803);
        float stone = StoneChance(x, z, slope, cover, form, out float biggest);
        if (roll < stone)
        {
            float u = U(i, j, 804);
            float size = Mathf.Lerp(0.06f, biggest, u * u * u);
            stones.Add(new FjordStone(new Vector3(x, h, z), size, 0.4f + 0.4f * U(i, j, 805), FjordGround.Hash(i, j, 806) * 180f, U(i, j, 807),
                Mathf.Abs((int)(FjordGround.Hash(i, j, 808) * 1000f)) % Shapes));
            return;
        }
        float plant = PlantChance(x, z, h, slope, cover, out var kind);
        if (roll > 1f - plant)
        {
            float u = U(i, j, 809);
            float wide, high;
            switch (kind)
            {
                case FjordPlantKind.Heather: wide = Mathf.Lerp(0.25f, 0.7f, u); high = Mathf.Lerp(0.15f, 0.4f, U(i, j, 810)); break;
                case FjordPlantKind.Rush: wide = Mathf.Lerp(0.2f, 0.45f, u); high = Mathf.Lerp(0.5f, 0.9f, U(i, j, 810)); break;
                case FjordPlantKind.Fern: wide = Mathf.Lerp(0.4f, 0.9f, u); high = Mathf.Lerp(0.4f, 0.8f, U(i, j, 810)); break;
                case FjordPlantKind.Juniper: wide = Mathf.Lerp(0.5f, 1.4f, u); high = Mathf.Lerp(0.3f, 0.9f, U(i, j, 810)); break;
                default: wide = Mathf.Lerp(0.15f, 0.45f, u * u); high = wide * Mathf.Lerp(0.8f, 1.4f, U(i, j, 810)); break;
            }
            plants.Add(new FjordPlant(new Vector3(x, h, z), wide, high, FjordGround.Hash(i, j, 811) * 180f, U(i, j, 812), kind));
        }
    }

    public static float StoneChance(float x, float z, float slope, FjordCover cover, FjordForm form, out float biggest)
    {
        biggest = 0.4f;
        float chance = 0f;
        if (form == FjordForm.Cone || cover == FjordCover.Scree || RunOut(x, z, out _) > 0f)
        {
            float down = RunOut(x, z, out float share);
            biggest = Mathf.Lerp(0.35f, 2.6f, share);
            chance = cover == FjordCover.Scree ? 0.22f + 0.2f * share : 0.05f + 0.15f * down;
        }
        else if (cover == FjordCover.Shingle) { chance = 0.3f; biggest = 0.3f; }
        else if (cover == FjordCover.Rock || cover == FjordCover.Slab) { chance = slope < 0.9f ? 0.03f : 0f; biggest = 1.2f; }
        else if (form == FjordForm.Plain || form == FjordForm.Flat) { chance = 0.002f * (1f + 4f * Mathf.Clamp01(FjordGround.Noise(x / 5f, z / 5f, 821) * 3f - 1.5f)); biggest = 0.9f; }
        else { chance = 0.01f; biggest = 0.8f; }
        return Mathf.Clamp01(chance);
    }

    public static float RunOut(float x, float z, out float share)
    {
        share = 0f;
        float most = 0f;
        var p = new Vector2(x, z);
        foreach (var c in FjordGround.Cones)
        {
            float d = FjordGround.ConeDistance(c, x, z);
            if (d > c.toe + 30f) continue;
            float s = Mathf.Clamp01(d / c.toe);
            if (s > share) share = s;
            float past = d > c.toe ? 1f - Mathf.Clamp01((d - c.toe) / 30f) : 1f;
            most = Mathf.Max(most, past * s);
        }
        return most;
    }

    public static float PlantChance(float x, float z, float h, float slope, FjordCover cover, out FjordPlantKind kind)
    {
        float n = FjordGround.Noise(x / 6f, z / 6f, 831) + 0.5f * FjordGround.Noise(x / 2f, z / 2f, 832);
        float clump = Mathf.Clamp01(0.5f + 1.2f * n);
        kind = FjordPlantKind.Tussock;
        switch (cover)
        {
            case FjordCover.Heather:
                kind = FjordPlantKind.Heather;
                return 0.55f * (0.4f + 0.6f * clump);
            case FjordCover.Grass:
                if (Woody(x, z) > 0.5f && h < 150f)
                {
                    kind = FjordPlantKind.Fern;
                    return 0.35f * clump;
                }
                if (slope > 0.4f && h < 120f && FjordGround.Patch(x, z, 25f, 833) > 0.7f)
                {
                    kind = FjordPlantKind.Juniper;
                    return 0.06f;
                }
                return 0.08f + 0.2f * clump;
            case FjordCover.Moss:
                kind = h < FjordGround.PlainHigh ? FjordPlantKind.Rush : FjordPlantKind.Tussock;
                return 0.3f * clump;
            case FjordCover.Mud:
                kind = FjordPlantKind.Rush;
                return h > FjordGround.Water + 0.2f ? 0.25f * clump : 0f;
            case FjordCover.Rock:
            case FjordCover.Slab:
                kind = FjordPlantKind.Heather;
                return slope < 0.9f ? 0.12f * clump : 0f;
            case FjordCover.Scree:
                kind = FjordPlantKind.Juniper;
                return slope < 0.55f ? 0.01f : 0f;
            default:
                return 0f;
        }
    }

    public static float Woody(float x, float z) => FjordGround.Patch(x, z, 40f, 841);

    void Tree(int i, int j)
    {
        float x = (i + 0.5f + 0.42f * FjordGround.Hash(i, j, 851)) * TreeCell, z = (j + 0.5f + 0.42f * FjordGround.Hash(i, j, 852)) * TreeCell;
        float chance = TreeChance(x, z, out float h, out float slope);
        if (U(i, j, 853) >= chance) return;
        float u = U(i, j, 854);
        float tall = Mathf.Lerp(4f, 13f, u) * (1f - 0.5f * Mathf.Clamp01((h - 60f) / 160f)) * (1f - 0.35f * Mathf.Clamp01(slope / 0.7f));
        int stems = U(i, j, 855) < 0.35f ? 2 + (int)(U(i, j, 856) * 2.99f) : 1;
        var down = FjordGround.Downhill(x, z);
        float lean = Mathf.Clamp(down.magnitude * 6f, 0f, 8f) + 3f * U(i, j, 857);
        trees.Add(new FjordTree(new Vector3(x, h, z), tall, tall * Mathf.Lerp(0.35f, 0.55f, U(i, j, 858)), lean, FjordGround.Hash(i, j, 859) * 180f, U(i, j, 860), stems, FjordTreeKind.Birch));
    }

    public static float TreeChance(float x, float z, out float h, out float slope)
    {
        h = FjordGround.Height(x, z);
        slope = 0f;
        if (h < FjordGround.PlainHigh || h > 230f) return 0f;
        if (Vector2.Distance(new Vector2(x, z), FjordGround.Site) < FjordGround.SiteRadius + 6f) return 0f;
        slope = FjordGround.Slope(x, z);
        if (slope > 0.75f) return 0f;
        var cover = FjordGround.Cover(x, z);
        if (cover != FjordCover.Grass && cover != FjordCover.Heather && cover != FjordCover.Moss) return 0f;
        var form = FjordGround.Form(x, z);
        float wood = Woody(x, z);
        float ease = 1f - Mathf.Clamp01((slope - 0.2f) / 0.55f) * 0.5f;
        float low = 1f - Mathf.Clamp01((h - 120f) / 110f);
        float where = form == FjordForm.Plain ? 0.5f * Mathf.Clamp01((h - FjordGround.PlainHigh - 0.4f) / 0.6f) : 1f;
        return Mathf.Clamp01(0.95f * wood * ease * low * where);
    }
}
