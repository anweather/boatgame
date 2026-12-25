using System;
using System.IO;
using System.IO.Compression;
using System.Threading.Tasks;

// A picture of the sea without Unity: the drawn waves (the 64 Gerstner sums, as SeaWaves.hlsl) on a grid laid from the eye
// over the water, rasterised, each pixel lit by an overcast gale's sky through Schlick's Fresnel over the water's body, its
// normal from the drawn waves' slopes and the squares' (the small waves' first square and, when given, the trial square),
// what a pixel can't see of them lit as roughness, foam where the surface folds; and a PNG writer.
public sealed class SeaView
{
    public string name;
    public float eyeUp, pitch, heading, fov = 70f;
    public int width = 960, height = 540;
}

public static class Picture
{
    public const float FoldsUnder = 0.46f;

    sealed class Wave
    {
        public float dx, dz, k, a, q, phase;
    }

    public static float[] Render(SeaWaves sea, double time, SeaView view, Square small, float smallRough, Square mid, float hs)
    {
        sea.Advance(time);
        var waves = new Wave[sea.drawn];
        for (int i = 0; i < sea.drawn; i++)
        {
            var w = sea.waves[i];
            waves[i] = new Wave { dx = w.dir.x, dz = w.dir.y, k = w.k, a = w.a, q = w.q, phase = sea.phase[i] };
        }
        int W = view.width, H = view.height;
        double eyeH = SurfaceAt(waves, 0, 0).y + view.eyeUp;
        double ps = view.pitch * Math.PI / 180, hd = view.heading * Math.PI / 180;
        var f = new V(Math.Cos(ps) * Math.Cos(hd), Math.Sin(ps), Math.Cos(ps) * Math.Sin(hd));
        var r = new V(-Math.Sin(hd), 0, Math.Cos(hd));
        var u = Cross(r, f);
        double tx = Math.Tan(view.fov * Math.PI / 360), ty = tx * H / W;
        var eye = new V(0, eyeH, 0);

        int gw = W * 2, gh = H * 2, nw = 481, far = gw * gh, all = far + nw * nw;
        const double nearStep = 0.25;
        var gx0 = new float[all];
        var gz0 = new float[all];
        var sxs = new float[all];
        var sys = new float[all];
        var sws = new float[all];
        var att = new float[all * 4];
        void Put(int at, double x0, double z0)
        {
            var p = SurfaceAt(waves, x0, z0);
            gx0[at] = (float)x0;
            gz0[at] = (float)z0;
            var rel = p.pos - eye;
            double cz = Dot(rel, f);
            if (cz < 0.05)
            {
                sws[at] = -1;
                return;
            }
            sxs[at] = (float)((Dot(rel, r) / cz / tx * 0.5 + 0.5) * W);
            sys[at] = (float)((0.5 - Dot(rel, u) / cz / ty * 0.5) * H);
            sws[at] = (float)cz;
            att[at * 4] = p.gx;
            att[at * 4 + 1] = p.gz;
            att[at * 4 + 2] = p.det;
            att[at * 4 + 3] = (float)p.y;
        }
        Parallel.For(0, gh, j =>
        {
            for (int i = 0; i < gw; i++)
            {
                double sy = 1.15 - j / (double)(gh - 1) * 3.4, sx = (i / (double)(gw - 1) * 2 - 1) * 1.15;
                var d = Norm(f + r * (sx * tx) + u * (sy * ty));
                double dist = d.y < -1e-4 ? Math.Min(eyeH / -d.y, 1400.0) : 1400.0;
                Put(j * gw + i, d.x * dist, d.z * dist);
            }
        });
        Parallel.For(0, nw, j =>
        {
            for (int i = 0; i < nw; i++) Put(far + j * nw + i, (i - nw / 2) * nearStep, (j - nw / 2) * nearStep);
        });

        var depth = new float[W * H];
        var px = new float[W * H * 7];
        for (int i = 0; i < depth.Length; i++) depth[i] = float.MaxValue;
        for (int j = 0; j < gh - 1; j++)
            for (int i = 0; i < gw - 1; i++)
            {
                int a = j * gw + i, b = a + 1, c = a + gw, d = c + 1;
                Tri(a, b, c);
                Tri(b, d, c);
            }
        for (int j = 0; j < nw - 1; j++)
            for (int i = 0; i < nw - 1; i++)
            {
                int a = far + j * nw + i, b = a + 1, c = a + nw, d = c + 1;
                Tri(a, b, c);
                Tri(b, d, c);
            }

        void Tri(int a, int b, int c)
        {
            if (sws[a] <= 0 || sws[b] <= 0 || sws[c] <= 0) return;
            float ax = sxs[a], ay = sys[a], bx = sxs[b], by = sys[b], cx = sxs[c], cy = sys[c];
            float area = (bx - ax) * (cy - ay) - (by - ay) * (cx - ax);
            if (Math.Abs(area) < 1e-9f) return;
            int minX = Math.Max(0, (int)Math.Floor(Math.Min(ax, Math.Min(bx, cx)))), maxX = Math.Min(W - 1, (int)Math.Ceiling(Math.Max(ax, Math.Max(bx, cx))));
            int minY = Math.Max(0, (int)Math.Floor(Math.Min(ay, Math.Min(by, cy)))), maxY = Math.Min(H - 1, (int)Math.Ceiling(Math.Max(ay, Math.Max(by, cy))));
            if (maxX - minX > W || maxY - minY > H) return;
            float ia = 1f / sws[a], ib = 1f / sws[b], ic = 1f / sws[c];
            for (int y = minY; y <= maxY; y++)
                for (int x = minX; x <= maxX; x++)
                {
                    float qx = x + 0.5f, qy = y + 0.5f;
                    float w0 = ((bx - qx) * (cy - qy) - (by - qy) * (cx - qx)) / area;
                    float w1 = ((cx - qx) * (ay - qy) - (cy - qy) * (ax - qx)) / area;
                    float w2 = 1f - w0 - w1;
                    if (w0 < -1e-5f || w1 < -1e-5f || w2 < -1e-5f) continue;
                    float iw = w0 * ia + w1 * ib + w2 * ic;
                    float z = 1f / iw;
                    int pi = y * W + x;
                    if (z >= depth[pi]) continue;
                    depth[pi] = z;
                    float pa = w0 * ia * z, pb = w1 * ib * z, pc = w2 * ic * z;
                    px[pi * 7] = pa * gx0[a] + pb * gx0[b] + pc * gx0[c];
                    px[pi * 7 + 1] = pa * gz0[a] + pb * gz0[b] + pc * gz0[c];
                    for (int t = 0; t < 4; t++) px[pi * 7 + 2 + t] = pa * att[a * 4 + t] + pb * att[b * 4 + t] + pc * att[c * 4 + t];
                }
        }

        var rgb = new float[W * H * 3];
        double pixel = 2 * tx / W;
        Parallel.For(0, H, y =>
        {
            for (int x = 0; x < W; x++)
            {
                int pi = y * W + x;
                double sx = ((x + 0.5) / W * 2 - 1), sy = 1 - (y + 0.5) / H * 2;
                var d = Norm(f + r * (sx * tx) + u * (sy * ty));
                V col;
                if (depth[pi] == float.MaxValue)
                {
                    col = Sky(d);
                }
                else
                {
                    double x0 = px[pi * 7], z0 = px[pi * 7 + 1];
                    double gx = px[pi * 7 + 2], gz = px[pi * 7 + 3], det = px[pi * 7 + 4], hgt = px[pi * 7 + 5];
                    double dist = depth[pi] / Math.Max(Dot(d, f), 0.2);
                    double graze = Math.Max(Math.Abs(d.y), 0.125);
                    double foot = dist * pixel / Math.Sqrt(graze);
                    double rough = smallRough;
                    var (ssx, ssz, sun) = small.Slope(x0, z0, foot);
                    gx += ssx;
                    gz += ssz;
                    rough += sun;
                    if (mid != null)
                    {
                        var (mx, mz, mun) = mid.Slope(x0, z0, foot);
                        gx += mx;
                        gz += mz;
                        rough += mun;
                        var m = mid.At(x0, z0);
                        double jx = 1 - m.jxx, jxz = -m.jxz, jz = 1 - m.jzz;
                        det += jx * jz - jxz * jxz - 1;
                    }
                    var n = Norm(new V(-gx, 1, -gz));
                    var v = d * -1;
                    double cos = Math.Max(Dot(n, v), 0.0);
                    var refl = d - n * (2 * Dot(d, n));
                    if (refl.y < 0.02) refl = Norm(new V(refl.x, 0.02, refl.z));
                    double fres = 0.02 + 0.98 * Math.Pow(1 - cos, 5) / (1 + 6 * rough);
                    var body = new V(0.012, 0.045, 0.055) + new V(0.02, 0.075, 0.07) * Math.Clamp(hgt / Math.Max(hs, 0.1) + 0.3, 0, 1.2) * Math.Max(0, Dot(n, Norm(new V(f.x, 0, f.z))) + 0.3);
                    col = body * (1 - fres) + Sky(refl) * fres;
                    double foam = Smooth(FoldsUnder, FoldsUnder - 0.3, det);
                    col = col * (1 - foam * 0.85) + new V(0.78, 0.82, 0.84) * (foam * 0.85);
                    double fog = 1 - Math.Exp(-dist / 1100);
                    col = col * (1 - fog) + Sky(new V(d.x, 0.01, d.z)) * fog;
                }
                rgb[pi * 3] = (float)col.x;
                rgb[pi * 3 + 1] = (float)col.y;
                rgb[pi * 3 + 2] = (float)col.z;
            }
        });
        return rgb;
    }

    static double Smooth(double from, double to, double x)
    {
        double t = Math.Clamp((x - from) / (to - from), 0, 1);
        return t * t * (3 - 2 * t);
    }

    static V Sky(V d)
    {
        double t = Math.Pow(Math.Clamp(d.y, 0, 1), 0.45);
        var horizon = new V(0.56, 0.6, 0.63);
        var zenith = new V(0.24, 0.27, 0.31);
        var lit = Math.Max(0, Dot(Norm(d), Norm(new V(-0.5, 0.35, 0.6))));
        return horizon * (1 - t) + zenith * t + new V(0.1, 0.1, 0.1) * Math.Pow(lit, 6);
    }

    public struct Surface
    {
        public V pos;
        public double y;
        public float gx, gz, det;
    }

    static Surface SurfaceAt(Wave[] waves, double x0, double z0)
    {
        double h = 0, ox = 0, oz = 0, hx = 0, hz = 0, jxx = 1, jxz = 0, jzz = 1;
        foreach (var w in waves)
        {
            double fph = w.k * (w.dx * x0 + w.dz * z0) - w.phase;
            double c = Math.Cos(fph), s = Math.Sin(fph), ak = w.a * w.k;
            h += w.a * s;
            ox += w.q * w.a * w.dx * c;
            oz += w.q * w.a * w.dz * c;
            hx += ak * w.dx * c;
            hz += ak * w.dz * c;
            double fold = w.q * ak * s;
            jxx -= fold * w.dx * w.dx;
            jxz -= fold * w.dx * w.dz;
            jzz -= fold * w.dz * w.dz;
        }
        double det = jxx * jzz - jxz * jxz;
        double sd = Math.Max(det, 0.05);
        double gx = (jzz * hx - jxz * hz) / sd, gz = (jxx * hz - jxz * hx) / sd;
        return new Surface { pos = new V(x0 + ox, h, z0 + oz), y = h, gx = (float)gx, gz = (float)gz, det = (float)det };
    }

    public static void Png(string path, float[] rgb, int w, int h)
    {
        var raw = new byte[(w * 3 + 1) * h];
        for (int y = 0; y < h; y++)
        {
            raw[y * (w * 3 + 1)] = 0;
            for (int x = 0; x < w * 3; x++)
            {
                double v = Math.Clamp(rgb[y * w * 3 + x], 0f, 1f);
                raw[y * (w * 3 + 1) + 1 + x] = (byte)Math.Round(255 * Math.Pow(v, 1 / 2.2));
            }
        }
        using var ms = new MemoryStream();
        using (var z = new ZLibStream(ms, CompressionLevel.Optimal, true)) z.Write(raw, 0, raw.Length);
        using var fs = File.Create(path);
        fs.Write(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 });
        var ihdr = new byte[13];
        Be(ihdr, 0, (uint)w);
        Be(ihdr, 4, (uint)h);
        ihdr[8] = 8;
        ihdr[9] = 2;
        Chunk(fs, "IHDR", ihdr);
        Chunk(fs, "IDAT", ms.ToArray());
        Chunk(fs, "IEND", new byte[0]);
    }

    public static float[] Beside(float[] a, float[] b, int w, int h, int gap = 8)
    {
        int ow = w * 2 + gap;
        var o = new float[ow * h * 3];
        for (int i = 0; i < o.Length; i++) o[i] = 1f;
        for (int y = 0; y < h; y++)
        {
            Array.Copy(a, y * w * 3, o, y * ow * 3, w * 3);
            Array.Copy(b, y * w * 3, o, (y * ow + w + gap) * 3, w * 3);
        }
        return o;
    }

    static void Be(byte[] b, int at, uint v)
    {
        b[at] = (byte)(v >> 24);
        b[at + 1] = (byte)(v >> 16);
        b[at + 2] = (byte)(v >> 8);
        b[at + 3] = (byte)v;
    }

    static void Chunk(Stream s, string type, byte[] data)
    {
        var len = new byte[4];
        Be(len, 0, (uint)data.Length);
        s.Write(len);
        var td = new byte[4 + data.Length];
        for (int i = 0; i < 4; i++) td[i] = (byte)type[i];
        Array.Copy(data, 0, td, 4, data.Length);
        s.Write(td);
        var crc = new byte[4];
        Be(crc, 0, Crc(td));
        s.Write(crc);
    }

    static uint Crc(byte[] d)
    {
        uint c = 0xffffffff;
        foreach (byte b in d)
        {
            c ^= b;
            for (int k = 0; k < 8; k++) c = (c & 1) != 0 ? 0xedb88320 ^ (c >> 1) : c >> 1;
        }
        return c ^ 0xffffffff;
    }

    public struct V
    {
        public double x, y, z;

        public V(double x, double y, double z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }

        public static V operator +(V a, V b) => new V(a.x + b.x, a.y + b.y, a.z + b.z);

        public static V operator -(V a, V b) => new V(a.x - b.x, a.y - b.y, a.z - b.z);

        public static V operator *(V a, double s) => new V(a.x * s, a.y * s, a.z * s);
    }

    static double Dot(V a, V b) => a.x * b.x + a.y * b.y + a.z * b.z;

    static V Cross(V a, V b) => new V(a.y * b.z - a.z * b.y, a.z * b.x - a.x * b.z, a.x * b.y - a.y * b.x);

    static V Norm(V a)
    {
        double l = Math.Sqrt(Dot(a, a));
        return l > 1e-12 ? a * (1 / l) : a;
    }
}
