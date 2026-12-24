using System;
using UnityEngine;
using static IslandPlantPalette;

// The second sheet of the cut leaves' pictures (#1709): a twig of each of home's trees (breadfruit's great lobed leaves, candlenut dusted pale with its bloom, the hill tree's glossy whorls, the small close leaves of the trees up in the cloud, the great trees' dark ones), and what stands alone: two fern fronds, a banana's leaf whole and torn with two of ti, and fallen petals.
public sealed partial class SprayPaint
{
    struct TwigLook
    {
        public Color deep, lit, fresh, bark;
        public int shoots, joints;
        public float least, most, half, lobes, cut, freshShare, spread;
        public Color? bloom;
        public Color[] mixed;
    }

    void Greens(LeafSpray spray)
    {
        switch (spray)
        {
            case LeafSpray.Breadfruit: Shoots(new TwigLook { deep = BreadDeep, lit = BreadLit, fresh = BreadLit * 1.15f, bark = BreadBark, shoots = 5, joints = 4, least = 96f, most = 146f, half = 0.3f, lobes = 4.2f, cut = 0.62f, freshShare = 0.1f, spread = 1.1f }); break;
            case LeafSpray.Candlenut: Shoots(new TwigLook { deep = NutDeep, lit = NutLit, fresh = NutLit * 1.1f, bark = NutBark, shoots = 6, joints = 4, least = 62f, most = 100f, half = 0.36f, lobes = 1.6f, cut = 0.45f, freshShare = 0.2f, spread = 1f, bloom = NutBloom }); break;
            case LeafSpray.HillLeaf: Shoots(new TwigLook { deep = HillDeep, lit = HillLit, fresh = HillNew, bark = HillBark, shoots = 6, joints = 5, least = 58f, most = 96f, half = 0.24f, freshShare = 0.12f, spread = 1f }); break;
            case LeafSpray.CloudLeaf: Shoots(new TwigLook { deep = CloudDeep, lit = CloudLit, fresh = CloudMoss, bark = HillBark, shoots = 8, joints = 8, least = 30f, most = 48f, half = 0.32f, freshShare = 0.16f, spread = 1.05f }); break;
            case LeafSpray.GreatLeaf: Shoots(new TwigLook { deep = GiantDeep, lit = GiantLit, fresh = UncutLit, bark = UncutBark, shoots = 7, joints = 6, least = 44f, most = 74f, half = 0.27f, freshShare = 0.1f, spread = 1.05f }); break;
            case LeafSpray.FernFronds: Frond(0.25f, FrondDeep, FrondLit, 0.05f); Frond(0.75f, FernDeep, FernLit, -0.05f); break;
            case LeafSpray.Blades:
                Blade(0.16f, 0.142f, 0.34f, GingerDeep, GingerLit, GingerLit * 1.25f, 0);
                Blade(0.48f, 0.142f, 0.34f, GingerDeep, GingerLit, GingerLit * 1.25f, 9);
                Blade(0.735f, 0.092f, 0.85f, Look(CityLooks.FlameDeep) * 0.62f, Look(CityLooks.FlameDeep) * 1.25f, Look(CityLooks.Flame), 0);
                Blade(0.915f, 0.076f, 0.85f, Look(CityLooks.LeafDeep), Look(CityLooks.Leaf) * 1.1f, Look(CityLooks.FlameDeep), 0);
                break;
            default: Petals(); break;
        }
    }

    void Broadleaf(Vector2 foot, float way, float length, in TwigLook l, Color colour, Color vein, float hurt)
    {
        if (l.lobes <= 0f)
        {
            Leaf(foot, way, length, length * l.half, colour, vein, hurt);
            return;
        }
        Vector2 d = Toward(way), s = new(-d.y, d.x), end = foot + d * length;
        float half = length * l.half, bend = U(-0.14f, 0.14f) * length, lit = U(0.8f, 1.16f), side = U() < 0.5f ? 1f : -1f, lobes = l.lobes, cut = l.cut, first = U(0f, 0.25f);
        var reach = Vector2.one * (half + Mathf.Abs(bend));
        Lay(Vector2.Min(foot, end) - reach, Vector2.Max(foot, end) + reach, (x, y) =>
        {
            var p = new Vector2(x, y) - foot;
            float along = Vector2.Dot(p, d), t = Mathf.Clamp01(along / length), out_ = Vector2.Dot(p, s) - bend * t * t, far = Mathf.Abs(out_);
            float lean = Mathf.Clamp01(t - 0.5f * far / length), lobe = Mathf.Repeat(lean * (lobes + 0.4f) - (out_ > 0f ? first : 0.1f), 1f), gulf = 1f - cut * Mathf.Pow(Mathf.Abs(2f * lobe - 1f), 5f) * Mathf.Clamp01(4f - 4.4f * t) * Mathf.Clamp01(8f * t - 0.6f);
            float h = half * Mathf.Pow(Mathf.Max(0f, Mathf.Sin(Mathf.PI * Mathf.Pow(t, lobes > 3f ? 0.92f : lobes > 1f ? 0.62f : 1.7f))), 0.62f) * gulf;
            float outside = Mathf.Max(Mathf.Min(far - h, 0.6f * (far - h)), Mathf.Max(-along, along - length));
            float rib = Mathf.Clamp01(1.5f - far / Mathf.Max(0.8f, 0.045f * half + 1.2f * (1f - t))), ribs = Mathf.Clamp01(1f - Mathf.Abs(lobe - 0.5f) * 14f) * 0.45f * Mathf.Clamp01(1.2f - far / Mathf.Max(1f, h));
            float tone = lit * (out_ * side > 0f ? 1.13f : 0.85f) * (0.9f + 0.18f * Mathf.Sin(Mathf.PI * lobe)) * Mathf.Lerp(0.74f, 1f, Mathf.Clamp01(-outside / 4f)) * (0.86f + 0.22f * t) * (1f + 0.1f * KitNoise.Noise(x * 0.05f, y * 0.05f, seed));
            return (outside, Color.Lerp(colour * tone, vein * lit, Mathf.Max(rib * 0.8f, ribs)));
        });
    }

    void Shoots(TwigLook l)
    {
        var foot = new Vector2(T * 0.5f, T * 0.02f);
        for (int layer = 0; layer < 2; layer++)
            for (int k = 0; k < l.shoots; k++)
            {
                float fan = ((k * 2 % l.shoots + 0.5f * layer) / Mathf.Max(1f, l.shoots - 1f) - 0.5f) * 1.85f * l.spread + U(-0.14f, 0.14f), length = T * (0.94f - 0.62f * l.most / T - 0.2f * fan * fan) * (layer == 0 ? U(0.8f, 1f) : U(0.42f, 0.8f)), way = Mathf.PI * 0.5f - fan * 0.8f, bend = -0.25f * fan + U(-0.35f, 0.35f);
                var at = foot + Vector2.right * (fan * 0.02f * T);
                for (int j = 0; j < l.joints; j++)
                {
                    float t = (j + 1f) / l.joints, a = way + bend * t;
                    var next = at + Toward(a) * (length / l.joints);
                    Stroke(at, next, 4.4f - 3f * t, 4.2f - 3.2f * t, l.bark * (0.55f + 0.25f * layer));
                    at = next;
                    if (j == 0 && l.joints > 3) continue;
                    foreach (float s in new[] { -1f, 1f }) One(at, a + s * U(0.5f, 1.3f), t, layer, l);
                }
                One(at, way + bend + U(-0.2f, 0.2f), 1f, layer, l);
                if (l.bloom is { } petal && k % 2 == layer)
                    for (int i = 0; i < 16; i++)
                    {
                        var bud = at + new Vector2(U(-20f, 20f), U(-26f, 16f));
                        Stroke(bud, bud + Vector2.right * 0.8f, 4.2f, 3.6f, petal * U(0.8f, 1.05f));
                    }
            }
    }

    void One(Vector2 at, float way, float t, int layer, in TwigLook l)
    {
        float length = U(l.least, l.most);
        for (int k = 0; k < 9 && !Fits(at, way, length, length * l.half); k++)
        {
            length *= 0.88f;
            way = Mathf.Lerp(way, at.x > T * 0.5f ? 2.2f : 0.94f, 0.16f);
        }
        if (!Fits(at, way, length, length * l.half)) return;
        var tone = Color.Lerp(l.deep, l.lit, Mathf.Clamp01(U(0.02f, 0.6f) + 0.2f * layer + 0.18f * t));
        if (layer == 1 && U() < l.freshShare * (0.4f + t)) tone = Color.Lerp(tone, l.fresh, 0.75f);
        if (l.mixed is { } many) tone = Color.Lerp(many[(int)U(0f, many.Length - 0.01f)], many[(int)U(0f, many.Length - 0.01f)], U(0f, 0.5f));
        Broadleaf(at, way, length, l, tone * (layer == 0 ? U(0.62f, 0.86f) : U(0.9f, 1.12f)), Color.Lerp(l.lit, l.fresh, 0.5f) * 1.1f, 0.14f);
    }

    static bool Fits(Vector2 at, float way, float length, float half)
    {
        Vector2 d = Toward(way), s = new(-d.y, d.x);
        foreach (var p in new[] { at + d * length, at + d * (length * 0.55f) + s * half, at + d * (length * 0.55f) - s * half })
            if (p.y < 5f || p.y > T - 8f || Mathf.Abs(p.x - T * 0.5f) > T * HalfAt(p.y / T) - 5f) return false;
        return true;
    }

    void Frond(float middle, Color deep, Color lit, float bent)
    {
        const int Pairs = 25;
        var at = new Vector2(T * middle, T * 0.015f);
        for (int j = 0; j < Pairs; j++)
        {
            float t = (j + 1f) / Pairs, a = Mathf.PI * 0.5f + bent * Mathf.Sin(3f * t);
            var next = at + Toward(a) * (T * 0.93f / Pairs);
            Stroke(at, next, 3.4f - 2.6f * t, 3.3f - 2.7f * t, Color.Lerp(deep, lit, 0.55f));
            at = next;
            if (j < 2) continue;
            float reach = T * 0.232f * Mathf.Pow(Mathf.Sin(Mathf.PI * Mathf.Pow(Mathf.Clamp01(0.05f + 0.94f * t), 0.62f)), 0.95f);
            foreach (float s in new[] { -1f, 1f })
            {
                if (U() < 0.03f) continue;
                Pinna(at, a - s * U(1.12f, 1.26f), reach * U(0.86f, 1.02f), Color.Lerp(deep, lit, Mathf.Clamp01(0.25f + 0.4f * t + U(-0.15f, 0.2f))) * (s > 0f ? 1.08f : 0.9f), lit);
            }
        }
    }

    void Blade(float middle, float wide, float blunt, Color deep, Color lit, Color rib, int torn)
    {
        var tears = new (float at, float side, float deep, float wide)[torn];
        for (int k = 0; k < torn; k++) tears[k] = (T * (0.12f + 0.8f * (k + U(0f, 0.8f)) / torn), k % 2 == 0 ? 1f : -1f, U(0.1f, 0.5f), U(7f, 20f));
        float half = wide * T, centre = middle * T;
        Lay(new Vector2(centre - half, 0f), new Vector2(centre + half, T), (x, y) =>
        {
            float t = Mathf.Clamp01((y / T - 0.03f) / 0.94f), o = x - centre - 3f * Mathf.Sin(t * 5f), far = Mathf.Abs(o);
            float h = half * 0.94f * Mathf.Pow(Mathf.Max(0f, Mathf.Sin(Mathf.PI * Mathf.Pow(t, 0.72f))), blunt) * (1f + 0.02f * Mathf.Sin(t * 60f)), stalk = 4.5f * Mathf.Clamp01(1f - 6f * t);
            float outside = Mathf.Max(far - Mathf.Max(h, stalk), Mathf.Max(T * 0.012f - y, y - T * 0.985f)), slope = y - far * 0.34f;
            foreach (var (at, side, from, wide_) in tears)
                if (o * side > 0f) outside = Mathf.Max(outside, wide_ * Mathf.Clamp01((far / half - from) / (1f - from)) * (far / half > from ? 1f : 0f) - Mathf.Abs(slope - at) - (far / half > from ? 0f : 99f));
            float lines = 0.5f + 0.5f * Mathf.Sin(slope * 1.15f), broad = 0.6f * KitNoise.Noise(slope * 0.022f, o > 0f ? 3f : 7f, seed) + 0.25f * KitNoise.Noise(slope * 0.12f, o > 0f ? 13f : 17f, seed), mid = Mathf.Clamp01(1.4f - far / Mathf.Lerp(5f, 1.4f, t));
            float tone = (o > 0f ? 1.1f : 0.86f) * (0.94f + 0.09f * lines) * (1f + 0.16f * broad) * Mathf.Lerp(0.8f, 1f, Mathf.Clamp01(-outside / 4f));
            var c = Color.Lerp(deep, lit, Mathf.Clamp01(0.42f + 0.3f * broad + 0.25f * far / half)) * tone;
            if (torn > 0) c = Color.Lerp(c, new Color(0.42f, 0.27f, 0.07f), 0.7f * Mathf.Clamp01(1f + outside / 6f) * Mathf.Clamp01(0.6f + broad));
            return (outside, Color.Lerp(c, rib, mid * 0.85f));
        });
    }

    void Petals()
    {
        Color flame = Look(CityLooks.Flame), deep = Look(CityLooks.FlameDeep), gold = Look(CityLooks.FlameGold), dry = Look(CityLooks.DryLeaf);
        for (int k = 0; k < 44; k++)
        {
            var quarter = new Vector2(k % 2, k / 2 % 2) * (T * 0.5f);
            var at = quarter + new Vector2(U(0.13f, 0.87f), U(0.13f, 0.87f)) * (T * 0.5f);
            float pick = U(), way = U(0f, 6.28f), length = U(20f, 30f);
            if (pick < 0.16f)
            {
                Leaflet(at, way, U(12f, 20f), 3.4f, dry * U(0.7f, 1.1f));
                continue;
            }
            Leaf(at, way, length, length * U(0.3f, 0.46f), (pick < 0.62f ? flame : pick < 0.9f ? deep : gold) * U(0.72f, 1.08f), deep * 0.7f, 0.2f);
        }
    }
}
