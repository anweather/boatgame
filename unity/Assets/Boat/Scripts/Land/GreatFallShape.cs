// The rock of a great fall (634) as it is drawn and stood on: GreatFallRock's skin in triangles at three finenesses, lit less where it sees less of the sky, wet and mossy where the spray reaches and bare where the way goes, for River Things' wall.
using UnityEngine;

public static class GreatFallShape
{
    static readonly float[] every = { 0.27f, 0.48f, 1.1f };

    public static void Into(RiverPieces.Piece piece, GreatFall fall, RiverLand land, int level)
    {
        var skin = new GreatFallRock(fall, p => land.At(p).ground).Skin(every[level]);
        int across = skin[0].Length, from = piece.at.Count;
        var at = new Vector3[skin.Length * across];
        var normal = new Vector3[at.Length];
        for (int k = 0; k < at.Length; k++) at[k] = skin[k / across][k % across].at;
        for (int c = 0; c + 1 < skin.Length; c++)
            for (int n = 0; n + 1 < across; n++)
            {
                int k = c * across + n, over = k + across;
                foreach (var (x, y, z) in (at[over] - at[k + 1]).sqrMagnitude <= (at[k] - at[over + 1]).sqrMagnitude ? new[] { (k, over, k + 1), (over, over + 1, k + 1) } : new[] { (k, over, over + 1), (k, over + 1, k + 1) })
                {
                    var turned = Vector3.Cross(at[y] - at[x], at[z] - at[x]);
                    (normal[x], normal[y], normal[z]) = (normal[x] + turned, normal[y] + turned, normal[z] + turned);
                    piece.tris.AddRange(new[] { from + x, from + y, from + z });
                }
            }
        for (int k = 0; k < at.Length; k++) Corner(piece, fall, skin[k / across][k % across], at[k], normal[k].normalized);
    }

    static (Vector3[] at, int[] tris)[] balls;

    static (Vector3[] at, int[] tris) Ball(int cut)
    {
        balls ??= RiverStoneShape.BallsTo(4);
        return balls[Mathf.Clamp(cut, 0, 4)];
    }

    static Vector3 Hewn(Vector3 v, int salt, Vector3 half)
    {
        float skew = 0.5f * (RiverNoise.Hash(salt, 1, 64) - 0.5f), lean = 0.5f * (RiverNoise.Hash(salt, 2, 64) - 0.5f);
        var q = new Vector3(v.x + skew * v.z, v.y, v.z + lean * v.x);
        float most = Mathf.Max(Mathf.Abs(q.x), Mathf.Max(Mathf.Abs(q.y), Mathf.Abs(q.z))), corner = (Mathf.Abs(q.x) + Mathf.Abs(q.y) + Mathf.Abs(q.z)) * 0.5f, chipped = 0.8f + 0.25f * RiverNoise.Hash(salt, (v.x > 0f ? 1 : 0) + (v.y > 0f ? 2 : 0) + (v.z > 0f ? 4 : 0), 65);
        var p = Vector3.Scale(v / Mathf.Max(most, corner / chipped), half);
        float bed = (p.y + 0.12f * p.x) / 0.62f + RiverNoise.Hash(salt, 3, 64), groove = RiverNoise.Ease(0.16f, 0.02f, Mathf.Abs(bed - Mathf.Floor(bed) - 0.5f)), stands = 0.16f * (RiverNoise.Hash(salt, Mathf.FloorToInt(bed + 0.5f), 66) - 0.5f);
        float swells = 0.13f * RiverNoise.At(salt + 6, p.x * 0.9f + p.y * 0.6f, p.z * 0.9f - p.y * 0.4f) + 0.05f * RiverNoise.At(salt + 7, p.x * 2.7f + p.y, p.z * 2.7f - p.y);
        return p * (1f + swells) + new Vector3(v.x, 0f, v.z) * (stands - 0.07f * groove);
    }

    public static void Block(RiverPieces.Piece piece, GreatFall fall, in RiverLies s, int cut)
    {
        var (ball, tris) = Ball(cut);
        int from = piece.at.Count;
        float turn = s.turn * 6.2831853f, co = Mathf.Cos(turn), si = Mathf.Sin(turn), tips = 0.34f * (RiverNoise.Hash(s.salt, 5, 64) - 0.3f), tone = RiverNoise.Hash(s.salt, 3, 5);
        var half = new Vector3(s.size.x * 0.5f, s.size.y * 0.52f, s.size.z * 0.46f);
        var at = new Vector3[ball.Length];
        for (int k = 0; k < at.Length; k++)
        {
            var v = Hewn(ball[k], s.salt, half);
            v.y += v.x * tips;
            at[k] = new Vector3(v.x * co - v.z * si, v.y, v.x * si + v.z * co) + s.at;
        }
        var normal = new Vector3[at.Length];
        for (int k = 0; k < tris.Length; k += 3)
        {
            var n = Vector3.Cross(at[tris[k + 1]] - at[tris[k]], at[tris[k + 2]] - at[tris[k]]);
            for (int c = 0; c < 3; c++) normal[tris[k + c]] += n;
        }
        for (int k = 0; k < at.Length; k++)
        {
            var n = normal[k].normalized;
            var local = fall.In(new Vector2(at[k].x, at[k].z));
            float off = new Vector2(Mathf.Max(Mathf.Abs(local.x) - fall.fall.half, 0f), Mathf.Max(local.y - 3f, 0f)).magnitude, up = at[k].y - s.level;
            piece.at.Add(at[k]);
            piece.normal.Add(n);
            piece.tint.Add(new Vector4(tone, 0f, 0f, RiverThings.Great));
            piece.more.Add(new Vector4(Mathf.Lerp(0.35f, 1f, 0.5f + 0.5f * n.y) * Mathf.Lerp(0.55f, 1f, Mathf.Clamp01(up / 0.8f)), 0f, Mathf.Clamp01(0.42f + 0.5f * n.y + RiverNoise.Ease(9f, 2f, off) * 0.35f) * RiverNoise.Ease(0.1f, 0.5f, up), Mathf.Max(RiverNoise.Ease(0.3f, 0.05f, up), 0.7f * RiverNoise.Ease(5f, 1f, off))));
        }
        foreach (int k in tris) piece.tris.Add(from + k);
    }

    static void Corner(RiverPieces.Piece piece, GreatFall fall, in GreatFallRock.Place place, Vector3 at, Vector3 normal)
    {
        var local = fall.In(new Vector2(at.x, at.z));
        float up = at.y - fall.fall.foot, aside = Mathf.Max(Mathf.Abs(local.x) - fall.fall.half, 0f), off = new Vector2(aside, Mathf.Max(local.y - 3f, 0f)).magnitude;
        float spray = RiverNoise.Ease(9f, 1.5f, off + 0.25f * Mathf.Max(up - 4f, 0f)), strikes = RiverNoise.Ease(2.5f, 0f, aside) * RiverNoise.Ease(-1f, 0.6f, local.y) * RiverNoise.Ease(8f, 4f, local.y) * RiverNoise.Ease(3f, 1.2f, up);
        float soaks = Mathf.Clamp01(Mathf.Max(strikes, 0.75f * RiverNoise.Ease(5f, 0.5f, off) * (0.5f + 0.5f * place.soft)));
        float moss = spray * (1f - strikes) * (1f - place.tread) * RiverNoise.Ease(0.02f, 0.3f, place.sky);
        moss = Mathf.Max(moss, 1.6f * place.turf);
        soaks *= 1f - place.turf;
        piece.at.Add(at);
        piece.normal.Add(normal);
        piece.tint.Add(new Vector4(place.tone, place.tread, place.crack, RiverThings.Great));
        piece.more.Add(new Vector4(Mathf.Lerp(0.05f, 1f, place.sky), place.soft, moss, soaks));
    }
}
