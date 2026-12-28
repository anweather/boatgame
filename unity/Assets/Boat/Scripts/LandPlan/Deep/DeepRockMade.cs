// The reef's rock as pieces to draw (brief 316): the solid's skin in cubes of sixteen metres at two finenesses, the coarse one always under the fine, each corner coloured by how deep and how sheltered it lies, sand where it lies level and worn pale under the streets.
using System.Collections.Generic;
using UnityEngine;

public static class DeepRockMade
{
    public const int Chunk = 32;

    public static List<DeepMesh> Of(DeepField field)
    {
        int Cut(int n) => (n - 1 + Chunk - 1) / Chunk;
        int nx = Cut(field.nx), ny = Cut(field.ny), nz = Cut(field.nz);
        var made = new DeepMesh[nx * ny * nz * 2];
        LowWork.For(0, made.Length, n => made[n] = Piece(field, n / 2 % nx, n / 2 / nx % ny, n / 2 / nx / ny, n % 2 == 0 ? 1 : 2));
        var all = new List<DeepMesh>();
        foreach (var m in made) if (m != null) all.Add(m);
        return all;
    }

    static DeepMesh Piece(DeepField field, int i, int j, int k, int step)
    {
        float wide = Chunk * DeepField.Cell;
        bool alone = DeepRock.Lo.x + (i + 1) * wide <= -70f || DeepRock.Lo.x + i * wide >= 104f || DeepRock.Lo.y + (j + 1) * wide <= -60f;
        if (alone && step == 1) return null;
        int n = Mathf.CeilToInt(Chunk / (float)step);
        var lo = DeepRock.Lo + new Vector3(i * Chunk - step, j * Chunk - step, k * Chunk - step) * DeepField.Cell;
        var skin = DeepSkin.Of(step == 1 ? field.Rock : p => field.Rock(p) + 0.16f, lo, new Vector3Int32(n + 1, n + 1, n + 1), DeepField.Cell * step);
        if (skin.faces.Count == 0) return null;
        var m = new DeepMesh { part = step == 1 ? DeepPart.Rock : DeepPart.RockFar, alone = alone, name = $"{(step == 1 ? "rock" : "rockfar")}-{i}-{j}-{k}" };
        var named = new int[skin.at.Count];
        foreach (int f in skin.faces)
        {
            if (named[f] == 0) named[f] = Corner(field.town, m, skin.at[f], skin.out_[f]);
            m.faces.Add(named[f] - 1);
        }
        return m;
    }

    static int Corner(DeepTown town, DeepMesh m, Vector3 p, Vector3 n)
    {
        DeepRock.Off(p, out float sand);
        m.at.Add(p);
        m.out_.Add(n);
        m.colour.Add(RockLook(town, p, n, sand, out var stuff));
        m.stuff.Add(((byte)stuff, 0));
        return m.at.Count;
    }

    static float Worn(DeepTown town, Vector3 p, float grit)
    {
        float off = 9f;
        if (p.y > -12f)
        {
            town.currents.Nearest(p + Vector3.up * 2.6f, out off);
            off -= 0.8f;
        }
        else if (p.z < DeepRock.Edge(p.x) - 9f)
            foreach (var h in town.homes)
            {
                if (h.away || h.kind == DeepKind.Bell || Mathf.Abs(h.at.y - p.y) > 6f) continue;
                Vector3 a = new(9f, p.y, -37f), b = new(h.at.x, p.y, h.at.z);
                off = Mathf.Min(off, (p - a - (b - a) * DeepSums.Along(p, a, b)).magnitude);
            }
        float worn = DeepSums.Eased(1.7f, 0.7f, off + 0.45f * grit), bank = DeepSums.Eased(1.1f, 1.8f, off) * DeepSums.Eased(3.4f, 2f, off);
        return 0.9f + 0.32f * worn - 0.2f * bank * (0.6f + 0.4f * grit);
    }

    static Color RockLook(DeepTown town, Vector3 p, Vector3 n, float sand, out DeepStuff stuff)
    {
        float a = DeepSums.Mottle(p, 3.4f, 32501), b = DeepSums.Mottle(p, 1.1f, 32502), depth = -p.y;
        if (sand < 0.12f && n.y > 0.45f)
        {
            stuff = DeepStuff.Sand;
            return Color.Lerp(new Color(0.8f, 0.75f, 0.63f), new Color(0.58f, 0.53f, 0.43f), 0.5f + 0.35f * b + 0.45f * a) * Worn(town, p, b);
        }
        stuff = DeepStuff.Rock;
        var c = Color.Lerp(new Color(0.55f, 0.52f, 0.45f), new Color(0.72f, 0.67f, 0.56f), 0.5f + 0.5f * a);
        var pink = Color.Lerp(new Color(0.6f, 0.36f, 0.45f), new Color(0.45f, 0.33f, 0.52f), 0.5f + 0.5f * DeepSums.Mottle(p, 7f, 32503));
        c = Color.Lerp(c, pink, DeepSums.Eased(0.05f, 0.45f, a + 0.6f * b) * 0.75f);
        var ochre = depth < 22f ? new Color(0.52f, 0.48f, 0.24f) : new Color(0.6f, 0.42f, 0.24f);
        c = Color.Lerp(c, ochre, DeepSums.Eased(0.1f, 0.5f, DeepSums.Mottle(p, 2.3f, 32504) + 0.4f * b) * 0.7f);
        if (n.y < -0.3f) c = Color.Lerp(c, new Color(0.62f, 0.34f, 0.22f), 0.45f * DeepSums.Eased(0f, 0.4f, b));
        bool grotto = p.z < DeepRock.Edge(p.x) - 9f && depth > 11f;
        if (grotto) c = Color.Lerp(c, new Color(0.6f, 0.57f, 0.5f), 0.6f);
        if (DeepRock.InBell(p, out _)) c = Color.Lerp(c, new Color(0.62f, 0.56f, 0.48f), 0.85f);
        return c * (0.86f + 0.2f * b);
    }
}
