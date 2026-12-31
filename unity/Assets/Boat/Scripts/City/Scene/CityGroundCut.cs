using System.Collections.Generic;
using UnityEngine;

// A great city's ground worked out before any of it is drawn: its skins cut into tiles with their normals summed, the bone cobbles' pixels, and where a quay's floor lies under one's feet; no Unity object is touched (CityGround draws it).
public static partial class CityGround
{
    static bool Cobbles(string theme) => KitBuildings.Face(theme)?.Ground is { cobbled: true };

    public static BoneCobbles.Rough? CobblesOf(CityPaving.Surface s) => BoneCobbles.Of(s);

    public const int CobbleSeed = 151;
    public static Color32[] CobblesWorked(string theme, CityPaving.Surface s) => Cobbles(theme) && CobblesOf(s) is { } rough ? BoneCobbles.Pixels(rough, CobbleSeed + (int)s) : null;

    public const float PierThick = 0.7f, FillUnder = 0.5f, WallThick = 0.6f, WallUnder = 1.5f, BollardHigh = 0.8f, BollardThick = 0.3f, DeckThick = 0.3f, DeckPostsEvery = 4f;

    public const float CutTile = 64f;

    public sealed class Cut
    {
        public CityPaving.Surface surface;
        public long tile;
        public Vector3 middle;
        public readonly List<Vector3> vertices = new(), normals = new();
        public readonly List<Vector2> uvs = new();
        public readonly List<int> triangles = new();
    }

    public static List<Cut> CutUp(CityPaving.Skin skin, float tile = CutTile)
    {
        var v = skin.vertices;
        var normals = new Vector3[v.Count];
        var t = skin.triangles;
        for (int i = 0; i + 2 < t.Count; i += 3)
        {
            var n = Vector3.Cross(v[t[i + 1]] - v[t[i]], v[t[i + 2]] - v[t[i]]);
            normals[t[i]] += n;
            normals[t[i + 1]] += n;
            normals[t[i + 2]] += n;
        }
        var cuts = new List<Cut>();
        var byKey = new Dictionary<long, (Cut cut, Dictionary<int, int> map)>();
        for (int i = 0; i + 2 < t.Count; i += 3)
        {
            var m = (v[t[i]] + v[t[i + 1]] + v[t[i + 2]]) / 3f;
            long key = ((long)Mathf.FloorToInt(m.x / tile) << 32) ^ (uint)Mathf.FloorToInt(m.z / tile);
            if (!byKey.TryGetValue(key, out var c))
            {
                byKey[key] = c = (new Cut { surface = skin.surface, tile = key }, new Dictionary<int, int>());
                cuts.Add(c.cut);
            }
            for (int k = 0; k < 3; k++)
            {
                int was = t[i + k];
                if (!c.map.TryGetValue(was, out int at))
                {
                    c.map[was] = at = c.cut.vertices.Count;
                    c.cut.vertices.Add(v[was]);
                    c.cut.normals.Add(normals[was].sqrMagnitude > 1e-12f ? normals[was].normalized : Vector3.up);
                    c.cut.uvs.Add(was < skin.uvs.Count ? skin.uvs[was] : Vector2.zero);
                }
                c.cut.triangles.Add(at);
            }
        }
        foreach (var c in cuts)
        {
            var sum = Vector3.zero;
            foreach (var p in c.vertices) sum += p;
            c.middle = sum / Mathf.Max(1, c.vertices.Count);
        }
        return cuts;
    }

    public static void QuaysUnderfoot(CityPlan plan, CityUnderfoot underfoot, System.Func<Vector2, float> ground)
    {
        foreach (var e in plan.waterfront)
            if (e.kind == CityEdgeKind.Quay)
            {
                for (int k = 1; k < e.line.Count; k++) underfoot.Add(e.line[k - 1], e.line[k], e.half + CityShore.FillPad, e.top);
                foreach (var (a, b, half, _) in QuayBacks.Of(e, ground)) underfoot.Add(a, b, half, e.top);
            }
    }

    public static List<PackedMesh> Packed(List<Cut> cuts)
    {
        var pieces = new List<KitPacked.Piece>();
        foreach (var c in cuts)
        {
            var skin = new KitMesh.Skin(c.surface.ToString());
            skin.vertices.AddRange(c.vertices);
            skin.normals.AddRange(c.normals);
            skin.uvs.AddRange(c.uvs);
            skin.triangles.AddRange(c.triangles);
            pieces.AddRange(KitPacked.Given(skin, skin.look));
        }
        return KitPacked.Meshes("City ground", pieces);
    }
}
