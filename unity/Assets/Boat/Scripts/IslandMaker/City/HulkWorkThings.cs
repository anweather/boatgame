using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static HulkThings;
using static HulkDailyWork;
using static HulkWorkbench;

// What a trade of the hulk landing works with in its hold, a method a trade: the lantern maker's bench, the oar maker's oars, the sail loft's cloth, the cooper's staves, the bell founder's bells.
public static class HulkWorkThings
{
    public static HulkThing Work(HulkTrade trade) => new($"the work: {trade.ToString().ToLowerInvariant()}", 1.76f, 0.7f, 1.7f, c => Working(c, trade));

    static void Working(HulkCraft c, HulkTrade trade)
    {
        var g = c.g;
        switch (trade)
        {
            case HulkTrade.Lamps:
            case HulkTrade.Lanterns:
                LampsWork(c, g);
                break;
            case HulkTrade.Oars:
                OarsWork(c);
                break;
            case HulkTrade.Sails:
                SailsWork(c, g);
                break;
            case HulkTrade.Chandlery:
                ChandleryWork(c, g);
                break;
            case HulkTrade.Charts:
            case HulkTrade.Berths:
                ChartsWork(c, g);
                break;
            case HulkTrade.Carving:
                CarvingWork(c, g);
                break;
            case HulkTrade.Nets:
            case HulkTrade.Twine:
                NetsWork(c, g);
                break;
            case HulkTrade.Casks:
                CasksWork(c, g);
                break;
            case HulkTrade.Bells:
                BellsWork(c, g);
                break;
            case HulkTrade.Salvage:
                SalvageWork(c, g);
                break;
            case HulkTrade.Rope:
                RopeWork(c, g);
                break;
            case HulkTrade.Cooking:
                CookingWork(c, g);
                break;
            case HulkTrade.Caulking:
                CaulkingWork(c, g);
                break;
            case HulkTrade.Blocks:
                BlocksWork(c);
                break;
            case HulkTrade.Knots:
            case HulkTrade.Lashing:
                KnotsWork(c, g);
                break;
            case HulkTrade.Ledger:
            case HulkTrade.Log:
                LedgerWork(c, g);
                break;
            case HulkTrade.Ferry:
                FerryWork(c, g);
                break;
            case HulkTrade.Captain:
                CaptainWork(c);
                break;
            case HulkTrade.Ale:
                AleWork(c, g);
                break;
            case HulkTrade.Eels:
            case HulkTrade.Crab:
            case HulkTrade.Mussels:
                EelsWork(c, trade, g);
                break;
            case HulkTrade.Rags:
                RagsWork(c, g);
                break;
            case HulkTrade.Pump:
                PumpWork(c, g);
                break;
            case HulkTrade.Oakum:
                OakumWork(c, g);
                break;
            case HulkTrade.Fire:
                FireWork(c, g);
                break;
            case HulkTrade.Driftwood:
                Bench(c, 1.4f, Bleached);
                for (int k = 0; k < 7; k++) g.Tube(new[] { V(-0.8f + 0.1f * k, 0.02f, 0.5f), V(-0.76f + 0.1f * k + 0.05f * Mathf.Sin(k), 0.8f, 0.24f), V(-0.74f + 0.1f * k, 1.5f + 0.2f * c.U(k, 9464), 0.06f) }, t => 0.04f - 0.02f * t, 5, (_, _) => k % 2 == 0 ? Bleached : CityLooks.Dulled);
                for (int k = 0; k < 3; k++) g.Tube(new[] { V(0.1f + 0.24f * k, 0.86f, 0.3f), V(0.16f + 0.24f * k, 1f, 0.3f), V(0.28f + 0.24f * k, 1.04f, 0.32f) }, t => 0.05f * Mathf.Sin(Mathf.PI * (0.15f + 0.8f * t)) + 0.006f, 6, (_, _) => Bleached);
                break;
        }
    }

    static void LampsWork(HulkCraft c, Grown g)
    {
        Bench(c);
        Tools(c, 1.5f, 0.8f, 5);
        for (int k = 0; k < 5; k++)
        {
            var at = V(-0.68f + 0.33f * k, 0.98f, 0.34f + 0.1f * (k % 2));
            if (k is 1 or 4) c.Lamp(at + Vector3.up * 0.14f, 0f, 0.13f);
            else
            {
                g.Tube(new[] { at - Vector3.up * 0.14f, at + Vector3.up * 0.12f }, _ => 0.1f, 8, (_, _) => k == 2 ? RigShapes.Sail : CityLooks.OldSail);
                g.Tube(new[] { at + Vector3.up * 0.12f, at + Vector3.up * 0.2f }, t => 0.11f - 0.08f * t, 8, (_, _) => Iron);
            }
        }
        c.Roll(RigShapes.Sail, V(-0.7f, 0.31f, 0.3f), V(0.3f, 0.31f, 0.3f), 0.09f);
        for (int k = 0; k < 3; k++) c.Pot(V(0.45f + 0.17f * k, 0.225f, 0.34f), 0.2f, k == 1 ? CityLooks.Gilding : Smoked);
    }

    static void OarsWork(HulkCraft c)
    {
        Bench(c, 1.6f);
        for (int k = 0; k < 4; k++) Oar(c, V(-0.7f + 0.16f * k, 0.02f, 0.66f - 0.02f * k), V(-0.62f + 0.16f * k, 1.95f, 0.05f), k % 2 == 0 ? Fresh : Plank, k == 1 ? Red : Fresh);
        c.Spar(Fresh, V(-0.1f, 0.9f, 0.34f), V(0.86f, 0.9f, 0.36f), 0.055f);
        c.Box(Iron, V(0.3f, 0.94f, 0.35f), V(0.2f, 0.05f, 0.05f), Yaw(80f));
        Tools(c, 1.5f, 0.6f, 4);
        for (int k = 0; k < 14; k++) c.Box(k % 3 == 0 ? Fresh : Bleached, V(-0.1f + 0.9f * c.U(k, 9452), 0.012f + 0.01f * (k % 3), 0.2f + 0.5f * c.U(k, 9453)), V(0.09f, 0.008f, 0.03f), Yaw(50f * k));
    }

    static void SailsWork(HulkCraft c, Grown g)
    {
        Bench(c, 1.7f);
        g.Leaf(8, 5, (i, j) => V(-0.8f + 1.5f * i / 8f, 0.87f - (j > 3 ? 0.42f * (j - 3) : 0f) + 0.03f * Mathf.Sin(2.1f * i + j), 0.08f + 0.16f * Mathf.Min(j, 4) + 0.015f * (j == 5 ? 1f : 0f)), RigShapes.Sail, CityLooks.OldSail);
        c.Box(CityLooks.TanSail, V(-0.2f, 0.885f, 0.3f), V(0.44f, 0.012f, 0.32f), Yaw(14f));
        for (int k = 0; k < 4; k++) c.Roll(new[] { CityLooks.OldSail, RigShapes.Sail, CityLooks.TanSail, Linen }[k], V(-0.72f, 1.3f + 0.17f * (k / 2), 0.1f + 0.15f * (k % 2)), V(0.62f, 1.3f + 0.17f * (k / 2), 0.1f + 0.15f * (k % 2)), 0.075f);
        foreach (float x in new[] { -0.6f, 0.5f }) c.Box(OldTar, V(x, 1.2f, 0.16f), V(0.05f, 0.06f, 0.32f));
        g.Tube(new[] { V(0.6f, 0.86f, 0.3f), V(0.6f, 0.96f, 0.3f) }, _ => 0.05f, 7, (_, _) => Rope);
    }

    static void ChandleryWork(HulkCraft c, Grown g)
    {
        Bench(c, 1.74f, Fresh);
        for (int k = 0; k < 4; k++) RigShapes.Coil(g, V(-0.6f + 0.4f * k, 0.23f, 0.34f), 0.15f, 3, 0.035f);
        for (int k = 0; k < 3; k++) Block(c, V(-0.55f + 0.3f * k, 0.98f, 0.3f), 0.2f, k % 2 == 0 ? Brown : Plank);
        c.Spar(Gilt, V(0.42f, 0.84f, 0.3f), V(0.42f, 1.24f, 0.3f), 0.025f);
        c.Spar(Gilt, V(0.2f, 1.2f, 0.3f), V(0.64f, 1.2f, 0.3f), 0.02f, 5);
        foreach (float x in new[] { 0.22f, 0.62f })
        {
            c.Rope(V(x, 1.2f, 0.3f), V(x, 0.98f, 0.3f), 0f, 0.008f);
            c.Bowl(V(x, 0.93f, 0.3f), 0.09f, Gilt);
        }
        c.Box(OldPlank, V(0f, 1.42f, 0.12f), V(1.6f, 0.035f, 0.22f));
        for (int k = 0; k < 7; k++) if (k % 2 == 0) c.Pot(V(-0.68f + 0.22f * k, 1.44f, 0.12f), 0.2f, k % 4 == 0 ? Cob : Brown); else c.Box(k == 3 ? Red : OldPlank, V(-0.68f + 0.22f * k, 1.52f, 0.12f), V(0.14f, 0.16f, 0.14f));
    }

    static void ChartsWork(HulkCraft c, Grown g)
    {
        Bench(c, 1.7f, Brown);
        HulkWorkbench.Chart(c, V(-0.15f, 0.852f, 0.34f), V(0.95f, 0.012f, 0.5f), Yaw(3f));
        g.Tube(new[] { V(0.62f, 0.84f, 0.42f), V(0.62f, 0.92f, 0.42f) }, _ => 0.1f, 12, (_, _) => Gilt);
        c.Box(Linen, V(0.62f, 0.925f, 0.42f), V(0.12f, 0.008f, 0.12f), Yaw(45f));
        c.Box(Red, V(0.62f, 0.932f, 0.42f), V(0.02f, 0.008f, 0.14f), Yaw(20f));
        for (int k = 0; k < 6; k++) c.Roll(k % 3 == 0 ? CityLooks.OldSail : Linen, V(-0.7f + 0.13f * (k % 3), 0.28f + 0.1f * (k / 3), 0.1f), V(-0.7f + 0.13f * (k % 3), 0.28f + 0.1f * (k / 3), 0.56f), 0.045f, 6);
        HulkWorkbench.Chart(c, V(-0.3f, 1.42f, 0.03f), V(0.9f, 0.6f, 0.015f), Quaternion.identity);
        foreach (float y in new[] { 1.12f, 1.72f }) c.Spar(OldTar, V(-0.78f, y, 0.045f), V(0.18f, y, 0.045f), 0.03f, 5);
        foreach (float d in new[] { -12f, 12f }) c.Box(Gilt, V(0.12f, 0.87f, 0.4f), V(0.012f, 0.012f, 0.24f), Yaw(d));
    }

    static void CarvingWork(HulkCraft c, Grown g)
    {
        HulkLandingKit.Figurehead(g, V(-0.42f, 1.42f, 0.22f), Vector3.forward, 0.72f, 11, Fresh, Fresh);
        foreach (float x in new[] { -0.68f, -0.16f }) c.Box(OldTar, V(x, 0.2f, 0.34f), V(0.1f, 0.4f, 0.56f));
        c.Box(OldTar, V(-0.42f, 0.44f, 0.3f), V(0.66f, 0.1f, 0.34f));
        c.Box(Plank, V(0.45f, 0.72f, 0.34f), V(0.84f, 0.08f, 0.56f));
        foreach (float x in new[] { 0.12f, 0.78f }) c.Box(OldTar, V(x, 0.35f, 0.34f), V(0.09f, 0.7f, 0.46f));
        g.Tube(new[] { V(0.3f, 0.76f, 0.34f), V(0.3f, 0.9f, 0.36f), V(0.3f, 1.05f, 0.36f), V(0.3f, 1.12f, 0.34f) }, t => 0.05f + 0.06f * Mathf.Sin(Mathf.PI * t), 9, (_, j) => j > 1 ? Bleached : Fresh);
        g.Tube(new[] { V(0.62f, 0.76f, 0.3f), V(0.66f, 0.92f, 0.3f), V(0.78f, 0.98f, 0.3f), V(0.86f, 0.92f, 0.3f) }, t => 0.05f - 0.02f * t, 7, (_, _) => Bleached);
        Tools(c, 1.5f, 0.8f, 7);
        for (int k = 0; k < 22; k++) c.Box(k % 4 == 0 ? Bleached : Fresh, V(-0.8f + 1.6f * c.U(k, 9454), 0.01f + 0.012f * (k % 3), 0.15f + 0.6f * c.U(k, 9455)), V(0.1f, 0.01f, 0.035f), Yaw(61f * k));
        for (int k = 0; k < 3; k++) g.Tube(new[] { V(0.35f + 0.17f * k, 0f, 0.4f), V(0.35f + 0.17f * k, 0.13f, 0.4f) }, _ => 0.06f, 8, (_, j) => k == 0 ? Red : k == 1 ? Gilt : Bleached);
    }

    static void NetsWork(HulkCraft c, Grown g)
    {
        c.Spar(OldPlank, V(-0.84f, 1.82f, 0.18f), V(0.84f, 1.82f, 0.18f), 0.06f);
        foreach (float x in new[] { -0.8f, 0.8f }) c.Rope(V(x, 1.82f, 0.18f), V(x, c.Ceiling, 0.18f), 0f, 0.03f);
        RigShapes.Net(g, V(-0.8f, 1.8f, 0.18f), V(0.8f, 1.8f, 0.18f), V(0.66f, 0.42f, 0.46f), V(-0.72f, 0.3f, 0.42f), 0.12f, 0.13f, CityLooks.Net);
        RigShapes.NetHeap(g, V(0.05f, 0f, 0.4f), 0.66f, 0.28f, 0.3f, c.seed, CityLooks.Net);
        for (int k = 0; k < 5; k++) c.Spar(k % 2 == 0 ? Fresh : Red, V(-0.7f + 0.1f * k, 0.3f, 0.62f), V(-0.7f + 0.1f * k, 0.46f, 0.6f), 0.05f, 6);
        for (int k = 0; k < 4; k++) g.Tube(new[] { V(0.5f + 0.13f * (k % 2), 0.02f + 0.12f * (k / 2), 0.56f), V(0.5f + 0.13f * (k % 2), 0.13f + 0.12f * (k / 2), 0.56f) }, _ => 0.055f, 7, (_, _) => k % 2 == 0 ? Rope : CityLooks.OldRope);
    }

    static void CasksWork(HulkCraft c, Grown g)
    {
        RigShapes.Cask(g, V(-0.52f, 0f, 0.34f), 0.84f, 0.3f, false, 0f, Fresh);
        for (int k = 0; k < 12; k++)
        {
            float a = RigShapes.Round * k / 12f, open = 0.05f;
            g.Tube(new[] { V(0.18f + 0.22f * Mathf.Cos(a), 0f, 0.36f + 0.22f * Mathf.Sin(a)), V(0.18f + (0.24f + open) * Mathf.Cos(a), 0.4f, 0.36f + (0.24f + open) * Mathf.Sin(a)), V(0.18f + (0.24f + 2.2f * open) * Mathf.Cos(a), 0.8f, 0.36f + (0.22f + 1.6f * open) * Mathf.Sin(a)) }, _ => 0.045f, 5, (_, _) => k % 3 == 0 ? Plank : Fresh);
        }
        foreach (float y in new[] { 0.1f, 0.3f }) g.Tube(Enumerable.Range(0, 15).Select(k => V(0.18f + 0.29f * Mathf.Cos(RigShapes.Round * k / 14f), y, 0.36f + 0.29f * Mathf.Sin(RigShapes.Round * k / 14f))).ToArray(), _ => 0.018f, 5, (_, _) => Iron, null, false);
        for (int k = 0; k < 5; k++) g.Tube(Enumerable.Range(0, 13).Select(i => V(0.62f + 0.02f * k + 0.24f * Mathf.Cos(RigShapes.Round * i / 12f), 1.35f + 0.24f * Mathf.Sin(RigShapes.Round * i / 12f), 0.06f + 0.03f * k)).ToArray(), _ => 0.014f, 4, (_, _) => Iron, null, false);
        Tools(c, 1.55f, 0.8f, 5);
        for (int k = 0; k < 8; k++) c.Box(k % 2 == 0 ? Fresh : Plank, V(0.7f + 0.022f * k, 0.44f, 0.1f + 0.04f * (k % 4)), V(0.02f, 0.86f, 0.09f), Quaternion.Euler(6f, 0f, 0f));
    }

    static void BellsWork(HulkCraft c, Grown g)
    {
        foreach (float x in new[] { -0.7f, 0.7f }) c.Box(OldTar, V(x, 0.8f, 0.34f), V(0.12f, 1.6f, 0.16f));
        c.Box(OldTar, V(0f, 1.62f, 0.34f), V(1.6f, 0.12f, 0.16f));
        for (int k = 0; k < 4; k++)
        {
            float size = 0.24f - 0.045f * k;
            var top = V(-0.42f + 0.32f * k, 1.5f, 0.34f);
            c.Rope(top + Vector3.up * 0.08f, top, 0f, 0.03f);
            g.Handled(HandWords.Bell, () =>
            {
                g.Tube(new[] { top - Vector3.up * size * 2f, top - Vector3.up * size * 1.8f, top - Vector3.up * size * 0.8f, top - Vector3.up * size * 0.1f, top }, t => size * (t < 0.15f ? 1f : 0.86f - 0.4f * t), 12, (_, _) => k == 1 ? Smoked : Gilt);
            });
            c.Rope(top - Vector3.up * size * 1.7f, top - Vector3.up * (size * 2f + 0.25f), 0f, 0.016f, k == 0 ? Red : Rope);
        }
        RigShapes.Coil(g, V(0f, 0f, 0.36f), 0.3f, 5, 0.05f);
    }

    static void SalvageWork(HulkCraft c, Grown g)
    {
        c.Box(OldPlank, V(0f, 0.5f, 0.22f), V(1.7f, 0.05f, 0.42f));
        c.Box(OldPlank, V(0f, 1.02f, 0.18f), V(1.7f, 0.05f, 0.34f));
        foreach (float x in new[] { -0.82f, 0.82f }) c.Box(OldTar, V(x, 0.75f, 0.2f), V(0.07f, 1.5f, 0.38f));
        HulkLandingKit.Anchor(g, V(-0.45f, 0f, 0.52f), Yaw(6f), 0.95f);
        HulkLandingTown.HelmWheel(g, V(0.45f, 1.5f, 0.12f), Vector3.back, 0.32f);
        for (int k = 0; k < 4; k++) Block(c, V(-0.6f + 0.27f * k, 0.66f, 0.2f), 0.19f, k % 2 == 0 ? OldPlank : Brown);
        g.Tube(new[] { V(-0.5f, 1.06f, 0.18f), V(-0.5f, 1.1f, 0.18f), V(-0.5f, 1.28f, 0.18f), V(-0.5f, 1.34f, 0.18f) }, t => 0.13f - 0.06f * t, 10, (_, _) => Gilt);
        for (int k = 0; k < 5; k++) c.Box(k % 2 == 0 ? Iron : Gilt, V(-0.25f + 0.12f * k, 1.09f, 0.16f + 0.06f * (k % 2)), V(0.06f, 0.07f + 0.05f * (k % 3), 0.06f), Yaw(30f * k));
        c.Box(Red, V(0.45f, 0.56f, 0.2f), V(0.5f, 0.08f, 0.26f), Yaw(5f));
    }

    static void RopeWork(HulkCraft c, Grown g)
    {
        foreach (float x in new[] { -0.7f, 0.7f }) c.Box(OldTar, V(x, 0.62f, 0.34f), V(0.14f, 1.24f, 0.14f));
        HulkLandingTown.HelmWheel(g, V(-0.7f, 1.2f, 0.42f), Vector3.back, 0.36f);
        for (int k = 0; k < 3; k++) c.Rope(V(-0.62f, 1.1f + 0.08f * k, 0.36f), V(0.68f, 1.08f, 0.36f), 0.05f, 0.026f);
        for (int k = 0; k < 4; k++) RigShapes.Coil(g, V(-0.55f + 0.38f * k, 0f, 0.36f), 0.19f, 4 + k % 2, 0.05f);
        for (int k = 0; k < 6; k++) g.Tube(new[] { V(-0.42f + 0.17f * k, 1.72f, 0.06f), V(-0.42f + 0.17f * k, 1.5f, 0.08f), V(-0.42f + 0.17f * k, 1.28f, 0.07f) }, t => 0.03f + 0.02f * Mathf.Sin(Mathf.PI * t), 6, (_, _) => k % 3 == 0 ? CityLooks.OldRope : CityLooks.Stockfish);
    }

    static void CaulkingWork(HulkCraft c, Grown g)
    {
        RigShapes.Cask(g, V(-0.6f, 0f, 0.36f), 0.6f, 0.24f, false, 0f, OldTar, Tar);
        RigShapes.NetHeap(g, V(0.4f, 0f, 0.36f), 0.42f, 0.3f, 0.36f, c.seed, CityLooks.OldRope);
        Tools(c, 1.5f, 1.2f, 8);
        c.Box(Plank, V(0.35f, 0.62f, 0.16f), V(0.9f, 0.06f, 0.28f));
        g.Tube(new[] { V(0.1f, 0.72f, 0.16f), V(0.42f, 0.72f, 0.18f) }, _ => 0.055f, 9, (_, _) => Fresh);
        c.Spar(OldPlank, V(0.26f, 0.72f, 0.16f), V(0.26f, 0.72f, 0.5f), 0.03f, 5);
        for (int k = 0; k < 5; k++) c.Box(Iron, V(0.52f + 0.06f * k, 0.67f, 0.16f), V(0.035f, 0.02f, 0.16f), Yaw(6f * k));
        c.Spar(OldTar, V(-0.6f, 0.5f, 0.36f), V(-0.42f, 1.15f, 0.2f), 0.03f, 5);
    }

    static void BlocksWork(HulkCraft c)
    {
        Bench(c, 1.7f);
        for (int k = 0; k < 6; k++) Block(c, V(-0.7f + 0.28f * k, 0.98f, 0.22f + 0.2f * (k % 2)), 0.17f + 0.05f * (k % 3), k % 3 == 0 ? Fresh : k % 3 == 1 ? Brown : Plank);
        for (int k = 0; k < 5; k++)
        {
            var hook = V(-0.66f + 0.33f * k, 1.72f, 0.12f);
            c.Rope(hook, hook - Vector3.up * (0.14f + 0.12f * (k % 2)), 0f, 0.02f);
            Block(c, hook - Vector3.up * (0.32f + 0.12f * (k % 2)), 0.2f, k % 2 == 0 ? Plank : OldPlank);
        }
        c.Box(OldTar, V(0f, 1.74f, 0.05f), V(1.6f, 0.08f, 0.06f));
        for (int k = 0; k < 12; k++) c.Box(Fresh, V(-0.7f + 1.4f * c.U(k, 9456), 0.012f, 0.2f + 0.5f * c.U(k, 9457)), V(0.08f, 0.01f, 0.03f), Yaw(47f * k));
    }

    static void KnotsWork(HulkCraft c, Grown g)
    {
        c.Box(Brown, V(0f, 1.3f, 0.03f), V(1.6f, 0.9f, 0.05f));
        foreach (float y in new[] { 0.86f, 1.74f }) c.Box(Gilt, V(0f, y, 0.045f), V(1.66f, 0.04f, 0.06f));
        for (int row = 0; row < 3; row++)
            for (int k = 0; k < 7; k++)
            {
                var at = V(-0.66f + 0.22f * k, 1.02f + 0.28f * row, 0.075f);
                float a = 1f + (k + row) % 3, b = 2f + (k * 3 + row) % 2;
                g.Tube(Enumerable.Range(0, 15).Select(i => at + V(0.075f * Mathf.Sin(a * RigShapes.Round * i / 14f + k), 0.085f * Mathf.Sin(b * RigShapes.Round * i / 14f), 0.012f * Mathf.Cos(3f * RigShapes.Round * i / 14f))).ToArray(), _ => 0.013f, 4, (_, _) => (k + row) % 4 == 0 ? Red : (k + row) % 2 == 0 ? Rope : CityLooks.OldRope, null, false);
            }
        Bench(c, 1.5f, OldPlank);
        RigShapes.Coil(g, V(-0.4f, 0.84f, 0.38f), 0.2f, 4, 0.045f);
        c.Spar(Fresh, V(0.1f, 0.88f, 0.36f), V(0.42f, 0.88f, 0.42f), 0.045f);
        RigShapes.Coil(g, V(0.4f, 0.225f, 0.34f), 0.19f, 4, 0.045f);
    }
}
