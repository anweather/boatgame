using System;
using UnityEngine;
using static IslandPlantPalette;

// The fourth sheet of the cut leaves' pictures (#1709), each of which stands alone: a palm's feather, green and its older neighbour going gold; one dead and brown, one torn; the spider lily's long leaves and two heads of its thin white flowers; a stem of violet orchids and one of gold; four lengths of the beach's morning glory creeping over sand, two in flower; two tufts of sea grass; two broken twigs a storm has stripped, a few rags of leaf left on them; and four rags of stranded weed.
public sealed partial class SprayPaint
{
    void Palms(LeafSpray spray)
    {
        switch (spray)
        {
            case LeafSpray.PalmFrond: Feather(0.25f, 0.02f, 0.2f, 0.02f); Feather(0.75f, 0.12f, 0.4f, 0.07f); break;
            case LeafSpray.PalmOld: Feather(0.25f, 0.86f, 0.99f, 0.26f); Feather(0.75f, 0.45f, 0.8f, 0.24f); break;
            case LeafSpray.Lily:
                for (int k = 0; k < 3; k++) Blade(0.083f + 0.166f * k, 0.066f, 0.34f, LilyDeep * (0.8f + 0.15f * k), LilyLit, LilyLit * 1.15f, k == 1 ? 3 : 0);
                Umbel(0.25f);
                Umbel(0.75f);
                break;
            case LeafSpray.OrchidSpray: Orchids(0.25f, OrchidViolet); Orchids(0.75f, OrchidGold); break;
            case LeafSpray.Glory: for (int k = 0; k < 4; k++) Creeps(k, k < 2); break;
            case LeafSpray.SeaTuft: Tuft(0.25f, 0.14f); Tuft(0.75f, 0.4f); break;
            case LeafSpray.StormTwig: Stripped(0.25f); Stripped(0.75f); break;
            default: for (int k = 0; k < 4; k++) Stranded(k); break;
        }
    }

    void Bowed(Vector2 at, float way, float bend, float length, float thick, float thin, Color low, Color tip, int parts, float blade = 0f)
    {
        var line = new Vector2[parts + 1];
        line[0] = at;
        Vector2 lo = at, hi = at;
        for (int j = 0; j < parts; j++)
        {
            line[j + 1] = line[j] + Toward(way + bend * ((j + 0.5f) / parts)) * (length / parts);
            (lo, hi) = (Vector2.Min(lo, line[j + 1]), Vector2.Max(hi, line[j + 1]));
        }
        Lay(lo - Vector2.one * thick, hi + Vector2.one * thick, (x, y) =>
        {
            var p = new Vector2(x, y);
            float near = float.MaxValue, along = 0f, side = 0f;
            for (int j = 0; j < parts; j++)
            {
                Vector2 d = line[j + 1] - line[j], q = p - line[j];
                float u = Mathf.Clamp01(Vector2.Dot(q, d) / Mathf.Max(d.sqrMagnitude, 1e-6f)), off = (q - d * u).magnitude;
                if (off >= near) continue;
                (near, along, side) = (off, (j + u) / parts, Mathf.Sign(d.x * q.y - d.y * q.x));
            }
            float w = Mathf.Lerp(thick, thin, along) * (blade > 0f ? Mathf.Lerp(1f, Mathf.Clamp01(0.35f + 3.2f * along) * Mathf.Clamp01(5f * (1.04f - along)), blade) : 1f);
            float crease = Mathf.Clamp01(1.2f - near * 1.1f) * 0.16f;
            return (near - w, Color.Lerp(low, tip, along) * (1f + 0.24f * side * Mathf.Clamp01(near / Mathf.Max(w, 0.5f)) + crease));
        });
    }

    void Feather(float middle, float young, float old, float torn)
    {
        const int Leaflets = 47;
        Vector2 Rib(float t) => new(T * (middle + 0.008f * Mathf.Sin(3.1f * t)), T * Mathf.Lerp(0.012f, 0.93f, t));
        foreach (float s in new[] { -1f, 1f })
        {
            int gone = 0;
            for (int k = 0; k < Leaflets; k++)
            {
                float t = Mathf.Lerp(0.085f, 0.985f, (k + 0.5f + U(-0.15f, 0.15f)) / Leaflets);
                if (gone > 0 || U() < torn * 0.35f)
                {
                    gone = gone > 0 ? gone - 1 : (int)U(0f, 3f);
                    continue;
                }
                float open = Mathf.Lerp(1.12f, 0.3f, Mathf.Pow(t, 1.2f)) + U(-0.07f, 0.07f), out_ = T * 0.232f * Mathf.Pow(Mathf.Sin(Mathf.PI * (0.11f + 0.84f * t)), 0.55f) * U(0.86f, 1f), length = Mathf.Min(out_ / Mathf.Sin(open), T * (0.985f - Mathf.Lerp(0.012f, 0.93f, t)) / Mathf.Cos(open));
                if (U() < torn) length *= U(0.4f, 0.75f);
                for (int i = 0; i < 24; i++)
                {
                    float up = Rib(t).y / T + Mathf.Cos(open) * length / T, room = T * 0.226f * Mathf.Pow(Mathf.Clamp01((1.01f - up) / 0.36f), 0.62f);
                    if (Mathf.Sin(open) * length <= room) break;
                    length *= 0.93f;
                }
                float age = Mathf.Clamp01(Mathf.Lerp(young, old, U()) + (U() < 0.04f ? 0.25f : 0f));
                var c = FrondColours.At(age, 0.5f).linear * U(0.8f, 1.2f);
                var tip = FrondColours.At(Mathf.Clamp01(age + 0.05f), 0.6f).linear * U(0.95f, 1.2f);
                Bowed(Rib(t), Mathf.PI * 0.5f - s * open, s * U(-0.02f, 0.2f), length, 4.1f, 1.8f, c, tip, 4, 1f);
            }
        }
        var rib = Color.Lerp(FrondColours.At(Mathf.Clamp01(old + 0.2f), 0.7f).linear, new Color(0.42f, 0.38f, 0.12f), old > 0.8f ? 0.1f : 0.6f);
        for (int j = 0; j < 12; j++) Stroke(Rib(j / 12f), Rib((j + 1f) / 12f), 5.6f - 4.4f * j / 12f, 5.2f - 4.4f * j / 12f, rib);
    }

    void Umbel(float high)
    {
        var heart = new Vector2(T * 0.75f, T * (high - 0.03f));
        Color white = LilyWhite, shade = Color.Lerp(LilyWhite, LilyLit, 0.25f) * 0.86f;
        Stroke(new Vector2(T * 0.75f, T * (high - 0.245f)), heart, 4.2f, 4.6f, LilyLit * 0.8f);
        for (int f = 0; f < 5; f++)
        {
            float a = Mathf.PI * (0.02f + 0.96f * ((f * 3 % 5 + 0.5f) / 5f)), far = U(56f, 72f);
            var at = heart + new Vector2(Mathf.Cos(a) * far, Mathf.Sin(a) * far * 0.85f + 8f);
            Stroke(heart, at, 2f, 2.6f, Color.Lerp(LilyLit, LilyWhite, 0.45f) * 0.8f);
            float turned = U(0f, 1f);
            for (int p = 0; p < 6; p++) Bowed(at, turned + p * 1.0472f + U(-0.12f, 0.12f), (p % 2 == 0 ? 1f : -1f) * U(0.15f, 0.55f), U(42f, 54f), 5.4f, 2f, shade, white * U(0.92f, 1.06f), 6, 0.8f);
            for (int p = 0; p < 5; p++)
            {
                float own = turned + 0.4f + p * 1.2566f;
                var tip = at + Toward(own) * U(26f, 36f);
                Stroke(at, tip, 1.1f, 0.9f, white * 0.9f);
                Stroke(tip - Toward(own + 1.5f) * 3f, tip + Toward(own + 1.5f) * 3f, 1.9f, 1.9f, new Color(0.62f, 0.3f, 0.05f));
            }
            Stroke(at, at + Vector2.up, 12f, 12f, white * 0.93f);
            Stroke(at, at + Vector2.up, 5f, 5f, Color.Lerp(shade, LilyLit, 0.6f) * 0.8f);
        }
    }

    void Orchids(float middle, Color bloom)
    {
        float way = Mathf.PI * 0.5f + 0.16f, bend = -0.55f;
        var at = new Vector2(T * (middle - 0.035f), T * 0.01f);
        const int Parts = 22;
        for (int j = 0; j < Parts; j++)
        {
            float t = (j + 1f) / Parts, a = way + bend * t * t;
            var next = at + Toward(a) * (T * 0.93f / Parts);
            Stroke(at, next, 3.6f - 2.2f * t, 3.4f - 2.2f * t, LilyDeep * 0.9f);
            at = next;
            if (t < 0.3f) continue;
            float s = j % 2 == 0 ? 1f : -1f, r = Mathf.Lerp(34f, 15f, t * t);
            var head = at + new Vector2(s * r * 0.95f, -r * 0.35f);
            head.x = Mathf.Clamp(head.x, T * (middle - 0.24f) + r, T * (middle + 0.24f) - r);
            Stroke(at, head, 1.5f, 1.3f, LilyDeep);
            if (t > 0.86f) Stroke(head, head + Vector2.down * 5f, 6.5f, 3.4f, Color.Lerp(bloom, LilyLit, 0.45f) * 0.8f);
            else Orchid(head, r, bloom * U(0.82f, 1.1f));
        }
    }

    void Orchid(Vector2 at, float r, Color bloom)
    {
        foreach (var (turn, length, half) in new[] { (1.5708f, 1f, 0.3f), (3.7f, 0.95f, 0.27f), (5.72f, 0.95f, 0.27f), (0.35f, 1f, 0.47f), (2.8f, 1f, 0.47f) }) Leaf(at, turn + U(-0.08f, 0.08f), r * length, r * half, Color.Lerp(bloom, OrchidThroat, 0.12f), Color.Lerp(bloom, OrchidThroat, 0.6f), 0f);
        Stroke(at, at + Vector2.down * (r * 0.5f), r * 0.2f, r * 0.3f, Color.Lerp(bloom, new Color(0.35f, 0.02f, 0.12f), 0.55f));
        Stroke(at, at + Vector2.down * 1f, r * 0.17f, r * 0.17f, OrchidThroat);
    }

    void Creeps(int quarter, bool flowers)
    {
        var corner = new Vector2(quarter % 2, quarter / 2) * (T * 0.5f);
        const float Half = T * 0.5f;
        var kind = FloraPalette.Of(FloraKind.MorningGlory);
        float phase = quarter * 1.7f;
        Vector2 On(float t, float lane) => corner + new Vector2(Half * (0.5f + 0.13f * Mathf.Sin(6.2832f * t + phase) * (lane == 0f ? 1f : -0.6f) + 0.2f * lane), Half * Mathf.Lerp(0.03f, 0.97f, t));
        foreach (float lane in new[] { -1f, 1f, 0f })
        {
            for (int j = 0; j < 12; j++) Stroke(On(j / 12f, lane), On((j + 1f) / 12f, lane), 2.4f, 2.4f, kind.bark * 0.8f);
            int leaves = lane == 0f ? 10 : 7;
            for (int k = 0; k < leaves; k++)
            {
                float t = (k + U(0.2f, 0.8f)) / leaves, s = k % 2 == 0 ? 1f : -1f, size = U(21f, 31f);
                var at = On(t, lane);
                var to = at + new Vector2(s * U(12f, 24f), U(-8f, 12f));
                to = new Vector2(Mathf.Clamp(to.x, corner.x + size + 4f, corner.x + Half - size - 4f), Mathf.Clamp(to.y, corner.y + size + 4f, corner.y + Half - size - 4f));
                Stroke(at, to, 1.6f, 1.4f, kind.bark);
                Hoof(to, U(0f, 6.28f), size, kind.Leaf(U(0.25f, 0.95f)) * U(0.85f, 1.1f), kind.Leaf(1f) * 1.25f);
            }
        }
        if (!flowers) return;
        for (int k = 0; k < 5; k++)
        {
            var at = On((k + U(0.3f, 0.7f)) / 5f, k % 3 - 1f) + new Vector2(U(-14f, 14f), 0f);
            Trumpet(new Vector2(at.x, Mathf.Clamp(at.y, corner.y + 28f, corner.y + Half - 28f)), U(17f, 23f), kind.Flower(U()));
        }
    }

    void Hoof(Vector2 at, float way, float size, Color colour, Color vein)
    {
        Vector2 d = Toward(way), s = new(-d.y, d.x);
        float lit = U(0.82f, 1.15f);
        Lay(at - Vector2.one * size, at + Vector2.one * size, (x, y) =>
        {
            var p = (new Vector2(x, y) - at) / size;
            float along = Vector2.Dot(p, d), across = Vector2.Dot(p, s), far = Mathf.Abs(across), round = new Vector2(along * 0.96f + 0.02f, across * 1.06f).magnitude;
            float edge = 0.93f - 0.4f * Mathf.Clamp01(1f - far * 3.6f) * Mathf.Clamp01(along * 2f) - 0.14f * Mathf.Clamp01(1f - far * 3f) * Mathf.Clamp01(-along * 2f);
            float rib = Mathf.Clamp01(1.3f - far * size * 0.8f), ribs = Mathf.Clamp01(1f - Mathf.Abs(Mathf.Repeat((along - far * 0.8f) * 3.2f, 1f) - 0.5f) * 8f) * 0.3f;
            return ((round - edge) * size, Color.Lerp(colour * (lit * (across > 0f ? 1.14f : 0.86f) * (0.86f + 0.2f * far)), vein, Mathf.Max(rib * 0.7f, ribs)));
        });
    }

    void Trumpet(Vector2 at, float r, Color petal)
    {
        float turned = U(0f, 6f);
        Lay(at - Vector2.one * r, at + Vector2.one * r, (x, y) =>
        {
            var q = new Vector2(x, y) - at;
            float a = Mathf.Atan2(q.y, q.x) + turned, far = q.magnitude / r, star = Mathf.Pow(Mathf.Abs(Mathf.Cos(a * 2.5f)), 6f);
            var c = Color.Lerp(Color.Lerp(petal * 0.55f, petal, Mathf.Clamp01(far * 1.6f)), new Color(0.85f, 0.7f, 0.75f), star * 0.55f * Mathf.Clamp01(far * 2f));
            return ((far - 0.94f - 0.04f * Mathf.Cos(a * 5f)) * r, far < 0.16f ? new Color(0.8f, 0.72f, 0.4f) : c * (0.9f + 0.15f * far));
        });
    }

    void Tuft(float middle, float dead)
    {
        var grass = FloraPalette.Of(FloraKind.SeaGrassTuft);
        for (int k = 0; k < 40; k++)
        {
            float fan = (k * 0.618034f % 1f - 0.5f) * 2f, length = T * U(0.52f, 0.97f) * (1f - 0.22f * Mathf.Abs(fan));
            bool old = U() < dead;
            var c = old ? grass.deadLeaf : grass.Leaf(U(0.2f, 0.95f));
            float reach = 0.2f * T / length;
            Bowed(new Vector2(T * (middle + 0.03f * fan), T * 0.005f), Mathf.PI * 0.5f - fan * reach * 0.4f, -fan * reach * 1.3f, length, 4.4f, 1.1f, c * 0.6f, c * U(0.95f, 1.3f), 7);
        }
    }

    void Stripped(float middle)
    {
        Color bark = Look(CityLooks.TreeBark) * 0.8f, torn = Look(CityLooks.Drift), leaf = Look(CityLooks.Leaf), brown = FrondColours.At(0.9f, 0.5f).linear;
        for (int k = 0; k < 7; k++)
        {
            float fan = ((k * 3 % 7 + 0.5f) / 7f - 0.5f) * 1.5f, bend = U(-0.5f, 0.5f), way = Mathf.PI * 0.5f - fan * 0.62f, length = T * U(0.5f, 0.9f) * (1f - 0.25f * fan * fan);
            var at = new Vector2(T * (middle + 0.012f * fan), T * 0.01f);
            for (int j = 0; j < 8; j++)
            {
                float t = (j + 1f) / 8f, a = way + bend * t + U(-0.12f, 0.12f);
                var next = at + Toward(a) * (length / 8f);
                next.x = Mathf.Clamp(next.x, T * (middle - 0.21f), T * (middle + 0.21f));
                Stroke(at, next, 5.4f - 3.6f * t, 5f - 3.6f * t, bark * U(0.85f, 1.15f));
                at = next;
                if (j < 2 || U() < 0.3f) continue;
                float own = a + (U() < 0.5f ? 1f : -1f) * U(0.5f, 1.1f), twig = U(20f, 52f);
                var end = at + Toward(own) * twig;
                end.x = Mathf.Clamp(end.x, T * (middle - 0.225f), T * (middle + 0.225f));
                Stroke(at, end, 2.2f, 1.4f, bark);
                if (U() < 0.62f) Leaf(end, own + U(-0.9f, 0.9f), U(22f, 40f), U(7f, 12f), U() < 0.35f ? brown : leaf * U(0.6f, 1.1f), leaf * 1.2f, 0.9f);
            }
            Stroke(at, at + Toward(way + bend) * 9f, 2.6f, 0.8f, torn);
        }
    }

    void Stranded(int quarter)
    {
        var corner = new Vector2(quarter % 2, quarter / 2) * (T * 0.5f);
        Color dark = new(0.07f, 0.06f, 0.03f), amber = new(0.2f, 0.11f, 0.03f), straw = new(0.42f, 0.33f, 0.18f);
        for (int k = 0; k < 44; k++)
        {
            float a = U(0f, 6.28f), far = Mathf.Sqrt(U());
            var at = corner + new Vector2(T * (0.25f + 0.13f * far * Mathf.Cos(a)), T * (0.25f + 0.17f * far * Mathf.Sin(a)));
            float way = U(0f, 6.28f), length = U(26f, 64f), bend = U(-1.6f, 1.6f);
            var c = Color.Lerp(dark, U() < 0.2f ? straw : amber, U(0f, 0.9f));
            Bowed(at, way, bend, length, U(2.4f, 5f), 1.4f, c, c * 1.3f, 5);
            if (k % 4 == 0) Stroke(at, at + Vector2.one, 5f, 4f, amber * 1.6f);
        }
    }
}
