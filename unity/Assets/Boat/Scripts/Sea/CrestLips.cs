using System.Collections.Generic;
using UnityEngine;

// The lip of a breaking crest near the view (B161): the sea is read across the view in lines the way the crests run, each line's crests found where it peaks, the crests that break (the foam's measure, Breakers) joined line to line into a crest's length, and a thin curled sheet of water drawn on it, thrown forward over the face and curling down it, as big as the crest is high and as far over as it breaks; drawn only, the boats float on the sea as before. Its tip throws whitewater down the face (SprayClouds.Curl).
public class CrestLips : MonoBehaviour
{
    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public static bool Hidden;

    public Shader shader;
    [Tooltip("The significant height (m) from which a breaking crest has a lip, and from which it has its full lip.")]
    public float lipsFrom = 1.5f, lipsAll = 3f;
    [Tooltip("How far round the view (m) the crests are looked for, and how near the view a lip is drawn at the least.")]
    public float reach = 95f, nearest = 8f;
    [Tooltip("The spacing (m) of the lines read across the view, and of the points read along each.")]
    public float across = 6f, along = 3f;
    [Tooltip("How hard a crest must break to have a lip (the foam's measure), and how hard to have all of it.")]
    public float breaksFrom = 0.08f, breaksAll = 0.5f;
    [Tooltip("The lip's size against the significant height, and its least and most (m).")]
    public float lipSize = 0.18f, lipLeast = 0.4f, lipMost = 2.5f;
    [Tooltip("A crest is a peak at least this much of the significant height over the sea's level.")]
    public float crestFrom = 0f;
    [Tooltip("How far over the sea's face (m) the curl's tip stays.")]
    public float faceClear = 0.3f;

    public static readonly Color TornWhite = new(0.55f, 0.6f, 0.62f, 1f);

    public const int Profile = 9;
    static readonly Vector2[] Thrown =
    {
        new(-0.9f, -0.45f), new(-0.3f, 0.1f), new(0.35f, 0.45f), new(1.05f, 0.5f), new(1.6f, 0.2f),
        new(1.85f, -0.35f), new(1.75f, -0.9f), new(1.4f, -1.25f), new(1.0f, -1.35f),
    };

    public readonly struct Crest
    {
        public readonly float at, height;

        public Crest(float at, float height)
        {
            this.at = at;
            this.height = height;
        }
    }

    public struct Point
    {
        public Vector3 crest;
        public float breaks, falls, lift;
    }

    Mesh mesh;
    Material material;
    GameObject drawn;
    SprayClouds spray;
    Vector3[] reads = new Vector3[0], readFlow = new Vector3[0];
    float[] readHeight = new float[0];
    Vector3[] tops = new Vector3[0], topFlow = new Vector3[0], faceAt = new Vector3[0], faceFlow = new Vector3[0];
    float[] faceHeight = new float[0];
    float[] topBreaks = new float[0], topAhead = new float[0], topHeight = new float[0];
    readonly List<(int line, Crest crest)> found = new();
    readonly List<List<Point>> lips = new();
    readonly List<Vector3> vertices = new(), normals = new();
    readonly List<Vector2> uvs = new();
    readonly List<Color> colors = new();
    readonly List<int> triangles = new();

    public static Vector2 CrestWay(Vector3 crestVelocity, Vector2 wind)
    {
        var way = new Vector2(crestVelocity.x, crestVelocity.z);
        return wind.sqrMagnitude > 1e-6f ? wind.normalized : way.sqrMagnitude > 1e-6f ? way.normalized : Vector2.up;
    }

    public static void CrestsOf(float[] height, int from, int count, float step, float start, float least, List<Crest> into)
    {
        into.Clear();
        for (int i = 1; i < count - 1; i++)
        {
            float a = height[from + i - 1], b = height[from + i], c = height[from + i + 1];
            if (b < least || b <= a || b < c) continue;
            float bend = a - 2f * b + c;
            float shift = bend < -1e-6f ? Mathf.Clamp(0.5f * (a - c) / bend, -0.5f, 0.5f) : 0f;
            into.Add(new Crest(start + (i + shift) * step, b - 0.25f * (a - c) * shift));
        }
    }

    public static Vector2 ProfileAt(int k, float breaks, float falls = 1f)
    {
        var full = Thrown[k];
        float over = Mathf.SmoothStep(0f, 1f, breaks);
        var q = new Vector2(Mathf.Lerp(full.x * 0.35f, full.x, over), Mathf.Lerp(full.y * 0.5f, full.y, over));
        if (q.y < 0f) q.y *= falls;
        return q;
    }

    public static float Falls(float faceBelowCrest, float size, float clear)
    {
        float deepest = -Thrown[Profile - 1].y * size;
        return deepest <= 1e-4f ? 1f : Mathf.Clamp(Mathf.Max(faceBelowCrest - clear, 0f) / deepest, 0.15f, 1f);
    }

    public static float Size(float hs, float breaks, float size, float least, float most) => Mathf.Clamp(hs * size * (0.6f + 0.4f * breaks), least, most);

    void OnEnable()
    {
        spray = GetComponent<SprayClouds>();
        if (shader == null) return;
        material = new Material(shader) { hideFlags = HideFlags.DontSave };
        material.SetColor("_Water", TornWhite);
        material.SetColor("_Through", TornWhite);
        mesh = new Mesh { name = "Crest lips", hideFlags = HideFlags.DontSave };
        mesh.MarkDynamic();
        drawn = new GameObject("Crest lips") { hideFlags = HideFlags.DontSave };
        drawn.AddComponent<MeshFilter>().sharedMesh = mesh;
        var r = drawn.AddComponent<MeshRenderer>();
        r.sharedMaterial = material;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.receiveShadows = false;
    }

    void OnDisable()
    {
        if (drawn != null) Destroy(drawn);
        if (mesh != null) Destroy(mesh);
        if (material != null) Destroy(material);
        drawn = null;
        mesh = null;
        material = null;
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("CrestLips.LateUpdate");
        var sea = theSea.InScene;
        var cam = Camera.main;
        if (mesh == null || sea == null || cam == null) return;
        float hs = sea.Waves.SignificantHeight, grown = Mathf.InverseLerp(lipsFrom, lipsAll, hs);
        mesh.Clear();
        lips.Clear();
        if (grown <= 0f || Hidden) return;
        var eye = cam.transform.position;
        var wind = sea.WindAt(eye);
        var crestVelocity = Breakers.CrestVelocity(sea.Waves);
        var way2 = CrestWay(crestVelocity, new Vector2(wind.x, wind.z));
        var forward = new Vector3(way2.x, 0f, way2.y);
        var side = new Vector3(-forward.z, 0f, forward.x);
        Find(sea, eye, forward, side, hs);
        Faces(sea, forward, hs);
        Draw(forward, side, hs, grown);
        Curls(sea, forward, crestVelocity, hs);
    }

    void Find(Sea sea, Vector3 eye, Vector3 forward, Vector3 side, float hs)
    {
        int lines = Mathf.CeilToInt(2f * reach / across) + 1, points = Mathf.CeilToInt(2f * reach / along) + 1;
        int n = lines * points;
        if (reads.Length < n)
        {
            reads = new Vector3[n];
            readFlow = new Vector3[n];
            readHeight = new float[n];
        }
        for (int l = 0; l < lines; l++)
            for (int p = 0; p < points; p++)
            {
                var at = eye + side * (-reach + l * across) + forward * (-reach + p * along);
                at.y = 0f;
                reads[l * points + p] = at;
            }
        sea.SampleMany(reads, n, readHeight, readFlow);
        found.Clear();
        var crests = new List<Crest>();
        for (int l = 0; l < lines; l++)
        {
            CrestsOf(readHeight, l * points, points, along, -reach, sea.level + crestFrom * hs, crests);
            foreach (var c in crests) found.Add((l, c));
        }
        if (tops.Length < found.Count)
        {
            tops = new Vector3[found.Count];
            topFlow = new Vector3[found.Count];
            topBreaks = new float[found.Count];
            topAhead = new float[found.Count];
            topHeight = new float[found.Count];
        }
        for (int i = 0; i < found.Count; i++)
        {
            var (l, c) = found[i];
            var at = eye + side * (-reach + l * across) + forward * (c.at + 0.7f * along);
            at.y = 0f;
            tops[i] = at;
        }
        sea.BreakingMany(tops, found.Count, topAhead);
        for (int i = 0; i < found.Count; i++) tops[i] -= forward * (0.7f * along);
        sea.BreakingMany(tops, found.Count, topBreaks);
        for (int i = 0; i < found.Count; i++) topBreaks[i] = Mathf.Max(topBreaks[i], topAhead[i]);
        sea.SampleMany(tops, found.Count, topHeight, topFlow);
        var open = new List<(int line, float at, List<Point> lip)>();
        for (int i = 0; i < found.Count; i++)
        {
            var (l, c) = found[i];
            var at = tops[i];
            float far = new Vector2(at.x - eye.x, at.z - eye.z).magnitude;
            if (topBreaks[i] < breaksFrom || far < nearest || far > reach) continue;
            at.y = topHeight[i] - sea.UndrawnHeight(at);
            at += forward * (sea.lean * Mathf.InverseLerp(breaksFrom, breaksAll, topBreaks[i]) * Mathf.Max(topHeight[i] - sea.level, 0f));
            var point = new Point { crest = at, lift = topHeight[i] - sea.level, breaks = Mathf.InverseLerp(breaksFrom, breaksAll, topBreaks[i]) };
            int joined = -1;
            for (int k = 0; k < open.Count; k++)
                if (open[k].line >= l - 2 && open[k].line < l && Mathf.Abs(open[k].at - c.at) < 3f * along) { joined = k; break; }
            if (joined < 0)
            {
                var lip = new List<Point> { point };
                lips.Add(lip);
                open.Add((l, c.at, lip));
            }
            else
            {
                open[joined].lip.Add(point);
                open[joined] = (l, c.at, open[joined].lip);
            }
        }
    }

    List<Point> Widened(List<Point> lip, Vector3 side)
    {
        var first = lip[0];
        var last = lip[lip.Count - 1];
        var wide = new List<Point>(lip.Count + 2);
        var start = first;
        start.crest -= (lip.Count > 1 ? (lip[1].crest - first.crest).normalized : side) * (across * 0.6f);
        var end = last;
        end.crest += (lip.Count > 1 ? (last.crest - lip[lip.Count - 2].crest).normalized : side) * (across * 0.6f);
        wide.Add(start);
        wide.AddRange(lip);
        wide.Add(end);
        return wide;
    }

    void Faces(Sea sea, Vector3 forward, float hs)
    {
        int n = 0;
        foreach (var lip in lips) n += lip.Count;
        if (faceAt.Length < n)
        {
            faceAt = new Vector3[n];
            faceFlow = new Vector3[n];
            faceHeight = new float[n];
        }
        int i = 0;
        foreach (var lip in lips)
            foreach (var p in lip)
            {
                float size = Size(hs, p.breaks, lipSize, lipLeast, lipMost);
                var at = p.crest + forward * (ProfileAt(Profile - 1, p.breaks).x * size);
                at.y = 0f;
                faceAt[i++] = at;
            }
        sea.SampleMany(faceAt, n, faceHeight, faceFlow);
        i = 0;
        foreach (var lip in lips)
            for (int j = 0; j < lip.Count; j++, i++)
            {
                var p = lip[j];
                float face = faceHeight[i] - sea.UndrawnHeight(faceAt[i]);
                p.falls = Falls(p.crest.y - face, Size(hs, p.breaks, lipSize, lipLeast, lipMost), faceClear);
                lip[j] = p;
            }
    }

    void Draw(Vector3 forward, Vector3 side, float hs, float grown)
    {
        vertices.Clear();
        normals.Clear();
        uvs.Clear();
        colors.Clear();
        triangles.Clear();
        var up = Vector3.up;
        foreach (var chain in lips)
        {
            var lip = Widened(chain, side);
            int first = vertices.Count;
            float run = 0f;
            for (int j = 0; j < lip.Count; j++)
            {
                var p = lip[j];
                if (j > 0) run += (p.crest - lip[j - 1].crest).magnitude;
                float end = Mathf.Min(j, lip.Count - 1 - j);
                float taper = end == 0 ? 0.2f : end == 1 ? 0.75f : 1f;
                float size = Size(hs, p.breaks, lipSize, lipLeast, lipMost) * taper * grown;
                var tangent = (lip[Mathf.Min(j + 1, lip.Count - 1)].crest - lip[Mathf.Max(j - 1, 0)].crest).normalized;
                for (int k = 0; k < Profile; k++)
                {
                    var q = ProfileAt(k, p.breaks, p.falls);
                    var q1 = ProfileAt(Mathf.Min(k + 1, Profile - 1), p.breaks, p.falls) - ProfileAt(Mathf.Max(k - 1, 0), p.breaks, p.falls);
                    vertices.Add(p.crest + forward * (q.x * size) + up * (q.y * size));
                    var down = (forward * q1.x + up * q1.y).normalized;
                    normals.Add(Vector3.Cross(tangent, down).normalized);
                    uvs.Add(new Vector2(run / 8f, k / (float)(Profile - 1)));
                    colors.Add(new Color(1f, p.breaks, 1f, (end == 0 ? 0f : 1f) * Mathf.Clamp01(p.breaks * 3f)));
                }
            }
            for (int j = 0; j < lip.Count - 1; j++)
                for (int k = 0; k < Profile - 1; k++)
                {
                    int a = first + j * Profile + k, b = a + Profile;
                    triangles.Add(a);
                    triangles.Add(b);
                    triangles.Add(a + 1);
                    triangles.Add(a + 1);
                    triangles.Add(b);
                    triangles.Add(b + 1);
                }
        }
        if (vertices.Count == 0) return;
        mesh.indexFormat = vertices.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16;
        mesh.SetVertices(vertices);
        mesh.SetNormals(normals);
        mesh.SetUVs(0, uvs);
        mesh.SetColors(colors);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateBounds();
    }

    void Curls(Sea sea, Vector3 forward, Vector3 crestVelocity, float hs)
    {
        float dt = GameClock.StepAtMost(0.05f);
        if (spray == null || dt <= 0f) return;
        foreach (var lip in lips)
            for (int j = 1; j < lip.Count - 1; j++)
            {
                var p = lip[j];
                float size = Size(hs, p.breaks, lipSize, lipLeast, lipMost);
                var tip = ProfileAt(Profile - 1, p.breaks, p.falls);
                spray.Curl(p.crest + forward * (tip.x * size) + Vector3.up * (tip.y * size), forward, crestVelocity, hs, p.breaks, dt);
            }
    }
}
