using System.Collections.Generic;
using UnityEngine;

// What lies and grows on the mountain test ground (C143's biome grounds): stones where rock fell and ice and water left them (talus blocks sorted by their fall, the biggest run out to the toe; boulders on the cirque floor; ice-dropped erratics on the bench; till stones on the moraines; cobbles in the stream), tufts by the ground (tussocks in the meadow, sedges where it is wet, dwarf shrubs on dry slopes near the treeline, cushion plants on stony ground above it) and conifers as points with a kind and a size: a forest band on the drained lower slopes and moraines, thinning upward into pines and then wind-pressed krummholz at the treeline, none on the wet bench, in the rockfall's tracks, on live scree or under the snow. Each thing is placed by a fixed hash of the place in its cell and kept by how likely the ground makes it, never a seed.
public enum MountainTuftKind { Tussock, Sedge, Shrub, Cushion }

public enum MountainTreeKind { Spruce, Pine, Krummholz }

public readonly struct MountainStone
{
    public readonly Vector3 at;
    public readonly float size, flat, turn, tone;
    public readonly int shape;

    public MountainStone(Vector3 at, float size, float flat, float turn, float tone, int shape)
    {
        this.at = at;
        this.size = size;
        this.flat = flat;
        this.turn = turn;
        this.tone = tone;
        this.shape = shape;
    }
}

public readonly struct MountainTuft
{
    public readonly Vector3 at;
    public readonly float wide, high, turn, tone;
    public readonly MountainTuftKind kind;

    public MountainTuft(Vector3 at, float wide, float high, float turn, float tone, MountainTuftKind kind)
    {
        this.at = at;
        this.wide = wide;
        this.high = high;
        this.turn = turn;
        this.tone = tone;
        this.kind = kind;
    }
}

public readonly struct MountainTree
{
    public readonly Vector3 at;
    public readonly float high, crown, lean, tone;
    public readonly MountainTreeKind kind;

    public MountainTree(Vector3 at, float high, float crown, float lean, float tone, MountainTreeKind kind)
    {
        this.at = at;
        this.high = high;
        this.crown = crown;
        this.lean = lean;
        this.tone = tone;
        this.kind = kind;
    }
}

public sealed class MountainGroundScatter
{
    public const float Cell = 0.8f, TreeCell = 3.2f, ErraticCell = 14f;
    public const int Shapes = 6;
    public readonly List<MountainStone> stones = new();
    public readonly List<MountainTuft> tufts = new();
    public readonly List<MountainTree> trees = new();

    public static MountainGroundScatter Make()
    {
        int n = Mathf.CeilToInt(MountainGround.Size / Cell);
        var rows = new MountainGroundScatter[n];
        System.Threading.Tasks.Parallel.For(0, n, j =>
        {
            var row = new MountainGroundScatter();
            for (int i = 0; i < n; i++) row.Place(i, j);
            rows[j] = row;
        });
        int t = Mathf.CeilToInt(MountainGround.Size / TreeCell);
        var treeRows = new MountainGroundScatter[t];
        System.Threading.Tasks.Parallel.For(0, t, j =>
        {
            var row = new MountainGroundScatter();
            for (int i = 0; i < t; i++) row.Tree(i, j);
            treeRows[j] = row;
        });
        var all = new MountainGroundScatter();
        foreach (var row in rows)
        {
            all.stones.AddRange(row.stones);
            all.tufts.AddRange(row.tufts);
        }
        foreach (var row in treeRows) all.trees.AddRange(row.trees);
        int e = Mathf.CeilToInt(MountainGround.Size / ErraticCell);
        for (int j = 0; j < e; j++)
            for (int i = 0; i < e; i++) all.Erratic(i, j);
        return all;
    }

    static float U(int i, int j, int salt) => TestGround.Hash(i, j, salt) * 0.5f + 0.5f;

    void Place(int i, int j)
    {
        float x = (i + 0.5f + 0.45f * TestGround.Hash(i, j, 501)) * Cell, z = (j + 0.5f + 0.45f * TestGround.Hash(i, j, 502)) * Cell;
        float h = MountainGround.Height(x, z);
        if (h < MountainGround.WaterAt(x, z) - 0.1f) return;
        float slope = MountainGround.Slope(x, z), hollow = MountainGround.Hollow(x, z);
        var look = MountainGround.Look(x, z, h, slope, hollow);
        float roll = U(i, j, 503);
        float stone = StoneChance(x, z, h, slope, look, out float big);
        if (roll < stone)
        {
            float u = U(i, j, 504);
            float size = Mathf.Lerp(0.08f, 0.35f + 2.4f * big, u * u * u);
            stones.Add(new MountainStone(new Vector3(x, h, z), size, 0.5f + 0.35f * U(i, j, 505), TestGround.Hash(i, j, 506) * 180f, U(i, j, 507),
                Mathf.Abs((int)(TestGround.Hash(i, j, 508) * 1000f)) % Shapes));
            return;
        }
        float tuft = TuftChance(x, z, h, slope, look, out var kind);
        if (roll > 1f - tuft)
        {
            float u = U(i, j, 509);
            float wide, high;
            switch (kind)
            {
                case MountainTuftKind.Sedge: wide = Mathf.Lerp(0.2f, 0.45f, u); high = Mathf.Lerp(0.35f, 0.7f, U(i, j, 510)); break;
                case MountainTuftKind.Shrub: wide = Mathf.Lerp(0.4f, 1.3f, u * u); high = Mathf.Lerp(0.2f, 0.6f, U(i, j, 510)); break;
                case MountainTuftKind.Cushion: wide = Mathf.Lerp(0.12f, 0.45f, u * u); high = Mathf.Lerp(0.04f, 0.1f, U(i, j, 510)); break;
                default: wide = Mathf.Lerp(0.15f, 0.45f, u * u); high = wide * Mathf.Lerp(0.7f, 1.3f, U(i, j, 510)); break;
            }
            tufts.Add(new MountainTuft(new Vector3(x, h, z), wide, high, TestGround.Hash(i, j, 511) * 180f, U(i, j, 512), kind));
        }
    }

    public static float StoneChance(float x, float z, float h, float slope, MountainLook look, out float big)
    {
        float talus = MountainGround.Talus(x, z);
        float toe = talus > 0.05f ? 1f - Mathf.Clamp01((slope - 0.15f) / 0.45f) : 0f;
        big = Mathf.Clamp01(0.25f + 0.75f * toe) * (talus > 0.05f ? 1f : 0.35f);
        float onTalus = Mathf.Clamp01(talus / 0.6f) * (0.35f + 0.25f * toe);
        var m = MountainGround.Place(x, z);
        float floor = m.s < 70f && m.d < MountainGround.FloorHalf(m.s) + 15f ? 0.04f + 0.1f * MountainGround.Patch(x, z, 20f, 521) : 0f;
        if (floor > 0f) big = Mathf.Max(big, 0.45f);
        float riegel = look.rock > 0.3f && m.s > 60f && m.s < 165f ? 0.03f : 0f;
        float till = MountainGround.Moraine(m) > 1f ? 0.012f + 0.05f * look.shingle : 0f;
        float bed = look.shingle > 0.3f ? 0.25f * look.shingle : 0f;
        float field = 0.002f * Mathf.Clamp01(TestGround.Noise(x / 25f, z / 25f, 522) * 2f + 0.4f);
        float crag = look.rock > 0.5f ? 0.02f : 0f;
        if (look.shingle > 0.3f) big = 0.05f;
        float chance = onTalus * Mathf.Clamp01(look.scree + 0.3f) + floor + riegel + till + bed + field + crag;
        return Mathf.Clamp01(chance * (1f - look.snow));
    }

    public static float TuftChance(float x, float z, float h, float slope, MountainLook look, out MountainTuftKind kind)
    {
        kind = MountainTuftKind.Tussock;
        if (look.snow > 0.3f || look.rock > 0.6f || look.scree > 0.6f || look.earth > 0.5f || look.shingle > 0.5f) return 0f;
        float green = look.Grass + look.moss;
        float wet = look.moss + look.mud + (look.lush > 0.75f ? 0.4f : 0f);
        float above = Mathf.Clamp01((h - MountainGround.TreesTo) / 30f);
        float stony = Mathf.Clamp01(look.scree * 2f + look.rock * 1.5f + MountainGround.Talus(x, z) * 0.3f);
        float clump = Mathf.Clamp01(0.5f + 1.4f * TestGround.Noise(x / 7f, z / 7f, 531) + 0.6f * TestGround.Noise(x / 2.2f, z / 2.2f, 532));
        float dry = Mathf.Clamp01((slope - 0.15f) / 0.3f) * (1f - wet);
        float band = Mathf.Clamp01(1f - Mathf.Abs(h - MountainGround.TreesTo - 5f) / 35f);
        if (wet > 0.45f && MountainGround.Patch(x, z, 8f, 533) > 0.3f)
        {
            kind = MountainTuftKind.Sedge;
            return Mathf.Clamp01(0.12f + 0.4f * wet);
        }
        if (above > 0.3f && stony > 0.15f)
        {
            kind = MountainTuftKind.Cushion;
            return Mathf.Clamp01(0.1f * above * (0.5f + stony) * clump);
        }
        if (band * dry > 0.2f && MountainGround.Patch(x, z, 12f, 534) > 0.45f)
        {
            kind = MountainTuftKind.Shrub;
            return Mathf.Clamp01(0.08f + 0.2f * band * dry);
        }
        return Mathf.Clamp01((0.03f + 0.3f * look.lush * look.lush) * clump * green * (1f - 0.6f * above));
    }

    public static float TreeChance(float x, float z, float h, float slope, MountainLook look)
    {
        if (look.water > 0f || look.snow > 0.1f || look.rock > 0.4f || look.scree > 0.35f || look.mud > 0.3f || look.shingle > 0.3f) return 0f;
        if (h < MountainGround.TreesFrom || h > MountainGround.TreesTo + 4f) return 0f;
        if (MountainGround.Fallen(x, z) > 2f) return 0f;
        var r = MountainGround.StreamAt(x, z);
        if (r.from < r.half + r.plain + 2f) return 0f;
        var m = MountainGround.Place(x, z);
        float drained = Mathf.Clamp01((slope - 0.1f) / 0.12f);
        drained = Mathf.Max(drained, 0.6f * Mathf.Clamp01((MountainGround.Moraine(m) - 0.8f) / 1.5f));
        drained *= 1f - 0.8f * Mathf.Clamp01(look.moss * 2f);
        float band = 1f - MountainGround.Ease(Mathf.Clamp01((h - MountainGround.TreesFullTo - 6f * TestGround.Noise(x / 40f, z / 40f, 541)) / (MountainGround.TreesTo - MountainGround.TreesFullTo)));
        float steep = 1f - MountainGround.Ease(Mathf.Clamp01((slope - 0.85f) / 0.3f));
        float clump = MountainGround.Patch(x, z, 22f, 542);
        float glades = MountainGround.Patch(x, z, 45f, 543);
        float groves = Mathf.Lerp(0.15f + 0.85f * glades, 0.1f + 0.9f * clump * glades, Mathf.Clamp01((h - 72f) / 24f));
        return Mathf.Clamp01(drained * steep * groves * Mathf.Max(band, 0.35f * clump * Mathf.Clamp01(1f - (h - MountainGround.TreesTo) / 6f)));
    }

    void Tree(int i, int j)
    {
        float x = (i + 0.5f + 0.48f * TestGround.Hash(i, j, 551)) * TreeCell, z = (j + 0.5f + 0.48f * TestGround.Hash(i, j, 552)) * TreeCell;
        float h = MountainGround.Height(x, z);
        float slope = MountainGround.Slope(x, z);
        var look = MountainGround.Look(x, z, h, slope, MountainGround.Hollow(x, z));
        float chance = TreeChance(x, z, h, slope, look);
        if (U(i, j, 553) >= chance) return;
        float up = Mathf.Clamp01((h - MountainGround.TreesFrom) / (MountainGround.TreesTo - MountainGround.TreesFrom));
        float u = U(i, j, 554);
        MountainTreeKind kind;
        float high, crown;
        float krumm = Mathf.Clamp01((h - (MountainGround.TreesTo - 12f + 4f * TestGround.Noise(x / 30f, z / 30f, 555))) / 8f);
        if (U(i, j, 556) < krumm)
        {
            kind = MountainTreeKind.Krummholz;
            high = Mathf.Lerp(0.5f, 2.2f, u);
            crown = Mathf.Lerp(0.8f, 2.2f, U(i, j, 557));
        }
        else if (U(i, j, 558) < Mathf.Clamp01((up - 0.45f) / 0.35f))
        {
            kind = MountainTreeKind.Pine;
            high = Mathf.Lerp(4f, 14f, u) * (1.15f - 0.5f * up);
            crown = high * Mathf.Lerp(0.18f, 0.28f, U(i, j, 557));
        }
        else
        {
            kind = MountainTreeKind.Spruce;
            high = Mathf.Lerp(7f, 27f, u * (0.6f + 0.4f * u)) * (1.1f - 0.45f * up);
            crown = high * Mathf.Lerp(0.13f, 0.19f, U(i, j, 557)) + 0.4f;
        }
        trees.Add(new MountainTree(new Vector3(x, h, z), high, crown, 4f * TestGround.Hash(i, j, 559) * up, U(i, j, 560), kind));
    }

    void Erratic(int i, int j)
    {
        float x = (i + 0.5f + 0.45f * TestGround.Hash(i, j, 571)) * ErraticCell, z = (j + 0.5f + 0.45f * TestGround.Hash(i, j, 572)) * ErraticCell;
        var m = MountainGround.Place(x, z);
        if (m.s < 150f || m.s > 380f || m.d > MountainGround.FloorHalf(m.s) + 25f) return;
        float h = MountainGround.Height(x, z);
        if (h < MountainGround.WaterAt(x, z) + 0.3f) return;
        var r = MountainGround.StreamAt(x, z);
        if (r.from < r.half + r.plain + 3f) return;
        if (U(i, j, 573) > 0.16f) return;
        float u = U(i, j, 574);
        stones.Add(new MountainStone(new Vector3(x, h, z), Mathf.Lerp(1.2f, 3.8f, u * u), 0.6f + 0.3f * U(i, j, 575), TestGround.Hash(i, j, 576) * 180f, U(i, j, 577),
            Mathf.Abs((int)(TestGround.Hash(i, j, 578) * 1000f)) % Shapes));
    }
}
