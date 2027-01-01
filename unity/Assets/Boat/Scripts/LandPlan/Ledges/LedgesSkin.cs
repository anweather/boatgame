// The skin of broken ledges (699): the rock's own sums asked on a grid, only where its face runs, and one corner laid in each cell the face goes through, so that a worn edge stays round and a crack stays a crack. What lies deep under the ground is left out. Each corner is told how light its block is, how mossy it may be, how deep it lies in a crack or under a lip, and how much sky it sees; and how high it lies in the beds.
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public sealed class LedgesSkin
{
    const int Brick = 8;

    public readonly List<Vector3> verts = new(), normals = new();
    public readonly List<Color> told = new();
    public readonly List<Vector2> beds = new();
    public readonly List<int> tris = new();
    public readonly float cell;
    readonly LedgesRock rock;
    readonly Func<Vector2, float> ground;

    LedgesSkin(LedgesRock rock, float cell, Func<Vector2, float> ground) => (this.rock, this.cell, this.ground) = (rock, cell, ground);

    sealed class Part
    {
        public readonly List<Vector3> at = new(), normal = new();
        public readonly List<Color> told = new();
        public readonly List<Vector2> bed = new();
        public readonly List<int> tris = new();
    }

    public static LedgesSkin Of(LedgesRock rock, Vector3 low, Vector3 high, float cell, Func<Vector2, float> ground, Func<Vector3, bool> wanted)
    {
        var made = new LedgesSkin(rock, cell, ground);
        float wide = Brick * cell;
        int nx = Mathf.CeilToInt((high.x - low.x) / wide), ny = Mathf.CeilToInt((high.y - low.y) / wide), nz = Mathf.CeilToInt((high.z - low.z) / wide);
        var parts = new Part[nx * nz];
        Parallel.For(0, nx * nz, column =>
        {
            int i = column % nx, k = column / nx;
            var part = new Part();
            for (int j = 0; j < ny; j++)
            {
                var from = low + new Vector3(i, j, k) * wide;
                var middle = from + Vector3.one * (wide * 0.5f);
                if (!wanted(middle)) continue;
                if (middle.y + wide < ground(new Vector2(middle.x, middle.z)) - 2.5f) continue;
                float d = rock.Plain(middle);
                if (Mathf.Abs(d) > wide * 0.87f + 0.3f && d < 0.99f) continue;
                made.Bricked(part, from);
            }
            parts[column] = part;
        });
        foreach (var part in parts) made.Joined(part);
        return made;
    }

    public void Takes(LedgesSkin other)
    {
        int first = verts.Count;
        verts.AddRange(other.verts);
        normals.AddRange(other.normals);
        told.AddRange(other.told);
        beds.AddRange(other.beds);
        foreach (int t in other.tris) tris.Add(first + t);
    }

    void Bricked(Part to, Vector3 from)
    {
        const int N = Brick + 2;
        var d = new float[N * N * N];
        bool any = false, none = false;
        for (int n = 0; n < d.Length; n++)
        {
            d[n] = rock.In(from + new Vector3(n % N, n / N % N, n / (N * N)) * cell);
            any |= d[n] < 0f;
            none |= d[n] >= 0f;
        }
        if (!any || !none) return;
        const int M = N - 1;
        var corner = new int[M * M * M];
        for (int n = 0; n < corner.Length; n++) corner[n] = Laid(to, d, N, from, n % M, n / M % M, n / (M * M));
        int C(int i, int j, int k) => corner[(k * (N - 1) + j) * (N - 1) + i];
        float D(int i, int j, int k) => d[(k * N + j) * N + i];
        for (int n = 0; n < corner.Length; n++)
        {
            int i = n % M, j = n / M % M, k = n / (M * M);
            bool here = D(i, j, k) < 0f;
            if (i < Brick && j > 0 && k > 0 && here != D(i + 1, j, k) < 0f) Quad(to, C(i, j - 1, k - 1), C(i, j, k - 1), C(i, j, k), C(i, j - 1, k), here);
            if (j < Brick && i > 0 && k > 0 && here != D(i, j + 1, k) < 0f) Quad(to, C(i - 1, j, k - 1), C(i - 1, j, k), C(i, j, k), C(i, j, k - 1), here);
            if (k < Brick && i > 0 && j > 0 && here != D(i, j, k + 1) < 0f) Quad(to, C(i - 1, j - 1, k), C(i, j - 1, k), C(i, j, k), C(i - 1, j, k), here);
        }
    }

    int Laid(Part to, float[] d, int n, Vector3 from, int i, int j, int k)
    {
        var sum = Vector3.zero;
        int many = 0;
        for (int e = 0; e < 12; e++)
        {
            int axis = e / 4, u = e & 1, v = (e >> 1) & 1;
            int ax = axis == 0 ? 0 : u, ay = axis == 1 ? 0 : axis == 0 ? u : v, az = axis == 2 ? 0 : v;
            int bx = ax + (axis == 0 ? 1 : 0), by = ay + (axis == 1 ? 1 : 0), bz = az + (axis == 2 ? 1 : 0);
            float a = d[((k + az) * n + j + ay) * n + i + ax], b = d[((k + bz) * n + j + by) * n + i + bx];
            if (a < 0f == b < 0f) continue;
            float t = a / (a - b);
            sum += Vector3.Lerp(new Vector3(ax, ay, az), new Vector3(bx, by, bz), t);
            many++;
        }
        if (many == 0) return -1;
        var at = from + (new Vector3(i, j, k) + sum / many) * cell;
        float s = cell * 0.55f;
        var way = new Vector3(rock.In(at + Vector3.right * s) - rock.In(at - Vector3.right * s), rock.In(at + Vector3.up * s) - rock.In(at - Vector3.up * s), rock.In(at + Vector3.forward * s) - rock.In(at - Vector3.forward * s));
        way = way.sqrMagnitude > 1e-12f ? way.normalized : Vector3.up;
        at -= way * Mathf.Clamp(rock.In(at), -0.3f * cell, 0.3f * cell);
        to.at.Add(at);
        to.normal.Add(way);
        to.told.Add(new Color(0f, 0f, 0f, 0f));
        to.bed.Add(Vector2.zero);
        return to.at.Count - 1;
    }

    static void Quad(Part to, int a, int b, int c, int d, bool turned)
    {
        if (a < 0 || b < 0 || c < 0 || d < 0) return;
        if ((to.at[a] - to.at[c]).sqrMagnitude > (to.at[b] - to.at[d]).sqrMagnitude) (a, b, c, d) = (b, c, d, a);
        if (turned) (b, d) = (d, b);
        to.tris.Add(a);
        to.tris.Add(c);
        to.tris.Add(b);
        to.tris.Add(a);
        to.tris.Add(d);
        to.tris.Add(c);
    }

    void Joined(Part part)
    {
        var to = new int[part.at.Count];
        for (int i = 0; i < to.Length; i++) to[i] = -1;
        for (int t = 0; t + 2 < part.tris.Count; t += 3)
        {
            bool seen = false;
            for (int c = 0; c < 3; c++)
            {
                var p = part.at[part.tris[t + c]];
                seen |= p.y > ground(new Vector2(p.x, p.z)) - 0.12f;
            }
            if (!seen) continue;
            for (int c = 0; c < 3; c++)
            {
                int v = part.tris[t + c];
                if (to[v] < 0)
                {
                    to[v] = verts.Count;
                    verts.Add(part.at[v]);
                    normals.Add(part.normal[v]);
                    told.Add(part.told[v]);
                    beds.Add(part.bed[v]);
                }
                tris.Add(to[v]);
            }
        }
    }

    static readonly Vector3[] Ways = Upward();

    static Vector3[] Upward()
    {
        var to = new List<Vector3>();
        for (int ring = 0; ring < 3; ring++)
        {
            int many = ring == 0 ? 7 : ring == 1 ? 5 : 3;
            float up = ring == 0 ? 0.25f : ring == 1 ? 0.62f : 0.93f, out_ = Mathf.Sqrt(1f - up * up);
            for (int k = 0; k < many; k++) to.Add(new Vector3(Mathf.Cos((k + 0.3f * ring) * 2f * Mathf.PI / many) * out_, up, Mathf.Sin((k + 0.3f * ring) * 2f * Mathf.PI / many) * out_));
        }
        return to.ToArray();
    }

    public float Sky(Vector3 at, Vector3 normal)
    {
        float seen = 0f, all = 0f;
        foreach (var way in Ways)
        {
            float faces = Vector3.Dot(way, normal) * 0.6f + 0.4f;
            if (faces <= 0f) continue;
            all += faces;
            float open = 1f, gone = 0.25f;
            var from = at + normal * 0.12f;
            while (gone < 9f && open > 0f)
            {
                var p = from + way * gone;
                float d = Mathf.Min(rock.Plain(p), p.y - ground(new Vector2(p.x, p.z)) + 0.1f);
                open = Mathf.Min(open, Mathf.Clamp01(0.5f + 4f * d / gone));
                if (d < -0.04f) open = 0f;
                gone += Mathf.Max(d * 0.9f, 0.22f);
            }
            seen += faces * open;
        }
        return seen / Mathf.Max(all, 1e-4f);
    }

    public LedgesSkin Lighted()
    {
        var sky = new Color[verts.Count];
        var lies = new Vector2[verts.Count];
        Parallel.For(0, verts.Count, i =>
        {
            Vector3 at = verts[i], n = normals[i];
            var seen = rock.Seen(at - n * 0.06f);
            float near = Mathf.Clamp01(rock.Plain(at + n * 0.16f) / 0.13f), mid = Mathf.Clamp01(rock.Plain(at + n * 0.5f) / 0.42f), g = at.y - ground(new Vector2(at.x, at.z));
            sky[i] = new Color(seen.tone, Mathf.Clamp01(1.1f - g / 7f), Mathf.Sqrt(near) * (0.35f + 0.65f * mid), Sky(at, n));
            lies[i] = new Vector2(seen.bed, g);
        });
        for (int i = 0; i < verts.Count; i++)
        {
            told[i] = sky[i];
            beds[i] = lies[i];
        }
        return this;
    }
}
