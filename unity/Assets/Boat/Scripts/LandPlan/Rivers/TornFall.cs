// The water of a river's fall (-torn-falls, 597, 612) as it tears: one sheet that comes over the lip bent and with thin sides, and lower down is thick where a rope of water hangs and thin in the gaps, the ropes of unlike width, some leaning into the next, some parting in two, each gap opening at its own height; what is thick is thrown a little farther, so the sheet has a rope's roundness, and a ledge of the rock kicks it out and opens it. Each corner knows the seconds a drop has fallen to it, how much water hangs there and how far inside the fall's side it lies. Then the puffs of mist over the place it strikes. One sheet and never two over each other, for that is what a fall costs. Read by TornFall.hlsl. Plain sums, the same on every machine.
using System.Collections.Generic;
using UnityEngine;

public static class TornFall
{
    public const int Rows = 22, Before = 2, AcrossLeast = 14, AcrossMost = 52, RopesMost = 9;
    public const float Water = 0f, Mist = 2f, Speed = 1.25f, Gravity = 9.81f, WholeHalf = 2.2f, LedgesFrom = 2.2f, Column = 0.11f, Beyond = 0.3f, Upstream = 0.45f;

    readonly struct Ledge
    {
        public readonly float down, from, to, kick;

        public Ledge(float down, float from, float to, float kick) => (this.down, this.from, this.to, this.kick) = (down, from, to, kick);

        public float Past(float across, float fallen) => fallen <= down ? 0f : RiverNoise.Ease(from - 0.25f, from + 0.15f, across) * RiverNoise.Ease(to + 0.25f, to - 0.15f, across);

        public float Kicks(float across, float fallen, float since, ref float struck)
        {
            float past = Past(across, fallen);
            struck = Mathf.Max(struck, past * Mathf.Exp(-(fallen - down) / 1.6f));
            return past <= 0f ? 0f : past * kick * since * 1.5f;
        }
    }

    readonly struct Rope
    {
        public readonly float across, wide, to, from, until, keeps;
        public readonly int own;

        public Rope(float across, float wide, float to, float from, float until, float keeps, int own) => (this.across, this.wide, this.to, this.from, this.until, this.keeps, this.own) = (across, wide, to, from, until, keeps, own);

        public float Hangs(float x, float t)
        {
            float off = x - Mathf.Lerp(across, to, RiverNoise.Ease(from, until, t)) - 0.09f * t * RiverNoise.Along(own, t * 2.6f), r = wide * (0.8f + 0.55f * t);
            return Mathf.Exp(-off * off / (r * r)) * Mathf.Lerp(1f, keeps, t);
        }
    }

    public static float Power(RiverFall fall) => Mathf.Clamp01(0.3f * fall.half / WholeHalf + 0.7f * fall.half / WholeHalf * Mathf.Clamp01(fall.High / 3f));

    public static float Boils(float churned) => churned * Mathf.Sqrt(churned) * churned;

    public static bool PastTheLip(RiverLand land, Vector2 p, float least, float most, float deepest)
    {
        foreach (var fall in land.EveryFall)
        {
            var off = p - fall.at;
            float ahead = Vector2.Dot(off, fall.way), aside = Mathf.Abs(off.x * fall.way.y - off.y * fall.way.x);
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

    static List<Rope> RopesOf(RiverFall fall, int seed, float power)
    {
        int count = Mathf.Clamp(Mathf.RoundToInt(1.8f + 2.7f * fall.half), 2, RopesMost);
        var (at, wide, all) = (new float[count], new float[count], new List<Rope>());
        float run = 0f;
        for (int n = 0; n < count; n++)
        {
            float unlike = RiverNoise.Hash(seed, n, 85);
            wide[n] = Mathf.Lerp(0.08f, 0.5f, unlike * Mathf.Sqrt(unlike)) * (0.65f + 0.45f * power);
            run += wide[n] + (n == 0 ? 0f : wide[n - 1] + 0.05f + 0.55f * RiverNoise.Hash(seed, n, 86) * RiverNoise.Hash(seed, n, 87));
            at[n] = run;
        }
        float first = at[0], whole = Mathf.Max(at[count - 1] - first, 0.01f);
        for (int n = 0; n < count; n++) (at[n], wide[n]) = (((at[n] - first) / whole * 2f - 1f) * fall.half * 0.84f, wide[n] * Mathf.Min(1.1f, 1.75f * fall.half / whole));
        for (int n = 0; n < count; n++)
        {
            float fate = RiverNoise.Hash(seed, n, 88), from = Mathf.Lerp(0.1f, 0.4f, RiverNoise.Hash(seed, n, 89)), until = Mathf.Lerp(0.6f, 1.1f, RiverNoise.Hash(seed, n, 90)), keeps = Mathf.Lerp(0.55f, 1.05f, Mathf.Clamp01(wide[n] / 0.25f));
            int next = fate < 0.2f && n > 0 ? n - 1 : fate < 0.42f && n + 1 < count ? n + 1 : n;
            float strays = (RiverNoise.Hash(seed, n, 91) - 0.5f) * 0.4f;
            all.Add(new Rope(at[n], wide[n], next == n ? at[n] + strays : Mathf.Lerp(at[n], at[next], 0.8f), from, until, keeps, seed + 60 + n));
            if (fate > 0.68f) all.Add(new Rope(at[n], wide[n] * 0.6f, at[n] + (RiverNoise.Hash(seed, n, 92) < 0.5f ? -1f : 1f) * (wide[n] * 1.5f + 0.2f), from + 0.1f, until + 0.1f, keeps * 0.9f, seed + 80 + n));
        }
        return all;
    }

    static float Opens(int seed, float x)
    {
        float along = x / 0.45f + 40f, between = Mathf.Repeat(along, 1f);
        int k = Mathf.FloorToInt(along);
        return 0.06f + 0.36f * Mathf.Lerp(RiverNoise.Hash(seed, k, 93), RiverNoise.Hash(seed, k + 1, 93), between * between * (3f - 2f * between));
    }

    static float Hangs(List<Rope> ropes, int seed, float power, float x, float t)
    {
        float most = 0.17f + 0.26f * power, opens = Opens(seed, x);
        foreach (var rope in ropes) most = Mathf.Max(most, rope.Hangs(x, t));
        return Mathf.Max(most, 1f - RiverNoise.Ease(opens, opens + 0.3f, t));
    }

    public static RiverWater.Piece Of(RiverFall fall, int seed)
    {
        var piece = new RiverWater.Piece { falls = true };
        seed += fall.lip * 17;
        var side = new Vector2(-fall.way.y, fall.way.x);
        float seconds = Mathf.Sqrt(2f * fall.High / Gravity), power = Power(fall), body = fall.half * 0.93f;
        var ledges = LedgesOf(fall, seed);
        var ropes = RopesOf(fall, seed, power);

        int across = Mathf.Clamp(Mathf.CeilToInt(2f * (body + Beyond) / Column), AcrossLeast, AcrossMost);
        for (int r = -Before; r <= Rows; r++)
            for (int a = 0; a <= across; a++)
            {
                float t = Mathf.Max(r, 0) / (float)Rows, u = a / (float)across * 2f - 1f, x = u * (body + Beyond * (0.15f + 0.85f * Mathf.Sqrt(t)));
                float time = seconds * t, down = fall.High * t * t, hangs = Hangs(ropes, seed, power, x, t), lean = (Hangs(ropes, seed, power, x + 0.06f, t) - Hangs(ropes, seed, power, x - 0.06f, t)) * t, struck = 0f, edge = body - Mathf.Abs(x);
                float thrown = (Speed + 0.22f * RiverNoise.Along(seed + 51, x * 1.3f) + 0.28f * (hangs - 0.5f)) * time + 0.12f * t + 0.12f * RiverNoise.Along(seed + 52, x * 0.8f);
                foreach (var ledge in ledges) thrown += ledge.Kicks(x, down, time - seconds * Mathf.Sqrt(ledge.down / fall.High), ref struck);
                float back = r < 0 ? Upstream * -r / Before : 0f, thin = Mathf.Clamp01(1f - edge / 0.5f), shallow = 0.07f * thin * thin * (1f - t);
                var p = fall.at - fall.way * (0.2f + back) + side * x + fall.way * thrown;
                piece.at.Add(new Vector3(p.x, fall.top + 0.035f - shallow - (fall.High + 0.08f) * t * t, p.y));
                piece.run.Add(new Vector4(hangs, time - back / Speed, fall.High - down, Water));
                piece.more.Add(new Vector4(x + fall.half + 0.37f * (seed & 63), down, edge, struck));
                piece.way.Add(new Vector4(fall.way.x, fall.way.y, power, lean));
            }
        for (int r = 0; r < Rows + Before; r++)
            for (int a = 0; a < across; a++)
            {
                int k = r * (across + 1) + a, under = k + across + 1;
                piece.tris.AddRange(new[] { k, under, k + 1, k + 1, under, under + 1 });
            }
        Puffs(piece, fall, seed, side, seconds, power);
        return piece;
    }

    static void Puffs(RiverWater.Piece piece, RiverFall fall, int seed, Vector2 side, float seconds, float power)
    {
        int puffs = Mathf.RoundToInt(0.4f + 4f * power);
        for (int n = 0; n < puffs; n++)
        {
            float across = ((n + RiverNoise.Hash(seed, n, 94)) / puffs * 1.4f - 0.7f) * fall.half, wide = Mathf.Lerp(0.7f, 1.15f, RiverNoise.Hash(seed, n, 95)) * (0.45f + 0.65f * power);
            var p = fall.at + side * across + fall.way * (Speed * seconds + 0.15f + 0.5f * RiverNoise.Hash(seed, n, 96));
            int from = piece.at.Count;
            for (int c = 0; c < 4; c++)
            {
                piece.at.Add(new Vector3(p.x, fall.foot + 0.1f, p.y));
                piece.run.Add(new Vector4((c & 1) * 2f - 1f, (c >> 1) * 2f - 1f, RiverNoise.Hash(seed, n, 97), Mist));
                piece.more.Add(new Vector4(across, fall.High, 1f, 0f));
                piece.way.Add(new Vector4(fall.way.x, fall.way.y, power, wide));
            }
            piece.tris.AddRange(new[] { from, from + 2, from + 1, from + 1, from + 2, from + 3 });
        }
    }
}
