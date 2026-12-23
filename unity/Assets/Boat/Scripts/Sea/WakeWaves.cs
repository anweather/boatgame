using System;
using System.Numerics;
using System.Threading.Tasks;

// The wake's waves as real deep water runs them (#1605), on a square of sea round the view: what a texel keeps is its height and its swing (the height it will have a quarter of a wave later), taken together to frequencies and back, each frequency turned by its own speed, the square root of gravity times its wavenumber, so a step may be any length. Waves fade in Life seconds, and faster in a band at the square's edge, so none leave a line there or come back in at the other side. Plain sums whose numbers the wake's shader is to take (#1606), for looks only (D3).
public class WakeWaves
{
    public const int Side = 512;
    public const float Span = 128f, Gravity = 9.81f, Life = 20f, FadeWide = 16f, FadeRate = 4f;

    const int Block = 32;

    public readonly int side;
    public readonly float texel;
    public readonly float[] height, swing;

    readonly float fadeWide, life;
    readonly float[] cos, sin, turnRe, turnIm, kept, spareA, spareB;
    float turnedFor = -1f;

    public WakeWaves(int side = Side, float span = Span, float life = Life, float fadeWide = FadeWide)
    {
        this.side = side;
        this.life = life;
        this.fadeWide = fadeWide;
        texel = span / side;
        height = new float[side * side];
        swing = new float[side * side];
        spareA = new float[side * side];
        spareB = new float[side * side];
        turnRe = new float[side * side];
        turnIm = new float[side * side];
        kept = new float[side];
        cos = new float[side / 2];
        sin = new float[side / 2];
        for (int i = 0; i < side / 2; i++)
        {
            cos[i] = (float)Math.Cos(2.0 * Math.PI * i / side);
            sin[i] = (float)Math.Sin(2.0 * Math.PI * i / side);
        }
    }

    public static double Speed(double wavenumber) => Math.Sqrt(Gravity * wavenumber);

    public static double Wavenumber(int place, int side, double span) => 2.0 * Math.PI * (place < side / 2 ? place : place - side) / span;

    public static (double re, double im) Turn(double wavenumber, double seconds, double life)
    {
        if (wavenumber <= 0.0) return (0.0, 0.0);
        double left = Math.Exp(-seconds / life), angle = Speed(wavenumber) * seconds;
        return (left * Math.Cos(angle), -left * Math.Sin(angle));
    }

    public static float Kept(float fromEdge, float seconds, float wide = FadeWide)
    {
        if (fromEdge >= wide) return 1f;
        float into = 1f - Math.Max(0f, fromEdge) / wide;
        return (float)Math.Exp(-FadeRate * into * into * seconds);
    }

    public void Moved(int alongX, int alongZ)
    {
        if (alongX == 0 && alongZ == 0) return;
        Shifted(height, alongX, alongZ);
        Shifted(swing, alongX, alongZ);
    }

    void Shifted(float[] field, int alongX, int alongZ)
    {
        Array.Clear(spareA, 0, spareA.Length);
        int from = Math.Max(0, alongX), to = Math.Min(side, side + alongX);
        for (int j = Math.Max(0, -alongZ); j < Math.Min(side, side - alongZ); j++)
            if (to > from) Array.Copy(field, (j + alongZ) * side + from, spareA, j * side + from - alongX, to - from);
        Array.Copy(spareA, field, field.Length);
    }

    public void Step(float seconds)
    {
        if (seconds != turnedFor) SetTurns(seconds);
        Columns(height, swing, false);
        Turned(height, spareA);
        Turned(swing, spareB);
        Columns(spareA, spareB, false);
        Parallel.For(0, side, j =>
        {
            for (int at = j * side; at < (j + 1) * side; at++)
            {
                float a = spareA[at], b = spareB[at];
                spareA[at] = a * turnRe[at] - b * turnIm[at];
                spareB[at] = a * turnIm[at] + b * turnRe[at];
            }
        });
        Columns(spareA, spareB, true);
        Turned(spareA, height);
        Turned(spareB, swing);
        Columns(height, swing, true);
        if (fadeWide > 0f) Faded();
    }

    void SetTurns(float seconds)
    {
        turnedFor = seconds;
        int bits = 0;
        while (1 << bits < side) bits++;
        var wave = new double[side];
        for (int i = 0; i < side; i++)
        {
            int place = 0;
            for (int b = 0; b < bits; b++)
                if ((i & (1 << b)) != 0) place |= 1 << (bits - 1 - b);
            wave[i] = Wavenumber(place, side, texel * (double)side);
            kept[i] = Kept((Math.Min(i, side - 1 - i) + 0.5f) * texel, seconds, fadeWide);
        }
        double share = 1.0 / ((double)side * side);
        Parallel.For(0, side, j =>
        {
            for (int i = 0; i < side; i++)
            {
                var (re, im) = Turn(Math.Sqrt(wave[i] * wave[i] + wave[j] * wave[j]), seconds, life);
                turnRe[j * side + i] = (float)(re * share);
                turnIm[j * side + i] = (float)(im * share);
            }
        });
    }

    void Faded() => Parallel.For(0, side, j =>
    {
        for (int i = 0; i < side; i++)
        {
            float left = kept[i] * kept[j];
            height[j * side + i] *= left;
            swing[j * side + i] *= left;
        }
    });

    void Turned(float[] from, float[] to) => Parallel.For(0, side / Block, tile =>
    {
        for (int left = 0; left < side; left += Block)
            for (int j = tile * Block; j < (tile + 1) * Block; j++)
                for (int i = left; i < left + Block; i++)
                    to[i * side + j] = from[j * side + i];
    });

    void Columns(float[] re, float[] im, bool back) => Parallel.For(0, side / Block, block =>
    {
        int first = block * Block;
        if (back)
            for (int half = 1; half < side; half <<= 1) Stage(re, im, first, half, true);
        else
            for (int half = side / 2; half >= 1; half >>= 1) Stage(re, im, first, half, false);
    });

    void Stage(float[] re, float[] im, int first, int half, bool back)
    {
        int wide = Vector<float>.Count, stride = side / (2 * half);
        for (int start = 0; start < side; start += 2 * half)
            for (int n = 0; n < half; n++)
            {
                var c = new Vector<float>(cos[n * stride]);
                var s = new Vector<float>(back ? sin[n * stride] : -sin[n * stride]);
                int top = (start + n) * side + first, low = top + half * side;
                for (int i = 0; i < Block; i += wide, top += wide, low += wide)
                {
                    Vector<float> ar = new(re, top), ai = new(im, top), br = new(re, low), bi = new(im, low);
                    if (back) (br, bi) = (br * c - bi * s, br * s + bi * c);
                    (ar + br).CopyTo(re, top);
                    (ai + bi).CopyTo(im, top);
                    var dr = ar - br;
                    var di = ai - bi;
                    if (!back) (dr, di) = (dr * c - di * s, dr * s + di * c);
                    dr.CopyTo(re, low);
                    di.CopyTo(im, low);
                }
            }
    }
}
