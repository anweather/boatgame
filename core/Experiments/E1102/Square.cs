using System;

// A tiling square of sea worked out by an inverse FFT, as SmallWaves.compute does on the card: each lattice wave's height
// from a function of its wavenumber, its phase from Seeded; the height, the slopes and the fold (Q a k d d sin f) at one time,
// with a mip chain of the slopes so a far pixel reads what it can see and the rest as roughness.
public sealed class Square
{
    public readonly float size;
    public readonly int n;
    public readonly float[] h, hx, hz, jxx, jxz, jzz;
    public float[][] mipX, mipZ, mipSq;
    public int waves;
    public double slopeVariance;

    Square(float size, int n)
    {
        this.size = size;
        this.n = n;
        h = new float[n * n];
        hx = new float[n * n];
        hz = new float[n * n];
        jxx = new float[n * n];
        jxz = new float[n * n];
        jzz = new float[n * n];
    }

    public static Square Make(float size, int n, Func<double, double, double> height, float q, double time, int seed, int salt)
    {
        var s = new Square(size, n);
        int nn = n * n;
        var fields = new double[6][];
        var imags = new double[6][];
        for (int f = 0; f < 6; f++)
        {
            fields[f] = new double[nn];
            imags[f] = new double[nn];
        }
        double variance = 0.0;
        for (int iz = 0; iz < n; iz++)
            for (int ix = 0; ix < n; ix++)
            {
                int mx = ix < n / 2 ? ix : ix - n, mz = iz < n / 2 ? iz : iz - n;
                if (mx == 0 && mz == 0) continue;
                double kx = 2.0 * Math.PI * mx / size, kz = 2.0 * Math.PI * mz / size, k = Math.Sqrt(kx * kx + kz * kz);
                double a = height(kx, kz);
                if (a <= 0.0) continue;
                s.waves++;
                variance += 0.5 * a * a * k * k;
                double phase = 2.0 * Math.PI * Seeded.Unit(seed, salt + ix, iz, 1102) + Math.Sqrt(9.81 * k) * time;
                double cr = Math.Cos(-phase), ci = Math.Sin(-phase);
                double[] scale = { a, a * kx, a * kz, q * a * kx * kx / k, q * a * kx * kz / k, q * a * kz * kz / k };
                int at = iz * n + ix;
                for (int f = 0; f < 6; f++)
                {
                    fields[f][at] = scale[f] * cr;
                    imags[f][at] = scale[f] * ci;
                }
            }
        s.slopeVariance = variance;
        for (int f = 0; f < 6; f++) Fft2(fields[f], imags[f], n);
        for (int i = 0; i < nn; i++)
        {
            s.h[i] = (float)imags[0][i];
            s.hx[i] = (float)fields[1][i];
            s.hz[i] = (float)fields[2][i];
            s.jxx[i] = (float)imags[3][i];
            s.jxz[i] = (float)imags[4][i];
            s.jzz[i] = (float)imags[5][i];
        }
        s.Mips();
        return s;
    }

    public void Scale(float by)
    {
        for (int i = 0; i < h.Length; i++)
        {
            h[i] *= by;
            hx[i] *= by;
            hz[i] *= by;
            jxx[i] *= by;
            jxz[i] *= by;
            jzz[i] *= by;
        }
        slopeVariance *= by * by;
        Mips();
    }

    void Mips()
    {
        int levels = (int)Math.Round(Math.Log(n, 2)) + 1;
        mipX = new float[levels][];
        mipZ = new float[levels][];
        mipSq = new float[levels][];
        mipX[0] = (float[])hx.Clone();
        mipZ[0] = (float[])hz.Clone();
        mipSq[0] = new float[n * n];
        for (int i = 0; i < n * n; i++) mipSq[0][i] = hx[i] * hx[i] + hz[i] * hz[i];
        for (int l = 1; l < levels; l++)
        {
            int m = n >> l, up = m * 2;
            mipX[l] = new float[m * m];
            mipZ[l] = new float[m * m];
            mipSq[l] = new float[m * m];
            for (int z = 0; z < m; z++)
                for (int x = 0; x < m; x++)
                {
                    int a = 2 * z * up + 2 * x;
                    mipX[l][z * m + x] = 0.25f * (mipX[l - 1][a] + mipX[l - 1][a + 1] + mipX[l - 1][a + up] + mipX[l - 1][a + up + 1]);
                    mipZ[l][z * m + x] = 0.25f * (mipZ[l - 1][a] + mipZ[l - 1][a + 1] + mipZ[l - 1][a + up] + mipZ[l - 1][a + up + 1]);
                    mipSq[l][z * m + x] = 0.25f * (mipSq[l - 1][a] + mipSq[l - 1][a + 1] + mipSq[l - 1][a + up] + mipSq[l - 1][a + up + 1]);
                }
        }
    }

    public float Texel => size / n;

    public (float sx, float sz, float unseen) Slope(double x, double z, double footprint)
    {
        double lod = Math.Max(0.0, Math.Log(Math.Max(footprint, 1e-6) / Texel, 2));
        int l = Math.Min((int)Math.Floor(lod), mipX.Length - 1);
        int l2 = Math.Min(l + 1, mipX.Length - 1);
        float t = (float)Math.Min(1.0, lod - l);
        var (ax, az, asq) = Bilinear(l, x, z);
        var (bx, bz, bsq) = Bilinear(l2, x, z);
        float sx = ax + (bx - ax) * t, sz = az + (bz - az) * t, sq = asq + (bsq - asq) * t;
        return (sx, sz, Math.Max(0f, sq - sx * sx - sz * sz));
    }

    (float, float, float) Bilinear(int l, double x, double z)
    {
        int m = n >> l;
        double u = x / size * m - 0.5, v = z / size * m - 0.5;
        double fu = Math.Floor(u), fv = Math.Floor(v);
        float tu = (float)(u - fu), tv = (float)(v - fv);
        int x0 = Wrap((long)fu, m), z0 = Wrap((long)fv, m), x1 = (x0 + 1) % m, z1 = (z0 + 1) % m;
        float Get(float[] g) => (g[z0 * m + x0] * (1 - tu) + g[z0 * m + x1] * tu) * (1 - tv) + (g[z1 * m + x0] * (1 - tu) + g[z1 * m + x1] * tu) * tv;
        return (Get(mipX[l]), Get(mipZ[l]), Get(mipSq[l]));
    }

    public (float h, float hx, float hz, float jxx, float jxz, float jzz) At(double x, double z)
    {
        double u = x / Texel - 0.5, v = z / Texel - 0.5;
        double fu = Math.Floor(u), fv = Math.Floor(v);
        float tu = (float)(u - fu), tv = (float)(v - fv);
        int x0 = Wrap((long)fu, n), z0 = Wrap((long)fv, n), x1 = (x0 + 1) % n, z1 = (z0 + 1) % n;
        float Get(float[] g) => (g[z0 * n + x0] * (1 - tu) + g[z0 * n + x1] * tu) * (1 - tv) + (g[z1 * n + x0] * (1 - tu) + g[z1 * n + x1] * tu) * tv;
        return (Get(h), Get(hx), Get(hz), Get(jxx), Get(jxz), Get(jzz));
    }

    static int Wrap(long i, int m) => (int)(((i % m) + m) % m);

    static void Fft2(double[] re, double[] im, int n)
    {
        var rr = new double[n];
        var ri = new double[n];
        for (int z = 0; z < n; z++)
        {
            Array.Copy(re, z * n, rr, 0, n);
            Array.Copy(im, z * n, ri, 0, n);
            Fft(rr, ri);
            Array.Copy(rr, 0, re, z * n, n);
            Array.Copy(ri, 0, im, z * n, n);
        }
        for (int x = 0; x < n; x++)
        {
            for (int z = 0; z < n; z++)
            {
                rr[z] = re[z * n + x];
                ri[z] = im[z * n + x];
            }
            Fft(rr, ri);
            for (int z = 0; z < n; z++)
            {
                re[z * n + x] = rr[z];
                im[z * n + x] = ri[z];
            }
        }
    }

    static void Fft(double[] re, double[] im)
    {
        int n = re.Length;
        for (int i = 1, j = 0; i < n; i++)
        {
            int bit = n >> 1;
            for (; (j & bit) != 0; bit >>= 1) j ^= bit;
            j ^= bit;
            if (i < j)
            {
                (re[i], re[j]) = (re[j], re[i]);
                (im[i], im[j]) = (im[j], im[i]);
            }
        }
        for (int len = 2; len <= n; len <<= 1)
        {
            double ang = 2.0 * Math.PI / len;
            double wr = Math.Cos(ang), wi = Math.Sin(ang);
            for (int i = 0; i < n; i += len)
            {
                double cr = 1.0, ci = 0.0;
                for (int j = 0; j < len / 2; j++)
                {
                    int a = i + j, b = i + j + len / 2;
                    double br = re[b] * cr - im[b] * ci, bi = re[b] * ci + im[b] * cr;
                    re[b] = re[a] - br;
                    im[b] = im[a] - bi;
                    re[a] += br;
                    im[a] += bi;
                    double t = cr * wr - ci * wi;
                    ci = cr * wi + ci * wr;
                    cr = t;
                }
            }
        }
    }
}
