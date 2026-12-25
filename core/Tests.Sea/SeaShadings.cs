using System;
using UnityEngine;

// How often a card shades the sea a pixel (#1647): the sea's mesh with its waves (SeaWaves.hlsl's sums) seen by an eye over it, each triangle laid over the picture in the order it is drawn, a pixel shaded once for each triangle that covers one of its samples and is not behind what is drawn already. Shaded counts those; Quads the four pixels a card shades at a time, helpers and all.
public sealed class SeaShadings
{
    static readonly float[] fourX = { 0.375f, 0.875f, 0.125f, 0.625f }, fourY = { 0.125f, 0.375f, 0.625f, 0.875f }, oneX = { 0.5f }, oneY = { 0.5f };

    public readonly int width, height;
    public readonly float[] near;
    public long shaded, quads;
    readonly int samples;

    SeaShadings(int width, int height, int samples)
    {
        (this.width, this.height, this.samples) = (width, height, samples);
        near = new float[width * height * samples];
    }

    public int Covered
    {
        get
        {
            int n = 0;
            for (int p = 0; p < width * height; p++)
                for (int s = 0; s < samples; s++)
                    if (near[p * samples + s] > 0f)
                    {
                        n++;
                        break;
                    }
            return n;
        }
    }

    public float APixel => shaded / (float)Covered;
    public float QuadsAPixel => quads * 4f / Covered;

    public static Vector3[] Waved(Vector3[] flat, SeaWaves w, Func<float, float> spacing)
    {
        var shape = WorldShapes.Of(2000f);
        var at = new Vector3[flat.Length];
        System.Threading.Tasks.Parallel.For(0, flat.Length, v =>
        {
            var x = flat[v];
            float s = spacing(Mathf.Max(Mathf.Abs(x.x), Mathf.Abs(x.z)));
            var p = x;
            for (int i = 0; w != null && i < w.count; i++)
            {
                var wave = w.waves[i];
                float a = wave.a * FarWaves.InMesh(2f * Mathf.PI / wave.k, s);
                if (a <= 0f) continue;
                float f = wave.k * (wave.dir.x * x.x + wave.dir.y * x.z) - w.phase[i], c = Mathf.Cos(f);
                p += new Vector3(wave.q * a * wave.dir.x * c, a * Mathf.Sin(f), wave.q * a * wave.dir.y * c);
            }
            p.y -= shape.Drop(Mathf.Sqrt(p.x * p.x + p.z * p.z), 0f);
            at[v] = p;
        });
        return at;
    }

    public static SeaShadings Of(Vector3[] at, int[] triangles, Vector3 eye, float yaw, float pitch, float fov, int width, int height, int samples = 4)
    {
        var seen = new SeaShadings(width, height, samples);
        float focal = height * 0.5f / Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad);
        float sy = Mathf.Sin(yaw * Mathf.Deg2Rad), cy = Mathf.Cos(yaw * Mathf.Deg2Rad), sp = Mathf.Sin(pitch * Mathf.Deg2Rad), cp = Mathf.Cos(pitch * Mathf.Deg2Rad);
        var onScreen = new Vector3[at.Length];
        for (int v = 0; v < at.Length; v++)
        {
            var d = at[v] - eye;
            float ahead = d.x * sy + d.z * cy, aside = d.x * cy - d.z * sy;
            float depth = ahead * cp - d.y * sp, up = d.y * cp + ahead * sp;
            onScreen[v] = depth < 0.2f ? new Vector3(0f, 0f, -1f) : new Vector3(width * 0.5f + focal * aside / depth, height * 0.5f - focal * up / depth, 1f / depth);
        }
        for (int t = 0; t < triangles.Length; t += 3) seen.Lay(onScreen[triangles[t]], onScreen[triangles[t + 1]], onScreen[triangles[t + 2]]);
        return seen;
    }

    void Lay(Vector3 a, Vector3 b, Vector3 c)
    {
        if (a.z < 0f || b.z < 0f || c.z < 0f) return;
        float left = Mathf.Min(a.x, Mathf.Min(b.x, c.x)), right = Mathf.Max(a.x, Mathf.Max(b.x, c.x)), top = Mathf.Min(a.y, Mathf.Min(b.y, c.y)), bottom = Mathf.Max(a.y, Mathf.Max(b.y, c.y));
        if (right < 0f || left >= width || bottom < 0f || top >= height) return;
        double whole = (double)(b.x - a.x) * (c.y - a.y) - (double)(b.y - a.y) * (c.x - a.x);
        if (whole == 0.0) return;
        int x0 = (int)Mathf.Max(left, 0f) & ~1, x1 = (int)Mathf.Min(right, width - 1), y0 = (int)Mathf.Max(top, 0f) & ~1, y1 = (int)Mathf.Min(bottom, height - 1);
        var sx = samples == 4 ? fourX : oneX;
        var sy = samples == 4 ? fourY : oneY;
        for (int qy = y0; qy <= y1; qy += 2)
            for (int qx = x0; qx <= x1; qx += 2)
            {
                bool any = false;
                for (int k = 0; k < 4; k++)
                {
                    int px = qx + (k & 1), py = qy + (k >> 1);
                    if (px >= width || py >= height) continue;
                    bool here = false;
                    for (int s = 0; s < samples; s++)
                    {
                        double x = px + sx[s], y = py + sy[s];
                        double u = ((b.x - x) * (c.y - y) - (b.y - y) * (c.x - x)) / whole, v = ((c.x - x) * (a.y - y) - (c.y - y) * (a.x - x)) / whole, w = 1.0 - u - v;
                        if (u < 0.0 || v < 0.0 || w < 0.0) continue;
                        float z = (float)(u * a.z + v * b.z + w * c.z);
                        ref float was = ref near[(py * width + px) * samples + s];
                        if (z <= was) continue;
                        was = z;
                        here = true;
                    }
                    if (!here) continue;
                    shaded++;
                    any = true;
                }
                if (any) quads++;
            }
    }
}
