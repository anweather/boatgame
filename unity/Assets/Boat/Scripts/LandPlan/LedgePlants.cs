// The small bushes and ferns that have found a hold on the old steps of an island's broken cliffs (#1661): where the wall was steep before it broke and a step a pace wide has been left, more of them where it is damp and out of the sun, none on a fresh scar or its heap, for nothing has had time to grow there. Laid by the island's seed, so every machine has the same. And those on the Evening Door's flows (#1660): on the grass of each step, thickest where water seeps from the soil above it and on the steps too high for spray and too low for the wind.
using System.Collections.Generic;
using UnityEngine;

public static class LedgePlants
{
    public const int Most = 2000;
    public const float Square = 2.7f, Lowest = 6f, Beside = 0.42f, Level = 0.4f, Share = 0.55f, Sunk = 0.12f;
    const int Salt = 16670;

    public static List<InlandPlants.Piece> On(BrokenCliffs of)
    {
        if (of.Faced) return FaceGrowth.Bushes(of);
        int wide = Mathf.FloorToInt(2f * of.half / Square);
        var rows = new List<InlandPlants.Piece>[wide];
        LowWork.For(0, wide, j =>
        {
            List<InlandPlants.Piece> row = null;
            for (int i = 0; i < wide; i++)
                if ((of.feet ? AtTheFoot(of, i, j) : null) is { } low) (row ??= new List<InlandPlants.Piece>()).Add(low);
                else if (Grows(of, i, j) is { } piece) (row ??= new List<InlandPlants.Piece>()).Add(piece);
            rows[j] = row;
        });
        var all = new List<InlandPlants.Piece>();
        foreach (var row in rows)
            if (row != null) all.AddRange(row);
        return Thinned(all);
    }

    const float LowStep = 12f, HighStep = 260f, RoomFor = 7f, DoorShare = 0.5f;

    public static List<InlandPlants.Piece> On(DoorRock door)
    {
        var all = new List<InlandPlants.Piece>();
        foreach (var (at, room) in door.Ledges())
        {
            int i = Mathf.RoundToInt(at.x * 8f), j = Mathf.RoundToInt(at.z * 8f);
            float U(int what) => Seeded.Unit(Mathf.RoundToInt(at.y * 8f), i, j, Salt + 20 + what);
            float wet = 0.5f + 0.5f * BrokenCliffs.Noise(at.x / 17f + at.y / 29f, at.z / 17f, 53), sheltered = Mathf.Clamp01((at.y - LowStep) / 20f) * Mathf.Clamp01((HighStep - at.y) / 90f);
            if (U(0) > DoorShare * (0.3f + 1.2f * wet) * sheltered * Mathf.Min(1f, room / RoomFor)) continue;
            bool fern = U(1) < 0.3f + 0.5f * wet;
            float size = (fern ? 0.5f : 0.65f) + 0.9f * U(2) * U(3);
            all.Add(new InlandPlants.Piece { kind = fern ? InlandPlants.Kind.Fern : InlandPlants.Kind.Bush, at = at - Vector3.up * Sunk, size = new Vector3(size * 1.3f, size, size * 1.3f), turn = 360f * U(4), dense = 1f, shape = (int)(U(5) * 3.99f) });
        }
        return Thinned(all);
    }

    static List<InlandPlants.Piece> Thinned(List<InlandPlants.Piece> all)
    {
        if (all.Count <= Most) return all;
        var some = new List<InlandPlants.Piece>(Most);
        for (int k = 0; k < Most; k++) some.Add(all[(int)((long)k * all.Count / Most)]);
        return some;
    }

    const float FeetShare = 0.8f, FeetLowest = 1.8f;

    static InlandPlants.Piece? AtTheFoot(BrokenCliffs of, int i, int j)
    {
        float U(int what) => Seeded.Unit(of.seed, i, j, Salt + 40 + what);
        float x = (i + U(0)) * Square - of.half, z = (j + U(1)) * Square - of.half, share = of.HeapShare(x, z);
        if (share <= 0f || share > 0.8f || !of.InHole(x, z) || of.Wall(x, z) || of.scars.Heaped(x, z) || of.Spare(x, z).Holds(of.Drawn(x, z)) > 0f) return null;
        float thick = BrokenCliffs.Noise(x / 14f, z / 14f, 54);
        if (U(2) > FeetShare * (1f - 0.7f * share) * Mathf.Clamp01(0.45f + 1.3f * thick)) return null;
        float up = of.TopAt(x, z);
        if (up < FeetLowest) return null;
        bool fern = U(3) < 0.68f;
        float size = (fern ? 0.6f : 0.75f) + 0.9f * U(4) * U(5);
        return new InlandPlants.Piece { kind = fern ? InlandPlants.Kind.Fern : InlandPlants.Kind.Bush, at = new Vector3(x, up - Sunk, z), size = new Vector3(size * 1.2f, size, size * 1.2f), turn = 360f * U(6), dense = 1f, shape = (int)(U(7) * 3.99f) };
    }

    static InlandPlants.Piece? Grows(BrokenCliffs of, int i, int j)
    {
        float U(int what) => Seeded.Unit(of.seed, i, j, Salt + what);
        float x = (i + U(0)) * Square - of.half, z = (j + U(1)) * Square - of.half;
        if (!of.InHole(x, z) || !of.Wall(x, z) || of.Drawn(x, z) < Lowest) return null;
        var slope = of.DrawnSlope(x, z);
        float shaded = 0.5f + 0.5f * slope.z, patch = BrokenCliffs.Noise(x / 23f, z / 23f, 51);
        if (U(2) > Share * (of.layers?.page.plants ?? 1f) * (0.55f + 0.9f * shaded) * Mathf.Clamp01(0.7f + 1.1f * patch)) return null;
        float up = of.TopAt(x, z);
        if (up < Lowest || of.scars.Heaped(x, z) || of.scars.Cut(new Vector3(x, up + 0.5f, z))) return null;
        for (int k = 0; k < 4; k++)
            if (Mathf.Abs(of.TopAt(x + (k == 0 ? Beside : k == 1 ? -Beside : 0f), z + (k == 2 ? Beside : k == 3 ? -Beside : 0f)) - up) > Level) return null;
        bool fern = U(3) < 0.25f + 0.5f * shaded;
        float size = (fern ? 0.55f : 0.7f) + 0.8f * U(4) * U(5);
        return new InlandPlants.Piece { kind = fern ? InlandPlants.Kind.Fern : InlandPlants.Kind.Bush, at = new Vector3(x, up - Sunk, z), size = new Vector3(size * 1.2f, size, size * 1.2f), turn = 360f * U(6), dense = 1f, shape = (int)(U(7) * 3.99f) };
    }
}
