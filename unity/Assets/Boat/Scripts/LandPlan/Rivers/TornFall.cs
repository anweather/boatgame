// The water of a river's fall (-torn-falls, 597, 612, 620) as it tears: one sheet that comes over the lip bent and with thin sides, and is a row of curtains unlike each other (620), heavy, thin and nearly none, each drifting and lasting in its own way, with ropes in them; a ledge of the rock kicks it out. Each corner knows the seconds a drop has fallen to it, how much water hangs there, how fast that changes to the side, how brown with peat the river is, how high it still is and how far inside the fall's side it lies. Then the puffs of mist over the place it strikes. One sheet and never two over each other, for that is what a fall costs. Read by TornFall.hlsl. Plain sums, the same on every machine.
using System.Collections.Generic;
using UnityEngine;

public static class TornFall
{
    public const int Rows = 22, Before = 2, AcrossLeast = 14, AcrossMost = 140, CurtainsMost = 9, PuffsMost = 16;
    public const float Water = 0f, Mist = 2f, Splash = 4f, Speed = 1.25f, Gravity = 9.81f, WholeHalf = 2.2f, Narrow = 0.8f, PeatStep = 128f, LedgesFrom = 2.2f, Column = 0.11f, Beyond = 0.45f, Blends = 0.42f, Upstream = 0.45f, WetEnough = 0.5f;

    readonly struct Ledge
    {
        readonly float from, to, kick, soft;
        public readonly float down;

        public Ledge(float down, float from, float to, float kick) => (this.down, this.from, this.to, this.kick, soft) = (down, from, to, kick, Mathf.Min(0.9f, 0.4f * (to - from)));

        public float Past(float across, float fallen) => fallen <= down ? 0f : RiverNoise.Ease(from - soft, from + soft, across) * RiverNoise.Ease(to + soft, to - soft, across);

        public float Kicks(float across, float fallen, float since, ref float struck)
        {
            float past = Past(across, fallen);
            struck = Mathf.Max(struck, past * Mathf.Exp(-(fallen - down) / 1.6f));
            return past <= 0f ? 0f : past * kick * since * 0.55f;
        }
    }

    readonly struct Rope
    {
        public readonly float across, wide, to, from, until, keeps;
        public readonly int own;

        public Rope(float across, float wide, float to, float from, float until, float keeps, int own) => (this.across, this.wide, this.to, this.from, this.until, this.keeps, this.own) = (across, wide, to, from, until, keeps, own);

        public float Hangs(float x, float t)
        {
            float off = x - Mathf.Lerp(across, to, RiverNoise.Ease(from, until, t)) - (0.05f + 0.16f * t) * RiverNoise.Along(own, t * 3.7f), r = wide * (0.8f + 0.55f * t);
            return Mathf.Exp(-off * off / (r * r)) * Mathf.Lerp(1f, keeps, t);
        }
    }

    public static float Power(RiverFall fall) => Mathf.Clamp01(0.3f * fall.half / WholeHalf + 0.7f * fall.half / WholeHalf * Mathf.Clamp01(fall.High / 3f));

    public static float Great(RiverFall fall) => RiverNoise.Ease(0.75f, 1.4f, fall.half / 5f + fall.High / 14f);

    public static float Boils(float churned) => churned * Mathf.Sqrt(churned) * churned;

    public static bool PastTheLip(RiverLand land, Vector2 p, float least, float most, float deepest)
    {
        foreach (var fall in land.EveryFall)
        {
            var off = p - fall.at;
            float across = off.y * fall.way.x - off.x * fall.way.y, ahead = Vector2.Dot(off, fall.way) - fall.Bow(across), aside = Mathf.Abs(across);
            if (ahead < -1f || ahead > 2.5f || aside > fall.half * 1.8f + 0.5f) continue;
            if (most - least > 0.35f || least > fall.top - 0.4f * fall.High && (ahead > -0.35f || deepest > 0.4f * fall.High)) return true;
        }
        return false;
    }

    static Ledge[] LedgesOf(RiverFall fall, int seed)
    {
        var all = new Ledge[fall.High < LedgesFrom ? 0 : fall.High < 5f ? 1 : 2];
        for (int k = 0; k < all.Length; k++)
        {
            float middle = (RiverNoise.Hash(seed, k, 82) - 0.5f) * 1.2f * fall.half, wide = fall.half * Mathf.Lerp(0.3f, 0.6f, RiverNoise.Hash(seed, k, 83));
            all[k] = new Ledge(fall.High * Mathf.Lerp(0.34f, 0.62f, (k + RiverNoise.Hash(seed, k, 81)) / all.Length), middle - wide, middle + wide, Mathf.Lerp(0.7f, 1.3f, RiverNoise.Hash(seed, k, 84)));
        }
        return all;
    }

    public static float RopesApart(float high) => 0.42f + 0.4f * Mathf.Sqrt(high * 0.2039f);

    static float From(RiverFall fall, int seed)
    {
        float from = fall.half + 0.37f * (seed & 63), apart = RopesApart(fall.High);
        return fall.half < Narrow ? apart * (1 + (seed & 63)) : from;
    }

    static float Thrown(RiverFall fall, Ledge[] ledges, int seed, float x, float t, float seconds, float hangs, ref float struck)
    {
        float time = seconds * t, down = fall.High * t * t;
        float thrown = (Speed + 0.1f * RiverNoise.Along(seed + 51, x * 0.7f) + 0.05f * (hangs - 0.5f)) * time + 0.12f * t + 0.12f * RiverNoise.Along(seed + 52, x * 0.5f);
        foreach (var ledge in ledges) thrown += ledge.Kicks(x, down, time - seconds * Mathf.Sqrt(ledge.down / fall.High), ref struck);
        return thrown;
    }

    public static float Churns(RiverFall fall, Vector2 p) => Mathf.Clamp01(Reaches(fall, p));

    static float Reaches(RiverFall fall, Vector2 p) => 1.25f - (p - fall.at - fall.way * (0.95f + 0.12f * fall.High)).magnitude / (1.1f + fall.half * 1.15f + 0.25f * fall.High);

    public static Vector4 PoolUnder(RiverFall fall, int seed, Vector2 p, float peat = 0f)
    {
        seed += fall.lip * 17;
        var off = p - fall.at;
        float x = off.y * fall.way.x - off.x * fall.way.y, struck = 0f;
        return new Vector4(Vector2.Dot(off, fall.way) + 0.2f - fall.Bow(x) - Thrown(fall, LedgesOf(fall, seed), seed, x, 1f, Mathf.Sqrt(2f * fall.High / Gravity), 0.5f, ref struck), x + From(fall, seed), fall.half * 0.93f - Mathf.Abs(x), fall.High + PeatStep * Mathf.Round(peat * 10f));
    }

    public static Vector4 PoolAt(RiverLand land, Vector2 p)
    {
        var under = default(RiverFall);
        float most = -1f;
        foreach (var fall in land.EveryFall)
        {
            float churns = Reaches(fall, p);
            if (churns > most) (under, most) = (fall, churns);
        }
        return most <= -1f ? Vector4.zero : PoolUnder(under, land.seed, p, Peat(land.biome));
    }

    static readonly float[] Unlike = { 0.4f, 0.13f, 1.45f, 0.3f, 1.1f, 0.2f, 0.6f };

    static readonly (float to, float holds, float lasts)[] Streams = { (-0.93f, 0.1f, 0.6f), (-0.84f, 0.5f, 0.6f), (-0.64f, 0.05f, 0.5f), (-0.36f, 0.85f, 1f), (-0.31f, 0.2f, 0.7f), (-0.03f, 0.02f, 0.4f), (0.05f, 0.42f, 0.5f), (0.12f, 0.08f, 0.6f), (0.31f, 1.05f, 1f), (0.39f, 0.65f, 0.8f), (0.58f, 1.25f, 1f), (0.73f, 0.9f, 0.9f), (0.82f, 0.25f, 0.7f), (0.91f, 0.04f, 0.5f), (1f, 0.4f, 0.5f) };

    sealed class Curtains
    {
        readonly int seed;
        readonly float body, soft, great;
        readonly float[] to, holds, drifts, lasts;
        readonly List<Rope> ropes = new();

        public Curtains(RiverFall fall, int seed, float body)
        {
            (this.seed, this.body, great) = (seed, body, Great(fall));
            if (fall.bent)
            {
                (to, holds, drifts, lasts) = (new float[Streams.Length], new float[Streams.Length], new float[Streams.Length], new float[Streams.Length]);
                for (int n = 0; n < Streams.Length; n++) (to[n], holds[n], lasts[n], drifts[n]) = (Streams[n].to * body, Streams[n].holds, Streams[n].lasts, 0.5f * (RiverNoise.Hash(seed, n, 99) - 0.5f));
                soft = 0.5f;
                Threads(seed);
                return;
            }
            int count = Mathf.Clamp(Mathf.RoundToInt(1.6f + 1.1f * fall.half), 2, CurtainsMost), from = count < 7 ? 7 - (int)(RiverNoise.Hash(seed, 1, 85) * (count - 1)) + 1 : (int)(RiverNoise.Hash(seed, 1, 85) * 7f);
            (to, holds, drifts, lasts) = (new float[count], new float[count], new float[count], new float[count]);
            float run = 0f;
            for (int n = 0; n < count; n++) to[n] = run += 0.4f + 2.1f * RiverNoise.Hash(seed, n, 86) * RiverNoise.Hash(seed, n, 98) + Mathf.Lerp(0.5f, 0.1f, great) * Mathf.Clamp01(Unlike[(from + n) % 7] - 0.4f);
            for (int n = 0; n < count; n++) (to[n], holds[n]) = ((to[n] / run * 2f - 1f) * body, Unlike[(from + n) % 7] + 0.12f * (RiverNoise.Hash(seed, n, 87) - 0.5f) + 0.3f * Mathf.Clamp01(Mathf.Max(1.3f - fall.half / WholeHalf, 0.4f * (9f - fall.High) / 4f)));
            for (int n = 0; n < count; n++) (drifts[n], lasts[n]) = ((RiverNoise.Hash(seed, n, 99) - 0.5f) * 1.5f * body / count, Mathf.Lerp(0.5f, 1.25f, RiverNoise.Hash(seed, n, 100)));
            soft = Mathf.Lerp(Mathf.Min(Blends, 0.42f * body / count), Mathf.Min(1.15f, 1.25f * body / count), great);
            Threads(seed);
        }

        void Threads(int seed)
        {
            float x = -body;
            for (int n = 0; x < body && n < 64; n++)
            {
                float wide = Mathf.Lerp(0.07f, 0.34f, RiverNoise.Hash(seed, n, 88) * RiverNoise.Hash(seed, n, 89)), strays = (RiverNoise.Hash(seed, n, 91) - 0.5f) * Mathf.Lerp(1.5f, 2.6f, great);
                wide *= 1f + 0.5f * great;
                x += wide + Mathf.Lerp(0.8f, 2.4f * RiverNoise.Hash(seed, n, 92), great) * RiverNoise.Hash(seed, n, 90);
                ropes.Add(new Rope(x, wide, x + strays, 0.1f, 1.1f, Mathf.Lerp(0.55f, 1f, wide * 4f), seed + 60 + n));
                x += wide;
            }
        }

        public float Hangs(float x, float t)
        {
            float moved = x + (0.12f + 0.45f * t) * (RiverNoise.Along(seed + 53, x * 0.6f + 2.2f * t) + 0.5f * RiverNoise.Along(seed + 54, x * 0.9f + 6.5f * t)) + great * (0.08f + 0.3f * t) * RiverNoise.Along(seed + 55, x * 1.7f + 11f * t), hold = holds[0] * Mathf.Lerp(1f, lasts[0], t), rope = 0f;
            for (int n = 1; n < holds.Length; n++) hold = Mathf.Lerp(hold, holds[n] * Mathf.Lerp(1f, lasts[n], t), RiverNoise.Ease(-soft, soft, moved - to[n - 1] - drifts[n - 1] * t));
            foreach (var r in ropes) rope = Mathf.Max(rope, r.Hangs(x, t));
            return 1.42f * (1f - Mathf.Exp(-(hold * Mathf.Lerp(1f, Mathf.Lerp(0.5f, 1f, Mathf.Clamp01(hold)), great) * (0.68f - 0.06f * t + 0.3f * Mathf.Clamp01(hold - 0.5f)) + Mathf.Lerp(0.26f, 0.6f, great) * rope * Mathf.Clamp01(0.2f + hold)) / 1.15f));
        }
    }

    public static float Peat(string biome) => biome switch
    {
        "moor" => 0.9f,
        "mangrove" or "pines" => 0.7f,
        "jungle" or "fungus" => 0.5f,
        "downs" or "bamboo" => 0.2f,
        _ => 0f,
    };

    public static RiverWater.Piece Of(RiverFall fall, int seed, float peat = 0f)
    {
        var piece = new RiverWater.Piece { falls = true };
        seed += fall.lip * 17;
        var side = new Vector2(-fall.way.y, fall.way.x);
        float seconds = Mathf.Sqrt(2f * fall.High / Gravity), power = Power(fall), great = Great(fall), body = fall.half * 0.93f, beyond = Mathf.Min(Beyond, 0.05f + 0.2f * fall.half);
        var ledges = LedgesOf(fall, seed);
        var curtains = new Curtains(fall, seed, body);

        int across = Mathf.Clamp(Mathf.CeilToInt(2f * (body + beyond) / Column), AcrossLeast, AcrossMost);
        for (int r = -Before; r <= Rows; r++)
            for (int a = 0; a <= across; a++)
            {
                float t = Mathf.Max(r, 0) / (float)Rows, u = a / (float)across * 2f - 1f, x = u * (body + beyond * (0.15f + 0.85f * Mathf.Sqrt(t)));
                float time = seconds * t, down = fall.High * t * t, hangs = curtains.Hangs(x, t), thicker = (curtains.Hangs(x + 0.07f, t) - curtains.Hangs(x - 0.07f, t)) / 0.14f, struck = 0f, edge = body - Mathf.Abs(x);
                float thrown = Thrown(fall, ledges, seed, x, t, seconds, hangs, ref struck);
                float back = r < 0 ? Upstream * -r / Before : 0f, thin = Mathf.Clamp01(1f - (body - Mathf.Abs(u) * (body + beyond * 0.15f)) / 0.5f), shallow = 0.07f * thin * thin * (1f - t);
                float crest = great <= 0f ? 0f : great * Mathf.Exp(-5f * t) * Mathf.Clamp01(1f + (r - 1) / 3f) * Mathf.Clamp01(0.7f * edge) * (0.1f + 0.45f * Mathf.Min((curtains.Hangs(x - 0.45f, t) + curtains.Hangs(x, t) + curtains.Hangs(x + 0.45f, t)) / 3f, 0.9f) * (0.55f + 0.5f * RiverNoise.Along(seed + 56, x * 1.1f) + 0.2f * RiverNoise.Along(seed + 57, x * 2.3f)));
                var p = fall.at - fall.way * (0.2f + back - fall.Bow(x)) + side * (x + Splays(fall, x) * thrown) + fall.way * (thrown + 1.3f * crest);
                piece.at.Add(new Vector3(p.x, fall.top + 0.035f + 0.9f * crest - shallow - (fall.High + 0.08f) * t * t, p.y));
                piece.run.Add(new Vector4(hangs, time - back / Speed, thicker, Water + peat));
                piece.more.Add(new Vector4(x + From(fall, seed), down, edge, great));
                piece.way.Add(new Vector4(fall.way.x, fall.way.y, power, fall.High * (1f - t * t)));
            }
        for (int r = 0; r < Rows + Before; r++)
            for (int a = 0; a < across; a++)
            {
                int k = r * (across + 1) + a, under = k + across + 1;
                piece.tris.AddRange(new[] { k, under, k + 1, k + 1, under, under + 1 });
            }
        Splashes(piece, fall, seed, side, seconds, power, great, peat, body, across, ledges, curtains);
        Puffs(piece, fall, seed, side, seconds, power, great, peat, curtains);
        if (fall.bent) Plume(piece, fall, seed, side, peat);
        return piece;
    }

    static float Splays(RiverFall fall, float x) => fall.bent ? 0.5f * (fall.Bow(x - 0.6f) - fall.Bow(x + 0.6f)) : 0f;

    public static float SplashesTo(RiverFall fall) => Mathf.Min(0.35f + (0.13f + 0.09f * Great(fall)) * fall.High, Mathf.Lerp(2f, 3.4f, Great(fall)));

    static void Splashes(RiverWater.Piece piece, RiverFall fall, int seed, Vector2 side, float seconds, float power, float great, float peat, float body, int across, Ledge[] ledges, Curtains curtains)
    {
        float high = SplashesTo(fall), struck = 0f;
        int from = piece.at.Count;
        for (int a = 0; a <= across; a++)
            for (int up = 0; up < 2; up++)
            {
                float x = (a / (float)across * 2f - 1f) * (body + 0.15f);
                float thrown = Thrown(fall, ledges, seed, x, 1f, seconds, 0.5f, ref struck);
                var p = fall.at + side * (x + Splays(fall, x) * thrown) + fall.way * (thrown + fall.Bow(x) - 0.12f + 0.3f * high * up);
                piece.at.Add(new Vector3(p.x, fall.foot - 0.03f + high * up, p.y));
                piece.run.Add(new Vector4(fall.bent ? 0.2f * (curtains.Hangs(x - 1f, 1f) + curtains.Hangs(x - 0.5f, 1f) + curtains.Hangs(x, 1f) + curtains.Hangs(x + 0.5f, 1f) + curtains.Hangs(x + 1f, 1f)) : curtains.Hangs(x, 1f), seconds, high * up, Splash + peat));
                piece.more.Add(new Vector4(x + From(fall, seed), fall.High, body - Mathf.Abs(x), high));
                piece.way.Add(new Vector4(fall.way.x, fall.way.y, power, great));
            }
        for (int k = from; k < from + 2 * across; k += 2) piece.tris.AddRange(new[] { k, k + 2, k + 1, k + 1, k + 2, k + 3 });
    }

    public const int PlumePuffs = 12;
    public const float PlumeWide = 4.5f;

    static void Plume(RiverWater.Piece piece, RiverFall fall, int seed, Vector2 side, float peat)
    {
        for (int n = 0; n < PlumePuffs; n++)
        {
            var p = fall.at + side * ((RiverNoise.Hash(seed, n, 101) - 0.5f) * 1.7f * fall.half) + fall.way * (4f + 3f * RiverNoise.Hash(seed, n, 102));
            int from = piece.at.Count;
            for (int c = 0; c < 4; c++)
            {
                piece.at.Add(new Vector3(p.x, fall.foot + 1.5f, p.y));
                piece.run.Add(new Vector4((c & 1) * 2f - 1f, (c >> 1) * 2f - 1f, (n + 0.6f * RiverNoise.Hash(seed, n, 103)) / PlumePuffs, Mist + peat));
                piece.more.Add(new Vector4(0f, fall.High, 1f, 0f));
                piece.way.Add(new Vector4(fall.way.x, fall.way.y, 1f, PlumeWide + 1.5f * RiverNoise.Hash(seed, n, 104)));
            }
            piece.tris.AddRange(new[] { from, from + 2, from + 1, from + 1, from + 2, from + 3 });
        }
    }

    static void Puffs(RiverWater.Piece piece, RiverFall fall, int seed, Vector2 side, float seconds, float power, float great, float peat, Curtains curtains)
    {
        int puffs = Mathf.Min(Mathf.RoundToInt(0.3f + 2f * power * Mathf.Clamp01(fall.High / 5f) + 1.6f * Mathf.Max(fall.half - 2f * WholeHalf, 0f)), fall.bent ? PuffsMost / 2 : PuffsMost);
        for (int n = 0; n < puffs; n++)
        {
            float across = ((n + RiverNoise.Hash(seed, n, 94)) / puffs * 1.4f - 0.7f) * fall.half, wide = Mathf.Lerp(0.7f, 1.15f, RiverNoise.Hash(seed, n, 95)) * (0.45f + 0.65f * power) * (1f + 0.25f * great);
            for (int k = 1; k < 4 && (great > 0.5f || curtains.Hangs(across, 1f) < WetEnough); k++)
            {
                float other = (RiverNoise.Hash(seed, 8 * n + k, 93) * 1.8f - 0.9f) * fall.half;
                if (curtains.Hangs(other, 1f) > curtains.Hangs(across, 1f)) across = other;
            }
            var p = fall.at + side * across + fall.way * (fall.Bow(across) + Speed * seconds + 0.15f + 0.5f * RiverNoise.Hash(seed, n, 96));
            int from = piece.at.Count;
            for (int c = 0; c < 4; c++)
            {
                piece.at.Add(new Vector3(p.x, fall.foot + 0.1f, p.y));
                piece.run.Add(new Vector4((c & 1) * 2f - 1f, (c >> 1) * 2f - 1f, RiverNoise.Hash(seed, n, 97), Mist + peat));
                piece.more.Add(new Vector4(across, fall.High, great, 0f));
                piece.way.Add(new Vector4(fall.way.x, fall.way.y, power, wide));
            }
            piece.tris.AddRange(new[] { from, from + 2, from + 1, from + 1, from + 2, from + 3 });
        }
    }
}
