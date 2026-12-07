using System.Numerics;

// A double's digits as Unity's JSON writes them (B173): Grisu2 as RapidJSON 1.1 (under JsonUtility) has it, whose last rounding step reads past its table of ten powers of ten, so the last digit is rounded less than the nearest (0.3f widened writes 0.30000001192092898, not ...896). PastTheTable is what that read gives at the eleventh place, found from Unity's own text (Save/CLAUDE.md); past it any word gives the same digits as none. Digits gives the digits and the power of ten after them.
public static class Grisu
{
    public const ulong PastTheTable = 3571379036UL;
    const ulong HiddenBit = 1UL << 52, SignificandMask = HiddenBit - 1;
    const int ExponentBias = 1075, MinExponent = -ExponentBias;

    static readonly ulong[] Pow10 =
    {
        1UL, 10UL, 100UL, 1000UL, 10000UL, 100000UL, 1000000UL, 10000000UL, 100000000UL, 1000000000UL,
        10000000000UL, 100000000000UL, 1000000000000UL, 10000000000000UL, 100000000000000UL, 1000000000000000UL,
        10000000000000000UL, 100000000000000000UL, 1000000000000000000UL, 10000000000000000000UL,
    };

    static readonly (ulong f, int e)[] Cached = MakeCached();

    readonly struct Fp
    {
        public readonly ulong f;
        public readonly int e;

        public Fp(ulong f, int e)
        {
            this.f = f;
            this.e = e;
        }

        public static Fp Of(double d)
        {
            ulong u = (ulong)System.BitConverter.DoubleToInt64Bits(d);
            int biased = (int)((u >> 52) & 0x7FF);
            ulong significand = u & SignificandMask;
            return biased != 0 ? new Fp(significand + HiddenBit, biased - ExponentBias) : new Fp(significand, MinExponent + 1);
        }

        public static Fp operator -(Fp a, Fp b) => new(a.f - b.f, a.e);

        public static Fp operator *(Fp a, Fp b)
        {
            const ulong M32 = 0xFFFFFFFFUL;
            ulong x = a.f >> 32, y = a.f & M32, z = b.f >> 32, w = b.f & M32;
            ulong xz = x * z, yz = y * z, xw = x * w, yw = y * w;
            ulong tmp = (yw >> 32) + (xw & M32) + (yz & M32);
            tmp += 1UL << 31;
            return new Fp(xz + (xw >> 32) + (yz >> 32) + (tmp >> 32), a.e + b.e + 64);
        }

        public Fp Normalized()
        {
            ulong nf = f;
            int ne = e;
            while ((nf & (1UL << 63)) == 0)
            {
                nf <<= 1;
                ne--;
            }
            return new Fp(nf, ne);
        }

        Fp NormalizedBoundary()
        {
            ulong nf = f;
            int ne = e;
            while ((nf & (HiddenBit << 1)) == 0)
            {
                nf <<= 1;
                ne--;
            }
            return new Fp(nf << 10, ne - 10);
        }

        public void Boundaries(out Fp minus, out Fp plus)
        {
            var pl = new Fp((f << 1) + 1, e - 1).NormalizedBoundary();
            var mi = f == HiddenBit ? new Fp((f << 2) - 1, e - 2) : new Fp((f << 1) - 1, e - 1);
            minus = new Fp(mi.f << (mi.e - pl.e), pl.e);
            plus = pl;
        }
    }

    static (ulong f, int e)[] MakeCached()
    {
        var all = new (ulong, int)[87];
        for (int i = 0; i < all.Length; i++)
        {
            int k = -348 + 8 * i;
            BigInteger num, den;
            int e;
            if (k >= 0)
            {
                var n = BigInteger.Pow(10, k);
                int shift = Bits(n) - 64;
                e = shift;
                num = shift >= 0 ? n : n << -shift;
                den = shift >= 0 ? BigInteger.One << shift : BigInteger.One;
            }
            else
            {
                var d = BigInteger.Pow(10, -k);
                int s = 63 + Bits(d);
                e = -s;
                num = BigInteger.One << s;
                den = d;
            }
            var f = (num * 2 + den) / (den * 2);
            all[i] = ((ulong)f, e);
        }
        return all;
    }

    static int Bits(BigInteger n)
    {
        int bits = 0;
        while (n > ulong.MaxValue)
        {
            n >>= 32;
            bits += 32;
        }
        ulong u = (ulong)n;
        while (u != 0)
        {
            u >>= 1;
            bits++;
        }
        return bits;
    }

    public static (ulong f, int e) CachedPower(int index) => Cached[index];

    static Fp CachedPowerFor(int e, out int k)
    {
        double dk = (-61 - e) * 0.30102999566398114 + 347;
        int kk = (int)dk;
        if (dk - kk > 0.0) kk++;
        int index = (kk >> 3) + 1;
        k = -(-348 + index * 8);
        return new Fp(Cached[index].f, Cached[index].e);
    }

    static ulong Past(int index) => index < 10 ? Pow10[index] : index == 10 ? PastTheTable : 0UL;

    static int DigitCount(uint n)
    {
        if (n < 10) return 1;
        if (n < 100) return 2;
        if (n < 1000) return 3;
        if (n < 10000) return 4;
        if (n < 100000) return 5;
        if (n < 1000000) return 6;
        if (n < 10000000) return 7;
        if (n < 100000000) return 8;
        if (n < 1000000000) return 9;
        return 10;
    }

    static void Round(char[] buffer, int len, ulong delta, ulong rest, ulong tenKappa, ulong wpw)
    {
        while (rest < wpw && delta - rest >= tenKappa && (rest + tenKappa < wpw || wpw - rest > rest + tenKappa - wpw))
        {
            buffer[len - 1]--;
            rest += tenKappa;
        }
    }

    static int Generate(Fp w, Fp mp, ulong delta, char[] buffer, ref int k)
    {
        var one = new Fp(1UL << -mp.e, mp.e);
        var wpw = mp - w;
        uint p1 = (uint)(mp.f >> -one.e);
        ulong p2 = mp.f & (one.f - 1);
        int kappa = DigitCount(p1);
        int len = 0;
        while (kappa > 0)
        {
            uint div = (uint)Pow10[kappa - 1];
            uint d = p1 / div;
            p1 %= div;
            if (d != 0 || len != 0) buffer[len++] = (char)('0' + d);
            kappa--;
            ulong tmp = ((ulong)p1 << -one.e) + p2;
            if (tmp <= delta)
            {
                k += kappa;
                Round(buffer, len, delta, tmp, Pow10[kappa] << -one.e, wpw.f);
                return len;
            }
        }
        for (; ; )
        {
            p2 *= 10;
            delta *= 10;
            char d = (char)(p2 >> -one.e);
            if (d != 0 || len != 0) buffer[len++] = (char)('0' + d);
            p2 &= one.f - 1;
            kappa--;
            if (p2 < delta)
            {
                k += kappa;
                int index = -kappa;
                Round(buffer, len, delta, p2, one.f, wpw.f * Past(index));
                return len;
            }
        }
    }

    public static string Digits(double value, out int k)
    {
        var v = Fp.Of(value);
        v.Boundaries(out var minus, out var plus);
        var c = CachedPowerFor(plus.e, out k);
        var w = v.Normalized() * c;
        var wp = plus * c;
        var wm = minus * c;
        wm = new Fp(wm.f + 1, wm.e);
        wp = new Fp(wp.f - 1, wp.e);
        var buffer = new char[32];
        int len = Generate(w, wp, wp.f - wm.f, buffer, ref k);
        return new string(buffer, 0, len);
    }
}
