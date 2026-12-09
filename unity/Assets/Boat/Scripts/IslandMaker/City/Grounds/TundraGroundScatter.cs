using System.Collections.Generic;
using UnityEngine;

// What lies on the tundra ground (C143's biome test grounds): stones and low plants, each placed by a fixed hash of the place in a cell a little under a metre and kept by how likely the ground there makes it, never a seed. Cobbles and pebbles on the stream's gravel with a few boulders the ice brought; stones the frost heaved up standing tilted on the plain, thickest round the frost boils' rims and on the gravel terrace; cottongrass tussocks on the moist ground, sedge and cottongrass by the water and in the wet polygons, dwarf willow along the stream's banks and the snow's lee, dwarf birch on the drier rims; no tree, nothing in the water or on the snow.
public enum TundraPlantKind { Tussock, Sedge, Cotton, Willow, Birch }

public readonly struct TundraStone
{
    public readonly Vector3 at;
    public readonly float size, flat, tilt, turn, tone;
    public readonly int shape;

    public TundraStone(Vector3 at, float size, float flat, float tilt, float turn, float tone, int shape)
    {
        this.at = at;
        this.size = size;
        this.flat = flat;
        this.tilt = tilt;
        this.turn = turn;
        this.tone = tone;
        this.shape = shape;
    }
}

public readonly struct TundraPlant
{
    public readonly Vector3 at;
    public readonly float wide, high, turn, tone;
    public readonly TundraPlantKind kind;

    public TundraPlant(Vector3 at, float wide, float high, float turn, float tone, TundraPlantKind kind)
    {
        this.at = at;
        this.wide = wide;
        this.high = high;
        this.turn = turn;
        this.tone = tone;
        this.kind = kind;
    }
}

public sealed class TundraGroundScatter
{
    public const float Cell = 0.7f;
    public const int Shapes = 6, Pebbles = 5;
    public readonly List<TundraStone> stones = new();
    public readonly List<TundraPlant> plants = new();

    public static TundraGroundScatter Make()
    {
        int n = Mathf.CeilToInt(TundraGround.Size / Cell);
        var rows = new TundraGroundScatter[n];
        System.Threading.Tasks.Parallel.For(0, n, j =>
        {
            var row = new TundraGroundScatter();
            for (int i = 0; i < n; i++) row.Place(i, j);
            rows[j] = row;
        });
        var all = new TundraGroundScatter();
        foreach (var row in rows)
        {
            all.stones.AddRange(row.stones);
            all.plants.AddRange(row.plants);
        }
        return all;
    }

    static float U(int i, int j, int salt) => TestGround.Hash(i, j, salt) * 0.5f + 0.5f;

    void Place(int i, int j)
    {
        float x = (i + 0.5f + 0.45f * TestGround.Hash(i, j, 1401)) * Cell, z = (j + 0.5f + 0.45f * TestGround.Hash(i, j, 1402)) * Cell;
        var p = TundraGround.Place(x, z);
        float snow = p.zone == TundraZone.Floor || p.water > p.ground - 0.05f ? 0f : TundraGround.SnowDepth(x, z, p);
        float h = p.ground + snow;
        if (p.water > p.ground - 0.03f || snow > 0.04f) return;
        float roll = U(i, j, 1403);
        float shingle = p.zone == TundraZone.Floor ? 1f - Mathf.Clamp01((Mathf.Abs(p.u) / p.edge - 0.8f) / 0.2f) * 0.6f : p.zone == TundraZone.Terrace ? 0.25f : 0f;
        if (shingle > 0.2f)
            for (int k = 0; k < Pebbles; k++)
            {
                if (U(i, j, 1451 + k) > shingle * 0.8f) continue;
                float px = (i + 0.5f + 0.5f * TestGround.Hash(i, j, 1461 + k)) * Cell, pz = (j + 0.5f + 0.5f * TestGround.Hash(i, j, 1471 + k)) * Cell;
                var q = TundraGround.Place(px, pz);
                if (q.water > q.ground - 0.03f) continue;
                float u = U(i, j, 1481 + k);
                stones.Add(new TundraStone(new Vector3(px, q.ground, pz), Mathf.Lerp(0.03f, 0.16f, u * u), 0.4f + 0.3f * u, 0f, u * 977f % 180f, U(i, j, 1491 + k), k % Shapes));
            }
        float stone = StoneChance(x, z, p);
        if (roll < stone)
        {
            float u = U(i, j, 1404);
            bool river = p.zone == TundraZone.Floor;
            float size = river ? Mathf.Lerp(0.12f, 1.4f, Mathf.Pow(u, 5f)) : Mathf.Lerp(0.1f, 1.1f, Mathf.Pow(u, 4f));
            float tilt = river ? 0f : 15f + 55f * U(i, j, 1409) * (1f - Mathf.Clamp01(size - 0.4f));
            float sink = river ? 0.15f * size : 0.3f * size;
            stones.Add(new TundraStone(new Vector3(x, h - sink, z), size, 0.45f + 0.35f * U(i, j, 1405), tilt, TestGround.Hash(i, j, 1406) * 180f, U(i, j, 1407), Mathf.Abs((int)(TestGround.Hash(i, j, 1408) * 1000f)) % Shapes));
            return;
        }
        float slope = Mathf.Abs(p.zone == TundraZone.Floor ? 0f : TundraGround.Slope(x, z));
        float chance = PlantChance(x, z, p, slope, out var kind);
        if (roll > 1f - chance)
        {
            float u = U(i, j, 1410), v = U(i, j, 1411);
            float wide, high;
            switch (kind)
            {
                case TundraPlantKind.Tussock: wide = Mathf.Lerp(0.18f, 0.35f, u); high = Mathf.Lerp(0.15f, 0.35f, v); break;
                case TundraPlantKind.Sedge: wide = Mathf.Lerp(0.15f, 0.4f, u); high = Mathf.Lerp(0.2f, 0.45f, v); break;
                case TundraPlantKind.Cotton: wide = Mathf.Lerp(0.1f, 0.25f, u); high = Mathf.Lerp(0.25f, 0.45f, v); break;
                case TundraPlantKind.Willow: wide = Mathf.Lerp(0.4f, 1.8f, u * u); high = wide * Mathf.Lerp(0.35f, 0.8f, v); break;
                default: wide = Mathf.Lerp(0.3f, 0.9f, u); high = Mathf.Lerp(0.12f, 0.4f, v); break;
            }
            plants.Add(new TundraPlant(new Vector3(x, h, z), wide, high, TestGround.Hash(i, j, 1412) * 180f, U(i, j, 1413), kind));
        }
    }

    public static float StoneChance(float x, float z, TundraPlace p)
    {
        if (p.zone == TundraZone.Floor) return 0.01f + 0.05f * TestGround.Patch(x, z, 20f, 1421);
        if (p.zone == TundraZone.Bank) return 0.04f;
        float field = 0.004f + 0.012f * Mathf.Clamp01(TestGround.Noise(x / 30f, z / 30f, 1422) * 2f) * (1f - p.lowness);
        float rim = p.boil > 0.15f && p.boil < 0.8f ? 0.12f : 0f;
        float terrace = 0.008f * p.terrace;
        float pingo = p.pingo > 0.6f ? 0.02f : 0f;
        return Mathf.Clamp01(field + rim + terrace + pingo);
    }

    public static float PlantChance(float x, float z, TundraPlace p, float slope, out TundraPlantKind kind)
    {
        kind = TundraPlantKind.Tussock;
        if (p.boil > 0.5f) return 0f;
        float aboveWater = p.water > float.NegativeInfinity ? p.ground - p.water : 9f;
        float wet = Mathf.Clamp01(p.shore + 0.6f * p.bead + (aboveWater < 0.3f ? 1f : 0f) + 0.6f * p.trough * p.lowness + 0.4f * p.basin * p.centre);
        if (p.zone == TundraZone.Floor)
        {
            float old = Mathf.Clamp01((Mathf.Abs(p.u) / p.edge - 0.75f) / 0.2f);
            kind = TundraPlantKind.Willow;
            return 0.04f * old * TestGround.Patch(x, z, 14f, 1431);
        }
        float lee = TundraGround.Height(x, z) - p.ground;
        float banks = p.zone == TundraZone.Bank || (Mathf.Abs(p.u) - p.edge < 14f && p.zone != TundraZone.Terrace) ? 1f : 0f;
        float willow = 0.06f * Mathf.Max(banks, 0.7f * p.bead) * TestGround.Patch(x, z, 12f, 1432);
        if (U((int)(x * 3f), (int)(z * 3f), 1433) < willow * 8f) { kind = TundraPlantKind.Willow; return willow + 0.02f * lee; }
        if (wet > 0.45f)
        {
            kind = TestGround.Patch(x, z, 6f, 1434) > 0.55f ? TundraPlantKind.Cotton : TundraPlantKind.Sedge;
            return 0.25f + 0.25f * wet;
        }
        float rim = p.lowness * (1f - p.centre) * (1f - p.trough);
        float birch = 0.05f * Mathf.Clamp01(rim + (1f - p.lowness) * 0.4f) * TestGround.Patch(x, z, 20f, 1435) * (1f - p.terrace);
        if (U((int)(x * 3f), (int)(z * 3f), 1436) < birch * 6f) { kind = TundraPlantKind.Birch; return birch; }
        float moist = Mathf.Clamp01(p.lowness * 0.7f + 0.3f) * (1f - p.terrace) * (1f - p.pingo) * Mathf.Clamp01(1f - slope * 2f);
        float tussocky = TestGround.Patch(x, z, 40f, 1437);
        return 0.02f + 0.4f * moist * tussocky;
    }
}
