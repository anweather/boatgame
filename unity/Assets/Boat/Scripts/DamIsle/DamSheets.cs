using System.Collections.Generic;
using UnityEngine;

// The dam's waters as sheets (702), each lying at height nought to be raised to where its water stands: the lake over the whole basin as far as its bed ever lies under the full lake; the stream from the pool to the beach, lifted as it floods; and the thin sheet that runs down the overflow's great steps. A corner carries its bed's colour and in its share how clear it is, and where it runs how far across and how far along it lies.
public static class DamSheets
{
    public sealed class Sheet
    {
        public readonly List<Vector3> at = new(), up = new();
        public readonly List<Vector2> laid = new();
        public readonly List<Color> colour = new();
        public readonly List<int> tris = new();

        public int Put(Vector3 p, Vector3 n, Vector2 uv, Color c)
        {
            at.Add(p);
            up.Add(n);
            laid.Add(uv);
            colour.Add(c);
            return at.Count - 1;
        }

        public void Quad(int a, int b, int c, int d)
        {
            foreach (int k in new[] { a, b, c, a, c, d }) tris.Add(k);
        }
    }

    public const float Cell = 8f, Laps = 1.2f, StreamWide = 11f, Thin = 0.10f;
    public static readonly Color LakeBed = new(0.17f, 0.24f, 0.17f, 0.97f), StreamBed = new(0.30f, 0.31f, 0.26f, 0.86f), Skim = new(0.33f, 0.36f, 0.32f, 0.6f);

    public static Sheet Lake(DamLand land)
    {
        var s = new Sheet();
        var known = new Dictionary<(int, int), int>();
        bool Wet(int i, int j)
        {
            bool wet = false, held = false;
            for (int k = 0; k < 25; k++)
            {
                var p = new Vector2(i + k % 5 * 0.25f, j + k / 5 * 0.25f) * Cell;
                bool inside = DamBody.InLake(p.x, p.y) && DamLand.Lake(p) < 1.5f;
                held |= inside;
                wet |= inside && land.Height(p) < DamWater.Full() + Laps;
            }
            return wet && held;
        }
        int Corner(int i, int j)
        {
            if (known.TryGetValue((i, j), out int k)) return k;
            var p = Kept(new Vector2(i, j) * Cell);
            return known[(i, j)] = s.Put(new Vector3(p.x, 0f, p.y), Vector3.up, p, LakeBed);
        }
        for (int j = -16; j < 17; j++)
            for (int i = -14; i < 14; i++)
                if (Wet(i, j)) s.Quad(Corner(i, j), Corner(i, j + 1), Corner(i + 1, j + 1), Corner(i + 1, j));
        return s;
    }

    static Vector2 Kept(Vector2 p)
    {
        const float Behind = 0.6f;
        var (_, off) = DamSite.On(p);
        return off >= Behind || p.y > -40f ? p : p + (p - DamSite.Centre).normalized * (Behind - off);
    }

    public static Sheet Stream(DamLand land)
    {
        var s = new Sheet();
        var line = land.stream.at;
        const int Across = 8;
        float along = 0f;
        for (int k = 0; k < line.Length; k++)
        {
            Vector3 before = line[Mathf.Max(0, k - 1)], after = line[Mathf.Min(line.Length - 1, k + 1)];
            var way = new Vector2(after.x - before.x, after.z - before.z).normalized;
            if (k > 0) along += new Vector2(line[k].x - line[k - 1].x, line[k].z - line[k - 1].z).magnitude;
            for (int a = 0; a <= Across; a++)
            {
                float off = Mathf.Lerp(-StreamWide, StreamWide, a / (float)Across);
                s.Put(new Vector3(line[k].x - way.y * off, line[k].y + DamBelow.Shallow, line[k].z + way.x * off), new Vector3(0f, 1f, 0.02f).normalized, new Vector2(off, along), StreamBed);
            }
        }
        for (int k = 0; k + 1 < line.Length; k++)
            for (int a = 0; a < Across; a++)
            {
                int c = k * (Across + 1) + a;
                s.Quad(c, c + 1, c + Across + 2, c + Across + 1);
            }
        Pool(s, line[0].y + DamBelow.Shallow);
        return s;
    }

    static void Pool(Sheet s, float high)
    {
        const int Round = 28;
        var mid = new Vector2(8f, -146f);
        int middle = s.Put(new Vector3(mid.x, high, mid.y), Vector3.up, new Vector2(0f, -6f), StreamBed);
        for (int k = 0; k < Round; k++)
        {
            float a = k * 2f * Mathf.PI / Round;
            var p = mid + new Vector2(Mathf.Sin(a) * 18f, Mathf.Cos(a) * 17f);
            s.Put(new Vector3(p.x, high, p.y), Vector3.up, new Vector2(Mathf.Sin(a) * 18f, -6f - Mathf.Cos(a) * 17f), StreamBed);
        }
        for (int k = 0; k < Round; k++) s.tris.AddRange(new[] { middle, middle + 1 + k, middle + 1 + (k + 1) % Round });
    }

    public static Sheet Overflow()
    {
        var s = new Sheet();
        const int Across = 6;
        float along = 0f;
        void Part(Vector3 a, Vector3 b, Vector3 c, Vector3 d, bool falls)
        {
            var n = Vector3.Cross(b - a, d - a).normalized;
            if (n.y < 0f) n = -n;
            float far = ((d + c) * 0.5f - (a + b) * 0.5f).magnitude;
            int first = s.at.Count;
            for (int e = 0; e < 2; e++)
                for (int k = 0; k <= Across; k++)
                {
                    float u = k / (float)Across;
                    var p = e == 0 ? Vector3.Lerp(a, b, u) : Vector3.Lerp(d, c, u);
                    s.Put(p + (falls ? n * Thin : Vector3.up * Thin), n, new Vector2((u - 0.5f) * 2f * DamSite.SpillHalf, along + e * far), Skim);
                }
            for (int k = 0; k < Across; k++) s.Quad(first + k, first + k + 1, first + k + Across + 2, first + k + Across + 1);
            along += far;
        }
        DamOverflow.Water((a, b, c, d) => Part(a, b, c, d, false), (a, b, c, d) => Part(a, b, c, d, true));
        return s;
    }
}
