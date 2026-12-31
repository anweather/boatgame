using System.Collections.Generic;
using UnityEngine;

// What finds a hold on a planted island's broken cliffs (#1770, PlantedIsland.walls): on every step level enough and wide enough, turf, ferns, and small trees, and over the lips between them creepers and roots that hang; most of it in the gullies, where water and earth come together, and in the damp shade, little on the open noses of rock; and where a gully is deepest the wet runs down below it. Worked out from the rock as it stands, by place and seed.
public static class WallGrowth
{
    public const float Square = 1.9f, Lowest = 5f, Beside = 0.45f, Level = 0.5f, Room = 1.5f, GullyWide = 13f, GullyDeep = 3.2f, OpenShare = 0.45f, TreeShare = 0.09f, HangsFrom = 2.2f, HangsShare = 0.75f, RootsShare = 0.19f, TreesApart = 3.1f, WoodTo = 120f;
    const int Salt = 17700;

    public static List<PlantedPiece> On(BrokenCliffs of)
    {
        int wide = Mathf.FloorToInt(2f * of.half / Square);
        var rows = new List<PlantedPiece>[wide];
        LowWork.For(0, wide, j =>
        {
            List<PlantedPiece> row = null;
            for (int i = 0; i < wide; i++)
                if (Grows(of, i, j) is { } piece) (row ??= new List<PlantedPiece>()).Add(piece);
            rows[j] = row;
        });
        var all = new List<PlantedPiece>();
        var trees = new Dictionary<(int, int), Vector2>();
        foreach (var row in rows)
            if (row != null) all.AddRange(row.FindAll(p => p.stem <= 0f || Alone(trees, p.Local)));
        return all;
    }

    static bool Alone(Dictionary<(int, int), Vector2> trees, Vector2 p)
    {
        int i = Mathf.FloorToInt(p.x / TreesApart), j = Mathf.FloorToInt(p.y / TreesApart);
        for (int k = 0; k < 9; k++)
            if (trees.TryGetValue((i + k % 3 - 1, j + k / 3 - 1), out var other) && (other - p).sqrMagnitude < TreesApart * TreesApart) return false;
        trees[(i, j)] = p;
        return true;
    }

    public static float Gully(BrokenCliffs of, float x, float z, Vector2 up)
    {
        var side = new Vector2(-up.y, up.x) * GullyWide;
        return (of.Drawn(x + side.x, z + side.y) + of.Drawn(x - side.x, z - side.y)) * 0.5f - of.Drawn(x, z);
    }

    static PlantedPiece? Grows(BrokenCliffs of, int i, int j)
    {
        float U(int what) => Seeded.Unit(of.seed, i, j, Salt + what);
        float x = (i + U(0)) * Square - of.half, z = (j + U(1)) * Square - of.half;
        if (!of.InHole(x, z) || !of.Wall(x, z) || of.Drawn(x, z) < Lowest) return null;
        var slope = of.DrawnSlope(x, z);
        var down = new Vector2(slope.x, slope.z);
        if (down.sqrMagnitude < 1e-4f) return null;
        down = down.normalized;
        float gully = PlantFields.Step(0f, GullyDeep, Gully(of, x, z, down)), shaded = 0.5f + 0.5f * slope.z, patch = BrokenCliffs.Noise(x / 21f, z / 21f, 51);
        if (U(2) > Mathf.Clamp01((OpenShare + 0.75f * gully) * (0.7f + 0.5f * shaded) * Mathf.Clamp01(0.85f + 1.1f * patch))) return null;
        float up = of.TopAt(x, z);
        if (up < Lowest || of.scars.Heaped(x, z) || of.scars.Cut(new Vector3(x, up + 0.5f, z))) return null;
        int level = 0;
        for (int k = 0; k < 4; k++)
            if (Mathf.Abs(of.TopAt(x + (k == 0 ? Beside : k == 1 ? -Beside : 0f), z + (k == 2 ? Beside : k == 3 ? -Beside : 0f)) - up) < Level) level++;
        float pick = U(3), size = 0.7f + 0.75f * U(4) * U(5), turn = Mathf.Atan2(down.x, down.y) * Mathf.Rad2Deg + 40f * (U(6) - 0.5f);
        PlantedPiece Piece(IslandPlant kind, int shapes, float big, float sunk, float stem = 0f, bool any = false) => new() { kind = kind, shape = (byte)(U(7) * (shapes - 0.01f)), at = new Vector3(x, up - sunk, z), size = big, high = big * (0.9f + 0.25f * U(8)), turn = any ? 360f * U(9) : turn, stem = stem * big, up = Vector3.up };
        if (level < 3)
        {
            if (pick > (of.layers is { Unlike: true } ? RootsShare : HangsShare) * (0.3f + 0.7f * gully) || up - of.TopAt(x + 1.3f * down.x, z + 1.3f * down.y) < HangsFrom) return null;
            var hangs = Piece(pick < 0.2f ? IslandPlant.HangingRoots : IslandPlant.BankMoss, pick < 0.2f ? 1 : 2, 1.2f + 1.1f * U(4), 0.25f);
            hangs.at += new Vector3(down.x, 0f, down.y) * 0.3f;
            hangs.up = new Vector3(0.85f * down.x, 0.5f, 0.85f * down.y).normalized;
            return hangs;
        }
        float wood = TreeShare * (0.5f + 2.2f * gully) * PlantFields.Step(WoodTo, WoodTo * 0.6f, up);
        if (level == 4 && pick < wood) return pick < wood * 0.45f ? Piece(IslandPlant.Hawthorn, 2, 0.6f + 0.5f * U(4), 0.1f, 0.16f) : Piece(IslandPlant.Ash, 3, 0.28f + 0.26f * U(4), 0.12f, 0.4f, true);
        if (pick < 0.36f + 0.2f * gully) return Piece(IslandPlant.WallFern, 2, size, 0.06f);
        if (pick < 0.58f + 0.15f * gully) return Piece(IslandPlant.BankLedge, 2, size * 1.1f, 0.12f);
        return pick < 0.7f ? Piece(IslandPlant.Bracken, 2, 0.6f + 0.4f * U(4), 0.08f, 0f, true) : Piece(IslandPlant.BankMoss, 2, size * 1.35f, 0.05f);
    }
}
