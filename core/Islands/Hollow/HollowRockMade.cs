using System.Collections.Generic;
using UnityEngine;

// The hollow's rock worn out of its solid (LandPlan's HollowSkin over HollowSolid) and cut into the cubes the game draws and stands on (HollowRock): near and far (a far cube reaches a little over its edges, so that no crack shows where it meets a near one), each corner with its way out, how white or trodden it is and how far inside the paving's edge (HollowStone) and how open it lies; the lake's bed apart; for the kept file (hollow-keep).
public static class HollowRockMade
{
    public const float Fine = 1.25f, Bed = -0.75f, Over = 3.2f;

    public static List<HollowRockPiece> Of(HollowSolid solid, float fine = Fine)
    {
        var by = new Dictionary<(int x, int y, int z), HollowRockPiece>();
        var near = HollowSkin.Made(solid, HollowSkin.Lines(-164f, 194f, x => fine * (x < -112f ? 1.1f : x < 92f ? 0.62f : 1.05f)), HollowSkin.Lines(-13f, 151f, y => fine * (y < -1.2f ? 1.1f : y < 23f ? 0.5f : y < 45f ? 0.7f : Mathf.Min(1.8f, 0.7f + (y - 45f) * 0.1f))), HollowSkin.Lines(-196f, 172f, z => fine * (z < -66f ? 1.1f : z < 140f ? 0.62f : 1.05f)));
        var far = HollowSkin.Made(solid, HollowSkin.Lines(-164f, 194f, x => x < -112f || x > 92f ? 3f : 2.1f), HollowSkin.Lines(-13f, 151f, y => y < 42f ? 1.5f : 3f), HollowSkin.Lines(-196f, 172f, z => z < -66f ? 3f : 2.1f));
        Cut(by, solid, near, 0.35f, 0f, p => p.near, p => p.bed);
        Cut(by, solid, far, 0.8f, Over, p => p.far, _ => null);
        var all = new List<HollowRockPiece>(by.Values);
        all.Sort((a, b) => a.foot.y != b.foot.y ? a.foot.y.CompareTo(b.foot.y) : a.foot.z != b.foot.z ? a.foot.z.CompareTo(b.foot.z) : a.foot.x.CompareTo(b.foot.x));
        return all;
    }

    static void Cut(Dictionary<(int x, int y, int z), HollowRockPiece> by, HollowSolid solid, HollowSkin skin, float over, float past, System.Func<HollowRockPiece, HollowSkinPart> part, System.Func<HollowRockPiece, HollowSkinPart> bed)
    {
        var ways = new Vector3[skin.at.Count];
        var made = new Vector2[ways.Length];
        var edge = new float[ways.Length];
        LowWork.For(0, ways.Length, i =>
        {
            ways[i] = solid.Out(skin.at[i], over);
            if (float.IsNaN(ways[i].x) || ways[i].sqrMagnitude < 0.1f) ways[i] = Vector3.up;
            made[i] = new Vector2(HollowStone.At(solid, skin.at[i], ways[i]), Open(solid, skin.at[i], ways[i]));
            edge[i] = HollowStone.Edge(solid, skin.at[i], ways[i]);
        });
        var tris = new Dictionary<HollowSkinPart, List<int>>();
        for (int t = 0; t < skin.tris.Count; t += 3)
        {
            Vector3 a = skin.at[skin.tris[t]], b = skin.at[skin.tris[t + 1]], c = skin.at[skin.tris[t + 2]], mid = (a + b + c) / 3f;
            bool turned = Vector3.Dot(Vector3.Cross(b - a, c - a), ways[skin.tris[t]] + ways[skin.tris[t + 1]] + ways[skin.tris[t + 2]]) < 0f, under = Mathf.Max(a.y, Mathf.Max(b.y, c.y)) < Bed;
            for (int x = Of(mid.x - past); x <= Of(mid.x + past); x++)
                for (int y = Of(mid.y - past); y <= Of(mid.y + past); y++)
                    for (int z = Of(mid.z - past); z <= Of(mid.z + past); z++)
                    {
                        if (!by.TryGetValue((x, y, z), out var piece))
                        {
                            if (past > 0f) continue;
                            by[(x, y, z)] = piece = new HollowRockPiece { foot = new Vector3(x + 0.5f, y + 0.5f, z + 0.5f) * HollowRock.Cube };
                        }
                        var into = under ? bed(piece) : part(piece);
                        if (into == null) continue;
                        if (!tris.TryGetValue(into, out var list)) tris[into] = list = new List<int>();
                        list.Add(skin.tris[t]);
                        list.Add(skin.tris[t + (turned ? 2 : 1)]);
                        list.Add(skin.tris[t + (turned ? 1 : 2)]);
                    }
        }
        foreach (var piece in by.Values)
            foreach (var into in new[] { part(piece), bed(piece) })
                if (into != null && tris.TryGetValue(into, out var list)) Lay(into, piece.foot, skin, ways, made, edge, list);
    }

    static int Of(float v) => Mathf.FloorToInt(v / HollowRock.Cube);

    static void Lay(HollowSkinPart into, Vector3 foot, HollowSkin skin, Vector3[] ways, Vector2[] made, float[] edge, List<int> tris)
    {
        var own = new Dictionary<int, int>();
        var from = new List<int>();
        into.tris = new int[tris.Count];
        for (int i = 0; i < tris.Count; i++)
        {
            if (!own.TryGetValue(tris[i], out int k))
            {
                own[tris[i]] = k = from.Count;
                from.Add(tris[i]);
            }
            into.tris[i] = k;
        }
        into.at = from.ConvertAll(i => skin.at[i] - foot).ToArray();
        into.way = from.ConvertAll(i => ways[i]).ToArray();
        into.made = from.ConvertAll(i => made[i]).ToArray();
        into.edge = from.ConvertAll(i => edge[i]).ToArray();
    }

    static float Open(HollowSolid solid, Vector3 p, Vector3 way) => Mathf.Clamp(0.45f + 0.5f * Mathf.Clamp01(-solid.Rock(p + way * 1.4f) / 1.4f), 0.45f, 0.95f);
}
