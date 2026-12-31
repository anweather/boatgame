// A brook's bed and its wet banks (#1819), drawn as a strip of its own and not by the ground's half metres: from the bank's grass down to the pebbles and up again, lying a little over the cut ground (BrookLand) and going in under the turf at both edges; and its planks. Each corner told how high over the water it lies, how far along the brook and across it, and how sandy: the river things' own shader draws it (its fourth kind).
using System.Collections.Generic;
using UnityEngine;

public static class BrookBed
{
    public const float Kind = 4f;
    const int Across = 13;
    const float Brightest = 0.09f, SlopesOut = 2.2f, OutMost = 1.1f, Skirt = 1.2f;
    static readonly Color Moss = new(0.045f, 0.066f, 0.014f);

    public static void Into(RiverPieces.Piece piece, BrookLand land, Brook brook, int from, int to, int every, Color turf)
    {
        int began = piece.at.Count, before = -1;
        var tint = Color.Lerp(turf.linear * Mathf.Min(1f, Brightest / Mathf.Max(turf.linear.g, 0.01f)), Moss, 0.5f);
        for (int k = from; ; k = Mathf.Min(k + every, to))
        {
            int row = BrookLand.OnBareSand(brook.steps[k]) ? -1 : Row(piece, land, brook, k, tint);
            if (row >= 0 && before >= 0) Joined(piece, before, row);
            before = row;
            if (k == to) break;
        }
        for (int k = began; k < piece.at.Count; k++) piece.normal[k] = piece.normal[k].normalized;
    }

    static int Row(RiverPieces.Piece piece, BrookLand land, Brook brook, int k, Color tint)
    {
        int began = piece.at.Count;
        var s = brook.steps[k];
        var left = new Vector2(-s.way.y, s.way.x);
        float sinks = RiverNoise.Ease(0.15f, BrookLand.BareSand, s.sand);
        for (int a = 0; a < Across; a++)
        {
            float aside = Offset(a, s.half, land.Edge(s, a - Across / 2));
            var p = s.at + left * aside;
            bool outermost = a == 0 || a == Across - 1;
            if (outermost && land.OnRock(p)) p = s.at + left * (aside += Mathf.Sign(aside) * Mathf.Clamp(SlopesOut * (s.level - land.At(p).ground), 0f, OutMost));
            float ground = land.At(p).ground, h = outermost ? Mathf.Max(ground - 0.12f, land.OnRock(p) ? s.level - s.drop - Skirt : ground - 0.12f) : land.Bed(s, aside);
            if (k == 0 || k == brook.steps.Length - 1 && brook.goesUnder) h = Mathf.Max(h, land.before(p) - 0.03f);
            h = Mathf.Lerp(h, Mathf.Min(h, ground - 0.06f), sinks);
            piece.at.Add(new Vector3(p.x, h, p.y));
            piece.normal.Add(Vector3.zero);
            piece.tint.Add(new Vector4(tint.r, tint.g, tint.b, Kind));
            piece.more.Add(new Vector4(h - s.level, k * Brook.Every, aside, s.sand));
        }
        return began;
    }

    static void Joined(RiverPieces.Piece piece, int from, int to)
    {
        for (int a = 0; a + 1 < Across; a++)
        {
            int p = from + a, q = to + a;
            foreach (var (x, y, z) in new[] { (p, p + 1, q), (q, p + 1, q + 1) })
            {
                var n = Vector3.Cross(piece.at[y] - piece.at[x], piece.at[z] - piece.at[x]);
                (piece.normal[x], piece.normal[y], piece.normal[z]) = (piece.normal[x] + n, piece.normal[y] + n, piece.normal[z] + n);
                piece.tris.AddRange(new[] { x, y, z });
            }
        }
    }

    static float Offset(int a, float half, float edge)
    {
        int middle = Across / 2, off = Mathf.Abs(a - middle);
        float far = off switch { 0 => 0f, 1 => half * 0.4f, 2 => half * 0.75f, 3 => half, 4 => half + 0.45f * edge, 5 => half + edge, _ => half + edge + 0.16f };
        return a < middle ? -far : far;
    }

    public static void Into(RiverPieces.Piece piece, BrookThings.Plank p)
    {
        const float Thick = 0.055f;
        Vector3 along = new(p.along.x, 0f, p.along.y), side = new(-p.along.y, 0f, p.along.x), up = Vector3.up;
        float tone = RiverNoise.Hash(p.salt, 1, 2);
        void Face(Vector3 n, Vector3 u, Vector3 v, float length, float wide, float end)
        {
            int from = piece.at.Count;
            for (int c = 0; c < 4; c++)
            {
                float x = (c % 2 - 0.5f) * length, y = (c / 2 - 0.5f) * wide;
                var at = p.at + n + u * x + v * y;
                piece.at.Add(at);
                piece.normal.Add(n.normalized);
                piece.tint.Add(new Vector4(y + 0.3f, x + p.length, tone, RiverThings.Wood));
                piece.more.Add(new Vector4(at.y - p.level, tone, end, 0.08f));
            }
            bool turned = Vector3.Dot(Vector3.Cross(u, v), n) > 0f;
            piece.tris.AddRange(turned ? new[] { from, from + 1, from + 2, from + 2, from + 1, from + 3 } : new[] { from, from + 2, from + 1, from + 2, from + 3, from + 1 });
        }
        Face(up * (Thick * 0.5f), along, side, p.length, p.wide, 0f);
        Face(-up * (Thick * 0.5f), along, side, p.length, p.wide, 0f);
        Face(side * (p.wide * 0.5f), along, up, p.length, Thick, 0f);
        Face(-side * (p.wide * 0.5f), along, up, p.length, Thick, 0f);
        Face(along * (p.length * 0.5f), side, up, p.wide, Thick, 1f);
        Face(-along * (p.length * 0.5f), side, up, p.wide, Thick, 1f);
    }
}
