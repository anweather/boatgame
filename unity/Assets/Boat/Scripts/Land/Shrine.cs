using System.Collections.Generic;
using UnityEngine;

// The shrine at the top of the home island (B81; GLOSSARY: shrine), where the hill path ends: a low platform of
// dry-laid stone with a standing stone on it, two carved posts before it under a beam, and offerings on the
// ground at its foot (shells, small carved figures, a few smooth stones). It faces east, the sunrise and the
// open sea. Made from numbers like the rest of the land, its stones' sizes and the offerings' places from the
// world's seed (D2); solid to walk into, no words and nothing to do: a place to stand.
public static class Shrine
{
    public const float Wide = 3.4f, Deep = 2.4f, High = 0.55f, PostsApart = 4f, PostHeight = 2.5f;

    sealed class Shapes
    {
        public readonly List<Vector3> verts = new(), normals = new();
        public readonly List<Vector2> uvs = new();
        public readonly List<int> tris = new();

        public void Face(Vector3 a, Vector3 b, Vector3 c)
        {
            var n = Vector3.Cross(b - a, c - a).normalized;
            var u = Mathf.Abs(n.y) > 0.7f ? Vector3.right : Vector3.Cross(Vector3.up, n).normalized;
            var v = Vector3.Cross(n, u);
            foreach (var p in new[] { a, b, c })
            {
                tris.Add(verts.Count);
                verts.Add(p);
                normals.Add(n);
                uvs.Add(new Vector2(Vector3.Dot(p, u), Vector3.Dot(p, v)) * 0.6f);
            }
        }

        public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d)
        {
            Face(a, b, c);
            Face(a, c, d);
        }

        public void Box(Vector3 at, Vector3 size, Quaternion turn)
        {
            var c = new Vector3[8];
            for (int i = 0; i < 8; i++)
                c[i] = at + turn * Vector3.Scale(size * 0.5f, new Vector3((i & 1) == 0 ? -1f : 1f, (i & 2) == 0 ? -1f : 1f, (i & 4) == 0 ? -1f : 1f));
            Quad(c[0], c[2], c[3], c[1]);
            Quad(c[4], c[5], c[7], c[6]);
            Quad(c[0], c[1], c[5], c[4]);
            Quad(c[2], c[6], c[7], c[3]);
            Quad(c[0], c[4], c[6], c[2]);
            Quad(c[1], c[3], c[7], c[5]);
        }

        public void Turned(Vector3 at, Quaternion turn, int sides, IList<Vector3> rings)
        {
            for (int k = 0; k + 1 < rings.Count; k++)
                for (int i = 0; i < sides; i++)
                {
                    Vector3 P(int ring, int side)
                    {
                        float a = side * Mathf.PI * 2f / sides;
                        var r = rings[ring];
                        return at + turn * new Vector3(Mathf.Cos(a) * r.x, r.y, Mathf.Sin(a) * r.z);
                    }
                    Quad(P(k, i), P(k + 1, i), P(k + 1, i + 1), P(k, i + 1));
                }
            var top = rings[rings.Count - 1];
            var bottom = rings[0];
            for (int i = 0; i < sides; i++)
            {
                float a0 = i * Mathf.PI * 2f / sides, a1 = (i + 1) * Mathf.PI * 2f / sides;
                Face(at + turn * new Vector3(0f, top.y, 0f), at + turn * new Vector3(Mathf.Cos(a1) * top.x, top.y, Mathf.Sin(a1) * top.z), at + turn * new Vector3(Mathf.Cos(a0) * top.x, top.y, Mathf.Sin(a0) * top.z));
                Face(at + turn * new Vector3(0f, bottom.y, 0f), at + turn * new Vector3(Mathf.Cos(a0) * bottom.x, bottom.y, Mathf.Sin(a0) * bottom.z), at + turn * new Vector3(Mathf.Cos(a1) * bottom.x, bottom.y, Mathf.Sin(a1) * bottom.z));
            }
        }

        public Mesh Make(string name)
        {
            var mesh = new Mesh { name = name, hideFlags = HideFlags.DontSave };
            mesh.SetVertices(verts);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateBounds();
            return mesh;
        }
    }

    public static GameObject Make(HillPath path, int seed, Material stone, Material wood, Material bark)
    {
        if (path == null) return null;
        var root = new GameObject("Shrine") { hideFlags = HideFlags.DontSave };
        root.transform.SetPositionAndRotation(path.top + Vector3.down * 0.06f, Quaternion.Euler(0f, 90f, 0f));
        float U(int i) => Unit(seed, i);
        var stones = new Shapes();
        var timber = new Shapes();
        var carved = new Shapes();
        var shells = new Shapes();

        const int courses = 2, along = 4, back = 3;
        float course = High / courses;
        for (int c = 0; c < courses; c++)
            for (int j = 0; j < back; j++)
                for (int i = 0; i < along; i++)
                {
                    int k = (c * back + j) * along + i;
                    float shift = c % 2 == 0 ? 0f : 0.18f;
                    var at = new Vector3(-Wide * 0.5f + (i + 0.5f) * Wide / along + shift * (j % 2 == 0 ? 1f : -1f), course * (c + 0.5f), -Deep * 0.5f + (j + 0.5f) * Deep / back);
                    at.x = Mathf.Clamp(at.x, -Wide * 0.5f + 0.4f, Wide * 0.5f - 0.4f);
                    var size = new Vector3(Wide / along * Mathf.Lerp(0.92f, 1.1f, U(k)), course * Mathf.Lerp(0.95f, 1.08f, U(k + 100)), Deep / back * Mathf.Lerp(0.9f, 1.08f, U(k + 200)));
                    stones.Box(at, size, Quaternion.Euler((U(k + 300) - 0.5f) * 5f, (U(k + 400) - 0.5f) * 9f, (U(k + 500) - 0.5f) * 5f));
                }
        for (int i = 0; i < 6; i++)
        {
            var at = new Vector3(-Wide * 0.5f + (i % 3 + 0.5f) * Wide / 3f, High + 0.05f, (i < 3 ? -0.5f : 0.5f) * Deep * 0.5f);
            stones.Box(at, new Vector3(Wide / 3f * Mathf.Lerp(0.85f, 0.98f, U(600 + i)), 0.1f, Deep * 0.5f * Mathf.Lerp(0.85f, 0.98f, U(610 + i))), Quaternion.Euler(0f, (U(620 + i) - 0.5f) * 8f, (U(630 + i) - 0.5f) * 3f));
        }
        stones.Turned(new Vector3(0f, High + 0.08f, -Deep * 0.2f), Quaternion.Euler(-3f, 12f, 2f), 6, new[]
        {
            new Vector3(0.36f, 0f, 0.2f), new Vector3(0.38f, 0.5f, 0.22f), new Vector3(0.32f, 1.1f, 0.19f), new Vector3(0.24f, 1.55f, 0.15f), new Vector3(0.1f, 1.72f, 0.08f),
        });

        for (int side = -1; side <= 1; side += 2)
        {
            var foot = new Vector3(side * PostsApart * 0.5f, -0.3f, Deep * 0.5f + 0.5f);
            var rings = new List<Vector3> { new Vector3(0.15f, 0f, 0.15f) };
            float y = 0.6f;
            int band = 0;
            while (y < PostHeight - 0.55f)
            {
                float r = band % 2 == 0 ? 0.15f : 0.115f;
                rings.Add(new Vector3(r, y, r));
                rings.Add(new Vector3(r, y + 0.16f, r));
                y += 0.2f;
                band++;
            }
            rings.Add(new Vector3(0.14f, PostHeight - 0.5f, 0.14f));
            rings.Add(new Vector3(0.2f, PostHeight - 0.38f, 0.17f));
            rings.Add(new Vector3(0.19f, PostHeight - 0.12f, 0.16f));
            rings.Add(new Vector3(0.12f, PostHeight + 0.02f, 0.12f));
            carved.Turned(foot, Quaternion.Euler(0f, side * 8f, 0f), 8, rings);
            var post = new GameObject("Carved post");
            post.transform.SetParent(root.transform, false);
            post.transform.localPosition = foot + Vector3.up * (PostHeight * 0.5f);
            var solid = post.AddComponent<CapsuleCollider>();
            solid.radius = 0.17f;
            solid.height = PostHeight + 0.4f;
        }
        timber.Box(new Vector3(0f, PostHeight - 0.46f, Deep * 0.5f + 0.5f), new Vector3(PostsApart + 0.9f, 0.18f, 0.22f), Quaternion.identity);
        timber.Box(new Vector3(0f, PostHeight - 0.82f, Deep * 0.5f + 0.5f), new Vector3(PostsApart - 0.1f, 0.1f, 0.12f), Quaternion.identity);

        for (int i = 0; i < 14; i++)
        {
            float a = Mathf.Lerp(-60f, 60f, (i + U(700 + i) * 0.6f) / 14f) * Mathf.Deg2Rad;
            float r = Deep * 0.5f + 0.45f + U(710 + i) * 0.7f;
            var at = new Vector3(Mathf.Sin(a) * r * 1.2f, 0.1f, Mathf.Cos(a) * r);
            float size = Mathf.Lerp(0.16f, 0.26f, U(720 + i));
            shells.Turned(at, Quaternion.Euler(90f + (U(730 + i) - 0.5f) * 30f, U(740 + i) * 360f, 0f), 7, new[]
            {
                new Vector3(size * 0.45f, -size, size * 0.4f), new Vector3(size * 0.55f, -size * 0.3f, size * 0.5f), new Vector3(size * 0.35f, size * 0.4f, size * 0.32f), new Vector3(size * 0.05f, size, size * 0.05f),
            });
        }
        for (int i = 0; i < 4; i++)
        {
            float a = Mathf.Lerp(-35f, 35f, (i + 0.5f) / 4f) * Mathf.Deg2Rad;
            float r = Deep * 0.5f + 0.25f + U(750 + i) * 0.25f;
            var at = new Vector3(Mathf.Sin(a) * r * 1.4f, -0.05f, Mathf.Cos(a) * r);
            float tall = Mathf.Lerp(0.3f, 0.5f, U(760 + i));
            carved.Turned(at, Quaternion.Euler((U(770 + i) - 0.5f) * 8f, 180f + (U(780 + i) - 0.5f) * 40f, 0f), 6, new[]
            {
                new Vector3(0.06f, 0f, 0.06f), new Vector3(0.07f, tall * 0.35f, 0.06f), new Vector3(0.05f, tall * 0.45f, 0.05f), new Vector3(0.065f, tall * 0.55f, 0.06f),
                new Vector3(0.05f, tall * 0.68f, 0.05f), new Vector3(0.08f, tall * 0.78f, 0.07f), new Vector3(0.075f, tall * 0.95f, 0.07f), new Vector3(0.04f, tall, 0.04f),
            });
        }
        for (int i = 0; i < 5; i++)
        {
            float a = Mathf.Lerp(-70f, 70f, (i + U(790 + i)) / 5f) * Mathf.Deg2Rad;
            float r = Deep * 0.5f + 1.1f + U(800 + i) * 0.5f;
            stones.Box(new Vector3(Mathf.Sin(a) * r * 1.3f, 0.02f, Mathf.Cos(a) * r), new Vector3(0.22f, 0.12f, 0.17f) * Mathf.Lerp(0.8f, 1.3f, U(810 + i)), Quaternion.Euler((U(820 + i) - 0.5f) * 20f, U(830 + i) * 180f, (U(840 + i) - 0.5f) * 20f));
        }

        var renderers = new List<Renderer>
        {
            Part(root.transform, "Stones", stones.Make("Shrine stones"), stone),
            Part(root.transform, "Beams", timber.Make("Shrine beams"), wood),
            Part(root.transform, "Carvings", carved.Make("Shrine carvings"), bark),
        };
        var shell = new Material(stone) { name = "Shells", hideFlags = HideFlags.DontSave, color = new Color(0.93f, 0.88f, 0.8f) };
        var shellPart = Part(root.transform, "Shells", shells.Make("Shrine shells"), shell);
        shellPart.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        renderers.Add(shellPart);

        var platform = new GameObject("Platform");
        platform.transform.SetParent(root.transform, false);
        platform.transform.localPosition = new Vector3(0f, High * 0.5f, 0f);
        platform.AddComponent<BoxCollider>().size = new Vector3(Wide, High + 0.1f, Deep);
        var standing = new GameObject("Standing stone");
        standing.transform.SetParent(root.transform, false);
        standing.transform.localPosition = new Vector3(0f, High + 0.9f, -Deep * 0.2f);
        standing.AddComponent<BoxCollider>().size = new Vector3(0.7f, 1.8f, 0.42f);

        var lod = root.AddComponent<LODGroup>();
        lod.SetLODs(new[] { new LOD(0.006f, renderers.ToArray()) });
        lod.RecalculateBounds();
        return root;
    }

    static MeshRenderer Part(Transform parent, string name, Mesh mesh, Material material)
    {
        var go = new GameObject(name) { hideFlags = HideFlags.DontSave };
        go.transform.SetParent(parent, false);
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var draw = go.AddComponent<MeshRenderer>();
        draw.sharedMaterial = material;
        return draw;
    }

    static float Unit(int seed, int i)
    {
        unchecked
        {
            uint h = (uint)seed * 0x85EBCA77u ^ (uint)(i + 3) * 0xC2B2AE3Du;
            h ^= h >> 16;
            h *= 0x7FEB352Du;
            h ^= h >> 15;
            return (h & 0xFFFFFF) / 16777216f;
        }
    }
}
