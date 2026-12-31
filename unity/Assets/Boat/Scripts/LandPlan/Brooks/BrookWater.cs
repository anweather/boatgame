// A brook's water (#1819): a ribbon along it as fine as it is narrow, each pool level to its stones, and over each lip a small tongue of water let fall to the pool below; told at each corner what RiverWater's sheet is told, so that the one river water (Boat/River Water) draws both. In pieces along the brook.
using System.Collections.Generic;
using UnityEngine;

public static class BrookWater
{
    public const int PieceSteps = 96, Falls = 5;
    public const float Past = 0.16f, PastOnSand = 1.7f, Over = 0.035f, Folds = 0.9f, DeepestOnSand = 1.6f, EndsOver = 2f, LowEnd = RiverWater.LowEnd, Gone = RiverWater.Gone;
    static readonly float[] narrow = { -1f, -0.8f, -0.45f, 0f, 0.45f, 0.8f, 1f };
    static readonly float[] wide = { -1f, -0.86f, -0.74f, -0.63f, -0.52f, -0.42f, -0.31f, -0.21f, -0.1f, 0f, 0.1f, 0.21f, 0.31f, 0.42f, 0.52f, 0.63f, 0.74f, 0.86f, 1f };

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
        var across = narrow;
        for (int k = from; k <= to; k++)
            if (brook.steps[k].sand > 0f) across = wide;
        float froth = 0f;
        for (int k = Mathf.Max(from - 12, 0); k < from; k++) froth = Mathf.Max(froth * 0.86f, brook.steps[k].drop > 0.05f ? 1f : 0f);
        Row(piece, land, brook, across, from, froth);
        for (int k = from; k < to; k++)
        {
            var s = brook.steps[k];
            if (s.drop > 0.05f) Fall(piece, brook, across, k);
            froth = s.drop > 0.05f ? 1f : froth * 0.86f;
            Row(piece, land, brook, across, k + 1, froth);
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

    static float Bends(Brook brook, int k)
    {
        const int Beside = 8, Reach = 3;
        float most = 0f;
        for (int at = Mathf.Max(k - Beside, Reach); at <= Mathf.Min(k + Beside, brook.steps.Length - 1 - Reach); at++)
        {
            Vector2 a = brook.steps[at - Reach].way, b = brook.steps[at + Reach].way;
            float turn = (a.x * b.y - a.y * b.x) / (2 * Reach * Brook.Every);
            if (Mathf.Abs(turn) > Mathf.Abs(most)) most = turn;
        }
        return most;
    }

    static bool Open(in BrookStep s) => s.sand > 0.3f || s.level < LowEnd;

    static float Stays(Brook brook, int k)
    {
        int last = brook.steps.Length - 1;
        float from = Open(brook.steps[0]) ? k * Brook.Every / EndsOver : 1f, to = Open(brook.steps[last]) ? (last - k) * Brook.Every / EndsOver : 1f;
        return Mathf.Clamp01(Mathf.Min(from, to));
    }

    static void Row(RiverWater.Piece piece, BrookLand land, Brook brook, float[] across, int k, float froth)
    {
        var s = brook.steps[k];
        var left = new Vector2(-s.way.y, s.way.x);
        float bends = s.sand > 0f ? Bends(brook, k) : 0f;
        float stays = Stays(brook, k);
        foreach (float a in across)
        {
            float reach = s.half + Mathf.Lerp(Past, PastOnSand, s.sand), aside = a * (a * bends * reach > Folds ? Folds / Mathf.Abs(bends) : reach);
            var p = s.at + left * aside;
            bool bare = BrookLand.OnBareSand(s);
            float bed = bare ? land.At(p).ground : land.Bed(s, aside), deep = s.level - bed, most = s.deep * DeepestOnSand;
            float level = bare && deep > most ? bed + most : s.level;
            deep = level - bed;
            piece.at.Add(new Vector3(p.x, level + (Mathf.Max(-deep, 0f) + Over) * s.sand, p.y));
            piece.run.Add(new Vector4(aside, k * Brook.Every, s.quick, s.still));
            piece.more.Add(new Vector4(Mathf.Lerp(Mathf.Min(deep, Gone), deep, Mathf.Abs(a) == 1f ? 0f : stays), 0.6f * (1f - s.sand), s.sand, s.churn * 0.8f * (1f - Mathf.Abs(a) * 0.5f)));
            piece.way.Add(new Vector4(s.way.x, s.way.y, Mathf.Abs(a) == 1f ? 1f : 1f - stays, froth * (1f - s.sand)));
        }
    }

    static void Fall(RiverWater.Piece piece, Brook brook, float[] across, int k)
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
                piece.more.Add(new Vector4(Mathf.Lerp(Gone, 0.118f, 1f - a * a), 1f, 0f, 0.55f * t));
                piece.way.Add(new Vector4(s.way.x, s.way.y, Mathf.Abs(a) == 1f ? 1f : 0.2f, 1f));
            }
        }
    }
}
