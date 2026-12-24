using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The one thing each home of the giant landing is known by and keeps, a method a home, beside what an unnamed home hangs.
public sealed partial class GiantThings
{
    void ShownScale(float size, string look)
    {
        g.Sheet(6, 5, (i, j) =>
        {
            float a = i / 3f - 1f, b = j / 5f, narrow = b < 0.45f ? 0.8f + 0.42f * b : Mathf.Sqrt(Mathf.Max(0.02f, 1f - Mathf.Pow((b - 0.45f) / 0.58f, 2.4f)));
            return V(a * 0.5f * size * narrow, size * (0.6f - 1.2f * b), 0.1f * size * (1f - a * a));
        }, (i, j) => j == 4 || i is 0 or 5 ? CityLooks.ScaleEdge : look, false, true);
        Cord(V(0f, size * 0.6f, 0.02f), V(0f, size * 0.6f + 0.12f, 0f), 0.01f);
    }

    public void Own(string home)
    {
        switch (home)
        {
            case "the ropewalker's house": GiantGrowth.Fist(g, V(0f, 0.42f, 0.42f), 0.36f, 4, false); break;
            case "the knot maker's house":
                g.Leaf(1, 1, (i, j) => V(-0.6f + 1.2f * i, 0.65f + 1.05f * j, 0.06f), CityLooks.OldLog);
                for (int k = 0; k < 15; k++) In(V(-0.46f + 0.23f * (k % 5), 0.85f + 0.32f * (k / 5), 0.11f), 0f, () => { if (k % 3 == 0) GiantGrowth.Fist(g, Vector3.zero, 0.075f, k, false); else g.Tube(Enumerable.Range(0, 19).Select(i => V(0.08f * Mathf.Sin((1 + k % 2) * 0.35f * i), 0.08f * Mathf.Sin((2 + k % 3) * 0.35f * i + 0.5f), 0.02f * Mathf.Cos(1.05f * i))).ToArray(), _ => 0.014f, 5, (_, _) => k % 4 == 1 ? Dulse : Great); });
                break;
            case "the scale mender's house": In(V(0f, 1.2f, 0.1f), 0f, () => ShownScale(0.95f, CityLooks.HidePale)); break;
            case "the drum maker's house":
                g.Sheet(18, 3, (i, j) => V(Mathf.Cos(Round * i / 18f) * 0.45f, 1.2f + Mathf.Sin(Round * i / 18f) * 0.45f, 0.08f + 0.09f * j), (_, _) => CityLooks.OldLog, true, true);
                g.Sheet(18, 2, (i, j) => V(Mathf.Cos(Round * i / 18f) * 0.45f * (1f - j / 2f), 1.2f + Mathf.Sin(Round * i / 18f) * 0.45f * (1f - j / 2f), 0.34f), (_, _) => CityLooks.HidePale, true, true, (i, _) => i is 3 or 4);
                break;
            case "the weed weaver's house":
                Stick(V(-0.55f, 1.8f, 0.1f), V(0.55f, 1.8f, 0.1f), 0.03f);
                GiantGrowth.Woven(g, (u, v) => V(-0.45f + 0.9f * u, 0.85f + 0.93f * v, 0.1f), 18, 18, 0.004f, CityLooks.DulseWeave, CityLooks.Bleached);
                break;
            case "the girth-keeper's house": foreach (float x in new[] { -0.08f, 0.1f }) g.Tube(new[] { V(x, 1.5f, 0.12f), V(x, 1.25f, 0.13f), V(x, 1.2f, 0.17f), V(x, 1.19f, 0.32f) }, t => 0.07f - 0.02f * t, 8, (_, _) => CityLooks.OldLog); break;
            case "the scale-gatherer's house":
                In(V(0f, 1.35f, 0.12f), 0f, () => ShownScale(0.5f, CityLooks.OldScale));
                for (int k = 0; k < 14; k++) CapGrowth.Puffball(g, V(0.38f * Mathf.Cos(Round * k / 14f), 1.34f + 0.42f * Mathf.Sin(Round * k / 14f), 0.08f), 0.028f, k, Pearl);
                break;
            case "the oldest rider's house":
                OldestRidersHouse();
                break;
            case "the pearl picker's house":
                HungPot(0f, 0.95f, 0.28f, 0.13f, CityLooks.Linen);
                CapGrowth.Puffball(g, V(0f, 1.2f, 0.28f), 0.075f, 1, CityLooks.Slate);
                break;
            case "the net mender's house":
                NetMendersHouse();
                break;
            case "the goat herd's house":
                CapGrowth.Boulder(g, V(0f, 1.3f, 0.12f), V(0.1f, 0.16f, 0.1f), 0f, 1, CityLooks.Linen);
                foreach (float s in new[] { -1f, 1f }) g.Tube(Enumerable.Range(0, 10).Select(i => V(s * (0.06f + 0.05f * i), 1.42f + 0.32f * Mathf.Sin(0.32f * i), 0.14f + 0.02f * i)).ToArray(), t => 0.045f * (1.1f - t), 7, (i, _) => i % 2 == 0 ? CityLooks.OldLog : CityLooks.HidePale);
                break;
            case "the oil seller's house": Lamp(0f, 1.05f, 0.35f, 0.21f); break;
            case "the twins' house":
                TwinsHouse();
                break;
            case "the diver's house":
                DiversHouse();
                break;
            case "the far reeve's house":
                Peg(1.62f, -0.5f, 0.5f);
                for (int k = 0; k < 18; k++) CapGrowth.Boulder(g, V(-0.42f + 0.17f * (k % 6), 0.95f + 0.25f * (k / 6), 0.1f), V(0.055f, 0.045f, 0.06f), 0f, k, k == 11 ? Dulse : Scale);
                break;
            case "the basket maker's house": GiantLandingYards.Basket(g, V(0f, 0.01f, 0.5f), 0.47f, 5, CityLooks.DriedWeed); break;
            case "the cord dyer's house":
                Skein(V(0f, 1.8f, 0.16f), 1.15f, CityLooks.RedBoard, 0.13f);
                break;
            case "the last house": Lamp(0f, 1.3f, 0.25f, 0.24f); break;
            case "the pilot's house":
                g.Leaf(6, 4, (i, j) => V(-0.42f + 0.14f * i, 1.7f - 0.2f * j, 0.08f + 0.02f * Mathf.Sin(i + j)), CityLooks.Linen);
                for (int k = 0; k < 7; k++) CapGrowth.Boulder(g, V(-0.3f + 0.6f * U(k + 5), 1.05f + 0.5f * U(k + 15), 0.11f), V(0.05f, 0.04f, 0.012f), 40f * k, k, k == 3 ? Dulse : CityLooks.OldWeed);
                break;
            case "the boat lasher's house":
                BoatLashersHouse();
                break;
            case "the fishmonger's house":
                foreach (float s in new[] { -1f, 1f }) g.Tube(Enumerable.Range(0, 11).Select(i => V(0.42f * Mathf.Cos(0.314f * i), 1.32f + s * 0.38f * Mathf.Sin(0.314f * i), 0.12f)).ToArray(), _ => 0.035f, 6, (_, _) => CityLooks.Linen);
                for (int k = 1; k < 10; k++) foreach (float s in new[] { -1f, 1f }) g.Tube(new[] { V(0.4f * Mathf.Cos(0.314f * k), 1.32f + s * 0.36f * Mathf.Sin(0.314f * k), 0.13f), V(0.33f * Mathf.Cos(0.314f * k), 1.32f + s * 0.24f * Mathf.Sin(0.314f * k), 0.17f) }, t => 0.026f * (1.1f - t), 5, (_, _) => Pearl);
                break;
            case "the harbour watch's house": g.Tube(Enumerable.Range(0, 20).Select(i => V((0.05f + 0.022f * i) * Mathf.Cos(0.62f * i), 1.3f + (0.05f + 0.022f * i) * Mathf.Sin(0.62f * i), 0.12f + 0.01f * i)).ToArray(), t => 0.02f + 0.1f * t, 9, (i, _) => i % 3 == 0 ? CityLooks.HidePale : Pearl); break;
            case "the pearl seller's house": for (int k = 0; k < 13; k++) for (int j = 0; j < 15; j++) CapGrowth.Puffball(g, V(-0.48f + 0.08f * k, 1.85f - 0.095f * j, 0.16f + 0.02f * Mathf.Sin(k + 0.7f * j)), 0.017f, j, (k * 3 + j) % 11 == 0 ? Dulse : Pearl); break;
            case "the blowhole cook's house":
                HungPot(0f, 0.72f, 0.32f, 0.2f, CityLooks.Slate, Dulse);
                g.Tube(new[] { V(0.14f, 0.94f, 0.32f), V(0.3f, 1f, 0.34f), V(0.36f, 1.14f, 0.36f) }, t => 0.04f - 0.022f * t, 7, (_, _) => CityLooks.Slate);
                break;
            case "the scale seller's house":
                ScaleSellersHouse();
                break;
            case "the breath-counter's house":
                for (int k = 0; k < 24; k++) GiantGrowth.KnottedCord(g, V(-0.6f + 0.052f * k, 1.92f, 0.08f + 0.02f * (k % 2)), 1.3f, 6 + k % 5, k, k == 17 ? Dulse : k % 2 == 0 ? CityLooks.Bleached : Great);
                break;
            case "the big family's house":
                Cord(V(-0.7f, 1.72f, 0.2f), V(0.7f, 1.72f, 0.2f), 0.016f, null, 0.06f);
                for (int k = 0; k < 5; k++) Cloth(V(-0.62f + 0.26f * k, 1.67f, 0.2f), V(-0.42f + 0.26f * k, 1.67f, 0.2f), 0.22f + 0.05f * k, k % 2 == 0 ? CityLooks.DulseWeave : CityLooks.Bleached);
                break;
            case "the barnacle breaker's hut":
                CapGrowth.Boulder(g, V(0f, 1.25f, 0.15f), V(0.16f, 0.09f, 0.1f), 0f, 1, CityLooks.Slate);
                foreach (float x in new[] { -0.09f, 0f, 0.09f }) Stick(V(x * 0.6f, 1.22f, 0.15f), V(x * 2.4f, 0.75f, 0.15f), 0.016f, CityLooks.OldLog);
                break;
            case "the ferry boy's hut":
                FerryBoysHut();
                break;
            case "the widow's hut":
                foreach (float x in new[] { -0.1f, 0.1f }) Lathe(V(x, 0.92f, 0.26f), x < 0f ? Pearl : CityLooks.OldLog, 9, (0.04f, 0f), (0.055f, 0.08f), (0.05f, 0.13f), (0.03f, 0.12f), (0.002f, 0.03f));
                HungBoard(0.28f, 0.88f, 0.14f, 0.38f, 3);
                break;
            case "the cord picker's hut":
                CapGrowth.Puffball(g, V(0f, 0.36f, 0.42f), 0.34f, 3, Great);
                for (int k = 0; k < 9; k++) GiantGrowth.Turns(g, V(0f, 0.4f, 0.42f), V(Mathf.Cos(1.1f * k), Mathf.Sin(1.7f * k), Mathf.Sin(1.1f * k)), 0.34f, 1, 0.014f, k % 3 == 0 ? Dulse : k % 3 == 1 ? CityLooks.Rope : CityLooks.Bleached);
                break;
            case "the water carrier's hut": g.Tube(Enumerable.Range(0, 11).Select(i => V(-0.5f + 0.1f * i, 1.42f + 0.12f * Mathf.Sin(Mathf.PI * i / 10f) - 0.07f * Mathf.Exp(-Mathf.Pow((i - 5f) / 1.2f, 2f)), 0.12f)).ToArray(), t => 0.04f + 0.025f * Mathf.Sin(Mathf.PI * t), 7, (_, _) => CityLooks.OldLog); break;
            case "the scale washer's hut": In(V(0f, 1.3f, 0.1f), 0f, () => ShownScale(0.62f, CityLooks.ScaleInner)); break;
            case "the weed cutter's hut":
                WeedCuttersHut();
                break;
            case "the goat boy's hut":
                GoatBoysHut();
                break;
            default:
                Lathe(V(0f, 1.1f, 0.25f), Pearl, 12, (0.05f, 0f), (0.03f, 0.05f), (0.1f, 0.12f), (0.11f, 0.24f), (0.095f, 0.23f), (0.002f, 0.1f));
                HungBoard(0.22f, 1.06f, 0.14f, 0.36f, 2);
                break;
        }
    }

    void OldestRidersHouse()
    {
        GiantGrowth.KnottedCord(g, V(0f, 1.95f, 0.12f), 1.6f, 9, 7, Dulse);
        GiantGrowth.Fist(g, V(0f, 0.36f, 0.14f), 0.1f, 2, false);
        for (int k = 0; k < 6; k++) GiantGrowth.KnottedCord(g, V(-0.42f + 0.14f * k + (k > 2 ? 0.14f : 0f), 1.9f, 0.1f), 0.4f + 0.1f * (k % 3), 4, k, CityLooks.Linen);
    }

    void NetMendersHouse()
    {
        CapGrowth.Puffball(g, V(0f, 1.25f, 0.24f), 0.17f, 1, CityLooks.Woad);
        GiantGrowth.Net(g, (u, v) => V(0f, 1.25f, 0.24f) + V(Mathf.Cos(Round * u) * Mathf.Cos(3f * v - 1.5f), Mathf.Sin(3f * v - 1.5f), Mathf.Sin(Round * u) * Mathf.Cos(3f * v - 1.5f)) * 0.185f, 8, 6, 0.006f);
        Hook(0f, 1.42f, 0.24f);
    }

    void TwinsHouse()
    {
        foreach (float x in new[] { -0.27f, 0.27f })
        {
            Cloth(V(x - 0.16f, 1.72f, 0.12f), V(x + 0.16f, 1.72f, 0.12f), 0.8f, x < 0f ? CityLooks.DulseWeave : CityLooks.Woad);
            Bowl(V(x, 0.48f, 0.3f), 0.1f, Pearl);
        }
        HungBoard(0.45f, 0.44f, 0.18f, 0.42f, 3);
    }

    void DiversHouse()
    {
        CapGrowth.Boulder(g, V(0f, 0.24f, 0.36f), V(0.24f, 0.26f, 0.22f), 0f, 9, CityLooks.HideDark);
        GiantGrowth.Turns(g, V(0f, 0.26f, 0.36f), Vector3.forward, 0.24f, 3, 0.022f, Dulse);
        Hook(0f, 0.5f, 0.36f, 0.035f, Great);
    }

    void BoatLashersHouse()
    {
        In(V(0f, 1.05f, 0.24f), 90f, () => g.Leaf(8, 10, (i, j) => { float v = j / 5f - 1f, full = Mathf.Sqrt(Mathf.Max(0f, 1f - v * v)); return V(0.13f * full * (i / 4f - 1f), -0.1f * full * (1f - Mathf.Pow(i / 4f - 1f, 2f)) + 0.05f * v * v, 0.4f * v); }, Scale));
        Stick(V(0.05f, 1f, 0.24f), V(0.05f, 1.5f, 0.24f), 0.01f);
        g.Leaf(1, 1, (i, j) => V(0.05f - 0.26f * i * (1f - 0.8f * j), 1.12f + 0.34f * j, 0.24f), CityLooks.DulseWeave);
        foreach (float x in new[] { -0.36f, 0.36f }) Hook(x, 1.09f, 0.24f, 0.01f);
    }

    void ScaleSellersHouse()
    {
        Stick(V(0f, 0.75f, 0.2f), V(0f, 1.75f, 0.16f), 0.03f);
        Stick(V(-0.32f, 1.5f, 0.2f), V(0.32f, 1.5f, 0.2f), 0.03f);
        for (int j = 0; j < 7; j++) for (int k = 0; k < 6; k++) In(V(-0.3f + 0.12f * k + 0.05f * (j % 2), 1.44f - 0.11f * j, 0.27f - 0.008f * Mathf.Pow(k - 2.5f, 2f)), 0f, () => ShownScale(0.14f, (j + k) % 4 == 0 ? CityLooks.OldScale : Scale));
    }

    void FerryBoysHut()
    {
        Stick(V(-0.55f, 1.3f, 0.1f), V(0.25f, 1.42f, 0.1f), 0.024f, CityLooks.OldLog);
        g.Leaf(2, 5, (i, j) => V(0.22f + 0.09f * j, 1.42f + 0.012f * j + (i - 1f) * 0.08f * Mathf.Sin(Mathf.PI * (0.2f + 0.16f * j)), 0.1f), CityLooks.OldLog);
        for (int k = 0; k < 6; k++) GiantGrowth.Turns(g, V(-0.45f + 0.1f * k, 1.315f + 0.015f * k, 0.1f), Vector3.right, 0.028f, 1, 0.008f, k % 2 == 0 ? Dulse : Pearl);
    }

    void WeedCuttersHut()
    {
        Skein(V(0f, 1.2f, 0.18f), 0.36f, CityLooks.DriedWeed, 0.08f);
        CapGrowth.Puffball(g, V(0f, 1.26f, 0.18f), 0.075f, 1, CityLooks.Bleached);
        foreach (float s in new[] { -1f, 1f })
        {
            Stick(V(0f, 1.12f, 0.18f), V(s * 0.17f, 1f, 0.2f), 0.02f, CityLooks.DriedWeed);
            Stick(V(s * 0.04f, 0.88f, 0.18f), V(s * 0.08f, 0.7f, 0.2f), 0.024f, CityLooks.DriedWeed);
        }
        Hook(0f, 1.32f, 0.18f, 0.01f, Dulse);
    }

    void GoatBoysHut()
    {
        CapGrowth.Boulder(g, V(0f, 0.12f, 0.42f), V(0.38f, 0.1f, 0.3f), 0f, 2, CityLooks.DriedWeed);
        g.Tube(new[] { V(-0.2f, 0.28f, 0.42f), V(-0.05f, 0.3f, 0.42f), V(0.12f, 0.29f, 0.42f), V(0.2f, 0.36f, 0.44f) }, t => 0.1f - 0.02f * t, 9, (_, _) => CityLooks.Linen);
        CapGrowth.Boulder(g, V(0.27f, 0.42f, 0.47f), V(0.09f, 0.06f, 0.06f), 0f, 2, CityLooks.Linen);
        foreach (float s in new[] { -1f, 1f }) g.Leaf(1, 1, (i, j) => V(0.22f - 0.05f * i, 0.45f - 0.05f * j, 0.47f + s * (0.05f + 0.07f * j)), CityLooks.HidePale);
    }
}
