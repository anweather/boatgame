using System.Collections.Generic;
using UnityEngine;

// The test ground's stones as one mesh: each a rough faceted lump (an icosahedron pushed in and out by a fixed hash, flattened, turned and half sunk) or a slab leaning by its tilt; a stone laid by hand (TestStone.laid) paler and weathered, its edges softened in the light, with lichen or moss on most faces that look up and a few that do not, a step's tread (worn) walked pale and bare, a dark one damp and earthy; each face's colour a place in a small palette picture (Colour: a row for wild, laid, mossed and dark stone).
public static class TestGroundStones
{
    public const int Tones = 8, Rows = 4;
    const float LaidLichen = 0.45f, LaidSideLichen = 0.05f, LaidRounding = 0.3f;
    static readonly Color[] StoneTones =
    {
        new(0.42f, 0.4f, 0.36f), new(0.5f, 0.47f, 0.41f), new(0.35f, 0.33f, 0.3f), new(0.56f, 0.53f, 0.42f),
        new(0.46f, 0.42f, 0.35f), new(0.38f, 0.37f, 0.35f), new(0.52f, 0.5f, 0.46f), new(0.44f, 0.41f, 0.32f),
    };
    static readonly Color[] LaidTones =
    {
        new(0.36f, 0.352f, 0.328f), new(0.392f, 0.376f, 0.344f), new(0.32f, 0.312f, 0.296f), new(0.4f, 0.384f, 0.336f),
        new(0.368f, 0.352f, 0.312f), new(0.344f, 0.344f, 0.328f), new(0.416f, 0.4f, 0.368f), new(0.352f, 0.328f, 0.288f),
    };
    static readonly Color[] LichenTones =
    {
        new(0.399f, 0.408f, 0.365f), new(0.425f, 0.425f, 0.391f), new(0.365f, 0.383f, 0.323f), new(0.408f, 0.391f, 0.315f),
        new(0.289f, 0.323f, 0.221f), new(0.323f, 0.348f, 0.255f), new(0.442f, 0.442f, 0.416f), new(0.383f, 0.374f, 0.332f),
    };
    static readonly Color[] DarkTones =
    {
        new(0.22f, 0.212f, 0.19f), new(0.245f, 0.232f, 0.205f), new(0.195f, 0.19f, 0.175f), new(0.25f, 0.235f, 0.2f),
        new(0.226f, 0.215f, 0.185f), new(0.21f, 0.212f, 0.198f), new(0.26f, 0.248f, 0.222f), new(0.214f, 0.198f, 0.17f),
    };

    public static Color Colour(int i, int j)
    {
        var c = j == 0 ? StoneTones[i] : j == 1 ? LaidTones[i] : j == 2 ? LichenTones[i] : DarkTones[i];
        c.a = 0f;
        return c;
    }

    public static Mesh Of(List<TestStone> list)
    {
        var shapes = new Vector3[TestGroundScatter.Shapes + TestGroundScatter.Slabs][];
        for (int s = 0; s < shapes.Length; s++) shapes[s] = s < TestGroundScatter.Shapes ? Lump(s) : Slab(s);
        var into = new TestGroundShape();
        int salt = 0;
        foreach (var st in list)
        {
            salt++;
            var shape = shapes[st.shape];
            var turn = Quaternion.Euler(0f, st.turn, 0f) * Quaternion.Euler(0f, 0f, st.tilt);
            var scale = new Vector3(st.size, st.size * st.flat, st.deep > 0f ? st.deep : st.size * (0.7f + 0.3f * st.tone));
            var foot = st.at + Vector3.down * st.size * st.flat * 0.35f;
            float column = (Mathf.Floor(Mathf.Clamp01(st.tone) * Tones * 0.999f) + 0.5f) / Tones;
            bool slab = st.shape >= TestGroundScatter.Shapes;
            for (int k = 0; k < shape.Length; k += 3)
            {
                var la = turn * Vector3.Scale(shape[k], scale);
                var lb = turn * Vector3.Scale(shape[k + 1], scale);
                var lc = turn * Vector3.Scale(shape[k + 2], scale);
                var face = Vector3.Cross(lb - la, lc - la).normalized;
                int i0 = into.v.Count;
                into.v.Add(foot + la); into.v.Add(foot + lb); into.v.Add(foot + lc);
                if (st.laid && slab)
                {
                    into.n.Add(Rounded(face, turn * shape[k])); into.n.Add(Rounded(face, turn * shape[k + 1])); into.n.Add(Rounded(face, turn * shape[k + 2]));
                }
                else
                {
                    into.n.Add(face); into.n.Add(face); into.n.Add(face);
                }
                var tone = new Vector2(column, 0.5f / Rows);
                if (st.laid)
                {
                    float h = 0.5f + 0.5f * TestGround.Hash(salt, k, 571);
                    bool lichen = face.y > 0.55f ? !st.worn && h < LaidLichen * (st.dark ? 0.5f : 1f) : h < LaidSideLichen;
                    tone = st.worn && face.y > 0.55f ? new Vector2((Mathf.Floor(Mathf.Lerp(0.6f, 1f, st.tone) * Tones * 0.999f) + 0.5f) / Tones, 0.5f / Rows) : lichen ? new Vector2((Mathf.Floor((0.5f + 0.5f * TestGround.Hash(salt, k, 573)) * Tones * 0.999f) + 0.5f) / Tones, 2.5f / Rows) : new Vector2(column, (st.dark ? 3.5f : 1.5f) / Rows);
                }
                into.uv.Add(tone); into.uv.Add(tone); into.uv.Add(tone);
                into.tri.Add(i0); into.tri.Add(i0 + 1); into.tri.Add(i0 + 2);
            }
        }
        return into.Drawn("Test ground stones");
    }

    static Vector3 Rounded(Vector3 face, Vector3 corner) => (face + corner.normalized * LaidRounding).normalized;

    static Vector3[] Lump(int shape)
    {
        float t = (1f + Mathf.Sqrt(5f)) * 0.5f;
        var p = new[]
        {
            new Vector3(-1, t, 0), new Vector3(1, t, 0), new Vector3(-1, -t, 0), new Vector3(1, -t, 0),
            new Vector3(0, -1, t), new Vector3(0, 1, t), new Vector3(0, -1, -t), new Vector3(0, 1, -t),
            new Vector3(t, 0, -1), new Vector3(t, 0, 1), new Vector3(-t, 0, -1), new Vector3(-t, 0, 1),
        };
        int[] f =
        {
            0, 11, 5, 0, 5, 1, 0, 1, 7, 0, 7, 10, 0, 10, 11, 1, 5, 9, 5, 11, 4, 11, 10, 2, 10, 7, 6, 7, 1, 8,
            3, 9, 4, 3, 4, 2, 3, 2, 6, 3, 6, 8, 3, 8, 9, 4, 9, 5, 2, 4, 11, 6, 2, 10, 8, 6, 7, 9, 8, 1,
        };
        for (int i = 0; i < p.Length; i++) p[i] = p[i].normalized * (0.5f + 0.17f * TestGround.Hash(i, shape, 501));
        var tris = new Vector3[f.Length];
        for (int i = 0; i < f.Length; i++) tris[i] = p[f[i]];
        return tris;
    }

    static Vector3[] Slab(int shape)
    {
        var p = new Vector3[8];
        for (int i = 0; i < 8; i++)
        {
            var c = new Vector3((i & 1) == 0 ? -0.5f : 0.5f, (i & 2) == 0 ? -0.5f : 0.5f, (i & 4) == 0 ? -0.5f : 0.5f);
            p[i] = new Vector3(c.x * (0.86f + 0.14f * TestGround.Hash(i, shape, 531)), c.y * (0.8f + 0.2f * TestGround.Hash(i, shape, 533)), c.z * (0.85f + 0.15f * TestGround.Hash(i, shape, 535)));
        }
        int[] f = { 0, 2, 1, 1, 2, 3, 4, 5, 6, 5, 7, 6, 0, 1, 4, 1, 5, 4, 2, 6, 3, 3, 6, 7, 0, 4, 2, 2, 4, 6, 1, 3, 5, 3, 7, 5 };
        var tris = new Vector3[f.Length];
        for (int i = 0; i < f.Length; i++) tris[i] = p[f[i]];
        return tris;
    }
}
