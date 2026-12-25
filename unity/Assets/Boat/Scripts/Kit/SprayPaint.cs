using System;
using System.Threading.Tasks;
using UnityEngine;

// The sheets of pictures the cut leaves are cut from (#1709, -cut-leaves), drawn from numbers, each when first asked for (the second sheet's pictures: SprayPaintGreens.cs, the third's: SprayPaintShore.cs, the fourth's: SprayPaintPalms.cs). The first: scarlet flowers over ferny leaves, the same with more gold, the flame tree's fronds alone, a bush's twig bare and in two kinds of flower, a whole taro leaf and a torn one with a strip of stalk beside it; each leaf with its veins, its two halves lit apart, holes and bites here and there, and its shade on the leaf under it. Its fourth channel is the edge, a half on the outline; each smaller copy of the sheet keeps the same share of every picture inside the outline, so a far crown is as thick as a near one.
public sealed partial class SprayPaint
{
    public const int Wide = CutLeaves.Across * CutLeaves.Tile, High = CutLeaves.Down * CutLeaves.Tile, Mips = 8;
    const int T = CutLeaves.Tile;
    const float Soft = 3f, Ring = 3f, Shaded = 7f;

    readonly Color[] tile = new Color[T * T];
    readonly int seed;
    int turn;

    static readonly Color[][][] sheets = new Color[CutLeaves.Sheets][][];
    static readonly object[] painting = Array.ConvertAll(new int[CutLeaves.Sheets], _ => new object());

    SprayPaint(int seed, Color ground)
    {
        this.seed = seed;
        ground.a = 0f;
        Array.Fill(tile, ground);
    }

    public static Color[][] Sheet(int which)
    {
        lock (painting[which]) return sheets[which] ??= Smaller(Whole(which));
    }

    public static void LetGo(int which)
    {
        lock (painting[which]) sheets[which] = null;
    }

    static Color Look(string look) => KitMesh.ColourOf(look).linear;

    static Color[] Whole(int which)
    {
        Color flame = Look(CityLooks.Flame), deep = Look(CityLooks.FlameDeep), gold = Look(CityLooks.FlameGold), coral = Look(CityLooks.Coral), leaf = Look(CityLooks.Leaf), light = Look(CityLooks.LeafLight), dark = Look(CityLooks.LeafDeep);
        var under = dark * 0.45f;
        var tiles = new SprayPaint[CutLeaves.Each];
        Parallel.For(0, tiles.Length, k =>
        {
            var spray = (LeafSpray)(which * CutLeaves.Each + k);
            var p = tiles[k] = new SprayPaint(9900 + (int)spray * 37, spray is LeafSpray.Flowers or LeafSpray.FlowersGold or LeafSpray.FallenPetals ? deep * 0.5f : under);
            switch (spray)
            {
                case LeafSpray.Flowers: p.Fronds(6, leaf, light, dark); p.Flowers(168, flame, deep, gold, 0.06f); break;
                case LeafSpray.FlowersGold: p.Fronds(6, leaf, light, dark); p.Flowers(124, flame, deep, gold, 0.26f); break;
                case LeafSpray.Fronds: p.Fronds(8, leaf, light, dark); break;
                case LeafSpray.Broad: p.Twig(leaf, light, dark, null, gold); break;
                case LeafSpray.BroadGold: p.Twig(leaf, light, dark, gold, flame); break;
                case LeafSpray.BroadCoral: p.Twig(leaf, light, dark, coral, gold); break;
                case LeafSpray.Taro: case LeafSpray.TaroTorn: p.Taro(spray == LeafSpray.TaroTorn); break;
                case < LeafSpray.CaneLeaf: p.Greens(spray); break;
                case < LeafSpray.PalmFrond: p.Shore(spray); break;
                default: p.Palms(spray); break;
            }
        });
        var all = new Color[Wide * High];
        for (int k = 0; k < tiles.Length; k++)
            for (int y = 0; y < T; y++) Array.Copy(tiles[k].tile, y * T, all, (k / CutLeaves.Across * T + y) * Wide + k % CutLeaves.Across * T, T);
        return all;
    }

    float U() => 0.5f + 0.5f * KitNoise.Hash(seed, turn++, 9931);

    float U(float from, float to) => Mathf.Lerp(from, to, U());

    void Lay(Vector2 lo, Vector2 hi, Func<float, float, (float outside, Color colour)> shape)
    {
        int x0 = Mathf.Max(2, Mathf.FloorToInt(lo.x - Shaded)), x1 = Mathf.Min(T - 3, Mathf.CeilToInt(hi.x + Shaded)), y0 = Mathf.Max(2, Mathf.FloorToInt(lo.y - Shaded)), y1 = Mathf.Min(T - 3, Mathf.CeilToInt(hi.y + Shaded));
        for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
            {
                var (outside, colour) = shape(x + 0.5f, y + 0.5f);
                if (outside >= Shaded) continue;
                var was = tile[y * T + x];
                float a = Mathf.Clamp01(0.5f - outside / Soft), over = was.a > 0.5f ? Mathf.Clamp01(0.5f - outside) : outside < Ring ? 1f : 0f;
                float shade = Mathf.Lerp(0.55f, 1f, Mathf.Clamp01(outside / Shaded));
                var c = Color.Lerp(new Color(was.r * shade, was.g * shade, was.b * shade), colour, over);
                c.a = Mathf.Max(was.a, a);
                tile[y * T + x] = c;
            }
    }

    static Vector2 Toward(float a) => new(Mathf.Cos(a), Mathf.Sin(a));

    void Stroke(Vector2 a, Vector2 b, float thick, float thin, Color c)
    {
        var d = b - a;
        float l = d.magnitude;
        if (l < 0.01f) return;
        d /= l;
        float r = Mathf.Max(thick, thin);
        Lay(Vector2.Min(a, b) - Vector2.one * r, Vector2.Max(a, b) + Vector2.one * r, (x, y) =>
        {
            var p = new Vector2(x, y) - a;
            float t = Mathf.Clamp(Vector2.Dot(p, d), 0f, l), side = d.x * p.y - d.y * p.x, w = Mathf.Lerp(thick, thin, t / l);
            return ((p - d * t).magnitude - w, c * (1f + 0.35f * Mathf.Clamp(side / w, -1f, 1f)));
        });
    }

    void Leaf(Vector2 foot, float way, float length, float half, Color colour, Color vein, float hurt)
    {
        Vector2 d = Toward(way), s = new(-d.y, d.x), end = foot + d * length;
        float bend = U(-0.16f, 0.16f) * length, lit = U(0.78f, 1.2f), side = U() < 0.5f ? 1f : -1f, holeAt = U(0.3f, 0.75f) * length, holeOut = U(-0.5f, 0.5f) * half, hole = U() < hurt ? U(2.5f, 6f) : 0f, biteAt = U(0.3f, 0.8f), bite = U() < hurt ? U(0.3f, 0.7f) : 0f, wave = U(0f, 6f);
        var reach = Vector2.one * (half + Mathf.Abs(bend));
        Lay(Vector2.Min(foot, end) - reach, Vector2.Max(foot, end) + reach, (x, y) =>
        {
            var p = new Vector2(x, y) - foot;
            float along = Vector2.Dot(p, d), t = Mathf.Clamp01(along / length), out_ = Vector2.Dot(p, s) - bend * t * t;
            float h = half * Mathf.Pow(Mathf.Max(0f, Mathf.Sin(Mathf.PI * Mathf.Pow(t, 0.78f))), 0.72f) * (1f + 0.05f * Mathf.Sin(t * 26f + wave)) * (1f - bite * Mathf.Clamp01(1f - Mathf.Abs(t - biteAt) * 12f) * (out_ * side > 0f ? 1f : 0f));
            float outside = Mathf.Max(Mathf.Abs(out_) - h, Mathf.Max(-along, along - length));
            if (hole > 0f) outside = Mathf.Max(outside, hole - new Vector2(along - holeAt, out_ - holeOut).magnitude);
            float rib = Mathf.Clamp01(1.4f - Mathf.Abs(out_) / Mathf.Max(0.6f, 0.05f * half) * 0.7f), ribs = Mathf.Repeat((along - Mathf.Abs(out_) * 0.9f) / Mathf.Max(5f, length * 0.095f), 1f), veins = Mathf.Clamp01(1f - Mathf.Abs(ribs - 0.5f) * 7f) * 0.3f;
            float tone = lit * (out_ * side > 0f ? 1.14f : 0.84f) * (1f + 0.16f * (ribs - 0.5f)) * Mathf.Lerp(0.72f, 1f, Mathf.Clamp01(-outside / 4f)) * (0.86f + 0.24f * t) * (1f + 0.1f * KitNoise.Noise(x * 0.09f, y * 0.09f, seed));
            return (outside, Color.Lerp(colour * tone, vein * lit, Mathf.Max(rib * 0.75f, veins)));
        });
    }

    void Fronds(int count, Color leaf, Color light, Color dark)
    {
        for (int k = 0; k < count; k++)
        {
            float fan = count == 1 ? 0f : (k * 2.618f % 1f - 0.5f) * 1.75f, length = U(0.64f, 0.93f) * T * (1f - 0.3f * fan * fan);
            Vector2 foot = new(T * (0.5f + 0.05f * fan), T * 0.02f), at = foot;
            float way = Mathf.PI * 0.5f - fan * 0.8f + U(-0.12f, 0.12f), bend = -fan * 0.4f + U(-0.35f, 0.35f);
            int parts = 17;
            var tone = Color.Lerp(Color.Lerp(dark, leaf, U(0.2f, 1f)), light, U(0f, 0.42f)) * U(0.8f, 1.12f);
            for (int j = 0; j < parts; j++)
            {
                float t = j / (parts - 1f), a = way + bend * t;
                var next = at + Toward(a) * (length / parts);
                Stroke(at, next, 2.4f - 1.6f * t, 2.2f - 1.6f * t, Color.Lerp(tone, light, 0.35f));
                float pinna = length * 0.27f * Mathf.Pow(Mathf.Sin(Mathf.PI * (0.13f + 0.8f * t)), 0.7f);
                if (j > 1)
                    foreach (float s in new[] { -1f, 1f }) Pinna(next, a + s * U(0.85f, 1.1f), pinna * U(0.85f, 1.1f), tone * U(0.82f, 1.2f), light);
                at = next;
            }
        }
    }

    void Pinna(Vector2 foot, float way, float length, Color colour, Color light)
    {
        const float Step = 6.2f;
        int pairs = Mathf.Max(2, Mathf.FloorToInt(length / Step));
        float droop = U(-0.25f, 0.25f);
        var at = foot;
        for (int k = 0; k < pairs; k++)
        {
            float t = (k + 1f) / pairs, a = way + droop * t, l = 11.5f * Mathf.Pow(Mathf.Sin(Mathf.PI * (0.2f + 0.68f * t)), 0.6f);
            var next = at + Toward(a) * Step;
            foreach (float s in new[] { -1f, 1f }) Leaflet(next, a + s * 1.12f, l, 2.9f, colour * (s > 0f ? 1.12f : 0.86f) * U(0.86f, 1.12f));
            at = next;
        }
        Stroke(foot, at, 0.9f, 0.5f, Color.Lerp(colour, light, 0.4f));
    }

    void Leaflet(Vector2 foot, float way, float length, float half, Color colour)
    {
        Vector2 d = Toward(way), end = foot + d * length;
        Lay(Vector2.Min(foot, end) - Vector2.one * half, Vector2.Max(foot, end) + Vector2.one * half, (x, y) =>
        {
            var p = new Vector2(x, y) - foot;
            float along = Vector2.Dot(p, d), out_ = Mathf.Abs(d.x * p.y - d.y * p.x), t = Mathf.Clamp01(along / length);
            return (Mathf.Max(out_ - half * Mathf.Sqrt(Mathf.Max(0f, 4f * t * (1f - t))), Mathf.Max(-along, along - length)), colour * (0.9f + 0.2f * t));
        });
    }

    static float HalfAt(float v) => v < 0.5f ? Mathf.Lerp(CutLeaves.HalfWide[0], CutLeaves.HalfWide[1], v * 2f) : Mathf.Lerp(CutLeaves.HalfWide[1], CutLeaves.HalfWide[2], v * 2f - 1f);

    void Flowers(int count, Color flame, Color deep, Color gold, float golden)
    {
        for (int k = 0; k < count; k++)
        {
            float v = 0.94f - 0.66f * Mathf.Pow((k + 0.5f) / count, 0.85f), r = U(19f, 27f), half = HalfAt(v) - r / T - 0.02f, x = 0.5f + half * Mathf.Sin(k * 2.39996f + U(-0.4f, 0.4f)) * U(0.55f, 1f);
            float pick = U();
            var c = pick < golden ? Color.Lerp(gold, flame, 0.4f) : pick < golden + 0.46f ? deep : flame;
            Flower(new Vector2(x * T, v * T + U(-10f, 10f)), r, c * U(0.84f, 1.14f), gold, U() < 0.8f);
        }
    }

    void Flower(Vector2 at, float r, Color petal, Color gold, bool open)
    {
        float turned = U(0f, 6.28f), flat = U(0.62f, 1f), lean = U(0f, 6.28f), wave = U(0f, 6f);
        int petals = open ? 5 : 3, streaked = (int)U(0f, petals);
        Vector2 across = Toward(lean), up = new(-across.y, across.x);
        for (int k = 0; k < petals; k++)
        {
            float a = turned + k * 2f * Mathf.PI / petals + U(-0.14f, 0.14f), lit = U(0.8f, 1.16f);
            Vector2 d = Toward(a), s = new(-d.y, d.x);
            bool pale = k == streaked;
            Lay(at - Vector2.one * r, at + Vector2.one * r, (x, y) =>
            {
                var q = new Vector2(x, y) - at;
                var p = across * Vector2.Dot(q, across) + up * (Vector2.Dot(q, up) / flat);
                float along = Vector2.Dot(p, d) / r, out_ = Vector2.Dot(p, s) / r, t = Mathf.Clamp01(along);
                float h = 0.43f * Mathf.Pow(t, 0.8f) * Mathf.Sqrt(Mathf.Max(0f, 1f - Mathf.Pow(t, 6f))) + 0.05f, ruffle = 0.035f * Mathf.Sin(out_ * 22f + wave + k);
                float outside = Mathf.Max(Mathf.Abs(out_) - h, Mathf.Max(-along, along - 0.94f + ruffle)) * r * flat;
                float crease = Mathf.Clamp01(1f - Mathf.Abs(out_) * 9f) * 0.2f, tone = lit * (0.7f + 0.42f * t) * (1f - crease) * Mathf.Lerp(0.78f, 1f, Mathf.Clamp01(-outside / 2.5f));
                var c = pale ? Color.Lerp(gold * 1.1f, petal, Mathf.Clamp01(Mathf.Abs(out_) * 5f - 0.2f + t * 0.4f)) : petal;
                return (outside, Color.Lerp(gold * 0.8f, c, Mathf.Clamp01(t * 4f)) * tone);
            });
        }
        if (!open) return;
        for (int k = 0; k < 4; k++)
        {
            var tip = at + Toward(turned + 1.3f + 0.35f * k) * (r * U(0.35f, 0.6f));
            Stroke(at, tip, 0.7f, 0.6f, petal * 1.1f);
            Stroke(tip, tip + Vector2.right * 0.8f, 1.5f, 1.5f, gold * 0.7f);
        }
    }

    void Twig(Color leaf, Color light, Color dark, Color? flower, Color eye)
    {
        var bark = Color.Lerp(dark, KitMesh.ColourOf(CityLooks.TreeBark).linear, 0.6f);
        var foot = new Vector2(T * 0.5f, T * 0.02f);
        const int Shoots = 6;
        for (int layer = 0; layer < 2; layer++)
            for (int k = 0; k < Shoots; k++)
            {
                float fan = ((k + 0.5f * layer) / (Shoots - 1f) - 0.5f) * 1.8f + U(-0.14f, 0.14f), length = T * (0.88f - 0.2f * fan * fan) * (layer == 0 ? U(0.78f, 1f) : U(0.5f, 0.86f)), way = Mathf.PI * 0.5f - fan * 0.78f, bend = -0.25f * fan + U(-0.4f, 0.4f);
                var at = foot + Vector2.right * (fan * 0.02f * T);
                const int Joints = 6;
                for (int j = 0; j < Joints; j++)
                {
                    float t = (j + 1f) / Joints, a = way + bend * t;
                    var next = at + Toward(a) * (length / Joints);
                    Stroke(at, next, 3.6f - 2.4f * t, 3.2f - 2.4f * t, bark);
                    at = next;
                    if (j == 0) continue;
                    var tone = Color.Lerp(Color.Lerp(dark, leaf, U(0.1f, 1f)), light, layer * 0.18f + U(0f, 0.34f) * t);
                    foreach (float s in new[] { -1f, 1f }) Leaf(at, a + s * U(0.45f, 1.25f), Held(at, U(44f, 88f)), U(12f, 20f), tone * U(0.86f, 1.14f), light, 0.16f);
                }
                Leaf(at, way + bend, Held(at, U(58f, 80f)), 17f, Color.Lerp(leaf, light, 0.4f), light, 0.05f);
                if (flower is { } petal && layer == 1 && k % 2 == 1 || flower != null && layer == 0 && k % 3 == 0) Flower(at + new Vector2(U(-14f, 14f), -U(10f, 40f)), U(26f, 36f), flower.Value * U(0.9f, 1.1f), eye, true);
            }
    }

    static float Held(Vector2 at, float length) => Mathf.Max(26f, Mathf.Min(length, Mathf.Min(T * (HalfAt(at.y / T) + 0.04f) - Mathf.Abs(at.x - T * 0.5f), T * 1.02f - at.y) + 14f));

    static readonly Vector2[] Heart = { new(0f, 0.76f), new(0.035f, 0.83f), new(0.075f, 0.915f), new(0.15f, 0.965f), new(0.24f, 0.955f), new(0.325f, 0.89f), new(0.385f, 0.78f), new(0.41f, 0.65f), new(0.39f, 0.51f), new(0.33f, 0.375f), new(0.24f, 0.245f), new(0.13f, 0.125f), new(0f, 0.02f) };
    const float Middle = CutLeaves.TaroMiddle, HeldAt = CutLeaves.TaroHeld;

    void Taro(bool torn)
    {
        Color lit = IslandPlantPalette.TaroLit, deep = IslandPlantPalette.TaroDeep, rib = IslandPlantPalette.TaroRib, stalk = IslandPlantPalette.TaroStalk;
        const int Fine = 5;
        var rim = new System.Collections.Generic.List<Vector2>();
        foreach (float s in new[] { 1f, -1f })
            for (int i = 0; i < (Heart.Length - 1) * Fine; i++)
            {
                int k = s > 0f ? i / Fine : Heart.Length - 1 - i / Fine, way = s > 0f ? 1 : -1;
                Vector2 At(int j) => j < 0 ? new Vector2(-Heart[1].x, Heart[1].y) : j >= Heart.Length ? new Vector2(-Heart[^2].x, Heart[^2].y) : Heart[j];
                float t = i % Fine / (float)Fine;
                Vector2 a = At(k - way), b = At(k), c = At(k + way), d = At(k + 2 * way);
                var p = 0.5f * (2f * b + (c - a) * t + (2f * a - 5f * b + 4f * c - d) * (t * t) + (3f * b - a - 3f * c + d) * (t * t * t));
                float wave = 1f + 0.018f * Mathf.Sin(i * 0.55f + s) + 0.012f * Mathf.Sin(i * 1.3f + 2f * s);
                rim.Add(new Vector2(Middle + s * p.x * wave, p.y) * T);
            }
        var held = new Vector2(Middle, HeldAt) * T;
        var tears = new (Vector2 from, Vector2 to, float wide)[torn ? 5 : 1];
        for (int k = 0; k < tears.Length; k++)
        {
            float side = k % 2 == 0 ? 1f : -1f, y = torn ? 0.2f + 0.13f * k : 0.42f;
            tears[k] = (new Vector2(Middle + side * 0.46f, y - 0.07f) * T, new Vector2(Middle + side * (torn ? U(0.13f, 0.27f) : 0.3f), y + U(0.02f, 0.08f)) * T, torn ? U(9f, 20f) : 7f);
        }
        var holes = new (Vector2 at, float r)[torn ? 9 : 2];
        for (int k = 0; k < holes.Length; k++) holes[k] = (new Vector2(Middle + U(-0.25f, 0.25f), U(0.25f, 0.8f)) * T, U(3f, torn ? 11f : 5f));
        Lay(Vector2.zero, new Vector2(T * 0.93f, T), (x, y) =>
        {
            var p = new Vector2(x, y);
            float near = float.MaxValue;
            bool inside = false;
            for (int i = 0, j = rim.Count - 1; i < rim.Count; j = i++)
            {
                Vector2 a = rim[i], e = rim[j] - a, w = p - a;
                near = Mathf.Min(near, (w - e * Mathf.Clamp01(Vector2.Dot(w, e) / Mathf.Max(1e-6f, e.sqrMagnitude))).sqrMagnitude);
                if (a.y > y != rim[j].y > y && x < (rim[j].x - a.x) * (y - a.y) / (rim[j].y - a.y) + a.x) inside = !inside;
            }
            float edge = Mathf.Sqrt(near) * (inside ? -1f : 1f), outside = edge;
            foreach (var (from, to, wide) in tears)
            {
                var d = to - from;
                float t = Mathf.Clamp01(Vector2.Dot(p - from, d) / d.sqrMagnitude);
                outside = Mathf.Max(outside, wide * (1f - t) * (1f + 0.3f * KitNoise.Noise(x * 0.12f, y * 0.12f, seed)) - (p - from - d * t).magnitude);
            }
            foreach (var (at, r) in holes) outside = Mathf.Max(outside, r * (1f + 0.3f * KitNoise.Noise(x * 0.1f, y * 0.1f, seed + 1)) - (p - at).magnitude);
            var o = p - held;
            float half = Mathf.Abs(o.x), along = held.y - y, mid = Mathf.Clamp01(1.25f - half / Mathf.Lerp(4.5f, 1.5f, Mathf.Clamp01(along / (T * 0.7f))));
            float sideways = along + half * 0.62f - half * half * 0.0011f + (o.x > 0f ? 13f : 0f) + 15f * Mathf.Sin(along * 0.021f + (o.x > 0f ? 1f : 2.4f)) + 9f * KitNoise.Noise(x * 0.013f, y * 0.013f, seed + 5), ribs = Mathf.Repeat(sideways / 58f, 1f), wide_ = Mathf.Lerp(0.055f, 0.022f, Mathf.Clamp01(half / 200f));
            float vein = Mathf.Clamp01(1.3f - Mathf.Min(ribs, 1f - ribs) / wide_), fine = Mathf.Clamp01(1f - Mathf.Abs(Mathf.Repeat((along * 0.8f - half * 1.1f) / 13f, 1f) - 0.5f) * 9f) * 0.12f;
            float puff = Mathf.Sin(Mathf.PI * ribs), out_ = Mathf.Clamp01(half / (T * 0.41f)), tone = (0.88f + 0.13f * puff) * (o.x > 0f ? 1.06f : 0.9f) * (1f + 0.12f * KitNoise.Noise(x * 0.02f, y * 0.02f, seed + 2) + 0.06f * KitNoise.Noise(x * 0.2f, y * 0.2f, seed + 3));
            var c = Color.Lerp(deep, lit, Mathf.Clamp01(0.4f + 0.26f * out_ + 0.1f * puff + 0.22f * KitNoise.Noise(x * 0.011f, y * 0.011f, seed + 6))) * tone;
            float dry = torn ? Mathf.Clamp01(1f + outside / 16f + 0.5f * KitNoise.Noise(x * 0.04f, y * 0.04f, seed + 4)) : Mathf.Clamp01(1f + outside / 5f) * 0.4f;
            c = Color.Lerp(c, new Color(0.42f, 0.27f, 0.07f), dry * 0.75f);
            return (outside, Color.Lerp(c, rib, Mathf.Max(mid, Mathf.Max(vein * 0.42f, fine * 0.7f))));
        });
        for (int y = 0; y < T; y++)
            for (int x = Mathf.FloorToInt(T * 0.95f); x < T; x++) tile[y * T + x] = stalk * (0.9f + 0.1f * Mathf.Sin(x * 1.1f)) is var c ? new Color(c.r, c.g, c.b, 1f) : default;
    }

    static float Inside(Color[] all, int wide, int size, int column, int row, float by)
    {
        int n = 0;
        for (int y = row * size; y < (row + 1) * size; y++)
            for (int x = column * size; x < (column + 1) * size; x++)
                if (all[y * wide + x].a * by >= 0.5f) n++;
        return n / (float)(size * size);
    }

    static Color[][] Smaller(Color[] whole)
    {
        var all = new Color[Mips][];
        all[0] = whole;
        for (int m = 1; m < Mips; m++)
        {
            int wide = Wide >> m, high = High >> m, before = wide * 2;
            var from = all[m - 1];
            var into = all[m] = new Color[wide * high];
            for (int y = 0; y < high; y++)
                for (int x = 0; x < wide; x++)
                {
                    float r = 0f, g = 0f, b = 0f, a = 0f, sum = 0f;
                    for (int k = 0; k < 4; k++)
                    {
                        var c = from[(y * 2 + k / 2) * before + x * 2 + k % 2];
                        float w = c.a + 0.02f;
                        (r, g, b, a, sum) = (r + c.r * w, g + c.g * w, b + c.b * w, a + c.a * 0.25f, sum + w);
                    }
                    into[y * wide + x] = new Color(r / sum, g / sum, b / sum, a);
                }
        }
        for (int m = 1; m < Mips; m++)
        {
            int size = T >> m;
            for (int k = 0; k < CutLeaves.Across * CutLeaves.Down; k++)
            {
                int column = k % CutLeaves.Across, row = k / CutLeaves.Across;
                float share = Inside(whole, Wide, T, column, row, 1f), low = 0.25f, high = 4f;
                for (int i = 0; i < 12; i++)
                {
                    float by = (low + high) * 0.5f;
                    if (Inside(all[m], Wide >> m, size, column, row, by) < share) low = by;
                    else high = by;
                }
                for (int y = row * size; y < (row + 1) * size; y++)
                    for (int x = column * size; x < (column + 1) * size; x++) all[m][y * (Wide >> m) + x].a = Mathf.Clamp01(all[m][y * (Wide >> m) + x].a * high);
            }
        }
        return all;
    }
}
