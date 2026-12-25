using System.Collections.Generic;
using UnityEngine;

// What lies on the coastal test ground (C143's biome grounds): each thing placed by a fixed hash of the place in a cell a little under a metre and kept by how likely the ground there makes it, never a seed. Fallen blocks heaped at the sea cliffs' foot and strewn smaller out across the platform, boulders where the beach meets the headlands, cobbles in the stream; pebbles thick on the shingle; wrack and driftwood along the strandline at the berm's top and weed on the low platform; marram in clumps on the foredune, tussocks on the fixed dunes and in the grass, rushes by the stream and in the dune slack, thrift on the cliff tops, gorse in the shelter of the slopes, and a few thorn trees leaning away from the wind in the stream's valley.
public enum CoastalThingKind { Stone, Pebble, Wrack, Driftwood, Marram, Tussock, Rush, Thrift, Gorse, Thorn }

public readonly struct CoastalThing
{
    public readonly Vector3 at;
    public readonly float size, high, turn, tone;
    public readonly int shape;
    public readonly CoastalThingKind kind;

    public CoastalThing(CoastalThingKind kind, Vector3 at, float size, float high, float turn, float tone, int shape)
    {
        this.kind = kind;
        this.at = at;
        this.size = size;
        this.high = high;
        this.turn = turn;
        this.tone = tone;
        this.shape = shape;
    }
}

public sealed class CoastalGroundScatter
{
    public const float Cell = 0.7f;
    public const int Shapes = 6, Pebbles = 7;
    public readonly List<CoastalThing> things = new();

    public static CoastalGroundScatter Make()
    {
        int n = Mathf.CeilToInt(CoastalGround.Size / Cell);
        var rows = new CoastalGroundScatter[n];
        LowWork.For(0, n, j =>
        {
            var row = new CoastalGroundScatter();
            for (int i = 0; i < n; i++) row.Place(i, j);
            rows[j] = row;
        });
        var all = new CoastalGroundScatter();
        foreach (var row in rows) all.things.AddRange(row.things);
        return all;
    }

    public int Count(CoastalThingKind kind)
    {
        int n = 0;
        foreach (var t in things)
            if (t.kind == kind) n++;
        return n;
    }

    static float U(int i, int j, int salt) => TestGround.Hash(i, j, salt) * 0.5f + 0.5f;

    void Place(int i, int j)
    {
        float x = (i + 0.5f + 0.45f * TestGround.Hash(i, j, 801)) * Cell, z = (j + 0.5f + 0.45f * TestGround.Hash(i, j, 802)) * Cell;
        var p = CoastalGround.At(x, z);
        float h = p.height;
        if (h < p.water - 0.02f) return;
        float slope = CoastalGround.Slope(x, z), hollow = CoastalGround.Hollow(x, z);
        var look = CoastalCovers.Look(x, z, p, slope, hollow);
        float roll = U(i, j, 803);

        PlaceShingle(i, j, p, look);

        float stone = StoneChance(x, z, p, slope, look, out float largest);
        if (roll < stone)
        {
            float u = U(i, j, 804);
            float size = Mathf.Lerp(0.07f, largest, u * u * u * u);
            things.Add(new CoastalThing(CoastalThingKind.Stone, new Vector3(x, h, z), size, 0.4f + 0.4f * U(i, j, 805), TestGround.Hash(i, j, 806) * 180f, U(i, j, 807), (int)(U(i, j, 808) * 999f) % Shapes));
            return;
        }

        float drift = DriftChance(x, z, p, look, out var driftKind);
        if (roll > 1f - drift)
        {
            float u = U(i, j, 809);
            float along = ShoreBearing(x, z);
            if (driftKind == CoastalThingKind.Driftwood)
                things.Add(new CoastalThing(driftKind, new Vector3(x, h, z), Mathf.Lerp(0.8f, 4.5f, u * u), Mathf.Lerp(0.08f, 0.35f, U(i, j, 810)), along + 40f * TestGround.Hash(i, j, 811), U(i, j, 812), (int)(U(i, j, 813) * 999f) % Shapes));
            else
                things.Add(new CoastalThing(driftKind, new Vector3(x, h, z), Mathf.Lerp(0.3f, 1.3f, u), Mathf.Lerp(0.04f, 0.12f, U(i, j, 810)), along + 70f * TestGround.Hash(i, j, 811), U(i, j, 812), (int)(U(i, j, 813) * 999f) % Shapes));
            return;
        }

        float plant = PlantChance(x, z, p, slope, hollow, look, out var kind);
        if (roll < stone + plant)
        {
            PlacePlant(i, j, x, z, p, h, kind);
        }
    }

    void PlaceShingle(int i, int j, CoastalPoint p, CoastalLook look)
    {
        if (look.shingle > 0.3f)
            for (int k = 0; k < Pebbles; k++)
            {
                if (U(i, j, 851 + k) > look.shingle) continue;
                float px = (i + 0.5f + 0.5f * TestGround.Hash(i, j, 861 + k)) * Cell, pz = (j + 0.5f + 0.5f * TestGround.Hash(i, j, 871 + k)) * Cell;
                var q = CoastalGround.At(px, pz);
                if (q.height < q.water - 0.02f) continue;
                float u = U(i, j, 881 + k);
                float big = p.part == CoastalPart.Stream ? 0.1f : Mathf.Lerp(0.05f, 0.16f, Mathf.Clamp01((p.shore - 4f) / 8f));
                things.Add(new CoastalThing(CoastalThingKind.Pebble, new Vector3(px, q.height, pz), Mathf.Lerp(0.025f, big, u * u), 0.4f + 0.3f * u, u * 977f % 180f, U(i, j, 891 + k), k % Shapes));
            }
    }

    void PlacePlant(int i, int j, float x, float z, CoastalPoint p, float h, CoastalThingKind kind)
    {
        float u = U(i, j, 814), v = U(i, j, 815);
        float wide, high;
        switch (kind)
        {
            case CoastalThingKind.Marram: wide = Mathf.Lerp(0.3f, 0.9f, u); high = Mathf.Lerp(0.55f, 1f, v); break;
            case CoastalThingKind.Rush: wide = Mathf.Lerp(0.2f, 0.45f, u); high = Mathf.Lerp(0.5f, 0.95f, v); break;
            case CoastalThingKind.Thrift: wide = Mathf.Lerp(0.08f, 0.3f, u); high = wide * Mathf.Lerp(0.5f, 0.8f, v); break;
            case CoastalThingKind.Gorse: wide = Mathf.Lerp(0.6f, 2.2f, u * u); high = wide * Mathf.Lerp(0.45f, 0.75f, v) * (p.part == CoastalPart.Top ? 0.45f : 1f); break;
            case CoastalThingKind.Thorn: wide = Mathf.Lerp(2.5f, 5f, u); high = Mathf.Lerp(2.8f, 4.8f, v); break;
            default: wide = Mathf.Lerp(0.15f, 0.5f, u * u); high = wide * Mathf.Lerp(0.8f, 1.4f, v); break;
        }
        float lean = Mathf.Atan2(-CoastalGround.WindFrom.x, -CoastalGround.WindFrom.y) * Mathf.Rad2Deg;
        float turn = kind == CoastalThingKind.Thorn || kind == CoastalThingKind.Gorse ? lean + 15f * TestGround.Hash(i, j, 816) : TestGround.Hash(i, j, 816) * 180f;
        things.Add(new CoastalThing(kind, new Vector3(x, h, z), wide, high, turn, U(i, j, 817), (int)(U(i, j, 818) * 999f) % Shapes));
    }

    public static float ShoreBearing(float x, float z)
    {
        float a = CoastalGround.Height(x + 1f, z) - CoastalGround.Height(x - 1f, z);
        float b = CoastalGround.Height(x, z + 1f) - CoastalGround.Height(x, z - 1f);
        return Mathf.Atan2(b, -a) * Mathf.Rad2Deg;
    }

    public static float StoneChance(float x, float z, CoastalPoint p, float slope, CoastalLook look, out float largest)
    {
        largest = 0.5f;
        float field = 0.004f * Mathf.Clamp01(TestGround.Noise(x / 23f, z / 23f, 821) * 2f + 0.3f);
        switch (p.part)
        {
            case CoastalPart.Platform:
            {
                float fromFoot = Mathf.Max(0f, p.edge);
                float heap = Mathf.Exp(-fromFoot / 4f) * look.scree;
                largest = Mathf.Lerp(0.9f, 2.6f, Mathf.Exp(-fromFoot / 6f));
                float strewn = 0.05f * Mathf.Clamp01(TestGround.Noise(x / 9f, z / 9f, 822) * 2f + 0.5f);
                return Mathf.Clamp01(0.55f * heap + strewn + 0.25f * look.scree);
            }
            case CoastalPart.Beach:
            {
                float byRock = p.edge < 18f ? 1f - Mathf.Max(0f, p.edge) / 18f : 0f;
                largest = Mathf.Lerp(0.3f, 1.6f, byRock);
                return Mathf.Clamp01(0.22f * byRock * byRock + 0.002f * look.sand);
            }
            case CoastalPart.Stream:
                largest = 0.35f;
                return 0.12f * (p.shore > 30f ? 1f : 0.3f);
            case CoastalPart.Face:
                largest = 1.2f;
                return Mathf.Clamp01(0.05f + 0.2f * look.scree + 0.06f * look.rock) * (1f - Mathf.Clamp01((slope - 0.9f) / 0.3f));
            case CoastalPart.Top:
            {
                float outcrop = look.rock;
                largest = 1.1f;
                return Mathf.Clamp01(0.12f * outcrop + field * 2f);
            }
            case CoastalPart.Land:
            {
                float gully = Mathf.Clamp01((-CoastalGround.Gullied(x, z) - 0.4f) / 1f) * Mathf.Clamp01((slope - 0.1f) / 0.3f);
                float bank = p.fromStream - p.streamHalf < 1.5f ? 0.08f : 0f;
                largest = 0.8f;
                return Mathf.Clamp01(0.14f * gully + bank + field + 0.1f * look.rock);
            }
            default:
                return 0f;
        }
    }

    public static float DriftChance(float x, float z, CoastalPoint p, CoastalLook look, out CoastalThingKind kind)
    {
        kind = CoastalThingKind.Wrack;
        if (p.part == CoastalPart.Platform) return Mathf.Clamp01(0.18f * look.weed);
        if (p.part != CoastalPart.Beach) return 0f;
        float line = (p.shore - CoastalGround.Foreshore - 0.5f - 1.5f * TestGround.Noise(x / 23f, z / 23f, 834)) / 1.6f;
        float strand = Mathf.Exp(-line * line) * Mathf.Clamp01(0.3f + 1.8f * TestGround.Noise(x / 6f, z / 6f, 831));
        float high = Mathf.Clamp01((p.shore - CoastalGround.Foreshore) / 12f) * (1f - Mathf.Clamp01((p.shore - 32f) / 4f));
        float wood = 0.004f * high * Mathf.Clamp01(TestGround.Noise(x / 30f, z / 30f, 832) * 2f + 0.6f) + 0.002f * strand;
        if (TestGround.Hash(Mathf.FloorToInt(x / 0.7f), Mathf.FloorToInt(z / 0.7f), 833) * 0.5f + 0.5f < wood / Mathf.Max(1e-4f, wood + 0.2f * strand)) kind = CoastalThingKind.Driftwood;
        return Mathf.Clamp01(0.14f * strand + wood);
    }

    public static float PlantChance(float x, float z, CoastalPoint p, float slope, float hollow, CoastalLook look, out CoastalThingKind kind)
    {
        kind = CoastalThingKind.Tussock;
        float h = p.height;
        if (h < p.water + 0.04f) return 0f;
        float clump = Mathf.Clamp01(0.5f + 1.4f * TestGround.Noise(x / 6f, z / 6f, 841) + 0.6f * TestGround.Noise(x / 2f, z / 2f, 842));
        float byStream = p.fromStream - p.streamHalf;
        if (p.part == CoastalPart.Dune || p.part == CoastalPart.Beach)
        {
            float foredune = Ease(Mathf.Clamp01((p.shore - 34f) / 6f)) * (1f - Ease(Mathf.Clamp01((p.shore - 70f) / 14f)));
            float slack = Mathf.Clamp01((hollow - 0.25f) / 0.35f) * (p.shore > 60f ? 1f : 0f);
            if (slack > 0.3f && TestGround.Patch(x, z, 8f, 843) > 0.35f)
            {
                kind = CoastalThingKind.Rush;
                return 0.35f * slack;
            }
            if (look.sand > 0.5f && foredune > 0f)
            {
                kind = CoastalThingKind.Marram;
                return Mathf.Clamp01(0.6f * foredune * clump * (1f - Worn(x, z)));
            }
            if (look.dune > 0.3f) return 0.18f * look.dune * clump;
            if (look.grass > 0.4f) return 0.12f * look.grass * clump;
            return 0f;
        }
        if (look.grass < 0.35f) return 0f;
        if (byStream < 6f && p.streamHalf > 0f && TestGround.Patch(x, z, 7f, 844) > 0.3f)
        {
            kind = CoastalThingKind.Rush;
            return 0.4f * (1f - byStream / 6f) * look.grass;
        }
        if (p.part == CoastalPart.Top || p.part == CoastalPart.Face)
        {
            float rim = p.edge > -14f ? 1f - Mathf.Clamp01(-p.edge / 14f) : 0f;
            if (rim * p.exposure > 0.1f && TestGround.Patch(x, z, 10f, 845) > 0.25f)
            {
                kind = CoastalThingKind.Thrift;
                return 0.45f * rim * look.grass;
            }
        }
        float sheltered = Mathf.Clamp01((h - 7f) / 4f) * Mathf.Clamp01((slope - 0.12f) / 0.15f) * (1f - Mathf.Clamp01((slope - 0.9f) / 0.2f));
        if (p.part != CoastalPart.Top) sheltered = Mathf.Max(sheltered, Mathf.Clamp01((h - 5f) / 3f) * 0.6f * (byStream < 30f ? 1f : 0f));
        float thicket = TestGround.Patch(x, z, 30f, 846);
        if (sheltered > 0f && thicket > 0.55f && p.edge < -18f || sheltered > 0f && thicket > 0.55f && p.part == CoastalPart.Land)
        {
            if (byStream < 25f && byStream > 3f && p.part == CoastalPart.Land && h > 9f && TestGround.Hash(Mathf.FloorToInt(x / 0.7f), Mathf.FloorToInt(z / 0.7f), 847) > 0.985f)
            {
                kind = CoastalThingKind.Thorn;
                return 1f;
            }
            kind = CoastalThingKind.Gorse;
            return 0.08f * sheltered * thicket;
        }
        float tussock = 0.04f + 0.45f * look.lush * look.lush;
        return tussock * clump * look.grass;
    }

    static float Worn(float x, float z) => CoastalCovers.Worn01(x, z);

    static float Ease(float t) => t * t * (3f - 2f * t);
}
