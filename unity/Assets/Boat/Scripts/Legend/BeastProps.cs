using UnityEngine;

// The things of the island of dinosaurs that are not animals or trees (K44), from numbers, drawn as the animals are: a print a metre wide pressed into the mud with its raised lip and the last rain in it, the pack's three-toed one, a heap of dung with beetles at work on it, the bough a long-neck pulls, the pack's nest with its three clean bones, an old crew's ring of stones and torch stubs.
public static class BeastProps
{
    public const float Water = 5f, Mud = 6f, Leaf = 7f;
    public const int DungBones = 9, BoughBones = 5;
    public const float BoughLong = 6f;

    static readonly Color Wet = new(0.05f, 0.036f, 0.022f), Damp = new(0.085f, 0.06f, 0.036f), Dried = new(0.24f, 0.16f, 0.08f), Pool = new(0.02f, 0.026f, 0.024f), Dropped = new(0.075f, 0.06f, 0.025f), Beetle = new(0.01f, 0.014f, 0.022f), Clean = new(0.62f, 0.56f, 0.44f), Char = new(0.012f, 0.011f, 0.011f), Pebble = new(0.2f, 0.19f, 0.17f), Fern = new(0.07f, 0.1f, 0.03f), Dead = new(0.17f, 0.11f, 0.05f), Lit = new(0.09f, 0.19f, 0.035f), Deep = new(0.03f, 0.075f, 0.02f), Twig = new(0.1f, 0.075f, 0.052f);

    static float U(int k, int salt) => Seeded.Unit(4409, k, salt);

    static int Corner(BeastMesh m, Vector3 at, Vector3 normal, Color colour, float kind, int bone, float x = -1f)
    {
        m.verts.Add(at);
        m.normals.Add(normal);
        colour.a = 1f;
        m.colours.Add(colour);
        m.marks.Add(new Vector4(x, -1f, 0f, kind));
        m.bones.Add(new Vector4(bone, 0f, 0f, 0f));
        m.weights.Add(new Vector4(1f, 0f, 0f, 0f));
        return m.verts.Count - 1;
    }

    delegate float EdgeAround(float turn);

    static void Disc(BeastMesh m, EdgeAround edge, float[] rings, float[] heights, int around, Color inner, Color outer, float kind, int bone, Vector3 middle)
    {
        int first = m.verts.Count;
        for (int r = 0; r < rings.Length; r++)
            for (int s = 0; s < around; s++)
            {
                float a = s * Mathf.PI * 2f / around, e = edge(a), rag = 1f + 0.1f * (U(r * 97 + s, 1) - 0.5f) * (r == rings.Length - 1 ? 2.2f : 1f);
                var at = middle + new Vector3(Mathf.Sin(a) * e * rings[r] * rag, heights[r], Mathf.Cos(a) * e * rings[r] * rag);
                float dh = r + 1 < rings.Length ? (heights[r + 1] - heights[r]) / Mathf.Max(0.02f, (rings[r + 1] - rings[r]) * e) : -0.3f;
                Corner(m, at, new Vector3(-Mathf.Sin(a) * dh, 1f, -Mathf.Cos(a) * dh).normalized, Color.Lerp(inner, outer, r / (rings.Length - 1f)), kind, bone);
            }
        for (int r = 0; r + 1 < rings.Length; r++)
            for (int s = 0; s < around; s++)
            {
                int a = first + r * around + s, b = first + r * around + (s + 1) % around;
                m.tris.AddRange(new[] { a, a + around, b, b, a + around, b + around });
            }
    }

    public static BeastMesh Print(bool hind)
    {
        var m = new BeastMesh();
        float Rim(float a)
        {
            float toes = hind ? 0.07f * Mathf.Max(0f, Mathf.Cos(a * 7f)) * Mathf.Max(0f, Mathf.Cos(a)) : 0f, back = Mathf.Max(0f, -Mathf.Cos(a));
            return hind ? 0.56f * (1f + 0.12f * Mathf.Cos(a) + toes) : 0.5f * (1f - 0.42f * back * back);
        }
        int around = hind ? 16 : 14;
        Disc(m, Rim, new[] { 0.55f, 0.92f, 1.08f, 1.36f, 2.05f }, new[] { 0.008f, 0.016f, 0.066f, 0.045f, -0.05f }, around, Wet, Dried, Mud, 0, Vector3.zero);
        Disc(m, Rim, new[] { 0.02f, 0.99f }, new[] { 0.026f, 0.026f }, around, Pool, Pool, Water, 0, Vector3.zero);
        return m;
    }

    public static BeastMesh PackPrint()
    {
        var m = new BeastMesh();
        foreach (var (x, z, lng) in new[] { (0.012f, 0.06f, 0.15f), (0.075f, 0.04f, 0.12f), (0f, -0.03f, 0.05f) })
            Disc(m, a => 0.02f + lng * 0.5f * Mathf.Max(0f, Mathf.Cos(a)) * Mathf.Max(0f, Mathf.Cos(a)), new[] { 0f, 0.7f, 1f, 1.5f }, new[] { 0.006f, 0.008f, 0.022f, -0.01f }, 10, Wet, Damp, Mud, 0, new Vector3(x, 0f, z));
        return m;
    }

    public static BeastMesh Dung()
    {
        var m = new BeastMesh();
        for (int k = 0; k < 7; k++)
        {
            float a = k * 2.4f, off = k == 0 ? 0f : 0.42f, high = k == 0 ? 0.42f : 0.2f + 0.14f * U(k, 3);
            Disc(m, t => (k == 0 ? 0.55f : 0.34f) * (0.9f + 0.1f * Mathf.Sin(t * 3f + k)), new[] { 0f, 0.4f, 0.75f, 0.95f, 1f }, new[] { high, high * 0.93f, high * 0.68f, high * 0.3f, -0.08f }, 14, Dropped, Dropped * 0.75f, Mud, 0, new Vector3(Mathf.Sin(a) * off, 0f, Mathf.Cos(a) * off));
        }
        var shell = new Vector4(-1f, -1f, 0f, BeastPaint.Horn);
        for (int b = 1; b < DungBones; b++)
        {
            m.Ball(new Vector3(0f, 0.022f, 0f), 0.03f, Vector3.up, 1.7f, 3, 7, Beetle, shell, b);
            m.Ball(new Vector3(0f, 0.02f, 0.03f), 0.016f, Vector3.forward, 1.8f, 2, 6, Beetle, shell, b);
            if (b < 4) m.Ball(new Vector3(0f, 0.055f, 0.1f), 0.055f, Vector3.up, 3f, 4, 8, Dropped, new Vector4(-1f, -1f, 0f, Mud), b);
        }
        return m;
    }

    public static BeastMesh Bough(bool near)
    {
        var m = new BeastMesh();
        float each = BoughLong / BoughBones;
        for (int k = 0; k < BoughBones; k++)
        {
            int first = m.verts.Count;
            for (int r = 0; r < 2; r++)
                for (int s = 0; s < 5; s++)
                {
                    float a = s * Mathf.PI * 0.4f, thick = 0.13f * (1f - (k + r) / (BoughBones + 1f));
                    var n = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f);
                    Corner(m, n * thick + Vector3.forward * (each * (k + r)), n, Twig, BeastPaint.Horn, k + r < BoughBones ? k + r : k);
                }
            for (int s = 0; s < 5; s++) m.tris.AddRange(new[] { first + s, first + s + 5, first + (s + 1) % 5, first + (s + 1) % 5, first + s + 5, first + (s + 1) % 5 + 5 });
        }
        int leaves = near ? 170 : 60;
        for (int k = 0; k < leaves; k++)
        {
            float t = 0.25f + 0.78f * Mathf.Sqrt(U(k, 1)), z = t * BoughLong, a = U(k, 2) * Mathf.PI * 2f, out_ = Mathf.Lerp(0.95f, 0.5f, t) * (0.25f + U(k, 3));
            int bone = Mathf.Min(BoughBones - 1, (int)(z / each));
            var root = new Vector3(Mathf.Cos(a) * out_, Mathf.Sin(a) * out_ * 0.55f, z);
            var way = new Vector3(Mathf.Cos(a) * 0.8f, -0.25f + 0.5f * U(k, 4), 0.7f + U(k, 5)).normalized * (near ? 0.42f : 0.7f);
            var flat = new Vector3(U(k, 6) - 0.5f, 1f, U(k, 7) - 0.5f).normalized;
            var side = Vector3.Cross(flat, way).normalized * (near ? 0.17f : 0.3f);
            var colour = Color.Lerp(Deep, Lit, U(k, 8));
            int o = Corner(m, root, flat, Deep, Leaf, bone), l = Corner(m, root + way * 0.5f + side, flat, colour, Leaf, bone), p = Corner(m, root + way, flat, colour, Leaf, bone), q = Corner(m, root + way * 0.5f - side, flat, colour, Leaf, bone);
            m.tris.AddRange(new[] { o, l, p, o, p, q });
        }
        return m;
    }

    static readonly (float t, float share)[] knuckles = { (0f, 0.3f), (0.035f, 1f), (0.09f, 0.75f), (0.2f, 0.1f), (0.5f, 0f), (0.8f, 0.1f), (0.91f, 0.75f), (0.965f, 1f), (1f, 0.3f) };

    static void Rod(BeastMesh m, Vector3 a, Vector3 b, float thick, float knob, Color colour, int sides = 7)
    {
        var way = (b - a).normalized;
        var side = Vector3.Cross(Mathf.Abs(way.y) > 0.9f ? Vector3.forward : Vector3.up, way).normalized;
        var up = Vector3.Cross(way, side);
        int first = m.verts.Count;
        int rings = knuckles.Length;
        for (int r = 0; r < rings; r++)
        {
            var (t, share) = knuckles[r];
            float w = Mathf.Lerp(thick, knob, share);
            for (int s = 0; s < sides; s++)
            {
                float q = s * Mathf.PI * 2f / sides;
                var n = side * Mathf.Cos(q) + up * Mathf.Sin(q);
                Corner(m, Vector3.Lerp(a, b, t) + n * w, n, colour, BeastPaint.Horn, 0);
            }
        }
        for (int r = 0; r + 1 < rings; r++)
            for (int s = 0; s < sides; s++)
            {
                int c = first + r * sides + s, d = first + r * sides + (s + 1) % sides;
                m.tris.AddRange(new[] { c, d, c + sides, d, d + sides, c + sides });
            }
    }

    public static void Nest(BeastMesh m, System.Func<Vector2, Vector3> on, Vector2 at)
    {
        Draped(m, on, at, 1.5f, 14, 22, Damp * 0.8f, Mud, r => r < 0.6f ? 0.03f : r < 0.92f ? 0.3f : 0.04f);
        var vane = new Vector4(-1f, -1f, 0f, Leaf);
        for (int k = 0; k < 110; k++)
        {
            float a = k * 2.39996f, r = 1.02f + 0.5f * U(k, 21);
            var way = new Vector2(Mathf.Sin(a + 1.2f), Mathf.Cos(a + 1.2f));
            var root = on(at + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * r) + Vector3.up * (0.1f + 0.26f * U(k, 22));
            m.Feather(root, root + new Vector3(way.x, 0.12f * (U(k, 23) - 0.3f), way.y) * (0.6f + 0.4f * U(k, 24)), Vector3.up, 0.07f, Color.Lerp(Fern, Dead, U(k, 25)), Dead, vane, 0, 0);
        }
        var up = Vector3.up * 0.09f;
        Vector3 P(float x, float z) => on(at + new Vector2(x, z)) + up;
        Rod(m, P(-0.72f, -0.1f), P(0.42f, 0.4f) + up, 0.04f, 0.115f, Clean);
        Rod(m, P(0.3f, -0.72f), P(0.1f, 0.62f) + up * 2.2f, 0.032f, 0.095f, Clean * 0.92f);
        Rod(m, P(-0.5f, -0.55f), P(0.62f, -0.3f) + up * 0.6f, 0.027f, 0.08f, Clean);
        for (int k = 0; k < 5; k++)
        {
            var root = P(U(k, 31) - 0.5f, U(k, 32) * 1.6f - 0.8f);
            m.Feather(root, root + new Vector3(U(k, 33) - 0.5f, 0.02f, U(k, 34) - 0.5f).normalized * 0.3f, Vector3.up, 0.026f, new Color(0.052f, 0.03f, 0.017f), k == 0 ? Clean : new Color(0.15f, 0.062f, 0.022f), new Vector4(0.4f, 0f, 0f, BeastPaint.Vane), 0, 0);
        }
    }

    public static void Camp(BeastMesh m, System.Func<Vector2, Vector3> on, Vector2 at)
    {
        for (int k = 0; k < 11; k++)
        {
            float a = k * Mathf.PI * 2f / 11f;
            var p = on(at + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * (0.62f + 0.06f * U(k, 41)));
            m.Ball(p + Vector3.up * 0.03f, 0.13f + 0.05f * U(k, 42), Vector3.up, 2f, 4, 7, Pebble * (0.7f + 0.5f * U(k, 43)), new Vector4(-1f, -1f, 0f, BeastPaint.Horn), 0);
        }
        Draped(m, on, at, 0.55f, 4, 12, Char, Mud, _ => 0.03f);
        for (int k = 0; k < 4; k++)
        {
            float a = k * 1.9f;
            Rod(m, on(at + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * 0.4f) + Vector3.up * 0.06f, on(at) + Vector3.up * (0.12f + 0.03f * k), 0.04f, 0.035f, Char);
        }
        for (int k = 0; k < 6; k++)
        {
            float a = k * Mathf.PI / 3f + 0.4f;
            var foot = on(at + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * 3.1f);
            var lean = new Vector3(U(k, 44) - 0.5f, 5f, U(k, 45) - 0.5f).normalized;
            float tall = k == 4 ? 0.35f : 1.25f + 0.3f * U(k, 46);
            Rod(m, foot - Vector3.up * 0.1f, foot + lean * tall, 0.028f, 0.03f, Twig);
            if (k != 4) Rod(m, foot + lean * (tall - 0.04f), foot + lean * (tall + 0.24f), 0.055f, 0.045f, Char);
        }
    }

    public static void Draped(BeastMesh m, System.Func<Vector2, Vector3> on, Vector2 at, float reach, int rings, int around, Color colour, float kind, System.Func<float, float> over)
    {
        int first = m.verts.Count;
        for (int r = 0; r <= rings; r++)
            for (int s = 0; s < around; s++)
            {
                float a = s * Mathf.PI * 2f / around, t = r / (float)rings, ragged = 1f + 0.24f * (PlantFields.At(733, 5, at + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * reach, reach * 0.8f) - 0.5f) * 2f * t;
                var p = at + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * (reach * t * ragged);
                Vector3 q = on(p), e = on(p + new Vector2(0.4f, 0f)) - q, n = on(p + new Vector2(0f, 0.4f)) - q;
                Corner(m, q + Vector3.up * (t < 1f ? over(t) : -0.05f), Vector3.Cross(n, e).normalized, colour, kind, 0);
            }
        for (int r = 0; r < rings; r++)
            for (int s = 0; s < around; s++)
            {
                int a = first + r * around + s, b = first + r * around + (s + 1) % around;
                m.tris.AddRange(new[] { a, a + around, b, b, a + around, b + around });
            }
    }
}
