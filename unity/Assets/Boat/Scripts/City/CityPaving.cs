using System.Collections.Generic;
using UnityEngine;

// A great city's ground in play (C38) as plain sums: its streets, squares and quay drawn from its plan (CityPlan) on the island's own ground, each a skin a few centimetres over the ground it lies on, in the island's frame (the plan's own); a street a ribbon along its way's points, as wide as its way, sampled every Step along and every AcrossEvery across (a wide street with only its edges laid sagged under the fill's flat top in its middle, C45), all of it drawn on the island's ground; the plan raises every street by the water to its line (C41), and wet counts the metres whose middle's ground is still under that line, a check that should read 0; raised counts the metres whose way the plan laid RaisedOver above the ground as drawn (the ground's grid smooths the plan's narrow fills); a square a grid over its area, the market's alone (CityYard.Square, C42: a pan or a cap is not one); a door's quay (CityEdge.door, C42) a paved ribbon along its line, as a street on its fill; the quay a deck from the landing out to its end at the plan's freeboard. Which surface each takes is its kind: Paved, Trodden or Planked; a paved street has a kerb strip along each edge (Kerb, KerbWide), a lane a worn strip down its middle (Worn, WornShare of its width), and the market's square is its own (Square, C45), so the city's guide can give each its material. Mesh data only: the component (CityGround) makes the meshes.
public sealed class CityPaving
{
    public enum Surface { Paved, Trodden, Planked, Kerb, Worn, Square }

    public const float RaisedOver = 0.1f, Above = 0.05f, AcrossEvery = 1.5f, Step = 2f, SquareStep = 2f, QuayWide = 8f, QuayThick = 0.4f, KerbWide = 0.35f, KerbLift = 0.03f, WornShare = 0.4f, WornLift = 0.015f;

    public sealed class Skin
    {
        public Surface surface;
        public readonly List<Vector3> vertices = new();
        public readonly List<Vector2> uvs = new();
        public readonly List<int> triangles = new();

        public int Count => vertices.Count;
    }

    public readonly Dictionary<Surface, Skin> skins = new();
    public int streets, squares, doorQuays;
    public float metres, wet, raised;

    public Skin Of(Surface s)
    {
        if (!skins.TryGetValue(s, out var k)) skins[s] = k = new Skin { surface = s };
        return k;
    }

    public const float TileMetres = 4f;

    public static Vector2 Tiled(Vector2 at) => at / TileMetres;

    public static Surface SurfaceOf(CityStreet s) => s.rank == RoadRank.Lane || s.kind == CityStreetKind.Lane ? Surface.Trodden : Surface.Paved;

    public void Street(CityStreet street, System.Func<Vector2, float> ground, float lineHeight = float.NegativeInfinity)
    {
        var pts = street.way.points;
        if (pts.Count < 2) return;
        float half = Mathf.Max(0.6f, street.way.halfWidth);
        var line = new List<Vector2>();
        var laid = new List<float>();
        line.Add(new Vector2(pts[0].x, pts[0].z));
        laid.Add(pts[0].y);
        for (int i = 1; i < pts.Count; i++)
        {
            var a = new Vector2(pts[i - 1].x, pts[i - 1].z);
            var b = new Vector2(pts[i].x, pts[i].z);
            float len = (b - a).magnitude;
            int n = Mathf.Max(1, Mathf.CeilToInt(len / Step));
            for (int j = 1; j <= n; j++)
            {
                line.Add(Vector2.Lerp(a, b, j / (float)n));
                laid.Add(Mathf.Lerp(pts[i - 1].y, pts[i].y, j / (float)n));
            }
        }
        var dry = new bool[line.Count];
        for (int i = 0; i < line.Count; i++)
        {
            float gm = ground(line[i]);
            if (laid[i] > gm + RaisedOver) raised += Step;
            dry[i] = gm > lineHeight;
        }
        for (int i = 0; i + 1 < line.Count; i++)
            if (!dry[i] || !dry[i + 1]) wet += (line[i + 1] - line[i]).magnitude;
        int across = Mathf.Max(1, Mathf.CeilToInt(half * 2f / AcrossEvery));
        for (int c = 0; c < across; c++) Strip(line, ground, -half + half * 2f * c / across, -half + half * 2f * (c + 1) / across, SurfaceOf(street), 0f);
        if (SurfaceOf(street) == Surface.Trodden) Strip(line, ground, -half * WornShare, half * WornShare, Surface.Worn, WornLift);
        else if (half > KerbWide * 3f)
        {
            Strip(line, ground, -half, -half + KerbWide, Surface.Kerb, KerbLift);
            Strip(line, ground, half - KerbWide, half, Surface.Kerb, KerbLift);
        }
        streets++;
        metres += street.Length;
    }

    public void Strip(List<Vector2> line, System.Func<Vector2, float> ground, float from, float to, Surface surface, float lift)
    {
        var k = Of(surface);
        int first = k.Count;
        float along = 0f;
        for (int i = 0; i < line.Count; i++)
        {
            var dir = (i + 1 < line.Count ? line[i + 1] : line[i]) - (i > 0 ? line[i - 1] : line[i]);
            if (dir.sqrMagnitude < 1e-6f) dir = Vector2.up;
            dir.Normalize();
            var side = new Vector2(dir.y, -dir.x);
            if (i > 0) along += (line[i] - line[i - 1]).magnitude;
            var l = line[i] + side * from;
            var r = line[i] + side * to;
            k.vertices.Add(new Vector3(l.x, ground(l) + Above + lift, l.y));
            k.vertices.Add(new Vector3(r.x, ground(r) + Above + lift, r.y));
            k.uvs.Add(Tiled(l));
            k.uvs.Add(Tiled(r));
        }
        for (int i = 0; i + 1 < line.Count; i++)
        {
            int a = first + i * 2;
            k.triangles.Add(a); k.triangles.Add(a + 2); k.triangles.Add(a + 1);
            k.triangles.Add(a + 1); k.triangles.Add(a + 2); k.triangles.Add(a + 3);
        }
    }

    public static bool Paved(CityArea area) => area.kind == CityYard.Square;

    public void DoorQuay(CityEdge e, System.Func<Vector2, float> ground)
    {
        if (!e.door || e.kind == CityEdgeKind.Boardwalk || e.line.Count < 2) return;
        var k = Of(Surface.Paved);
        int first = k.Count;
        float along = 0f, half = Mathf.Max(0.6f, e.half);
        for (int i = 0; i < e.line.Count; i++)
        {
            var dir = (i + 1 < e.line.Count ? e.line[i + 1] : e.line[i]) - (i > 0 ? e.line[i - 1] : e.line[i]);
            if (dir.sqrMagnitude < 1e-6f) dir = Vector2.up;
            dir.Normalize();
            var side = new Vector2(dir.y, -dir.x) * half;
            if (i > 0) along += (e.line[i] - e.line[i - 1]).magnitude;
            var l = e.line[i] - side;
            var r = e.line[i] + side;
            k.vertices.Add(new Vector3(l.x, ground(l) + Above, l.y));
            k.vertices.Add(new Vector3(r.x, ground(r) + Above, r.y));
            k.uvs.Add(Tiled(l));
            k.uvs.Add(Tiled(r));
        }
        for (int i = 0; i + 1 < e.line.Count; i++)
        {
            int a = first + i * 2;
            k.triangles.Add(a); k.triangles.Add(a + 2); k.triangles.Add(a + 1);
            k.triangles.Add(a + 1); k.triangles.Add(a + 2); k.triangles.Add(a + 3);
        }
        doorQuays++;
    }

    public void Square(CityArea area, System.Func<Vector2, float> ground)
    {
        if (!Paved(area)) return;
        var k = Of(Surface.Square);
        var front = area.front.sqrMagnitude > 1e-6f ? area.front.normalized : Vector2.up;
        var side = new Vector2(front.y, -front.x);
        float w = area.radius > 0f ? area.radius * 2f : area.width, d = area.radius > 0f ? area.radius * 2f : area.depth;
        if (w <= 0f || d <= 0f) return;
        int nx = Mathf.Max(1, Mathf.CeilToInt(w / SquareStep)), nz = Mathf.Max(1, Mathf.CeilToInt(d / SquareStep));
        int first = k.Count;
        for (int z = 0; z <= nz; z++)
            for (int x = 0; x <= nx; x++)
            {
                float u = x / (float)nx - 0.5f, v = z / (float)nz - 0.5f;
                if (area.radius > 0f)
                {
                    var q = new Vector2(u, v) * 2f;
                    float m = Mathf.Max(Mathf.Abs(q.x), Mathf.Abs(q.y));
                    if (q.sqrMagnitude > 1e-6f) q = q.normalized * m;
                    u = q.x * 0.5f;
                    v = q.y * 0.5f;
                }
                var p = area.at + side * (u * w) + front * (v * d);
                k.vertices.Add(new Vector3(p.x, Mathf.Max(ground(p), area.top) + Above * 1.6f, p.y));
                k.uvs.Add(Tiled(p));
            }
        for (int z = 0; z < nz; z++)
            for (int x = 0; x < nx; x++)
            {
                int a = first + z * (nx + 1) + x;
                k.triangles.Add(a); k.triangles.Add(a + nx + 1); k.triangles.Add(a + 1);
                k.triangles.Add(a + 1); k.triangles.Add(a + nx + 1); k.triangles.Add(a + nx + 2);
            }
        squares++;
    }

    public static float QuayDeck(float seaLevel) => seaLevel + CityPlans.Freeboard;

    public static (Vector2 from, Vector2 to) QuayLine(CityPlan plan) => (plan.quay - plan.seaward * QuayWide * 0.5f, plan.quayEnd);

    public static IEnumerable<Vector2> Piles(CityPlan plan, float apart = 4f)
    {
        var (from, to) = QuayLine(plan);
        var along = to - from;
        float len = along.magnitude;
        if (len < 1e-3f) yield break;
        var dir = along / len;
        var side = new Vector2(dir.y, -dir.x) * (QuayWide * 0.5f - 0.3f);
        for (float s = 0f; s <= len + 0.01f; s += apart)
        {
            var p = from + dir * s;
            yield return p - side;
            yield return p + side;
        }
    }
}
