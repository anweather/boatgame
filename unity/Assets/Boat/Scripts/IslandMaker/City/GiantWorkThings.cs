using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What each kind of work of the giant landing hangs in its room, a method a work: the knotted cords of the giant's breath, scales to mend, the ropewalk, looms, drums, nets, pearls.
public sealed partial class GiantThings
{
    public void Work(GiantWork work)
    {
        switch (work)
        {
            case GiantWork.Breath:
                BreathWork();
                break;
            case GiantWork.ScaleMend:
                ScaleMendWork();
                break;
            case GiantWork.Ropewalk:
                RopewalkWork();
                break;
            case GiantWork.Cook:
                CookWork();
                break;
            case GiantWork.Oldest:
                OldestWork();
                break;
            case GiantWork.Weave:
                WeaveWork();
                break;
            case GiantWork.Drums:
                DrumsWork();
                break;
            case GiantWork.Lashing:
                LashingWork();
                break;
            case GiantWork.Sorting:
                SortingWork();
                break;
            case GiantWork.Pearls:
                PearlsWork();
                break;
            case GiantWork.Nets:
                NetsWork();
                break;
            case GiantWork.Goats:
                GoatsWork();
                break;
            case GiantWork.Oil:
                OilWork();
                break;
            case GiantWork.Diving:
                DivingWork();
                break;
            case GiantWork.Tally:
                TallyWork();
                break;
            case GiantWork.Baskets:
                BasketsWork();
                break;
            case GiantWork.Dyeing:
                DyeingWork();
                break;
            case GiantWork.Pilot:
                PilotWork();
                break;
            case GiantWork.BoatLash:
                BoatLashWork();
                break;
            case GiantWork.Fish:
                FishWork();
                break;
            case GiantWork.Watch:
                WatchWork();
                break;
            case GiantWork.Selling:
                SellingWork();
                break;
            case GiantWork.Water:
                WaterWork();
                break;
            case GiantWork.Barnacles:
                BarnaclesWork();
                break;
            default:
                Peg(1.74f, -0.7f, 0.7f);
                Cloth(V(-0.55f, 1.72f, 0.14f), V(0.35f, 1.72f, 0.14f), 0.95f, CityLooks.Linen);
                foreach (var (x, y, look) in new[] { (-0.4f, 1.45f, Dulse), (0f, 1.2f, CityLooks.Woad), (-0.2f, 1.02f, CityLooks.DriedWeed), (0.15f, 1.52f, CityLooks.Madder) }) g.Leaf(1, 1, (i, j) => V(x + 0.17f * i, y + 0.15f * j, 0.215f), look);
                GiantLandingYards.Basket(g, V(0.42f, 0.01f, 0.4f), 0.2f, number, who.second);
                for (int k = 0; k < 4; k++) Lathe(V(-0.5f + 0.17f * k, 0.6f, 0.14f), k % 2 == 0 ? who.cover : Great, 8, (0.02f, 0f), (0.055f, 0.03f), (0.055f, 0.1f), (0.02f, 0.13f));
                Board(-0.6f, 0.1f, 0.56f, 0.06f, 0.22f, 2);
                foreach (float x in new[] { -0.55f, 0.05f }) Cord(V(x, 0.56f, 0.2f), V(x, 1f, 0.04f), 0.014f);
                break;
        }
    }

    void BreathWork()
    {
        Stick(V(-0.75f, 1.78f, 0.12f), V(0.75f, 1.78f, 0.12f), 0.035f);
        for (int k = 0; k < 13; k++) GiantGrowth.KnottedCord(g, V(-0.68f + 0.113f * k, 1.76f, 0.13f), 0.75f + 0.2f * Mathf.Sin(1.3f * k), 7 + k % 4, number + k, k % 4 == 1 ? Dulse : k % 4 == 2 ? CityLooks.Bleached : Great);
        HungPot(0.1f, 0.62f, 0.5f, 0.19f, Pearl);
        for (int k = 0; k < 7; k++) Stick(V(0.1f + 0.15f * Mathf.Cos(0.9f * k), 0.93f, 0.5f + 0.15f * Mathf.Sin(0.9f * k)), V(0.1f + 0.15f * Mathf.Cos(0.9f * k), 0.99f, 0.5f + 0.15f * Mathf.Sin(0.9f * k)), 0.007f, Dulse);
        Hook(-0.45f, 0.5f, 0.45f, 0.012f, Dulse);
        g.Tube(new[] { V(-0.45f, 0.5f, 0.45f), V(-0.45f, 0.36f, 0.45f), V(-0.45f, 0.2f, 0.45f) }, t => 0.06f * (1.1f - t), 8, (_, _) => CityLooks.Slate);
    }

    void ScaleMendWork()
    {
        HungBoard(0.65f, 0.72f, 0.2f, 0.72f);
        GiantLandingYards.Stack(g, V(-0.2f, 0.76f, 0.46f), 1, number, 0.72f);
        GiantLandingYards.Stack(g, V(0.45f, 0.76f, 0.46f), 4, number, 0.26f);
        Stick(V(0.1f, 0.83f, 0.3f), V(0.3f, 0.95f, 0.5f), 0.014f, WornThicket);
        Peg(1.7f, -0.6f, 0.6f);
        for (int k = 0; k < 7; k++) Stick(V(-0.5f + 0.16f * k, 1.68f, 0.13f), V(-0.5f + 0.16f * k, 1.38f - 0.05f * (k % 3), 0.13f), k % 2 == 0 ? 0.017f : 0.024f, k % 2 == 0 ? Pearl : CityLooks.OldLog);
        Lamp(-0.35f, 1.3f, 0.6f, 0.1f);
    }

    void RopewalkWork()
    {
        foreach (float x in new[] { -0.75f, 0.75f }) Stick(V(x, 0f, 0.3f), V(x, Up(x, 0.3f), 0.3f), 0.05f);
        for (int k = 0; k < 3; k++) g.Tube(new[] { V(-0.75f, 0.9f + 0.18f * k, 0.32f), V(0.05f, 1.05f + 0.03f * k, 0.36f), V(0.75f, 1.08f, 0.32f) }, _ => 0.028f, 6, (_, _) => k == 1 ? Dulse : Great);
        Lathe(V(0.05f, 0.98f, 0.36f), CityLooks.OldLog, 9, (0.02f, 0f), (0.1f, 0.05f), (0.08f, 0.17f), (0.002f, 0.2f));
        GiantLandingYards.Coil(g, V(-0.35f, 0f, 0.55f), 0.3f);
        GiantLandingYards.Coil(g, V(-0.35f, 0.3f, 0.55f), 0.22f, Dulse);
        GiantGrowth.Net(g, (u, v) => V(-0.72f + 0.74f * u, 0.02f + 0.66f * Mathf.Sin(Mathf.PI * v), 0.2f + 0.7f * v), 5, 5, 0.012f);
    }

    void CookWork()
    {
        HungPot(-0.45f, 0.55f, 0.5f, 0.24f, CityLooks.Soot, CityLooks.OldLog);
        HungPot(0.15f, 0.72f, 0.45f, 0.16f, CityLooks.OldLog, Pearl);
        Peg(1.75f, -0.7f, 0.7f);
        for (int k = 0; k < 6; k++)
        {
            Stick(V(-0.55f + 0.14f * k, 1.73f, 0.13f), V(-0.55f + 0.14f * k, 1.38f, 0.13f), 0.011f, CityLooks.OldLog);
            CapGrowth.Puffball(g, V(-0.55f + 0.14f * k, 1.35f, 0.13f), 0.035f, k, k % 2 == 0 ? Pearl : CityLooks.OldLog);
        }
        for (int k = 0; k < 4; k++) GiantLandingWorks.Fish(g, V(0.36f + 0.11f * k, 1.74f, 0.2f), 0.32f, k);
        GiantLandingYards.Basket(g, V(0.55f, 0.01f, 0.42f), 0.22f, number, WornWeed);
    }

    void OldestWork()
    {
        g.Leaf(6, 10, (i, j) => V(-0.32f + 0.64f * i / 6f, 0.5f + 0.75f * Mathf.Pow(Mathf.Abs(j / 10f - 0.62f) / 0.62f, 1.7f) + 0.05f * Mathf.Pow(i / 3f - 1f, 2f), 0.95f - 0.82f * j / 10f), CityLooks.DulseWeave);
        foreach (float x in new[] { -0.33f, 0.33f }) foreach (float z in new[] { 0.95f, 0.13f }) Hook(x, z > 0.5f ? 0.82f : 1.24f, z, 0.026f, Great);
        CapGrowth.Boulder(g, V(0f, 0.6f, 0.42f), V(0.26f, 0.06f, 0.2f), 0f, 3, CityLooks.Linen);
        Stick(V(0.62f, 0f, 0.3f), V(0.5f, 1.15f, 0.12f), 0.022f, CityLooks.OldLog);
    }

    void WeaveWork()
    {
        Stick(V(-0.72f, 1.78f, 0.35f), V(0.72f, 1.78f, 0.35f), 0.045f);
        foreach (float x in new[] { -0.68f, 0.68f }) Hook(x, 1.78f, 0.35f, 0.03f, Great);
        Stick(V(-0.66f, 0.62f, 0.4f), V(0.66f, 0.62f, 0.4f), 0.04f);
        GiantGrowth.Woven(g, (u, v) => V(-0.52f + 1.04f * u, 1.1f + 0.66f * v, 0.36f), 14, 10, 0.008f, who.cover, who.second);
        for (int k = 0; k < 14; k++)
        {
            float x = -0.5f + 0.077f * k;
            Cord(V(x, 1.1f, 0.36f), V(x, 0.42f, 0.38f), 0.008f, CityLooks.Linen);
            if (k % 2 == 0) CapGrowth.Puffball(g, V(x, 0.38f, 0.38f), 0.035f, k, Barnacle);
        }
        Stick(V(-0.6f, 1.06f, 0.42f), V(0.45f, 1.1f, 0.42f), 0.014f, Pearl);
    }

    void DrumsWork()
    {
        foreach (var (x, y, s) in new[] { (-0.42f, 0.75f, 0.32f), (0.3f, 1.15f, 0.22f), (0.42f, 0.42f, 0.2f) })
        {
            g.Sheet(16, 4, (i, j) => V(x + Mathf.Cos(Round * i / 16f) * s * (1f + 0.1f * Mathf.Sin(Mathf.PI * j / 4f)), y + Mathf.Sin(Round * i / 16f) * s * (1f + 0.1f * Mathf.Sin(Mathf.PI * j / 4f)), 0.18f + s * j / 4f), (i, j) => j is 0 or 3 ? Dulse : i % 4 == 0 ? Great : CityLooks.OldLog, true, true);
            g.Sheet(16, 2, (i, j) => V(x + Mathf.Cos(Round * i / 16f) * s * (1f - j / 2f), y + Mathf.Sin(Round * i / 16f) * s * (1f - j / 2f), 0.18f + s), (_, j) => j == 0 ? CityLooks.HidePale : CityLooks.Linen, true, true);
            foreach (float o in new[] { -0.8f, 0.8f }) Hook(x + o * s, y + 0.55f * s, 0.18f + 0.5f * s, 0.018f);
        }
        Stick(V(-0.1f, 1.3f, 0.12f), V(-0.3f, 1.68f, 0.12f), 0.018f);
        CapGrowth.Puffball(g, V(-0.3f, 1.7f, 0.12f), 0.055f, 2, Pearl);
    }

    void LashingWork()
    {
        Peg(1.72f, -0.7f, 0.7f);
        Peg(1.1f, -0.7f, 0.7f);
        for (int k = 0; k < 8; k++)
        {
            float x = -0.55f + 0.37f * (k % 4), y = k < 4 ? 1.48f : 0.86f;
            g.Tube(Enumerable.Range(0, 22).Select(i => V(x + 0.11f * Mathf.Sin(0.8f * i), y - 0.16f * Mathf.Cos(0.8f * i), 0.11f + 0.005f * i)).ToArray(), _ => 0.014f + 0.005f * (k % 3), 5, (_, _) => k % 5 == 1 ? Dulse : k % 2 == 0 ? Great : CityLooks.Rope);
        }
        Stick(V(-0.5f, 0.5f, 0.12f), V(0.1f, 0.56f, 0.14f), 0.03f, Pearl);
        CapGrowth.Boulder(g, V(0.45f, 0.18f, 0.4f), V(0.22f, 0.18f, 0.2f), 0f, 4, Great);
    }

    void SortingWork()
    {
        for (int k = 0; k < 3; k++)
        {
            float x = -0.5f + 0.5f * k;
            GiantLandingYards.Basket(g, V(x, 0.42f + 0.1f * (k % 2), 0.42f), 0.2f, number + k, k == 1 ? CityLooks.OldScale : k == 0 ? Scale : CityLooks.ScaleEdge);
            foreach (float o in new[] { -0.17f, 0.17f }) Hook(x + o, 0.62f + 0.1f * (k % 2), 0.42f, 0.014f);
        }
        Peg(1.7f, -0.7f, 0.7f);
        for (int k = 0; k < 5; k++) In(V(-0.56f + 0.28f * k, 1.36f, 0.14f), 0f, () => ShownScale(0.24f + 0.03f * (k % 2), k % 2 == 0 ? Scale : CityLooks.OldScale));
    }

    void PearlsWork()
    {
        HungBoard(0.62f, 0.74f, 0.2f, 0.68f);
        Lathe(V(0f, 0.78f, 0.44f), CityLooks.OldLog, 14, (0.24f, 0f), (0.28f, 0.05f), (0.25f, 0.045f), (0.002f, 0.02f));
        for (int k = 0; k < 16; k++) CapGrowth.Puffball(g, V(Mathf.Cos(2.4f * k) * 0.055f * Mathf.Sqrt(k), 0.82f, 0.44f + Mathf.Sin(2.4f * k) * 0.055f * Mathf.Sqrt(k)), 0.02f + 0.012f * U(k), k, k == 5 ? CityLooks.Slate : Pearl);
        Peg(1.74f, -0.65f, 0.65f);
        for (int k = 0; k < 9; k++) for (int j = 0; j < 7; j++) CapGrowth.Puffball(g, V(-0.56f + 0.14f * k, 1.7f - 0.075f * j - 0.02f * (k % 3), 0.13f), 0.02f, j, (j + k) % 5 == 0 ? Dulse : Pearl);
        Lamp(0.45f, 1.28f, 0.5f, 0.1f);
    }

    void NetsWork()
    {
        Stick(V(-0.75f, 1.8f, 0.3f), V(0.75f, 1.8f, 0.3f), 0.035f);
        foreach (float x in new[] { -0.7f, 0.7f }) Hook(x, 1.8f, 0.3f, 0.025f);
        GiantGrowth.Net(g, (u, v) => V(-0.7f + 1.4f * u, 0.35f + 1.42f * v + 0.12f * Mathf.Sin(5f * u) * (1f - v), 0.3f + 0.22f * (1f - v)), 13, 12, 0.008f, Great);
        for (int k = 0; k < 6; k++) CapGrowth.Puffball(g, V(-0.6f + 0.24f * k, 0.33f, 0.52f), 0.04f, k, k % 2 == 0 ? Pearl : CityLooks.OldLog);
        Stick(V(0.05f, 0.95f, 0.45f), V(0.3f, 1.02f, 0.45f), 0.014f, Dulse);
    }

    void GoatsWork()
    {
        Stick(V(-0.75f, 1.75f, 0.25f), V(0.75f, 1.75f, 0.25f), 0.04f);
        foreach (float x in new[] { -0.7f, 0.7f }) Hook(x, 1.75f, 0.25f, 0.025f);
        for (int k = 0; k < 2; k++) g.Leaf(6, 7, (i, j) => V(-0.62f + 0.62f * k + 0.1f * i * (0.8f + 0.2f * Mathf.Sin(1.3f * j)), 1.78f - 0.13f * j, 0.27f + 0.05f * CapGrowth.Wave(i + 2f * j, k, 2, 6)), k == 0 ? CityLooks.Bleached : CityLooks.HidePale);
        HungSkin(0.62f, 0.8f, 0.4f, 0.55f, CityLooks.Linen);
        HungSkin(0.38f, 0.62f, 0.5f, 0.45f, CityLooks.Bleached);
        Lathe(V(-0.2f, 0.01f, 0.5f), CityLooks.OldLog, 11, (0.16f, 0f), (0.19f, 0.2f), (0.17f, 0.2f), (0.002f, 0.05f));
    }

    void OilWork()
    {
        for (int k = 0; k < 4; k++) HungSkin(-0.55f + 0.34f * k, 0.5f + 0.16f * (k % 2), 0.36f, 0.62f, k % 2 == 0 ? CityLooks.OldLog : CityLooks.OldWeed);
        Board(-0.6f, 0.6f, 0.36f, 0.12f, 0.34f, 3);
        foreach (float x in new[] { -0.55f, 0.55f }) Cord(V(x, 0.36f, 0.14f), V(x, 1.4f, 0.05f), 0.016f);
        for (int k = 0; k < 5; k++) Bowl(V(-0.46f + 0.23f * k, 0.4f, 0.23f), 0.07f, Pearl, k % 2 == 0 ? CityLooks.OchreBoard : null);
        Lathe(V(0.35f, 1.35f, 0.3f), Pearl, 10, (0.02f, 0f), (0.03f, 0.1f), (0.12f, 0.22f));
    }

    void DivingWork()
    {
        CapGrowth.Boulder(g, V(-0.45f, 0.14f, 0.45f), V(0.2f, 0.16f, 0.18f), 0f, 4, CityLooks.Slate);
        GiantGrowth.Turns(g, V(-0.45f, 0.16f, 0.45f), Vector3.forward, 0.18f, 2, 0.016f, Great);
        Cord(V(-0.45f, 0.32f, 0.45f), V(-0.3f, 1.6f, 0.12f), 0.03f, Great, 0.1f);
        Peg(1.68f, -0.6f, 0.6f);
        GiantGrowth.Net(g, (u, v) => V(0.05f + 0.42f * u, 0.9f + 0.7f * v, 0.14f + 0.16f * Mathf.Sin(Mathf.PI * u) * Mathf.Sin(Mathf.PI * Mathf.Clamp01(1.1f - v))), 6, 7, 0.009f);
        for (int k = 0; k < 6; k++) CapGrowth.Boulder(g, V(0.14f + 0.13f * (k % 3), 1f + 0.12f * (k / 3), 0.2f), V(0.07f, 0.05f, 0.07f), 50f * k, k, k % 2 == 0 ? Barnacle : Pearl);
        foreach (float x in new[] { -0.12f, 0.02f }) g.Sheet(10, 2, (i, j) => V(x + 0.055f * Mathf.Cos(Round * i / 10f) * (1f - j / 2f), 1.45f + 0.05f * Mathf.Sin(Round * i / 10f) * (1f - j / 2f), 0.15f), (_, j) => j == 0 ? CityLooks.OldLog : CityLooks.ScaleInner, true, true);
        Cord(V(-0.17f, 1.46f, 0.14f), V(0.07f, 1.66f, 0.1f), 0.012f, Dulse);
    }

    void TallyWork()
    {
        g.Leaf(1, 1, (i, j) => V(-0.62f + 1.24f * i, 0.72f + 0.98f * j, 0.08f), CityLooks.OldLog);
        foreach (float y in new[] { 0.7f, 1.72f }) Peg(y, -0.68f, 0.68f);
        for (int k = 0; k < 40; k++) CapGrowth.Puffball(g, V(-0.53f + 0.118f * (k % 10), 0.86f + 0.22f * (k / 10) + 0.05f * U(k), 0.1f), 0.032f, k, k % 7 == 2 ? Dulse : k % 5 == 0 ? CityLooks.Slate : Pearl);
        for (int k = 0; k < 5; k++) Cord(V(-0.5f + 0.24f * k, 1.68f, 0.11f), V(-0.42f + 0.2f * k, 0.76f, 0.11f), 0.012f, k % 2 == 0 ? Dulse : Great);
    }

    void BasketsWork()
    {
        for (int k = 0; k < 3; k++) GiantLandingYards.Basket(g, V(-0.5f + 0.48f * k, 0.01f, 0.36f), 0.24f - 0.04f * k, number + k, k == 0 ? CityLooks.DriedWeed : k == 1 ? Pearl : Dulse);
        Lathe(V(0.1f, 0.8f, 0.4f), CityLooks.Bleached, 14, (0.14f, 0f), (0.2f, 0.12f), (0.2f, 0.2f));
        for (int k = 0; k < 14; k++) Stick(V(0.1f + Mathf.Cos(Round * k / 14f) * 0.2f, 0.95f, 0.4f + Mathf.Sin(Round * k / 14f) * 0.2f), V(0.1f + Mathf.Cos(Round * k / 14f) * 0.27f, 1.28f, 0.4f + Mathf.Sin(Round * k / 14f) * 0.27f), 0.007f, Thicket);
        foreach (float x in new[] { -0.08f, 0.28f }) Hook(x, 0.98f, 0.4f, 0.014f);
        Skein(V(-0.55f, 1.75f, 0.14f), 0.85f, CityLooks.DriedWeed, 0.1f);
        Skein(V(-0.3f, 1.75f, 0.14f), 0.7f, CityLooks.OldWeed, 0.09f);
    }

    void DyeingWork()
    {
        HungPot(-0.45f, 0.4f, 0.48f, 0.25f, CityLooks.OldLog);
        CapGrowth.Boulder(g, V(-0.45f, 0.72f, 0.48f), V(0.17f, 0.03f, 0.17f), 0f, 3, Dulse);
        HungPot(0.15f, 0.36f, 0.45f, 0.2f, CityLooks.OldLog);
        CapGrowth.Boulder(g, V(0.15f, 0.62f, 0.45f), V(0.14f, 0.03f, 0.14f), 0f, 3, CityLooks.Madder);
        Peg(1.76f, -0.7f, 0.7f);
        for (int k = 0; k < 9; k++) Skein(V(-0.6f + 0.15f * k, 1.74f, 0.14f), 0.5f + 0.14f * (k % 3), new[] { Dulse, CityLooks.Madder, CityLooks.DulseWeave, CityLooks.Linen }[k % 4], 0.055f);
    }

    void PilotWork()
    {
        foreach (float y in new[] { 0.78f, 1.7f }) Peg(y, -0.72f, 0.72f);
        for (int k = 0; k < 9; k++) Stick(V(-0.62f + 1.2f * U(k), 0.82f + 0.2f * U(k + 20), 0.11f), V(-0.62f + 1.2f * U(k + 40), 1.4f + 0.28f * U(k + 60), 0.12f), 0.01f, CityLooks.Bleached);
        for (int k = 0; k < 5; k++) g.Tube(Enumerable.Range(0, 9).Select(i => V(-0.62f + 0.155f * i, 0.95f + 0.16f * k + 0.09f * Mathf.Sin(0.4f * i + k), 0.125f)).ToArray(), _ => 0.009f, 4, (_, _) => Thicket);
        for (int k = 0; k < 11; k++) CapGrowth.Puffball(g, V(-0.58f + 1.15f * U(k + 80), 0.9f + 0.7f * U(k + 90), 0.13f), k == 4 ? 0.055f : 0.026f, k, k == 4 ? Dulse : Pearl);
    }

    void BoatLashWork()
    {
        foreach (float x in new[] { -0.62f, 0.62f }) Hook(x, 1.62f, 0.16f, 0.022f);
        for (int k = 0; k < 3; k++)
        {
            Stick(V(-0.85f, 1.6f - 0.14f * k, 0.12f), V(0.62f, 1.62f - 0.14f * k, 0.14f), 0.022f);
            g.Leaf(2, 4, (i, j) => V(0.6f + 0.1f * j, 1.62f - 0.14f * k + (i - 1f) * 0.06f * Mathf.Sin(Mathf.PI * (0.2f + 0.2f * j)), 0.14f), Thicket);
        }
        GiantLandingYards.Stack(g, V(-0.35f, 0.02f, 0.42f), 4, number, 0.6f);
        for (int k = 0; k < 4; k++) g.Tube(Enumerable.Range(0, 8).Select(i => V(0.12f + 0.12f * k, 0.35f + 0.5f * Mathf.Sin(0.4f * i), 0.12f + 0.5f * Mathf.Cos(0.4f * i) * 0.8f + 0.1f)).ToArray(), _ => 0.018f, 5, (_, _) => WornThicket);
    }

    void FishWork()
    {
        Peg(1.78f, -0.75f, 0.75f);
        for (int k = 0; k < 9; k++) GiantLandingWorks.Fish(g, V(-0.66f + 0.165f * k, 1.77f, 0.16f), 0.36f + 0.16f * (k % 3), number + k);
        HungBoard(0.55f, 0.72f, 0.24f, 0.62f, 4);
        GiantLandingWorks.Fish(g, V(-0.2f, 1.3f, 0.45f), 0.34f, 2);
        CapGrowth.Boulder(g, V(0.2f, 0.8f, 0.43f), V(0.2f, 0.05f, 0.1f), 10f, 3, CityLooks.Slate);
        GiantLandingYards.Basket(g, V(-0.5f, 0.01f, 0.4f), 0.22f, number, CityLooks.Linen);
    }

    void WatchWork()
    {
        Peg(1.66f, -0.6f, 0.6f);
        g.Tube(Enumerable.Range(0, 14).Select(i => V(-0.35f + 0.26f * Mathf.Cos(0.42f * i) * (1f - 0.05f * i), 1.32f + 0.24f * Mathf.Sin(0.42f * i) * (1f - 0.05f * i), 0.13f + 0.008f * i)).ToArray(), t => 0.1f - 0.08f * t, 9, (i, _) => i % 3 == 0 ? CityLooks.OldLog : Pearl);
        for (int k = 0; k < 3; k++) Lamp(0.15f + 0.25f * k, 1.2f, 0.3f, 0.09f);
        Cloth(V(-0.6f, 1.02f, 0.12f), V(0.1f, 1.02f, 0.12f), 0.6f, Dulse);
        Skein(V(0.5f, 1.05f, 0.14f), 0.6f, Great, 0.07f);
    }

    void SellingWork()
    {
        HungPot(-0.5f, 0.5f, 0.42f, 0.2f, CityLooks.OldLog, Pearl);
        Hook(0.15f, 1.3f, 0.45f, 0.016f);
        Stick(V(-0.2f, 1.3f, 0.45f), V(0.5f, 1.26f, 0.45f), 0.016f, Pearl);
        foreach (float s in new[] { -0.19f, 0.48f })
        {
            for (int k = 0; k < 3; k++) Cord(V(s, 1.28f, 0.45f), V(s + 0.11f * Mathf.Cos(2.1f * k), 0.92f, 0.45f + 0.11f * Mathf.Sin(2.1f * k)), 0.007f);
            Lathe(V(s, 0.9f, 0.45f), CityLooks.OldScale, 11, (0.06f, 0f), (0.13f, 0.03f), (0.12f, 0.03f), (0.002f, 0.008f));
        }
        Peg(1.7f, -0.7f, 0.7f);
        for (int k = 0; k < 4; k++) In(V(-0.5f + 0.33f * k, 1.4f, 0.13f), 0f, () => ShownScale(0.27f, k % 2 == 0 ? Scale : GiantGrowth.WornScale));
    }

    void WaterWork()
    {
        g.Tube(Enumerable.Range(0, 9).Select(i => V(-0.6f + 0.15f * i, 1.5f + 0.1f * Mathf.Sin(Mathf.PI * i / 8f), 0.14f)).ToArray(), t => 0.035f + 0.02f * Mathf.Sin(Mathf.PI * t), 7, (_, _) => CityLooks.OldLog);
        foreach (float x in new[] { -0.5f, 0.5f }) HungSkin(x, 0.55f, 0.2f, 0.75f);
        HungSkin(0f, 0.5f, 0.42f, 0.55f, CityLooks.OldLog);
        Lathe(V(-0.15f, 0.01f, 0.55f), CityLooks.OldScale, 13, (0.12f, 0f), (0.26f, 0.12f), (0.24f, 0.12f), (0.002f, 0.04f));
    }

    void BarnaclesWork()
    {
        Peg(1.55f, -0.6f, 0.6f);
        for (int k = 0; k < 4; k++)
        {
            Stick(V(-0.45f + 0.28f * k, 1.53f, 0.13f), V(-0.45f + 0.28f * k, 1.05f, 0.13f), 0.018f, CityLooks.OldLog);
            CapGrowth.Boulder(g, V(-0.45f + 0.28f * k, 1f, 0.13f), V(0.05f, 0.05f, 0.09f), 0f, k, CityLooks.Slate);
        }
        for (int k = 0; k < 2; k++) GiantLandingYards.Basket(g, V(-0.35f + 0.6f * k, 0.01f, 0.38f), 0.24f, number + k, Barnacle);
    }
}
