// The rock of a great fall (634) as it is drawn and stood on: GreatFallRock's skin in triangles at three finenesses, lit less where it sees less of the sky, wet and mossy where the spray reaches and bare where the way goes, for River Things' wall.
using UnityEngine;

public static class GreatFallShape
{
    static readonly float[] every = { 0.3f, 0.48f, 1.1f };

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
                foreach (var (x, y, z) in new[] { (k, k + 1, over), (over, k + 1, over + 1) })
                {
                    var turned = Vector3.Cross(at[y] - at[x], at[z] - at[x]);
                    (normal[x], normal[y], normal[z]) = (normal[x] + turned, normal[y] + turned, normal[z] + turned);
                    piece.tris.AddRange(new[] { from + x, from + y, from + z });
                }
            }
        for (int k = 0; k < at.Length; k++) Corner(piece, fall, skin[k / across][k % across], at[k], normal[k].normalized);
    }

    static void Corner(RiverPieces.Piece piece, GreatFall fall, in GreatFallRock.Place place, Vector3 at, Vector3 normal)
    {
        var local = fall.In(new Vector2(at.x, at.z));
        float up = at.y - fall.fall.foot, aside = Mathf.Max(Mathf.Abs(local.x) - fall.fall.half, 0f), off = new Vector2(aside, Mathf.Max(local.y - 3f, 0f)).magnitude;
        float spray = RiverNoise.Ease(9f, 1.5f, off + 0.25f * Mathf.Max(up - 4f, 0f)), strikes = RiverNoise.Ease(2.5f, 0f, aside) * RiverNoise.Ease(-1f, 0.6f, local.y) * RiverNoise.Ease(3f, 1.2f, up);
        float soaks = Mathf.Clamp01(Mathf.Max(strikes, 0.75f * RiverNoise.Ease(5f, 0.5f, off) * (0.5f + 0.5f * place.soft)));
        float moss = spray * (1f - strikes) * (1f - place.tread) * RiverNoise.Ease(0.02f, 0.3f, place.sky);
        piece.at.Add(at);
        piece.normal.Add(normal);
        piece.tint.Add(new Vector4(place.tone, place.tread, place.crack, RiverThings.Great));
        piece.more.Add(new Vector4(Mathf.Lerp(0.05f, 1f, place.sky), place.soft, moss, soaks));
    }
}
