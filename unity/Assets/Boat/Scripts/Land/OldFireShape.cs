// Somebody's old fire behind a great fall as it is drawn (646): its ring, ash, sticks, peats and page laid in the same piece as the rock round them, in River Things' own stone, wood and plain looks, so it costs no draw of its own.
using UnityEngine;

public static class OldFireShape
{
    static readonly Color Ash = new(0.075f, 0.07f, 0.066f), Coal = new(0.018f, 0.016f, 0.015f), Page = new(0.3f, 0.235f, 0.15f), Heather = new(0.1f, 0.062f, 0.036f);
    const float Plain = 3f, Barked = 0.1f;

    public static void Into(RiverPieces.Piece piece, OldFire fire, Color rock, int level)
    {
        if (level > 0) return;
        int began = piece.at.Count;
        foreach (var s in fire.stones) RiverStoneShape.Into(piece, s, 2, rock);
        for (int k = began; k < piece.at.Count; k++)
        {
            var off = new Vector2(piece.at[k].x - fire.at.x, piece.at[k].z - fire.at.z);
            float sooty = RiverNoise.Ease(OldFire.Round + 0.05f, OldFire.Round - 0.09f, off.magnitude), keeps = 0.42f * (1f - 0.7f * sooty);
            piece.tint[k] = new Vector4(piece.tint[k].x * keeps, piece.tint[k].y * keeps, piece.tint[k].z * keeps, piece.tint[k].w);
        }
        int from = piece.at.Count;
        piece.burnsFrom = from;
        foreach (var t in fire.laid) RiverStoneShape.Into(piece, t, 0);
        piece.burnsTo = piece.at.Count;
        foreach (var t in fire.leant) RiverStoneShape.Into(piece, t, 0);
        for (int k = from; k < piece.at.Count; k++) (piece.tint[k], piece.more[k]) = (new Vector4(piece.tint[k].x, piece.tint[k].y, 0f, piece.tint[k].w), new Vector4(piece.more[k].x, piece.more[k].y, 0f, Barked));
        from = piece.at.Count;
        foreach (var t in fire.charred) RiverStoneShape.Into(piece, t, 0);
        for (int k = from; k < piece.at.Count; k++) (piece.tint[k], piece.more[k]) = (new Vector4(Coal.r, Coal.g, Coal.b, Plain), Vector4.zero);
        Ashes(piece, fire, 0.43f, 0.045f, Ash);
        Ashes(piece, fire, 0.17f, 0.12f, Heather);
        foreach (var p in fire.peats) Peat(piece, p);
        Sheet(piece, fire);
    }

    static int Corner(RiverPieces.Piece piece, Vector3 at, Vector3 normal, Color c)
    {
        piece.at.Add(at);
        piece.normal.Add(normal);
        piece.tint.Add(new Vector4(c.r, c.g, c.b, Plain));
        piece.more.Add(Vector4.zero);
        return piece.at.Count - 1;
    }

    static void Ashes(RiverPieces.Piece piece, OldFire fire, float wide, float high, Color colour)
    {
        const int round = 14;
        int middle = Corner(piece, fire.at + Vector3.up * high, Vector3.up, colour);
        for (int k = 0; k < round; k++)
        {
            float turn = k / (float)round * 6.2831853f, far = wide * (1f + 0.3f * RiverNoise.At(646, k * 0.9f, 3f));
            Corner(piece, fire.On(Mathf.Cos(turn) * far, Mathf.Sin(turn) * far) + Vector3.up * 0.004f, Vector3.up, Color.Lerp(colour, Coal, 0.6f));
        }
        for (int k = 0; k < round; k++) Facing(piece, middle, middle + 1 + k, middle + 1 + (k + 1) % round, Vector3.up);
    }

    static void Facing(RiverPieces.Piece piece, int a, int b, int c, Vector3 way) =>
        piece.tris.AddRange(Vector3.Dot(Vector3.Cross(piece.at[b] - piece.at[a], piece.at[c] - piece.at[a]), way) > 0f ? new[] { a, b, c } : new[] { a, c, b });

    static void Peat(RiverPieces.Piece piece, OldFire.Peat p)
    {
        Vector3 x = new(Mathf.Cos(p.turn), 0f, Mathf.Sin(p.turn)), z = new(-x.z, 0f, x.x);
        var c = Color.Lerp(new Color(0.02f, 0.015f, 0.011f), new Color(0.046f, 0.034f, 0.023f), p.tone);
        foreach (var (normal, one, two, far, wide, tall) in new[] { (x, z, Vector3.up, p.size.x, p.size.z, p.size.y), (-x, z, Vector3.up, p.size.x, p.size.z, p.size.y), (z, x, Vector3.up, p.size.z, p.size.x, p.size.y), (-z, x, Vector3.up, p.size.z, p.size.x, p.size.y), (Vector3.up, x, z, p.size.y, p.size.x, p.size.z) })
        {
            int from = piece.at.Count;
            for (int k = 0; k < 4; k++)
            {
                float a = (k & 1) - 0.5f, b = (k >> 1) - 0.5f, sinks = normal.y > 0.5f ? 0f : b > 0f ? 0.92f : 1f;
                Corner(piece, p.at + normal * (far * 0.5f * (sinks > 0f ? sinks : 1f)) + one * (a * wide * (normal.y > 0.5f || b > 0f ? 0.92f : 1f)) + two * (b * tall * (normal.y > 0.5f ? 0.92f : 1f)), normal, c * (normal.y > 0.5f ? 1.15f : 1f));
            }
            Facing(piece, from, from + 1, from + 2, normal);
            Facing(piece, from + 1, from + 3, from + 2, normal);
        }
    }

    static void Sheet(RiverPieces.Piece piece, OldFire fire)
    {
        Vector3 x = new(fire.along.x * 0.96f + fire.outward.x * 0.28f, 0f, fire.along.y * 0.96f + fire.outward.y * 0.28f), z = new(-x.z, 0f, x.x);
        int from = piece.at.Count;
        for (int k = 0; k < 12; k++)
        {
            float a = (k % 4 - 1.5f) / 1.5f, b = k / 4 - 1f, lifts = 0.022f * a * a * (0.4f + 0.6f * RiverNoise.Hash(646, k, 1));
            Corner(piece, fire.page + x * (a * 0.12f) + z * (b * 0.085f) + Vector3.up * lifts, (Vector3.up - x * (0.3f * a)).normalized, Page * (0.86f + 0.2f * RiverNoise.Hash(646, k, 2)));
        }
        for (int k = 0; k < 6; k++)
        {
            int p = from + k / 3 * 4 + k % 3;
            Facing(piece, p, p + 1, p + 4, Vector3.up);
            Facing(piece, p + 1, p + 5, p + 4, Vector3.up);
        }
    }
}
