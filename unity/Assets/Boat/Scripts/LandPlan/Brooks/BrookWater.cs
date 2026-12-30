// A brook's water (#1819): a ribbon along it as fine as it is narrow, each pool level to its stones, and over each lip a small tongue of water let fall to the pool below; told at each corner what RiverWater's sheet is told, so that the one river water (Boat/River Water) draws both. In pieces along the brook.
using System.Collections.Generic;
using UnityEngine;

public static class BrookWater
{
    public const int PieceSteps = 96, Falls = 5;
    public const float Past = 0.16f;
    static readonly float[] across = { -1f, -0.8f, -0.45f, 0f, 0.45f, 0.8f, 1f };

    public static List<RiverWater.Piece> Of(BrookLand land)
    {
        var all = new List<RiverWater.Piece>();
        foreach (var brook in land.brooks)
            for (int from = 0; from < brook.steps.Length - 1; from += PieceSteps) all.Add(Laid(land, brook, from, Mathf.Min(from + PieceSteps, brook.steps.Length - 1)));
        return all;
    }

    static RiverWater.Piece Laid(BrookLand land, Brook brook, int from, int to)
    {
        var piece = new RiverWater.Piece();
        float froth = 0f;
        for (int k = Mathf.Max(from - 12, 0); k < from; k++) froth = Mathf.Max(froth * 0.86f, brook.steps[k].drop > 0.05f ? 1f : 0f);
        Row(piece, land, brook, from, froth);
        for (int k = from; k < to; k++)
        {
            var s = brook.steps[k];
            if (s.drop > 0.05f) Fall(piece, brook, k);
            froth = s.drop > 0.05f ? 1f : froth * 0.86f;
            Row(piece, land, brook, k + 1, froth);
        }
        int rows = piece.at.Count / across.Length;
        for (int r = 0; r + 1 < rows; r++)
            for (int a = 0; a + 1 < across.Length; a++)
            {
                int p = r * across.Length + a, q = p + across.Length;
                piece.tris.AddRange(new[] { p, p + 1, q, q, p + 1, q + 1 });
            }
        return piece;
    }

    static void Row(RiverWater.Piece piece, BrookLand land, Brook brook, int k, float froth)
    {
        var s = brook.steps[k];
        var left = new Vector2(-s.way.y, s.way.x);
        foreach (float a in across)
        {
            float aside = a * (s.half + Past);
            var p = s.at + left * aside;
            piece.at.Add(new Vector3(p.x, s.level, p.y));
            piece.run.Add(new Vector4(aside, k * Brook.Every, s.quick, s.still));
            piece.more.Add(new Vector4(s.level - land.Bed(s, aside), 0.6f * (1f - s.sand), s.sand * 0.4f, s.churn * 0.8f * (1f - Mathf.Abs(a) * 0.5f)));
            piece.way.Add(new Vector4(s.way.x, s.way.y, 0f, froth));
        }
    }

    static void Fall(RiverWater.Piece piece, Brook brook, int k)
    {
        BrookStep s = brook.steps[k], next = brook.steps[Mathf.Min(k + 1, brook.steps.Length - 1)];
        var left = new Vector2(-s.way.y, s.way.x);
        for (int r = 1; r <= Falls; r++)
        {
            float t = r / (float)Falls, half = s.tongueHalf * (1f + 0.15f * t);
            foreach (float a in across)
            {
                float aside = s.tongueAt + a * half, rag = 0.04f * RiverNoise.At(brook.seed + 9, aside * 7f, k);
                var p = s.at + left * aside + s.way * (0.05f + 0.2f * Mathf.Sqrt(t) * Brook.Every * 4f * 0.9f + rag + 0.1f * a * (s.tongueAt > 0f ? 1f : -1f));
                piece.at.Add(new Vector3(p.x, s.level + 0.015f - s.drop * t * t, p.y));
                piece.run.Add(new Vector4(aside, k * Brook.Every + t * (0.25f + s.drop), 1f, 0f));
                piece.more.Add(new Vector4(0.13f * (1f - a * a) - 0.012f, 1f, 0f, 0.55f * t));
                piece.way.Add(new Vector4(s.way.x, s.way.y, 0.2f, 1f));
            }
        }
    }
}
