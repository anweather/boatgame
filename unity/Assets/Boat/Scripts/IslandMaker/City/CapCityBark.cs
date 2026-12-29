using System;
using UnityEngine;

// The small things of the city under the caps (#1794, CapCityKit), of as few faces as still look so, for a view holds hundreds: a lantern cap on its rope, a sack, a basket heaped with small caps, a stall with its goods. And what a great stem and a soft wall wear in the city under the caps (#1794, CapCityKit): the stem and the wall with a dark foot not much over a knee high, whose edge wanders softly and thins out in small round spots, no ring of straight pieces and no torn ones; and moss as it lies on bark, small and broken at its edge, a run of patches no larger than two hands low on the wet side, each a few faces.
public static class CapCityBark
{
    const float Round = 2f * Mathf.PI;
    const int Spot = 8;

    public static void Bole(Grown g, StemForm s)
    {
        const int foot = 3;
        float high = (s.top - s.foot).magnitude;
        float Edge(float a) => 0.85f + 0.22f * CapGrowth.Wave(a, s.number + 3, 2, 4) + 0.06f * CapGrowth.Wave(a, s.number + 4, 5, 7);
        float Up(int i, int j) => j <= foot ? Edge(Round * i / s.sides) * j / foot / high : Mathf.Lerp(3.4f / high, 1f, (j - foot - 1) / (float)(s.rings - 1));
        g.Sheet(s.sides, foot + s.rings, (i, j) => CapGrowth.OnStem(s, Mathf.Clamp01(Up(i, j)), Round * i / s.sides), (_, j) => j < foot ? CityLooks.CapFoot : CapGrowth.Flesh, true);
        Mottled(g, (a, up, proud) => CapGrowth.OnStem(s, Mathf.Clamp01(up / high), a, proud), Edge, a => CapGrowth.RoundAt(s, 0.05f, a), 0.17f, 18, s.number);
    }

    public static void Banded(Grown g, WallForm w, float edge, int patches) =>
        Mottled(g, (a, up, proud) => CapGrowth.OnWall(w, a, Mathf.Max(w.low + 0.02f, up), proud), _ => edge, _ => (w.across + w.deep) * 0.5f, 0.15f, patches, w.number);

    static void Mottled(Grown g, Func<float, float, float, Vector3> on, Func<float, float> edge, Func<float, float> round, float largest, int patches, int number)
    {
        int teeth = patches * 2 + 24;
        float Fades(float a) => 0.55f + 0.3f * CapGrowth.Wave(a, number + 1, teeth / 8, teeth / 5);
        g.Sheet(teeth, 1, (i, j) =>
        {
            float a = Round * i / teeth;
            return on(a, edge(a) + largest * (j == 0 ? -0.9f : Fades(a)), 0.012f);
        }, (_, _) => CityLooks.CapFoot, true);
        for (int k = 0; k < patches; k++)
        {
            float a = Round * (k + CapGrowth.U(number, k, 8653)) / patches, off = CapGrowth.U(number, k, 8654), size = largest * (0.2f + 0.28f * CapGrowth.U(number, k, 8655)) * (1.15f - 0.6f * off);
            float up = edge(a) + largest * (0.8f + 2.6f * off * off);
            g.Sheet(Spot, 1, (i, j) =>
            {
                float b = Round * i / Spot, reach = j == 0 ? 0f : size * (0.8f + 0.25f * CapGrowth.U(number + k, i % Spot, 8656));
                return on(a + Mathf.Cos(b) * reach / round(a), up + Mathf.Sin(b) * reach * 1.4f, j == 0 ? 0.02f : 0.012f);
            }, (_, _) => CityLooks.CapFoot, true, true);
        }
    }

    public static void MossOnBark(Grown g, Func<float, float, float, Vector3> on, float about, float low, float tall, float broad, int patches, int number)
    {
        for (int k = 0; k < patches; k++)
        {
            float v = CapGrowth.U(number, k, 8661), a = about + (CapGrowth.U(number, k, 8662) - 0.5f) * broad * (1.15f - 0.75f * v), up = low + tall * v * v, size = Mathf.Lerp(0.2f, 0.075f, v) * (0.6f + 0.8f * CapGrowth.U(number, k, 8663));
            g.Sheet(7, 1, (i, j) =>
            {
                if (j == 0) return on(a, up, 0.05f);
                float b = Round * i / 7f, reach = size * (0.55f + 0.75f * CapGrowth.U(number + k, i % 7, 8664));
                return on(a + Mathf.Cos(b) * reach, up + Mathf.Sin(b) * reach * 1.3f, 0.012f);
            }, (_, _) => k % 4 == 3 ? CapGrowth.WornMoss : CapGrowth.Moss, true, true);
        }
    }

    public static void MossOnStem(Grown g, StemForm s, int runs, int patches)
    {
        float high = s.top.y - s.foot.y;
        for (int k = 0; k < runs; k++)
            MossOnBark(g, (x, y, proud) => CapGrowth.OnStem(s, Mathf.Clamp01(y / high), Round * (k + 0.7f * CapGrowth.U(s.number, k, 8671)) / runs + x / CapGrowth.RoundAt(s, Mathf.Clamp01(y / high), 0f), proud), 0f, 0.25f, 1.3f + 1.4f * CapGrowth.U(s.number, k, 8672), 1.5f, patches, s.number + 31 * k);
    }

    public static void MossOnWall(Grown g, WallForm w, float about, float low, float tall, int patches) =>
        MossOnBark(g, (x, y, proud) => CapGrowth.OnWall(w, about + x / Mathf.Max(w.across, w.deep), y, proud), 0f, low, tall, 0.6f, patches, w.number + 7);

    public static void Lantern(KitRecipe r, Grown g, Vector3 hook, float drop, float size = 0.2f)
    {
        var at = hook - Vector3.up * drop;
        g.Tube(new[] { hook, at + Vector3.up * size * 0.7f }, _ => 0.012f, 3, (_, _) => CityLooks.Rope, null, false);
        g.Tube(new[] { at + Vector3.up * size * 0.86f, at + Vector3.up * size * 0.45f, at }, t => size * (0.12f + 0.88f * Mathf.Sqrt(t)), 8, (_, k) => k == 0 ? CityLooks.CapRim : CapGrowth.Lantern, null, false);
        CapGrowth.Boulder(g, at + Vector3.up * size * 0.05f, Vector3.one * size * 0.5f, 0f, 3, CapGrowth.Lantern, 6, 2);
        r.Glow(SolidShape.Dome, CapGrowth.Lantern, g.Placed(at), Vector3.one * size * 2f, Quaternion.identity);
    }

    public static void Sack(Grown g, Vector3 foot, float size, int number, string look)
    {
        CapGrowth.Boulder(g, foot + Vector3.up * size * 0.62f, new Vector3(size, size * 0.92f, size * 0.95f), 40f * number, number, look, 8, 4);
        g.Tube(new[] { foot + Vector3.up * size * 1.42f, foot + Vector3.up * size * 1.6f, foot + Vector3.up * size * 1.86f }, t => size * (t is > 0.2f and < 0.7f ? 0.16f : 0.34f), 6, (_, _) => look);
    }

    public static void Basket(Grown g, Vector3 foot, float size, int number)
    {
        g.Tube(new[] { foot, foot + Vector3.up * size * 0.7f, foot + Vector3.up * size * 1.15f, foot + Vector3.up * size * 1.25f }, t => size * (t > 0.95f ? 1.08f : 0.72f + 0.34f * t), 9, (_, j) => j == 1 ? CapGrowth.WornShelf : CapGrowth.Shelf);
        string caps = number % 3 == 0 ? CapGrowth.Puff : number % 3 == 1 ? CityLooks.CapSkin : CityLooks.CapFoot;
        for (int k = 0; k < 5; k++)
        {
            float a = Round * k / 4f + number, out_ = k == 4 ? 0f : 0.55f * size;
            CapGrowth.Boulder(g, foot + new Vector3(Mathf.Cos(a) * out_, size * (k == 4 ? 1.5f : 1.24f), Mathf.Sin(a) * out_), new Vector3(0.5f, 0.32f, 0.48f) * size, 70f * k, number * 5 + k, caps, 7, 2);
        }
    }

    public static void Stall(KitRecipe r, Grown g, int number)
    {
        float U(int k) => CapGrowth.U(number, k, 8341);
        foreach (float x in new[] { -0.75f, 0.75f })
            for (int k = 0; k < 3; k++) CapGrowth.Boulder(g, new Vector3(x + 0.05f * (k % 2), 0.12f + 0.26f * k, 0.1f), new Vector3(0.3f - 0.02f * k, 0.2f, 0.27f), 40f * k + 20f * x, number * 5 + k, (k + number) % 2 == 0 ? CapGrowth.Tuff : CapGrowth.WornTuff, 8, 3);
        g.Tube(new[] { new Vector3(0f, 0.72f, 0.1f), new Vector3(0f, 0.84f, 0.1f), new Vector3(0f, 0.86f, 0.1f) }, t => t < 0.2f ? 0.85f : t < 0.9f ? 1.18f : 1.12f, 14, (_, k) => k == 3 ? CapGrowth.Puff : CapGrowth.Shelf, (a, _) => Mathf.Lerp(1f, 0.42f, Mathf.Abs(Mathf.Sin(a))));
        r.Begin(KitPart.Plank, CapGrowth.Shelf);
        r.Add(SolidShape.Box, CapGrowth.WornShelf, g.Placed(new Vector3(0f, 0.8f, 0.1f)), new Vector3(1.7f, 0.05f, 0.5f), Quaternion.identity);
        float lean = 0.3f * (U(1) - 0.5f), high = 2.35f + 0.5f * U(2), reach = 1.55f + 0.35f * U(3);
        g.Tube(new[] { new Vector3(0.1f, -0.2f, -0.62f), new Vector3(0.1f + lean * 0.3f, 0.75f, -0.6f), new Vector3(lean, high + 0.2f, -0.3f) }, t => 0.17f - 0.05f * t, 7, (_, j) => j < 2 ? CityLooks.CapFoot : CapGrowth.Flesh);
        CapGrowth.Cap(g, new CapForm { at = new Vector3(lean, high, -0.25f), reach = reach, high = 0.7f + 0.3f * U(4), inner = 0.14f, droop = 0.2f, tilt = new Vector2(0.4f * lean, 0.1f), number = number + 60, sides = 18, rings = 5, gills = 18 });
        Lantern(r, g, new Vector3(lean + 0.8f, high + 0.02f, 0.3f), 0.35f, 0.17f);
        Lantern(r, g, new Vector3(lean - 0.75f, high, 0.35f), 0.42f, 0.15f);
        Goods(g, number, high);
        Basket(g, new Vector3(1.05f, -0.03f, -0.55f), 0.27f, number);
        if (number % 2 == 0) Sack(g, new Vector3(-0.95f, -0.03f, -0.7f), 0.2f, number + 1, number % 4 == 0 ? CapGrowth.Dye : CapGrowth.Puff);
        else Basket(g, new Vector3(-0.95f, -0.03f, -0.6f), 0.24f, number + 1);
    }

    static void Goods(Grown g, int number, float high)
    {
        switch (number % 4)
        {
            case 0:
                for (int k = 0; k < 6; k++) CapGrowth.Little(g, new Vector3(-0.8f + 0.32f * k, 0.85f, 0.1f + 0.14f * (k % 2 == 0 ? 1f : -1f)), 0.26f + 0.08f * (k % 3), 0.15f, number * 9 + k, CapGrowth.Lantern, false);
                break;
            case 1:
                for (int k = 0; k < 4; k++) g.Tube(new[] { new Vector3(-0.75f + 0.42f * k, 0.93f, -0.2f), new Vector3(-0.72f + 0.42f * k, 0.93f, 0.4f) }, _ => 0.085f, 6, (_, _) => k == 1 ? CapGrowth.Dye : k == 3 ? CityLooks.CapRim : CapGrowth.Puff);
                CapLandingKit.Cloth(g, new Vector3(-0.7f, high - 0.1f, -0.2f), new Vector3(0.1f, high - 0.1f, -0.2f), 0.8f, CapGrowth.Dye, number);
                break;
            case 2:
                for (int k = 0; k < 3; k++) Sack(g, new Vector3(-0.7f + 0.55f * k, 0.85f, 0.05f), 0.19f, k, CapGrowth.Puff);
                for (int k = 0; k < 5; k++) CapGrowth.Boulder(g, new Vector3(0.45f + 0.13f * (k % 3), 0.9f + 0.09f * (k / 3), 0.15f + 0.1f * (k % 2)), Vector3.one * 0.08f, 0f, k, CityLooks.CapFoot, 6, 2);
                break;
            default:
                for (int k = 0; k < 7; k++) CapGrowth.Boulder(g, new Vector3(-0.85f + 0.28f * k, 0.9f, 0.12f * (k % 2 == 0 ? 1f : -1f)), new Vector3(0.17f, 0.12f, 0.16f), 50f * k, number * 9 + k, k % 3 == 0 ? CapGrowth.Puff : CityLooks.CapSkin, 7, 3);
                break;
        }
    }
}
