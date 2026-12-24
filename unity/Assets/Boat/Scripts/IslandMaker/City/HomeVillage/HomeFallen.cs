using System;
using System.Collections.Generic;
using UnityEngine;

// How what a great storm took lies in the morning (S10), laid into building kit recipes on the ground it is handed (a height for a place, in the recipe's own frame): a drift of torn thatch with its straws the way the wind left them, a side of a roof come down whole with its rafters out at the edge, a wall mat, a pole or a board resting on the highest ground under it, a net spread flat, a fallen palm with its root plate or its broken stump, a snapped banana, thatch caught in a tree, a pot with the rain in it. Everything soft is draped point by point and everything stiff rests on the ground, so nothing lies in the air; where each may lie is HomeClear's.
public sealed class HomeFallen
{
    readonly Func<float, float, float> ground;

    public HomeFallen(Func<float, float, float> ground) => this.ground = ground;

    static float U(int seed, int k, int salt) => HomeParts.U(seed, k, salt);

    Vector3 On(float x, float z, float up = 0f) => new(x, ground(x, z) + up, z);

    static Vector2 Turned(Vector2 p, float degrees)
    {
        float s = Mathf.Sin(degrees * Mathf.Deg2Rad), c = Mathf.Cos(degrees * Mathf.Deg2Rad);
        return new Vector2(p.x * c + p.y * s, p.y * c - p.x * s);
    }

    static string Straw(string look, int seed, int k)
    {
        float roll = U(seed, k, 8701);
        return roll < 0.55f ? look : roll < 0.75f ? CityLooks.HomeThatch : roll < 0.9f ? CityLooks.HomeGrey : CityLooks.HomeDark;
    }

    public void Drift(KitRecipe r, Vector2 at, float turn, float length, float wide, float high, string look, int seed)
    {
        var g = new Grown(r);
        const int around = 14, rings = 4;
        g.Sheet(around, rings, (i, j) =>
        {
            float a = 6.2832f * (i % around) / around, ragged = 0.72f + 0.5f * U(seed, i % around, 8703), out_ = 1f - (float)j / rings;
            var p = at + Turned(new Vector2(Mathf.Sin(a) * wide * 0.5f, Mathf.Cos(a) * length * 0.5f) * (ragged * out_), turn);
            float up = j == 0 ? -0.03f : high * Mathf.Sin(1.5708f * (1f - out_ * out_)) * (0.6f + 0.6f * U(seed, i % around * 5 + j, 8705));
            return On(p.x, p.y, j == rings ? high * 0.95f : up);
        }, (i, j) => Straw(look, seed, i * 3 + j), true, true);
        int straws = Mathf.RoundToInt(9f + 9f * length);
        var fine = new Grown(r) { shown = GrownShown.Whole };
        for (int k = 0; k < straws; k++)
        {
            float a = 6.2832f * U(seed, k, 8707), share = 0.25f + 0.6f * U(seed, k, 8709);
            var p = at + Turned(new Vector2(Mathf.Sin(a) * wide * 0.5f, Mathf.Cos(a) * length * 0.5f) * share, turn);
            float way = turn + 70f * (U(seed, k, 8711) - 0.5f) + (U(seed, k, 8713) < 0.35f ? 180f : 0f);
            HomeParts.Blade(fine, Straw(look, seed, 90 + k), On(p.x, p.y, high * (1f - share * share) * 0.8f + 0.02f), HomeParts.Way(way) + Vector3.up * 0.2f, 0.4f + 0.45f * U(seed, k, 8715), 0.07f, 0.32f, 3);
        }
    }

    public void RoofSide(KitRecipe r, Vector2 at, float turn, float length, float deep, float age, int seed)
    {
        const int along = 12, up = 7;
        float Edge(int i, int j)
        {
            float e = Mathf.Min(Mathf.Min(i, along - i) / (along * 0.5f), Mathf.Min(j, up - j) / (up * 0.5f));
            return Mathf.Sin(1.5708f * Mathf.Clamp01(e * 1.4f));
        }
        Vector3 P(float x, float z, float lift)
        {
            var p = at + Turned(new Vector2(x, z), turn);
            return On(p.x, p.y, lift);
        }
        Vector3 Point(int i, int j, float proud)
        {
            float rag = i == 0 || i == along ? 0.55f * U(seed, j * 3 + i, 8721) : 0f, torn = j == 0 || j == up ? 0.5f * U(seed, i * 3 + j, 8723) : 0f;
            float x = length * ((float)i / along - 0.5f), z = deep * ((float)j / up - 0.5f);
            x -= Mathf.Sign(x) * rag;
            z -= Mathf.Sign(z) * torn;
            return P(x, z, (0.1f + 0.24f * Edge(i, j)) * (i == 0 || i == along || j == 0 || j == up ? 0f : 1f) + proud);
        }
        var g = new Grown(r);
        g.Sheet(along, up, (i, j) => Point(i, j, i % 2 == j % 2 ? 0.03f : 0f), (i, j) => U(seed, i / 2 * 11 + j, 8725) < age ? CityLooks.HomeGrey : U(seed, i * 13 + j, 8727) < 0.94f ? CityLooks.HomeThatch : CityLooks.HomeStraw, false, false, (i, j) => U(seed, i / 2 * 17 + j / 2, 8729) < 0.09f && i > 1 && j > 1 && i < along - 2 && j < up - 2);
        var fine = new Grown(r) { shown = GrownShown.Whole };
        for (int row = 1; row < up; row++)
            for (int i = 0; i < along * 2; i++)
            {
                float x = length * ((i + 0.5f) / (along * 2f) - 0.5f) * 0.94f, z = deep * ((float)row / up - 0.5f);
                int near = Mathf.Clamp(Mathf.RoundToInt((i + 0.5f) / 2f), 1, along - 1);
                var way = Turned(new Vector2(0.25f * (U(seed, i * 7 + row, 8731) - 0.5f), -1f), turn);
                HomeParts.Blade(fine, U(seed, i * 5 + row, 8733) < age ? CityLooks.HomeGrey : U(seed, i * 5 + row, 8733) < 0.75f ? CityLooks.HomeStraw : CityLooks.HomeThatch, P(x, z, 0.17f + 0.24f * Edge(near, row)), new Vector3(way.x, 0.06f, way.y), 0.42f + 0.2f * U(seed, i * 3 + row, 8735), 0.17f, 0.16f, 2);
            }
        r.Begin(KitPart.Beam, CityLooks.Drift);
        int rafters = Mathf.RoundToInt(length / 0.85f);
        for (int k = 0; k < rafters; k++)
        {
            float x = length * ((k + 0.5f) / rafters - 0.5f), past = 0.15f + 0.75f * U(seed, k, 8737);
            if (U(seed, k, 8739) < 0.18f) continue;
            float lift = 0.08f;
            HomeParts.Bar(r, CityLooks.Drift, P(x, deep * 0.5f + past, 0.05f), P(x * 0.98f, deep * 0.18f, lift + 0.04f), 0.08f);
        }
        HomeParts.Bar(r, CityLooks.DarkWood, P(-length * 0.5f - 0.35f, deep * 0.3f, 0.06f), P(-length * 0.22f, deep * 0.28f, 0.12f), 0.065f);
        HomeParts.Bar(r, CityLooks.DarkWood, P(length * 0.5f + 0.5f, -deep * 0.12f, 0.06f), P(length * 0.25f, -deep * 0.1f, 0.12f), 0.065f);
    }

    public void Mat(KitRecipe r, Vector2 at, float turn, float length, float wide, string look, int seed)
    {
        Vector3 P(int i, int j)
        {
            float x = wide * (i / 5f - 0.5f), z = length * (j / 4f - 0.5f), curl = (i == 0 || i == 5) && (j == 0 || j == 4) ? 0.16f * U(seed, i + j, 8741) : 0f;
            var p = at + Turned(new Vector2(x * (0.85f + 0.2f * U(seed, j, 8743)), z), turn);
            return On(p.x, p.y, 0.035f + 0.07f * U(seed, i * 7 + j, 8745) + curl);
        }
        new Grown(r).Leaf(5, 4, P, look, CityLooks.OldPlait);
    }

    public (Vector3 a, Vector3 b) Resting(Vector2 a, Vector2 b, float half)
    {
        float ga = ground(a.x, a.y), gb = ground(b.x, b.y), lift = 0f;
        for (int k = 1; k < 8; k++)
        {
            var p = Vector2.Lerp(a, b, k / 8f);
            lift = Mathf.Max(lift, ground(p.x, p.y) - Mathf.Lerp(ga, gb, k / 8f));
        }
        return (new Vector3(a.x, ga + lift + half, a.y), new Vector3(b.x, gb + lift + half, b.y));
    }

    public void Pole(KitRecipe r, Vector2 at, float turn, float length, float thick, string look, int seed)
    {
        var half = HomeVillageSite.Compass(turn) * (length * 0.5f);
        var (a, b) = Resting(at - half, at + half, thick * 0.45f);
        HomeParts.Bar(r, look, a, b, thick);
        if (U(seed, 1, 8751) < 0.6f) r.Add(SolidShape.Round, CityLooks.Rope, Vector3.Lerp(a, b, 0.12f), new Vector3(thick * 1.6f, 0.1f, thick * 1.6f), Quaternion.FromToRotation(Vector3.up, (b - a).normalized));
        var on = (b - a).normalized;
        for (int s = 0; s < 3; s++) HomeParts.Bar(r, CityLooks.HomeStraw, b + Vector3.up * (thick * 0.18f * (s - 1)), b + on * (0.08f + 0.1f * U(seed, s, 8753)) + Vector3.up * (thick * 0.14f * (s - 1)), thick * 0.3f, SolidShape.Cone);
    }

    public void Board(KitRecipe r, Vector2 at, float turn, float length, float wide, string look)
    {
        var half = HomeVillageSite.Compass(turn) * (length * 0.5f);
        var (a, b) = Resting(at - half, at + half, 0.045f);
        StiltParts.Slat(r, look, a, b, wide, 0.08f, Vector3.up);
    }

    public void Net(KitRecipe r, Vector2 at, float turn, float length, float wide, int seed)
    {
        Vector3 P(float u, float v)
        {
            float x = wide * (v - 0.5f) * (0.55f + 0.5f * Mathf.Sin(u * 5f + seed) * Mathf.Sin(u * 5f + seed)), z = length * (u - 0.5f);
            var p = at + Turned(new Vector2(x + 0.25f * Mathf.Sin(u * 7f + seed), z), turn);
            return On(p.x, p.y, 0.03f + 0.09f * Mathf.Abs(Mathf.Sin(u * 13f + v * 9f + seed)));
        }
        var g = new Grown(r);
        SmallThings.Net(g, P, Mathf.RoundToInt(length / 0.24f), Mathf.RoundToInt(wide / 0.24f), 0.012f, CityLooks.OldPlait);
        r.Begin(KitPart.Lashing, CityLooks.Rope);
        int n = Mathf.RoundToInt(length / 0.4f);
        for (int k = 0; k < n; k++) HomeParts.Bar(r, CityLooks.Rope, P((float)k / n, 0f), P((k + 1f) / n, 0f), 0.035f, SolidShape.Box);
        for (int k = 0; k <= n; k++) r.Add(SolidShape.Round, k % 4 == 1 ? CityLooks.Saffron : CityLooks.Drift, P((float)k / n, 0f) + Vector3.up * 0.05f, new Vector3(0.12f, 0.17f, 0.12f), Quaternion.Euler(80f, 50f * k, 0f));
    }

    public const float Snaps = 1.1f;

    public static bool Uprooted(int seed) => U(seed, 1, 8761) < 0.42f;

    public void Palm(KitRecipe r, Vector2 foot, float turn, float height, int seed, bool lies)
    {
        var way = HomeVillageSite.Compass(turn);
        float round = 0.13f + 0.009f * height;
        bool up = lies && Uprooted(seed);
        float stump = Mathf.Min(height * 0.3f, Snaps * (0.5f + U(seed, 2, 8761)));
        r.Begin(KitPart.Post, CityLooks.TreeBark);
        var g = new Grown(r);
        string Bark(int i, int j) => (i + j * 2) % 5 == 0 ? CityLooks.Drift : CityLooks.TreeBark;
        if (!up)
        {
            var lean = new Vector3(way.x, 0f, way.y) * (stump * 0.12f);
            g.Tube(new[] { On(foot.x, foot.y, -0.2f), On(foot.x, foot.y, stump * 0.5f) + lean * 0.5f, On(foot.x, foot.y, stump) + lean }, t => round * (1.35f - 0.3f * t), 8, Bark);
            for (int k = 0; k < 6; k++) HomeParts.Bar(r, k % 2 == 0 ? CityLooks.TreeBark : CityLooks.Drift, On(foot.x, foot.y, stump - 0.04f) + lean + HomeParts.Way(60f * k) * round * 0.7f, On(foot.x, foot.y, stump + 0.06f + 0.26f * U(seed, k, 8763) * U(seed, k, 8764)) + lean * 1.2f + HomeParts.Way(60f * k) * round * 0.6f, round * 0.5f, SolidShape.Cone);
        }
        else
        {
            for (int k = 0; k < 11; k++)
            {
                float a = 360f * k / 11f;
                var side = new Vector3(way.y, 0f, -way.x);
                var tip = On(foot.x, foot.y, 0.5f) + (side * Mathf.Cos(a * Mathf.Deg2Rad) + Vector3.up * Mathf.Sin(a * Mathf.Deg2Rad)) * (0.42f + 0.25f * U(seed, k, 8765)) - new Vector3(way.x, 0f, way.y) * 0.14f;
                if (tip.y < ground(foot.x, foot.y)) tip.y = ground(foot.x, foot.y) - 0.03f;
                HomeParts.Bar(r, k % 3 == 0 ? CityLooks.HomeDark : CityLooks.TreeBark, On(foot.x, foot.y, 0.32f), tip, 0.13f, SolidShape.Cone);
            }
            r.Add(SolidShape.Dome, CityLooks.HomeDark, On(foot.x, foot.y, 0.05f) - new Vector3(way.x, 0f, way.y) * 0.1f, new Vector3(0.95f, 0.3f, 0.8f), Quaternion.Euler(0f, turn, 0f));
        }
        if (!lies) return;
        var from = foot + way * (up ? 0.1f : 0.55f);
        float length = height - (up ? 0f : stump);
        const int n = 9;
        var path = new Vector3[n + 1];
        for (int i = 0; i <= n; i++)
        {
            float t = (float)i / n;
            var p = from + way * (length * t) + new Vector2(way.y, -way.x) * (0.05f * length * Mathf.Sin(Mathf.PI * t) * (U(seed, 3, 8761) - 0.5f));
            path[i] = On(p.x, p.y, round * (1.2f - 0.5f * t) * 0.85f + (up ? 0.3f * (1f - t) * (1f - t) : 0f));
        }
        g.Tube(path, t => round * (1.25f - 0.62f * t), 8, Bark);
        var top = path[n];
        for (int k = 0; k < 13; k++)
        {
            float a = turn + (k - 6f) * 21f + 14f * (U(seed, k, 8767) - 0.5f), reach = Mathf.Min(2.7f, 0.9f + 0.2f * height) * (0.7f + 0.4f * U(seed, k, 8769));
            Frond(r, g, top, a, reach, U(seed, k, 8771) < 0.25f ? CityLooks.DryLeaf : U(seed, k, 8771) < 0.7f ? CityLooks.LeafDeep : CityLooks.Leaf, seed * 31 + k);
        }
        if (height > 6f) HomeParts.Coconuts(r, On(top.x + way.x * 0.35f, top.z + way.y * 0.35f), 3 + seed % 4, seed);
    }

    void Frond(KitRecipe r, Grown g, Vector3 root, float turn, float reach, string look, int seed)
    {
        var way = HomeVillageSite.Compass(turn);
        var side = new Vector2(way.y, -way.x);
        const int pairs = 9;
        Vector3 Rib(float s)
        {
            var p = new Vector2(root.x, root.z) + way * (reach * s) + side * (0.12f * reach * Mathf.Sin(s * 2.4f) * (U(seed, 1, 8773) - 0.5f));
            float g0 = ground(p.x, p.y);
            return new Vector3(p.x, Mathf.Lerp(root.y, g0 + 0.05f + 0.1f * Mathf.Sin(s * 3f) * U(seed, 2, 8773), Mathf.Clamp01(s * 2.2f)), p.y);
        }
        if (CutLeaves.On)
        {
            HomeSprays.Fallen(r, root, Rib, reach, seed);
            return;
        }
        var skin = g.Of(look);
        for (int k = 0; k < pairs; k++)
        {
            float s = 0.12f + 0.86f * k / pairs, wide = reach * 0.24f * Mathf.Sin(Mathf.PI * Mathf.Pow(Mathf.Min(1f, s * 0.95f + 0.04f), 0.8f)) + 0.05f;
            Vector3 p = Rib(s), q = Rib(Mathf.Min(1f, s + 0.075f));
            foreach (float e in new[] { -1f, 1f })
            {
                var t = new Vector2(p.x, p.z) + side * (e * wide) + way * (wide * 0.6f);
                HomeParts.Face(skin, p, q, new Vector3(t.x, Mathf.Max(ground(t.x, t.y) + 0.02f, p.y - 0.12f), t.y), Vector3.up);
            }
        }
    }

    public void Banana(KitRecipe r, Vector2 foot, float turn, float high, int seed)
    {
        var g = new Grown(r);
        var way = HomeVillageSite.Compass(turn);
        float stump = 0.35f + 0.4f * U(seed, 1, 8781);
        var end = foot + way * (high * 0.62f);
        var stem = new List<Vector3> { On(foot.x, foot.y, -0.1f), On(foot.x, foot.y, stump * 0.75f) };
        for (int i = 0; i <= 8; i++)
        {
            float t = i / 8f;
            var p = foot + way * (0.05f + (high * 0.62f - 0.05f) * t);
            stem.Add(On(p.x, p.y, Mathf.Lerp(stump, 0.07f, Mathf.Pow(t, 0.6f)) + 0.05f * Mathf.Sin(Mathf.PI * t)));
        }
        g.Tube(stem, t => Mathf.Lerp(0.13f, 0.06f, t) * (Mathf.Abs(t - 0.2f) < 0.06f ? 0.7f : 1f), 7, (i, j) => (i + j) % 3 == 0 ? CityLooks.LeafLight : CityLooks.OldPlait);
        for (int k = 0; k < 6; k++) Frond(r, g, On(end.x, end.y, 0.1f), turn + (k - 2.5f) * 34f, high * (0.4f + 0.2f * U(seed, k, 8783)), k % 3 == 0 ? CityLooks.LeafLight : k % 3 == 1 ? CityLooks.Leaf : CityLooks.OldPlait, seed * 7 + k);
    }

    public static void Caught(KitRecipe r, Vector3 on, float reach, string look, int seed)
    {
        var g = new Grown(r);
        g.Sheet(9, 3, (i, j) =>
        {
            float a = 6.2832f * (i % 9) / 9f, out_ = (j == 0 ? 0.1f : j == 1 ? 0.5f : j == 2 ? 0.62f : 0.4f) * reach * (0.75f + 0.5f * U(seed, i % 9 + j * 9, 8791));
            return on + new Vector3(Mathf.Sin(a) * out_, (j == 0 ? 0.2f : j == 1 ? 0.12f : j == 2 ? -0.3f : -0.75f) * reach * (0.8f + 0.4f * U(seed, i % 9, 8793)), Mathf.Cos(a) * out_ * 0.7f);
        }, (i, j) => Straw(look, seed, i + j * 9), true);
        for (int k = 0; k < 12; k++) HomeParts.Blade(g, Straw(look, seed, 50 + k), on + HomeParts.Way(30f * k) * (0.35f * reach), HomeParts.Way(30f * k + 20f) * 0.35f + Vector3.down, reach * (0.7f + 0.8f * U(seed, k, 8795)), 0.07f, 0.1f, 3);
    }

    public void RainPot(KitRecipe r, Vector2 at, float size, string look)
    {
        var foot = On(at.x, at.y);
        var g = new Grown(r);
        HomeParts.Lathe(g, foot, new[] { new Vector2(0.01f, 0.01f), new Vector2(0.2f, 0f), new Vector2(0.34f, 0.16f), new Vector2(0.38f, 0.34f), new Vector2(0.3f, 0.5f), new Vector2(0.27f, 0.56f), new Vector2(0.31f, 0.6f), new Vector2(0.27f, 0.6f), new Vector2(0.255f, 0.53f) }, size, 16, look);
        g.Sheet(16, 1, (i, j) => foot + (j == 0 ? HomeParts.Way(22.5f * i) * (0.262f * size) : Vector3.zero) + Vector3.up * (0.545f * size), (_, _) => CityLooks.Tidepool, true, true);
        r.Add(SolidShape.Dome, CityLooks.Flame, foot + new Vector3(0.09f, 0.548f, 0.05f) * size, new Vector3(0.05f, 0.012f, 0.04f), Quaternion.identity);
    }
}
