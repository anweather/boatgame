using System.Collections.Generic;
using UnityEngine;

// The skin of a cave as a body meets it: bare triangles, nine numbers each, sorted into boxes of air so that only those near are asked. It says how deep a ball is in rock and which way is out, what a line meets, and where the floor is. No body here, and no engine.
public sealed class CaveSkin
{
    public const float Box = 0.6f;

    public readonly float[] all;
    public readonly int many;
    readonly float[] flat, round;
    readonly int[] first, held, stamp;
    readonly float x0, y0, z0;
    readonly int wide, high, deep;
    readonly List<int> near = new();
    readonly List<float> close = new();
    int now;

    public float outX, outY, outZ, hitX, hitY, hitZ;

    public CaveSkin(float[] all)
    {
        this.all = all;
        many = all.Length / 9;
        flat = new float[many * 4];
        round = new float[many * 4];
        stamp = new int[many];
        float ax = float.MaxValue, ay = float.MaxValue, az = float.MaxValue, bx = -float.MaxValue, by = -float.MaxValue, bz = -float.MaxValue;
        for (int i = 0; i < many * 9; i += 3)
        {
            ax = Mathf.Min(ax, all[i]);
            ay = Mathf.Min(ay, all[i + 1]);
            az = Mathf.Min(az, all[i + 2]);
            bx = Mathf.Max(bx, all[i]);
            by = Mathf.Max(by, all[i + 1]);
            bz = Mathf.Max(bz, all[i + 2]);
        }
        if (many == 0) ax = ay = az = bx = by = bz = 0f;
        x0 = ax - Box;
        y0 = ay - Box;
        z0 = az - Box;
        wide = Mathf.FloorToInt((bx - x0) / Box) + 2;
        high = Mathf.FloorToInt((by - y0) / Box) + 2;
        deep = Mathf.FloorToInt((bz - z0) / Box) + 2;
        first = new int[wide * high * deep + 1];
        for (int t = 0; t < many; t++) Faces(t);
        for (int t = 0; t < many; t++) Boxed(t, 1);
        for (int i = 1; i < first.Length; i++) first[i] += first[i - 1];
        held = new int[first[first.Length - 1]];
        for (int t = many - 1; t >= 0; t--) Boxed(t, -1);
    }

    void Faces(int t)
    {
        int i = t * 9;
        float cx = (all[i] + all[i + 3] + all[i + 6]) / 3f, cy = (all[i + 1] + all[i + 4] + all[i + 7]) / 3f, cz = (all[i + 2] + all[i + 5] + all[i + 8]) / 3f, far = 0f;
        for (int e = i; e < i + 9; e += 3) far = Mathf.Max(far, (all[e] - cx) * (all[e] - cx) + (all[e + 1] - cy) * (all[e + 1] - cy) + (all[e + 2] - cz) * (all[e + 2] - cz));
        round[t * 4] = cx;
        round[t * 4 + 1] = cy;
        round[t * 4 + 2] = cz;
        round[t * 4 + 3] = Mathf.Sqrt(far) + 1e-4f;
        float ux = all[i + 3] - all[i], uy = all[i + 4] - all[i + 1], uz = all[i + 5] - all[i + 2], vx = all[i + 6] - all[i], vy = all[i + 7] - all[i + 1], vz = all[i + 8] - all[i + 2];
        float nx = uy * vz - uz * vy, ny = uz * vx - ux * vz, nz = ux * vy - uy * vx, long_ = Mathf.Sqrt(nx * nx + ny * ny + nz * nz);
        if (long_ < 1e-9f) return;
        flat[t * 4] = nx / long_;
        flat[t * 4 + 1] = ny / long_;
        flat[t * 4 + 2] = nz / long_;
        flat[t * 4 + 3] = (nx * all[i] + ny * all[i + 1] + nz * all[i + 2]) / long_;
    }

    void Boxed(int t, int way)
    {
        int o = t * 9;
        int i0 = Mathf.FloorToInt((Mathf.Min(all[o], Mathf.Min(all[o + 3], all[o + 6])) - x0) / Box), i1 = Mathf.FloorToInt((Mathf.Max(all[o], Mathf.Max(all[o + 3], all[o + 6])) - x0) / Box);
        int j0 = Mathf.FloorToInt((Mathf.Min(all[o + 1], Mathf.Min(all[o + 4], all[o + 7])) - y0) / Box), j1 = Mathf.FloorToInt((Mathf.Max(all[o + 1], Mathf.Max(all[o + 4], all[o + 7])) - y0) / Box);
        int k0 = Mathf.FloorToInt((Mathf.Min(all[o + 2], Mathf.Min(all[o + 5], all[o + 8])) - z0) / Box), k1 = Mathf.FloorToInt((Mathf.Max(all[o + 2], Mathf.Max(all[o + 5], all[o + 8])) - z0) / Box);
        for (int i = i0; i <= i1; i++)
            for (int j = j0; j <= j1; j++)
                for (int k = k0; k <= k1; k++)
                {
                    int c = (i * high + j) * deep + k;
                    if (way > 0) first[c]++;
                    else held[--first[c]] = t;
                }
    }

    public int Gathered => now;

    public int Gather(float ax, float ay, float az, float bx, float by, float bz)
    {
        near.Clear();
        close.Clear();
        now++;
        int i0 = Mathf.Max(0, Mathf.FloorToInt((ax - x0) / Box)), i1 = Mathf.Min(wide - 1, Mathf.FloorToInt((bx - x0) / Box));
        int j0 = Mathf.Max(0, Mathf.FloorToInt((ay - y0) / Box)), j1 = Mathf.Min(high - 1, Mathf.FloorToInt((by - y0) / Box));
        int k0 = Mathf.Max(0, Mathf.FloorToInt((az - z0) / Box)), k1 = Mathf.Min(deep - 1, Mathf.FloorToInt((bz - z0) / Box));
        for (int i = i0; i <= i1; i++)
            for (int j = j0; j <= j1; j++)
                for (int k = k0; k <= k1; k++)
                {
                    int c = (i * high + j) * deep + k, to = first[c + 1];
                    for (int h = first[c]; h < to; h++)
                    {
                        int t = held[h];
                        if (stamp[t] == now) continue;
                        stamp[t] = now;
                        float r = round[t * 4 + 3];
                        if (round[t * 4] + r < ax || round[t * 4] - r > bx || round[t * 4 + 2] + r < az || round[t * 4 + 2] - r > bz || round[t * 4 + 1] + r < ay || round[t * 4 + 1] - r > by) continue;
                        near.Add(t);
                        close.Add(round[t * 4]);
                        close.Add(round[t * 4 + 1]);
                        close.Add(round[t * 4 + 2]);
                        close.Add(r);
                    }
                }
        return near.Count;
    }

    public void GatherRound(float x, float y, float z, float r) => Gather(x - r, y - r, z - r, x + r, y + r, z + r);

    float most;

    public float Deep(float x, float y, float z, float r) => Deep(x, y, y, z, r);

    public float Deep(float x, float lo, float hi, float z, float r)
    {
        most = 0f;
        float mid = (lo + hi) * 0.5f, half = (hi - lo) * 0.5f;
        for (int n = 0; n < near.Count; n++)
        {
            int c = n * 4;
            float cx = close[c] - x, cz = close[c + 2] - z, reach = close[c + 3] + r - most, off = cx * cx + cz * cz;
            if (off > reach * reach) continue;
            float cy = Mathf.Max(0f, Mathf.Abs(close[c + 1] - mid) - half);
            if (off + cy * cy > reach * reach) continue;
            int f = near[n] * 4;
            float level = flat[f] * x + flat[f + 2] * z - flat[f + 3], a = level + flat[f + 1] * lo, b = level + flat[f + 1] * hi;
            if (a >= r - most && b >= r - most || a <= most - r && b <= most - r) continue;
            Column(near[n] * 9, f, x, lo, hi, z, r, a, b);
        }
        return most;
    }

    void Column(int t, int f, float x, float lo, float hi, float z, float r, float a, float b)
    {
        if (a * b < 0f)
        {
            float y = lo + (hi - lo) * a / (a - b);
            if (Inside(t, f, x, y, z))
            {
                most = r;
                float side = Mathf.Sqrt(flat[f] * flat[f] + flat[f + 2] * flat[f + 2]);
                outX = side > 0.01f ? flat[f] / side : 0f;
                outY = side > 0.01f ? 0f : 1f;
                outZ = side > 0.01f ? flat[f + 2] / side : 0f;
                return;
            }
        }
        Nearest(t, x, lo, z);
        Nearer(x - hitX, lo - hitY, z - hitZ, r, f);
        if (hi - lo < 1e-5f) return;
        Nearest(t, x, hi, z);
        Nearer(x - hitX, hi - hitY, z - hitZ, r, f);
        for (int e = 0; e < 3; e++)
        {
            int p = t + e * 3, q = t + (e + 1) % 3 * 3;
            float ex = all[q] - all[p], ez = all[q + 2] - all[p + 2], long_ = ex * ex + ez * ez;
            if (long_ < 1e-10f) continue;
            float u = Mathf.Clamp01(((x - all[p]) * ex + (z - all[p + 2]) * ez) / long_), y = all[p + 1] + (all[q + 1] - all[p + 1]) * u;
            if (y <= lo || y >= hi) continue;
            Nearer(x - all[p] - ex * u, 0f, z - all[p + 2] - ez * u, r, f);
        }
    }

    void Nearer(float dx, float dy, float dz, float r, int f)
    {
        float d = Mathf.Sqrt(dx * dx + dy * dy + dz * dz), into = r - d;
        if (into <= most) return;
        most = into;
        outX = d > 1e-5f ? dx / d : flat[f];
        outY = d > 1e-5f ? dy / d : flat[f + 1];
        outZ = d > 1e-5f ? dz / d : flat[f + 2];
    }

    void Nearest(int t, float px, float py, float pz)
    {
        float ax = all[t], ay = all[t + 1], az = all[t + 2], abx = all[t + 3] - ax, aby = all[t + 4] - ay, abz = all[t + 5] - az, acx = all[t + 6] - ax, acy = all[t + 7] - ay, acz = all[t + 8] - az;
        float apx = px - ax, apy = py - ay, apz = pz - az, d1 = abx * apx + aby * apy + abz * apz, d2 = acx * apx + acy * apy + acz * apz, u, v;
        float bpx = apx - abx, bpy = apy - aby, bpz = apz - abz, d3 = abx * bpx + aby * bpy + abz * bpz, d4 = acx * bpx + acy * bpy + acz * bpz;
        float cpx = apx - acx, cpy = apy - acy, cpz = apz - acz, d5 = abx * cpx + aby * cpy + abz * cpz, d6 = acx * cpx + acy * cpy + acz * cpz;
        float va = d3 * d6 - d5 * d4, vb = d5 * d2 - d1 * d6, vc = d1 * d4 - d3 * d2;
        if (d1 <= 0f && d2 <= 0f) u = v = 0f;
        else if (d3 >= 0f && d4 <= d3)
        {
            u = 1f;
            v = 0f;
        }
        else if (vc <= 0f && d1 >= 0f && d3 <= 0f)
        {
            u = d1 / (d1 - d3);
            v = 0f;
        }
        else if (d6 >= 0f && d5 <= d6)
        {
            u = 0f;
            v = 1f;
        }
        else if (vb <= 0f && d2 >= 0f && d6 <= 0f)
        {
            u = 0f;
            v = d2 / (d2 - d6);
        }
        else if (va <= 0f && d4 - d3 >= 0f && d5 - d6 >= 0f)
        {
            v = (d4 - d3) / (d4 - d3 + (d5 - d6));
            u = 1f - v;
        }
        else
        {
            float s = 1f / (va + vb + vc);
            u = vb * s;
            v = vc * s;
        }
        hitX = ax + abx * u + acx * v;
        hitY = ay + aby * u + acy * v;
        hitZ = az + abz * u + acz * v;
    }

    public float Meets(float ax, float ay, float az, float dx, float dy, float dz)
    {
        float best = 1f;
        for (int n = 0; n < near.Count; n++)
        {
            int f = near[n] * 4;
            float a = flat[f] * ax + flat[f + 1] * ay + flat[f + 2] * az - flat[f + 3], d = flat[f] * dx + flat[f + 1] * dy + flat[f + 2] * dz;
            if (a > 0f && a + d * best > 0f || a < 0f && a + d * best < 0f || Mathf.Abs(d) < 1e-9f) continue;
            float k = -a / d;
            if (k < 0f || k >= best) continue;
            if (Inside(near[n] * 9, f, ax + dx * k, ay + dy * k, az + dz * k)) best = k;
        }
        return best;
    }

    public float Floor(float x, float y, float z, float r, float far)
    {
        float best = y - far, least = best;
        for (int n = 0; n < near.Count; n++)
        {
            int c = n * 4;
            float cx = close[c] - x, cz = close[c + 2] - z, reach = close[c + 3] + r;
            if (cx * cx + cz * cz > reach * reach || close[c + 1] + close[c + 3] <= best) continue;
            int f = near[n] * 4;
            float up = flat[f + 1];
            if (Mathf.Abs(up) < 1e-4f) continue;
            int t = near[n] * 9;
            float ax = all[t], az = all[t + 2], ux = all[t + 3] - ax, uz = all[t + 5] - az, vx = all[t + 6] - ax, vz = all[t + 8] - az, area = ux * vz - uz * vx;
            for (int k = 0; k < 5; k++)
            {
                float px = x + (k == 1 ? r : k == 2 ? -r : 0f), pz = z + (k == 3 ? r : k == 4 ? -r : 0f);
                float a = ((px - ax) * vz - (pz - az) * vx) / area, b = ((pz - az) * ux - (px - ax) * uz) / area;
                if (a < -1e-4f || b < -1e-4f || a + b > 1.0001f) continue;
                float at = (flat[f + 3] - flat[f] * px - flat[f + 2] * pz) / up;
                if (at > best && at <= y) best = at;
            }
        }
        return best > least ? best : float.NegativeInfinity;
    }

    bool Inside(int t, int f, float x, float y, float z)
    {
        for (int e = 0; e < 3; e++)
        {
            int a = t + e * 3, b = t + (e + 1) % 3 * 3;
            float ex = all[b] - all[a], ey = all[b + 1] - all[a + 1], ez = all[b + 2] - all[a + 2], px = x - all[a], py = y - all[a + 1], pz = z - all[a + 2];
            if ((ey * pz - ez * py) * flat[f] + (ez * px - ex * pz) * flat[f + 1] + (ex * py - ey * px) * flat[f + 2] < -1e-6f) return false;
        }
        return true;
    }

    public float Free(Vector3 from, Vector3 way, float far)
    {
        float dx = way.x * far, dy = way.y * far, dz = way.z * far;
        Gather(Mathf.Min(from.x, from.x + dx), Mathf.Min(from.y, from.y + dy), Mathf.Min(from.z, from.z + dz), Mathf.Max(from.x, from.x + dx), Mathf.Max(from.y, from.y + dy), Mathf.Max(from.z, from.z + dz));
        return Meets(from.x, from.y, from.z, dx, dy, dz) * far;
    }

    public bool Sees(Vector3 a, Vector3 b)
    {
        var d = b - a;
        float far = d.magnitude;
        return far < 1e-4f || Free(a, d / far, far) > far - 1e-3f;
    }
}
