// The water of a river's fall (-torn-falls, 597, 612) as it tears: a veil that bends over the lip and hangs near the rock, ropes thrown a little farther than it in front, each corner knowing the seconds a drop has fallen to it, both kicked out and opened where a ledge of the rock breaks them, and the puffs of mist over the place it strikes. A great fall has many ropes and much mist, a thin one two or three and hardly any. Read by TornFall.hlsl. Plain sums, the same on every machine.
using UnityEngine;

public static class TornFall
{
    public const int VeilRows = 16, VeilAcross = 10, RopeRows = 11, RopesMost = 9, MistMost = 5;
    public const float Veil = 0f, Rope = 1f, Mist = 2f, Speed = 1.25f, Gravity = 9.81f, WholeHalf = 2.2f, LedgesFrom = 2.2f;

    readonly struct Ledge
    {
        public readonly float down, from, to, kick;

        public Ledge(float down, float from, float to, float kick) => (this.down, this.from, this.to, this.kick) = (down, from, to, kick);

        public float Past(float across, float fallen) => fallen <= down ? 0f : RiverNoise.Ease(from - 0.25f, from + 0.15f, across) * RiverNoise.Ease(to + 0.25f, to - 0.15f, across);
    }

    public static float Power(RiverFall fall) => Mathf.Clamp01(0.3f * fall.half / WholeHalf + 0.7f * fall.half / WholeHalf * Mathf.Clamp01(fall.High / 3f));

    public static float Boils(float churned) => churned * Mathf.Sqrt(churned) * churned;

    public static bool PastTheLip(RiverLand land, Vector2 p, float least, float most)
    {
        foreach (var fall in land.EveryFall)
        {
            var off = p - fall.at;
            float ahead = Vector2.Dot(off, fall.way), aside = Mathf.Abs(off.x * fall.way.y - off.y * fall.way.x);
            if (ahead > -0.2f && ahead < 2.5f && aside < fall.half * 1.8f + 0.5f && (least > fall.top - 0.4f * fall.High || most - least > 0.35f)) return true;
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

    public static RiverWater.Piece Of(RiverFall fall, int seed)
    {
        var piece = new RiverWater.Piece { falls = true };
        seed += fall.lip * 17;
        var side = new Vector2(-fall.way.y, fall.way.x);
        float seconds = Mathf.Sqrt(2f * fall.High / Gravity), power = Power(fall);
        var ledges = LedgesOf(fall, seed);

        void Corner(float across, float own, float time, float speed, float edge, float kind, float breadth, float salt)
        {
            float t = time / seconds, down = fall.High * t * t, struck = 0f, thrown = speed * time + 0.12f * t;
            foreach (var ledge in ledges)
            {
                float past = ledge.Past(across, down);
                if (past <= 0f) continue;
                float since = time - seconds * Mathf.Sqrt(ledge.down / fall.High);
                thrown += past * ledge.kick * since * 1.5f;
                struck = Mathf.Max(struck, past * Mathf.Exp(-(down - ledge.down) / 1.6f));
            }
            var p = fall.at - fall.way * 0.25f + side * (across + own) + fall.way * thrown;
            piece.at.Add(new Vector3(p.x, fall.top + 0.03f - (fall.High + 0.08f) * t * t, p.y));
            piece.run.Add(new Vector4(own, time, salt, kind));
            piece.more.Add(new Vector4(across + own + fall.half, down, edge, struck));
            piece.way.Add(new Vector4(fall.way.x, fall.way.y, power, breadth));
        }

        void Sheet(int from, int rows, int columns)
        {
            for (int r = 0; r < rows; r++)
                for (int a = 0; a < columns; a++)
                {
                    int k = from + r * (columns + 1) + a, under = k + columns + 1;
                    piece.tris.AddRange(new[] { k, under, k + 1, k + 1, under, under + 1 });
                }
        }

        for (int r = 0; r <= VeilRows; r++)
            for (int a = 0; a <= VeilAcross; a++)
            {
                float t = r / (float)VeilRows, u = a / (float)VeilAcross * 2f - 1f, rag = 0.3f * RiverNoise.Along(seed + 51, u * 2.7f) + 0.15f * RiverNoise.Along(seed + 52, u * 7f);
                Corner(u * fall.half * (0.93f - 0.07f * t), 0f, seconds * t, Speed + rag, 1f - Mathf.Abs(u), Veil, fall.half, 0f);
            }
        Sheet(0, VeilRows, VeilAcross);
        int ropes = Mathf.Clamp(Mathf.RoundToInt(2f + 3.2f * fall.half), 2, RopesMost);
        for (int n = 0; n < ropes; n++)
        {
            int from = piece.at.Count;
            float across = ((n + 0.15f + 0.7f * RiverNoise.Hash(seed, n, 85)) / ropes * 2f - 1f) * fall.half * 0.86f, wide = Mathf.Lerp(0.1f, 0.34f, RiverNoise.Hash(seed, n, 86)) * (0.6f + 0.5f * power), speed = Speed * Mathf.Lerp(1.1f, 1.42f, RiverNoise.Hash(seed, n, 87)), strays = (RiverNoise.Hash(seed, n, 88) - 0.5f) * 0.3f;
            for (int r = 0; r <= RopeRows; r++)
                for (int a = 0; a <= 2; a++)
                {
                    float t = r / (float)RopeRows, u = a - 1f;
                    Corner(across + strays * t * t, u * wide * (0.7f + 0.9f * t), seconds * t, speed + (a == 1 ? 0.12f : 0f), 1f - Mathf.Abs(u), Rope, wide, 1f + n + RiverNoise.Hash(seed, n, 89));
                }
            Sheet(from, RopeRows, 2);
        }
        Puffs(piece, fall, seed, side, seconds, power);
        return piece;
    }

    static void Puffs(RiverWater.Piece piece, RiverFall fall, int seed, Vector2 side, float seconds, float power)
    {
        int puffs = Mathf.RoundToInt(MistMost * power);
        for (int n = 0; n < puffs; n++)
        {
            float across = (RiverNoise.Hash(seed, n, 90) * 1.5f - 0.75f) * fall.half, wide = Mathf.Lerp(0.55f, 1f, RiverNoise.Hash(seed, n, 91)) * (0.5f + 0.5f * power);
            var p = fall.at + side * across + fall.way * (Speed * seconds + 0.2f + 0.7f * RiverNoise.Hash(seed, n, 92));
            int from = piece.at.Count;
            for (int c = 0; c < 4; c++)
            {
                piece.at.Add(new Vector3(p.x, fall.foot + 0.15f, p.y));
                piece.run.Add(new Vector4((c & 1) * 2f - 1f, (c >> 1) * 2f - 1f, RiverNoise.Hash(seed, n, 93), Mist));
                piece.more.Add(new Vector4(across, fall.High, 1f, 0f));
                piece.way.Add(new Vector4(fall.way.x, fall.way.y, power, wide));
            }
            piece.tris.AddRange(new[] { from, from + 2, from + 1, from + 1, from + 2, from + 3 });
        }
    }
}
