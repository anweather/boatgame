using System;
using System.Threading.Tasks;
using UnityEngine;
using static IslandPlantPalette;

// The castle island's sheet of leaf pictures (#1823), painted as the other islands' are: needles in a flat cloud and on a bough, the planted cherry in full flower, the wild one paler with its young leaves out in bronze, one still in bud, the warm coast's dark glossy leaves, bamboo, and two barks side by side. Eight cells, four across; CastlePlants says which plant is cut from which.
public static partial class IslandSprayPaint
{
    public static Color[] CastleIsle()
    {
        var all = new Color[Wide * High];
        var paints = new Action<IslandSprayCanvas>[] { p => PineCloud(p), p => PineBough(p), p => Blossom(p, 0), p => Blossom(p, 1), p => Blossom(p, 2), Glossy, Bamboo, Barks };
        var grounds = new[] { PineDeep * 0.4f, PineDeep * 0.4f, new Color(0.62f, 0.40f, 0.43f), new Color(0.60f, 0.45f, 0.42f), new Color(0.22f, 0.12f, 0.12f), new Color(0.02f, 0.045f, 0.014f), new Color(0.06f, 0.10f, 0.02f), new Color(0.12f, 0.09f, 0.07f) };
        Parallel.For(0, 8, k =>
        {
            var p = new IslandSprayCanvas(182300 + k * 41, grounds[k]);
            paints[k](p);
            if (k is 2 or 3) Fuller(p, k == 2 ? new Color(0.86f, 0.56f, 0.62f) : new Color(0.84f, 0.70f, 0.67f));
            for (int y = 0; y < T; y++) Array.Copy(p.tile, y * T, all, (k / 4 * T + y) * Wide + k % 4 * T, T);
        });
        return all;
    }

    static void Fuller(IslandSprayCanvas p, Color light)
    {
        for (int c = 0; c < p.tile.Length; c++)
        {
            var v = p.tile[c];
            float much = 0.42f * Mathf.Clamp01((v.r - 0.12f) * 6f);
            p.tile[c] = new Color(Mathf.Lerp(v.r, light.r, much), Mathf.Lerp(v.g, light.g, much), Mathf.Lerp(v.b, light.b, much), v.a);
        }
    }

    static void Blossom(IslandSprayCanvas p, int which)
    {
        var bark = new Color(0.10f, 0.065f, 0.055f);
        var at = Twigs(p, bark);
        if (which == 1)
            foreach (var q in at)
                for (int i = 0; i < 2; i++) p.Leaf(q, p.U(0.3f, 2.8f), p.U(17f, 30f), p.U(5f, 8f), Color.Lerp(new Color(0.24f, 0.10f, 0.045f), new Color(0.30f, 0.22f, 0.06f), p.U()), new Color(0.42f, 0.2f, 0.1f));
        int turns = which == 0 ? 15 : which == 1 ? 9 : 4;
        for (int turn = 0; turn < turns; turn++)
            foreach (var q in at)
            {
                float lit = (turn + p.U()) / turns, r = which == 2 ? p.U(4f, 7f) : p.U(7.5f, 10.5f);
                var o = q + new Vector2(p.U(-1f, 1f), p.U(-1f, 1f)) * (which == 2 ? 11f : 21f);
                if (o.x < T * 0.05f || o.x > T * 0.95f || o.y < T * 0.05f || o.y > T * 0.95f) continue;
                if (which == 2) p.Dab(o, r * 0.55f, r, p.U(0f, 3.1f), Color.Lerp(new Color(0.36f, 0.09f, 0.13f), new Color(0.74f, 0.32f, 0.38f), lit));
                else p.Flower(o, r, 5, 0.42f, (which == 0 ? Color.Lerp(new Color(0.74f, 0.36f, 0.43f), new Color(1f, 0.76f, 0.80f), lit) : Color.Lerp(new Color(0.70f, 0.54f, 0.53f), new Color(1f, 0.94f, 0.92f), lit)) * p.U(0.92f, 1.05f), new Color(0.62f, 0.22f, 0.27f), p.U(0.6f, 1f));
            }
    }

    static System.Collections.Generic.List<Vector2> Twigs(IslandSprayCanvas p, Color bark)
    {
        var at = new System.Collections.Generic.List<Vector2>();
        for (int k = 0; k < 9; k++) Twig(p, at, bark, (k + 0.5f) / 9f * 2f - 1f);
        return at;
    }

    static void Twig(IslandSprayCanvas p, System.Collections.Generic.List<Vector2> at, Color bark, float fan)
    {
        float way = Up - fan * 0.95f, bend = -0.25f * fan + p.U(-0.35f, 0.35f), run = T * (0.92f - 0.2f * fan * fan) * p.U(0.8f, 1f);
        var from = new Vector2(0.5f, 0.02f) * T;
        for (int j = 0; j < 12; j++)
        {
            float t = (j + 1f) / 12f;
            var next = from + IslandSprayCanvas.Way(way + bend * t) * (run / 12f);
            if (next.y > T * 0.92f || Mathf.Abs(next.x / T - 0.5f) > 0.45f) break;
            p.Twig(from, next, 4.2f - 3f * t, 3.8f - 3f * t, bark);
            from = next;
            if (t > 0.1f) at.Add(from);
            if (t < 0.3f || j % 2 == 0) continue;
            var side = from + IslandSprayCanvas.Way(way + (p.U() < 0.5f ? 1f : -1f) * p.U(0.5f, 1.1f)) * p.U(24f, 52f);
            if (side.x < T * 0.07f || side.x > T * 0.93f || side.y > T * 0.93f || side.y < T * 0.05f) continue;
            p.Twig(from, side, 1.7f, 0.9f, bark);
            at.Add(side);
            at.Add((from + side) * 0.5f);
        }
    }

    static void Glossy(IslandSprayCanvas p) => Branch(p, new Color(0.022f, 0.052f, 0.015f), new Color(0.070f, 0.118f, 0.030f), new Color(0.19f, 0.22f, 0.07f), new Color(0.12f, 0.09f, 0.06f), 27f, 8.5f, 2.6f, 0.1f);

    static void Bamboo(IslandSprayCanvas p)
    {
        for (int k = 0; k < 24; k++) BambooShoot(p, k / 8, (k % 8 + 0.5f) / 8f * 2f - 1f + p.U(-0.08f, 0.08f));
    }

    static void BambooShoot(IslandSprayCanvas p, int layer, float fan)
    {
        float way = Up - fan * 0.9f, run = T * (0.86f - 0.2f * fan * fan) * p.U(0.75f, 1f);
        var at = new Vector2(0.5f, 0.02f) * T;
        for (int j = 0; j < 9; j++)
        {
            float t = (j + 1f) / 9f;
            var next = at + IslandSprayCanvas.Way(way - fan * 0.3f * t) * (run / 9f);
            if (next.y > T * 0.9f || Mathf.Abs(next.x / T - 0.5f) > 0.42f) break;
            p.Twig(at, next, 2.4f - 1.4f * t, 2.2f - 1.4f * t, new Color(0.20f, 0.24f, 0.05f));
            at = next;
            for (int i = 0; j >= 2 && i < 4; i++)
            {
                float a = way + p.U(-1.25f, 1.25f), l = Mathf.Min(p.U(46f, 78f), (0.97f - at.y / T) * T);
                if (l > 24f) p.Leaf(at, a, l, p.U(5f, 7.5f), Color.Lerp(new Color(0.08f, 0.15f, 0.025f), new Color(0.30f, 0.38f, 0.09f), Mathf.Clamp01(0.2f + 0.3f * layer + p.U(-0.15f, 0.2f))), new Color(0.42f, 0.46f, 0.16f), 0.6f, 0.05f);
            }
        }
    }

    static void Barks(IslandSprayCanvas p)
    {
        SmoothBark(p, new Color(0.11f, 0.080f, 0.068f), new Color(0.27f, 0.205f, 0.175f), new Color(0.12f, 0.15f, 0.06f), 0f, 0.48f);
        RiftBark(p, new Color(0.055f, 0.036f, 0.028f), new Color(0.25f, 0.15f, 0.105f), new Color(0.12f, 0.12f, 0.08f), 0.52f, 1f);
    }
}
