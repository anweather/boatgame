// The columns fallen out of a great fall's walls (#1770, RiverColumns): where RiverColumnsLaid.Fallen says they lie, six-sided, cracked across, worn as those that stand.
using System.Collections.Generic;
using UnityEngine;

public static class RiverColumnsFallen
{
    const int Sides = 6;

    public static void Into(RiverPieces.Piece piece, RiverWallShape.Told t, in RiverColumnLies lies)
    {
        int salt = lies.salt;
        Vector3 from = lies.from, way = lies.to - from, ahead = way.normalized, right = Vector3.Cross(Vector3.up, ahead).normalized, up = Vector3.Cross(ahead, right);
        float U(int what) => RiverNoise.Hash(what + 560, from.x > 0f ? 1 : 2, salt);
        float length = way.magnitude, tone = U(1), turned = U(2);
        var ring = new Vector3[Sides];
        for (int k = 0; k < Sides; k++)
        {
            float turn = (k + turned + 0.35f * (U(10 + k) - 0.5f)) / Sides, round = lies.round * (0.9f + 0.25f * U(20 + k));
            ring[k] = right * (RiverNoise.Wave(turn + 0.25f) * round) + up * (RiverNoise.Wave(turn) * round);
        }
        var rows = new List<(float along, float worn)> { (0f, 0.88f), (0.05f, 1f) };
        for (float at = 0.7f + U(3); at < length - 0.5f; at += 0.7f + 1.1f * U(4 + rows.Count)) rows.AddRange(new[] { (at - RiverColumns.Seam, 1f), (at, 0.93f), (at + RiverColumns.Seam, 0.985f) });
        rows.AddRange(new[] { (length - 0.05f, 1f), (length, 0.86f) });
        for (int k = 0; k < Sides; k++)
        {
            Vector3 a = ring[k], b = ring[(k + 1) % Sides], out_ = (a + b).normalized;
            int first = piece.at.Count;
            foreach (var (along, worn) in rows)
                for (int c = 0; c < 4; c++)
                {
                    float share = c == 0 ? 0f : c == 1 ? 0.1f : c == 2 ? 0.9f : 1f;
                    var corner = Vector3.Lerp(a, b, share) * (c is 0 or 3 ? 0.965f : 1f);
                    t.Corner(from + ahead * along + corner * worn, (c == 0 ? a.normalized + out_ : c == 3 ? b.normalized + out_ : out_).normalized, tone, RiverThings.Column, worn < 0.95f ? 0.6f : 1f);
                }
            for (int r = 0; r + 1 < rows.Count; r++)
                for (int c = 0; c < 3; c++)
                {
                    int o = first + 4 * r + c;
                    RiverColumns.Facing(piece, o, o + 1, o + 5, out_);
                    RiverColumns.Facing(piece, o, o + 5, o + 4, out_);
                }
        }
        End(piece, t, from, -ahead, ring, 0.88f, tone);
        End(piece, t, lies.to, ahead, ring, 0.86f, tone);
    }

    static void End(RiverPieces.Piece piece, RiverWallShape.Told t, Vector3 at, Vector3 faces, Vector3[] ring, float worn, float tone)
    {
        int first = piece.at.Count;
        t.Corner(at + faces * 0.03f, faces, tone, RiverThings.Column);
        foreach (var r in ring) t.Corner(at + r * worn, faces, tone, RiverThings.Column);
        for (int k = 0; k < Sides; k++) RiverColumns.Facing(piece, first, first + 1 + k, first + 1 + (k + 1) % Sides, faces);
    }
}
