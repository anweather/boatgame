// What grows on a wall of great plain faces (670, RockMasses.Faced; the cliff city's own): small thorn trees along its top edge, in clumps with gaps between, and bushes on the floors of its hollows, on its ledges and at the edge itself. Nothing within reach of a way, a house or a tree the rock already keeps. Worked out from the rock as it stands, by place and seed.
using System.Collections.Generic;
using UnityEngine;

public static class FaceGrowth
{
    public const float TreeSquare = 3.1f, BushSquare = 2.6f, EdgeWithin = 6f, EdgeDrop = 8f, EdgeRise = 4.5f, FaceWithin = 14f, TreesLevel = 1f, TreesFrom = 24f, BushesFrom = 6f, Level = 0.9f, Beside = 0.7f, BushRoom = 1.3f, KeptRoom = 0.9f, LooksDown = 0.75f, Reaches = 46f;
    const float TreesWide = 34f, BushesWide = 17f;
    const int Salt = 16700, Ways = 8;

    public static List<PlantedPiece> Trees(BrokenCliffs of) => Every<PlantedPiece>(of, TreeSquare, Tree);

    public static List<InlandPlants.Piece> Bushes(BrokenCliffs of) => Every<InlandPlants.Piece>(of, BushSquare, Bush);

    delegate void Grows<T>(BrokenCliffs of, BrokenCliffs.Seen seen, int i, int j, List<T> into);

    static List<T> Every<T>(BrokenCliffs of, float square, Grows<T> grows)
    {
        int wide = Mathf.FloorToInt(2f * of.half / square);
        var rows = new List<T>[wide];
        LowWork.For(0, wide, j =>
        {
            var seen = new BrokenCliffs.Seen();
            rows[j] = new List<T>();
            for (int i = 0; i < wide; i++) grows(of, seen, i, j, rows[j]);
        });
        var all = new List<T>();
        foreach (var row in rows) all.AddRange(row);
        return all;
    }

    static float U(BrokenCliffs of, int i, int j, int what) => Seeded.Unit(of.seed, i, j, Salt + what);

    static void Tree(BrokenCliffs of, BrokenCliffs.Seen seen, int i, int j, List<PlantedPiece> into)
    {
        float x = (i + U(of, i, j, 0)) * TreeSquare - of.half, z = (j + U(of, i, j, 1)) * TreeSquare - of.half;
        if (of.Drawn(x, z) < TreesFrom || !NearAFace(of, x, z)) return;
        float clump = BrokenCliffs.Noise(x / TreesWide, z / TreesWide, 61) + 0.4f * BrokenCliffs.Noise(x / 9f, z / 9f, 62);
        if (U(of, i, j, 2) > Mathf.Clamp01(0.4f + 1.2f * clump) || Kept(of, x, z)) return;
        float up = Stands(of, seen, x, z);
        if (up < TreesFrom || !Even(of, seen, x, z, up) || !AtTheEdge(of, seen, x, z, up, out var toward)) return;
        float size = 0.62f + 0.6f * U(of, i, j, 3) * U(of, i, j, 4) + 0.22f * Mathf.Clamp01(clump);
        into.Add(new PlantedPiece
        {
            kind = IslandPlant.Hawthorn, shape = (byte)(U(of, i, j, 5) * 1.99f), at = new Vector3(x, up - 0.1f, z), size = size, high = size * (0.8f + 0.3f * U(of, i, j, 6)),
            turn = Mathf.Atan2(toward.x, toward.y) * Mathf.Rad2Deg + 70f * (U(of, i, j, 7) - 0.5f), stem = 0.16f * size, up = Vector3.up,
        });
    }

    static bool Kept(BrokenCliffs of, float x, float z) => of.Spare(x, z).Within(KeptRoom);

    static bool Even(BrokenCliffs of, BrokenCliffs.Seen seen, float x, float z, float up)
    {
        for (int k = 0; k < 4; k++)
            if (Mathf.Abs(Stands(of, seen, x + (k == 0 ? Beside : k == 1 ? -Beside : 0f), z + (k == 2 ? Beside : k == 3 ? -Beside : 0f)) - up) > TreesLevel) return false;
        return true;
    }

    static float Stands(BrokenCliffs of, BrokenCliffs.Seen seen, float x, float z) => of.InHole(x, z) ? of.Top(x, z, seen) : of.Drawn(x, z);

    static bool NearAFace(BrokenCliffs of, float x, float z)
    {
        float up = of.Drawn(x, z);
        for (int k = 0; k < 4; k++)
            if (of.Drawn(x + (k == 0 ? FaceWithin : k == 1 ? -FaceWithin : 0f), z + (k == 2 ? FaceWithin : k == 3 ? -FaceWithin : 0f)) < up - EdgeDrop) return true;
        return false;
    }

    static bool AtTheEdge(BrokenCliffs of, BrokenCliffs.Seen seen, float x, float z, float up, out Vector2 toward)
    {
        toward = default;
        float lowest = up - EdgeDrop;
        for (int k = 0; k < Ways; k++)
        {
            float turned = k * 2f * Mathf.PI / Ways;
            var way = new Vector2(Mathf.Cos(turned), Mathf.Sin(turned));
            float there = Stands(of, seen, x + EdgeWithin * way.x, z + EdgeWithin * way.y);
            if (there > up + EdgeRise) return false;
            if (there < lowest) (lowest, toward) = (there, way);
        }
        return toward != default;
    }

    static void Bush(BrokenCliffs of, BrokenCliffs.Seen seen, int i, int j, List<InlandPlants.Piece> into)
    {
        float x = (i + U(of, i, j, 10)) * BushSquare - of.half, z = (j + U(of, i, j, 11)) * BushSquare - of.half;
        if (!of.InHole(x, z) || !of.Wall(x, z) || of.Drawn(x, z) < BushesFrom) return;
        if (U(of, i, j, 12) > 0.34f * Mathf.Clamp01(0.12f + 1.1f * BrokenCliffs.Noise(x / BushesWide, z / BushesWide, 63)) || Kept(of, x, z)) return;
        float from = of.Top(x, z, seen), room = BushRoom;
        for (float y = from + 0.1f, lowest = Mathf.Max(BushesFrom, from - Reaches); y > lowest; y -= LooksDown)
        {
            bool rock = of.At(new Vector3(x, y, z), seen, out _) != RockSide.Air;
            if (rock && room >= BushRoom && of.Top(x, z, seen, y + LooksDown) is var up && Even(of, seen, x, z, up, y + LooksDown)) into.Add(Bush(of, i, j, new Vector3(x, up - LedgePlants.Sunk, z), Mathf.Min(room, 3f)));
            room = rock ? 0f : room + LooksDown;
        }
    }

    static bool Even(BrokenCliffs of, BrokenCliffs.Seen seen, float x, float z, float up, float from)
    {
        for (int k = 0; k < 4; k++)
            if (Mathf.Abs(of.Top(x + (k == 0 ? LedgePlants.Beside : k == 1 ? -LedgePlants.Beside : 0f), z + (k == 2 ? LedgePlants.Beside : k == 3 ? -LedgePlants.Beside : 0f), seen, from) - up) > Level) return false;
        return true;
    }

    static InlandPlants.Piece Bush(BrokenCliffs of, int i, int j, Vector3 at, float room)
    {
        float size = Mathf.Min(0.75f * room, 0.8f + 1.3f * U(of, i, j, 13) * U(of, i, j, 14));
        return new InlandPlants.Piece { kind = U(of, i, j, 15) < 0.08f ? InlandPlants.Kind.Fern : InlandPlants.Kind.Bush, at = at, size = new Vector3(size * 1.35f, size, size * 1.35f), turn = 360f * U(of, i, j, 16), dense = 1f, shape = (int)(U(of, i, j, 17) * 3.99f) };
    }
}
