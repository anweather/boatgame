// The rock of a great fall (634) as it is drawn and stood on: GreatFallRock's skin in triangles at three finenesses, lit less where it sees less of the sky, wet and mossy where the spray reaches and bare where the way goes, for River Things' wall.
using System.Collections.Generic;
using UnityEngine;

public static class GreatFallShape
{
    const float Flat = 1e-9f;
    static readonly float[] every = { 0.27f, 0.48f, 1.1f };

    public static void Into(RiverPieces.Piece piece, GreatFall fall, RiverLand land, int level)
    {
        var skin = new GreatFallRock(fall, p => land.At(p).ground).Skin(every[level]);
        int across = skin[0].Length;
        var at = new Vector3[skin.Length * across];
        var tris = new List<int>();
        float Apart(int a, int b)
        {
            var (one, two) = (skin[a / across][a % across], skin[b / across][b % across]);
            return (one.bed == two.bed ? 0f : 100f) + (one.block == two.block ? 0f : 50f) + (at[a] - at[b]).magnitude;
        }
        for (int k = 0; k < at.Length; k++) at[k] = skin[k / across][k % across].at;
        for (int c = 0; c + 1 < skin.Length; c++)
            for (int n = 0; n + 1 < across; n++)
            {
                int k = c * across + n, over = k + across;
                var both = Apart(over, k + 1) <= Apart(k, over + 1) ? new[] { k, over, k + 1, over, over + 1, k + 1 } : new[] { k, over, over + 1, k, over + 1, k + 1 };
                Solid(at, both, 0, tris);
                Solid(at, both, 3, tris);
            }
        Creased(at, tris, (k, normal) =>
        {
            Corner(piece, fall, skin[k / across][k % across], at[k], normal);
            return piece.at.Count - 1;
        }, piece.tris);
    }

    static void Solid(Vector3[] at, int[] both, int t, List<int> into)
    {
        if (Vector3.Cross(at[both[t + 1]] - at[both[t]], at[both[t + 2]] - at[both[t]]).sqrMagnitude > Flat) into.AddRange(new[] { both[t], both[t + 1], both[t + 2] });
    }

    public static void Creased(Vector3[] at, List<int> tris, System.Func<int, Vector3, int> corner, List<int> into)
    {
        var turned = new Vector3[tris.Count / 3];
        var facing = new Vector3[turned.Length];
        var first = new int[at.Length + 1];
        for (int t = 0; t < turned.Length; t++)
        {
            turned[t] = Vector3.Cross(at[tris[3 * t + 1]] - at[tris[3 * t]], at[tris[3 * t + 2]] - at[tris[3 * t]]);
            facing[t] = turned[t].normalized;
            for (int c = 0; c < 3; c++) first[tris[3 * t + c] + 1]++;
        }
        for (int k = 0; k < at.Length; k++) first[k + 1] += first[k];
        var round = new int[tris.Count];
        var filled = (int[])first.Clone();
        for (int k = 0; k < tris.Count; k++) round[filled[tris[k]]++] = k;
        var to = new int[tris.Count];
        var known = new List<(Vector3 normal, int id)>();
        for (int v = 0; v < at.Length; v++)
        {
            known.Clear();
            for (int k = first[v]; k < first[v + 1]; k++) to[round[k]] = Shared(known, v, Facing(facing, turned, round, first[v], first[v + 1], facing[round[k] / 3]), corner);
        }
        into.AddRange(to);
    }

    static Vector3 Facing(Vector3[] facing, Vector3[] turned, int[] round, int from, int to, Vector3 own)
    {
        var normal = Vector3.zero;
        for (int o = from; o < to; o++)
            if (Vector3.Dot(own, facing[round[o] / 3]) > Crease) normal += turned[round[o] / 3];
        return normal.sqrMagnitude > 1e-12f ? normal.normalized : Vector3.up;
    }

    static int Shared(List<(Vector3 normal, int id)> known, int v, Vector3 normal, System.Func<int, Vector3, int> corner)
    {
        foreach (var (other, id) in known) if (Vector3.Dot(other, normal) > Same) return id;
        int made = corner(v, normal);
        known.Add((normal, made));
        return made;
    }

    const float Crease = 0.8f, Same = 0.985f;

    static void Corner(RiverPieces.Piece piece, GreatFall fall, in GreatFallRock.Place place, Vector3 at, Vector3 normal)
    {
        var local = fall.In(new Vector2(at.x, at.z));
        float up = at.y - fall.fall.foot, aside = Mathf.Max(Mathf.Abs(local.x) - fall.fall.half, 0f), off = new Vector2(aside, Mathf.Max(local.y - 3f, 0f)).magnitude;
        float spray = RiverNoise.Ease(9f, 1.5f, off + 0.25f * Mathf.Max(up - 4f, 0f)), strikes = RiverNoise.Ease(2.5f, 0f, aside) * RiverNoise.Ease(-1f, 0.6f, local.y) * RiverNoise.Ease(8f, 4f, local.y) * RiverNoise.Ease(3f, 1.2f, up);
        float soaks = Mathf.Clamp01(Mathf.Max(strikes, 0.75f * RiverNoise.Ease(5f, 0.5f, off) * (0.5f + 0.5f * place.soft)));
        float moss = spray * (1f - strikes) * (1f - place.tread) * RiverNoise.Ease(0.02f, 0.3f, place.sky);
        moss = Mathf.Max(moss * (1f - 0.85f * place.dry), 1.6f * place.turf);
        soaks *= (1f - place.turf) * (1f - place.dry);
        piece.at.Add(at);
        piece.normal.Add(normal);
        piece.tint.Add(new Vector4(place.tone, Mathf.Max(place.tread, normal.y > 0.7f ? 0.75f * place.dry : 0f), place.crack, RiverThings.Great));
        piece.more.Add(new Vector4(Mathf.Lerp(0.05f, 1f, place.sky), place.soft, moss, soaks));
    }
}
