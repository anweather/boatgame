// The shapes of a river's cut banks (#1756, RiverBanks): the face as a sheet of columns, each layer standing out or washed back by its own hardness, the turf's edge hanging over; roots as thin rounds; fallen turves as lumps with their grass still on. Each corner told how far along it is, how deep under the turf and how high over the water, for Boat/River Things to lay its layers by.
using System.Collections.Generic;
using UnityEngine;

public static class RiverBankShape
{
    public const int Columns = 40;
    static readonly float[] Near = { -0.35f, -0.05f, 0.1f, 0.24f, 0.38f, 0.5f, 0.6f, 0.7f, 0.78f, 0.86f, 0.93f }, Coarse = { -0.35f, 0.05f, 0.4f, 0.75f, 0.93f };

    static float Hardness(float under, float along, int seed)
    {
        float wavy = under + 0.07f * RiverNoise.Along(seed + 1, along / 1.7f);
        float layer = wavy < 0.2f ? 0.07f : wavy < 0.5f ? 0f : wavy < 0.74f ? 0.05f : wavy < 1.05f ? -0.07f : 0.03f;
        return layer + 0.09f * RiverNoise.At(seed + 2, along / 0.8f, under / 0.45f) + 0.05f * RiverNoise.At(seed + 3, along / 0.33f, under / 0.2f) - 0.12f * RiverNoise.Ease(0.35f, 0.75f, RiverNoise.Along(seed + 4, along / 1.3f));
    }

    public static void Into(RiverPieces.Piece piece, List<RiverBankColumn> face, int first, int last, int level, int seed)
    {
        var shares = level == 0 ? Near : Coarse;
        int rows = shares.Length + 4, step = level == 0 ? 1 : 2, from = piece.at.Count, columns = 0;
        for (int k = first; k <= last; k = k == last ? last + 1 : Mathf.Min(k + step, last))
        {
            var c = face[k];
            columns++;
            float hangs = (0.13f + 0.12f * RiverNoise.Along(seed + 5, c.along / 0.7f)) * (1f - 0.6f * c.slump);
            for (int r = 0; r < rows; r++)
            {
                float h, out_;
                if (r < shares.Length)
                {
                    h = r == 0 ? shares[0] : shares[r] * c.high;
                    out_ = Hardness(c.high - h, c.along, seed) + (r == 0 ? 0.12f : 0f);
                }
                else
                {
                    int lip = r - shares.Length;
                    h = c.high + (lip == 0 ? -0.045f : lip == 1 ? 0.035f : lip == 2 ? 0.045f : -0.12f);
                    out_ = lip == 0 ? hangs + 0.02f : lip == 1 ? hangs - 0.05f : lip == 2 ? -0.3f : -0.75f;
                }
                var p = RiverBanks.On(c, Mathf.Min(h, c.high), out_);
                p.y = c.level + h;
                piece.at.Add(p);
                piece.normal.Add(Vector3.zero);
                piece.tint.Add(new Vector4(c.along, c.high - h, c.slump, RiverThings.Earth));
                piece.more.Add(new Vector4(h, RiverNoise.Hash(seed, k, 9), r >= shares.Length ? 1f : 0f, 0f));
            }
        }
        bool turned = Vector3.Dot(Vector3.Cross(Vector3.up, piece.at[from + rows] - piece.at[from]), new Vector3(face[first].into.x, 0f, face[first].into.y)) < 0f;
        for (int c = 0; c < columns - 1; c++)
            for (int r = 0; r < rows - 1; r++)
            {
                int a = from + c * rows + r, b = a + rows;
                Tri(piece, a, turned ? a + 1 : b, turned ? b : a + 1);
                Tri(piece, b, turned ? a + 1 : b + 1, turned ? b + 1 : a + 1);
            }
        for (int k = from; k < piece.at.Count; k++) piece.normal[k] = piece.normal[k].normalized;
    }

    public static void Turf(RiverPieces.Piece piece, in RiverLies s, int cut)
    {
        int from = piece.at.Count;
        RiverStoneShape.Into(piece, s, cut, new Color(0.5f, 0.5f, 0.5f));
        float top = s.at.y + s.size.y * 0.5f;
        for (int k = from; k < piece.at.Count; k++)
        {
            piece.tint[k] = new Vector4(s.salt % 97 + piece.at[k].x + piece.at[k].z, Mathf.Clamp((top - piece.at[k].y) * 0.8f, 0f, 0.5f), 1f, RiverThings.Earth);
            piece.more[k] = new Vector4(piece.at[k].y - s.level, 0.5f, 0f, 1f);
        }
    }

    static void Tri(RiverPieces.Piece piece, int a, int b, int c)
    {
        var n = Vector3.Cross(piece.at[b] - piece.at[a], piece.at[c] - piece.at[a]);
        foreach (int k in new[] { a, b, c })
        {
            piece.normal[k] += n;
            piece.tris.Add(k);
        }
    }

    public static void Into(RiverPieces.Piece piece, in RiverRoot root)
    {
        const int Rings = 4, Around = 3;
        int from = piece.at.Count;
        var way = (root.to - root.from).normalized;
        var side = Vector3.Cross(way, Mathf.Abs(way.y) > 0.9f ? Vector3.right : Vector3.up).normalized;
        var up = Vector3.Cross(side, way);
        float length = (root.to - root.from).magnitude, tone = RiverNoise.Hash(root.salt, 1, 49);
        for (int r = 0; r <= Rings; r++)
        {
            float u = r / (float)Rings, thick = root.thick * (1f - 0.75f * u);
            var middle = Vector3.Lerp(root.from, root.to, u) + (side * RiverNoise.Along(root.salt, u * 3f) + up * (RiverNoise.Along(root.salt + 1, u * 3f) + 0.8f * u * (1f - u))) * (0.13f * length * Mathf.Min(u * 3f, 1f));
            for (int k = 0; k < Around; k++)
            {
                float o = k / (float)Around * 6.2831853f;
                var n = side * Mathf.Cos(o) + up * Mathf.Sin(o);
                piece.at.Add(middle + n * thick);
                piece.normal.Add(n);
                piece.tint.Add(new Vector4(k * 0.02f, u * length, tone * 0.5f, RiverThings.Wood));
                piece.more.Add(new Vector4(middle.y - root.level, tone, 0f, root.thick));
            }
        }
        for (int r = 0; r < Rings; r++)
            for (int k = 0; k < Around; k++)
            {
                int a = from + r * Around + k, b = from + r * Around + (k + 1) % Around;
                piece.tris.AddRange(new[] { a, a + Around, b, b, a + Around, b + Around });
            }
    }
}
