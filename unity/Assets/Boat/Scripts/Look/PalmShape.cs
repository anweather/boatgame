using System.Collections.Generic;
using UnityEngine;

// A coconut palm, grown from numbers (D2: the same palm for the same number): a leaning, tapering trunk
// that curves up, and a crown of feather fronds, the young ones standing and the old ones hanging, a dead
// brown one or two hanging lowest. Submesh 0 is the trunk, its faces outward and its normals round from its
// spine; 1 the fronds: each a midrib that bends under its own weight, with two rows of narrow leaflets
// along it, each leaflet folded along its middle, drooping to its tip, some torn short or torn away
// (B143, FrondPlan's numbers). Every face of a frond is built twice, one a side, so each side is lit as
// itself. The same palm can be built in full or simply (a few broad leaflets a frond, for far off). Its
// numbers are PalmPlan's (B92); past PalmPlainTo a distant one, a few broad leaflets on a short rib (C158): the bark's u runs round the trunk and v up it, a metre a tenth, so the trunk
// darkens toward its foot; a frond's face samples the fronds' texture at its age in the top half of u or
// the underside's, and v from the midrib to the leaflet's tip.
public static class PalmShape
{
    public enum Detail { Whole, Plain, Distant }

    public static Mesh Build(int seed, float height, bool full = true) => Build(seed, height, full ? Detail.Whole : Detail.Plain);

    public static Mesh Build(int seed, float height, Detail detail)
    {
        bool full = detail == Detail.Whole, distant = detail == Detail.Distant;
        var verts = new List<Vector3>();
        var uvs = new List<Vector2>();
        var trunk = new List<int>();
        var fronds = new List<int>();
        var round = new List<Vector3>();
        var sway = new List<Vector4>();
        var crowns = new List<Vector4>();

        int rings = full ? 9 : distant ? 2 : 3, sides = full ? 7 : distant ? 3 : 4;
        var leanDir = PalmPlan.LeanWay(seed);
        Vector3 Spine(float t) => PalmPlan.Spine(seed, height, t);
        for (int i = 0; i <= rings; i++)
        {
            float t = i / (float)rings;
            var at = Spine(t);
            var along = (Spine(Mathf.Min(t + 0.02f, 1f)) - Spine(Mathf.Max(t - 0.02f, 0f))).normalized;
            var side = Vector3.Cross(along, leanDir.sqrMagnitude > 0f ? Vector3.Cross(leanDir, Vector3.up) : Vector3.right).normalized;
            var other = Vector3.Cross(along, side);
            float radius = Mathf.Lerp(0.19f, 0.11f, t) * (height / 7f + 0.4f) + 0.12f * Mathf.Exp(-t * 14f);
            for (int j = 0; j <= sides; j++)
            {
                float a = j / (float)sides * Mathf.PI * 2f;
                var outward = side * Mathf.Cos(a) + other * Mathf.Sin(a);
                verts.Add(at + outward * radius);
                round.Add(outward);
                sway.Add(SwayPlan.Vertex(t * height, height, 0f, 0f, 0f));
                crowns.Add(SwayPlan.NoCrown);
                uvs.Add(new Vector2(j / (float)sides, t * height / PalmPlan.BarkLength));
            }
        }
        for (int i = 0; i < rings; i++)
            for (int j = 0; j < sides; j++)
            {
                int a = i * (sides + 1) + j, b = a + 1, c = a + sides + 1, d = c + 1;
                trunk.Add(a); trunk.Add(b); trunk.Add(c);
                trunk.Add(b); trunk.Add(d); trunk.Add(c);
            }

        var top = Spine(1f);
        int count = FrondPlan.Count(seed);
        int segments = full ? 13 : distant ? 2 : 5, leaflets = full ? FrondPlan.FullLeaflets : distant ? FrondPlan.DistantLeaflets : FrondPlan.FarLeaflets;
        var rib = new Vector3[segments + 1];
        var ribWay = new Vector3[segments + 1];
        for (int f = 0; f < count; f++)
        {
            var frond = FrondPlan.Of(seed, height, f);
            int frondFrom = verts.Count;
            var dir = new Vector3(Mathf.Cos(frond.way) * Mathf.Cos(frond.rise), Mathf.Sin(frond.rise), Mathf.Sin(frond.way) * Mathf.Cos(frond.rise));
            float step = frond.length / segments;
            rib[0] = top;
            for (int s = 0; s < segments; s++)
            {
                float t = (s + 0.5f) / segments;
                ribWay[s] = dir;
                rib[s + 1] = rib[s] + dir * step;
                dir = (dir + Vector3.down * (0.085f + 0.11f * t) * frond.droop).normalized;
            }
            ribWay[segments] = dir;

            for (int s = 0; s < segments; s++)
            {
                float t = (s + 0.5f) / segments;
                Frame(ribWay[s], out var across, out var up);
                float width = (full ? 0.045f : distant ? 0.1f : 0.07f) * (1f - 0.7f * t) * (frond.length / 4f + 0.5f);
                Vector3 a0 = rib[s] - across * width, a1 = rib[s] + across * width;
                float wn = width * (1f - 0.7f / segments);
                Vector3 b0 = rib[s + 1] - across * wn, b1 = rib[s + 1] + across * wn;
                float ribAge = Mathf.Lerp(frond.age, FrondPlan.Yellowing, 0.55f);
                Face(verts, uvs, fronds, a0, a1, b1, up, ribAge, 0f, 0f, 0f);
                Face(verts, uvs, fronds, a0, b1, b0, up, ribAge, 0f, 0f, 0f);
            }

            for (int sideSign = -1; sideSign <= 1; sideSign += 2)
                for (int k = 0; k < leaflets; k++)
                {
                    var leaflet = FrondPlan.LeafletOf(seed, f, sideSign, k, leaflets, frond);
                    if (leaflet.length <= 0f) continue;
                    float x = leaflet.along * segments;
                    int s = Mathf.Min(segments - 1, Mathf.FloorToInt(x));
                    var basePoint = Vector3.Lerp(rib[s], rib[s + 1], x - s);
                    var way = Vector3.Slerp(ribWay[s], ribWay[s + 1], x - s).normalized;
                    Frame(way, out var across, out var up);
                    float hang = frond.dead ? 1.1f : 0.22f + 0.3f * frond.droop * leaflet.along;
                    var lead = (way * (full ? 0.5f : 0.35f) + across * sideSign * 0.85f - up * hang).normalized;
                    float len = leaflet.length;
                    var tip = basePoint + lead * len + Vector3.down * (len * 0.18f * frond.droop);
                    var mid = basePoint + lead * (len * 0.45f) + Vector3.down * (len * 0.03f * frond.droop);
                    var flat = (way - lead * Vector3.Dot(way, lead)).normalized;
                    float half = full ? len * 0.05f + 0.012f : distant ? len * 0.42f : len * 0.32f;
                    float fold = frond.dead ? 0.2f : 0.55f;
                    var l = mid + flat * half + up * (half * fold);
                    var r = mid - flat * half + up * (half * fold);
                    Face(verts, uvs, fronds, basePoint, r, tip, up, leaflet.age, 0.02f, 0.5f, 1f);
                    Face(verts, uvs, fronds, basePoint, tip, l, up, leaflet.age, 0.02f, 1f, 0.5f);
                }
            float phase = SwayPlan.FrondPhase(f, frond.way);
            for (int v = frondFrom; v < verts.Count; v++)
            {
                sway.Add(SwayPlan.Vertex(height, height, (verts[v] - top).magnitude / frond.length, phase, frond.length));
                crowns.Add(SwayPlan.Crown(top, frond.way));
            }
        }

        var mesh = new Mesh { name = "Palm", hideFlags = HideFlags.DontSave, subMeshCount = 2 };
        if (verts.Count > 65000) mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        mesh.SetVertices(verts);
        mesh.SetUVs(0, uvs);
        mesh.SetUVs(3, sway);
        mesh.SetUVs(4, crowns);
        mesh.SetTriangles(trunk, 0);
        mesh.SetTriangles(fronds, 1);
        mesh.RecalculateNormals();
        var normals = mesh.normals;
        for (int i = 0; i < round.Count; i++) normals[i] = round[i];
        mesh.normals = normals;
        mesh.RecalculateBounds();
        return mesh;
    }

    static void Frame(Vector3 way, out Vector3 across, out Vector3 up)
    {
        across = Vector3.Cross(way, Vector3.up);
        across = across.sqrMagnitude > 1e-4f ? across.normalized : Vector3.right;
        up = Vector3.Cross(across, way).normalized;
    }

    static void Face(List<Vector3> verts, List<Vector2> uvs, List<int> tris, Vector3 a, Vector3 b, Vector3 c, Vector3 up, float age, float va, float vb, float vc)
    {
        int v = verts.Count;
        verts.Add(a);
        verts.Add(b);
        verts.Add(c);
        bool facesUp = Vector3.Dot(Vector3.Cross(b - a, c - a), up) > 0f;
        float u = FrondPlan.U(facesUp, age), back = FrondPlan.U(!facesUp, age);
        uvs.Add(new Vector2(u, va));
        uvs.Add(new Vector2(u, vb));
        uvs.Add(new Vector2(u, vc));
        tris.Add(v); tris.Add(v + 1); tris.Add(v + 2);
        BackFace(verts, uvs, tris, v);
        for (int k = uvs.Count - 3; k < uvs.Count; k++) uvs[k] = new Vector2(back, uvs[k].y);
    }

    public static void BackFace(List<Vector3> verts, List<Vector2> uvs, List<int> tris, int first)
    {
        int v = verts.Count;
        for (int i = 0; i < 3; i++)
        {
            verts.Add(verts[first + i]);
            if (uvs != null) uvs.Add(uvs[first + i]);
        }
        tris.Add(v); tris.Add(v + 2); tris.Add(v + 1);
    }
}
