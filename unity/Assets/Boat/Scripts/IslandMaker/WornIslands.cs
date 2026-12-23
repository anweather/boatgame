// A made island's high ground worn into branching ridges with valleys between (experiment #1543, #1117's tree; -worn-islands, off by default): from the island's highest place walkers fixed by its seed wander inside its shore until they touch the tree and stick, the tree is doubled with each link redrawn through a moved midpoint and grown again down to cells of some 6 m, and each point's height is its longest way to a tip, eased and blurred at four sizes; the island's landform keeps its whole height on the ridges and as little as two fifths of it in the valleys, and all of it in the ring round the shore, so the shore, the beaches and the sea floor stay where they are. Every step is Seeded's, so an island's ridges are the same on every machine. Plain, any thread.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class WornIslands
{
    public const string Flag = "-worn-islands";
    public static bool On = CommandLine.Has(Flag);

    public static string FingerprintTag => On ? "+worn1" : "";

    public const float LeastPeak = 40f, Deepest = 0.6f, RingFrom = 12f, RingTo = 34f;
    const float Finest = 6f, FinestHuge = 10f, HugeReach = 1100f, Beyond = 20f, TreeShare = 0.1f, Ease = 3f, Contrast = 2f, Warp = 0.08f;
    const int FirstAcross = 24, MostAcross = 512, LeastPiece = 50, Untouched = -2, Root = -1;
    static readonly int[] StepX = { 1, -1, 0, 0, 1, 1, -1, -1 }, StepY = { 0, 0, 1, -1, 1, -1, 1, -1 };
    static readonly float[] BlurWeights = { 0.1f, 0.2f, 0.3f, 0.4f };

    public readonly int across;
    public readonly float cell, reach;
    public readonly float[] ridged;

    public static bool Wears(IslandRecipe r) => On && !r.Grown && r.peak >= LeastPeak && (r.form == Landform.Dome || r.form == Landform.Ridge || r.form == Landform.Caldera || r.form == Landform.Twins || r.form == Landform.Crescent);

    public WornIslands(IslandShape plain)
    {
        reach = plain.recipe.OwnLandReach + Beyond;
        var tree = new Tree(plain, reach);
        across = tree.across;
        cell = tree.cell;
        ridged = Bent(tree.Heights(), plain);
    }

    float[] Bent(float[] straight, IslandShape plain)
    {
        float r = plain.recipe.radius, every = r * 0.15f;
        var bent = new float[straight.Length];
        for (int c = 0; c < bent.Length; c++)
        {
            var p = new Vector2((c % across + 0.5f) * cell - reach, (c / across + 0.5f) * cell - reach);
            p += new Vector2(plain.Noise(p / every + new Vector2(311f, 17f)), plain.Noise(p / every + new Vector2(53f, 271f))) * (r * Warp);
            float x = (p.x + reach) / cell - 0.5f, y = (p.y + reach) / cell - 0.5f;
            int i = Mathf.Clamp(Mathf.FloorToInt(x), 0, across - 2), j = Mathf.Clamp(Mathf.FloorToInt(y), 0, across - 2), k = j * across + i;
            bent[c] = Mathf.Lerp(Mathf.Lerp(straight[k], straight[k + 1], x - i), Mathf.Lerp(straight[k + across], straight[k + across + 1], x - i), y - j);
        }
        return bent;
    }

    public float Share(Vector2 p, float inland)
    {
        float worn = IslandShape.Edge(RingFrom, RingTo, inland);
        return worn <= 0f ? 1f : 1f - worn * Deepest * (1f - At(p));
    }

    float At(Vector2 p)
    {
        float x = (p.x + reach) / cell - 0.5f, y = (p.y + reach) / cell - 0.5f;
        int i = Mathf.Clamp(Mathf.FloorToInt(x), 0, across - 1), j = Mathf.Clamp(Mathf.FloorToInt(y), 0, across - 1);
        float u = Mathf.Clamp01(x - i), v = Mathf.Clamp01(y - j), sum = 0f;
        for (int b = 0; b < 4; b++)
        {
            int row = Mathf.Clamp(j + b - 1, 0, across - 1) * across;
            float along = 0f;
            for (int a = 0; a < 4; a++) along += Weight(a, u) * ridged[row + Mathf.Clamp(i + a - 1, 0, across - 1)];
            sum += Weight(b, v) * along;
        }
        return Mathf.Clamp01(sum);
    }

    static float Weight(int k, float t)
    {
        float s = 1f - t;
        return k switch
        {
            0 => s * s * s / 6f,
            1 => (3f * t * t * t - 6f * t * t + 4f) / 6f,
            2 => (3f * s * s * s - 6f * s * s + 4f) / 6f,
            _ => t * t * t / 6f,
        };
    }

    sealed class Tree
    {
        public int across = FirstAcross;
        public float cell;
        readonly IslandShape plain;
        readonly float reach, margin;
        readonly int seed;
        List<int> order = new();
        int[] parent;
        bool[] land;

        public Tree(IslandShape plain, float reach)
        {
            this.plain = plain;
            this.reach = reach;
            seed = plain.recipe.seed;
            margin = plain.recipe.radius * 0.02f;
            cell = 2f * reach / across;
            parent = new int[across * across];
            Array.Fill(parent, Untouched);
            land = Land();
            Plant();
            Grow(0);
            float finest = reach > HugeReach ? FinestHuge : Finest;
            for (int level = 1; cell > finest && across < MostAcross; level++)
            {
                Double(level);
                land = Land();
                Grow(level);
            }
        }

        Vector2 Middle(int c) => new Vector2((c % across + 0.5f) * cell - reach, (c / across + 0.5f) * cell - reach);

        bool[] Land()
        {
            var on = new bool[across * across];
            for (int c = 0; c < on.Length; c++) on[c] = plain.Inland(Middle(c), out _) > margin;
            return on;
        }

        void Plant()
        {
            var on = new List<int>();
            for (int c = 0; c < land.Length; c++) if (land[c]) on.Add(c);
            if (on.Count == 0) on.Add(across * (across / 2) + across / 2);
            int top = Highest(on);
            parent[top] = Root;
            order.Add(top);
            if (plain.recipe.form != Landform.Ridge) return;
            var spine = plain.Spine;
            Lay(top, spine);
            Lay(top, -spine);
        }

        void Lay(int from, Vector2 way)
        {
            int last = from;
            for (int s = 1; s < across; s++)
            {
                var p = Middle(from) + way * (s * cell);
                int x = Mathf.FloorToInt((p.x + reach) / cell), y = Mathf.FloorToInt((p.y + reach) / cell);
                if (x < 0 || y < 0 || x >= across || y >= across || !land[y * across + x] || plain.Inland(p, out float size) < size * 0.35f) return;
                int c = y * across + x;
                if (parent[c] != Untouched) continue;
                parent[c] = last;
                order.Add(c);
                last = c;
            }
        }

        void Grow(int level)
        {
            Reach();
            var free = new List<int>();
            int inside = 0, grown = 0;
            for (int c = 0; c < land.Length; c++)
            {
                if (!land[c]) continue;
                inside++;
                if (parent[c] == Untouched) free.Add(c);
                else grown++;
            }
            if (free.Count == 0) return;
            int want = Mathf.RoundToInt(inside * TreeShare), salt = seed * 31 + level * 7919, most = 6 * across * across;
            for (int w = 0; grown < want && w < want * 4; w++)
            {
                int at = free[Mathf.Min(free.Count - 1, (int)(float)(Seeded.Unit(salt, w, 0) * free.Count))];
                if (parent[at] != Untouched) continue;
                for (int s = 1; s < most; s++)
                {
                    int touched = Touched(at);
                    if (touched >= 0)
                    {
                        parent[at] = touched;
                        order.Add(at);
                        grown++;
                        break;
                    }
                    int way = (int)(float)(Seeded.Unit(salt, w, s) * 8f), x = at % across + StepX[way], y = at / across + StepY[way];
                    if (x >= 0 && y >= 0 && x < across && y < across && land[y * across + x]) at = y * across + x;
                }
            }
        }

        void Reach()
        {
            var seen = new bool[land.Length];
            int all = 0;
            foreach (bool on in land) if (on) all++;
            foreach (int c in order) Fill(c, seen);
            for (int c = 0; c < land.Length; c++)
            {
                if (!land[c] || seen[c]) continue;
                var piece = Fill(c, seen);
                if (piece.Count * LeastPiece < all)
                {
                    foreach (int k in piece) land[k] = false;
                    continue;
                }
                int top = Highest(piece);
                parent[top] = Root;
                order.Add(top);
            }
        }

        List<int> Fill(int from, bool[] seen)
        {
            var piece = new List<int>();
            if (seen[from]) return piece;
            seen[from] = true;
            piece.Add(from);
            for (int k = 0; k < piece.Count; k++)
                for (int d = 0; d < 8; d++)
                {
                    int x = piece[k] % across + StepX[d], y = piece[k] / across + StepY[d], o = y * across + x;
                    if (x < 0 || y < 0 || x >= across || y >= across || !land[o] || seen[o]) continue;
                    seen[o] = true;
                    piece.Add(o);
                }
            return piece;
        }

        int Highest(List<int> cells)
        {
            float highest = float.MinValue;
            int top = cells[0];
            foreach (int c in cells)
            {
                float h = plain.Natural(Middle(c));
                if (h <= highest) continue;
                highest = h;
                top = c;
            }
            return top;
        }

        int Touched(int at)
        {
            int x = at % across, y = at / across;
            for (int d = 0; d < 8; d++)
            {
                int i = x + StepX[d], j = y + StepY[d];
                if (i >= 0 && j >= 0 && i < across && j < across && parent[j * across + i] != Untouched) return j * across + i;
            }
            return -1;
        }

        void Double(int level)
        {
            int wide = across * 2;
            var next = new int[wide * wide];
            Array.Fill(next, Untouched);
            var nextOrder = new List<int>();
            foreach (int c in order)
            {
                int x = c % across, y = c / across, a = 2 * y * wide + 2 * x, p = parent[c];
                if (p == Root)
                {
                    next[a] = Root;
                    nextOrder.Add(a);
                    continue;
                }
                int px = p % across, py = p / across, b = 2 * py * wide + 2 * px, mx = x + px, my = y + py;
                if (px == x || py == y)
                {
                    int aside = (int)(float)(Seeded.Unit(seed * 17 + level, c, 3) * 3f) - 1;
                    if (px == x) mx += aside;
                    else my += aside;
                }
                int middle = my * wide + Mathf.Clamp(mx, 0, wide - 1);
                if (next[middle] == Untouched)
                {
                    next[middle] = b;
                    nextOrder.Add(middle);
                    next[a] = middle;
                }
                else next[a] = b;
                nextOrder.Add(a);
            }
            across = wide;
            cell = 2f * reach / across;
            parent = next;
            order = nextOrder;
        }

        public float[] Heights()
        {
            var toTip = new float[across * across];
            foreach (int c in order) toTip[c] = 1f;
            float longest = 1f;
            for (int k = order.Count - 1; k >= 0; k--)
            {
                int c = order[k], p = parent[c];
                longest = Mathf.Max(longest, toTip[c]);
                if (p >= 0) toTip[p] = Mathf.Max(toTip[p], toTip[c] + 1f);
            }
            for (int c = 0; c < toTip.Length; c++)
                if (toTip[c] > 0f) toTip[c] = 1f - 1f / (1f + Ease * toTip[c] / longest);
            var sum = new float[toTip.Length];
            for (int s = 0; s < BlurWeights.Length; s++)
            {
                var blurred = Blurred(toTip, Mathf.Max(1, across * (1 << s) / 384));
                for (int c = 0; c < sum.Length; c++) sum[c] += BlurWeights[s] * blurred[c];
            }
            float top = 1e-6f;
            foreach (float v in sum) top = Mathf.Max(top, v);
            var wideBlur = Blurred(sum, Mathf.Max(2, across / 16));
            for (int c = 0; c < sum.Length; c++) sum[c] = Mathf.Clamp01(sum[c] / (wideBlur[c] + top * 0.04f) / Contrast);
            return sum;
        }

        float[] Blurred(float[] a, int r)
        {
            for (int pass = 0; pass < 2; pass++) a = Across(Across(a, r, 1, across), r, across, 1);
            return a;
        }

        float[] Across(float[] a, int r, int step, int line)
        {
            var b = new float[a.Length];
            for (int n = 0; n < across; n++)
                for (int k = 0; k < across; k++)
                {
                    float s = 0f;
                    for (int o = -r; o <= r; o++) s += a[n * line + Mathf.Clamp(k + o, 0, across - 1) * step];
                    b[n * line + k * step] = s / (2 * r + 1);
                }
            return b;
        }
    }
}
