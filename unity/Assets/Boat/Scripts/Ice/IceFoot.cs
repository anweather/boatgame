using System.Collections.Generic;
using UnityEngine;

// What lies at the ice wall's foot, as mesh data round a place along it (W03): the brash, lumps and a few bergy bits thinning outward from the face, and the strip of water that surges up it.
public static class IceFoot
{
    public const float BrashEach = 4f, BrashShare = 0.7f, BrashOut = 300f;
    const int BrashSalt = 7360;

    public const int BrashSides = 7, BrashLevels = 4, BrashVerts = BrashSides * BrashLevels + 1, SurgeEach = 4;

    public static void Brash(int seed, float middle, List<Vector3> points, List<Vector2> uv, List<Vector2> look, List<int> triangles)
    {
        points.Clear();
        uv.Clear();
        look.Clear();
        triangles.Clear();
        int around = World.CellsAround(BrashEach);
        float each = World.Around / around;
        long first = (long)Mathf.Floor((middle - IceWall.FineHalf - World.West) / each), last = (long)Mathf.Floor((middle + IceWall.FineHalf - World.West) / each);
        var levelUp = new float[BrashLevels];
        var levelOut = new float[BrashLevels];
        for (long slot = first; slot <= last; slot++)
        {
            int s = (int)World.Column(slot, around);
            if (IceWall.Unit(seed, s, BrashSalt) > BrashShare) continue;
            float along = World.West + (slot + IceWall.Unit(seed, s, BrashSalt + 1)) * each;
            float off = 12f + BrashOut * Mathf.Pow(IceWall.Unit(seed, s, BrashSalt + 2), 2.4f);
            bool bergy = IceWall.Unit(seed, s, BrashSalt + 3) < 0.035f;
            float size = bergy ? 6f + 12f * IceWall.Unit(seed, s, BrashSalt + 4) : 0.5f + 3f * Mathf.Pow(IceWall.Unit(seed, s, BrashSalt + 4), 3f);
            float top = size * (bergy ? 0.35f + 0.35f * IceWall.Unit(seed, s, BrashSalt + 5) : 0.12f + 0.25f * IceWall.Unit(seed, s, BrashSalt + 5));
            float sunk = size * (0.25f + 0.3f * IceWall.Unit(seed, s, BrashSalt + 8));
            float face = IceWall.FaceZ(seed, along);
            var middleOf = new Vector3(along, 0f, face - off);
            float turn = IceWall.Unit(seed, s, BrashSalt + 6) * Mathf.PI * 2f, tipX = (IceWall.Unit(seed, s, BrashSalt + 9) - 0.5f) * 0.5f, tipZ = (IceWall.Unit(seed, s, BrashSalt + 11) - 0.5f) * 0.5f;
            levelUp[0] = -sunk; levelOut[0] = 0.55f;
            levelUp[1] = -0.1f * top; levelOut[1] = 1f;
            levelUp[2] = 0.55f * top; levelOut[2] = 0.85f;
            levelUp[3] = 0.9f * top; levelOut[3] = 0.5f;
            int start = points.Count;
            float shade = IceWall.Unit(seed, s, BrashSalt + 7);
            for (int lv = 0; lv < BrashLevels; lv++)
                for (int k = 0; k < BrashSides; k++)
                {
                    float a = turn + k * Mathf.PI * 2f / BrashSides + 0.45f * IceWall.Unit(seed, s, BrashSalt + 10 + k);
                    float reach = size * levelOut[lv] * (0.55f + 0.55f * IceWall.Unit(seed, s, BrashSalt + 20 + k + 7 * lv));
                    var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                    var at = middleOf + way * reach + Vector3.up * (levelUp[lv] + (lv > 1 ? 0.25f * top * (IceWall.Unit(seed, s, BrashSalt + 50 + k + 7 * lv) - 0.5f) : 0f));
                    at.y += (at.x - middleOf.x) * tipX + (at.z - middleOf.z) * tipZ;
                    at.z = Mathf.Min(at.z, face - 2f);
                    points.Add(at);
                }
            points.Add(middleOf + Vector3.up * top);
            for (int k = 0; k < BrashVerts; k++)
            {
                uv.Add(new Vector2(along, -1f - shade));
                look.Add(new Vector2(middleOf.z, size));
            }
            IceShape.Stitched(triangles, start, BrashSides, BrashLevels);
        }
    }

    public static void Surge(int seed, float middle, List<Vector3> points, List<Vector2> uv, List<int> triangles)
    {
        points.Clear();
        uv.Clear();
        triangles.Clear();
        int columns = Mathf.RoundToInt(2f * IceWall.FineHalf / SurgeEach) + 1;
        float from = Mathf.Round((middle - IceWall.FineHalf) / SurgeEach) * SurgeEach;
        for (int c = 0; c < columns; c++)
        {
            float x = from + c * SurgeEach;
            float low = IceWall.Open(IceWall.PieceAt(seed, x), 0f);
            float foot = IceWall.FaceZ(seed, x) + low;
            points.Add(new Vector3(x, 0.15f, foot - 22f)); uv.Add(new Vector2(x, 0f));
            points.Add(new Vector3(x, 0.15f, foot - 0.3f)); uv.Add(new Vector2(x, 1f));
            points.Add(new Vector3(x, -0.5f, foot - 1.2f)); uv.Add(new Vector2(x, 2f));
            points.Add(new Vector3(x, 11f, foot - 4f)); uv.Add(new Vector2(x, 3f));
            if (c == 0) continue;
            int a = (c - 1) * 4, b = c * 4;
            triangles.Add(a); triangles.Add(a + 1); triangles.Add(b);
            triangles.Add(b); triangles.Add(a + 1); triangles.Add(b + 1);
            triangles.Add(a + 2); triangles.Add(a + 3); triangles.Add(b + 2);
            triangles.Add(b + 2); triangles.Add(a + 3); triangles.Add(b + 3);
        }
    }
}
