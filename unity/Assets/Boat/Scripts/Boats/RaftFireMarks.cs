using System.Collections.Generic;
using UnityEngine;

// The black a fire leaves on a raft (#1592), as a thin mesh laid over her: a ragged patch over the round of the logs for each blackened patch of her deck, one for each patch of her mat that is burning or burnt, and a dark sleeve round each blackened length of her mast. Nothing blackened, nothing drawn. Plain C#, built in the core.
public static class RaftFireMarks
{
    public const int Slices = 6;
    public const float Over = 0.012f, OverMat = 0.02f, Ragged = 0.05f, Sleeve = 0.006f;

    public static int Signature(RaftFire raft)
    {
        int h = 17;
        for (int i = 0; i < raft.set.Count; i++)
            if (Marked(raft, i)) h = h * 31 + i + 1;
        return h;
    }

    public static bool Marked(RaftFire raft, int i)
    {
        if (raft.IsWood(i)) return raft.set.Scorched(i);
        return raft.HasMat && raft.set.SkinOf(i) == raft.mat && raft.set.Caught(i);
    }

    public static void Build(RaftFire raft, List<Vector3> verts, List<Vector3> normals, List<Vector2> uvs, List<int> tris)
    {
        var hull = RaftKeeps.Hull;
        for (int i = 0; i < raft.set.Count; i++)
        {
            if (!Marked(raft, i)) continue;
            if (raft.set.SkinOf(i) == raft.mast) Round(raft.set.PlaceOf(i), raft.set.SizeOf(i), verts, normals, uvs, tris);
            else Flat(raft.set.PlaceOf(i), raft.set.SizeOf(i), i, hull, raft.set.SkinOf(i) == raft.mat ? OverMat : Over, verts, normals, uvs, tris);
        }
    }

    static void Flat(Vector3 p, float size, int seed, RaftParts.Raft hull, float over, List<Vector3> verts, List<Vector3> normals, List<Vector2> uvs, List<int> tris)
    {
        float half = size * 0.5f, side = hull.beam * 0.5f - 0.01f;
        int from = verts.Count;
        for (int k = 0; k <= Slices; k++)
        {
            float u = k / (float)Slices, x = Mathf.Clamp(p.x - half + size * u, -side, side);
            float y = Mathf.Max(hull.Top(x, 0.01f), -0.1f) + over;
            float aft = p.z - half - Ragged * Seeded.Unit(1592, seed, k, 1), fore = p.z + half + Ragged * Seeded.Unit(1592, seed, k, 2);
            float most = hull.length * 0.5f - 0.05f;
            verts.Add(new Vector3(x, y, Mathf.Clamp(aft, -most, most)));
            verts.Add(new Vector3(x, y, Mathf.Clamp(fore, -most, most)));
            for (int e = 0; e < 2; e++)
            {
                normals.Add(Vector3.up);
                uvs.Add(new Vector2(u, e));
            }
            if (k == 0) continue;
            int a = from + (k - 1) * 2;
            tris.AddRange(new[] { a, a + 1, a + 2, a + 2, a + 1, a + 3 });
        }
    }

    static void Round(Vector3 p, float size, List<Vector3> verts, List<Vector3> normals, List<Vector2> uvs, List<int> tris)
    {
        const int sides = 8;
        float r = RaftKeeps.MastWidth * 0.5f + Sleeve;
        int from = verts.Count;
        for (int k = 0; k <= sides; k++)
        {
            float a = k * 2f * Mathf.PI / sides;
            var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            for (int e = 0; e < 2; e++)
            {
                verts.Add(new Vector3(p.x, p.y + (e - 0.5f) * size, p.z) + way * r);
                normals.Add(way);
                uvs.Add(new Vector2(k / (float)sides, e));
            }
            if (k == 0) continue;
            int b = from + (k - 1) * 2;
            tris.AddRange(new[] { b, b + 1, b + 2, b + 2, b + 1, b + 3 });
        }
    }
}
