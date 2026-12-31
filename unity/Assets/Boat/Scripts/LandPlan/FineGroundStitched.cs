using System.Collections.Generic;
using UnityEngine;

// How the fine ground's skin meets its edge and a cell of another fineness: at the skin's edge it has corners only where the island's grid has them, so that no slit shows there (#1804), and between two finenesses the finer one's corners lie on the wider one's line.
public sealed partial class FineGround
{
    int StrideTo(int i, int j, int own) => i < 0 || j < 0 || i > n - 2 || j > n - 2 || !Holds(i, j) ? k : Mathf.Max(own, Every(j * n + i));

    int[] Stitched()
    {
        var t = new List<int>(tris.Length);
        foreach (int cell in Sorted())
        {
            int i = cell % n, j = cell / n, e = Every(cell), far = k - e;
            int At(int a, int b) => index[(long)(j * k + b) * side + i * k + a];
            int down = StrideTo(i, j - 1, e), up = StrideTo(i, j + 1, e), left = StrideTo(i - 1, j, e), right = StrideTo(i + 1, j, e);
            bool plain = k == e || down == e && up == e && left == e && right == e;
            int from = plain ? 0 : e, to = plain ? k : far;
            for (int b = from; b < to; b += e)
                for (int a = from; a < to; a += e)
                {
                    int p = At(a, b), q = At(a + e, b), r = At(a, b + e), d = At(a + e, b + e);
                    bool level = AlongTheBank(verts, p, q, r, d);
                    t.AddRange(new[] { p, r, level ? d : q, level ? p : q, level ? d : r, level ? q : d });
                }
            if (plain) continue;
            Strip(t, e, down, x => At(x, 0), x => At(x, e), false);
            Strip(t, e, up, x => At(x, k), x => At(x, far), true);
            Strip(t, e, left, x => At(0, x), x => At(e, x), true);
            Strip(t, e, right, x => At(k, x), x => At(far, x), false);
        }
        return t.ToArray();
    }

    void Strip(List<int> t, int e, int stride, System.Func<int, int> rim, System.Func<int, int> inner, bool turned)
    {
        int o = 0, w = e;
        while (o < k || w < k - e)
        {
            bool alongTheRim = w >= k - e || o < k && o + stride * 0.5f <= w + e * 0.5f;
            int a = rim(o), b = inner(w), c = alongTheRim ? rim(o + stride) : inner(w + e);
            t.Add(a);
            t.Add(turned ? c : b);
            t.Add(turned ? b : c);
            if (alongTheRim) o += stride;
            else w += e;
        }
    }

    void Joined(Vector3[] v)
    {
        foreach (int cell in wider.Keys)
        {
            int i = cell % n, j = cell / n, every = wider[cell];
            void Side(int ni, int nj, int x, int z, int dx, int dz)
            {
                if (ni < 0 || nj < 0 || !Holds(ni, nj) || Every(nj * n + ni) >= every) return;
                long At(int t) => (long)(j * k + z + dz * t) * side + (i * k + x + dx * t);
                for (int a = 0; a < k; a += every)
                {
                    float from = v[index[At(a)]].y, to = v[index[At(a + every)]].y;
                    for (int t = 1; t < every; t++)
                        if (index.TryGetValue(At(a + t), out int id)) v[id] = new Vector3(v[id].x, Mathf.Lerp(from, to, t / (float)every), v[id].z);
                }
            }
            Side(i - 1, j, 0, 0, 0, 1);
            Side(i + 1, j, k, 0, 0, 1);
            Side(i, j - 1, 0, 0, 1, 0);
            Side(i, j + 1, 0, k, 1, 0);
        }
    }
}
