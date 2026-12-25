// The sums for a boat's real wake (#1605): the wake's square stepped 60 times a second two ways, a kernel of 13 by 13 texels in place of the four neighbours and a transform to frequencies and back (WakeWaves, the sea's own class), each on several sizes of texel, driven by #1172's push and set beside its exact answer; then the square following the boat, its edge's fade against a wake with no edge, ten minutes of sailing, a step three times as long, and heights kept in half precision. Parts: check, lives, ways, edge, long, and again (the first three minutes of long once more, whose fingerprints must be the same); all with none named.
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

static class Program
{
    const double Dt = 1.0 / 60.0, Span = 128.0, Start = -ExactWake.Travel * 0.5 - 5.0, After = 6.0, Life = 1.0 / ExactWake.LightDamp;
    const double PushNow = 0.035, DampNow = ExactWake.Damp;
    static readonly double[] Speeds = { 1.5, 4.0, 7.0 };
    static readonly StringBuilder said = new();
    static string folder;

    static void Say(string format, params object[] with)
    {
        string line = string.Format(CultureInfo.InvariantCulture, format, with);
        said.AppendLine(line);
        Console.WriteLine(line);
    }

    static float[] Row(int n, double texel, double at, double sigma, double corner)
    {
        var row = new float[n];
        double span = n * texel;
        for (int i = 0; i < n; i++)
        {
            double d = i * texel + corner - at;
            d -= Math.Round(d / span) * span;
            row[i] = (float)Math.Exp(-0.5 * d * d / (sigma * sigma));
        }
        return row;
    }

    static readonly double High = 1.0 / (2.0 * Math.PI * ExactWake.HullLong * ExactWake.HullWide);

    static void Push(float[] height, int n, double texel, double x, double y, double cornerX, double cornerY, double much)
    {
        float[] along = Row(n, texel, x, ExactWake.HullLong, cornerX), across = Row(n, texel, y, ExactWake.HullWide, cornerY);
        for (int j = 0; j < n; j++)
        {
            float a = (float)(much * High) * across[j];
            if (a < 1e-12f) continue;
            for (int i = 0; i < n; i++) height[j * n + i] += a * along[i];
        }
    }

    static Complex[] Joined(float[] height, float[] swing) => height.Select((h, i) => new Complex(h, swing[i])).ToArray();

    static (Complex[] moving, Complex[] stopped) Turned(int n, double speed)
    {
        var w = new WakeWaves(n, (float)Span, (float)Life, 0f);
        int steps = (int)Math.Round(ExactWake.Travel / speed / Dt);
        for (int s = 0; s < steps; s++)
        {
            Push(w.height, n, w.texel, Start + speed * (s + 0.5) * Dt, 0, 0, 0, Dt);
            w.Step((float)Dt);
        }
        var moving = Joined(w.height, w.swing);
        for (int s = 0; s < (int)Math.Round(After / Dt); s++)
        {
            Push(w.height, n, w.texel, Start + ExactWake.Travel, 0, 0, 0, Dt);
            w.Step((float)Dt);
        }
        return (moving, Joined(w.height, w.swing));
    }

    static (Complex[] moving, Complex[] stopped) Kerneled(int n, double speed, double[,] weights, double damp = ExactWake.LightDamp)
    {
        var held = (double[,])weights.Clone();
        held[0, 0] += damp * damp;
        var w = new KernelWake(n, Span, held);
        int steps = (int)Math.Round(ExactWake.Travel / speed / Dt);
        float[] body = new float[n * n], was = new float[n * n], change = new float[n * n];
        Complex[] moving = null;
        int all = steps + (int)Math.Round(After / Dt);
        for (int s = 0; s < all; s++)
        {
            if (s <= steps + 1)
            {
                Array.Clear(body, 0, body.Length);
                Push(body, n, w.Texel, Start + speed * Math.Min(s + 0.5, steps) * Dt, 0, 0, 0, Dt);
                for (int i = 0; i < body.Length; i++) change[i] = body[i] - was[i] + (float)(damp * Dt) * body[i];
                (body, was) = (was, body);
            }
            w.Step(change, damp, Dt);
            if (s == steps - 1) moving = WithSwing(w, weights, damp, was);
        }
        return (moving, WithSwing(w, weights, damp, was));
    }

    static Complex[] WithSwing(KernelWake w, double[,] weights, double damp, float[] pushed)
    {
        int n = w.N;
        var square = new ExactWake(n, Span);
        var h = w.Now.Select(v => new Complex(v, 0)).ToArray();
        var u = w.Now.Select((v, i) => new Complex((v - w.Was[i]) / Dt + damp * 0.5 * (v + w.Was[i]) - pushed[i] / Dt, 0)).ToArray();
        square.Fft2(u, false);
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                double kx = WakeWaves.Wavenumber(i, n, Span), ky = WakeWaves.Wavenumber(j, n, Span);
                double turn = Math.Sqrt(Math.Max(KernelWake.Symbol(weights, w.Texel, kx, ky), 0.0));
                u[j * n + i] *= turn > 1e-6 ? 1.0 / (turn * n * (double)n) : 0.0;
            }
        square.Fft2(u, true);
        for (int i = 0; i < h.Length; i++) h[i] = new Complex(h[i].Real, u[i].Real);
        return h;
    }

    static Complex[] Level(Complex[] z)
    {
        var mean = z.Aggregate(Complex.Zero, (a, b) => a + b) / z.Length;
        return z.Select(v => v - mean).ToArray();
    }

    static Complex[] Exact(ExactWake sq, double speed, double after = 0.0, double life = Life, double travel = ExactWake.Travel, double from = Start, bool real = true)
    {
        var z = sq.Field(speed, real, after, 1.0 / life, travel, from);
        for (int i = 0; i < z.Length; i++) z[i] /= sq.Span * sq.Span;
        return Level(z);
    }

    static Complex[] Coarser(Complex[] z, int from, int to)
    {
        int by = from / to;
        var o = new Complex[to * to];
        for (int j = 0; j < to; j++)
            for (int i = 0; i < to; i++) o[j * to + i] = z[j * by * from + i * by];
        return o;
    }

    static double Across(ExactWake sq, Complex[] z, double boat)
    {
        var sum = Complex.Zero;
        int first = sq.At(boat - 40.0), count = (int)(32.0 / sq.Texel), beside = (int)Math.Round(40.0 / sq.Texel);
        Complex Middle(int i)
        {
            var s = Complex.Zero;
            for (int j = -beside; j <= beside; j++) s += z[(j + sq.N) % sq.N * sq.N + (first + i) % sq.N];
            return s;
        }
        for (int i = 0; i < count; i++) sum += Complex.Conjugate(Middle(i)) * Middle(i + 1);
        return 2.0 * Math.PI * sq.Texel / Math.Abs(sum.Phase);
    }

    static double Rms(ExactWake sq, Func<int, double> of, double x0, double x1, double y)
    {
        double s = 0.0;
        int count = 0;
        for (double b = -y; b <= y; b += sq.Texel)
            for (double a = x0; a <= x1; a += sq.Texel)
            {
                double v = of(sq.At(b) * sq.N + sq.At(a));
                s += v * v;
                count++;
            }
        return Math.Sqrt(s / count);
    }

    static double Slope(ExactWake sq, Complex[] z, int at)
    {
        int n = sq.N, i = at % n, j = at / n;
        double dx = z[j * n + (i + 1) % n].Real - z[j * n + (i + n - 1) % n].Real, dy = z[(j + 1) % n * n + i].Real - z[(j + n - 1) % n * n + i].Real;
        return Math.Sqrt(dx * dx + dy * dy) / (2.0 * sq.Texel);
    }

    static void Picture(ExactWake sq, Complex[] z, string name, double full)
    {
        const int Size = 512;
        using var f = new BinaryWriter(File.Create(Path.Combine(folder, name + ".bmp")));
        f.Write((byte)'B'); f.Write((byte)'M'); f.Write(54 + 1024 + Size * Size); f.Write(0); f.Write(54 + 1024);
        f.Write(40); f.Write(Size); f.Write(Size); f.Write((short)1); f.Write((short)8); f.Write(0); f.Write(Size * Size); f.Write(2835); f.Write(2835); f.Write(256); f.Write(0);
        for (int c = 0; c < 256; c++) { f.Write((byte)c); f.Write((byte)c); f.Write((byte)c); f.Write((byte)0); }
        for (int j = 0; j < Size; j++)
            for (int i = 0; i < Size; i++)
                f.Write((byte)Math.Clamp(128.0 + 127.0 * z[sq.At((j - Size / 2) * Span / Size) * sq.N + sq.At((i - Size / 2) * Span / Size)].Real / full, 0.0, 255.0));
    }

    static double Full(Complex[] z)
    {
        var v = z.Select(c => Math.Abs(c.Real)).ToArray();
        Array.Sort(v);
        return v[(int)(v.Length * 0.995)];
    }

    static void Check()
    {
        const int N = 512;
        const double V = 4.0;
        double boat = Start + ExactWake.Travel;
        var sq = new ExactWake(N, Span);
        var exact = Exact(sq, V, 0.0, 1.0 / DampNow, ExactWake.Travel, Start, false);
        double one = 1.0 / (sq.Texel * sq.Texel);
        double[,] four = new double[KernelWake.Reach + 1, KernelWake.Reach + 1], row = new double[KernelWake.Reach + 1, KernelWake.Reach + 1];
        four[0, 0] = 4.0 * one;
        four[0, 1] = four[1, 0] = -one;
        double share = 1.0;
        for (int a = 1; a <= KernelWake.Reach; a++)
        {
            share *= (KernelWake.Reach + 1.0 - a) / (KernelWake.Reach + a);
            double w = (a % 2 == 1 ? 2.0 : -2.0) * share / (a * a) * one;
            row[0, a] = row[a, 0] = -w;
            row[0, 0] += 4.0 * w;
        }
        Say("THE KERNEL'S STEPS CHECKED on today's wake (every wave at 1 m/s, today's damping) at {0} m/s, texel {1} m, against #1172's exact answer for it:", V, sq.Texel);
        foreach (var (name, weights) in new[] { ("the four neighbours", four), ("a 13 texel cross, exact for all but the shortest waves", row) })
        {
            var stepped = Level(Kerneled(N, V, weights, DampNow).moving);
            Say("  {0}: {1:0.0}% off; arms {2:0.0} degrees, exact {3:0.0}", name,
                100 * Rms(sq, i => stepped[i].Real - exact[i].Real, boat - 40, boat - 8, 25) / Rms(sq, i => exact[i].Real, boat - 40, boat - 8, 25), sq.Arms(stepped, boat).angle, sq.Arms(exact, boat).angle);
        }
        Say("");
    }

    static void Lives()
    {
        Say("HOW LONG A WAVE LIVES, from the exact answer (texel 0.25 m): the arms (degrees) and what is left 6 s after the boat stops.");
        var sq = new ExactWake(512, Span);
        double boat = Start + ExactWake.Travel;
        foreach (double life in new[] { 10.0, 12.0, 15.0, 20.0 })
            foreach (double v in new[] { 4.0, 7.0 })
            {
                Complex[] a = Exact(sq, v, 0.0, life), b = Exact(sq, v, After, life);
                Say("  {0:0} s, {1:0} m/s: arms {2:0.0}, left {3:0}%", life, v, sq.Arms(a, boat).angle, 100 * Rms(sq, i => b[i].Real, boat - 40, boat + 15, 25) / Rms(sq, i => a[i].Real, boat - 40, boat + 15, 25));
            }
        Say("");
    }

    static void Ways()
    {
        const int Fine = 1024;
        double boat = Start + ExactWake.Travel;
        Say("THE KERNEL'S OWN SPEEDS (m/s): what a 13 by 13 kernel gives the wave that must keep up with the boat. In deep water that wave runs at the boat's speed.");
        Say("{0,-26}{1,10}{2,12}{3,12}{4,12} {5}", "kernel", "texel (m)", "1.4 m wave", "10.2 m wave", "31.4 m wave", "  the kernel's sum s over every wave");
        var kernels = new (string name, int n, double[,] w)[]
        {
            ("Tessendorf's", 1024, KernelWake.Tessendorf(Span / 1024)), ("nearest", 1024, KernelWake.Nearest(Span / 1024, 0.1, 6.0)),
            ("nearest", 512, KernelWake.Nearest(Span / 512, 0.1, 6.0)), ("nearest", 256, KernelWake.Nearest(Span / 256, 0.1, 4.0)),
            ("Tessendorf's", 256, KernelWake.Tessendorf(Span / 256)), ("nearest", 128, KernelWake.Nearest(Span / 128, 0.1, 2.0)),
        };
        foreach (var (name, n, w) in kernels)
        {
            double Runs(double speed)
            {
                double k = ExactWake.G / (speed * speed);
                return k * Span / n > Math.PI ? double.NaN : Math.Sqrt(Math.Max(0, KernelWake.Symbol(w, Span / n, k, 0))) / k;
            }
            var (least, most) = KernelWake.Bounds(w, Span / n);
            Say("{0,-26}{1,10:0.000}{2,12:0.00}{3,12:0.00}{4,12:0.00}   s dt^2 {5:0.0000} (stable under 4), least s {6:0.000} (under 0 a wave grows by itself)", name, Span / n, Runs(1.5), Runs(4), Runs(7), most * Dt * Dt, least);
        }
        Say("");
        Say("BOTH WAYS AGAINST THE EXACT ANSWER: the boat 90 m along the square, waves living {0:0} s, no fade at the edge.", Life);
        Say("  arms: #1172's measure (degrees); across: the length of the waves across the track, 8 to 40 m behind, the heights summed over 40 m to each side so the arms' slanting crests cancel (m; water's own is 2 pi v^2 / g);");
        Say("  off: the difference from the exact heights, 8 to 40 m behind and 25 m to each side, as a share of the exact wake there; after 6 s: the heights left 6 s after the boat stops, 40 m behind to 15 m ahead, as a share of those as she stopped, and how far off the exact they are.");
        Say("{0,-6}{1,-30}{2,8}{3,10}{4,10}{5,12}{6,10}", "m/s", "way", "arms", "across", "off", "after 6 s", "off then");
        foreach (double v in Speeds)
        {
            var fine = new ExactWake(Fine, Span);
            Complex[] exact = Exact(fine, v), later = Exact(fine, v, After);
            double full = Full(exact), fullLater = Full(later);
            void Row(string name, string file, int n, Complex[] moving, Complex[] stopped)
            {
                var sq = new ExactWake(n, Span);
                Complex[] e = Coarser(exact, Fine, n), l = Coarser(later, Fine, n);
                moving = Level(moving);
                stopped = Level(stopped);
                var (arms, rows) = sq.Arms(moving, boat);
                double off = Rms(sq, i => moving[i].Real - e[i].Real, boat - 40, boat - 8, 25) / Rms(sq, i => e[i].Real, boat - 40, boat - 8, 25);
                double left = Rms(sq, i => stopped[i].Real, boat - 40, boat + 15, 25) / Rms(sq, i => moving[i].Real, boat - 40, boat + 15, 25);
                double offThen = Rms(sq, i => stopped[i].Real - l[i].Real, boat - 40, boat + 15, 25) / Rms(sq, i => l[i].Real, boat - 40, boat + 15, 25);
                Say("{0,-6:0.0}{1,-30}{2,8}{3,10}{4,9:0.0}%{5,11:0}%{6,9:0.0}%", v, name, rows >= 16 ? arms.ToString("0.0", CultureInfo.InvariantCulture) : "none", rows >= 16 ? Across(sq, moving, boat).ToString("0.0", CultureInfo.InvariantCulture) : "-", 100 * off, 100 * left, 100 * offThen);
                if (file == null) return;
                Picture(sq, moving, string.Format(CultureInfo.InvariantCulture, "{0}-{1:0.0}", file, v), full);
                Picture(sq, stopped, string.Format(CultureInfo.InvariantCulture, "{0}-{1:0.0}-stopped", file, v), fullLater);
            }
            Say("{0,-6:0.0}{1,-30}{2,8}{3,10:0.0}", v, "water's own", "19.5", 2 * Math.PI * v * v / ExactWake.G);
            Row("exact (#1172)", "exact", Fine, exact, later);
            foreach (int n in new[] { 1024, 512, 256 })
            {
                if (v < 2.0 && n != WakeWaves.Side) continue;
                var (moving, stopped) = Turned(n, v);
                Row(string.Format(CultureInfo.InvariantCulture, "transform, texel {0:0.000} m", Span / n), n == 1024 ? null : "transform" + n, n, moving, stopped);
            }
            foreach (var (name, n, w) in kernels)
            {
                if (v < 2.0 && n != 512) continue;
                var (moving, stopped) = Kerneled(n, v, w);
                Row(string.Format(CultureInfo.InvariantCulture, "kernel {0}, {1:0.000} m", name, Span / n), name == "nearest" ? "kernel" + n : null, n, moving, stopped);
            }
        }
        Say("");
        Say("HOW STEEP, beside today's wake: slopes 8 to 40 m behind, 25 m to each side (the sea's shader draws the wake's slope only), by the trial's hull as a body one thick, both at today's push of {0} m.", PushNow);
        foreach (double v in Speeds)
        {
            var sq = new ExactWake(512, Span);
            double much = PushNow / Dt / High;
            Complex[] now = Exact(sq, v, 0.0, 1.0 / DampNow, ExactWake.Travel, Start, false), real = Exact(sq, v);
            double a = much * Rms(sq, i => Slope(sq, now, i), boat - 40, boat - 8, 25), b = much * Rms(sq, i => Slope(sq, real, i), boat - 40, boat - 8, 25);
            Say("  {0:0.0} m/s: today rms {1:0.0000}, real rms {2:0.0000} (heights rms {3:0.000} m); as steep as today at a push of {4:0.0000} m", v, a, b, much * Rms(sq, i => real[i].Real, boat - 40, boat - 8, 25), PushNow * a / b);
        }
        Say("");
    }

    static void Rounded(float[] field)
    {
        for (int i = 0; i < field.Length; i++) field[i] = (float)(Half)field[i];
    }

    class Follower
    {
        public readonly WakeWaves waves;
        public double cornerX, cornerY;
        readonly bool half;

        public Follower(int n, float life, float fade, bool half = false)
        {
            waves = new WakeWaves(n, (float)Span, life, fade);
            cornerX = cornerY = -Span / 2;
            this.half = half;
        }

        public void Go(double x, double y, double seconds, double much = 1.0)
        {
            double t = waves.texel;
            int mx = (int)Math.Round((x - Span / 2 - cornerX) / t), my = (int)Math.Round((y - Span / 2 - cornerY) / t);
            waves.Moved(mx, my);
            cornerX += mx * t;
            cornerY += my * t;
            Push(waves.height, waves.side, t, x, y, cornerX, cornerY, much * seconds);
            waves.Step((float)seconds);
            if (!half) return;
            Rounded(waves.height);
            Rounded(waves.swing);
        }
    }

    static void EdgeOf()
    {
        const double Seconds = 25.0, V = 7.0;
        const int N = 512;
        Say("THE EDGE: the square follows the boat at 7 m/s for {0:0} s (her wake reaches the edge, 64 m behind, in 9 s), beside the exact wake on a square four times as wide.", Seconds);
        Say("  off: the difference from the wake with no edge, as a share of it, within 40 m of the boat, 6 m or more from the hull; at the edge: the heights in the row of texels at the edge behind her, as a share of the wake with no edge there; in the band's middle, the same; ahead: the heights over the last 20 m before the edge ahead of her, as a share of the wake's 8 to 40 m behind, and what the wake with no edge has there; slope ahead: the same two for the slope, which is all the sea's shader draws.");
        Say("{0,-46}{1,8}{2,14}{3,16}{4,12}{5,12}{6,8}{7,10}{8,14}{9,10}", "", "off", "at the edge", "band's middle", "ahead", "no edge", "arms", "across", "slope ahead", "no edge");
        double end = V * Seconds;
        var runs = new (string name, float fade, float life, double step, bool half)[]
        {
            ("no fade", 0f, 20f, Dt, false), ("fade 8 m", 8f, 20f, Dt, false), ("fade 12 m", 12f, 20f, Dt, false), ("fade 16 m", 16f, 20f, Dt, false), ("fade 24 m", 24f, 20f, Dt, false),
            ("fade 16 m, waves living 10 s", 16f, 10f, Dt, false), ("fade 16 m, a step three times as long", 16f, 20f, 3 * Dt, false), ("fade 16 m, kept in half precision", 16f, 20f, Dt, true),
        };
        var wide = new ExactWake(2048, 512.0);
        var free = runs.Select(r => r.life).Distinct().ToDictionary(life => life, life => Exact(wide, V, 0.0, life, end, -end));
        foreach (var (name, fade, life, step, half) in runs)
        {
            var exact = free[life];
            if (name == runs[0].name) Say("{0,-46}{1,8}{2,14}{3,16}{4,12}{5,12}{6,8:0.0}{7,10:0.0}", "the exact wake with no edge", "", "", "", "", "", wide.Arms(exact, 0).angle, Across(wide, exact, 0));
            var f = new Follower(N, life, fade, half);
            int steps = (int)Math.Round(Seconds / step);
            f.cornerX -= end;
            for (int s = 0; s < steps; s++) f.Go(-end + V * (s + 0.5) * step, 0, step);
            double At(double x, double y)
            {
                int i = (int)Math.Round((x - f.cornerX) / f.waves.texel), j = (int)Math.Round((y - f.cornerY) / f.waves.texel);
                return f.waves.height[j * N + i];
            }
            double Free(double x, double y) => exact[wide.At(y) * wide.N + wide.At(x)].Real;
            double Over(Func<double, double, double> of, double x0, double x1, double y)
            {
                double s = 0;
                int count = 0;
                for (double b = -y; b <= y; b += 0.25)
                    for (double a = x0; a <= x1; a += 0.25)
                    {
                        if (Math.Abs(a) < 6 && Math.Abs(b) < 6) continue;
                        s += of(a, b) * of(a, b);
                        count++;
                    }
                return Math.Sqrt(s / count);
            }
            Func<double, double, double> Steep(Func<double, double, double> of) => (x, y) =>
            {
                double a = of(x + 0.25, y) - of(x - 0.25, y), b = of(x, y + 0.25) - of(x, y - 0.25);
                return Math.Sqrt(a * a + b * b) * 2.0;
            };
            double behind = f.cornerX;
            var here = new ExactWake(N, Span);
            var centred = new Complex[N * N];
            for (int j = 0; j < N; j++)
                for (int i = 0; i < N; i++)
                    centred[here.At(j * here.Texel + f.cornerY) * N + here.At(i * here.Texel + f.cornerX)] = new Complex(f.waves.height[j * N + i], f.waves.swing[j * N + i]);
            Say("{0,-46}{1,7:0.0}%{2,13:0.0}%{3,15:0.0}%{4,11:0.00}%{5,11:0.00}%{6,8:0.0}{7,10:0.0}{8,13:0.00}%{9,9:0.00}%", name,
                100 * Over((x, y) => At(x, y) - Free(x, y), -40, 40, 40) / Over(Free, -40, 40, 40),
                100 * Over(At, behind, behind + 0.1, 40) / Over(Free, behind, behind + 0.1, 40),
                100 * Over(At, behind + 7, behind + 9, 40) / Over(Free, behind + 7, behind + 9, 40),
                100 * Over(At, 43, 63, 40) / Over(Free, -40, -8, 25),
                100 * Over(Free, 43, 63, 40) / Over(Free, -40, -8, 25), here.Arms(centred, 0).angle, Across(here, centred, 0),
                100 * Over(Steep(At), 43, 62, 40) / Over(Steep(Free), -40, -8, 25), 100 * Over(Steep(Free), 43, 62, 40) / Over(Steep(Free), -40, -8, 25));
        }
        Say("");
    }

    static string Print(float[] a, float[] b)
    {
        ulong h = 14695981039346656037UL;
        foreach (var field in new[] { a, b })
            foreach (float v in field) h = (h ^ (uint)BitConverter.SingleToInt32Bits(v)) * 1099511628211UL;
        return h.ToString("x16");
    }

    static void Sailing(int minutes)
    {
        const int N = 512;
        Say("{3} MINUTES at 60 steps a second, the square following a boat that turns, slows, stops and runs on, up to 7 m/s; {0} texels, fade {1} m, waves living {2} s: the highest and the rms height in the square at each minute's end (the trial's push), and its highest in the row of texels round the edge; last, a fingerprint of every height and swing.", N, WakeWaves.FadeWide, WakeWaves.Life, minutes);
        var lines = new string[2][];
        Parallel.For(0, 2, run =>
        {
            var f = new Follower(N, WakeWaves.Life, WakeWaves.FadeWide, run == 1);
            double x = 0, y = 0;
            lines[run] = new string[minutes];
            double most = 0;
            for (int s = 0; s < minutes * 3600; s++)
            {
                double t = s * Dt, speed = 7.0 * Math.Clamp(0.5 + Math.Sin(t * 0.11), 0.0, 1.0), way = 1.6 * Math.Sin(t * 0.07) + 0.9 * Math.Sin(t * 0.023);
                x += speed * Math.Cos(way) * Dt;
                y += speed * Math.Sin(way) * Dt;
                f.Go(x, y, Dt);
                if (s % 60 == 0) most = Math.Max(most, f.waves.height.Max(Math.Abs));
                if (s % 3600 != 3599) continue;
                double rms = Math.Sqrt(f.waves.height.Sum(h => (double)h * h) / (N * N)), edge = 0;
                for (int i = 0; i < N; i++)
                    foreach (int at in new[] { i, (N - 1) * N + i, i * N, i * N + N - 1 }) edge = Math.Max(edge, Math.Abs(f.waves.height[at]));
                lines[run][s / 3600] = string.Format(CultureInfo.InvariantCulture, "  minute {0,2}: most {1:0.0000}  rms {2:0.000000}  edge {3:0.0000000}  {4}", s / 3600 + 1, most, rms, edge, Print(f.waves.height, f.waves.swing));
                most = 0;
            }
        });
        Say(" in whole precision:");
        foreach (var l in lines[0]) Say("{0}", l);
        Say(" in half precision:");
        foreach (var l in lines[1]) Say("{0}", l);
        Say("");
    }

    static int Main(string[] args)
    {
        folder = args.Length > 0 ? args[0] : ".";
        Directory.CreateDirectory(folder);
        foreach (var (name, part) in new (string, Action)[] { ("check", Check), ("lives", Lives), ("ways", Ways), ("edge", EdgeOf), ("long", () => Sailing(10)), ("again", () => Sailing(3)) })
        {
            if (args.Length > 1 && !args.Skip(1).Contains(name)) continue;
            part();
            File.WriteAllText(Path.Combine(folder, "measure-" + name + ".txt"), said.ToString());
            said.Clear();
        }
        return 0;
    }
}
